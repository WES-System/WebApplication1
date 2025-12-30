using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 物料枚举
    /// </summary>
    public enum MaterialEnum
    {
        /// <summary>
        /// 机台
        /// </summary>
        Products = 0,
        /// <summary>
        /// 打包箱
        /// </summary>
        Containers = 1,
        /// <summary>
        /// 不打包
        /// </summary>
        NotPacked = 2,
    }

    /// <summary>
    /// 打包枚举
    /// </summary>
    public enum PackingEnum
    {
        /// <summary>
        /// 打包
        /// </summary>
        Packing = 0,
        /// <summary>
        /// 不打包
        /// </summary>
        NotPacking = 1,
    }

    /// <summary>
    /// 工站枚举
    /// </summary>
    public enum StationEnum
    {
        /// <summary>
        /// 默认
        /// </summary>
        Default = 0,
        /// <summary>
        /// 线体
        /// </summary>
        Line = 1,
        /// <summary>
        /// 贴标机
        /// </summary>
        Label = 2,
        /// <summary>
        /// 封箱机
        /// </summary>
        Sealing = 3,
        /// <summary>
        /// 装箱机
        /// </summary>
        Packing = 4,
        /// <summary>
        /// 装箱机
        /// </summary>
        Belt = 5,

    }

    /// <summary>
    /// 关卡枚举
    /// </summary>
    public enum CheckPointEnum
    {
        /// <summary>
        /// 无关卡
        /// </summary>
        Default = 0,

        /// <summary>
        /// 顺序关卡
        /// </summary>
        Order = 1,

        /// <summary>
        /// 单元关卡
        /// </summary>
        Unit = 2,

        /// <summary>
        /// 标签关卡
        /// </summary>
        Label = 3,

        /// <summary>
        /// 标签关卡
        /// </summary>
        PakingList = 4,

        /// <summary>
        /// 托管关卡
        /// </summary>
        TrusteeShip = 5,

    }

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

    /// <summary>
    /// 运行枚举
    /// </summary>
    public enum RuntimeEnum
    {
        /// <summary>
        /// 正常运行
        /// </summary>
        Running = 0,
        /// <summary>
        /// 错误警告
        /// </summary>
        Error = 1,
    }

    public enum PackingListEnum
    {
        /// <summary>
        /// 错误警告
        /// </summary>
        PackingList = 0,
        /// <summary>
        /// 结果允许
        /// </summary>
        POD = 1,
    }
    
}
