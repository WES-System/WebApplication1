using log4net;
using log4net.Config;
using log4net.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace FreeSqlHostingUtils
{
    public partial class FreeSqlControl
    {
        #region 嵌套类：泛型推送事件

        /// <summary>
        /// 嵌套，泛型事件的类
        /// </summary>
        /// <typeparam name="T_object">泛型的类型</typeparam>
        public class GenericsLogEvent<T_object> where T_object : FreeSqlDateArgsBase, new()
        {

            #region 嵌套声明，Log4net接口

            private static volatile ILog _Logger;

            private static readonly object LockLogger = new object();
            private static ILog Logger
            {
                get
                {
                    if (_Logger == null)
                    {
                        lock (LockLogger)
                        {
                            if (_Logger == null)
                            {
                                ILoggerRepository rep = LogManager.CreateRepository(Guid.NewGuid().ToString());

                                FreeSqlDatabaseToLog4netXmlString tempControlXml = new FreeSqlDatabaseToLog4netXmlString();

                                Log4net_XmlMessage log4net_XmlMessage = tempControlXml.CreatXMLString();

                                string tempType = typeof(T_object).Name;

                                string tempGenericsEventType = $"GenericsEvent：{tempType}";

                                string result = tempControlXml.InsertXMLString(ref log4net_XmlMessage, tempGenericsEventType, "Logs", "Database：Generics");

                                XmlDocument log4netConfig = new XmlDocument();

                                log4netConfig.LoadXml(result);

                                XmlConfigurator.Configure(rep, log4netConfig["log4net"]);

                                _Logger = LogManager.GetLogger(rep.Name, tempGenericsEventType);
                            }
                        }
                    }
                    return _Logger;
                }
            }

            #endregion 

            #region 嵌套声明，泛型事件

            /// <summary>
            /// 泛型声明：泛型{"数据更新"}事件
            /// </summary>
            public static event Action<T_object> OnPusherChangeEvent;

            /// <summary>
            /// 泛型声明：推送泛型{"调试"}事件
            /// </summary>
            public static event Action<string> OnDebugPushEvent;

            /// <summary>
            /// 泛型声明：推送泛型{"消息"}事件
            /// </summary>
            public static event Action<string> OnInfoPushEvent;

            /// <summary>
            /// 泛型声明：推送泛型{"错误"}事件
            /// </summary>
            public static event Action<string, Exception> OnErrorPushEvent;

            /// <summary>
            /// 泛型声明：推送泛型{"警告"}事件
            /// </summary>
            public static event Action<string, Exception> OnWarnPushEvent;

            /// <summary>
            /// 泛型声明：推送泛型{"失败"}事件
            /// </summary>
            public static event Action<string, Exception> OnFatalPushEvent;

            #endregion


            #region PusherChange，推送泛型{"数据更新"}事件，监听数据，推送更新

            /// <summary>
            /// 字段锁：PusherChange，推送泛型{"数据更新"}事件，监听数据，推送更新，操作的锁
            /// </summary>
            private static readonly object LockPusherChange = new object();

            /// <summary>
            /// 内部方法：PusherChange，推送泛型{"数据更新"}事件，监听数据，推送更新
            /// </summary>
            /// <param name="t_object">{"数据更新"}的实体</param>
            internal static void PusherChange(T_object t_object)
            {
                lock (LockPusherChange)
                {
                    string noteMessage = $"PusherChange，推送泛型{"数据更新"}事件，监听数据，推送更新";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnPusherChangeEvent"}";
                        if (OnPusherChangeEvent != null)
                        {
                            OnPusherChangeEvent?.Invoke(t_object);
                            lableMessage = $"__{"有注册"}__{"OnPusherChangeEvent"}";
                        }
                        string tempJson = JsonConvert.SerializeObject(t_object);
                        Logger.Info($"{noteMessage}{lableMessage}：[{ typeof(T_object).Name}]\r\n内容！{tempJson}");

                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion


            #region Debug，推送泛型{"调试"}事件，文本操作

            /// <summary>
            /// 字段锁：Debug，推送泛型{"调试"}事件，文本操作，操作的锁
            /// </summary>
            private static readonly object LockDebugText = new object();

            /// <summary>
            /// 内部方法：Debug，推送泛型{"调试"}事件，文本操作
            /// </summary>
            /// <param name="message">{"调试"}的本体</param>
            internal static void Debug(string message)
            {
                lock (LockDebugText)
                {
                    string noteMessage = $"Debug，推送泛型{"调试"}事件，文本操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnDebugPushEvent"}";
                        if (OnDebugPushEvent != null)
                        {
                            OnDebugPushEvent?.Invoke(message);
                            lableMessage = $"__{"有注册"}__{"OnDebugPushEvent"}";

                        }
                        Logger.Debug($"{noteMessage}{lableMessage}：[{ typeof(T_object).Name}]\r\n内容！{ message}");

                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

            #region Debug，推送泛型{"调试"}事件，单体操作

            /// <summary>
            /// 字段锁：Debug，推送泛型{"调试"}事件，单体操作，操作的锁
            /// </summary>
            private static readonly object LockDebugSingle = new object();

            /// <summary>
            /// 内部方法：Debug，推送泛型{"调试"}事件，单体操作
            /// </summary>
            /// <param name="message">{"调试"}的本体</param>
            /// <param name="t_Object">{"调试"}的实体</param>
            internal static void Debug(string message, T_object t_Object)
            {
                lock (LockDebugSingle)
                {
                    string noteMessage = $"Debug，推送泛型{"调试"}事件，单体操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnDebugPushEvent"}";
                        if (OnDebugPushEvent != null)
                        {
                            OnDebugPushEvent?.Invoke(message);
                            lableMessage = $"__{"有注册"}__{"OnDebugPushEvent"}";
                        }
                        Logger.Debug($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}][对象成员：{JsonConvert.SerializeObject(t_Object)}]\r\n内容！{message}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

            #region Debug，推送泛型{"调试"}事件，集合操作

            /// <summary>
            /// 字段锁：Debug，推送泛型{"调试"}事件，集合操作，操作的锁
            /// </summary>
            private static readonly object LockDebugIEnumerable = new object();

            /// <summary>
            /// 内部方法：Debug，推送泛型{"调试"}事件，集合操作
            /// </summary>
            /// <param name="message">{"调试"}的本体</param>
            /// <param name="t_ObjectList">{"调试"}的实体</param>
            internal static void Debug(string message, List<T_object> t_ObjectList)
            {
                lock (LockDebugIEnumerable)
                {
                    string noteMessage = $"Debug，推送泛型{"调试"}事件，集合操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnDebugPushEvent"}";
                        if (OnDebugPushEvent != null)
                        {
                            OnDebugPushEvent?.Invoke(message);
                            lableMessage = $"__{"有注册"}__{"OnDebugPushEvent"}t";
                        }
                        Logger.Debug($"{"消息推送"}{lableMessage}：[{typeof(T_object).Name}][对象成员集合：{JsonConvert.SerializeObject(t_ObjectList)}]\r\n内容！{message}");

                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion


            #region Info，推送泛型{"消息"}事件，文本操作

            /// <summary>
            /// 字段锁：Info，推送泛型{"消息"}事件，文本操作，操作的锁
            /// </summary>
            private static readonly object LockInfoText = new object();

            /// <summary>
            /// 内部方法：Info，推送泛型{"消息"}事件，文本操作
            /// </summary>
            /// <param name="message">{"消息"}的本体</param>
            internal static void Info(string message)
            {
                lock (LockInfoText)
                {
                    string noteMessage = $"Info，推送泛型{"消息"}事件，文本操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnInfoPushEvent"}";
                        if (OnInfoPushEvent != null)
                        {
                            OnInfoPushEvent?.Invoke(message);
                            lableMessage = $"__{"有注册"}__{"OnLogPushEvent"}";

                        }
                        Logger.Info($"{noteMessage}{lableMessage}：[{ typeof(T_object).Name}]\r\n内容！{ message}");

                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

            #region Info，推送泛型{"消息"}事件，单体操作

            /// <summary>
            /// 字段锁：Info，推送泛型{"消息"}事件，单体操作，操作的锁
            /// </summary>
            private static readonly object LockInfoSingle = new object();

            /// <summary>
            /// 内部方法：Info，推送泛型{"消息"}事件，单体操作
            /// </summary>
            /// <param name="message">{"消息"}的本体</param>
            /// <param name="t_Object">{"消息"}的实体</param>
            internal static void Info(string message, T_object t_Object)
            {
                lock (LockInfoSingle)
                {
                    string noteMessage = $"Log，推送泛型{"消息"}事件，单体操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnLogPushEvent"}";
                        if (OnInfoPushEvent != null)
                        {
                            OnInfoPushEvent?.Invoke(message);
                            lableMessage = $"__{"有注册"}__{"OnLogPushEvent"}";
                        }
                        Logger.Info($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}][对象成员：{JsonConvert.SerializeObject(t_Object)}]\r\n内容！{message}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

            #region Info，推送泛型{"消息"}事件，集合操作

            /// <summary>
            /// 字段锁：Info，推送泛型{"消息"}事件，集合操作，操作的锁
            /// </summary>
            private static readonly object LockInfoIEnumerable = new object();

            /// <summary>
            /// 内部方法：Info，推送泛型{"消息"}事件，集合操作
            /// </summary>
            /// <param name="message">{"消息"}的本体</param>
            /// <param name="t_ObjectList">{"消息"}的实体</param>
            internal static void Info(string message, List<T_object> t_ObjectList)
            {
                lock (LockInfoIEnumerable)
                {
                    string noteMessage = $"Info，推送泛型{"消息"}事件，集合操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnLogPushEvent"}";
                        if (OnInfoPushEvent != null)
                        {
                            OnInfoPushEvent?.Invoke(message);
                            lableMessage = $"__{"有注册"}__{"OnLogPushEvent"}";
                        }
                        Logger.Info($"{"消息推送"}{lableMessage}：[{typeof(T_object).Name}][对象成员集合：{JsonConvert.SerializeObject(t_ObjectList)}]\r\n内容！{message}");

                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion


            #region Warn，推送泛型{"警告"}事件，文本操作

            /// <summary>
            /// 字段锁：Warn，推送泛型{"警告"}事件，文本操作，操作的锁
            /// </summary>
            private static readonly object LockWarnText = new object();

            /// <summary>
            /// 内部方法：Warn，推送泛型{"警告"}事件，文本操作
            /// </summary>
            /// <param name="message">{"警告"}的内容</param>
            /// <param name="exception">{"警告"}的实体</param>
            internal static void Warn(string message, Exception exception)
            {
                lock (LockWarnText)
                {
                    string noteMessage = $"Warn，推送泛型{"警告"}事件，文本操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnWarnPushEvent"}";
                        if (OnWarnPushEvent != null)
                        {
                            OnWarnPushEvent?.Invoke(message, exception);
                            lableMessage = $"__{"有注册"}__{"OnWarnPushEvent"}";

                        }
                        Logger.Warn($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}]\r\n内容！{message}\r\n实体！{exception}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }
            #endregion

            #region Warn，推送泛型{"警告"}事件，单体操作

            /// <summary>
            /// 字段锁：Warn，推送泛型{"警告"}事件，单体操作，单体操作，操作的锁
            /// </summary>
            private static readonly object LockWarnSingle = new object();

            /// <summary>
            /// 内部方法：Warn，推送泛型{"警告"}事件，单体操作
            /// </summary>
            /// <param name="message">{"警告"}的内容</param>
            /// <param name="exception">{"警告"}的实体</param>
            /// <param name="t_Object">{"警告"}的实体</param>
            internal static void Warn(string message, Exception exception, T_object t_Object)
            {
                lock (LockWarnSingle)
                {
                    string noteMessage = $"Warn，推送泛型{"警告"}事件，单体操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnWarnPushEvent"}";
                        if (OnWarnPushEvent != null)
                        {
                            OnWarnPushEvent?.Invoke(message, exception);
                            lableMessage = $"__{"有注册"}__{"OnWarnPushEvent"}";
                        }
                        Logger.Warn($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}][对象成员：{JsonConvert.SerializeObject(t_Object)}]\r\n内容！{message}\r\n实体！{exception}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

            #region Warn，推送泛型{"警告"}事件，集合操作

            /// <summary>
            /// 字段锁：Warn，推送泛型{"警告"}事件，集合操作，操作的锁
            /// </summary>
            private static readonly object LockWarnIEnumerable = new object();

            /// <summary>
            /// 内部方法：Warn，推送泛型{"警告"}事件，集合操作
            /// </summary>
            /// <param name="message">{"警告"}的本体</param>
            /// <param name="exception">{"警告"}的内容</param>
            /// <param name="t_ObjectList">{"警告"}的实体</param>
            internal static void Warn(string message, Exception exception, List<T_object> t_ObjectList)
            {
                lock (LockWarnIEnumerable)
                {
                    string noteMessage = $"Warn，推送泛型{"警告"}事件，集合操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnWarnPushEvent"}";
                        if (OnWarnPushEvent != null)
                        {
                            OnWarnPushEvent?.Invoke(message, exception);
                            lableMessage = $"__{"有注册"}__{"OnWarnPushEvent"}";

                        }

                        Logger.Warn($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}][对象成员集合：{JsonConvert.SerializeObject(t_ObjectList)}]\r\n内容！{message}\r\n实体！{exception}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion


            #region Error，推送泛型{"错误"}事件，文本操作

            /// <summary>
            /// 字段锁：Error，推送泛型{"错误"}事件，文本操作，操作的锁
            /// </summary>
            private static readonly object LockErrorText = new object();

            /// <summary>
            /// 内部方法：Error，推送泛型{"错误"}事件，文本操作
            /// </summary>
            /// <param name="message">{"错误"}的本体</param>
            internal static void Error(string message, Exception exception)
            {
                lock (LockErrorText)
                {
                    string noteMessage = $"Error，推送泛型{"错误"}事件，文本操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnErrorPushEvent"}";
                        if (OnErrorPushEvent != null)
                        {
                            OnErrorPushEvent?.Invoke(message, exception);
                            lableMessage = $"__{"有注册"}__{"OnErrorPushEvent"}";

                        }
                        Logger.Error($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}]\r\n内容！{message}\r\n提醒！{exception}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }
            #endregion

            #region Error，推送泛型{"错误"}事件，单体操作

            /// <summary>
            /// 字段锁：Error，推送泛型{"错误"}事件，单体操作，单体操作，操作的锁
            /// </summary>
            private static readonly object LockErrorSingle = new object();

            /// <summary>
            /// 内部方法：Error，推送泛型{"错误"}事件，单体操作
            /// </summary>
            /// <param name="message">{"错误"}的本体</param>
            /// <param name="exception">{"错误"}的内容</param>
            /// <param name="t_Object">{"错误"}的实体</param>
            internal static void Error(string message, Exception exception, T_object t_Object)
            {
                lock (LockErrorSingle)
                {
                    string noteMessage = $"Error，推送泛型{"错误"}事件，单体操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnErrorPushEvent"}";
                        if (OnErrorPushEvent != null)
                        {
                            OnErrorPushEvent?.Invoke(message, exception);
                            lableMessage = $"__{"有注册"}__{"OnErrorPushEvent"}";
                        }
                        Logger.Error($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}][对象成员：{JsonConvert.SerializeObject(t_Object)}]\r\n内容！{message}\r\n提醒！{exception}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

            #region Error，推送泛型{"错误"}事件，集合操作

            /// <summary>
            /// 字段锁：Error，推送泛型{"错误"}事件，集合操作，操作的锁
            /// </summary>
            private static readonly object LockErrorIEnumerable = new object();

            /// <summary>
            /// 内部方法：Error，推送泛型{"错误"}事件，集合操作
            /// </summary>
            /// <param name="message">{"错误"}的本体</param>
            /// <param name="exception">{"错误"}的内容</param>
            /// <param name="t_ObjectList">{"错误"}的实体</param>
            internal static void Error(string message, Exception exception, List<T_object> t_ObjectList)
            {
                lock (LockErrorIEnumerable)
                {
                    string noteMessage = $"Error，推送泛型{"错误"}事件，集合操作";
                    try
                    {
                        string lableMessage = $"__{"未注册"}__{"OnErrorPushEvent"}";
                        if (OnErrorPushEvent != null)
                        {
                            OnErrorPushEvent?.Invoke(message, exception);
                            lableMessage = $"__{"有注册"}__{"OnErrorPushEvent"}";

                        }
                        Logger.Error($"{noteMessage}{lableMessage}：[{typeof(T_object).Name}][对象成员集合：{JsonConvert.SerializeObject(t_ObjectList)}]\r\n内容！{message}\r\n提醒！{exception}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(noteMessage, ex);
                    }
                }
            }

            #endregion

        }

        #endregion

        #region 动态方法：推送器操作

        #region PusherChange，推送器{"数据更新"}推送，常规操作，动态

        private async Task<bool> PusherChange<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await PusherChange_Assignment(GenericsContainer<T_object>.PusherChange_TaskQueue, t_object);
        }

        private async Task<bool> PusherChange_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"PusherChange，推送器{"数据更新"}推送，单体操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    if (FreeSqlDateDicBase<T_object>.GetList().Contains(t_object.Id))
                    {
                        GenericsLogEvent<T_object>.PusherChange(t_object);
                        Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    Error($"{noteMessage}", ex, t_object);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion


        #region Debug，推送器{"调试"}操作，文本操作，动态

        private async Task<bool> Debug<T_object>(string message)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await Debug_Assignment<T_object>(GenericsContainer<T_object>.Debug_TaskQueue_Text, message);
        }


        private async Task<bool> Debug_Assignment<T_object>(AsyncTaskQueue taskQueue, string message)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Debug，推送器{"调试"}操作，文本操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    //推送消息本体
                    GenericsLogEvent<T_object>.Debug(message);
                    return true;
                }
                catch (Exception ex)
                {
                    Error<T_object>($"{noteMessage}", ex);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }
        #endregion

        #region Debug，推送器{"调试"}操作，单体操作，动态

        private async Task<bool> Debug<T_object>(string message, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await Debug_Assignment(GenericsContainer<T_object>.Debug_TaskQueue_Single, message, t_Object);
        }
        private async Task<bool> Debug_Assignment<T_object>(AsyncTaskQueue taskQueue, string message, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Debug，推送器{"调试"}操作，单体操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    //推送消息本体
                    GenericsLogEvent<T_object>.Debug(message, t_Object);
                    return true;
                }
                catch (Exception ex)
                {
                    Error($"{noteMessage}", ex, t_Object);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }
        #endregion

        #region Debug，推送器{"调试"}操作，集合操作，动态

        private async Task<bool> Debug<T_object>(string message, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await Debug_Assignment(GenericsContainer<T_object>.Debug_TaskQueue_IEnumerable, message, t_ObjectList);
        }

        private async Task<bool> Debug_Assignment<T_object>(AsyncTaskQueue taskQueue, string message, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Debug，推送器{"调试"}操作，集合操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    //推送消息本体
                    GenericsLogEvent<T_object>.Debug(message, t_ObjectList);
                    return true;
                }
                catch (Exception ex)
                {
                    Error($"{noteMessage}", ex, t_ObjectList);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }
        #endregion


        #region Info，推送器{"消息"}操作，文本操作，动态

        private async Task<bool> Info<T_object>(string message)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await Info_Assignment<T_object>(GenericsContainer<T_object>.Info_TaskQueue_Text, message);
        }

        private async Task<bool> Info_Assignment<T_object>(AsyncTaskQueue taskQueue, string message)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Info，推送器{"消息"}操作，文本操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    //推送消息本体
                    GenericsLogEvent<T_object>.Info(message);
                    return true;
                }
                catch (Exception ex)
                {
                    Error<T_object>($"{noteMessage}", ex);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }
        #endregion

        #region Info，推送器{"消息"}操作，单体操作，动态

        private async Task<bool> Info<T_object>(string message, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await InfoAssignment(GenericsContainer<T_object>.Info_TaskQueue_Single, message, t_Object);
        }

        private async Task<bool> InfoAssignment<T_object>(AsyncTaskQueue taskQueue, string message, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Info，推送器{"消息"}操作，单体操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    //推送消息本体
                    GenericsLogEvent<T_object>.Info(message, t_Object);
                    return true;
                }
                catch (Exception ex)
                {
                    Error($"{noteMessage}", ex, t_Object);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }
        #endregion

        #region Info，推送器{"消息"}操作，集合操作，动态

        private async Task<bool> Info<T_object>(string message, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await InfoAssignment(GenericsContainer<T_object>.Info_TaskQueue_IEnumerable, message, t_ObjectList);
        }

        private async Task<bool> InfoAssignment<T_object>(AsyncTaskQueue taskQueue, string message, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Info，推送器{"消息"}操作，集合操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    //推送消息本体
                    GenericsLogEvent<T_object>.Info(message, t_ObjectList);
                    return true;
                }
                catch (Exception ex)
                {
                    Error($"{noteMessage}", ex, t_ObjectList);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }
        #endregion


        #region Warn，推送器{"警告"}操作，文本操作，动态

        private async Task<bool> Warn<T_object>(string message, Exception exception)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await WarnAssignment<T_object>(GenericsContainer<T_object>.Warn_TaskQueue_Text, message, exception);
        }

        private async Task<bool> WarnAssignment<T_object>(AsyncTaskQueue taskQueue, string message, Exception exception)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Warn，推送器{"警告"}操作，文本操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    GenericsLogEvent<T_object>.Warn(message, exception);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception($"{noteMessage}，不可挽回", ex);
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Warn，推送器{"警告"}操作，单体操作，动态

        private async Task<bool> Warn<T_object>(string message, Exception exception, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await WarnAssignment(GenericsContainer<T_object>.Warn_TaskQueue_Single, message, exception, t_Object);
        }

        private async Task<bool> WarnAssignment<T_object>(AsyncTaskQueue taskQueue, string message, Exception exception, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Warn，推送器{"警告"}操作，单体操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    GenericsLogEvent<T_object>.Warn(message, exception, t_Object);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception($"{noteMessage}，不可挽回", ex);
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Warn，推送器{"警告"}操作，集合操作，动态

        private async Task<bool> Warn<T_object>(string message, Exception exception, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await WarnAssignment(GenericsContainer<T_object>.Warn_TaskQueue_IEnumerable, message, exception, t_ObjectList);
        }

        private async Task<bool> WarnAssignment<T_object>(AsyncTaskQueue taskQueue, string message, Exception exception, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Warn，推送器{"警告"}操作，集合操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    GenericsLogEvent<T_object>.Warn(message, exception, t_ObjectList);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception($"{noteMessage}，不可挽回", ex);
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion


        #region Error，推送器{"错误"}操作，文本操作，动态

        private async Task<bool> Error<T_object>(string message, Exception exception)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await ErrorAssignment<T_object>(GenericsContainer<T_object>.Error_TaskQueue_Text, message, exception);
        }

        private async Task<bool> ErrorAssignment<T_object>(AsyncTaskQueue taskQueue, string message, Exception exception)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Error，推送器{"错误"}操作，文本操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    GenericsLogEvent<T_object>.Error(message, exception);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception($"{noteMessage}，不可挽回",ex);
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Error，推送器{"错误"}操作，单体操作，动态

        private async Task<bool> Error<T_object>(string message, Exception exception, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await ErrorAssignment(GenericsContainer<T_object>.Error_TaskQueue_Single, message, exception, t_Object);
        }

        private async Task<bool> ErrorAssignment<T_object>(AsyncTaskQueue taskQueue, string message, Exception exception, T_object t_Object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Error，推送器{"错误"}操作，单体操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    GenericsLogEvent<T_object>.Error(message, exception, t_Object);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception($"{noteMessage}，不可挽回", ex);
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Error，推送器{"错误"}操作，集合操作，动态

        private async Task<bool> Error<T_object>(string message, Exception exception, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await ErrorAssignment(GenericsContainer<T_object>.Error_TaskQueue_IEnumerable, message, exception, t_ObjectList);
        }

        private async Task<bool> ErrorAssignment<T_object>(AsyncTaskQueue taskQueue, string message, Exception exception, List<T_object> t_ObjectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Error，推送器{"错误"}操作，集合操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    GenericsLogEvent<T_object>.Error(message, exception, t_ObjectList);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception($"{noteMessage}，不可挽回", ex);
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #endregion
    }
}
