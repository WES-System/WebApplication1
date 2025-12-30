using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    [NoLog]
    public class Log4NetController : ControllerBase
    {
        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public Log4NetResponse Get(int page, int capacity, string select = "", string timeStart = "", string timeEnd = "")
        {
            Log4NetResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                if (select == null)
                {
                    select = "";
                }

                long tempLong;
                List<Log4NetTable> tempList;
                if (timeStart != null && timeEnd != null)
                {
                    DateTime dateTimeS;
                    DateTime dateTimeE;
                    DateTime.TryParse(timeStart, null, DateTimeStyles.RoundtripKind, out dateTimeS);
                    DateTime.TryParse(timeEnd, null, DateTimeStyles.RoundtripKind, out dateTimeE);
                    DateTime startlocalTime = dateTimeS.ToLocalTime();
                    DateTime endlocalTime = dateTimeE.ToLocalTime();
                    tempLong = freeSqlControl.SelectCountAsync<Log4NetTable>(a => a.Interface.Contains(select) && a.CreateTime.Between(startlocalTime, endlocalTime)).Result;
                    response.ListCount = Convert.ToInt32(tempLong);
                    tempList =
                    freeSqlControl.SelectDescAsync<Log4NetTable>(page, capacity, a => a.Interface.Contains(select) && a.CreateTime.Between(startlocalTime, endlocalTime)).Result;
                }
                else
                {
                    tempLong = freeSqlControl.SelectCountAsync<Log4NetTable>(a => a.Interface.Contains(select)).Result;
                    response.ListCount = Convert.ToInt32(tempLong);
                    tempList =
                    freeSqlControl.SelectDescAsync<Log4NetTable>(page, capacity, a => a.Interface.Contains(select)).Result;
                }
                if (tempList.Count > 0)
                {
                    Log4NetTable tempTableFirst = tempList.First();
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
        public Log4NetResponse Delete(Log4NetRequest request)
        {
            Log4NetResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<Log4NetTable> tempList =
                freeSqlControl.SelectAsync<Log4NetTable>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                Log4NetTable tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                Log4NetTable SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，删除失败";
                    return response;
                }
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
        public Log4NetResponse Put(Log4NetRequest request)
        {
            Log4NetResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<Log4NetTable> tempList =
                freeSqlControl.SelectAsync<Log4NetTable>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                Log4NetTable tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                Log4NetTable tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                Log4NetTable SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，更新失败";
                    return response;
                }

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
        public Log4NetResponse Post(Log4NetRequest request)
        {
            Log4NetResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                Log4NetTable SqlResult = request.Temp.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，新增失败";
                    return response;
                }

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
    }

    public class Log4NetResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<Log4NetTable> TempList { get; set; }
    }


    public class Log4NetRequest : GeneralRequestBase
    {
        public Log4NetTable Temp { get; set; }
    }


















}
