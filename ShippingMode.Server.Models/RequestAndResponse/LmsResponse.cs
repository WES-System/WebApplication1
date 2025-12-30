using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class LmsResponse
    {
        public string SamplingFlag { get; set; }
        public string MessageID { get; set; }
        public string Message { get; set; }
        public LmsEnum Result { get; set; }
    }
}
