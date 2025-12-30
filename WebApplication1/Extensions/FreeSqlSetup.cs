using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Start.Extensions
{
    public static class FreeSqlSetup
    {
        public static void AddFreeSqlSetup(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            // 配置连接字符串
            //var config = ConfigurationOptions.Parse(sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>()["Redis:ConnectionString"]);

            //string connectionString = Configuration.GetConnectionString("PostgreSQL");

            // 使用 ObjectPool 提升性能（推荐）
            //IFreeSql fsql = new FreeSql.FreeSqlBuilder()
            //    .UseConnectionString(FreeSql.DataType.PostgreSQL, connectionString)
            //    .UseAutoSyncStructure(false) // 上线后建议关闭，用 migrations
            //    .UseNoneCommandParameter(true) // 提升性能（可选）
            //    .UseMonitorCommand(
            //        cmd => System.Console.WriteLine($"SQL: {cmd.CommandText}")
            //    )
            //    .Build();

            // 【关键】注册 IFreeSql 到 DI（单例）
            //services.AddSingleton<IFreeSql>(fsql);

            // 注册仓储（泛型仓储）
            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        }
    }
}
