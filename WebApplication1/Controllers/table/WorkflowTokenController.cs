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
    /// 
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    [NoLog]
    public class WorkflowTokenController : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public WorkflowTokenResponse Get(int page, int capacity, string select = "")
        {
            WorkflowTokenResponse response = new()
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

                //long tempLong = freeSqlControl.SelectCountAsync<WorkflowTokenTable>(a => a.WorkflowToken.Contains(select)).Result;
                //int tempCount = Convert.ToInt32(tempLong);
                //response.ListCount = tempCount;

                //List<WorkflowTokenTable> tempList =
                //freeSqlControl.SelectAsync<WorkflowTokenTable>(page, capacity, a => a.WorkflowToken.Contains(select)).Result;
                //if (tempList.Count > 0)
                //{
                //    WorkflowTokenTable tempTableFirst = tempList.First();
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
        public WorkflowTokenResponse Delete(WorkflowTokenRequest request)
        {
            WorkflowTokenResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //List<WorkflowTokenTable> tempList =
                //freeSqlControl.SelectAsync<WorkflowTokenTable>(a => a.Id == request.Temp.Id).Result;
                //if (tempList.Count != 1)
                //{
                //    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                //    return response;
                //}

                //WorkflowTokenTable tempTableFirst = tempList.First();
                //if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{tempTableFirst.Error}";
                //    return response;
                //}

                //WorkflowTokenTable SqlResult = tempTableFirst.Delete().Result;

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
        public WorkflowTokenResponse Put(WorkflowTokenRequest request)
        {
            WorkflowTokenResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //List<WorkflowTokenTable> tempList =
                //freeSqlControl.SelectAsync<WorkflowTokenTable>(a => a.Id == request.Temp.Id).Result;
                //if (tempList.Count != 1)
                //{
                //    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                //    return response;
                //}

                //WorkflowTokenTable tempTableFirst = tempList.First();
                //if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{tempTableFirst.Error}";
                //    return response;
                //}

                //WorkflowTokenTable tampChange = request.Temp;
                //tampChange.Id = tempTableFirst.Id;
                //tampChange.Version = tempTableFirst.Version;
                //tampChange.State = tempTableFirst.State;

                //WorkflowTokenTable SqlResult = tampChange.Update().Result;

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
        public WorkflowTokenResponse Post(WorkflowTokenRequest request)
        {
            WorkflowTokenResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //WorkflowTokenTable SqlResult = request.Temp.Insert().Result;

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

    public class WorkflowTokenResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        //public List<WorkflowTokenTable> TempList { get; set; }
    }


    public class WorkflowTokenRequest : GeneralRequestBase
    {
        //public WorkflowTokenTable Temp { get; set; }
    }


















}
