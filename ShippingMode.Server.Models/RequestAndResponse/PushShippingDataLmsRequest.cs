using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class PushShippingDataLmsRequest: LmsRequest
    {
        /// <summary>
        /// 出货单
        /// </summary>
        public string DN { get; set; }
        /// <summary>
        /// SN集合
        /// </summary>
        public List<string> SNList { get; set; }
        /// <summary>
        /// 装箱标识
        /// </summary>
        public LmsEnum OverPackFlag { get; set; }
        /// <summary>
        /// 外箱料号
        /// </summary>
        public string OverPackPN { get; set; }
        /// <summary>
        /// 打包单据标识
        /// </summary>
        public LmsEnum PackingListFlag { get; set; }
        /// <summary>
        /// POD标识
        /// </summary>
        public LmsEnum PODFlag { get; set; }

        /// <summary>
        /// 特殊标记
        /// </summary>
        public string Forwarder { get; set; }

        /// <summary>
        /// 特殊标记
        /// </summary>
        public LmsEnum Lily9SFlag { get; set; }
    }

    public enum LmsEnum
    {
        N = 0,
        Y = 1
    }
}
