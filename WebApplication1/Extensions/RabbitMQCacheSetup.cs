using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using ShippingMode.Server.IService;
using ShippingMode.Server.Service;
using StackExchange.Redis;
using System;
using System.Text;
using WebApplication1.Background;

namespace ShippingMode.Server.Start.Extensions
{
    public static class RabbitMQCacheSetup
    {
        public static void AddRabbitMQSetup(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            services.AddSingleton<IConnection>(sp =>
            {
                var config = sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
                var factory = new ConnectionFactory
                {
                    HostName = config["RabbitMQ:HostName"],
                    UserName = config["RabbitMQ:UserName"],
                    Password = config["RabbitMQ:Password"],
                    Port = int.Parse(config["RabbitMQ:Port"] ?? "5672"),
                    VirtualHost = config["RabbitMQ:VirtualHost"] ?? "/",
                    AutomaticRecoveryEnabled = true,
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(5)
                };

                try
                {
                    return factory.CreateConnection("SnProcessingService");
                }
                catch (Exception ex)
                {
                    FreeSqlControl.LocalLogger.Error($"无法连接到 RabbitMQ 服务器，请检查配置：" + ex.Message);
                    throw;
                }
            });

            services.AddScoped<IMessageService, MessageService>();

        }

    }
}
