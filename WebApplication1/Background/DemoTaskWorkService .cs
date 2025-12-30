using Autho.JWT.Controllers;
using AutoMapper;
using FreeSqlHostingUtils;
using Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebApplication1.DatabaseTables;
using WebApplication1.Other;

namespace WebApplication1.Background
{
    public class DemoTaskWorkService : BackgroundService
    {
        public DemoTaskWorkService(IConfiguration configuration, IMapper mapper, IServiceProvider serviceProvider)
        {
            _mapper = mapper;
            Configuration = configuration;
            common = new Common();
            RCS2000 = new HikHelper(Configuration);
            _serviceProvider = serviceProvider;
        }
        private readonly IMapper _mapper;
        public IConfiguration Configuration { get; }
        private readonly IServiceProvider _serviceProvider;

        public HikHelper RCS2000;
        public Common common;
        /// <summary>
        /// 任务执行
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        public async Task TaskWorkAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("Background service is starting...");
            FreeSqlControl.LocalLogger.Info("Background service is starting...");
            // 启动多个任务并行运行
            var taskList = new List<Task>
            {   
                StartTask1Async(stoppingToken),
                StartTask2Async(stoppingToken),
                //StartTask3Async(stoppingToken)
            };

            // 等待所有任务完成（理论上这些任务会一直运行）
            await Task.WhenAll(taskList);
            FreeSqlControl.LocalLogger.Info("Background service is stop...");

            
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

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("DemoBackgroundService is starting...");
            FreeSqlControl.LocalLogger.Info("Background service is starting...");
            // 为每个任务创建并行任务列表
            var taskList = new List<Task>
            {
                StartTask1Async(stoppingToken),
                StartTask2Async(stoppingToken),
                //StartTask3Async(stoppingToken)
            };

            // 等待所有任务完成（实际上任务会始终运行，直到终止）
            await Task.WhenAll(taskList);

            FreeSqlControl.LocalLogger.Info("Background service is stop...");
        }
    }
}
