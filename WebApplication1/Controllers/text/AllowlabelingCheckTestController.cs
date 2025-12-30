using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 允许贴标检查
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AllowlabelingCheckTestController : ControllerBase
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

                response.Message = $"当前{"允许贴标"}";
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
