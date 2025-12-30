using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    /// <summary>
    /// 常规请求
    /// </summary>
    public class GeneralRequest : GeneralRequestBase
    {
        /// <summary>
        /// 访问者
        /// </summary>
        public string Interviewer { get; set; } = "";
        /// <summary>
        /// 工作令牌
        /// </summary>
        public string WireTokens { get; set; } = "";
    }
}
