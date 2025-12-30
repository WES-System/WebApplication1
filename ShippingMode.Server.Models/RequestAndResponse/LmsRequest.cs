using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class LmsRequest: GeneralRequestBase
    {
        public string Plant { get; set; }
        public string ShipID { get; set; }
    }
}
