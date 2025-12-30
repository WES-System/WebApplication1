using Autho.JWT.Controllers;
using AutoMapper;
using FreeSqlHostingUtils;
using Helpers;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebApplication1.DatabaseTables;
using WebApplication1.Other;

namespace WebApplication1.Background
{
    public class Task1Service : ITask1Service
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly HikHelper RCS2000;
        private readonly IRedisCacheService _redisCache;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(2);
        private readonly TimeSpan _cacheTime = TimeSpan.FromHours(2);
        public Task1Service(IConfiguration configuration, IMapper mapper, IRedisCacheService redisCache)
        {
            _mapper = mapper;
            _configuration = configuration;
            RCS2000 = new HikHelper(_configuration);
            _redisCache = redisCache;
        }

        /// <summary>
        /// 创建新AGV任务
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        public async Task RunTaskAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {

                    FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                    // 获取处理中的任务
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<FloorCode>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<ShelfLocation>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<RoboticArm>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Material>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<RuninShelf>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<InboundRecord>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<OutboundRecord>();

                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Autho.JWT.Controllers.User>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Autho.JWT.Controllers.UserRole>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Autho.JWT.Controllers.RoleMenu>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Menu>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Role>();

                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<ModelingTable>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<ModelingLableTable>();
                    //FreeSqlControl.fsql.CodeFirst.SyncStructure<Log4NetTable>();


                    var intervalSeconds = GetTaskInterval("IntervalInSeconds1");
                    await Task.Delay(TimeSpan.FromMinutes(intervalSeconds));
                    FreeSqlControl.LocalLogger.Info($"Task1Service is starting...");



                    FreeSqlControl.LocalLogger.Info($"Task1Service完成一轮监控，等待下次执行");
                }
                catch (OperationCanceledException)
                {
                    FreeSqlControl.LocalLogger.Info("Task1Service被取消");
                }
                catch (Exception ex)
                {
                    FreeSqlControl.LocalLogger.Error("Task2Service运行时发生异常，AGV自动生成任务错误：" + ex.Message);
                }
            }
        }

        /// <summary>
        /// 间隔配置
        /// </summary>
        /// <param name="configKey"></param>
        /// <returns></returns>
        private int GetTaskInterval(string configKey)
        {
            try
            {
                var value = _configuration.GetConnectionString(configKey);
                if (string.IsNullOrEmpty(value))
                {
                    FreeSqlControl.LocalLogger.Error($"配置项 {configKey} 为空，使用默认值");
                    return 2;
                }
                return Convert.ToInt32(value);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"获取任务间隔配置失败，使用默认值: {ex.Message}");
                return 2;
            }
        }

        private async Task InvalidateProcessingTasksCacheAsync()
        {
            const string cacheKey = CacheKeys.AGVTasks;

            try
            {
                FreeSqlControl.LocalLogger.Info($"使任务列表缓存失效: {cacheKey}");
                await _redisCache.DeleteAsync(cacheKey);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"使任务列表缓存失效失败: {ex.Message}", ex);
            }
        }
    }
}
