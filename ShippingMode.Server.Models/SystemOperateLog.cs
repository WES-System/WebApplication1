using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
	/// <summary>
	///  操作日志
	/// </summary>
	[Table("sys_operate_log")]
	public class SystemOperateLog
	{

		/// <summary>
		/// 编号
		/// </summary>
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("id")]
		public long Id { get; set; }
		/// <summary>
		/// ip地址
		/// </summary>
		[Column("iP")]
		public string IP { get; set; }


		/// <summary>
		/// 接口名称
		/// </summary>
		[Column("apiLabel")]
		public string ApiLabel { get; set; }

		/// <summary>
		/// 提交方式
		/// </summary>
		[Column("apiMethod")]
		public string ApiMethod { get; set; }

		/// <summary>
		/// 接口地址
		/// </summary>
		[Column("apiPath")]
		public string ApiPath { get; set; }


		/// <summary>
		/// 状态
		/// </summary>
		[Column("logStatus")]
		public int? LogStatus { get; set; }


		/// <summary>
		/// 操作参数
		/// </summary>
		[Column("params")]
		public string Params { get; set; }

		/// <summary>
		/// 结果
		/// </summary>
		[JsonProperty]
		[Column("result")]
		public string Result { get; set; }


		/// <summary>
		/// 昵称
		/// </summary>
		[Column("nickName")]
		public string NickName { get; set; }


		/// <summary>
		/// 浏览器
		/// </summary>
		[JsonProperty]
		[Column("browser")]
		public string Browser { get; set; }

		/// <summary>
		/// 操作系统
		/// </summary>
		[Column("os")]
		public string Os { get; set; }

		/// <summary>
		/// 设备
		/// </summary>
		[Column("device")]
		public string Device { get; set; }

		/// <summary>
		/// 浏览器信息
		/// </summary>
		[Column("browserInfo")]
		public string BrowserInfo { get; set; }

		/// <summary>
		/// 耗时（毫秒）
		/// </summary>
		[Column("elapsedMilliseconds")]
		public long ElapsedMilliseconds { get; set; }

		/// <summary>
		/// 删除标志
		/// </summary>
		[Column("deleteMark")]
		public bool? DeleteMark { get; set; }



		/// <summary>
		/// 创建时间
		/// </summary>
		[Column("createTime")]
		public DateTime? CreateTime { get; set; }

		/// <summary>
		/// 编辑时间
		/// </summary>
		[Column("modifyTime")]
		public DateTime? ModifyTime { get; set; }

		[Column("createUser")]
		public string CreateUser { get; set; }

		[Column("modifyUser")]
		public string ModifyUser { get; set; }


	}
}
