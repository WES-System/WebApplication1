using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    /// <summary>
    /// 任务请求类
    /// </summary>
    [Serializable]
    public class TaskRequest
    {
        /// <summary>
        /// 任务编号
        /// </summary>
        public string robotTaskCode { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string taskType { get; set; }

        /// <summary>
        /// 目标路点
        /// </summary>
        public List<PositionCodePath> targetRoute { get; set; }

        /// <summary>
        /// 优先级(越大越高)
        /// </summary>
        public int initPriority { get; set; } = 1;
    }

    /// <summary>
    /// 路点信息
    /// </summary>
    [Serializable]
    public class PositionCodePath
    {
        /// <summary>
        /// 目标路径序列0
        /// </summary>
        public int seq { get; set; }
        /// <summary>
        /// 点位类型
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 点位编号
        /// </summary>
        public string code { get; set; }

        public object Clone() => MemberwiseClone();
    }
}
