using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSqlHostingUtils
{
    class GenericsContainer<T_object> where T_object : FreeSqlDateArgsBase, new()
    {

        #region 推送器队列

        #region PusherChange_TaskQueue，推送器{"数据更新"}，常规操作，异步队列

        /// <summary>
        /// 任务队列：PusherChange_TaskQueue，推送器{"数据更新"}，常规操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue PusherChange_TaskQueue { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Debug_TaskQueue_Text，推送器{"调试"}，文本操作，异步队列

        /// <summary>
        /// 任务队列：Debug_TaskQueue_Text，推送器{"调试"}，文本操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Debug_TaskQueue_Text { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Debug_TaskQueue_Single，推送器{"调试"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Debug_TaskQueue_Single，推送器{"调试"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Debug_TaskQueue_Single { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Debug_TaskQueue_IEnumerable，推送器{"调试"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Debug_TaskQueue_IEnumerable，推送器{"调试"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Debug_TaskQueue_IEnumerable { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Info_TaskQueue_Text，推送器{"消息"}，文本操作，异步队列

        /// <summary>
        /// 任务队列：Info_TaskQueue_Text，推送器{"消息"}，文本操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Info_TaskQueue_Text { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Info_TaskQueue_Single，推送器{"消息"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Info_TaskQueue_Single，推送器{"消息"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Info_TaskQueue_Single { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Info_TaskQueue_IEnumerable，推送器{"消息"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Info_TaskQueue_IEnumerable，推送器{"消息"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Info_TaskQueue_IEnumerable { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Warn_TaskQueue_Text，推送器{"警告"}，文本操作，异步队列

        /// <summary>
        /// 任务队列：Warn_TaskQueue_Text，推送器{"警告"}，文本操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Warn_TaskQueue_Text { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Warn_TaskQueue_Single，推送器{"警告"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Warn_TaskQueue_Single，推送器{"警告"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Warn_TaskQueue_Single { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion  

        #region Warn_TaskQueue_IEnumerable，推送器{"警告"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Warn_TaskQueue_IEnumerable，推送器{"警告"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Warn_TaskQueue_IEnumerable { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Error_TaskQueue_Text，推送器{"错误"}，文本操作，异步队列

        /// <summary>
        /// 任务队列：Error_TaskQueue_Text，推送器{"错误"}，文本操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Error_TaskQueue_Text { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Error_TaskQueue_Single，推送器{"错误"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Error_TaskQueue_Single，推送器{"错误"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Error_TaskQueue_Single { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Error_TaskQueue_IEnumerable，推送器{"错误"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Error_TaskQueue_IEnumerable，推送器{"错误"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Error_TaskQueue_IEnumerable { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #endregion


        #region 监听器队列

        #region Listener_Add_TaskQueue，监听器{"添加"}，常规操作，异步队列

        /// <summary>
        /// 任务队列：Listener_Add_TaskQueue，监听器{"添加"}，常规操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Listener_Add_TaskQueue { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Listener_Delete_TaskQueue，监听器{"删除"}，常规操作，异步队列

        /// <summary>
        /// 任务队列：Listener_Delete_TaskQueue，监听器{"删除"}，常规操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Listener_Delete_TaskQueue { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Listener_Clear_TaskQueue，监听器{"清空"}，常规操作，异步队列

        /// <summary>
        /// 任务队列：Listener_Clear_TaskQueue，监听器{"清空"}，常规操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Listener_Clear_TaskQueue { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #endregion


        #region 操作器队列



        #region Insert_TaskQueue_Single_First，操作器{"新增"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Insert_TaskQueue_Single_First，操作器{"新增"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Insert_TaskQueue_Single_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Insert_TaskQueue_Single_Second，操作器{"新增"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Insert_TaskQueue_Single_Second，操作器{"新增"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Insert_TaskQueue_Single_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Insert_TaskQueue_IEnumerable_First，操作器{"新增"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Insert_TaskQueue_IEnumerable_First，操作器{"新增"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Insert_TaskQueue_IEnumerable_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Insert_TaskQueue_IEnumerable_Second，操作器{"新增"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Insert_TaskQueue_IEnumerable_Second，操作器{"新增"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Insert_TaskQueue_IEnumerable_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Delete_TaskQueue_Single_First，操作器{"删除"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Delete_TaskQueue_Single_First，操作器{"删除"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Delete_TaskQueue_Single_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Delete_TaskQueue_Single_Second，操作器{"删除"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Delete_TaskQueue_Single_Second，操作器{"删除"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Delete_TaskQueue_Single_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Delete_TaskQueue_IEnumerable_First，操作器{"删除"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Delete_TaskQueue_IEnumerable_First，操作器{"删除"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Delete_TaskQueue_IEnumerable_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Delete_TaskQueue_IEnumerable_Second，操作器{"删除"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Delete_TaskQueue_IEnumerable_Second，操作器{"删除"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Delete_TaskQueue_IEnumerable_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Update_TaskQueue_Single_First，操作器{"修改"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Update_TaskQueue_Single_First，操作器{"修改"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Update_TaskQueue_Single_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Update_TaskQueue_Single_Second，操作器{"修改"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Update_TaskQueue_Single_Second，操作器{"修改"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Update_TaskQueue_Single_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Update_TaskQueue_IEnumerable_First，操作器{"修改"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Update_TaskQueue_IEnumerable_First，操作器{"修改"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Update_TaskQueue_IEnumerable_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Update_TaskQueue_IEnumerable_Second，操作器{"修改"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Update_TaskQueue_IEnumerable_Second，操作器{"修改"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Update_TaskQueue_IEnumerable_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Select_TaskQueue_Single_First，操作器{"查询"}，单体操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Single_First，操作器{"查询"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_Single_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Single_Second，操作器{"查询"}，单体操作，异步队列
        /// <summary>
        /// 任务队列：Select_TaskQueue_Single_Second，操作器{"查询"}，单体操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_Single_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_IEnumerable_First，操作器{"查询"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_IEnumerable_First，操作器{"查询"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_IEnumerable_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_IEnumerable_Second，操作器{"查询"}，集合操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_IEnumerable_Second，操作器{"查询"}，集合操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_IEnumerable_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion


        #region Delete_TaskQueue_Conditions_First，操作器{"删除"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Delete_TaskQueue_Conditions_First，操作器{"删除"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Delete_TaskQueue_Conditions_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Delete_TaskQueue_Conditions_Second，操作器{"删除"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Delete_TaskQueue_Conditions_Second，操作器{"删除"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Delete_TaskQueue_Conditions_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Update_TaskQueue_Conditions_First，操作器{"修改"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Update_TaskQueue_Conditions_First，操作器{"修改"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Update_TaskQueue_Conditions_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Update_TaskQueue_Conditions_Second，操作器{"修改"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Update_TaskQueue_Conditions_Second，操作器{"修改"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Update_TaskQueue_Conditions_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Conditions_First，操作器{"查询"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Conditions_First，操作器{"查询"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_Conditions_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Conditions_Second，操作器{"查询"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Conditions_Second，操作器{"查询"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_Conditions_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Conditions_First，操作器{"分页查询"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Conditions_First，操作器{"分页查询"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_PageConditions_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Conditions_Second，操作器{"分页查询"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Conditions_Second，操作器{"分页查询"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_PageConditions_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Conditions_First，操作器{"分页查询"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Conditions_First，操作器{"数量查询"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_CountConditions_First { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #region Select_TaskQueue_Conditions_Second，操作器{"数量查询"}，条件操作，异步队列

        /// <summary>
        /// 任务队列：Select_TaskQueue_Conditions_Second，操作器{"分页查询"}，条件操作，异步队列
        /// </summary>
        internal static AsyncTaskQueue Select_TaskQueue_CountConditions_Second { get; set; } = new AsyncTaskQueue
        {
            AutoCancelPreviousTask = false, // 自动取消之前的任务
            UseSingleThread = true // 使用单线程执行任务
        };

        #endregion

        #endregion
    }
}
