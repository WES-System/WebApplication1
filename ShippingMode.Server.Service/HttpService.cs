using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShippingMode.Server.IService;
using ShippingMode.Server.Models;

namespace ShippingMode.Server.Service
{
    public class HttpService : IHttpService
    {
        private readonly HttpClient _httpClient;

        public HttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("X-lr-request-id", Guid.NewGuid().ToString("N"));
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.Timeout = TimeSpan.FromSeconds(5); // 设置超时时间
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                //_logger.LogInformation($"HTTP请求成功: {url}, 响应: {responseJson}");

                return JsonConvert.DeserializeObject<TResponse>(responseJson);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"HTTP请求失败: {url}");
                throw; // 重新抛出异常，由调用者处理
            }
        }

        public async Task<TResponse> GetAsync<TResponse>(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                //_logger.LogInformation($"HTTP请求成功: {url}, 响应: {responseJson}");

                return JsonConvert.DeserializeObject<TResponse>(responseJson);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"HTTP请求失败: {url}");
                throw; // 重新抛出异常，由调用者处理
            }
        }
    }
}
