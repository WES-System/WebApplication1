using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    [Serializable]
    public class CancelRequest
    {
        /// <summary>
        /// 任务编号
        /// </summary>
        public string robotTaskCode { get; set; }

        /// <summary>
        /// 任务取消类型
        /// </summary>
        public string cancelType { get; set; } = "DROP";
    }
}
