using Newtonsoft.Json;
using ShippingMode.Server.IConfiguration;
using ShippingMode.Server.IService;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.Service
{
    public class HikHelper : IHikHelper
    {
        private readonly IConfiguration.IConfiguration _configuration;
        private readonly IHttpService _httpService;
        private readonly string _baseUrl;

        private readonly string _createAGVTaskURL = "/rcs/rtas/api/robot/controller/task/submit";
        private readonly string _queryTaskStatusURL = "/rcs/rtas/api/robot/controller/task/query";
        private readonly string _cancelAGVTaskURL = "/rcs/rtas/api/robot/controller/task/modify";

        public HikHelper(IHttpService httpService, IConfiguration.IConfiguration configuration)
        {
            _httpService = httpService;
            _baseUrl = configuration.Read("BaseURL");
        }

        /// <summary>
        /// 访问RCS2000 创建AGV任务
        /// </summary>
        public async Task<TaskResponse> CreatAGVTaskAsync(TaskRequest request)
        {
            try
            {
                //_logger.LogInformation("创建AGV任务请求: {Request}", JsonConvert.SerializeObject(request));
                var url = $"{_baseUrl}{_createAGVTaskURL}";
                var response = await _httpService.PostAsync<TaskRequest, TaskResponse>(url, request);
                //_logger.LogInformation("创建AGV任务响应: {Response}", JsonConvert.SerializeObject(response));
                return response;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "创建AGV任务错误");
                return new TaskResponse
                {
                    code = "404",
                    message = ex.Message,
                    data = new ResponseData
                    {
                        robotTaskCode = request.robotTaskCode
                    }
                };
            }
        }

        /// <summary>
        /// 取消任务
        /// </summary>
        public async Task<TaskResponse> CancelAGVTaskAsync(CancelRequest request)
        {
            try
            {
                //_logger.LogInformation("取消AGV任务请求: {Request}", JsonConvert.SerializeObject(request));
                var url = $"{_baseUrl}{_cancelAGVTaskURL}";
                var response = await _httpService.PostAsync<CancelRequest, TaskResponse>(url, request);
                //_logger.LogInformation("取消AGV任务响应: {Response}", JsonConvert.SerializeObject(response));
                return response;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "取消AGV任务错误");
                return new TaskResponse
                {
                    code = "404",
                    message = ex.Message,
                    data = new ResponseData
                    {
                        robotTaskCode = request.robotTaskCode
                    }
                };
            }
        }

        /// <summary>
        /// 查询AGv任务状态
        /// </summary>
        public async Task<QueryResponse> QueryAGVTaskStatusAsync(QueryRequest request)
        {
            try
            {
                //_logger.LogInformation("查询AGV任务状态请求: {Request}", JsonConvert.SerializeObject(request));
                var url = $"{_baseUrl}{_queryTaskStatusURL}";
                var response = await _httpService.PostAsync<QueryRequest, QueryResponse>(url, request);
                //_logger.LogInformation("查询AGV任务状态响应: {Response}", JsonConvert.SerializeObject(response));
                return response;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "查询AGV任务状态错误");
                return new QueryResponse
                {
                    code = "404",
                    message = ex.Message,
                    data = new QueryResponseData
                    {
                        robotTaskCode = "任务创建异常"
                    }
                };
            }
        }
    }
}
