using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WESEasySystem.Model
{
    /// <summary>
    /// 任务进度
    /// </summary>
    public enum CompletionEnum
    {
        /// <summary>
        /// 未开始
        /// </summary>
        Unhandled = 0,
        /// <summary>
        /// 进行中
        /// </summary>
        Processing = 1,
        /// <summary>
        /// 右相机
        /// </summary>
        URRight = 2,
        /// <summary>
        /// 左相机
        /// </summary>
        URLeft = 3,
        /// <summary>
        /// 插线完成
        /// </summary>
        URProduct = 4,
        /// <summary>
        /// 流程完成
        /// </summary>
        Completed = 5,
        /// <summary>
        /// 流程取消
        /// </summary>
        Cancel = 6,
        /// <summary>
        /// 错误
        /// </summary>
        Error = 7,
        /// <summary>
        /// 触发
        /// </summary>
        Trigger = 8,
        /// <summary>
        /// 码垛
        /// </summary>
        Stacking = 9,

        /// <summary>
        /// 执行中
        /// </summary>
        Executing = 10,
        /// <summary>
        /// 等待中
        /// </summary>
        Waiting = 11
    }
}