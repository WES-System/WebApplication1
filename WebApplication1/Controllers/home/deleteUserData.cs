using Microsoft.AspNetCore.Mvc;
using ShippingMode.Server.Models;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// Vue测试
    /// </summary>
    [Route("api/home/[controller]")]
    [ApiController]
    [NoLog]
    public class deleteUserData : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public deleteUserDataArgs Get(string id)
        {
            return
           new deleteUserDataArgs
           {
               Result = ResultEnum.Yes,
               data = "OK"
           };
        }
    }




    public class deleteUserDataArgs : GeneralResponseBase
    {

        public string data { get; set; }

    }




}
