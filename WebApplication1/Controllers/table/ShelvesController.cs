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

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 扫码获取当前信息
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    [NoLog]
    public class ShelvesController : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public ShelvesResponse Get(int page, int capacity, string select = "")
        {
            ShelvesResponse response = new()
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

                //long tempLong = freeSqlControl.SelectCountAsync<ShelvesTable>(a => a.Shelfs.Contains(select)).Result;
                //int tempCount = Convert.ToInt32(tempLong);
                //response.ListCount = tempCount;

                //List<ShelvesTable> tempList =
                //freeSqlControl.SelectAsync<ShelvesTable>(page, capacity, a => a.Shelfs.Contains(select)).Result;
                //if (tempList.Count > 0)
                //{
                //    ShelvesTable tempTableFirst = tempList.First();
                //    if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                //    {
                //        response.Message = tempTableFirst.Error.Message;
                //        return response;
                //    }
                //}

                //response.TempList = tempList;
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
        public ShelvesResponse Delete(ShelvesRequest request)
        {
            ShelvesResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //List<ShelvesTable> tempList =
                //freeSqlControl.SelectAsync<ShelvesTable>(a => a.Id == request.Temp.Id).Result;
                //if (tempList.Count != 1)
                //{
                //    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                //    return response;
                //}

                //ShelvesTable tempTableFirst = tempList.First();
                //if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{tempTableFirst.Error}";
                //    return response;
                //}

                //ShelvesTable SqlResult = tempTableFirst.Delete().Result;

                //if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{"数据准备表"}，删除失败";
                //    return response;
                //}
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
        public ShelvesResponse Put(ShelvesRequest request)
        {
            ShelvesResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //List<ShelvesTable> tempList =
                //freeSqlControl.SelectAsync<ShelvesTable>(a => a.Id == request.Temp.Id).Result;
                //if (tempList.Count != 1)
                //{
                //    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                //    return response;
                //}

                //ShelvesTable tempTableFirst = tempList.First();
                //if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{tempTableFirst.Error}";
                //    return response;
                //}

                //ShelvesTable tampChange = request.Temp;
                //tampChange.Id = tempTableFirst.Id;
                //tampChange.Version = tempTableFirst.Version;
                //tampChange.State = tempTableFirst.State;

                //ShelvesTable SqlResult = tampChange.Update().Result;

                //if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{"数据准备表"}，更新失败";
                //    return response;
                //}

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
        public ShelvesResponse Post(ShelvesRequest request)
        {
            ShelvesResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //ShelvesTable SqlResult = request.Temp.Insert().Result;

                //if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{"数据准备表"}，新增失败";
                //    return response;
                //}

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

    public class ShelvesResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        //public List<ShelvesTable> TempList { get; set; }
    }


    public class ShelvesRequest : GeneralRequestBase
    {
        //public ShelvesTable Temp { get; set; }
    }


















}
