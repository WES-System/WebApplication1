using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using FreeSqlHostingUtils;
using Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ShippingMode.Server.Models;
using WebApplication1.DatabaseTables;
using WebApplication1.Helper;
using WebApplication1.Other;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 触发任务
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RuninInboundRecordController : ControllerBase
    {
        public RuninInboundRecordController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        //[Authorize("Permission")]
        public async Task<RuninInboundRecordResponse> Post(RuninInboundRecordRequest request)
        {
            RuninInboundRecordResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                RoboticArm roboticArm = new();
                if (StringHelper.TryParseRobotCode(request.Accessor, out RobotCode code))
                {
                    Console.WriteLine($"转换成功: {code} (值: {(int)code})");
                }
                else
                {
                    Console.WriteLine("无效的机器人");
                    response.Result = ResultEnum.No;
                    response.Message = $"{request.Accessor}无效的机器人！";
                    return response;
                }
                var res = freeSqlControl.SelectEntity<RoboticArm>(f => 
                f.RobotCode == request.Accessor
                             && f.Status == RoboticArmStatus.Idle);
                if (res.IsSuccess && res.Any1 != null)
                {
                    roboticArm = res.Any1;
                    FloorCode floorCode = new();
                    var result = FreeSqlControl.fsql.Select<FloorCode>()
                                 .Where(fc => fc.IsRun == true && fc.Status == FloorCodeStatus.Normal)
                                 .Include(fc => fc.RuninShelfs)
                                 .Where(fc => fc.RuninShelfs.Any(rs =>
                                     rs.IsRun == true && rs.Status == ShelfStatus.Normal))
                                 .Include(fc => fc.RuninShelfs.Select(rs => rs.ShelfLocations))
                                 .Where(fc => fc.RuninShelfs.Any(rs =>
                                     rs.ShelfLocations.Any(sl =>
                                         sl.IsRun == true && sl.Status == ShelfLocationStatus.Idle)))
                                 .ToList();
                    if (result != null && result.Count > 0)
                    {
                        roboticArm.CurrentFloorCode = result.FirstOrDefault().Geocode;
                        roboticArm.UpdateTime = DateTime.Now;
                        var results = freeSqlControl.UpdateEntity<RoboticArm>(roboticArm);
                        if (results.IsSuccess)
                        {
                            response.Message = $"分配{request.Accessor}入库货架：锁定！";
                        }
                        else
                        {
                            response.Message = $"分配{request.Accessor}入库货架错误！";
                            response.Result = ResultEnum.No;
                            return response;
                        }
                    }
                    else
                    {
                        response.Result = ResultEnum.No;
                        response.Message = $"没有货架！";
                        return response;
                    }

                }
                else
                {
                    response.Result = ResultEnum.No;
                    response.Message = $"{request.Accessor}正在运行中！"; 
                    return response;
                }

                

                //long tempLong = freeSqlControl.SelectCountAsync<WebApplication1.DatabaseTables.AGVModel>(a => a.Line == request.Temp.Line && a.Shelfs.Contains(request.Temp.Shelfs) && a.Storage.Contains(request.Temp.Storage)).Result;
                //if (tempLong == -1)
                //{
                //    response.Message = "请求数据不存在！";
                //    response.Result = ResultEnum.No;
                //    return response;
                //}
                //int tempCount = Convert.ToInt32(tempLong);
                //response.ListCount = tempCount;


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


        public class RuninInboundRecordResponse : GeneralResponseBase
        {
            public int ListCount { get; set; }
            public Material TempList { get; set; }
        }



        public class RuninInboundRecordRequest : GeneralRequestBase
        {

        }
    }


}
