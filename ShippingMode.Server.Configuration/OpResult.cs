using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingMode.Server.Configuration
{
	public class OpResult
	{
		public int ErrCode
		{
			get;
			set;
		} = 10000;


		public bool IsSuccess
		{
			get;
			set;
		}

		public string Message
		{
			get;
			set;
		}

		public OpResult()
		{
		}

		public OpResult(string msg)
		{
			Message = msg;
		}

		public OpResult(int err, string msg)
		{
			ErrCode = err;
			Message = msg;
		}

		public void CopyErrorFromOther<TResult>(TResult result) where TResult : OpResult
		{
			if (result != null)
			{
				ErrCode = result.ErrCode;
				Message = result.Message;
			}
		}

		public static OpResult<T> CreateFailedResult<T>(OpResult result)
		{
			return new OpResult<T>
			{
				ErrCode = result.ErrCode,
				Message = result.Message
			};
		}
	}

	public class OpResult<T> : OpResult
	{
		public T Any1
		{
			get;
			set;
		}

		public OpResult()
		{
		}

		public OpResult(string msg)
			: base(msg)
		{
		}

		public OpResult(int err, string msg)
			: base(err, msg)
		{
		}
	}


	public class OpResult<T, T1> : OpResult
	{
		public T Any1
		{
			get;
			set;
		}

		public T1 Any2
		{
			get;
			set;
		}

		public OpResult()
		{
		}

		public OpResult(string msg)
			: base(msg)
		{
		}

		public OpResult(int err, string msg)
			: base(err, msg)
		{
		}
	}
}
