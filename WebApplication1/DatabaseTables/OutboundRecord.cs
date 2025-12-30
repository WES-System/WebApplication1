using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WebApplication1.DatabaseTables
{
    /// <summary>
    /// 出库记录表
    /// </summary>
    [Table(Name = "OutboundRecord")]
    [Index("idx_outbound_record_no", nameof(RecordNo), IsUnique = true)]
    public class OutboundRecord : FreeSqlDateArgsBase, ICloneable
    {
        /// <summary>
        /// 出库单号
        /// </summary>
        [Column(StringLength = 50)]
        public string RecordNo { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// 物料ID
        /// </summary>
        [Column(IsNullable = true)]
        public long MaterialId { get; set; }

        /// <summary>
        /// 机台编码
        /// </summary>
        [Column]
        public string MachineCode { get; set; }

        /// <summary>
        /// 载具编码
        /// </summary>
        [Column]
        public string CarrierCode { get; set; }

        /// <summary>
        /// 架位编码
        /// </summary>
        [Column(IsNullable = true)]
        public string ShelfCode { get; set; }

        /// <summary>
        /// 出库货架位置
        /// </summary>
        [Column(IsNullable = true)]
        public string OutboundShelfLocation { get; set; }

        /// <summary>
        /// 出库线别
        /// </summary>
        [Column(IsNullable = true)]
        public string OutboundLine { get; set; }

        [Column(MapType = typeof(string), IsNullable = true)]
        [DataMember]
        public RobotCode OutboundRobotCode { get; set; }

        [Column(IsNullable = true)]
        [DataMember]
        public string OutboundRobotName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [Column(IsNullable = true)]
        public int? Quantity { get; set; }

        /// <summary>
        /// 目标地码ID
        /// </summary>
        [Column(IsNullable = true)]
        public long? TargetFloorCodeId { get; set; }

        /// <summary>
        /// 货架ID
        /// </summary>
        [Column(IsNullable = true)]
        public long? ShelfId { get; set; }

        /// <summary>
        /// 货位ID
        /// </summary>
        [Column(IsNullable = true)]
        public long? LocationId { get; set; }

        /// <summary>
        /// 机械臂ID
        /// </summary>
        [Column(IsNullable = true)]
        public long? RoboticArmId { get; set; }

        /// <summary>
        /// 状态：0-待处理, 1-处理中, 2-完成, 3-失败
        /// </summary>
        [Column(MapType = typeof(string))]
        public RecordStatus Status { get; set; } = RecordStatus.Pending;

        /// <summary>
        /// 备注
        /// </summary>
        [Column(StringLength = -1)]
        public string Remark { get; set; }

        /// <summary>
        /// 物料
        /// </summary>
        [Navigate(nameof(MaterialId))]
        [JsonIgnore]
        public Material Material { get; set; }

        /// <summary>
        /// 目标地码
        /// </summary>
        [Navigate(nameof(TargetFloorCodeId))]
        [JsonIgnore]
        public FloorCode TargetFloorCode { get; set; }

        /// <summary>
        /// 货架
        /// </summary>
        [Navigate(nameof(ShelfId))]
        [JsonIgnore]
        public RuninShelf RuninShelf { get; set; }

        /// <summary>
        /// 货位
        /// </summary>
        [Navigate(nameof(LocationId))]
        [JsonIgnore]
        public ShelfLocation Location { get; set; }

        /// <summary>
        /// 机械臂
        /// </summary>
        [Navigate(nameof(RoboticArmId))]
        [JsonIgnore]
        public RoboticArm RoboticArm { get; set; }
        public object Clone() => MemberwiseClone();
    }

}
