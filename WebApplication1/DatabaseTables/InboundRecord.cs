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
    /// 入库记录表
    /// </summary>
    [Table(Name = "InboundRecord")]
    [Index("idx_inbound_record_no", nameof(RecordNo), IsUnique = true)]
    public class InboundRecord : FreeSqlDateArgsBase, ICloneable
    {
        /// <summary>
        /// 入库单号
        /// </summary>
        [Column(StringLength = 50, IsNullable = true)]
        public string RecordNo { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// 物料ID
        /// </summary>
        [Column(IsNullable = true)]
        public long MaterialId { get; set; }

        /// <summary>
        /// 机台编码
        /// </summary>
        [Column(IsNullable = true)]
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
        /// 入库货架位置
        /// </summary>
        [Column(IsNullable = true)]
        public string InboundShelfLocation { get; set; }

        /// <summary>
        /// 入库线别
        /// </summary>
        [Column(IsNullable = true)]
        public string InboundLine { get; set; }

        [Column(MapType = typeof(string), IsNullable = true)]
        [DataMember]
        public RobotCode InboundRobotCode { get; set; }

        [Column(IsNullable = true)]
        [DataMember]
        public string InboundRobotName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [Column(IsNullable = true)]
        public int? Quantity { get; set; }

        /// <summary>
        /// 源地码ID
        /// </summary>
        [Column(IsNullable = true)]
        public long SourceFloorCodeId { get; set; }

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
        /// 地码
        /// </summary>
        [Navigate(nameof(SourceFloorCodeId))]
        [JsonIgnore]
        public FloorCode SourceFloorCode { get; set; }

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
        public ShelfLocation ShelfLocation { get; set; }

        /// <summary>
        /// 机械臂
        /// </summary>
        [Navigate(nameof(RoboticArmId))]
        [JsonIgnore]
        public RoboticArm RoboticArm { get; set; }
        public object Clone() => MemberwiseClone();
    }


    /// <summary>
    /// 记录状态枚举（入库/出库）
    /// </summary>
    public enum RecordStatus
    {
        /// <summary>
        /// 待处理
        /// </summary>
        Pending = 0,
        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 1,
        /// <summary>
        /// 完成
        /// </summary>
        Completed = 2,
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 3
    }

}
