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
using static Autho.JWT.Controllers.RuninInboundFristResultController;
using static Autho.JWT.Controllers.RuninMaterialController;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 入库
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RuninInboundSecondResultController : ControllerBase
    {
        public RuninInboundSecondResultController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        public RuninInboundResultResponse Post(RuninInboundResultRequest request)
        {
            RuninInboundResultResponse response = new()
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
                             && f.Status == MaterialStatus.InboundRecord);
                if (res.IsSuccess && res.Any1 != null)
                {
                    material = res.Any1;

                    switch (request.Flag)
                    {
                        case SocketMessageActionFlag.Input:
                            response.Message = $"物料的载具{request.Flag}的Case不存在";
                            break;
                        case SocketMessageActionFlag.Output:
                            response.Message = $"物料的载具{request.Flag}的Case不存在";
                            break;
                        case SocketMessageActionFlag.Complete:
                            material.Status = MaterialStatus.InboundCompleted;
                            material.UpdateTime = DateTime.Now;
                            material.IsActive = false;

                            var result = freeSqlControl.UpdateEntity<Material>(material);
                            if (result.IsSuccess)
                            {
                                //ShelfLocation数据
                                ShelfLocation shelfLocations = new();
                                var resLocations = freeSqlControl.SelectEntity<ShelfLocation>(f => f.Location == material.InboundShelfLocation && f.IsRun == true);
                                if (resLocations.IsSuccess)
                                {
                                    shelfLocations = resLocations.Any1;
                                    shelfLocations.Status = ShelfLocationStatus.Occupied;
                                    shelfLocations.UpdateTime = DateTime.Now;

                                    var Location = freeSqlControl.UpdateEntity<ShelfLocation>(shelfLocations);
                                    if (Location.IsSuccess)
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocations.Location}占用成功！";
                                    }
                                    else
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocations.Location}占用失败！";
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

                            //ShelfLocation数据
                            ShelfLocation shelfLocation = new();
                            var resLocation = freeSqlControl.SelectEntity<ShelfLocation>(f => f.Location != material.InboundShelfLocation && f.IsRun == true && f.Status == ShelfLocationStatus.Idle);
                            if (resLocation.IsSuccess && resLocation.Any1 != null)
                            {
                                shelfLocation = resLocation.Any1;
                                shelfLocation.Status = ShelfLocationStatus.Occupied;
                                shelfLocation.UpdateTime = DateTime.Now;

                                var resLocations = freeSqlControl.UpdateEntity<ShelfLocation>(shelfLocation);
                                if (resLocations.IsSuccess)
                                {
                                    material.SecondInboundShelfLocation = shelfLocation.Location;
                                    //material.OutboundShelfLocation = shelfLocation.Location;
                                    material.UpdateTime = DateTime.Now;
                                    material.SecondTimes = false;
                                    var resmaterial = freeSqlControl.UpdateEntity<Material>(material);
                                    if (resmaterial.IsSuccess)
                                    {
                                        response.TempList = material;
                                        request.Message = $"货架{shelfLocation.Location}重新分配成功！";
                                    }
                                    else
                                    {
                                        response.TempList = material;
                                        request.Message = $"{material.CarrierCode}入库重新分配失败！";
                                        response.Result = ResultEnum.No;
                                        return response;
                                    }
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
                    response.Message = $"物料的载具{res.Any1.CarrierCode}不存在";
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
