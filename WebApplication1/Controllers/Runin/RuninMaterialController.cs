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

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 任务
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RuninMaterialController : ControllerBase
    {
        public RuninMaterialController(IConfiguration configuration, IMapper mapper)
        {
            Configuration = configuration;
            _mapper = mapper;
        }

        public IConfiguration Configuration { get; }
        private readonly IMapper _mapper;

        [HttpPost]
        //[Authorize("Permission")]
        public async Task<RuninMaterialResponse> Post(RuninMaterialRequest request)
        {
            RuninMaterialResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (string.IsNullOrWhiteSpace(request.Temp.CarrierCode) && string.IsNullOrWhiteSpace(request.Temp.MachineCode))
                {
                    request.Message = "请求没有值";
                    response.Result = ResultEnum.No;
                    return response;
                }

                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 查询是否存在符合条件的记录
                var material = await FreeSqlControl.fsql
                    .Select<Material>()
                    .Where(m => m.CarrierCode == request.Temp.CarrierCode
                             && m.Status == MaterialStatus.Normal)
                    .FirstAsync();

                if (material == null)
                {
                    // 不存在则新增
                    var newMaterial = new Material
                    {
                        CarrierCode = request.Temp.CarrierCode,
                        MachineCode = request.Temp.MachineCode,
                        Status = MaterialStatus.Normal,
                        IsActive = true,
                        Description = "创建"
                    };
                    await FreeSqlControl.fsql.Insert<Material>().AppendData(newMaterial).ExecuteAffrowsAsync();
                    response.Message = "Material新增成功";
                }
                else
                {
                    // 存在则更新
                    material.CarrierCode = request.Temp.CarrierCode;
                    material.MachineCode = request.Temp.MachineCode;
                    material.Status = request.Temp.Status;
                    material.Description = "更新";

                    await FreeSqlControl.fsql.Update<Material>()
                        .SetSource(material)
                        .ExecuteAffrowsAsync();
                    response.Message = "Material更新成功";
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

        public class RuninMaterialResponse : GeneralResponseBase
        {
            public int ListCount { get; set; }
            public Material TempList { get; set; }
        }



        public class RuninMaterialRequest : GeneralRequestBase
        {
            public Material Temp { get; set; }
        }
    }


}
