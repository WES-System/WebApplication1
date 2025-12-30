using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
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
    /// 
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    //[NoLog]
    public class RoleController : ControllerBase
    {

        [HttpGet]
        [NoLog]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public RoleResponse Get(int page, int capacity, string select = "")
        {
            RoleResponse response = new()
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

                long tempLong = freeSqlControl.SelectCountAsync<Role>(a => a.Name.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<Role> tempList =
                freeSqlControl.SelectAsync<Role>(page, capacity, a => a.Name.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    Role tempTableFirst = tempList.First();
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
        public RoleResponse Delete(RoleRequest request)
        {
            RoleResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<Role> tempList =
                freeSqlControl.SelectAsync<Role>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                Role tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                Role SqlResult = tempTableFirst.Delete().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，删除失败";
                    return response;
                }
                response.Result = ResultEnum.Yes;
                response.Message = $"{"数据准备表"}，删除成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPut]
        public RoleResponse Put(RoleRequest request)
        {
            RoleResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<Role> tempList =
                freeSqlControl.SelectAsync<Role>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                Role tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                Role tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                Role SqlResult = tampChange.Update().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，更新失败";
                    return response;
                }

                response.Result = ResultEnum.Yes;
                response.Message = $"{"数据准备表"}，更新成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }


        [HttpPost]
        public RoleResponse Post(RoleRequest request)
        {
            RoleResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                Role SqlResult = request.Temp.Insert().Result;

                if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{"数据准备表"}，新增失败";
                    return response;
                }

                response.Result = ResultEnum.Yes;
                response.Message = $"{"数据准备表"}，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }
    }

    public class RoleResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<Role> TempList { get; set; }
    }

    

    public class RoleRequest : GeneralRequestBase
    {
        public Role Temp { get; set; }
    }


}
