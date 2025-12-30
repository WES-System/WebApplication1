using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShippingMode.Server.Models;
using WebApplication1.Background;
using WebApplication1.DatabaseTables;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// AGV任务表
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    //[NoLog]
    public class InboundRecordController : ControllerBase
    {
        private readonly IRedisCacheService _redisCache;
        public InboundRecordController(IRedisCacheService redisCache)
        {
            _redisCache = redisCache;
        }

        [HttpGet]
        [NoLog]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public InboundRecordResponse Get(int page, int capacity, string select = "")
        {
            InboundRecordResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (select == null)
                {
                    select = "";
                }
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                long tempLong = freeSqlControl.SelectCountAsync<InboundRecord>(a => a.RecordNo.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<InboundRecord> tempList =
                freeSqlControl.SelectDescAsync<InboundRecord>(page, capacity, a => a.RecordNo.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    InboundRecord tempTableFirst = tempList.First();
                    if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                    {
                        response.Message = tempTableFirst.Error.Message;
                        return response;
                    }
                }

                response.TempList = tempList;
                response.Result = ResultEnum.Yes;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }


        }

        [HttpDelete]
        public async Task<InboundRecordResponse> Delete(InboundRecordRequest request)
        {
            InboundRecordResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<InboundRecord> tempList =
                freeSqlControl.SelectAsync<InboundRecord>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                InboundRecord tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                InboundRecord SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，删除失败";
                    return response;
                }
                await InvalidateProcessingTasksCacheAsync();
                response.Result = ResultEnum.Yes;
                response.Message = $"{"数据准备表"}，删除成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPut]
        public async Task<InboundRecordResponse> Put(InboundRecordRequest request)
        {
            InboundRecordResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<InboundRecord> tempList =
                freeSqlControl.SelectAsync<InboundRecord>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                InboundRecord tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                InboundRecord tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                InboundRecord SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，更新失败";
                    return response;
                }
                await InvalidateProcessingTasksCacheAsync();
                response.Result = ResultEnum.Yes;
                response.Message = $"{"数据准备表"}，更新成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPost]
        public async Task<InboundRecordResponse> Post(InboundRecordRequest request)
        {
            InboundRecordResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                
                InboundRecord SqlResult = request.Temp.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，新增失败";
                    return response;
                }
                await InvalidateProcessingTasksCacheAsync();
                response.Result = ResultEnum.Yes;
                response.Message = $"{"数据准备表"}，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        private async Task InvalidateProcessingTasksCacheAsync()
        {
            const string cacheKey = CacheKeys.ProcessingAGVTasks;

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

    public class InboundRecordResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<InboundRecord> TempList { get; set; }
    }

    

    public class InboundRecordRequest : GeneralRequestBase
    {
        public InboundRecord Temp { get; set; }
    }

}
