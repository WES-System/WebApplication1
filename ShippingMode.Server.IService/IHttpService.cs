using System;
using System.Threading.Tasks;

namespace ShippingMode.Server.IService
{
    public interface IHttpService
    {
        Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest request);
        Task<TResponse> GetAsync<TResponse>(string url);
    }
}
