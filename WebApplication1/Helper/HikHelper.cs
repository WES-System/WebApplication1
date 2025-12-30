using Autho.JWT.Controllers;
using FreeSqlHostingUtils;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public class HikHelper
    {
        private readonly string _createAGVTaskURL = $"/rcs/rtas/api/robot/controller/task/submit";
        private readonly string _queryTaskStatusURL = $"/rcs/rtas/api/robot/controller/task/query";
        private readonly string _cancelAGVTaskURL = $"/rcs/rtas/api/robot/controller/task/cancel";
        

        public HikHelper(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        /// <summary>
        /// 访问RCS2000 创建AGV任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<TaskResponse> CreatAGVTask(TaskRequest request)
        {
            try
            {
                string url = Configuration.GetConnectionString("BaseURL") + _createAGVTaskURL;
                string requestStr = JsonConvert.SerializeObject(request);
                FreeSqlControl.LocalLogger.Info("创建AGV任务请求：" + requestStr);
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                string responseStr = await HttpHelper.HttpRequest(url, "Post", requestStr);
                stopwatch.Stop();
                double seconds = stopwatch.Elapsed.TotalSeconds;
                FreeSqlControl.LocalLogger.Info($"创建AGV任务执行时间：{seconds}s！");
                FreeSqlControl.LocalLogger.Info("创建AGV任务响应：" + responseStr);
                return JsonConvert.DeserializeObject<TaskResponse>(responseStr);
            }
            catch (Exception e)
            {
                FreeSqlControl.LocalLogger.Error("创建AGV任务错误：" + e.Message);
                return new TaskResponse()
                {
                    code = "404",
                    message = e.Message,
                    data = new ResponseData()
                    {
                        robotTaskCode = request.robotTaskCode
                    }
                };
            }
        }

        /// <summary>
        /// 取消任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TaskResponse> CancelAGVTask(CancelRequest request)
        {
            try
            {
                string url = Configuration.GetConnectionString("BaseURL") + _cancelAGVTaskURL;
                string requestStr = JsonConvert.SerializeObject(request);
                FreeSqlControl.LocalLogger.Info("取消AGV任务请求：" + requestStr);
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                string responseStr = await HttpHelper.HttpRequest(url, "Post", requestStr);
                stopwatch.Stop();
                double seconds = stopwatch.Elapsed.TotalSeconds;
                FreeSqlControl.LocalLogger.Info($"取消AGV任务执行时间：{seconds}s！");
                FreeSqlControl.LocalLogger.Info("取消AGV任务响应：" + responseStr);
                return JsonConvert.DeserializeObject<TaskResponse>(responseStr);
            }
            catch (Exception e)
            {
                return new TaskResponse()
                {
                    code = "404",
                    message = e.Message,
                    data = new ResponseData()
                    {
                        robotTaskCode = request.robotTaskCode
                    }
                };
            }
        }

        /// <summary>
        /// 查询AGv任务状态
        /// </summary>
        /// <returns></returns>
        public async Task<QueryResponse> QueryAGVTaskStatus(QueryRequest request)
        {
            try
            {
                string url = Configuration.GetConnectionString("BaseURL") + _queryTaskStatusURL;
                string requestStr = JsonConvert.SerializeObject(request);
                FreeSqlControl.LocalLogger.Info("查询AGV任务请求：" + requestStr);
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                string responseStr = await HttpHelper.HttpRequest(url, "Post", requestStr);
                stopwatch.Stop();
                double seconds = stopwatch.Elapsed.TotalSeconds;
                FreeSqlControl.LocalLogger.Info($"查询AGV任务执行时间：{seconds}s！");
                FreeSqlControl.LocalLogger.Info("查询AGV任务响应：" + responseStr);
                return JsonConvert.DeserializeObject<QueryResponse>(responseStr);
            }
            catch (Exception e)
            {
                return new QueryResponse()
                {
                    code = "404",
                    message = e.Message,
                    data = new QueryResponseData()
                    {
                        robotTaskCode = "任务创建异常"
                    }
                };
            }
        }

    }
}
