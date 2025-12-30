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
    [NoLog]
    public class RuninOutboundRecordController : ControllerBase
    {
        public RuninOutboundRecordController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        //[Authorize("Permission")]
        public async Task<RuninOutboundRecordResponse> Post(RuninOutboundRecordRequest request)
        {
            RuninOutboundRecordResponse response = new()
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
                var resroboticArm = freeSqlControl.SelectEntity<RoboticArm>(f => f.RobotCode == request.Accessor
                             && f.Status != RoboticArmStatus.Idle);
                if (resroboticArm.IsSuccess && resroboticArm.Any1 != null)
                {
                    response.Message = $"手臂{request.Accessor}正在运行！";
                    response.Result = ResultEnum.No;
                    return response;
                }

                Material material = new();
                var result = freeSqlControl.SelectEntity<Material>(f => f.Status == MaterialStatus.OutboundRecord);
                if (result.IsSuccess && result.Any1 != null)
                {
                    material = result.Any1;
                    if (!string.IsNullOrWhiteSpace(material.OutboundShelfLocation))
                    {
                        response.TempList = material;
                        response.Result = ResultEnum.Yes;
                        response.Message = $"{material.MachineCode}出库任务正在运行中！";
                        return response;
                    }

                    response.Message = $"出库开始任务！";
                    Material Inboundmaterial = new();
                    var res = freeSqlControl.SelectEntity<Material>(f => f.MachineCode == material.MachineCode
                                 && f.Status == MaterialStatus.InboundCompleted);
                    if (res.IsSuccess && res.Any1 != null)
                    {
                        Inboundmaterial = res.Any1;
                        if (!string.IsNullOrWhiteSpace(Inboundmaterial.SecondInboundShelfLocation) && !Inboundmaterial.SecondTimes)
                        {
                            material.CarrierCode = Inboundmaterial.CarrierCode;
                            material.ShelfCode = Inboundmaterial.ShelfCode;
                            material.UpdateTime = DateTime.Now;
                            material.OutboundShelfLocation = Inboundmaterial.SecondInboundShelfLocation;

                            var results = freeSqlControl.UpdateEntity(material);
                            if (results.IsSuccess)
                            {
                                response.TempList = material;
                                response.Message = $"分配{material.CarrierCode}出库货架成功！";
                            }
                            else
                            {
                                response.Message = $"分配{material.CarrierCode}入库货架失败！";
                                response.Result = ResultEnum.No;
                                return response;
                            }
                        }
                        else if (!string.IsNullOrWhiteSpace(Inboundmaterial.InboundShelfLocation) && Inboundmaterial.SecondTimes)
                        {
                            material.CarrierCode = Inboundmaterial.CarrierCode;
                            material.ShelfCode = Inboundmaterial.ShelfCode;
                            material.UpdateTime = DateTime.Now;
                            material.OutboundShelfLocation = Inboundmaterial.InboundShelfLocation;

                            var results = freeSqlControl.UpdateEntity(material);
                            if (results.IsSuccess)
                            {
                                response.TempList = material;
                                response.Message = $"分配{material.CarrierCode}出库货架成功！";
                            }
                            else
                            {
                                response.Message = $"分配{material.CarrierCode}入库货架失败！";
                                response.Result = ResultEnum.No;
                                return response;
                            }
                        }
                        else
                        {
                            response.Message = $"{material.MachineCode}没有分配入库货架！";
                            response.Result = ResultEnum.Error;
                            return response;
                        }

                    }
                    else
                    {
                        response.Result = ResultEnum.Error;
                        response.Message = $"{material.MachineCode}没有入库货架！";
                        return response;
                    }
                }
                else
                {
                    response.Result = ResultEnum.No;
                    response.Message = $"没有出库任务！";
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


        public class RuninOutboundRecordResponse : GeneralResponseBase
        {
            public int ListCount { get; set; }
            public Material TempList { get; set; }
        }



        public class RuninOutboundRecordRequest : GeneralRequestBase
        {
            
        }
    }


}
