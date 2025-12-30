using Autho.JWT.Controllers;
using FreeSqlHostingUtils;
using log4net;
using log4net.Config;
using log4net.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml;

public class LoggingMiddleware
{
    public class CommunicationLogEvent<T_object> where T_object : ControllerBase
    {
        #region 嵌套声明，Log4net接口

        private static volatile ILog _Logger;

        private static readonly object LockLogger = new object();
        public static ILog Logger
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

                            string tempGenericsEventType = $"{tempType}";

                            string result = tempControlXml.InsertXMLString(ref log4net_XmlMessage, tempGenericsEventType, "Logs", "Communication");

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
    }


    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint != null)
        {
            var controllerActionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
            if (controllerActionDescriptor != null)
            {
                // 判断控制器类或操作方法是否含有 [Nolog] 特性
                var hasNologAttribute = controllerActionDescriptor.ControllerTypeInfo.GetCustomAttributes(typeof(NoLogAttribute), inherit: true).Any() ||
                                        controllerActionDescriptor.MethodInfo.GetCustomAttributes(typeof(NoLogAttribute), inherit: true).Any();

                if (hasNologAttribute)
                {
                    await _next(context);
                    return;
                }
            }
        }

        // 日志记录逻辑
        var request = await FormatRequest(context.Request);
        var originalBodyStream = context.Response.Body;

        using (var responseBody = new MemoryStream())
        {
            context.Response.Body = responseBody;

            var stopwatch = Stopwatch.StartNew();
            await _next(context);
            stopwatch.Stop();

            var response = await FormatResponse(context.Response);
            await responseBody.CopyToAsync(originalBodyStream);

            // 异步记录请求和响应日志
            await LogRequestResponseAsync(context, request, response, stopwatch.Elapsed);
        }
    }

    private async Task<string> FormatRequest(HttpRequest request)
    {
        request.EnableBuffering();
        var buffer = new byte[Convert.ToInt32(request.ContentLength)];
        await request.Body.ReadAsync(buffer, 0, buffer.Length);
        var bodyAsText = System.Text.Encoding.UTF8.GetString(buffer);
        request.Body.Seek(0, SeekOrigin.Begin);  // Reset stream position

        return $"{bodyAsText}";
    }

    private async Task<string> FormatResponse(HttpResponse response)
    {
        response.Body.Seek(0, SeekOrigin.Begin);
        var text = await new StreamReader(response.Body).ReadToEndAsync();
        response.Body.Seek(0, SeekOrigin.Begin);

        return $"{text}";
    }

    private async Task LogRequestResponseAsync(HttpContext context, string request, string response, TimeSpan duration)
    {
        try
        {
            // 从HttpContext中获取Controller Type
            var endpoint = context.GetEndpoint();
            if (endpoint == null)
            {
                throw new InvalidOperationException("Endpoint未找到");
            }

            var controllerActionDescriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
            if (controllerActionDescriptor == null)
            {
                throw new InvalidOperationException("ControllerActionDescriptor未找到");
            }

            Type controllerType = controllerActionDescriptor.ControllerTypeInfo.AsType();

            // 验证参数
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (controllerType == null) throw new ArgumentNullException(nameof(controllerType));

            // 获取泛型的 CommunicationLogEvent<>.Logger 类型
            var communicationLogEventType = typeof(CommunicationLogEvent<>).MakeGenericType(controllerType);
            var loggerProperty = communicationLogEventType.GetProperty("Logger", BindingFlags.Public | BindingFlags.Static);
            if (loggerProperty == null)
            {
                throw new InvalidOperationException("Logger 属性在 CommunicationLogEvent 类型中未找到");
            }

            var loggerInstance = loggerProperty.GetValue(null);
            if (loggerInstance == null)
            {
                throw new InvalidOperationException("无法获取 Logger 属性值");
            }

            // 查找 Logger 的 Info 方法
            // 查找 Logger 的 Info 方法
            var infoMethod = loggerInstance.GetType().GetMethod("Info", new Type[] { typeof(string) });
            if (infoMethod == null)
            {
                throw new InvalidOperationException("Info 方法在 Logger 实例中未找到，或者方法签名不匹配");
            }
            string userAgent = "127.0.0.1:8866";
            if (context.Request.Headers.TryGetValue("User-Agent", out var userAgentValue))
            {
                userAgent = userAgentValue;
            }
            else
            {
                if (context.Request.Headers.TryGetValue("Host", out var userAgentValues))
                {
                    userAgent = userAgentValues;
                }
                else
                {
                    // 不存在
                }
            }
            var userAgentParser = UAParser.Parser.GetDefault().Parse(userAgent);
            string ua = userAgent;
            var client = UAParser.Parser.GetDefault().Parse(ua);
            var device = client.Device.Family;
            var Browser = client.UA.Family;
            var Os = client.OS.Family;
            var Device = device;
            var BrowserInfo = ua;
            // var IP = ShippingMode.Server.Start.Extensions.IPHelper.GetIP(context.Request);
            var IP = context.Connection.RemoteIpAddress?.ToString();

            Log4NetTable log4NetTable = new Log4NetTable
            {
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Interface = controllerType.Name,
                Method = context.Request.Method,
                Path = context.Request.Path,
                StatusCode = context.Response.StatusCode.ToString(),
                Time = $"{duration.TotalMilliseconds }ms",
                Request = request,
                Response = response,
                Browser = Browser,
                Os = Os,
                Device = Device,
                BrowserInfo = BrowserInfo,
                IP = IP
            };

            // 构造日志信息
            string message =
                $"名称：{log4NetTable.Interface}\r\n" +
                $"行为：{log4NetTable.Method}\r\n" +
                $"路由：{log4NetTable.Path}\r\n" +
                $"状态码：{log4NetTable.StatusCode}\r\n" +
                $"耗时：{log4NetTable.Time}\r\n" +
                $"请求：{log4NetTable.Request}\r\n" +
                $"答复：{log4NetTable.Response}\r\n";

            await Task.Run(() =>
            {
                // 调用 Logger.Info 方法
                infoMethod.Invoke(loggerInstance, new object[] { message });

                Log4NetTable log4NetTable1 = log4NetTable.Insert().Result;


            });
        }
        catch (Exception ex)
        {


        }

    }
}
