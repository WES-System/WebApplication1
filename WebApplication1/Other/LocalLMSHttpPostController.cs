using Autho.JWT.Controllers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace LMSHttpClient
{
    public class LocalLMSHttpPost
    {
        public async Task<LmsResponse> ComparePackingPost<T_object_0>(string url, string next, T_object_0 t_object)
        where T_object_0 : LmsRequest, new()
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(25);

                    var jsonRequest = JsonConvert.SerializeObject(t_object);

                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    var httpClientresponse = await httpClient.PostAsync(url + next, content);

                    if (!httpClientresponse.IsSuccessStatusCode)
                    {
                        return new LmsResponse
                        {
                            Result = LmsEnum.N,
                            Message = $"LMS通讯ID{t_object.MessageID}_{next}通讯失败"
                        };
                    }

                    var contentPost = httpClientresponse.Content.ReadAsStringAsync().Result;
                    LmsResponse lMSGeneralResponse
                    = JsonConvert.DeserializeObject<LmsResponse>(contentPost);

                    string tempString = $"LMS通讯ID{t_object.MessageID}_";
                    lMSGeneralResponse.Message = tempString + lMSGeneralResponse.Message;

                    return lMSGeneralResponse;
                }
            }
            catch (Exception ex)
            {
                return new LmsResponse
                {
                    Result = LmsEnum.N,
                    Message = $"LMS通讯ID{t_object.MessageID}_{next}通讯失败:{ex.Message}"
                };
            }
        }
    }

}
