using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    [Serializable]
    public class QueryResponse
    {

        public string code { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 响应数据
        /// </summary>
        public QueryResponseData data { get; set; }
    }
    /// <summary>
    /// RCS2000响应数据 
    /// </summary>
    [Serializable]
    public class QueryResponseData
    {
        /// <summary>
        /// 任务编号
        /// </summary>
        public string robotTaskCode { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public string taskStatus { get; set; }

        public string singleRobotCode { get; set; }

        /// <summary>
        /// 自定义扩展字段(Json对象)
        /// </summary>
        public object extra { get; set; }
    }
}
