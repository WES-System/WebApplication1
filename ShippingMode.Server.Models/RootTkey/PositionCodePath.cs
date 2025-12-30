using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FreeSql.DataAnnotations;
using Newtonsoft.Json;

namespace WESEasySystem.Model.Models
{
    /// <summary>
    /// 路径点信息
    /// </summary>
    [Table(Name = "PositionCodePaths")] 
    [Serializable] 
    public class PositionCodePath : RootEntityTkey<int> 
    {
        /// <summary>
        /// 目标路径序列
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


        /// <summary>
        /// 线体类别
        /// </summary>
        public string LineCategory { get; set; } 
        
        /// <summary>
        /// AGV模型ID
        /// </summary>
        public int AGVModelId { get; set; }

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
        
        /// <summary>
        /// AGV模型信息
        /// </summary>
        [Navigate(nameof(AGVModelId))]
        public virtual AGVModel AGVModel { get; set; } 
    }
}