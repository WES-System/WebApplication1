using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Text;
using WebApplication1.Background;

namespace ShippingMode.Server.Start.Extensions
{
    public static class RedisCacheSetup
    {
        public static void AddRedisCacheSetup(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = ConfigurationOptions.Parse(sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>()["Redis:ConnectionString"]);
                config.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(config);
            });

            services.AddSingleton<IRedisCacheService, RedisCacheService>();
        }

    }
}
