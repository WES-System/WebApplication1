using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SystemAdmin.Models;

namespace ShippingMode.Server.Start.Extensions
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly IFreeSql _db;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger, IFreeSql db)
        {
            _next = next;
            _logger = logger;
            _db = db;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopwatch = new Stopwatch();
            var request = context.Request;
            var response = context.Response;

            string requestBody = "";
            string responseBody = "";

            var originalResponseBody = response.Body;

            try
            {
                request.EnableBuffering();

                using (var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    requestBody = await reader.ReadToEndAsync();
                    request.Body.Position = 0; // Reset the position for downstream middlewares
                }

                using (var newResponseBody = new MemoryStream())
                {
                    response.Body = newResponseBody;
                    stopwatch.Start();

                    await _next(context);

                    stopwatch.Stop();
                    newResponseBody.Seek(0, SeekOrigin.Begin);
                    responseBody = await new StreamReader(newResponseBody).ReadToEndAsync();
                    newResponseBody.Seek(0, SeekOrigin.Begin);

                    await newResponseBody.CopyToAsync(originalResponseBody);
                }
            }
            finally
            {
                response.Body = originalResponseBody;

                var log = new SystemOperateLog
                {
                    IP = context.Connection.RemoteIpAddress?.ToString(),
                    ApiPath = request.Path,
                    ApiMethod = request.Method,
                    Params = requestBody,
                    Result = responseBody,
                    ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
                    LogStatus = response.StatusCode == StatusCodes.Status200OK ? 1 : 0,
                    CreateTime = DateTime.UtcNow,
                    ModifyTime = DateTime.UtcNow
                };

                await _db.Insert(log).ExecuteAffrowsAsync();

                _logger.LogInformation("Request logged with ID: {LogId}", log.Id);
            }
        }
    }
}
