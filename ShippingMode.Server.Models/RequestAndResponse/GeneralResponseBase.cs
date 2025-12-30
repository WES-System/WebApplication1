using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    /// <summary>
    /// 常规响应基础
    /// </summary>
    public class GeneralResponseBase
    {
        /// <summary>
        /// 通讯流水号
        /// </summary>
        public string MessageID { get; set; } 
        /// <summary>
        /// 响应附带信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 响应结果
        /// </summary>
        public ResultEnum Result { get; set; }
    }

    public enum ResultEnum
    {
        /// <summary>
        /// 错误警告
        /// </summary>
        Error = 0,
        /// <summary>
        /// 结果允许
        /// </summary>
        Yes = 1,
        /// <summary>
        /// 结果反对
        /// </summary>
        No = 2,
        /// <summary>
        /// 等待重发
        /// </summary>
        Wait = 3,
        /// <summary>
        /// 状态正常
        /// </summary>
        Ok = 4
    }
}
