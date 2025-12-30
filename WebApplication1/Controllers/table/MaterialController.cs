using System;
using System.Collections.Generic;
using System.Linq;
using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShippingMode.Server.Models;
using WebApplication1.DatabaseTables;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 物料控制器
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    public class MaterialController : ControllerBase
    {

        [HttpGet]
        [NoLog]
        public MaterialResponse Get(int page, int capacity, string select = "")
        {
            MaterialResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                if (select == null)
                {
                    select = "";
                }
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 多字段搜索，包含物料状态枚举
                long tempLong = freeSqlControl.SelectCountAsync<Material>(a => 
                    a.MachineCode.Contains(select) || 
                    a.CarrierCode.Contains(select) || 
                    a.ShelfCode.Contains(select) ||
                    a.Status.ToString().Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<Material> tempList = freeSqlControl.SelectAsync<Material>(page, capacity, a => 
                    a.MachineCode.Contains(select) || 
                    a.CarrierCode.Contains(select) || 
                    a.ShelfCode.Contains(select) ||
                    a.Status.ToString().Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    Material tempTableFirst = tempList.First();
                    if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                    {
                        response.Message = tempTableFirst.Error.Message;
                        return response;
                    }
                }

                response.TempList = tempList;
                response.Result = ResultEnum.Yes;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        [HttpDelete]
        public MaterialResponse Delete(MaterialRequest request)
        {
            MaterialResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<Material> tempList = freeSqlControl.SelectAsync<Material>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"物料数据,唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                Material tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                // 执行删除操作
                Material SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"物料数据，删除失败";
                    return response;
                }
                response.Result = ResultEnum.Yes;
                response.Message = $"物料数据，删除成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPut]
        public MaterialResponse Put(MaterialRequest request)
        {
            MaterialResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 验证物料编码唯一性（排除当前编辑的记录）
                var existingCount = freeSqlControl.SelectCountAsync<Material>(a => 
                    a.CarrierCode == request.Temp.CarrierCode && a.Id != request.Temp.Id).Result;
                if (existingCount > 0)
                {
                    response.Message = $"物料编码 {request.Temp.CarrierCode} 已存在，请更换";
                    return response;
                }

                List<Material> tempList = freeSqlControl.SelectAsync<Material>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"物料数据,唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                Material tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                // 保留原有ID、版本和状态
                Material tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                // 执行更新操作
                Material SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"物料数据，更新失败";
                    return response;
                }

                response.Result = ResultEnum.Yes;
                response.Message = $"物料数据，更新成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPost]
        public MaterialResponse Post(MaterialRequest request)
        {
            MaterialResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 验证物料编码唯一性
                var existingCount = freeSqlControl.SelectCountAsync<Material>(a => a.CarrierCode == request.Temp.CarrierCode).Result;
                if (existingCount > 0)
                {
                    response.Message = $"物料编码 {request.Temp.CarrierCode} 已存在，请更换";
                    return response;
                }

                // 设置默认值
                request.Temp.Status = MaterialStatus.Normal;
                request.Temp.IsActive = true;
                request.Temp.InitPriority = request.Temp.InitPriority <= 0 ? 1 : request.Temp.InitPriority;
                request.Temp.FristTimes = true;
                request.Temp.SecondTimes = true;
                request.Temp.ThirdTimes = true;

                // 执行插入操作
                Material SqlResult = request.Temp.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"物料数据，新增失败";
                    return response;
                }

                response.Result = ResultEnum.Yes;
                response.Message = $"物料数据，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }
        
        [HttpGet("Statistics")]
        public MaterialResponse GetStatistics()
        {
            MaterialResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                
                // 可以在响应中添加更多统计字段
                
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

    public class MaterialResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<Material> TempList { get; set; }
    }


    public class MaterialRequest : GeneralRequestBase
    {
        public Material Temp { get; set; }
    }
}
