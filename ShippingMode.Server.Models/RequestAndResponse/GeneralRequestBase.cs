using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    /// <summary>
    /// 常规请求基础
    /// </summary>
    public class GeneralRequestBase
    {
        /// <summary>
        /// 通讯流水号
        /// </summary>
        public string MessageID { get; set; } = "";
        /// <summary>
        /// 请求附带消息
        /// </summary>
        public string Message { get; set; } = "";
        /// <summary>
        /// 重发标识
        /// </summary>
        public string ReSend { get; set; } = "";
        /// <summary>
        /// 访问者
        /// </summary>
        public string Accessor { get; set; } = "";

    }
}
