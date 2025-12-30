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
    /// 地码表
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    //[NoLog]
    public class FloorCodeController : ControllerBase
    {
        private readonly IRedisCacheService _redisCache;

        public FloorCodeController(IRedisCacheService redisCache)
        {
            _redisCache = redisCache;
        }
        [HttpGet]
        [NoLog]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public FloorCodeResponse Get(int page, int capacity, string select = "")
        {
            FloorCodeResponse response = new()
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

                long tempLong = freeSqlControl.SelectCountAsync<FloorCode>(a => a.Geocode.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<FloorCode> tempList =
                freeSqlControl.SelectAsync<FloorCode>(page, capacity, a => a.Geocode.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    FloorCode tempTableFirst = tempList.First();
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
        public async Task<FloorCodeResponse> Delete(FloorCodeRequest request)
        {
            FloorCodeResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<FloorCode> tempList =
                freeSqlControl.SelectAsync<FloorCode>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"AGV型号表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                FloorCode tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                FloorCode SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"AGV型号表"}，删除失败";
                    return response;
                }
                await InvalidateUserCacheAsync();
                response.Result = ResultEnum.Yes;
                response.Message = $"{"AGV型号表"}，删除成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPut]
        public async Task<FloorCodeResponse> Put(FloorCodeRequest request)
        {
            FloorCodeResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<FloorCode> tempList =
                freeSqlControl.SelectAsync<FloorCode>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"AGV型号表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                FloorCode tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                FloorCode tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                FloorCode SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"AGV型号表"}，更新失败";
                    return response;
                }
                await InvalidateUserCacheAsync();
                response.Result = ResultEnum.Yes;
                response.Message = $"{"AGV型号表"}，更新成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPost]
        public async Task<FloorCodeResponse> Post(FloorCodeRequest request)
        {
            FloorCodeResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                long tempLong = freeSqlControl.SelectCountAsync<WebApplication1.DatabaseTables.FloorCode>(a => a.Geocode == request.Temp.Geocode).Result;
                if (tempLong >= 1)
                {
                    response.Message = $"当前型号数据已经存在";
                    return response;

                }
                FloorCode SqlResult = request.Temp.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"AGV型号表"}，新增失败";
                    return response;
                }
                await InvalidateUserCacheAsync();
                response.Result = ResultEnum.Yes;
                response.Message = $"{"AGV型号表"}，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        private async Task InvalidateUserCacheAsync()
        {
            const string cacheKey = CacheKeys.AGVModels;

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

        [HttpGet("shelves")]
        [NoLog]
        public FloorCodeWithShelvesResponse GetFloorCodeShelves(long floorCodeId = 0, string geocode = "")
        {
            FloorCodeWithShelvesResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 验证参数
                if (floorCodeId == 0 && string.IsNullOrWhiteSpace(geocode))
                {
                    response.Message = "必须提供地码ID或地码编码";
                    return response;
                }

                FloorCode floorCode = null;
                List<FloorCode> floorCodeList;

                // 根据地码ID或编码获取地码
                if (floorCodeId != 0)
                {
                    floorCodeList = freeSqlControl.SelectAsync<FloorCode>(a => a.Id == floorCodeId).Result;
                }
                else
                {
                    floorCodeList = freeSqlControl.SelectAsync<FloorCode>(a => a.Geocode == geocode).Result;
                }

                if (floorCodeList.Count == 0)
                {
                    response.Message = "未找到对应的地码";
                    return response;
                }

                floorCode = floorCodeList.First();
                if (floorCode.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = floorCode.Error.Message;
                    return response;
                }

                // 获取该地码的所有货架
                List<RuninShelf> shelves = freeSqlControl.SelectAsync<RuninShelf>(a => a.ParentId == floorCode.Id).Result;
                if (shelves.Count > 0 && shelves.First().Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = shelves.First().Error.Message;
                    return response;
                }

                response.FloorCode = floorCode;
                response.Shelves = shelves;
                response.Result = ResultEnum.Yes;
                response.Message = "获取货架成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }
    }

    public class FloorCodeResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<FloorCode> TempList { get; set; }
    }

    public class FloorCodeWithShelvesResponse : GeneralResponseBase
    {
        public FloorCode FloorCode { get; set; }
        public List<RuninShelf> Shelves { get; set; }
    }

    public class FloorCodeRequest : GeneralRequestBase
    {
        public FloorCode Temp { get; set; }
    }

}
