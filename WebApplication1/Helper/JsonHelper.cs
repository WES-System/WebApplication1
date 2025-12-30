using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace WebApplication1.Helper
{
    public static class JsonHelper
    {
        /// <summary>
        /// 将对象序列化为 JSON 字符串
        /// </summary>
        public static string SerializeObject<T>(T obj)
        {
            return JsonSerializer.Serialize(obj); // 无可选参数
        }

        /// <summary>
        /// 将 JSON 字符串反序列化为对象
        /// </summary>
        public static T DeserializeObject<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json); // 无可选参数
        }
    }
}
