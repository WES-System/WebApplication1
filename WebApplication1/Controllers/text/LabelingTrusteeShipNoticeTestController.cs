using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 贴标托管通知
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LabelingTrusteeShipNoticeTestController : ControllerBase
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
                response.Message = $"当前{"贴标托管通知"}，成功";
                response.Result = ResultEnum.Error;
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
