using Microsoft.AspNetCore.Mvc;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// Vue测试
    /// </summary>
    [Route("api/home/[controller]")]
    [ApiController]
    [NoLog]
    public class getUserData : ControllerBase
    {

        [HttpGet]
        //[Authorize(Policy  = "SystemOrAdmin")]
        public UserData Get(string name,int page)
        {
            List<UserData1> tempData = new List<UserData1>();
            List<UserData1> tempDataSearch = new List<UserData1>();
            for (int i = 0; i < 50; i++)
            {
                UserData1 userData1  = new UserData1
                {
                    id = Guid.NewGuid().ToString(),
                    name = $"喵{i}",
                    addr = $"喵星喵星喵星喵星喵星喵星{i}",
                    age = 20 + i,
                    brith = DateTime.Now,
                    sex = 0
                };
                if ( name!= null && userData1.name.Contains(name))
                {
                    tempDataSearch.Add(userData1);
                }
                else
                {
                    tempData.Add(userData1);
                }
            }
            if (tempDataSearch.Count >0)
            {
                tempData = tempDataSearch;
            }

            List<List<UserData1>> listGroup = new List<List<UserData1>>();
            int j = 10;
            for (int i = 0; i < tempData.Count; i += 10)
            {
                List<UserData1> cList = new List<UserData1>();
                cList = tempData.Take(j).Skip(i).ToList();
                j += 10;
                listGroup.Add(cList);
            }

            int temp = (tempData.Count / 10) != 0 ? (tempData.Count / 10) * 10 : ((tempData.Count / 10) + 1) * 10;
            if (page >0)
            {
                tempData = listGroup[page - 1];
            }
            




            return new UserData
            {
                Result =  ResultEnum.Yes,
                data = new UserData0
                {
                    count = temp,
                    list = tempData
                } 
            };
        }
    }




    public class UserData: GeneralResponse
    {

        public UserData0 data { get; set; }

    }
    public class UserData0
    {
        public List<UserData1> list { get; set; }
        public int count { get; set; }
        

    }
    public class UserData1
    {
        public string id { get; set; }
        public string name { get; set; }
        public string addr { get; set; }
        public int age { get; set; }
        public DateTime brith { get; set; }
        public int sex { get; set; }

    }

    
}
