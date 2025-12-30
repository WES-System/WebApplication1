using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 建模表
    /// </summary>
    [Index("uk_ModelingTableModeling", "Modeling", true)]
    public class ModelingTable : FreeSqlDateArgsBase
    {
        /// <summary>
        /// 模板标识
        /// </summary>
        public string Modeling { get; set; }

        /// <summary>
        /// 防火标签判断
        /// </summary>
        public bool FireLabel { get; set; }

        /// <summary>
        /// 正向旋转判断
        /// </summary>
        public bool PositiveRotation { get; set; }

        /// <summary>
        /// ShipingMarck标签判断
        /// </summary>
        public bool ShippingMark { get; set; }

        /// <summary>
        /// 9SLable标签判断
        /// </summary>
        public bool The9SLable { get; set; }

        /// <summary>
        /// ShippingLabe标签判断
        /// </summary>
        public bool ShippingLabe { get; set; }

        /// <summary>
        /// 模板长度
        /// </summary>
        public double ModelingLength { get; set; }

        /// <summary>
        /// 模板宽度
        /// </summary>
        public double ModelingWidth { get; set; }

        /// <summary>
        /// 模板高度
        /// </summary>
        public double ModelingHeight { get; set; }

        //子表标记

        [Navigate(nameof(ModelingLableTable.ParentId))]
        public List<ModelingLableTable> ModelingLableList { get; set; }
    }
}
