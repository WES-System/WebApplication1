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
using WebApplication1.Other;
using static Autho.JWT.Controllers.RuninMaterialController;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 入库
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [NoLog]
    public class RuninInboundScanCodeController : ControllerBase
    {
        public RuninInboundScanCodeController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        public RuninInboundScanCodeResponse Post(RuninInboundScanCodeRequest request)
        {
            RuninInboundScanCodeResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (string.IsNullOrWhiteSpace(request.Temp.CarrierCode))
                {
                    response.Message = "请求没有值，请重新扫码";
                    response.Result = ResultEnum.No;
                    return response;
                }
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                Material material = new();
                var res = freeSqlControl.SelectEntity<Material>(f => f.CarrierCode == request.Temp.CarrierCode
                             && f.Status == MaterialStatus.InboundRecord);
                if (res.IsSuccess && res.Any1 != null)
                {
                    material = res.Any1;
                    ShelfLocation shelfLocation = new();
                    var shelfLocationList = freeSqlControl.SelectEntityList<ShelfLocation>(f => f.IsRun == true
                                          && f.Status == ShelfLocationStatus.Idle);
                    if (shelfLocationList.IsSuccess && shelfLocationList.Any1.Count > 0)
                    {
                        shelfLocation = shelfLocationList.Any1.OrderByDescending(f => f.InitPriority).ThenBy(f => f.Id).First();
                        if (string.IsNullOrWhiteSpace(shelfLocation.Location))
                        {
                            response.Message = "没有货架";
                            response.Result = ResultEnum.No;
                            return response;
                        }
                        else
                        {
                            material.ShelfCode = shelfLocation.ShelfCode;
                            material.UpdateTime = DateTime.Now;
                            material.InboundShelfLocation = shelfLocation.Location;
                            material.InitPriority = shelfLocation.InitPriority;

                            var result = freeSqlControl.UpdateEntity(material);
                            if (result.IsSuccess)
                            {
                                response.TempList = material;
                                shelfLocation.Status = ShelfLocationStatus.Locked;
                                material.UpdateTime = DateTime.Now;
                                var results = freeSqlControl.UpdateEntity(shelfLocation);
                                if (results.IsSuccess)
                                {
                                    response.Message = $"分配{material.CarrierCode}入库货架：{shelfLocation.Location}锁定！";
                                }
                                else
                                {
                                    response.Message = $"分配{material.CarrierCode}入库货架错误！";
                                    response.Result = ResultEnum.No;
                                    return response;
                                }
                            }
                            else
                            {
                                response.Message = $"分配{material.CarrierCode}入库货架错误！";
                                response.Result = ResultEnum.No;
                                return response;
                            }
                        }
                    }
                    else
                    {
                        request.Message = "没有获取入库货架！";
                        response.Result = ResultEnum.No;
                        return response;
                    }
                }
                else
                {
                    response.TempList = res.Any1;
                    response.Result = ResultEnum.No;
                    response.Message = $"{request.Temp.CarrierCode}不存在！";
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

        public class RuninInboundScanCodeResponse : GeneralResponseBase
        {
            public int ListCount { get; set; }
            public Material TempList { get; set; }
        }



        public class RuninInboundScanCodeRequest : GeneralRequestBase
        {
            public Material Temp { get; set; }
        }
    }


}
