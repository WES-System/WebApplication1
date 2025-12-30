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
    public class RuninOutboundCompletedController : ControllerBase
    {
        public RuninOutboundCompletedController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        public RuninOutboundCompletedResponse Post(RuninOutboundCompletedRequest request)
        {
            RuninOutboundCompletedResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (string.IsNullOrWhiteSpace(request.Temp.CarrierCode) && string.IsNullOrWhiteSpace(request.Temp.MachineCode))
                {
                    response.Message = "请求没有值";
                    response.Result = ResultEnum.No;
                    return response;
                }
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                Material material = new();
                var res = freeSqlControl.SelectEntity<Material>(f => f.CarrierCode == request.Temp.CarrierCode
                             && f.Status == MaterialStatus.OutboundRecord);
                if (res.IsSuccess && res.Any1 != null)
                {
                    material = res.Any1;

                    switch (request.Flag)
                    {
                        case SocketMessageActionFlag.Input:
                            response.Message = $"物料的载具{request.Flag}的Case不存在";
                            break;
                        case SocketMessageActionFlag.Output:
                            material.Status = MaterialStatus.OutboundCompleted;
                            material.UpdateTime = DateTime.Now;
                            material.IsActive = false;

                            var result = freeSqlControl.UpdateEntity<Material>(material);
                            if (result.IsSuccess)
                            {
                                //ShelfLocation数据
                                ShelfLocation shelfLocation = new();
                                var resLocation = freeSqlControl.SelectEntity<ShelfLocation>(f => f.Location == material.OutboundShelfLocation && f.IsRun == true);
                                if (resLocation.IsSuccess)
                                {
                                    shelfLocation = resLocation.Any1;
                                    shelfLocation.Status = ShelfLocationStatus.Idle;
                                    shelfLocation.UpdateTime = DateTime.Now;

                                    var resLocations = freeSqlControl.UpdateEntity<ShelfLocation>(shelfLocation);
                                    if (resLocations.IsSuccess)
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocation.Location}变更空闲成功！";
                                    }
                                    else
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocation.Location}变更空闲失败！";
                                    }
                                }
                                else
                                {
                                    response.TempList = material;
                                    request.Message = $"物料{material.OutboundShelfLocation}的货架变更空闲失败！";
                                }

                            }
                            else
                            {
                                response.TempList = material;
                                request.Message = $"{material.CarrierCode}入库货架变更失败！";
                                response.Result = ResultEnum.No;
                                return response;
                            }
                            break;
                        case SocketMessageActionFlag.Complete:
                            material.Status = MaterialStatus.InboundCompleted;
                            material.UpdateTime = DateTime.Now;
                            material.IsActive = false;

                            var results = freeSqlControl.UpdateEntity<Material>(material);
                            if (results.IsSuccess)
                            {
                                //ShelfLocation数据
                                ShelfLocation shelfLocation = new();
                                var resLocation = freeSqlControl.SelectEntity<ShelfLocation>(f => f.Location == material.InboundShelfLocation && f.IsRun == true);
                                if (resLocation.IsSuccess)
                                {
                                    shelfLocation = resLocation.Any1;
                                    shelfLocation.Status = ShelfLocationStatus.Occupied;
                                    shelfLocation.UpdateTime = DateTime.Now;

                                    var resLocations = freeSqlControl.UpdateEntity<ShelfLocation>(shelfLocation);
                                    if (resLocations.IsSuccess)
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocation.Location}占用成功！";
                                    }
                                    else
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocation.Location}占用失败！";
                                    }
                                }
                                else
                                {
                                    response.TempList = material;
                                    request.Message = $"物料{material.InboundShelfLocation}的货架占用失败！";
                                }

                            }
                            else
                            {
                                response.TempList = material;
                                request.Message = $"{material.CarrierCode}入库货架变更失败！";
                                response.Result = ResultEnum.No;
                                return response;
                            }
                            break;
                        case SocketMessageActionFlag.NG:
                            material.UpdateTime = DateTime.Now;
                            material.FristTimes = false;
                            var resmaterial = freeSqlControl.UpdateEntity<Material>(material);
                            if (resmaterial.IsSuccess)
                            {
                                response.TempList = material;
                                response.Message = $"第一次分配{material.CarrierCode}入库货架失败";
                            }
                            else
                            {
                                response.Result = ResultEnum.No;
                                response.Message = $"第一次分配{material.CarrierCode}入库货架错误！";
                            }
                            break;
                        default:
                            response.TempList = res.Any1;
                            response.Result = ResultEnum.No;
                            response.Message = $"物料的载具{request.Flag}的Case不存在";
                            break;
                    }

                    

                }
                else
                {
                    response.TempList = res.Any1;
                    response.Result = ResultEnum.No;
                    response.Message = $"物料的载具{request.Temp.CarrierCode}不存在";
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

        public class RuninOutboundCompletedRequest : GeneralRequestBase
        {
            /// <summary>
            /// 放料次数
            /// </summary>
            public SocketMessageTimes Times { get; set; }

            /// <summary>
            /// <inheritdoc cref="SocketMessageActionFlag"/>
            /// </summary>
            public SocketMessageActionFlag Flag { get; set; }

            public Material Temp { get; set; }
        }

        public class RuninOutboundCompletedResponse : GeneralResponseBase
        {
            public int ListCount { get; set; }
            public Material TempList { get; set; }
        }
    }


}
