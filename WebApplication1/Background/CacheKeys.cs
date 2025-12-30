using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication1.Background
{
    /// <summary>
    /// 缓存键
    /// </summary>
    public static class CacheKeys
    {
        public const string AGVTasks = "AGVTasks";
        public const string ProcessingAGVTasks = "ProcessingAGVTasks";
        public const string WaitingAGVTasks = "WaitingAGVTasks";
        public const string AGVModels = "ProcessingAGVModels";
        public const string cachePwdKeyPrefix = "Pwd_";
        public const string cacheKeyPrefix = "MenuList_";
    }
}
