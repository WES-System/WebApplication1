using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FreeSql.DataAnnotations;

namespace WESEasySystem.Model.Models
{
    /// <summary>
    /// AGV模型
    /// </summary>
    [Table(Name = "AGVModels")] 
    public class AGVModel : RootEntityTkey<int> 
    { 
        /// <summary> 
        /// 线体 
        /// </summary> 
        [Column(IsNullable = false)] 
        public string Line { get; set; } 

        /// <summary> 
        /// 启用标识 
        /// </summary> 
        public bool IsRun { get; set; } 

        public string Shelfs { get; set; } 

        public string Storage { get; set; } 

        /// <summary> 
        /// 运行状态 
        /// </summary> 
        [Column(MapType = typeof(string))] 
        public CompletionEnum RunCompletion { get; set; } 

        /// <summary> 
        /// 任务类型 
        /// </summary> 
        [Column(IsNullable = false)] 
        public string TaskType { get; set; } 

        /// <summary> 
        /// 目标路点 
        /// </summary> 
        [Column(IsNullable = false)] 
        public string TargetRoute { get; set; } 

        /// <summary> 
        /// AGV场景 
        /// </summary> 
        public string SceneType { get; set; } 

        /// <summary> 
        /// 路径点集合 
        /// </summary> 
        [Navigate(nameof(PositionCodePath.AGVModelId))] 
        public virtual ICollection<PositionCodePath> PositionCodePaths { get; set; } = new List<PositionCodePath>(); 

        /// <summary> 
        /// 任务编号 
        /// </summary> 
        public string RobotTaskCode { get; set; } 

        /// <summary> 
        /// 时间间隔 
        /// </summary> 
        public int IntervalTime { get; set; } 

        /// <summary> 
        /// 任务名称 
        /// </summary> 
        public string AGVTaskName { get; set; } 

        /// <summary> 
        /// 优先级(越大越高) 
        /// </summary> 
        public int InitPriority { get; set; } 

        public bool Trigger { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column(DbType = "timestamp without time zone")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column(DbType = "timestamp without time zone")]
        public DateTime? UpdateTime { get; set; }
    }
}