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
using static Autho.JWT.Controllers.RuninInboundRecordController;
using static Autho.JWT.Controllers.RuninMaterialController;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 入库
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RuninInboundSignalController : ControllerBase
    {
        public RuninInboundSignalController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        public RuninInboundRecordResponse Post(RuninInboundRecordRequest request)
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
                var res = freeSqlControl.SelectEntity<RoboticArm>(f => f.RobotCode == request.Accessor
                             && f.Status == RoboticArmStatus.Idle);
                if (res.IsSuccess && res.Any1 != null)
                {
                    roboticArm = res.Any1;
                    FloorCode floorCode = new();
                    var result = FreeSqlControl.fsql.Select<FloorCode>()
                                  .Where(fc => fc.IsRun && fc.Status == FloorCodeStatus.Normal)
                                  .IncludeMany(fc => fc.RuninShelfs,
                                      then => then.Where(rs => rs.IsRun && rs.Status == ShelfStatus.Normal)
                                                  .IncludeMany(rs => rs.ShelfLocations,
                                                      loc => loc.Where(sl => sl.IsRun && sl.Status == ShelfLocationStatus.Idle)
                                                  )
                                  )
                                  .Where(fc => fc.RuninShelfs.AsSelect().Any(rs =>
                                      rs.IsRun && rs.Status == ShelfStatus.Normal &&
                                      rs.ShelfLocations.AsSelect().Any(sl =>
                                          sl.IsRun && sl.Status == ShelfLocationStatus.Idle
                                      )
                                  ))
                                  .ToList();
                    if (result != null && result.Count > 0)
                    {
                        roboticArm.CurrentFloorCode = result.FirstOrDefault().Geocode;
                        roboticArm.Status = RoboticArmStatus.Working;
                        roboticArm.UpdateTime = DateTime.Now;
                        var results = freeSqlControl.UpdateEntity<RoboticArm>(roboticArm);
                        if (results.IsSuccess)
                        {
                            response.Message = $"分配手臂！";
                        }
                        else
                        {
                            response.Message = $"分配手臂错误！";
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

                response.Result = ResultEnum.Yes;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }

        }


    }


}
