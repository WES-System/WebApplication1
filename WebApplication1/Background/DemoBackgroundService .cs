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
    public class DemoBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public DemoBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            FreeSqlControl.LocalLogger.Info($"Background service is starting...");
            // 为每个任务创建并行任务列表
            var taskList = new List<Task>
            {
                StartTask1Async(stoppingToken),
                StartTask2Async(stoppingToken),
                //StartTask3Async(stoppingToken)
            };

            await Task.WhenAll(taskList);
            FreeSqlControl.LocalLogger.Info($"Background service is stop...");
        }

        private async Task StartTask1Async(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var task1Service = scope.ServiceProvider.GetRequiredService<ITask1Service>();
            await task1Service.RunTaskAsync(stoppingToken);
        }

        private async Task StartTask2Async(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var task2Service = scope.ServiceProvider.GetRequiredService<ITask2Service>();
            await task2Service.RunTaskAsync(stoppingToken);
        }

        private async Task StartTask3Async(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var task3Service = scope.ServiceProvider.GetRequiredService<ITask3Service>();
            await task3Service.RunTaskAsync(stoppingToken);
        }
    }

}
