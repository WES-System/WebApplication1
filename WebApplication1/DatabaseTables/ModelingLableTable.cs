using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 建模标签表
    /// </summary>
    public class ModelingLableTable : FreeSqlDateArgsBase
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签角度
        /// </summary>
        public double Rotation { get; set; }
        /// <summary>
        /// 标签X
        /// </summary>
        public double ModelingX { get; set; }

        /// <summary>
        /// 标签Y
        /// </summary>
        public double ModelingY { get; set; }

        /// <summary>
        /// 点位X
        /// </summary>
        public double PointX { get; set; }

        /// <summary>
        /// 点位Y
        /// </summary>
        public double PointY { get; set; }

        //父表标记
        public long ParentId { get; set; }

        [Navigate(nameof(ParentId))]
        [JsonIgnore]
        public ModelingTable Parent { get; set; }
    }
}
