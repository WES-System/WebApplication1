using System;
using System.Collections.Generic;
using System.Linq;
using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShippingMode.Server.Models;
using WebApplication1.DatabaseTables;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 巷道控制器
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    public class RoadWayController : ControllerBase
    {
        [HttpGet]
        [NoLog]
        public RoadWayResponse Get(int page, int capacity, string select = "")
        {
            RoadWayResponse response = new()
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

                long tempLong = freeSqlControl.SelectCountAsync<RoadWay>(a => a.RoadWayCode.Contains(select) || a.RoadWayName.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<RoadWay> tempList = freeSqlControl.SelectAsync<RoadWay>(page, capacity, a => a.RoadWayCode.Contains(select) || a.RoadWayName.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    RoadWay tempTableFirst = tempList.First();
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
        public RoadWayResponse Delete(RoadWayRequest request)
        {
            RoadWayResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<RoadWay> tempList = freeSqlControl.SelectAsync<RoadWay>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"巷道数据,唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                RoadWay tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                RoadWay SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"巷道数据，删除失败";
                    return response;
                }
                response.Result = ResultEnum.Yes;
                response.Message = $"巷道数据，删除成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        [HttpPut]
        public RoadWayResponse Put(RoadWayRequest request)
        {
            RoadWayResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<RoadWay> tempList = freeSqlControl.SelectAsync<RoadWay>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"巷道数据,唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                RoadWay tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                RoadWay tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                RoadWay SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"巷道数据，更新失败";
                    return response;
                }

                response.Result = ResultEnum.Yes;
                response.Message = $"巷道数据，更新成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        [HttpPost]
        public RoadWayResponse Post(RoadWayRequest request)
        {
            RoadWayResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 验证巷道编码唯一性
                var existingCount = freeSqlControl.SelectCountAsync<RoadWay>(a => a.RoadWayCode == request.Temp.RoadWayCode).Result;
                if (existingCount > 0)
                {
                    response.Message = $"巷道编码 {request.Temp.RoadWayCode} 已存在，请更换";
                    return response;
                }

                // 设置默认值
                request.Temp.IsRun = true;
                request.Temp.Status = RoadWayStatus.Normal;
                request.Temp.InitPriority = request.Temp.InitPriority <= 0 ? 1 : request.Temp.InitPriority;

                RoadWay SqlResult = request.Temp.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"巷道数据，新增失败";
                    return response;
                }

                response.Result = ResultEnum.Yes;
                response.Message = $"巷道数据，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        [HttpGet("floorcodes")]
        [NoLog]
        public RoadWayWithFloorCodesResponse GetRoadWayFloorCodes(long roadWayId = 0, string roadWayCode = "")
        {
            RoadWayWithFloorCodesResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 验证参数
                if (roadWayId == 0 && string.IsNullOrWhiteSpace(roadWayCode))
                {
                    response.Message = "必须提供巷道ID或巷道编码";
                    return response;
                }

                RoadWay roadWay = null;
                List<RoadWay> roadWayList;

                // 根据巷道ID或编码获取巷道
                if (roadWayId != 0)
                {
                    roadWayList = freeSqlControl.SelectAsync<RoadWay>(a => a.Id == roadWayId).Result;
                }
                else
                {
                    roadWayList = freeSqlControl.SelectAsync<RoadWay>(a => a.RoadWayCode == roadWayCode).Result;
                }

                if (roadWayList.Count == 0)
                {
                    response.Message = "未找到对应的巷道";
                    return response;
                }

                roadWay = roadWayList.First();
                if (roadWay.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = roadWay.Error.Message;
                    return response;
                }

                // 获取该巷道的所有地码
                List<FloorCode> floorCodes = freeSqlControl.SelectAsync<FloorCode>(a => a.ParentId == roadWay.Id).Result;
                if (floorCodes.Count > 0 && floorCodes.First().Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = floorCodes.First().Error.Message;
                    return response;
                }

                response.RoadWay = roadWay;
                response.FloorCodes = floorCodes;
                response.Result = ResultEnum.Yes;
                response.Message = "获取地码成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }
    }

    public class RoadWayResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<RoadWay> TempList { get; set; }
    }

    public class RoadWayWithFloorCodesResponse : GeneralResponseBase
    {
        public RoadWay RoadWay { get; set; }
        public List<FloorCode> FloorCodes { get; set; }
    }

    public class RoadWayRequest : GeneralRequestBase
    {
        public RoadWay Temp { get; set; }
    }
}