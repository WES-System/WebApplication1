using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ShippingMode.Server.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace WebApplication1.Background
{
    public class MessageConsumer : BackgroundService
    {
        private readonly IConnection _connection;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMessageService _messageService;
        private readonly ILogger<MessageConsumer> _logger;
        private readonly string _queueName;
        private readonly int _retryCount = 3;
        private readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(5);

        public MessageConsumer(IConnection connection, IServiceScopeFactory scopeFactory, ILogger<MessageConsumer> logger)
        {
            _connection = connection;
            //_messageService = messageService;
            _scopeFactory = scopeFactory;
            _logger = logger;
            _queueName = "qtsn_processing_queue";

            InitializeQueue();
        }

        private void InitializeQueue()
        {
            using var channel = _connection.CreateModel();

            // 声明主队列
            channel.QueueDeclare(
                queue: _queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: new Dictionary<string, object>
                {
                    { "x-message-ttl", 86400000 },
                    { "x-dead-letter-exchange", "dlx" },
                    { "x-max-length", 9 }
                });

            // 声明死信交换机和队列
            channel.ExchangeDeclare(exchange: "dlx", type: ExchangeType.Direct);
            channel.QueueDeclare(queue: "qtsn_dead_letter_queue", durable: true);
            channel.QueueBind(queue: "qtsn_dead_letter_queue", exchange: "dlx", routingKey: "");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            var consumer = new AsyncEventingBasicConsumer(_connection.CreateModel());

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var deliveryTag = ea.DeliveryTag;

                _logger.LogInformation("收到SN消息: {Message}", message);

                try
                {
                    // 解析消息
                    var snMessage = JsonSerializer.Deserialize<SnMessage>(message);

                    // 处理消息（带重试）
                    await ProcessMessageWithRetry(snMessage.Sn, stoppingToken);

                    // 确认消息
                    ((AsyncEventingBasicConsumer)model).Model.BasicAck(deliveryTag, false);
                    _logger.LogInformation("消息处理完成并确认: {Sn}", snMessage.Sn);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "处理消息时发生错误: {Message}", message);

                    // 拒绝消息，发送到死信队列
                    ((AsyncEventingBasicConsumer)model).Model.BasicNack(deliveryTag, false, false);
                }
            };

            // 设置QoS并启动消费者
            consumer.Model.BasicQos(0, 1, false);
            consumer.Model.BasicConsume(_queueName, false, consumer);

            _logger.LogInformation("消息消费者已启动，监听队列: {QueueName}", _queueName);
            return Task.CompletedTask;
        }

        private async Task ProcessMessageWithRetry(string sn, CancellationToken cancellationToken)
        {
            for (int attempt = 1; attempt <= _retryCount; attempt++)
            {
                try
                {
                    _logger.LogInformation("尝试处理SN (尝试 {Attempt}/{Max}): {Sn}", attempt, _retryCount, sn);

                    // 创建作用域
                    using var scope = _scopeFactory.CreateScope();
                    var messageService = scope.ServiceProvider.GetRequiredService<IMessageService>();

                    // 使用作用域内的服务实例
                    var success = await messageService.RemoveSnAsync(sn, cancellationToken);

                    if (success)
                    {
                        _logger.LogInformation("SN处理成功: {Sn}", sn);
                        return;
                    }
                    else
                    {
                        _logger.LogWarning("SN处理失败: {Sn}", sn);
                        throw new InvalidOperationException($"SN处理失败: {sn}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "尝试 {Attempt}/{Max} 处理SN失败: {Sn}", attempt, _retryCount, sn);

                    if (attempt < _retryCount && !cancellationToken.IsCancellationRequested)
                    {
                        await Task.Delay(_retryDelay, cancellationToken);
                    }
                    else
                    {
                        throw; // 所有重试都失败，重新抛出异常
                    }
                }
            }
        }

        //private async Task ProcessMessageWithRetry(string sn, CancellationToken cancellationToken)
        //{
        //    for (int attempt = 1; attempt <= _retryCount; attempt++)
        //    {
        //        try
        //        {
        //            _logger.LogInformation("尝试处理SN (尝试 {Attempt}/{Max}): {Sn}", attempt, _retryCount, sn);

        //            // 调用服务处理SN
        //            var success = await _messageService.RemoveSnAsync(sn, cancellationToken);

        //            if (success)
        //            {
        //                _logger.LogInformation("SN处理成功: {Sn}", sn);
        //                return;
        //            }
        //            else
        //            {
        //                _logger.LogWarning("SN处理失败: {Sn}", sn);
        //                throw new InvalidOperationException($"SN处理失败: {sn}");
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "尝试 {Attempt}/{Max} 处理SN失败: {Sn}", attempt, _retryCount, sn);

        //            if (attempt < _retryCount && !cancellationToken.IsCancellationRequested)
        //            {
        //                await Task.Delay(_retryDelay, cancellationToken);
        //            }
        //            else
        //            {
        //                throw; // 所有重试都失败，重新抛出异常
        //            }
        //        }
        //    }
        //}

        public override void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
            base.Dispose();
        }
    }

    public class SnMessage
    {
        public string Sn { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
