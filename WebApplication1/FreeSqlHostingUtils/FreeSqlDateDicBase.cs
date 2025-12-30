using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSqlHostingUtils
{
    class FreeSqlDateDicBase<T_object> where T_object : FreeSqlDateArgsBase, new()
    {
        private static HashSet<long> LocalMonitorList { get; set; }
        = new HashSet<long>();

        private static readonly object LockAdd = new object();
        public static bool Add(long message)
        {
            lock (LockAdd)
            {
                try
                {
                    if (LocalMonitorList.Add(message))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("当前新加异常" + ex);
                }
            }
        }

        private static readonly object LockDelete = new object();
        public static bool Delete(long message)
        {
            lock (LockDelete)
            {
                try
                {
                    if (LocalMonitorList.Remove(message))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception("当前移除异常" + ex);
                }
            }

        }

        private static readonly object LockGetCount = new object();
        public static int GetCount()
        {
            lock (LockGetCount)
            {
                try
                {
                    int count = LocalMonitorList.Count;
                    return count;

                }
                catch (Exception ex)
                {
                    throw new Exception("当前获取数量异常" + ex);
                }
            }
        }

        private static readonly object LockGetList = new object();
        public static List<long> GetList()
        {
            lock (LockGetList)
            {
                try
                {
                    List<long> tempList = LocalMonitorList.ToList(); ;
                    return tempList;

                }
                catch (Exception ex)
                {
                    throw new Exception("当前获取列表异常" + ex);
                }
            }
        }

        private static readonly object LockClear = new object();
        public static bool Clear(long message)
        {
            lock (LockClear)
            {
                try
                {
                    LocalMonitorList.Clear();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("当前获取层级异常" + ex);
                }
            }

        }

        
    }

}
