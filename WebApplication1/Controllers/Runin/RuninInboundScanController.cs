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
    public class RuninInboundScanController : ControllerBase
    {
        public RuninInboundScanController(IFreeSql fsql, IConfiguration configuration, IMapper mapper)
        {
            _fsql = fsql;
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;
        private readonly IFreeSql _fsql;

        [HttpPost]
        public RuninInboundScanResponse Post(RuninInboundScanRequest request)
        {
            RuninInboundScanResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (string.IsNullOrWhiteSpace(request.Temp.CarrierCode) && string.IsNullOrWhiteSpace(request.Temp.MachineCode))
                {
                    response.Message = "请求没有值，请重新扫码";
                    response.Result = ResultEnum.No;
                    return response;
                }
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                var res = freeSqlControl.SelectEntity<Material>(f => f.CarrierCode == request.Temp.CarrierCode
                             && f.MachineCode == request.Temp.MachineCode
                             && f.Status == MaterialStatus.InboundRecord);
                if (res.IsSuccess && res.Any1 != null)
                {
                    response.Result = ResultEnum.No;
                    response.Message = $"编码{res.Any1.MachineCode}，{res.Any1.CarrierCode}已经存在";
                }
                else
                {
                    Material material = new()
                    {
                        MachineCode = request.Temp.MachineCode,
                        CarrierCode = request.Temp.CarrierCode,
                        Status = MaterialStatus.InboundRecord,
                        UpdateTime = DateTime.Now,
                        InitPriority = 1
                    };
                    var result = freeSqlControl.InsertEntity(material);
                    if (result.IsSuccess)
                    {
                        response.Message = $"{material.MachineCode}入库任务成功！";
                    }
                    else
                    {
                        response.Message = $"{material.MachineCode}入库任务错误！";
                        response.Result = ResultEnum.No;
                        return response;
                    }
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



        public class RuninInboundScanResponse : GeneralResponseBase
        {

        }



        public class RuninInboundScanRequest : GeneralRequestBase
        {
            public Material Temp { get; set; }
        }
    }


}
