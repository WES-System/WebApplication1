using FreeSql;
using FreeSql.Aop;
using FreeSql.DataAnnotations;
using FreeSql.Internal.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Collections;
using log4net;
using log4net.Repository;
using log4net.Config;
using System.Xml;
using System.IO;
using ShippingMode.Server.Configuration;

namespace FreeSqlHostingUtils
{
    /// <summary>
    /// FreeSQL控制托管类
    /// </summary>
    public partial class FreeSqlControl
    {

        #region 储存成员

        #region 接口实体：本地日志Log4Net

        private static volatile ILog _LocalLogger;


        public static object LockLocalLogger = new object();
        internal static ILog LocalLogger
        {
            get
            {
                try
                {
                    if (_LocalLogger == null)
                    {
                        lock (LockLocalLogger)
                        {
                            if (_LocalLogger == null)
                            {
                                ILoggerRepository rep = LogManager.CreateRepository(Guid.NewGuid().ToString());

                                FreeSqlDatabaseToLog4netXmlString tempControlXml = new FreeSqlDatabaseToLog4netXmlString();

                                Log4net_XmlMessage log4net_XmlMessage = tempControlXml.CreatXMLString();

                                string tempType = typeof(FreeSqlControl).Name;

                                string result = tempControlXml.InsertXMLString(ref log4net_XmlMessage, tempType, "Logs", "Database：Subject");

                                XmlDocument log4netConfig = new XmlDocument();

                                log4netConfig.LoadXml(result);

                                XmlConfigurator.Configure(rep, log4netConfig["log4net"]);

                                _LocalLogger = LogManager.GetLogger(rep.Name, tempType);
                            }
                        }
                    }
                    return _LocalLogger;
                }
                catch (Exception ex)
                {
                    string message = $"错误：{"FreeSQL泛型Log对象"}的单例";
                    message += ex?.Message;
                    LocalLogger.Error($"{message}", ex);
                    throw new Exception(message, ex);
                }
                
            }
        }

        #endregion

        #region FreeSqlControl构造函数

        /// <summary>
        /// 构造函数：FreeSQL控制托管类
        /// </summary>
        private FreeSqlControl()
        {
            try
            {
                ConfigureConnect();
            }
            catch (Exception ex)
            {
                string message = $"异常：构造函数{"FreeSQL控制托管类获取"}";
                message += ex?.Message;
                LocalLogger.Error($"{message}", ex);         
                throw new Exception(message, ex);
            }

        }

        #endregion

        #region FreeSqlControl单例

        /// <summary>
        /// 字段：FreeSQL控制托管类的单例
        /// </summary>
        private static volatile FreeSqlControl SingleInstance = null;

        /// <summary>
        /// 字段锁：获取"FreeSQL控制托管类"单例的锁
        /// </summary>
        private static readonly object LockGetInstance = new object();

        /// <summary>
        /// 公共方法：获取"FreeSQL控制托管类"的单例
        /// </summary>
        /// <returns>"FreeSQL控制托管类"的单例实体</returns>
        public static FreeSqlControl GetInstance()
        {
            if (SingleInstance == null)
            {
                lock (LockGetInstance)
                {
                    try
                    {
                        if (SingleInstance == null)
                        {
                            SingleInstance = new FreeSqlControl();
                        }
                    }
                    catch (Exception ex)
                    {
                        string message = $"错误：获取{"FreeSQL控制托管类"}的单例";
                        message += ex?.Message;
                        LocalLogger.Error($"{message}", ex);
                        throw new Exception(message, ex);
                    }

                }
            }
            return SingleInstance;
        }

        #endregion

        #region IFreeSql单例

        /// 字段："LockFreeSql"的单例
        /// </summary>
        private static volatile IFreeSql InstanceFreeSQL;
        public static IFreeSql fsql => InstanceFreeSQL;

        
        /// <summary>
        /// 删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="freeSql"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<OpResult> DeleteEntityAsync<T>(T data) where T : class
        {
            OpResult opResult = new OpResult
            {
                IsSuccess = true
            };
            if (data == null)
            {
                opResult.IsSuccess = false;
                opResult.Message = "Data is null.";
                return opResult;
            }

            try
            {
                await fsql.Delete<T>().WhereDynamic(data).ExecuteAffrowsAsync();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult InsertEntity<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                fsql.Insert<T>()
                    .ExecuteAffrows();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        /// <summary>
        /// 插入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="freeSql"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OpResult InsertEntity<T>(T entity) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                var res = fsql.Insert<T>(entity)
                    .ExecuteAffrows();
                if (res <= 0)
                {
                    opResult.IsSuccess = false;
                }
                else
                {
                    opResult.IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult> InsertEntityAsync<T>(T entity) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                var res = await fsql.Insert<T>(entity)
                    .ExecuteAffrowsAsync()
                    .ConfigureAwait(false);

                opResult.IsSuccess = res > 0;
            }
            catch (Exception ex)
            {
                opResult.Message = $"InsertEntityAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="freeSql"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OpResult UpdateEntity<T>(T entity) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                var res = fsql.Update<T>()
                    .SetSource(entity)
                    .ExecuteAffrows();
                if (res <= 0)
                {
                    opResult.IsSuccess = false;
                }
                else
                {
                    opResult.IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult> UpdateEntityAsync<T>(T entity) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                var res = await fsql.Update<T>()
                    .SetSource(entity)
                    .ExecuteAffrowsAsync()
                    .ConfigureAwait(false);

                opResult.IsSuccess = res > 0;
            }
            catch (Exception ex)
            {
                opResult.Message = $"UpdateEntityAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult DeleteEntity<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                fsql.Delete<T>()
                    .Where(func)
                    .ExecuteAffrows();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult UpdateEntity<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                fsql.Update<T>()
                    .Where(func)
                    .IgnoreColumns(f => f.CreateTime)
                    .ExecuteAffrows();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult SelecEntityList<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                fsql.Select<T>()
                    .Where(func)
                    .ToList();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult InsertEntityList<T>(List<T> entityList) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                var res = fsql.Insert<T>(entityList)
                    .ExecuteIdentity();
                if (res <= 0)
                {
                    opResult.IsSuccess = false;
                }
                else
                {
                    opResult.IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                opResult.Message = $"InsertEntityList Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult<List<T>> DeleteEntityList<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult<List<T>> opResult = new OpResult<List<T>>()
            {
                IsSuccess = true
            };
            try
            {
                fsql.Delete<T>()
                    .Where(func)
                    .ExecuteAffrows();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult<List<T>> UpdateEntityList<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult<List<T>> opResult = new OpResult<List<T>>()
            {
                IsSuccess = true
            };
            try
            {
                fsql.Update<T>()
                    .Where(func)
                    .IgnoreColumns(f => f.CreateTime)
                    .ExecuteAffrows();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"Delete OrderTable Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult<List<T>> SelectEntityList<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult<List<T>> opResult = new OpResult<List<T>>()
            {
                IsSuccess = true
            };
            try
            {
                opResult.Any1 = fsql.Select<T>()
                    .Where(func)
                    .ToList();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityList Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult<List<T>>> SelectEntityListAsync<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult<List<T>> opResult = new OpResult<List<T>>()
            {
                IsSuccess = true
            };
            try
            {
                opResult.Any1 = await fsql.Select<T>()
                    .Where(func)
                    .ToListAsync()
                    .ConfigureAwait(false);

                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        /// <summary>
        /// 分页查询实体列表
        /// </summary>
        /// <typeparam name="T">实体类型，需继承 FreeSqlDateArgsBase</typeparam>
        /// <param name="predicate">查询条件</param>
        /// <param name="page">页码（从1开始）</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns>包含分页信息和数据的 OpResult</returns>
        public OpResult<PagesResult<T>> SelectEntityListPaged<T>(
            Expression<Func<T, bool>> predicate,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };

            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>().Where(predicate);

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged Error: {ex.Message}";
                opResult.IsSuccess = false;
            }

            return opResult;
        }

        /// <summary>
        /// 异步分页查询实体列表
        /// </summary>
        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T>(
            Expression<Func<T, bool>> predicate,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };

            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>().Where(predicate);

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }

            return opResult;
        }

        /// <summary>
        /// 分页查询（支持动态条件、排序）
        /// </summary>
        public OpResult<PagesResult<T>> SelectEntityListPaged<T>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null)
                    select = select.Where(predicate);

                if (orderBy != null)
                {
                    select = isDescending
                        ? select.OrderByDescending(orderBy)
                        : select.OrderBy(orderBy);
                }

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        /// <summary>
        /// 异步分页查询（支持动态条件、排序）
        /// </summary>
        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null)
                    select = select.Where(predicate);

                if (orderBy != null)
                {
                    select = isDescending
                        ? select.OrderByDescending(orderBy)
                        : select.OrderBy(orderBy);
                }

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public OpResult<PagesResult<T>> SelectEntityListPaged<T, T1>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged (1 child) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T, T1>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync (1 child) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        // ==============================
        // 分页查询 - 2 个子表
        // ==============================

        public OpResult<PagesResult<T>> SelectEntityListPaged<T, T1, T2>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged (2 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T, T1, T2>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync (2 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        // ==============================
        // 分页查询 - 3 个子表
        // ==============================

        public OpResult<PagesResult<T>> SelectEntityListPaged<T, T1, T2, T3>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, IEnumerable<T3>>> include3 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
            where T3 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (include3 != null) select = select.IncludeMany(include3);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged (3 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T, T1, T2, T3>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, IEnumerable<T3>>> include3 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
            where T3 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (include3 != null) select = select.IncludeMany(include3);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync (3 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        // ==============================
        // 分页查询 - 4 个子表
        // ==============================

        public OpResult<PagesResult<T>> SelectEntityListPaged<T, T1, T2, T3, T4>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, IEnumerable<T3>>> include3 = null,
            Expression<Func<T, IEnumerable<T4>>> include4 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
            where T3 : FreeSqlDateArgsBase
            where T4 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (include3 != null) select = select.IncludeMany(include3);
                if (include4 != null) select = select.IncludeMany(include4);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged (4 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T, T1, T2, T3, T4>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, IEnumerable<T3>>> include3 = null,
            Expression<Func<T, IEnumerable<T4>>> include4 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
            where T3 : FreeSqlDateArgsBase
            where T4 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (include3 != null) select = select.IncludeMany(include3);
                if (include4 != null) select = select.IncludeMany(include4);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync (4 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        // ==============================
        // 分页查询 - 5 个子表
        // ==============================

        public OpResult<PagesResult<T>> SelectEntityListPaged<T, T1, T2, T3, T4, T5>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, IEnumerable<T3>>> include3 = null,
            Expression<Func<T, IEnumerable<T4>>> include4 = null,
            Expression<Func<T, IEnumerable<T5>>> include5 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
            where T3 : FreeSqlDateArgsBase
            where T4 : FreeSqlDateArgsBase
            where T5 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (include3 != null) select = select.IncludeMany(include3);
                if (include4 != null) select = select.IncludeMany(include4);
                if (include5 != null) select = select.IncludeMany(include5);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = select.Count();
                var items = select.Page(page, pageSize).ToList();

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPaged (5 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult<PagesResult<T>>> SelectEntityListPagedAsync<T, T1, T2, T3, T4, T5>(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, IEnumerable<T1>>> include1 = null,
            Expression<Func<T, IEnumerable<T2>>> include2 = null,
            Expression<Func<T, IEnumerable<T3>>> include3 = null,
            Expression<Func<T, IEnumerable<T4>>> include4 = null,
            Expression<Func<T, IEnumerable<T5>>> include5 = null,
            Expression<Func<T, object>> orderBy = null,
            bool isDescending = false,
            int page = 1,
            int pageSize = 20)
            where T : FreeSqlDateArgsBase
            where T1 : FreeSqlDateArgsBase
            where T2 : FreeSqlDateArgsBase
            where T3 : FreeSqlDateArgsBase
            where T4 : FreeSqlDateArgsBase
            where T5 : FreeSqlDateArgsBase
        {
            var opResult = new OpResult<PagesResult<T>> { IsSuccess = true };
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                var select = fsql.Select<T>();
                if (predicate != null) select = select.Where(predicate);
                if (include1 != null) select = select.IncludeMany(include1);
                if (include2 != null) select = select.IncludeMany(include2);
                if (include3 != null) select = select.IncludeMany(include3);
                if (include4 != null) select = select.IncludeMany(include4);
                if (include5 != null) select = select.IncludeMany(include5);
                if (orderBy != null)
                    select = isDescending ? select.OrderByDescending(orderBy) : select.OrderBy(orderBy);

                var totalCount = await select.CountAsync().ConfigureAwait(false);
                var items = await select.Page(page, pageSize).ToListAsync().ConfigureAwait(false);

                opResult.Any1 = new PagesResult<T>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityListPagedAsync (5 children) Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult> InsertEntityAsync<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                await fsql.Insert<T>()
                    .ExecuteAffrowsAsync();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"InsertAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult> DeleteEntityAsync<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                await fsql.Delete<T>()
                    .Where(func)
                    .ExecuteAffrowsAsync();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"DeleteAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult> UpdateEntityAsync<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                await fsql.Update<T>()
                    .Where(func)
                    .IgnoreColumns(f => f.CreateTime)
                    .ExecuteAffrowsAsync();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"UpdateAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        public async Task<OpResult> SelectEntityAsync<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult opResult = new OpResult()
            {
                IsSuccess = true
            };
            try
            {
                await fsql.Select<T>()
                    .Where(func)
                    .ToListAsync()
                    .ConfigureAwait(false);
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }


        public async Task<OpResult<T>> SelectEntityFirstAsync<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult<T> opResult = new OpResult<T>
            {
                IsSuccess = true
            };
            try
            {
                opResult.Any1 = await fsql.Select<T>()
                    .Where(func)
                    .OrderBy(f => f.Id)
                    .FirstAsync()
                    .ConfigureAwait(false);

                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntityFirstAsync Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="freeSql"></param>
        /// <param name="MachineName"></param>
        /// <returns></returns>
        public OpResult<T> SelectEntity<T>(Expression<Func<T, bool>> func) where T : FreeSqlDateArgsBase
        {
            OpResult<T> opResult = new OpResult<T>
            {
                IsSuccess = true
            };
            try
            {
                opResult.Any1 = fsql.Select<T>()
                    .Where(func)
                    .OrderBy(f => f.Id)
                    .First();
                opResult.IsSuccess = true;
            }
            catch (Exception ex)
            {
                opResult.Message = $"SelectEntity Error: {ex.Message}";
                opResult.IsSuccess = false;
            }
            return opResult;
        }


        /// <summary>
        /// 字段锁：操作{"数据库连接"}的单例锁
        /// </summary>
        private static readonly object LockConfigureConnect = new object();

        /// <summary>
        /// 私有方法：操作{"数据库连接"}
        /// </summary>
        private static void ConfigureConnect()
        {
            if (InstanceFreeSQL == null)
            {
                lock (LockConfigureConnect)
                {
                    if (InstanceFreeSQL == null)
                    {
                        string noteMessage = $"私有方法：操作{"数据库连接"}";
                        try
                        {
                            // XmlDateConfig xmlDateConfig
                            // = FreeSqlDateConfiguration.DeserializeFromXml<XmlDateConfig>("freeSqlDate.xml");
                            // XmlRule xmlRule = xmlDateConfig?.xmlRules?.First();
                            // List<paramsItem> paramsItems = xmlRule?.tempParams;

                            // string tempString = string.Empty;
                            // if (paramsItems != null)
                            // {
                            //     foreach (var item in paramsItems)
                            //     {
                            //         tempString += $"{item.name}={item.value};";
                            //     }
                            // };
                            // InstanceFreeSQL = new FreeSqlBuilder()
                            // .UseConnectionString
                            // (
                            //     DataType.PostgreSQL, 
                            //     tempString, 
                            //     typeof(FreeSql.PostgreSQL.PostgreSQLProvider<>)
                            // )
                            //.UseAutoSyncStructure(true)//自动同步实体结构【开发环境必备】                                   
                            //.Build(); //请务必定义成 Singleton 单例模式

                            ////审计模式，审计增删改查超时部分，进行推送
                            //InstanceFreeSQL.Aop.CurdAfter += InstanceFreeSQL_Aop_CurdAfter;

                            //LocalLogger.Info($"{"操作成功"}__{noteMessage}");
                            InstanceFreeSQL = new FreeSqlBuilder()
                            .UseConnectionString
                            (
                                DataType.PostgreSQL, // 192.168.1. localhost 127.0.0.1     
                                $"Host=localhost;" +
                                $"Port=5533;" +
                                $"Username=postgres;" +
                                $"Password=QWER0987654321; " +
                                $"Database=RuninPOC;" +
                                $"Pooling=true;" +
                                $"Minimum Pool Size=1"
                            )  //  QTDocking
                           .UseAutoSyncStructure(true)//自动同步实体结构【开发环境必备】                                   
                           .Build(); //请务必定义成 Singleton 单例模式

                        }
                        catch (Exception ex)
                        {
                            noteMessage += ex?.Message;
                            LocalLogger.Error($"{noteMessage}", ex);
                            throw new Exception(noteMessage, ex);
                        }
                    }
                }
            }
        }


        #endregion

        #region IFreeSql事件触发器

        /// <summary>
        /// 私有静态方法：审计"增删改查"，主审"运行超时"
        /// </summary>
        /// <param name="sender">审计对象实体</param>
        /// <param name="e">审计对象的参数</param>
        private static void InstanceFreeSQL_Aop_CurdAfter(object sender, CurdAfterEventArgs e)
        {
            try
            {
                string tempStringCurdAfter
                = $"ManagedThreadId:{Thread.CurrentThread.ManagedThreadId};" +
                $" FullName:{e.EntityType.FullName} ElapsedMilliseconds:{e.ElapsedMilliseconds}ms, {e.Sql}";
                if (e.ElapsedMilliseconds > 200)
                {

                    OnOvertimeEvent?.Invoke(tempStringCurdAfter);
                    //记录日志
                    //发送短信给负责人
                }
            }
            catch (Exception ex)
            {
                LocalLogger.Error($"异常：审计{"增删改查"}", ex);
            }
        }
        #endregion

        #region 静态事件
        /// <summary>
        /// 全局事件：推送"数据处理超时"事件的声明
        /// </summary>
        public static event Action<string> OnOvertimeEvent;

        #endregion

        #endregion

        #region 动态方法：监听器对象

        #region Add，监听器{"添加"}操作，常规操作，动态

        public async Task<bool> ListenerAddAsync<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await Listener_Add_Assignment(GenericsContainer<T_object>.Listener_Add_TaskQueue, t_object);
        }

        private async Task<bool> Listener_Add_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Add，监听器{"添加"}操作，常规操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    if (FreeSqlDateDicBase<T_object>.Add(t_object.Id))
                    {

                        Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    else
                    {
                        Info($"{"操作失败"}__{noteMessage}", t_object);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    Error($"错误：{noteMessage}", ex, t_object);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Delete，监听器{"删除"}操作，常规操作，动态

        public async Task<bool> ListenerDeleteAsync<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {

            return await Listener_Delete_Assignment(GenericsContainer<T_object>.Listener_Delete_TaskQueue, t_object);
        }

        private async Task<bool> Listener_Delete_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Delete，监听器{"删除"}操作，常规操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    if (FreeSqlDateDicBase<T_object>.Delete(t_object.Id))
                    {
                        Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    else
                    {
                        Info($"{"操作失败"}__{noteMessage}", t_object);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    Error($"错误：{noteMessage}", ex, t_object);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Clear，监听器{"清空"}操作，常规操作，动态

        public async Task<bool> ListenerClearAsync<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            return await Listener_Clear_Assignment(GenericsContainer<T_object>.Listener_Clear_TaskQueue, t_object);
        }

        private async Task<bool> Listener_Clear_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Clear，监听器{"清空"}操作，常规操作，动态";
            bool t_Result = taskQueue.Run(() =>
            {
                try
                {
                    if (FreeSqlDateDicBase<T_object>.Clear(t_object.Id))
                    {
                        Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    else
                    {
                        Info($"{"操作失败"}__{noteMessage}", t_object);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    Error($"错误：{noteMessage}", ex, t_object);
                    return false;
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #endregion

        #region 动态方法：操作器对象

        #region Inser，数据库{"增加"}操作，单体操作，动态

        public async Task<T_object> InsertAsync<T_object>(T_object t_object, bool boolofSubtables)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Insert_TaskQueue_Single_First.LocalQueue.Count <= GenericsContainer<T_object>.Insert_TaskQueue_Single_Second.LocalQueue.Count)
            {
                return await Insert_Assignment(GenericsContainer<T_object>.Insert_TaskQueue_Single_First, t_object, boolofSubtables);
            }
            else
            {
                return await Insert_Assignment(GenericsContainer<T_object>.Insert_TaskQueue_Single_Second, t_object, boolofSubtables);
            }
        }

        private async Task<T_object> Insert_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object, bool boolofSubtables)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Inser，数据库{"增加"}操作，单体操作，动态";
            T_object t_Result = taskQueue.Run(() =>
            {
                T_object t_Response = new T_object();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.DbContextOptions.EnableCascadeSave = boolofSubtables;

                            tempSongRepository.UnitOfWork = uow;

                            t_Response = tempSongRepository.Insert(t_object);
                           
                            uow.Commit();

                            Info($"{"操作成功"}__{noteMessage}", t_Response);

                            return t_Response;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();

                        t_Response.Result = FreeSqlDateResultEnum.NG;

                        t_Response.Id = t_object.Id;

                        noteMessage += ex?.Message;

                        t_Response.Error = new Exception(noteMessage, ex);

    
                        Error($"错误：{noteMessage}", ex, t_object);

                        return t_Response;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion  

        #region Delete，数据库{"删除"}操作，单体操作，动态

        public async Task<T_object> DeleteAsync<T_object>(T_object t_object, int numberOfSubtables)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Delete_TaskQueue_Single_First.LocalQueue.Count <= GenericsContainer<T_object>.Delete_TaskQueue_Single_Second.LocalQueue.Count)
            {
                return await Delete_Async_Assignment(GenericsContainer<T_object>.Delete_TaskQueue_Single_First, t_object, numberOfSubtables);
            }
            else
            {
                return await Delete_Async_Assignment(GenericsContainer<T_object>.Delete_TaskQueue_Single_Second, t_object, numberOfSubtables);
            }
        }

        private async Task<T_object> Delete_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object, int numberOfSubtables)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Delete，数据库{"删除"}操作，单体操作，动态";
            T_object t_Result = taskQueue.Run(() =>
            {
                T_object t_Response = new T_object();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            if (numberOfSubtables != 0)
                            {
                                tempSongRepository.DbContextOptions.EnableCascadeSave = true;
                            }
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Delete(t_object);

                            if (numberOfSubtables != 0 && effect != numberOfSubtables)
                            {
                                Info($"{"操作失败"}__{noteMessage}", t_object);
                                throw new Exception($"联级删除异常：当前数量{effect}不等于{numberOfSubtables}，执行回滚");
                            }
                            if (numberOfSubtables == 0 && effect != 1)
                            {
                                Info($"{"操作失败"}__{noteMessage}", t_object);
                                throw new Exception($"删除异常：当前数量{effect}不等于{1}，执行回滚");
                            }
                            t_Response = t_object;
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}", t_object);
                            return t_Response;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        t_Response.Result = FreeSqlDateResultEnum.NG;
                        t_Response.Id = t_object.Id;
                        noteMessage += ex?.Message;
                        t_Response.Error = new Exception(noteMessage, ex);
                        Error($"错误：{noteMessage}", ex, t_object);
                        return t_Response;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Update，数据库{"修改"}操作，单体操作，动态

        public async Task<T_object> UpdateAsync<T_object>(T_object t_object, bool boolofSubtables)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Update_TaskQueue_Single_First.LocalQueue.Count <= GenericsContainer<T_object>.Update_TaskQueue_Single_Second.LocalQueue.Count)
            {
                return await Update_Async_Assignment(GenericsContainer<T_object>.Update_TaskQueue_Single_First, t_object, boolofSubtables);
            }
            else
            {
                return await Update_Async_Assignment(GenericsContainer<T_object>.Update_TaskQueue_Single_Second, t_object, boolofSubtables);
            }
        }

        private async Task<T_object> Update_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object, bool boolofSubtables)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Update，数据库{"修改"}操作，单体操作，动态";
            T_object t_Result = taskQueue.Run(() =>
            {
                T_object t_Response = new T_object();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.DbContextOptions.EnableCascadeSave = boolofSubtables;

                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Update(t_object);
                            //if (effect != 1)
                            //{
                            //    Info($"{"操作失败"}__{noteMessage}", t_object);
                            //    throw new Exception($"异常：当前数量{effect}不等于{1}，执行回滚");
                            //}
                            t_Response = t_object;
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}", t_object);
                            PusherChange(t_object);
                            return t_Response;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        t_Response.Result = FreeSqlDateResultEnum.NG;
                        t_Response.Id = t_object.Id;
                        t_Response.Error = new Exception(noteMessage, ex);
                        Error($"错误：{noteMessage}", ex, t_object);
                        return t_Response;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Select，数据库{"查询"}操作，单体操作，动态

        public async Task<T_object> SelectAsync<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Single_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Single_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Single_First, t_object);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Single_Second, t_object);
            }
        }
        
        private async Task<T_object> Select_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Select，数据库{"查询"}操作，单体操作，动态";
            T_object t_Result = taskQueue.Run(() =>
            {
                T_object t_Response = new T_object();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        List<T_object> tempList
                        = tempSongRepository
                        .Select
                        .Where(a => a.Id == t_object.Id)
                        .ToList();
                        if (tempList.Count == 1)
                        {
                            t_Response = tempList.First();
                            Info($"{"操作成功"}__{noteMessage}", t_object);
                            return t_Response;
                        }
                        else
                        {
                            Exception exception = new Exception($"异常：当前数量{tempList.Count}不等于{1}");                            
                            t_Response.Result = FreeSqlDateResultEnum.NG;
                            noteMessage += exception?.Message;
                            t_Response.Error = new Exception(noteMessage, exception);                         
                            Error($"错误：{noteMessage}", exception, t_Response);
                            return t_Response;
                        }
                    }
                }
                catch (Exception ex)
                {
                    t_Response.Result = FreeSqlDateResultEnum.NG;
                    t_Response.Id = t_object.Id;
                    noteMessage += ex?.Message;
                    t_Response.Error = new Exception(noteMessage, ex);
                    Error($"错误：{noteMessage}", ex, t_object);
                    return t_Response;
                }

            }).GetAwaiter().GetResult();
            return t_Result;
        }

        #endregion

        #region Inser，数据库{"增加"}操作，集合操作，动态

        public async Task<List<T_object>> InsertAsync<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Insert_TaskQueue_IEnumerable_First.LocalQueue.Count <= GenericsContainer<T_object>.Insert_TaskQueue_IEnumerable_Second.LocalQueue.Count)
            {
                return await Insert_Async_Assignment(GenericsContainer<T_object>.Insert_TaskQueue_IEnumerable_First, t_objectList);
            }
            else
            {
                return await Insert_Async_Assignment(GenericsContainer<T_object>.Insert_TaskQueue_IEnumerable_Second, t_objectList);
            }
        }

        private async Task<List<T_object>> Insert_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Inser，数据库{"增加"}操作，集合操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            t_ResponseList = tempSongRepository.Insert(t_objectList);                            
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        noteMessage += ex?.Message;
                        foreach (var item in t_objectList)
                        {
                            item.Result = FreeSqlDateResultEnum.NG;
                            item.Error
                            = new Exception(noteMessage, ex);
                        }
                        t_ResponseList = t_objectList;
                        Error($"错误：{noteMessage}", ex, t_objectList);
                        return t_ResponseList;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Delete，数据库{"删除"}操作，集合操作，动态

        public async Task<List<T_object>> DeleteAsync<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Delete_TaskQueue_IEnumerable_First.LocalQueue.Count <= GenericsContainer<T_object>.Delete_TaskQueue_IEnumerable_Second.LocalQueue.Count)
            {
                return await Delete_Async_Assignment(GenericsContainer<T_object>.Delete_TaskQueue_IEnumerable_First, t_objectList);
            }
            else
            {
                return await Delete_Async_Assignment(GenericsContainer<T_object>.Delete_TaskQueue_IEnumerable_Second, t_objectList);
            }
        }

        private async Task<List<T_object>> Delete_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Delete，数据库{"删除"}操作，集合操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Delete(t_objectList);
                            if (effect != t_objectList.Count)
                            {
                                Info($"{"操作失败"}__{noteMessage}", t_objectList);
                                throw new Exception($"异常：当前数量{effect}不等于{t_objectList.Count}，执行回滚");
                            }
                            t_ResponseList = t_objectList;
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}", t_objectList);
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        foreach (var item in t_objectList)
                        {
                            item.Result = FreeSqlDateResultEnum.NG;
                            item.Error
                            = new Exception(noteMessage, ex);
                        }
                        t_ResponseList = t_objectList;
                        Error($"错误：{noteMessage}", ex, t_objectList);
                        return t_ResponseList;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Update，数据库{"修改"}操作，集合操作，动态

        public async Task<List<T_object>> UpdateAsync<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Update_TaskQueue_IEnumerable_First.LocalQueue.Count <= GenericsContainer<T_object>.Update_TaskQueue_IEnumerable_Second.LocalQueue.Count)
            {
                return await Update_Async_Assignment(GenericsContainer<T_object>.Update_TaskQueue_IEnumerable_First, t_objectList);
            }
            else
            {
                return await Update_Async_Assignment(GenericsContainer<T_object>.Update_TaskQueue_IEnumerable_Second, t_objectList);
            }
        }

        private async Task<List<T_object>> Update_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Update，数据库{"修改"}操作，集合操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Update(t_objectList);
                            if (effect != t_objectList.Count)
                            {
                                Info($"{"操作失败"}__{noteMessage}", t_objectList);
                                throw new Exception($"异常：当前数量{effect}不等于{t_objectList.Count}，执行回滚");
                            }
                            t_ResponseList = t_objectList;
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}", t_objectList);
                            foreach (var t_object in t_ResponseList)
                            {
                                PusherChange(t_object);
                            }
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        noteMessage += ex?.Message;
                        foreach (var item in t_objectList)
                        {
                            item.Result = FreeSqlDateResultEnum.NG;
                            item.Error = new Exception(noteMessage, ex);
                        }
                        t_ResponseList = t_objectList;
                        Error($"错误：{noteMessage}", ex, t_objectList);
                        return t_ResponseList;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Select，数据库{"查询"}操作，集合操作，动态

        public async Task<List<T_object>> SelectAsync<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_IEnumerable_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_IEnumerable_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_IEnumerable_First, t_objectList);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_IEnumerable_Second, t_objectList);
            }
        }

        private async Task<List<T_object>> Select_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Select，数据库{"查询"}操作，集合操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        foreach (var item in t_objectList)
                        {
                            T_object t_Response = new T_object();
                            List<T_object> tempList
                            = tempSongRepository
                            .Select.Where(a => a.Id == item.Id)
                            .ToList();
                            if (tempList.Count == 1)
                            {
                                t_Response = tempList.First();
                                t_ResponseList.Add(t_Response);
                            }
                            else
                            {
                                Info($"{"操作失败"}__{noteMessage}", t_objectList);
                                throw new Exception($"异常：当前数量{tempList.Count}不等于{1}");
                            }
                        }
                        Info($"{"操作成功"}__{noteMessage}", t_objectList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    foreach (var item in t_objectList)
                    {
                        item.Result = FreeSqlDateResultEnum.NG;
                        item.Error = new Exception(noteMessage, ex);
                    }
                    t_ResponseList = t_objectList;
                    Error($"错误：{noteMessage}", ex, t_objectList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #endregion

        #region 动态方法：操作器条件

        #region Delete，数据库{"删除"}操作，条件操作，动态

        public async Task<List<T_object>> DeleteAsync<T_object>(Expression<Func<T_object, bool>> expression)
        where T_object : FreeSqlDateArgsBase, new()
        {

            if (GenericsContainer<T_object>.Delete_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Delete_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Delete_Async_Assignment(GenericsContainer<T_object>.Delete_TaskQueue_Conditions_First, expression);
            }
            else
            {
                return await Delete_Async_Assignment(GenericsContainer<T_object>.Delete_TaskQueue_Conditions_Second, expression);
            }
        }

        private async Task<List<T_object>> Delete_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Delete，数据库{"删除"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            t_ResponseList
                            = tempSongRepository
                            .Where(expression)
                            .ToDelete()
                            .ExecuteDeleted();
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}，表达式：{expression}", t_ResponseList);
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        noteMessage += ex?.Message;
                        T_object t_Object = new T_object()
                        {
                            Result = FreeSqlDateResultEnum.NG,
                            Error = new Exception(noteMessage, ex)
                        };
                        t_ResponseList.Add(t_Object);
                        Error($"错误：{noteMessage}，表达式：{expression}", ex, t_ResponseList);
                        return t_ResponseList;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Update，数据库{"修改"}操作，条件操作，动态

        public async Task<List<T_object>> UpdateAsync<T_object>(Expression<Func<T_object, bool>> expression, Expression<Func<T_object, object>> expression_1)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Update_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Update_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Update_Async_Assignment(GenericsContainer<T_object>.Update_TaskQueue_Conditions_First, expression, expression_1);
            }
            else
            {
                return await Update_Async_Assignment(GenericsContainer<T_object>.Update_TaskQueue_Conditions_Second, expression, expression_1);
            }
        }

        private async Task<List<T_object>> Update_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> expressionFirst, Expression<Func<T_object, object>> expressionSecond)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string noteMessage = $"Update，数据库{"修改"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            t_ResponseList = tempSongRepository
                            .Where(expressionFirst)
                            .ToUpdate()
                            .Set(expressionSecond)
                            .ExecuteUpdated();
                            uow.Commit();
                            Info($"{"操作成功"}__{noteMessage}，表达式1：{expressionFirst}，表达式2：{expressionSecond}", t_ResponseList);
                            foreach (var t_object in t_ResponseList)
                            {
                                PusherChange(t_object);
                            }
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        noteMessage += ex?.Message;
                        T_object t_Object = new T_object()
                        {
                            Result = FreeSqlDateResultEnum.NG,
                            Error
                            = new Exception(noteMessage, ex)
                        };
                        t_ResponseList.Add(t_Object);
                        Error($"错误：{noteMessage}，表达式1：{expressionFirst}，表达式2：{expressionSecond}", ex, t_ResponseList);
                        return t_ResponseList;
                    }
                }
            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Select，数据库{"分页查询"}操作，条件操作，动态
        /// <summary>
        /// 查询，动态，父表1子表0
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object>(int page,int capacity, Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_PageConditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_PageConditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(page, capacity, GenericsContainer<T_object>.Select_TaskQueue_PageConditions_First,  t_Expression);
            }
            else
            {
                return await Select_Async_Assignment(page, capacity, GenericsContainer<T_object>.Select_TaskQueue_PageConditions_Second,  t_Expression);
            }
        }

        private async Task<List<T_object>> Select_Async_Assignment<T_object>(int page, int capacity, AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        t_ResponseList = iSelect.Page(page, capacity).ToList();
                        //SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Select，数据库{"分页查询"}操作，条件操作，动态降序
        /// <summary>
        /// 查询，动态，父表1子表0
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectDescAsync<T_object>(int page, int capacity, Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_PageConditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_PageConditions_Second.LocalQueue.Count)
            {
                return await SelectDesc_Async_Assignment(page, capacity, GenericsContainer<T_object>.Select_TaskQueue_PageConditions_First, t_Expression);
            }
            else
            {
                return await SelectDesc_Async_Assignment(page, capacity, GenericsContainer<T_object>.Select_TaskQueue_PageConditions_Second, t_Expression);
            }
        }

        private async Task<List<T_object>> SelectDesc_Async_Assignment<T_object>(int page, int capacity, AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderByDescending(a => a.Id);
                        t_ResponseList = iSelect.Page(page, capacity).ToList();
                        //SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Select，数据库{"数量查询"}操作，条件操作，动态
        /// <summary>
        /// 查询，动态，父表1子表0
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<long> SelectCountAsync<T_object>(Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_CountConditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_CountConditions_Second.LocalQueue.Count)
            {
                return await SelectCount_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_CountConditions_First, t_Expression);
            }
            else
            {
                return await SelectCount_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_CountConditions_Second, t_Expression);
            }
        }

        private async Task<long> SelectCount_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            long t_ResultList = taskQueue.Run(() =>
            {
                long t_ResponseList ;

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        t_ResponseList = iSelect.Count();
                        //SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    t_ResponseList = -1;
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #region Select，数据库{"查询"}操作，条件操作，动态

        /// <summary>
        /// 查询，动态，父表1子表0
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object>(Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_First, t_Expression);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second, t_Expression);
            }
        }

        private async Task<List<T_object>> Select_Async_Assignment<T_object>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        t_ResponseList = iSelect.ToList();
                        //SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }


        /// <summary>
        /// 查询，动态，父表1子表1
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object, TProperty_1>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_First, t_Expression, t_Expression_1);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second, t_Expression, t_Expression_1);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T_object"></typeparam>
        /// <typeparam name="TProperty_1"></typeparam>
        /// <param name="taskQueue"></param>
        /// <param name="t_Expression"></param>
        /// <param name="t_Expression_1"></param>
        /// <returns></returns>
        private async Task<List<T_object>> Select_Async_Assignment<T_object, TProperty_1>(AsyncTaskQueue taskQueue,Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        t_ResponseList = iSelect.ToList();

                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        /// <summary>
        /// 查询，动态，父表1子表1
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object, TProperty_1, TProperty_2>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_First, t_Expression, t_Expression_1, t_Expression_2);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second, t_Expression, t_Expression_1, t_Expression_2);
            }
        }

        private async Task<List<T_object>> Select_Async_Assignment<T_object, TProperty_1, TProperty_2>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        t_ResponseList = iSelect.ToList();
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        /// <summary>
        /// 查询，动态，父表1子表1
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object, TProperty_1, TProperty_2, TProperty_3>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_First, t_Expression, t_Expression_1, t_Expression_2, t_Expression_3);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second, t_Expression, t_Expression_1, t_Expression_2, t_Expression_3);
            }
        }

        private async Task<List<T_object>> Select_Async_Assignment<T_object, TProperty_1, TProperty_2, TProperty_3>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        if (t_Expression_3 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_3);
                        }
                        t_ResponseList = iSelect.ToList();
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}||{t_Expression_3}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }).GetAwaiter().GetResult();
            return t_ResultList;
        }



        /// <summary>
        /// 查询，动态，父表1子表1
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object, TProperty_1, TProperty_2, TProperty_3, TProperty_4>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null, Expression<Func<T_object, IEnumerable<TProperty_4>>> t_Expression_4 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        where TProperty_4 : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_First, t_Expression, t_Expression_1, t_Expression_2, t_Expression_3, t_Expression_4);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second, t_Expression, t_Expression_1, t_Expression_2, t_Expression_3, t_Expression_4);
            }
        }

        private async Task<List<T_object>> Select_Async_Assignment<T_object, TProperty_1, TProperty_2, TProperty_3, TProperty_4>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null, Expression<Func<T_object, IEnumerable<TProperty_4>>> t_Expression_4 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        where TProperty_4 : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        if (t_Expression_3 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_3);
                        }
                        if (t_Expression_4 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_4);
                        }
                        t_ResponseList = iSelect.ToList();
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}||{t_Expression_3}||{t_Expression_4}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        /// <summary>
        /// 查询，动态，父表1子表1
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns></returns>
        public async Task<List<T_object>> SelectAsync<T_object, TProperty_1, TProperty_2, TProperty_3, TProperty_4, TProperty_5>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null, Expression<Func<T_object, IEnumerable<TProperty_4>>> t_Expression_4 = null, Expression<Func<T_object, IEnumerable<TProperty_5>>> t_Expression_5 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        where TProperty_4 : FreeSqlDateArgsBase, new()
        where TProperty_5 : FreeSqlDateArgsBase, new()
        {
            if (GenericsContainer<T_object>.Select_TaskQueue_Conditions_First.LocalQueue.Count <= GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second.LocalQueue.Count)
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_First, t_Expression, t_Expression_1, t_Expression_2, t_Expression_3, t_Expression_4);
            }
            else
            {
                return await Select_Async_Assignment(GenericsContainer<T_object>.Select_TaskQueue_Conditions_Second, t_Expression, t_Expression_1, t_Expression_2, t_Expression_3, t_Expression_4);
            }
        }


        private async Task<List<T_object>> Select_Async_Assignment<T_object, TProperty_1, TProperty_2, TProperty_3, TProperty_4, TProperty_5>(AsyncTaskQueue taskQueue, Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null, Expression<Func<T_object, IEnumerable<TProperty_4>>> t_Expression_4 = null, Expression<Func<T_object, IEnumerable<TProperty_5>>> t_Expression_5 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        where TProperty_4 : FreeSqlDateArgsBase, new()
        where TProperty_5 : FreeSqlDateArgsBase, new()
        {
            string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，动态";
            List<T_object> t_ResultList = taskQueue.Run(() =>
            {
                List<T_object> t_ResponseList = new List<T_object>();

                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression).OrderBy(a => a.Id);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        if (t_Expression_3 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_3);
                        }
                        if (t_Expression_4 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_4);
                        }
                        if (t_Expression_5 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_5);
                        }
                        t_ResponseList = iSelect.ToList();

                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}||{t_Expression_3}||{t_Expression_4}||{t_Expression_5}", ex, t_ResponseList);
                    return t_ResponseList;
                }

            }).GetAwaiter().GetResult();
            return t_ResultList;
        }

        #endregion

        #endregion

        #region 静态方法：监听器对象

        #region Add，监听器{"添加"}操作，常规操作，静态

        private static readonly object LockListenerAddStatic = new object();

        public static bool ListenerAdd<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockListenerAddStatic)
            {
                string noteMessage = $"Add，监听器{"添加"}操作，常规操作，静态";
                ConfigureConnect();
                try
                {
                    if (FreeSqlDateDicBase<T_object>.Add(t_object.Id))
                    {

                        SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    else
                    {
                        SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_object);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    SingleInstance?.Error($"错误：{noteMessage}", ex, t_object);
                    return false;
                }
            }
        }

        #endregion

        #region Delete，监听器{"删除"}操作，常规操作，静态

        private static readonly object LockListenerDeleteStatic = new object();

        public static bool ListenerDelete<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockListenerDeleteStatic)
            {
                string noteMessage = $"Delete，监听器{"删除"}操作，常规操作，静态";
                ConfigureConnect();
                try
                {
                    if (FreeSqlDateDicBase<T_object>.Delete(t_object.Id))
                    {
                        SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    else
                    {
                        SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_object);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    SingleInstance?.Error($"错误：{noteMessage}", ex, t_object);
                    return false;
                }
            }

        }

        #endregion

        #region Clear，监听器{"清空"}操作，常规操作，静态

        private static readonly object LockListenerClearStatic = new object();

        public static bool ListenerClear<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockListenerClearStatic)
            {
                string noteMessage = $"Clear，监听器{"清空"}操作，常规操作，静态";
                ConfigureConnect();
                try
                {
                    if (FreeSqlDateDicBase<T_object>.Clear(t_object.Id))
                    {
                        SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_object);
                        return true;
                    }
                    else
                    {
                        SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_object);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    SingleInstance?.Error($"错误：{noteMessage}", ex, t_object);
                    return false;
                }
            }
        }

        #endregion

        #endregion

        #region 静态方法：操作器对象

        #region Inser，数据库{"增加"}操作，单体操作，静态

        private static readonly object LockInsertStatic = new object();
        public static T_object Insert<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockInsertStatic)
            {
                string noteMessage = $"Inser，数据库{"增加"}操作，单体操作，静态";
                ConfigureConnect();
                T_object t_Response = new T_object();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            t_Response = tempSongRepository.Insert(t_object);
                            t_Response.Result = FreeSqlDateResultEnum.OK;
                            uow.Commit();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_Response);
                            return t_Response;
                        }
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        noteMessage += ex?.Message;
                        t_Response.Result = FreeSqlDateResultEnum.NG;
                        t_Response.Id = t_object.Id;
                        t_Response.Error = new Exception(noteMessage, ex);
                        SingleInstance?.Error($"错误：{noteMessage}", ex, t_Response);
                        return t_Response;
                    }
                }
            }
        }

        #endregion

        #region Delete，数据库{"删除"}操作，单体操作，静态

        private static readonly object LockDeleteStatic = new object();
        public static T_object Delete<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockDeleteStatic)
            {
                string noteMessage = $"Delete，数据库{"删除"}操作，单体操作，静态";
                ConfigureConnect();
                T_object t_Response = new T_object();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Delete(t_object);
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_object);
                            if (effect != 1)
                            {
                                SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_object);
                                throw new Exception($"异常：当前数量{effect}不等于{1}，执行回滚");
                            }
                            t_Response = t_object;
                            uow.Commit();
                            return t_Response;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        t_Response.Result = FreeSqlDateResultEnum.NG;
                        t_Response.Id = t_object.Id;
                        t_Response.Error = new Exception(noteMessage, ex);
                        SingleInstance?.Error($"错误：{noteMessage}", ex, t_object);
                        return t_Response;
                    }
                }
            }

        }

        #endregion

        #region Update，数据库{"修改"}操作，单体操作，静态

        private static readonly object LockUpdateStatic = new object();
        public static T_object Update<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {

            lock (LockUpdateStatic)
            {
                string noteMessage = $"Update，数据库{"修改"}操作，单体操作，静态";
                ConfigureConnect();
                T_object t_Response = new T_object();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Update(t_object);
                            if (effect != 1)
                            {
                                SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_object);
                                throw new Exception($"异常：当前数量{effect}不等于{1}：执行回滚");
                            }
                            t_Response = t_object;
                            uow.Commit();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_object);
                            SingleInstance?.PusherChange(t_object);
                            return t_Response;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        t_Response.Result = FreeSqlDateResultEnum.NG;
                        t_Response.Id = t_object.Id;
                        t_Response.Error = new Exception(noteMessage, ex);
                        SingleInstance?.Error($"错误：{noteMessage}", ex, t_object);
                        return t_Response;
                    }
                }
            }
        }

        #endregion

        #region Select，数据库{"查询"}操作，单体操作，静态

        private static readonly object LockSelectStatic = new object();
        public static T_object Select<T_object>(T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectStatic)
            {
                string noteMessage = $"Select，数据库{"查询"}操作，单体操作，静态";
                ConfigureConnect();
                T_object t_Response = new T_object();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        List<T_object> tempList
                        = tempSongRepository
                        .Select
                        .Where(a => a.Id == t_object.Id)
                        .ToList();
                        if (tempList.Count == 1)
                        {
                            t_Response = tempList.First();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_object);
                            return t_Response;
                        }
                        else
                        {
                            SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_object);
                            throw new Exception($"异常：当前数量{tempList.Count}不等于{1}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    t_Response.Result = FreeSqlDateResultEnum.NG;
                    t_Response.Id = t_object.Id;
                    t_Response.Error = new Exception(noteMessage, ex);
                    SingleInstance?.Error($"错误：{noteMessage}", ex, t_object);
                    return t_Response;
                }
            }
        }

        #endregion

        #region Inser，数据库{"增加"}操作，集合操作，静态

        private static readonly object LockInsertListStatic = new object();
        public static List<T_object> Insert<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockInsertListStatic)
            {
                string noteMessage = $"Inser，数据库{"增加"}操作，集合操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            t_ResponseList = tempSongRepository.Insert(t_objectList);
                            uow.Commit();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        foreach (var item in t_objectList)
                        {
                            item.Result = FreeSqlDateResultEnum.NG;
                            item.Error = new Exception(noteMessage, ex);
                        }
                        t_ResponseList = t_objectList;
                        SingleInstance?.Error($"错误：{noteMessage}", ex, t_objectList);
                        return t_ResponseList;
                    }
                }
            }
        }

        #endregion

        #region Delete，数据库{"删除"}操作，集合操作，静态

        private static readonly object LockDeleteListStatic = new object();
        public static List<T_object> Delete<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockDeleteListStatic)
            {
                string noteMessage = $"Delete，数据库{"删除"}操作，集合操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Delete(t_objectList);
                            if (effect != t_objectList.Count)
                            {
                                SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_objectList);
                                throw new Exception($"异常：当前数量{effect}不等于{t_objectList.Count}，执行回滚");
                            }
                            t_ResponseList = t_objectList;
                            uow.Commit();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_objectList);
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        foreach (var item in t_objectList)
                        {
                            item.Result = FreeSqlDateResultEnum.NG;
                            item.Error = new Exception(noteMessage, ex);
                        }
                        t_ResponseList = t_objectList;
                        SingleInstance?.Error($"错误：{noteMessage}", ex, t_objectList);
                        return t_ResponseList;
                    }
                }

            }

        }

        #endregion   

        #region Update，数据库{"修改"}操作，集合操作，静态

        private static readonly object LockUpdateListStatic = new object();
        public static List<T_object> Update<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {

            lock (LockUpdateListStatic)
            {
                string noteMessage = $"Update，数据库{"修改"}操作，集合操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            int effect = tempSongRepository.Update(t_objectList);
                            if (effect != t_objectList.Count)
                            {
                                SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_objectList);
                                throw new Exception($"异常：当前数量{effect}不等于{t_objectList.Count}，执行回滚");
                            }
                            t_ResponseList = t_objectList;
                            uow.Commit();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_objectList);
                            foreach (var t_object in t_objectList)
                            {
                                SingleInstance?.PusherChange(t_object);
                            }
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        foreach (var item in t_objectList)
                        {
                            item.Result = FreeSqlDateResultEnum.NG;
                            item.Error = new Exception(noteMessage, ex);
                        }
                        t_ResponseList = t_objectList;
                        SingleInstance?.Error($"错误：{noteMessage}", ex, t_objectList);
                        return t_ResponseList;
                    }
                }
            }
        }
        #endregion     

        #region Select，数据库{"查询"}操作，集合操作，静态

        private static readonly object LockSelectListStatic = new object();
        public static List<T_object> Select<T_object>(List<T_object> t_objectList)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectListStatic)
            {
                string noteMessage = $" Select，数据库{"查询"}操作，集合操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        foreach (var item in t_objectList)
                        {
                            T_object t_Response = new T_object();

                            List<T_object> tempList
                            = tempSongRepository
                            .Select.Where(a => a.Id == item.Id)
                            .ToList();
                            if (tempList.Count == 1)
                            {
                                t_Response = tempList.First();
                                t_ResponseList.Add(t_Response);
                            }
                            else
                            {
                                SingleInstance?.Info($"{"操作失败"}__{noteMessage}", t_objectList);
                                throw new Exception($"异常：当前数量{tempList.Count}不等于{1}");
                            }
                        }
                        SingleInstance?.Info($"错误：{"操作成功"}__{noteMessage}", t_objectList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    noteMessage += ex?.Message;
                    foreach (var item in t_objectList)
                    {
                        item.Result = FreeSqlDateResultEnum.NG;
                        item.Error = new Exception(noteMessage, ex);
                    }
                    t_ResponseList = t_objectList;
                    SingleInstance?.Error($"{noteMessage}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }
        #endregion

        #endregion

        #region 静态方法：操作器条件

        #region Delete，数据库{"删除"}操作，条件操作，静态

        private static readonly object LockDeleteConditionsStatic = new object();
        public static List<T_object> Delete<T_object>(Expression<Func<T_object, bool>> expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockDeleteConditionsStatic)
            {
                string noteMessage = $" Delete，数据库{"删除"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;

                            ISelect<T_object> select = tempSongRepository
                            .Where(expression);

                            t_ResponseList = select.ToList();

                            int exeCount =
                            select
                            .ToDelete()
                            .ExecuteAffrows();

                            uow.Commit();

                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}_影响行数：{exeCount}，表达式：{expression}", t_ResponseList);

                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        T_object t_Object = new T_object()
                        {
                            Result = FreeSqlDateResultEnum.NG,
                            Error = new Exception(noteMessage, ex)
                        };
                        t_ResponseList.Add(t_Object);
                        SingleInstance?.Error($"错误：{noteMessage}，表达式：{expression}", ex, t_ResponseList);
                        return t_ResponseList;
                    }
                }
            }
        }
        #endregion

        #region Update，数据库{"修改"}操作，条件操作，静态

        private static readonly object LockUpdateConditionsStatic = new object();
        public static List<T_object> Update<T_object>(Expression<Func<T_object, bool>> expressionFirst, Expression<Func<T_object, object>> expressionSecond)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockUpdateConditionsStatic)
            {
                string noteMessage = $"Update，数据库{"修改"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                using (IRepositoryUnitOfWork uow = InstanceFreeSQL.CreateUnitOfWork())
                {
                    try
                    {
                        using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                        {
                            tempSongRepository.UnitOfWork = uow;
                            t_ResponseList
                            = tempSongRepository
                            .Where(expressionFirst)
                            .ToUpdate()
                            .Set(expressionSecond)
                            .ExecuteUpdated();
                            uow.Commit();
                            SingleInstance?.Info($"{"操作成功"}__{noteMessage}，表达式1：{expressionFirst}，表达式2：{expressionSecond}", t_ResponseList);
                            foreach (var t_object in t_ResponseList)
                            {
                                SingleInstance?.PusherChange(t_object);
                            }
                            return t_ResponseList;
                        }
                    }
                    catch (Exception ex)
                    {
                        noteMessage += ex?.Message;
                        uow.Rollback();
                        T_object t_Object = new T_object()
                        {
                            Result = FreeSqlDateResultEnum.NG,
                            Error = new Exception(noteMessage, ex)
                        };
                        t_ResponseList.Add(t_Object);
                        SingleInstance?.Error($"错误：{noteMessage}，表达式1：{expressionFirst}，表达式2：{expressionSecond}", ex, t_ResponseList);
                        return t_ResponseList;
                    }
                }
            }
        }
        #endregion

        #region Select，数据库{"查询"}操作，条件操作，静态
        
        private static readonly object LockSelectConditionsStatic = new object();
        /// <summary>
        /// 查询，静态，父表1子表4
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <returns>查询结果，父表1子表4</returns>
        public static List<T_object> Select<T_object>(Expression<Func<T_object, bool>> t_Expression)
        where T_object : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectConditionsStatic)
            {
                string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression);
                       
                        t_ResponseList = iSelect.ToList();
                        //SingleInstance?.Info($"{"操作成功"}__{noteMessage}", t_ResponseList);
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }

     
        /// <summary>
        /// 查询，静态，父表1子表4
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <typeparam name="TProperty_1">子表类型1</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <param name="t_Expression_1">子表限制条件1</param>
        /// <returns>查询结果，父表1子表4</returns>
        public static List<T_object> Select<T_object, TProperty_1>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectConditionsStatic)
            {
                string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        t_ResponseList = iSelect.ToList();

                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }

        /// <summary>
        /// 查询，静态，父表1子表4
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <typeparam name="TProperty_1">子表类型1</typeparam>
        /// <typeparam name="TProperty_2">子表类型2</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <param name="t_Expression_1">子表限制条件1</param>
        /// <param name="t_Expression_2">子表限制条件2</param>
        /// <returns>查询结果，父表1子表4</returns>
        public static List<T_object> Select<T_object, TProperty_1, TProperty_2>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectConditionsStatic)
            {
                string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);  
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        
                        t_ResponseList = iSelect.ToList();
                       
                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }

        /// <summary>
        /// 查询，静态，父表1子表4
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <typeparam name="TProperty_1">子表类型1</typeparam>
        /// <typeparam name="TProperty_2">子表类型2</typeparam>
        /// <typeparam name="TProperty_3">子表类型3</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <param name="t_Expression_1">子表限制条件1</param>
        /// <param name="t_Expression_2">子表限制条件2</param>
        /// <param name="t_Expression_3">子表限制条件3</param>
        /// <returns>查询结果，父表1子表4</returns>

        public static List<T_object> Select<T_object, TProperty_1, TProperty_2, TProperty_3>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectConditionsStatic)
            {
                string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        if (t_Expression_3 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_3);
                        }
                        t_ResponseList = iSelect.ToList();

                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}||{t_Expression_3}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }

        /// <summary>
        /// 查询，静态，父表1子表4
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <typeparam name="TProperty_1">子表类型1</typeparam>
        /// <typeparam name="TProperty_2">子表类型2</typeparam>
        /// <typeparam name="TProperty_3">子表类型3</typeparam>
        /// <typeparam name="TProperty_4">子表类型4</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <param name="t_Expression_1">子表限制条件1</param>
        /// <param name="t_Expression_2">子表限制条件2</param>
        /// <param name="t_Expression_3">子表限制条件3</param>
        /// <param name="t_Expression_4">子表限制条件4</param>
        /// <returns>查询结果，父表1子表4</returns>

        public static List<T_object> Select<T_object, TProperty_1, TProperty_2, TProperty_3, TProperty_4>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null, Expression<Func<T_object, IEnumerable<TProperty_4>>> t_Expression_4 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        where TProperty_4 : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectConditionsStatic)
            {
                string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        if (t_Expression_3 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_3);
                        }
                        if (t_Expression_4 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_4);
                        }
                        t_ResponseList = iSelect.ToList();

                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}||{t_Expression_3}||{t_Expression_4}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }

        /// <summary>
        /// 查询，静态，父表1子表5
        /// </summary>
        /// <typeparam name="T_object">父表类型</typeparam>
        /// <typeparam name="TProperty_1">子表类型1</typeparam>
        /// <typeparam name="TProperty_2">子表类型2</typeparam>
        /// <typeparam name="TProperty_3">子表类型3</typeparam>
        /// <typeparam name="TProperty_4">子表类型4</typeparam>
        /// <typeparam name="TProperty_5">子表类型5</typeparam>
        /// <param name="t_Expression">父表限制条件</param>
        /// <param name="t_Expression_1">子表限制条件1</param>
        /// <param name="t_Expression_2">子表限制条件2</param>
        /// <param name="t_Expression_3">子表限制条件3</param>
        /// <param name="t_Expression_4">子表限制条件4</param>
        /// <param name="t_Expression_5">子表限制条件5</param>
        /// <returns>查询结果，父表1子表5</returns>
        public static List<T_object> Select<T_object, TProperty_1, TProperty_2, TProperty_3, TProperty_4, TProperty_5>(Expression<Func<T_object, bool>> t_Expression, Expression<Func<T_object, IEnumerable<TProperty_1>>> t_Expression_1 = null, Expression<Func<T_object, IEnumerable<TProperty_2>>> t_Expression_2 = null, Expression<Func<T_object, IEnumerable<TProperty_3>>> t_Expression_3 = null, Expression<Func<T_object, IEnumerable<TProperty_4>>> t_Expression_4 = null, Expression<Func<T_object, IEnumerable<TProperty_5>>> t_Expression_5 = null)
        where T_object : FreeSqlDateArgsBase, new()
        where TProperty_1 : FreeSqlDateArgsBase, new()
        where TProperty_2 : FreeSqlDateArgsBase, new()
        where TProperty_3 : FreeSqlDateArgsBase, new()
        where TProperty_4 : FreeSqlDateArgsBase, new()
        where TProperty_5 : FreeSqlDateArgsBase, new()
        {
            lock (LockSelectConditionsStatic)
            {
                string s_NoteMessage = $"Select，数据库{"查询"}操作，条件操作，静态";
                ConfigureConnect();
                List<T_object> t_ResponseList = new List<T_object>();
                try
                {
                    using (FreeSqlDateRepository<T_object> tempSongRepository = new FreeSqlDateRepository<T_object>(InstanceFreeSQL))
                    {
                        ISelect<T_object> iSelect = tempSongRepository.Where(t_Expression);
                        if (t_Expression_1 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_1);
                        }
                        if (t_Expression_2 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_2);
                        }
                        if (t_Expression_3 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_3);
                        }
                        if (t_Expression_4 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_4);
                        }
                        if (t_Expression_5 != null)
                        {
                            iSelect = iSelect.IncludeMany(t_Expression_5);
                        }
                        t_ResponseList = iSelect.ToList();

                        return t_ResponseList;
                    }
                }
                catch (Exception ex)
                {
                    s_NoteMessage += ex?.Message;
                    T_object t_Object = new T_object()
                    {
                        Result = FreeSqlDateResultEnum.NG,
                        Error = new Exception(s_NoteMessage, ex)
                    };
                    t_ResponseList.Add(t_Object);
                    SingleInstance?.Error($"错误：{s_NoteMessage}，表达式：{t_Expression}||{t_Expression_1}||{t_Expression_2}||{t_Expression_3}||{t_Expression_4}||{t_Expression_5}", ex, t_ResponseList);
                    return t_ResponseList;
                }
            }
        }
        #endregion

        #endregion

    }

    public class PagesResult<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public long TotalCount { get; set; }
        public List<T> Items { get; set; } = new List<T>();
    }

    public class PagedQueryOptions<T>
    {
        public Expression<Func<T, bool>> Where { get; set; }
        public Expression<Func<T, object>> OrderBy { get; set; }
        public bool IsDescending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public List<LambdaExpression> Includes { get; set; } = new();
    }

    public class PagedResult<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;
        public List<T> Items { get; set; } = new List<T>();
    }
}
