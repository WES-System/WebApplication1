using Autho.JWT.Controllers;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication1.Other
{
    public class Common
    {
        public List<PositionCodePath> GetRoute(string routeStr)
        {
            try
            {
                List<PositionCodePath> reqRoutes = new List<PositionCodePath>();
                if (routeStr != null)
                {
                    foreach (string item in routeStr.Split(';'))
                    {
                        var res = item.Split(',');
                        var seq = Convert.ToInt32(res[0]);
                        var type = res[1];
                        var code = res[2];
                        reqRoutes.Add(new PositionCodePath() { seq = seq, code = code, type = type });
                    }
                }
                return reqRoutes;
            }
            catch (Exception)
            {
                return new List<PositionCodePath>();
            }
        }
    }
}
