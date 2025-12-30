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
    public class getChartData : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public ChartData1 Get()
        {

            return new ChartData1
            {
                 Result =  ResultEnum.Yes,
                orderData = new ChartData2
                {
                    date = new List<string>
                        {
                            "2019-10-01",
                            "2019-10-02",
                            "2019-10-03",
                            "2019-10-04",
                            "2019-10-05",
                            "2019-10-06",
                            "2019-10-07",
                        },
                    data = new List<ChartData3_0>
                        {
                            new ChartData3_0
                            {

                                重庆 = 3839,
                                 成都 = 1423,
                                 昆山 = 4965,
                                中山 = 3334,
                                台北 = 2820,
                                 越南 = 4751,
                            },
                            new ChartData3_0
                            {

                                重庆 = 3560,
                                成都 = 2099,
                                昆山 = 3192,
                                中山 = 4210,
                                台北 = 1283,
                                越南 = 1613,
                            },
                            new ChartData3_0
                            {

                                重庆 = 1864,
                                成都 = 4598,
                                昆山 = 4202,
                                中山 = 4377,
                                台北 = 4123,
                                越南 = 4750,
                            },
                            new ChartData3_0
                            {

                                重庆 = 2634,
                                成都 = 1458,
                                昆山 = 4155,
                                中山 = 2847,
                                台北 = 2551,
                                越南 = 1733,
                            },
                            new ChartData3_0
                            {

                                重庆 = 3622,
                                成都 = 3990,
                                昆山 = 2860,
                                中山 = 3870,
                                台北 = 1852,
                                越南 = 1712,
                            },
                            new ChartData3_0
                            {

                                重庆 = 2004,
                                成都 = 1864,
                                昆山 = 1395,
                                中山 = 1315,
                                台北 = 4051,
                                越南 = 2293,
                            },
                            new ChartData3_0
                            {

                                重庆 = 3797,
                                成都 = 3936,
                                昆山 = 3642,
                                中山 = 4408,
                                台北 = 3374,
                                越南 = 3874,
                            }
                        },


                },
                videoData = new List<ChartData3_1>
                        {
                            new ChartData3_1 { name = "重庆", value = 2999 },
                            new ChartData3_1 { name = "成都", value = 5999 },
                            new ChartData3_1 { name = "昆山", value = 1500 },
                            new ChartData3_1 { name = "中山", value = 1999 },
                            new ChartData3_1 { name = "台北", value = 2200 },
                            new ChartData3_1 { name = "越南", value = 4500 },
                        },
                userData = new List<ChartData3_2>
                        {
                            new ChartData3_2{ date = "周一", news =5, active = 200},
                            new ChartData3_2{ date = "周二", news =10, active = 500},
                            new ChartData3_2{ date = "周三", news =12, active = 550},
                            new ChartData3_2{ date = "周四", news =60, active = 800},
                            new ChartData3_2{ date = "周五", news =65, active = 550},
                            new ChartData3_2{ date = "周六", news =53, active = 770},
                            new ChartData3_2{ date = "周日", news =33, active = 170},
                        }
            };
        }
    }





    public class ChartData1 : GeneralResponseBase
    {
        public ChartData2 orderData { get; set; }
        public List<ChartData3_1> videoData { get; set; }
        public List<ChartData3_2> userData { get; set; }

    }

    public class ChartData2
    {
        public List<string> date { get; set; }
        public List<ChartData3_0> data { get; set; }
      



    }

    public class ChartData3_0
    {
        public int 重庆 { get; set; }
        public int 成都 { get; set; }
        public int 昆山 { get; set; }
        public int 中山 { get; set; }
        public int 台北 { get; set; }
        public int 越南 { get; set; }
    }
    public class ChartData3_1
    {
        public string name { get; set; }
        public int value { get; set; }

    }
    public class ChartData3_2
    {
        public string date { get; set; }
        public int news { get; set; }
        public int active { get; set; }

    }
}
