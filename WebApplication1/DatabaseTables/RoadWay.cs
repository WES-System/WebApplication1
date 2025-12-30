using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApplication1.DatabaseTables
{
    /// <summary>
    /// 巷道
    /// </summary>
    public class RoadWay : FreeSqlDateArgsBase, ICloneable
    {
        /// <summary>
        /// 巷道名称
        /// </summary>
        [Column(StringLength = 100)]
        public string RoadWayName { get; set; }

        /// <summary>
        /// 巷道编码
        /// </summary>
        [Column(StringLength = 50)]
        public string RoadWayCode { get; set; }

        /// <summary>
        /// 启用标识
        /// </summary>
        [Column]
        public bool IsRun { get; set; }

        /// <summary>
        /// 状态：0-正常, 1-维护中, 2-停用
        /// </summary>
        [Column(MapType = typeof(string))]
        public RoadWayStatus Status { get; set; } = RoadWayStatus.Normal;

        /// <summary>
        /// 优先级(越大越高)
        /// </summary>
        [Column]
        public int InitPriority { get; set; } = 1;

        /// <summary>
        /// 当前位置的机械臂
        /// </summary>
        [Navigate(nameof(RoboticArm.CurrentFloorCodeId))]
        [JsonIgnore]
        public List<RoboticArm> RoboticArms { get; set; }

        [Navigate(nameof(FloorCode.ParentId))]
        [JsonIgnore]
        public List<FloorCode> FloorCodes { get; set; }

        public object Clone() => MemberwiseClone();
    }

    /// <summary>
    /// 地码状态枚举
    /// </summary>
    public enum RoadWayStatus
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 0,
        /// <summary>
        /// 占用
        /// </summary>
        Occupied = 2,
        /// <summary>
        /// 维护中
        /// </summary>
        Maintenance = 3,
        /// <summary>
        /// 禁用
        /// </summary>
        Disabled = 4
    }

}
