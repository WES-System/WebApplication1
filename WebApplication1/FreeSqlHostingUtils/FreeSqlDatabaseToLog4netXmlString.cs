using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FreeSqlHostingUtils
{
    class FreeSqlDatabaseToLog4netXmlString
    {
        private const string Debug = "DEBUG";
        private const string Info = "INFO";
        private const string Warn = "WARN";
        private const string Error = "ERROR";
        private const string Fatal = "FATAL";
        private const string All = "ALL";

        public Log4net_XmlMessage CreatXMLString()
        {
            return new Log4net_XmlMessage
            {
                root = new Root_XmlMessage(),

                logger = new List<Logger_XmlMessage>(),

                appender = new List<Appender_XmlMessage>(),

            };
        }

        public string InsertXMLString(ref Log4net_XmlMessage log4Net, string tempName, string firstPath, string secondPath)
        {
            string pathRootAll = $"Appender_{tempName}_{All}";
            log4Net.root = CreatXmlRoot(All, pathRootAll);
            log4Net.appender.Add(CreatXmlAppender(pathRootAll, $"{firstPath}\\{secondPath}\\{tempName}\\{All}\\", null));

            string pathDebug = $"Appender_{tempName}_{Debug}";
            string pathInfo = $"Appender_{tempName}_{Info}";
            string pathWarn = $"Appender_{tempName}_{Warn}";
            string pathError = $"Appender_{tempName}_{Error}";

            log4Net.logger.Add(CreatXmlLoger(tempName, All, pathDebug, pathInfo, pathWarn, pathError));

            log4Net.appender.Add(CreatXmlAppender(pathDebug, $"{firstPath}\\{secondPath}\\{tempName}\\{Debug}\\", $"{Debug}"));
            log4Net.appender.Add(CreatXmlAppender(pathInfo, $"{firstPath}\\{secondPath}\\{tempName}\\{Info}\\", $"{Info}"));
            log4Net.appender.Add(CreatXmlAppender(pathWarn, $"{firstPath}\\{secondPath}\\{tempName}\\{Warn}\\", $"{Warn}"));
            log4Net.appender.Add(CreatXmlAppender(pathError, $"{firstPath}\\{secondPath}\\{tempName}\\{Error}\\", $"{Error}"));

            return Seriaize(log4Net);
        }

        public Logger_XmlMessage CreatXmlLoger(string name, string value, string @ref__debug, string @ref_info, string @ref_warn, string @ref_error)
        {
            return new Logger_XmlMessage
            {
                name = name,
                level = new Level_XmlMessage
                {
                    value = value
                },
                appenderref = new List<Appenderref_XmlMessage>
                {
                    new Appenderref_XmlMessage{ @ref = @ref__debug },
                    new Appenderref_XmlMessage{ @ref = @ref_info },
                    new Appenderref_XmlMessage{ @ref = @ref_warn },
                    new Appenderref_XmlMessage{ @ref = @ref_error },
                }

            };
        }
        public Appender_XmlMessage CreatXmlAppender(string name, string Filevalue, string level, string MaxSizeRollBackupsvalue = "1000", string MaximumFileSizevalue = "60MB")
        {
            Appender_XmlMessage Temp_Appender_XmlMessage = new Appender_XmlMessage
            {
                name = name,

                type = "log4net.Appender.RollingFileAppender",

                lockingModel = new LockingModel_XmlMessage { type = "log4net.Appender.FileAppender+MinimalLock" },
                param = new List<Param_XmlMessage>
                {
                    new Param_XmlMessage{ name = "Encoding", value = "utf-8" },
                    new Param_XmlMessage{ name = "File", value = Filevalue },
                    new Param_XmlMessage{ name = "DatePattern", value = "yyyy-MM-dd'.txt'" },
                    new Param_XmlMessage{ name = "AppendToFile", value = "true" },
                    new Param_XmlMessage{ name = "StaticLogFileName", value = "false" },
                    new Param_XmlMessage{ name = "RollingStyle", value = "Date" },
                    new Param_XmlMessage{ name = "MaxSizeRollBackups", value = MaxSizeRollBackupsvalue },
                    new Param_XmlMessage{ name = "MaximumFileSize", value = MaximumFileSizevalue }
                },

                layout = new Layout_XmlMessage
                {
                    type = "log4net.Layout.PatternLayout",
                    param = new List<Param_XmlMessage>
                    {
                        new Param_XmlMessage
                        {
                            name = "ConversionPattern",
                            value =
                            "时间：%date%n" +
                            "线程：%thread%n" +
                            "级别：%-5level%n" +
                            "位置：%location%n" +
                            "异常：%exception%n" +
                            "消息：%message%newline%n" +
                            "------------------------------------------%n"
                        }
                    }
                }
            };
            if (level != null)
            {
                Temp_Appender_XmlMessage.filter = new Filter_XmlMessage
                {
                    type = "log4net.Filter.LevelRangeFilter",
                    levelMin = new LevelMin_XmlMessage { value = level },
                    levelMax = new LevelMax_XmlMessage { value = level }
                };
            }
            return Temp_Appender_XmlMessage;

        }
        public Root_XmlMessage CreatXmlRoot(string levelvalue, string appenderrefref)
        {
            return new Root_XmlMessage
            {
                level = new Level_XmlMessage
                {
                    value = levelvalue
                },
                appenderref = new Appenderref_XmlMessage
                {
                    @ref = appenderrefref
                }
            };
        }


        public static object LockSeriaize = new object();
        /// <summary>
        /// 将对象序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Seriaize<T>(T value)
        {
            lock (LockSeriaize)
            {


                string result = string.Empty;
                using (StringWriter stringWriter = new StringWriter())
                {

                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));

                    XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
                    namespaces.Add("", "");

                    xmlSerializer.Serialize(stringWriter, value, namespaces);

                    result = stringWriter.ToString();
                };
                return result;
            }
        }

        /// <summary>
        /// 实体类反序列化
        /// </summary>
        /// <param name="xml"></param>
        /// <returns></returns>
        public static T ReadFromXML<T>(string xml)
        {
            T entity;
            byte[] byts = Encoding.Unicode.GetBytes(xml);
            using (MemoryStream stream = new MemoryStream(byts))
            {
                XmlSerializer xs = new XmlSerializer(typeof(T));
                entity = (T)xs.Deserialize(stream);
                return entity;
            }
        }
    }
    #region Log4net

    [XmlRoot("log4net")]
    public class Log4net_XmlMessage
    {
        [XmlElement("logger")]
        public List<Logger_XmlMessage> logger = new List<Logger_XmlMessage>();

        [XmlElement("appender")]
        public List<Appender_XmlMessage> appender = new List<Appender_XmlMessage>();

        [XmlElement("root")]
        public Root_XmlMessage root;
    }

    #endregion


    #region Logger


    [XmlRoot("Logger")]
    public class Logger_XmlMessage
    {
        [XmlAttribute]
        public string name;

        [XmlElement("level")]
        public Level_XmlMessage level;

        [XmlElement("appender-ref")]
        public List<Appenderref_XmlMessage> appenderref = new List<Appenderref_XmlMessage>();

    }

    public class Level_XmlMessage
    {
        [XmlAttribute]
        public string value;
    }
    public class Appenderref_XmlMessage
    {
        [XmlAttribute]
        public string @ref;
    }

    #endregion

    #region Appender

    [XmlRoot("Appender")]
    public class Appender_XmlMessage
    {
        [XmlAttribute]
        public string name;

        [XmlAttribute]
        public string type;

        [XmlElement("lockingModel")]
        public LockingModel_XmlMessage lockingModel;

        [XmlElement("param")]
        public List<Param_XmlMessage> param;

        [XmlElement("layout")]
        public Layout_XmlMessage layout;

        [XmlElement("filter")]
        public Filter_XmlMessage filter;

    }

    [XmlRoot("Filter")]
    public class Filter_XmlMessage
    {
        [XmlAttribute]
        public string type;

        [XmlElement("levelMin")]
        public LevelMin_XmlMessage levelMin;

        [XmlElement("levelMax")]
        public LevelMax_XmlMessage levelMax;

    }

    public class LevelMin_XmlMessage
    {
        [XmlAttribute]
        public string value;
    }

    public class LevelMax_XmlMessage
    {
        [XmlAttribute]
        public string value;
    }



    [XmlRoot("Layout")]
    public class Layout_XmlMessage
    {
        [XmlAttribute]
        public string type;

        [XmlElement("param")]
        public List<Param_XmlMessage> param;


    }

    public class LockingModel_XmlMessage
    {
        [XmlAttribute]
        public string type;
    }

    public class Param_XmlMessage
    {
        [XmlAttribute]
        public string name;
        [XmlAttribute]
        public string value;
    }

    #endregion

    #region Root

    [XmlRoot("Root")]
    public class Root_XmlMessage
    {
        [XmlElement("level")]
        public Level_XmlMessage level;

        [XmlElement("appender-ref")]
        public Appenderref_XmlMessage appenderref;

    }


    #endregion

}
