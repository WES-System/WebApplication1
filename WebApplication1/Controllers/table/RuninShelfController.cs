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
    /// 扫码获取当前信息
    /// </summary>
    [Route("api/table/[controller]")]
    [ApiController]
    [NoLog]
    public class RuninShelfController : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public RuninShelfResponse Get(int page, int capacity, string select = "")
        {
            RuninShelfResponse response = new()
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

                long tempLong = freeSqlControl.SelectCountAsync<RuninShelf>(a => a.ShelfName.Contains(select)).Result;
                int tempCount = Convert.ToInt32(tempLong);
                response.ListCount = tempCount;

                List<RuninShelf> tempList =
                freeSqlControl.SelectAsync<RuninShelf>(page, capacity, a => a.ShelfName.Contains(select)).Result;
                if (tempList.Count > 0)
                {
                    RuninShelf tempTableFirst = tempList.First();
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
        public RuninShelfResponse Delete(RuninShelfRequest request)
        {
            RuninShelfResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<RuninShelf> tempList =
                freeSqlControl.SelectAsync<RuninShelf>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                RuninShelf tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                RuninShelf SqlResult = tempTableFirst.Delete().Result;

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
        public RuninShelfResponse Put(RuninShelfRequest request)
        {
            RuninShelfResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<RuninShelf> tempList =
                freeSqlControl.SelectAsync<RuninShelf>(a => a.Id == request.Temp.Id).Result;
                if (tempList.Count != 1)
                {
                    response.Message = $"{"数据准备表"},唯一值冲突,查询数量为{tempList.Count}";
                    return response;
                }

                RuninShelf tempTableFirst = tempList.First();
                if (tempTableFirst.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = $"{tempTableFirst.Error}";
                    return response;
                }

                RuninShelf tampChange = request.Temp;
                tampChange.Id = tempTableFirst.Id;
                tampChange.Version = tempTableFirst.Version;
                tampChange.State = tempTableFirst.State;

                RuninShelf SqlResult = tampChange.Update().Result;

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
        public RuninShelfResponse Post(RuninShelfRequest request)
        {
            RuninShelfResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                RuninShelf SqlResult = request.Temp.Insert().Result;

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

        [HttpGet("locations")]
        [NoLog]
        public RuninShelfWithLocationsResponse GetShelfLocations(long shelfId = 0, string shelfCode = "")
        {
            RuninShelfWithLocationsResponse response = new()
            {
                Message = $"",
                Result = ResultEnum.Error,
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                // 验证参数
                if (shelfId == 0 && string.IsNullOrWhiteSpace(shelfCode))
                {
                    response.Message = "必须提供货架ID或货架编码";
                    return response;
                }

                RuninShelf shelf = null;
                List<RuninShelf> shelfList;

                // 根据货架ID或编码获取货架
                if (shelfId != 0)
                {
                    shelfList = freeSqlControl.SelectAsync<RuninShelf>(a => a.Id == shelfId).Result;
                }
                else
                {
                    shelfList = freeSqlControl.SelectAsync<RuninShelf>(a => a.ShelfCode == shelfCode).Result;
                }

                if (shelfList.Count == 0)
                {
                    response.Message = "未找到对应的货架";
                    return response;
                }

                shelf = shelfList.First();
                if (shelf.Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = shelf.Error.Message;
                    return response;
                }

                // 获取该货架的所有货位
                List<ShelfLocation> locations = freeSqlControl.SelectAsync<ShelfLocation>(a => a.ParentId == shelf.Id).Result;
                if (locations.Count > 0 && locations.First().Result == FreeSqlDateResultEnum.NG)
                {
                    response.Message = locations.First().Error.Message;
                    return response;
                }

                response.Shelf = shelf;
                response.Locations = locations;
                response.Result = ResultEnum.Yes;
                response.Message = "获取货位成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }
    }

    public class RuninShelfResponse : GeneralResponseBase
    {
        public int ListCount { get; set; }
        public List<RuninShelf> TempList { get; set; }
    }

    public class RuninShelfWithLocationsResponse : GeneralResponseBase
    {
        public RuninShelf Shelf { get; set; }
        public List<ShelfLocation> Locations { get; set; }
    }

    public class RuninShelfRequest : GeneralRequestBase
    {
        public RuninShelf Temp { get; set; }
    }


















}
