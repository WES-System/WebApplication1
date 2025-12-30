using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class PrintLabelLmsRequest : LmsRequest
    {
        public string LabelType { get; set; }
    }
}
