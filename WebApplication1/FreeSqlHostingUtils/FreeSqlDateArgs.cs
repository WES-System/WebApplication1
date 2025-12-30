using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FreeSqlHostingUtils
{
    /// <summary>
    /// 数据库表单：父表
    /// </summary>
    [DataContract]
    public class FreeSqlDateArgsBase
    {
        /// <summary>
        /// 属性：主键
        /// </summary>
        [DataMember]
        [Column(IsPrimary = true, IsIdentity = true)]
        public long Id { get; set; }
        /// <summary>
        /// 属性：乐观锁
        /// </summary>
        [Column(IsVersion = true)]
        public long Version { get; set; }
        /// <summary>
        /// 属性：创建时间
        /// </summary>
        [DataMember]
        //[Column(CanUpdate = false)]
        [Column(ServerTime = DateTimeKind.Local, CanUpdate = false)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 属性：更新时间
        /// </summary>
        [Column(ServerTime = DateTimeKind.Local, CanUpdate = true)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 枚举：状态
        /// </summary>
        [Column(MapType = typeof(int))]
        public StateEnum State { get; set; }
        /// <summary>
        /// 忽略：错误信息
        /// </summary>
        [Column(IsIgnore = true)]
        [JsonIgnore]
        public Exception Error { get; set; }
        /// <summary>
        /// 忽略：执行结果
        /// </summary>
        [Column(IsIgnore = true)]
        [JsonIgnore]
        public FreeSqlDateResultEnum Result { get; set; }


    }

    public class PageResult<T>
    {
        public List<T> List { get; set; } = new List<T>();
        public long TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int PageCount { get; set; }
    }


    /// <summary>
    /// 枚举：数据库状态
    /// </summary>
    public enum StateEnum
    {
        /// <summary>
        /// 可用
        /// </summary>
        Ready = 0,
        /// <summary>
        /// 占用
        /// </summary>
        Busy = 1,
        /// <summary>
        /// 使用中
        /// </summary>
        Used = 2,
        /// <summary>
        /// 异常
        /// </summary>
        Exception = 3,
        /// <summary>
        /// 舍弃
        /// </summary>
        Abandon = 4,
        /// <summary>
        /// 销毁
        /// </summary>
        Destroyed = 5,
    }

    /// <summary>
    /// 枚举：数据库执行结果
    /// </summary>
    public enum FreeSqlDateResultEnum
    {
        /// <summary>
        /// 执行成功
        /// </summary>
        OK = 0,
        /// <summary>
        /// 执行失败
        /// </summary>
        NG = 1,
    }
}
