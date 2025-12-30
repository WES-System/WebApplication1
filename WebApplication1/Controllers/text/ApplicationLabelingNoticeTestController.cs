using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using LMSHttpClient;
using Microsoft.AspNetCore.Mvc;
using Snowflakebase;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 申请打印标签通知
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationLabelingNoticeTestController : ControllerBase
    {
        SnowflakeIdWorker SnowflakeIdWorker = new SnowflakeIdWorker(1, 4);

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
                response.Result = ResultEnum.Yes;
                response.Message = $"当前{"手动打印成功"}";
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
