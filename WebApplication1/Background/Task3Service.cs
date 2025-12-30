using Autho.JWT.Controllers;
using AutoMapper;
using FreeSqlHostingUtils;
using Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebApplication1.DatabaseTables;
using WebApplication1.Other;

namespace WebApplication1.Background
{
    public class Task3Service : ITask3Service
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IRedisCacheService _redisCache;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(2);
        public Task3Service(IConfiguration configuration, IMapper mapper, IRedisCacheService redisCache)
        {
            _mapper = mapper;
            _configuration = configuration;
            _redisCache = redisCache;
        }

        /// <summary>
        /// 变更等待AGV任务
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
                    FreeSqlControl.LocalLogger.Info($"Task3Service is starting...");



                    var intervalSeconds = GetTaskInterval("IntervalInSeconds3");
                    FreeSqlControl.LocalLogger.Info($"Task3Service完成一轮监控，等待下次执行");
                    await Task.Delay(TimeSpan.FromMinutes(intervalSeconds));
                }
                catch (OperationCanceledException)
                {
                    FreeSqlControl.LocalLogger.Info("Task3Service被取消");
                }
                catch (Exception ex)
                {
                    FreeSqlControl.LocalLogger.Error("Task3Service运行时发生异常，AGV自动任务变更错误：" + ex.Message);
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


        /// <summary>
        /// 任务列表缓存
        /// </summary>
        /// <returns></returns>
        private async Task InvalidateProcessingTasksCacheAsync()
        {
            const string cacheKey = CacheKeys.WaitingAGVTasks;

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
