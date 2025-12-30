using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WebApplication1.DatabaseTables
{
    /// <summary>
    /// 手臂表
    /// </summary>
    [Table(Name = "RoboticArm")]
    [Index("idx_robotic_arm_code", nameof(RobotCode), IsUnique = true)]
    public class RoboticArm : FreeSqlDateArgsBase, ICloneable
    {
        /// <summary>
        /// 机械臂编码
        /// </summary>
        [Column(MapType = typeof(string), StringLength = 50)]
        public string RobotCode { get; set; }

        /// <summary>
        /// 机械臂名称
        /// </summary>
        [Column(StringLength = 100)]
        public string RobotName { get; set; }

        /// <summary>
        /// 当前地码ID
        /// </summary>
        [Column(IsNullable = true)]
        public long? CurrentFloorCodeId { get; set; }

        /// <summary>
        /// 状态：0-空闲, 1-工作中, 2-故障, 3-维护中
        /// </summary>
        [Column(MapType = typeof(string))]
        public RoboticArmStatus Status { get; set; } = RoboticArmStatus.Idle;

        /// <summary>
        /// 当前任务ID
        /// </summary>
        [Column(IsNullable = true)]
        public long? TaskId { get; set; }

        /// <summary>
        /// 优先级(越大越高)
        /// </summary>
        [Column]
        public int InitPriority { get; set; } = 1;

        /// <summary>
        /// 当前巷道
        /// </summary>
        [Column(IsNullable = true)]
        public string CurrentRoadWayCode { get; set; }

        /// <summary>
        /// 当前地码
        /// </summary>
        [Column(IsNullable = true)]
        public string CurrentFloorCode { get; set; }

        /// <summary>
        /// 入库记录（当前机械臂关联的入库记录）
        /// </summary>
        [Navigate(nameof(InboundRecord.RoboticArmId))]
        [JsonIgnore]
        public List<InboundRecord> InboundRecords { get; set; }

        /// <summary>
        /// 出库记录（当前机械臂关联的出库记录）
        /// </summary>
        [Navigate(nameof(OutboundRecord.RoboticArmId))]
        [JsonIgnore]
        public List<OutboundRecord> OutboundRecords { get; set; }

        public object Clone() => MemberwiseClone();
    }


    /// <summary>
    /// 机械臂状态枚举
    /// </summary>
    public enum RoboticArmStatus
    {
        /// <summary>
        /// 空闲
        /// </summary>
        Idle = 0,
        /// <summary>
        /// 工作中
        /// </summary>
        Working = 1,
        /// <summary>
        /// 故障
        /// </summary>
        Fault = 2,
        /// <summary>
        /// 维护中
        /// </summary>
        Maintenance = 3,
        /// <summary>
        /// 禁用
        /// </summary>
        Disabled = 4
    }

    /// <summary>
    /// 机器人
    /// </summary>
    public enum RobotCode
    {
        Robot1 = 1,
        Robot2 = 2,
        Robot3 = 3,
        Robot4 = 4,
        Robot5 = 5,
        Robot6 = 6,
        Robot7 = 7,
        Robot8 = 8,
        Robot9 = 9,
        Robot10 = 10,
        Robot11 = 11,
        Robot12 = 12,
        Robot13 = 13,
    }

}
