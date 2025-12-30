using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class ContrastScanCodeLmsRequest : LmsRequest
    {
        public List<string> BarCodeList { get; set; }

        public List<string> SNList { get; set; }
    }
}
