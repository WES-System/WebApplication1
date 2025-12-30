using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 贴标完成通知
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AttachedLabelingCompleteNoticeTestController : ControllerBase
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
                response.Message = $"当前{"贴标完成通知"}，更新成功";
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
