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

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 入库
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RuninRoboticArmStatusController : ControllerBase
    {
        public RuninRoboticArmStatusController(IConfiguration configuration, IMapper mapper)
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
                             && f.Status != RoboticArmStatus.Idle);
                if (res.IsSuccess && res.Any1 != null)
                {
                    roboticArm = res.Any1;
                    roboticArm.Status = RoboticArmStatus.Idle;
                    roboticArm.UpdateTime = DateTime.Now;
                    var results = freeSqlControl.UpdateEntity<RoboticArm>(roboticArm);
                    if (results.IsSuccess)
                    {
                        response.Message = $"手臂状态！";
                    }
                    else
                    {
                        response.Message = $"手臂状态错误！";
                        response.Result = ResultEnum.No;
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
