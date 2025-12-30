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
using WebApplication1.DatabaseTables;
using WebApplication1.Helper;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    //[NoLog]
    public class RoboticArmController : ControllerBase
    {

        [HttpGet]
        [NoLog]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public RoboticArmResponse Get(int page, int capacity, string select = "")
        {
            RoboticArmResponse response = new()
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
                long tempLong = freeSqlControl.SelectCountAsync<RoboticArm>(a => a.RobotCode.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<RoboticArm> tempList =
                freeSqlControl.SelectAsync<RoboticArm>(page, capacity, a => a.RobotCode.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    RoboticArm tempTableFirst = tempList.First();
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
        public RoboticArmResponse Delete(RoboticArmRequest request)
        {
            RoboticArmResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<RoboticArm> tempList =
                freeSqlControl.SelectAsync<RoboticArm>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                RoboticArm tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                RoboticArm SqlResult = tempTableFirst.Delete().Result;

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
        public RoboticArmResponse Put(RoboticArmRequest request)
        {
            RoboticArmResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<RoboticArm> tempList =
                freeSqlControl.SelectAsync<RoboticArm>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                RoboticArm tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                RoboticArm tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                RoboticArm SqlResult = tampChange.Update().Result;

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
        public RoboticArmResponse Post(RoboticArmRequest request)
        {
            RoboticArmResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                RoboticArm SqlResult = request.Temp.Insert().Result;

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

    public class RoboticArmResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<RoboticArm> TempList { get; set; }
    }


    public class RoboticArmRequest : GeneralRequestBase
    {
        public RoboticArm Temp { get; set; }
    }


















}
