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
    /// 物料表
    /// </summary>
    [Table(Name = "Material")]
    //[Index("idx_material_code", nameof(MachineCode), IsUnique = true)]
    public class Material : FreeSqlDateArgsBase, ICloneable
    {
        /// <summary>
        /// 机台编码
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string MachineCode { get; set; }

        /// <summary>
        /// 载具编码
        /// </summary>
        [Column]
        [DataMember]
        public string CarrierCode { get; set; }

        /// <summary>
        /// 架位编码
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string ShelfCode { get; set; }

        /// <summary>
        /// 入库货架位置
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string InboundShelfLocation { get; set; }

        /// <summary>
        /// 入库货架位置
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string SecondInboundShelfLocation { get; set; }

        /// <summary>
        /// 出库货架位置
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string OutboundShelfLocation { get; set; }

        /// <summary>
        /// 当前货架码
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string FloorCode { get; set; }

        /// <summary>
        /// 入库线别
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string InboundLine { get; set; }

        /// <summary>
        /// 出库线别
        /// </summary>
        [Column(IsNullable = true)]
        [DataMember]
        public string OutboundLine { get; set; }

        /// <summary>
        /// 状态：0-正常, 1-入库, 2-出库
        /// </summary>
        [Column(MapType = typeof(string))]
        [DataMember]
        public MaterialStatus Status { get; set; }

        /// <summary>
        /// 机械臂编码
        /// </summary>
        [Column(MapType = typeof(string), IsNullable = true)]
        [DataMember]
        public RobotCode RobotCode { get; set; }

        [Column(IsNullable = true)]
        [DataMember]
        public string RobotName { get; set; }

        [Column]
        [DataMember]
        public bool FristTimes { get; set; } = true;

        [Column]
        [DataMember]
        public bool SecondTimes { get; set; } = true;

        [Column]
        [DataMember]
        public bool ThirdTimes { get; set; } = true;

        /// <summary>
        /// 物料描述
        /// </summary>
        [Column(StringLength = -1, IsNullable = true)] // -1表示TEXT类型
        public string Description { get; set; }

        /// <summary>
        /// 物料尺寸
        /// </summary>
        [Column(StringLength = 50, IsNullable = true)]
        public string Size { get; set; }

        /// <summary>
        /// 物料重量
        /// </summary>
        [Column(Precision = 10, Scale = 2, IsNullable = true)]
        public decimal? Weight { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        [Column]
        [DataMember]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 优先级(越大越高)
        /// </summary>
        [Column]
        [DataMember]
        public int InitPriority { get; set; } = 1;

        /// <summary>
        /// 存储该物料的货位
        /// </summary>
        [Navigate(nameof(ShelfLocation.MaterialId))]
        [JsonIgnore]
        public List<ShelfLocation> Locations { get; set; }

        /// <summary>
        /// 入库记录
        /// </summary>
        [Navigate(nameof(InboundRecord.MaterialId))]
        [JsonIgnore]
        public List<InboundRecord> InboundRecords { get; set; }

        /// <summary>
        /// 出库记录
        /// </summary>
        [Navigate(nameof(OutboundRecord.MaterialId))]
        [JsonIgnore]
        public List<OutboundRecord> OutboundRecords { get; set; }
        public object Clone() => MemberwiseClone();
    }

    /// <summary>
    /// 货架状态枚举
    /// </summary>
    public enum MaterialStatus
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 0,
        /// <summary>
        /// 入库
        /// </summary>
        InboundRecord = 1,
        /// <summary>
        /// 出库
        /// </summary>
        OutboundRecord = 2,
        /// <summary>
        /// 完成
        /// </summary>
        Completed = 3,
        /// <summary>
        /// 入库完成
        /// </summary>
        InboundCompleted = 4,
        /// <summary>
        /// 出库完成
        /// </summary>
        OutboundCompleted = 5,
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 6
    }
}
