using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ShippingMode.Server.Configuration
{
    public class Configuration : IConfiguration.IConfiguration
    {
        private static IConfigurationRoot configurationRoot;
        private static string configPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");

        static Configuration()
        {
            var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json");

            configurationRoot = builder.Build();
        }

        public string Read(string key)
        {
            return configurationRoot[key];
        }

        public bool Write(string key, string value)
        {
            try
            {
                if (!File.Exists(configPath))
                {
                    File.WriteAllText(configPath, "{}");
                }

                var json = JObject.Parse(File.ReadAllText(configPath));
                SetValue(json, key, value);
                File.WriteAllText(configPath, json.ToString(Formatting.Indented));

                // 重新加载配置使更改生效
                ((IConfigurationRoot)configurationRoot).Reload();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入配置失败: {ex.Message}");
                return false;
            }
        }

        public bool ContainsKey(string key)
        {
            return configurationRoot[key] != null;
        }

        public Dictionary<string, string> GetAllSettings()
        {
            var settings = new Dictionary<string, string>();
            foreach (var child in configurationRoot.GetChildren())
            {
                AddChildren(settings, child.Path, child);
            }
            return settings;
        }

        public bool DeleteKey(string key)
        {
            try
            {
                if (!File.Exists(configPath))
                {
                    return false;
                }

                var json = JObject.Parse(File.ReadAllText(configPath));
                RemoveKey(json, key);
                File.WriteAllText(configPath, json.ToString(Formatting.Indented));

                // 重新加载配置使更改生效
                ((IConfigurationRoot)configurationRoot).Reload();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除配置失败: {ex.Message}");
                return false;
            }
        }

        private void SetValue(JObject json, string path, string value)
        {
            var segments = path.Split(':');
            JToken current = json;

            for (int i = 0; i < segments.Length - 1; i++)
            {
                if (current.Type == JTokenType.Object)
                {
                    var obj = (JObject)current;
                    if (!obj.ContainsKey(segments[i]))
                    {
                        obj[segments[i]] = new JObject();
                    }
                    current = obj[segments[i]];
                }
                else if (current.Type == JTokenType.Array)
                {
                    int index;
                    if (int.TryParse(segments[i], out index) && index < ((JArray)current).Count)
                    {
                        current = ((JArray)current)[index];
                    }
                    else
                    {
                        throw new ArgumentException($"路径中的数组索引无效: {path}");
                    }
                }
                else
                {
                    throw new ArgumentException($"路径结构无效: {path}");
                }
            }

            if (current.Type == JTokenType.Object)
            {
                ((JObject)current)[segments.Last()] = value;
            }
            else
            {
                throw new ArgumentException($"无法在非对象节点上设置值: {path}");
            }
        }

        private void RemoveKey(JObject json, string path)
        {
            var segments = path.Split(':');
            JToken current = json;
            JToken parent = null;
            string lastSegment = null;

            for (int i = 0; i < segments.Length; i++)
            {
                if (current.Type == JTokenType.Object)
                {
                    var obj = (JObject)current;
                    if (!obj.ContainsKey(segments[i]))
                    {
                        return; // 键不存在
                    }

                    if (i == segments.Length - 1)
                    {
                        obj.Remove(segments[i]);
                        return;
                    }

                    parent = current;
                    lastSegment = segments[i];
                    current = obj[segments[i]];
                }
                else if (current.Type == JTokenType.Array)
                {
                    int index;
                    if (int.TryParse(segments[i], out index) && index < ((JArray)current).Count)
                    {
                        if (i == segments.Length - 1)
                        {
                            ((JArray)current).RemoveAt(index);
                            return;
                        }

                        parent = current;
                        lastSegment = segments[i];
                        current = ((JArray)current)[index];
                    }
                    else
                    {
                        return; // 索引无效或超出范围
                    }
                }
                else
                {
                    return; // 无法继续遍历路径
                }
            }
        }

        private void AddChildren(Dictionary<string, string> settings, string parentPath, IConfigurationSection section)
        {
            if (!section.GetChildren().Any())
            {
                settings[parentPath] = section.Value;
            }
            else
            {
                foreach (var child in section.GetChildren())
                {
                    string childPath = string.IsNullOrEmpty(parentPath)
                        ? child.Key
                        : $"{parentPath}:{child.Key}";

                    AddChildren(settings, childPath, child);
                }
            }
        }
    }
}
