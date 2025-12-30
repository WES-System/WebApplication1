using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.IConfiguration
{
    public interface IUtils
    {
        string GetMD5Str(string inputStr);
        string GetMD5Str(string inputStr, string input);
    }
}
