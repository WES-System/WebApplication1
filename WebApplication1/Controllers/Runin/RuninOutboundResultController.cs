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
    public class RuninOutboundResultController : ControllerBase
    {
        public RuninOutboundResultController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        public RuninOutboundResultResponse Post(RuninOutboundResultRequest request)
        {
            RuninOutboundResultResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (request.Temp.Count <= 0)
                {
                    response.Message = "请求没有值";
                    response.Result = ResultEnum.No;
                    return response;
                }
                List<Material> materials = _mapper.Map<List<Material>>(request.Temp);
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                
                var defaultStatus = MaterialStatus.OutboundRecord;
                var defaultInitPriority = 100;
                materials.ForEach(m =>
                {
                    m.Status = defaultStatus;
                    m.IsActive = true;
                    m.InitPriority = defaultInitPriority;
                });

                if (materials.Count == 1)
                {
                    var material = materials.First();
                    var res = freeSqlControl.InsertEntity<Material>(material);
                    if (res.IsSuccess)
                    {
                        response.Message = $"{material.MachineCode}出库任务生成成功！";
                    }
                    else
                    {
                        response.Message = $"{material.MachineCode}出库任务生成失败！";
                        response.Result = ResultEnum.No;
                        return response;
                    }
                }
                else
                {
                    var result = freeSqlControl.InsertEntityList<Material>(materials);
                    if (result.IsSuccess)
                    {
                        response.Message = $"{materials.First().MachineCode}等出库任务生成成功！";
                    }
                    else
                    {
                        response.Message = $"{materials.First().MachineCode}出库任务生成失败！";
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

        public class RuninOutboundResultRequest : GeneralRequestBase
        {
            /// <summary>
            /// 放料次数
            /// </summary>
            public SocketMessageTimes Times { get; set; }

            /// <summary>
            /// <inheritdoc cref="SocketMessageActionFlag"/>
            /// </summary>
            public SocketMessageActionFlag Flag { get; set; }

            public List<Value> Temp { get; set; }
        }

        public class RuninOutboundResultResponse : GeneralResponseBase
        {
            public int ListCount { get; set; }
            public Material TempList { get; set; }
        }

        public class Value
        {

            /// <summary>
            /// 机台编码
            /// </summary>
            public string MachineCode { get; set; }

            /// <summary>
            /// 载具编码
            /// </summary>
            public string CarrierCode { get; set; }

            /// <summary>
            /// 货架编码
            /// </summary>
            public string ShelfCode { get; set; }

            /// <summary>
            /// 包装线别
            /// </summary>
            public string Line { get; set; }
        }
    }


}
