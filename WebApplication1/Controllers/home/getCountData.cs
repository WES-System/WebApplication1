using Microsoft.AspNetCore.Mvc;
using ShippingMode.Server.Models;
using System.Collections.Generic;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// Vue测试
    /// </summary>
    [Route("api/home/[controller]")]
    [ApiController]
    [NoLog]
    public class getCountData : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public getCountData1 Get()
        {
            return new getCountData1
            {
                Result =  ResultEnum.Yes,
                data = new List<getCountData2>
                {
                    new getCountData2
                    {
                         name = "重庆今日AGV在线设备数",
                         value =1234,
                         icon = "Bell",
                         color= "#2ec7c9",
                    },
                    new getCountData2
                    {
                         name= "重庆今日AGV在线设备数",
                         value= 210,
                         icon= "Position",
                         color= "#ffb980",
                    },
                    new getCountData2
                    {
                        name= "重庆今日AGV在线设备数",
                        value= 1234,
                        icon= "Connection",
                        color= "#5ab1ef",
                    },
                    new getCountData2
                    {
                        name= "重庆今日AGV在线设备数",
                        value= 1234,
                        icon="SuccessFilled",
                        color= "#2ec7c9",
                    },
                    new getCountData2
                    {
                          name= "重庆今日AGV在线设备数",
                          value= 210,
                          icon= "StarFilled",
                          color= "#ffb980",
                    },
                    new getCountData2
                    {
                            name= "重庆今日AGV在线设备数",
                            value= 1234,
                            icon= "Connection",
                            color= "#5ab1ef",
                    },

                }

            };
        }


    }
    public class getCountData1: GeneralResponseBase
    {

        public List<getCountData2> data { get; set; }

    }

    public class getCountData2
    {
        public string name { get; set; }
        public int value { get; set; }
        public string icon { get; set; }
        public string color { get; set; }

    }
}
