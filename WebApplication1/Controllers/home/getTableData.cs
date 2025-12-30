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
    public class getTableData : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public VuedDate Get()
        {

            List<TableDataMessage> xxx = new List<TableDataMessage>();
            for (int i = 0; i < 10; i++)
            {
                xxx.Add(new TableDataMessage
                {
                    name = "name" + $"{i}",
                    todayBuy = "today" + $"{i}",
                    monthBuy = "month" + $"{i}",
                    totalBuy = "total" + $"{i}",
                });
            }

            return new VuedDate
            {
                Result =  ResultEnum.Yes,
                data = new TableData
                {
                    tableData = xxx,
                }

            };
        }


    }
    public class VuedDate : GeneralResponseBase
    {

        public TableData data { get; set; }

    }
    public class TableData
    {
        public List<TableDataMessage> tableData { get; set; }

    }

    public class TableDataMessage
    {
        public string name { get; set; }
        public string todayBuy { get; set; }
        public string monthBuy { get; set; }
        public string totalBuy { get; set; }

    }
}
