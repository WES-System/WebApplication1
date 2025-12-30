using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class ModelingInterfaceResponse : GeneralResponseBase
    {
        public ModelingInterfaceCommunication data { get; set; }
    }
}
