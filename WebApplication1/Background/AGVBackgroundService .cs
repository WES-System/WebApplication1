using FreeSqlHostingUtils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace WebApplication1.Background
{
    public class AGVBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public AGVBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            FreeSqlControl.LocalLogger.Info($"DemoBackgroundService service is starting...");
            // 为每个任务创建并行任务列表
            var taskList = new List<Task>
            {
                StartTask1Async(CancellationToken.None),
                StartTask2Async(CancellationToken.None),
                StartTask3Async(CancellationToken.None)
            };

            try
            {
                // 等待应用程序关闭信号
                await Task.Delay(-1, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // 应用程序正在关闭，取消所有任务
                foreach (var task in taskList)
                {
                    if (!task.IsCompleted)
                    {
                        if (task == taskList[0])
                        {
                            FreeSqlControl.LocalLogger.Error($"DemoBackgroundService Task1 被取消！");
                        }
                        else if (task == taskList[1])
                        {
                            FreeSqlControl.LocalLogger.Error($"DemoBackgroundService Task2 被取消！");
                        }
                        else if (task == taskList[2])
                        {
                            FreeSqlControl.LocalLogger.Error($"DemoBackgroundService Task3 被取消！");
                        }
                        else
                        {
                            FreeSqlControl.LocalLogger.Error($"DemoBackgroundService 被取消！");
                        }

                    }
                }
            }
            try
            {
                await Task.WhenAll(taskList);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"等待所有任务完成时发生异常: {ex.Message}", ex);
            }
            FreeSqlControl.LocalLogger.Info($"DemoBackgroundService service is stop...");
        }

        private async Task StartTask1Async(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var task1Service = scope.ServiceProvider.GetRequiredService<ITask1Service>();
            try
            {
                await task1Service.RunTaskAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Task1 运行时发生异常: {ex.Message}", ex);
            }
        }

        private async Task StartTask2Async(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var task2Service = scope.ServiceProvider.GetRequiredService<ITask2Service>();
            try
            {
                await task2Service.RunTaskAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Task2 运行时发生异常: {ex.Message}", ex);
            }
        }

        private async Task StartTask3Async(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var task3Service = scope.ServiceProvider.GetRequiredService<ITask3Service>();
            try
            {
                await task3Service.RunTaskAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Task3 运行时发生异常: {ex.Message}", ex);
            }
        }
    }

}
