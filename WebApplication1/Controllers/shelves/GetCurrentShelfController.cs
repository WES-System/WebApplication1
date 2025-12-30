using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;
using ShippingMode.Server.Models;
using WebApplication1.DatabaseTables;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 防呆位移查询
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [NoLog]
    public class GetCurrentShelfController : ControllerBase
    {


        [HttpPost]
        //[Authorize("Permission")]
        public GetCurrentShelfResponse Post(GeneralRequest request)
        {
            GetCurrentShelfResponse response = new()
            {
                MessageID = request.MessageID,
                Message = $"",
                Result = ResultEnum.Error

            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                //List<OrderTable> orderTables =
                //freeSqlControl.SelectAsync<OrderTable>
                //(a => (a.RunCompletion ==  CompletionEnum.Unhandled ||
                //a.RunCompletion == CompletionEnum.Processing)).Result;
                //if (orderTables.Count == 0)
                //{
                //    response.Result = ResultEnum.Yes;
                //    response.ShelvesPushCompletion =  CompletionEnum.Cancel;
                //    response.Message = "0-0";
                //    response.Modeling = "暂无投料消息";
                //    return response;
                //}
                //OrderTable orderTable = orderTables.First();
                //if (orderTable.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"顺序表,查询失败";
                //    return response;
                //}
                //string tempMessage = orderTable.Note;

                



                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }

        }
    }
    /// <summary>
    /// 常规响应
    /// </summary>
    public class GetCurrentShelfResponse : GeneralResponseBase
    {

        /// <summary>
        /// 外箱挑料完成度
        /// </summary>
        public CompletionEnum ShelvesPushCompletion { get; set; }

        /// <summary>
        /// 建模唯一标识
        /// </summary>
        public string Modeling { get; set; }

        public string FilePath { get; set; }
    }
    
}
