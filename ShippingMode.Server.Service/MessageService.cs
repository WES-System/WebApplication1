using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ShippingMode.Server.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShippingMode.Server.Service
{
    public class MessageService : IMessageService
    {
        private readonly IConnection _connection;
        private readonly string _queueName;
        private readonly string _deadLetterQueueName;

        public MessageService(IConnection connection, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _queueName = configuration["SnProcessing:QueueName"] ?? "qtsn_processing_queue";
            _deadLetterQueueName = configuration["SnProcessing:DeadLetterQueueName"] ?? "qtsn_dead_letter_queue";

            InitializeQueue();
        }

        private void InitializeQueue()
        {
            using var channel = _connection.CreateModel();

            try
            {
                // 声明主队列
                channel.QueueDeclare(
                    queue: _queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: new Dictionary<string, object>
                    {
                        { "x-message-ttl", 86400000 }, // 1天过期
                        { "x-dead-letter-exchange", "dlx" },
                        { "x-max-length", 9 }
                    });

                // 声明死信交换机和队列
                channel.ExchangeDeclare(exchange: "dlx", type: ExchangeType.Direct);
                channel.QueueDeclare(queue: _deadLetterQueueName, durable: true);
                channel.QueueBind(queue: _deadLetterQueueName, exchange: "dlx", routingKey: "");


            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IEnumerable<string>> GetAllSnsAsync(CancellationToken cancellationToken = default)
        {
            var sns = new List<string>();
            int messageCount = await GetCurrentSnCountAsync(cancellationToken);

            if (messageCount == 0)
            {

                return sns;
            }

            using var channel = _connection.CreateModel();
            var tempQueueName = $"temp_{Guid.NewGuid()}";

            try
            {
                // 创建临时队列
                channel.QueueDeclare(tempQueueName, durable: false, exclusive: true, autoDelete: true);

                // 逐条获取消息，提取SN并存储到临时队列
                for (int i = 0; i < messageCount; i++)
                {
                    var result = channel.BasicGet(_queueName, autoAck: false);
                    if (result == null) break;

                    try
                    {
                        var body = result.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);
                        var snMessage = JsonConvert.DeserializeObject<SnMessage>(message);

                        if (snMessage != null && !string.IsNullOrEmpty(snMessage.Sn))
                        {
                            sns.Add(snMessage.Sn);
                        }

                        // 将消息转发到临时队列
                        channel.BasicPublish(
                            exchange: "",
                            routingKey: tempQueueName,
                            basicProperties: result.BasicProperties,
                            body: body);

                        channel.BasicAck(result.DeliveryTag, false);
                    }
                    catch (Exception ex)
                    {

                        channel.BasicNack(result.DeliveryTag, false, true);
                        break;
                    }
                }

                // 将临时队列中的消息转回主队列
                int restoredCount = 0;
                for (int i = 0; i < sns.Count; i++)
                {
                    var result = channel.BasicGet(tempQueueName, autoAck: true);
                    if (result == null) break;

                    channel.BasicPublish(
                        exchange: "",
                        routingKey: _queueName,
                        basicProperties: result.BasicProperties,
                        body: result.Body.ToArray());

                    restoredCount++;
                }


                return sns;
            }
            catch (Exception ex)
            {

                return Enumerable.Empty<string>();
            }
            finally
            {
                // 确保临时队列被删除
                try
                {
                    channel.QueueDelete(tempQueueName);
                }
                catch (Exception ex)
                {

                }
            }
        }


        public async Task<bool> EnqueueSnAsync(string sn, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sn))
            {

                return false;
            }

            using var channel = _connection.CreateModel();

            try
            {
                // 检查队列长度
                var queueInfo = channel.QueueDeclarePassive(_queueName);
                if (queueInfo.MessageCount >= 9)
                {

                    return false;
                }

                // 序列化并发送消息
                var message = JsonConvert.SerializeObject(new { Sn = sn, Timestamp = DateTime.UtcNow });
                var body = Encoding.UTF8.GetBytes(message);

                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;

                channel.BasicPublish(
                    exchange: "",
                    routingKey: _queueName,
                    basicProperties: properties,
                    body: body);


                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public async Task<bool> RemoveSnAsync(string sn, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sn))
            {

                return false;
            }

            bool removed = false;
            int messagesProcessed = 0;
            int maxMessages = await GetCurrentSnCountAsync(cancellationToken);

            using (var channel = _connection.CreateModel())
            {
                try
                {
                    // 关闭自动确认，手动处理消息
                    var consumer = new EventingBasicConsumer(channel);

                    // 临时队列用于存储未删除的消息
                    var tempQueueName = $"temp_{Guid.NewGuid()}";
                    channel.QueueDeclare(tempQueueName, durable: false, exclusive: true, autoDelete: true);

                    // 逐条获取消息，匹配则删除，不匹配则转发到临时队列
                    for (int i = 0; i < maxMessages; i++)
                    {
                        var result = channel.BasicGet(_queueName, autoAck: false);
                        if (result == null) break;

                        messagesProcessed++;

                        try
                        {
                            var body = result.Body.ToArray();
                            var message = Encoding.UTF8.GetString(body);
                            var snMessage = JsonConvert.DeserializeObject<SnMessage>(message);

                            if (snMessage.Sn == sn)
                            {
                                // 匹配到目标SN，确认删除
                                channel.BasicAck(result.DeliveryTag, false);
                                removed = true;

                            }
                            else
                            {
                                // 不匹配，转发到临时队列
                                channel.BasicPublish(
                                    exchange: "",
                                    routingKey: tempQueueName,
                                    basicProperties: result.BasicProperties,
                                    body: body);
                                channel.BasicAck(result.DeliveryTag, false);
                            }
                        }
                        catch (Exception ex)
                        {

                            channel.BasicNack(result.DeliveryTag, false, true);
                        }
                    }

                    // 将临时队列中的消息转回主队列
                    if (messagesProcessed > 0)
                    {
                        for (int i = 0; i < messagesProcessed; i++)
                        {
                            var result = channel.BasicGet(tempQueueName, autoAck: true);
                            if (result == null) break;

                            channel.BasicPublish(
                                exchange: "",
                                routingKey: _queueName,
                                basicProperties: result.BasicProperties,
                                body: result.Body.ToArray());
                        }

                        // 删除临时队列
                        channel.QueueDelete(tempQueueName);
                    }

                    return removed;
                }
                catch (Exception ex)
                {

                    return false;
                }
            }
        }

        public Task<int> GetCurrentSnCountAsync(CancellationToken cancellationToken = default)
        {
            using var channel = _connection.CreateModel();

            try
            {
                // 被动声明队列以获取消息计数
                var queueInfo = channel.QueueDeclarePassive(_queueName);
                var count = (int)queueInfo.MessageCount;

                return Task.FromResult(count);
            }
            catch (Exception ex)
            {

                return Task.FromResult(0);
            }
        }
    }
    public class SnMessage
    {
        public string Sn { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
