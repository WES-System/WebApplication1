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
using ShippingMode.Server.IConfiguration;
using ShippingMode.Server.Models;
using WebApplication1.Background;
using WebApplication1.DatabaseTables;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    //[NoLog]
    public class UserController : ControllerBase
    {
        public UserController(IUtils utils, IRedisCacheService redisCache)
        {
            _utils = utils;
            _redisCache = redisCache;
        }

        private readonly IRedisCacheService _redisCache;
        IUtils _utils;

        [HttpGet]
        [NoLog]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public UserResponse Get(int page, int capacity, string select = "")
        {
            UserResponse response = new()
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

                long tempLong = freeSqlControl.SelectCountAsync<User>(a => a.Username.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<User> tempList =
                freeSqlControl.SelectAsync<User>(page, capacity, a => a.Username.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    User tempTableFirst = tempList.First();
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
        public UserResponse Delete(UserRequest request)
        {
            UserResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<User> tempList =
                freeSqlControl.SelectAsync<User>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"用户表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                User tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                User SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"用户表"}，删除失败";
                    return response;
                }
                InvalidateProcessingTasksCacheAsync(tempTableFirst.Username);
                InvalidateMenuCacheAsync(tempTableFirst.Username);
                response.Result = ResultEnum.Yes;
                response.Message = $"{"用户表"}，删除成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPut]
        public UserResponse Put(UserRequest request)
        {
            UserResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<User> tempList =
                freeSqlControl.SelectAsync<User>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"用户表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                User tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                User tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Password = _utils.GetMD5Str(request.Temp.Password, request.Temp.Password);
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                User SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"用户表"}，更新失败";
                    return response;
                }
                InvalidateProcessingTasksCacheAsync(tampChange.Username);
                InvalidateMenuCacheAsync(tempTableFirst.Username);
                response.Result = ResultEnum.Yes;
                response.Message = $"{"用户表"}，更新成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPost]
        public UserResponse Post(UserRequest request)
        {
            UserResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                List<User> tempList =
                freeSqlControl.SelectAsync<User>(a => a.Username == request.Temp.Username).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"用户名已经存在"},查询数量为{tempList.Count}";
                    return response;
                }

                User tampChange = request.Temp;
                tampChange.Id = tampChange.Id;
                tampChange.Username = tampChange.Username;
                tampChange.Password = _utils.GetMD5Str(tampChange.Password, request.Temp.Password);
                

                User SqlResult = tampChange.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"用户表"}，新增失败";
                    return response;
                }
                InvalidateProcessingTasksCacheAsync(tampChange.Username);
                InvalidateMenuCacheAsync(tampChange.Username);
                response.Result = ResultEnum.Yes;
                response.Message = $"{"用户表"}，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        private async Task InvalidateProcessingTasksCacheAsync(string username)
        {
            string cacheKey = $"{CacheKeys.cachePwdKeyPrefix}{username}";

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
        private async Task InvalidateMenuCacheAsync(string menu)
        {
            string cacheKey = $"{CacheKeys.cacheKeyPrefix}{menu}";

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

    public class UserResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<User> TempList { get; set; }
    }

    

    public class UserRequest : GeneralRequestBase
    {
        public User Temp { get; set; }
    }


}
