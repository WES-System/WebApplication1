using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 产品到位通知
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProductArriveNoticeTestController : ControllerBase
    {


        [HttpPost]
        //[Authorize("Permission")]
        public GeneralResponse Post(GeneralRequest request)
        {
            GeneralResponse response = new()
            {
                Interviewer = request.Interviewer,
                WireTokens = request.WireTokens,
                MessageID = request.MessageID,
                Message = $"",
                Result = ResultEnum.Error
            };
            try
            {
                response.Message = $"当前{"ProductArrive"}，成功";
                response.WireTokens = "mock2024年12月13日09:45:33";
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
