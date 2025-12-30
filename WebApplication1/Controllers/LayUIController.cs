using Autho.JWT.Controllers;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ShippingMode.Server.IService;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebApplication1.Background;

namespace ShippingMode.Server.Start.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [NoLog]
    public class LayUIController : ControllerBase
    {
        private readonly IConfiguration.IUtils _utils;
        private readonly ITask1Service _task1Service;
        private readonly ITask2Service _task2Service;
        private readonly ITask3Service _task3Service;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        public LayUIController(IConfiguration.IUtils utils, ITask1Service task1Service, ITask2Service task2Service, ITask3Service task3Service)
        {
            _utils = utils;
            _task1Service = task1Service;
            _task2Service = task2Service;
            _task3Service = task3Service;
        }

        [HttpGet]
        [Route("State")]
        public string State(string username, string password)
        {

            Thread.Sleep(100);
            return "{\"State\":\"True\"}";
        }

        [HttpPost]
        [Route("State")]
        public IActionResult WESState(GetMenuRequest request)
        {

            if (!string.IsNullOrWhiteSpace(request.Username) && !string.IsNullOrWhiteSpace(request.Password))
            {
                var getrequest = new GetMenuRequest
                {
                    Username = "WESState",
                    Password = "APIState"
                };
                return Ok(getrequest);
            }
            else
            {
                return NoContent();
            }
        }

        [HttpPost]
        [Route("States")]
        public IActionResult States(string username, string password)
        {

            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                var request = new GetMenuRequest
                {
                    Username = "WESState",
                    Password = "APIState"
                };
                //FreeSqlControl.LocalLogger.Info($"监控软件运行中。。。");
                return Ok(request);
            }
            else
            {
                //FreeSqlControl.LocalLogger.Error($"监控软件运行失败。。。");
                return NoContent();
            }
        }

        [HttpPost]
        [Route("login")]
        public IActionResult Login([FromForm]string username, [FromForm]string password)
        {
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                var request = new GetMenuRequest
                {
                    Username = "username",
                    Password = "password"
                };
                return Ok(request);
            }
            else
            {
                return NoContent();
            }

        }

        /// <summary>
        /// 获取所有任务的状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetAllTaskStatus")]
        public async Task<IActionResult> GetAllTaskStatus()
        {
            try
            {
                var task1Status = await IsTaskRunning(_task1Service);
                var task2Status = await IsTaskRunning(_task2Service);
                var task3Status = await IsTaskRunning(_task3Service);

                var taskStatuses = new Models.TaskStatus
                {
                    Task1Sataus = task1Status,
                    Task2Sataus = task2Status,
                    Task3Sataus = task3Status
                };

                FreeSqlControl.LocalLogger.Info($"监控软件，获取任务状态运行正常！");
                return Ok(taskStatuses);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"监控软件，获取任务状态时发生错误: {ex.Message}");
                return StatusCode(500, $"监控软件，获取任务状态时发生错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 根据任务状态决定是否重新启动任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RestartTasksIfNeeded")]
        public async Task<IActionResult> RestartTasksIfNeeded()
        {
            try
            {
                var taskStatusResponse = await GetAllTaskStatus();
                var objectResult = taskStatusResponse as ObjectResult;
                if (objectResult != null && objectResult.StatusCode == 200)
                {
                    var taskStatus = objectResult.Value as Models.TaskStatus;
                    if (taskStatus != null)
                    {
                        if (!taskStatus.Task1Sataus)
                        {
                            await RestartTask(_task1Service, _cancellationTokenSource.Token);
                        }
                        if (!taskStatus.Task2Sataus)
                        {
                            await RestartTask(_task2Service, _cancellationTokenSource.Token);
                        }
                        if (!taskStatus.Task3Sataus)
                        {
                            await RestartTask(_task3Service, _cancellationTokenSource.Token);
                        }
                    }
                }
                FreeSqlControl.LocalLogger.Info($"监控软件，任务检查和重启操作完成！");
                return Ok("任务检查和重启操作完成");
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"监控软件，重启任务时发生错误: {ex.Message}");
                return StatusCode(500, $"监控软件，重启任务时发生错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 判断任务是否正在运行
        /// </summary>
        /// <param name="taskService"></param>
        /// <returns></returns>
        private async Task<bool> IsTaskRunning(ITaskService taskService)
        {
            try
            {
                // 这里可以添加更复杂的逻辑来判断任务是否正在运行
                // 例如，检查任务是否已经启动且未完成
                // 目前假设任务启动后会持续运行，直到取消
                var task = Task.Run(() => taskService.RunTaskAsync(_cancellationTokenSource.Token));
                return !task.IsCompleted && !task.IsCanceled && !task.IsFaulted;
            }
            catch (Exception)
            {
                return false;
            }
        }


        private async Task RestartTask(ITaskService taskService, CancellationToken cancellationToken)
        {
            try
            {
                await taskService.RunTaskAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"监控软件，重启任务时发生异常: {ex.Message}");
            }
        }


    }
}
