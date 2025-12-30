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
    /// 日志记录
    /// </summary>
    public class Log4NetTable : FreeSqlDateArgsBase
    {
        /// <summary>
        /// 方法名
        /// </summary>
        public string Interface { get; set; }

        /// <summary>
        /// 行为
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 请求
        /// </summary>
       [Column(StringLength = -1)]
        public string Request { get; set; }

        /// <summary>
        /// 答复
        /// </summary>
        [Column(StringLength = -1)]
        public string Response { get; set; }

        /// <summary>
        /// 耗时
        /// </summary>
        public string Time { get; set; }

        /// <summary>
        /// 耗时
        /// </summary>
        public string StatusCode { get; set; }

        public string IP { get; set; }

        /// <summary>
        /// 浏览器
        /// </summary>
        public string Browser { get; set; }

        /// <summary>
        /// 操作系统
        /// </summary>
        public string Os { get; set; }

        /// <summary>
        /// 设备
        /// </summary>
        public string Device { get; set; }

        /// <summary>
        /// 浏览器信息
        /// </summary>
        public string BrowserInfo { get; set; }

    }
}
