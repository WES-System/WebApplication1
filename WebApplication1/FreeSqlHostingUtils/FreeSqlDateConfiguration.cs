using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace FreeSqlHostingUtils
{
    public class FreeSqlDateConfiguration
    {
        /// <summary>
        /// XML序列化某一类型到指定的文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="obj"></param>
        /// <param name="type"></param>
        public static void SerializeToXml<T_object>(string filePath, T_object t_object)
        where T_object : XmlDateConfig
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    XmlSerializer xs = new XmlSerializer(typeof(T_object));
                    xs.Serialize(writer, t_object);
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 从某一XML文件反序列化到某一类型
        /// </summary>
        /// <param name="filePath">待反序列化的XML文件名称</param>
        /// <param name="type">反序列化出的</param>
        /// <returns></returns>
        public static T DeserializeFromXml<T>(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new ArgumentNullException(filePath + " not Exists");

                using (StreamReader reader = new StreamReader(filePath))
                {
                    XmlSerializer xs = new XmlSerializer(typeof(T));
                    T ret = (T)xs.Deserialize(reader);
                    return ret;
                }
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }
    }

    [XmlType(TypeName = "freeSqlDateConfig")]
    public class XmlDateConfig
    {
        [XmlArray("tempRules")]
        public List<XmlRule> xmlRules { get; set; }
    }

    [XmlType(TypeName = "tempRule")]
    public class XmlRule
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlArray("params")]
        public List<paramsItem> tempParams { get; set; }
    }

    [XmlType(TypeName = "tempItem")]
    public class paramsItem
    {
        [XmlAttribute]
        public string name { get; set; }
        [XmlAttribute]
        public string value { get; set; }
    }

}

