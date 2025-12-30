using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ShippingMode.Server.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 上传图片
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ImageUploadController : ControllerBase
    {

        [HttpGet]
        public ImageUploadResponse Get(ImageUploadRequest request)
        {
            ImageUploadResponse response = new()
            {
                MessageID = request.MessageID,
                Message = $"",
                Result = ResultEnum.Error,
                // Modeling = request.Temp.Modeling
            };
            //if (request == null || string.IsNullOrEmpty(request.Temp.Image))
            //{
            //    response.Result = ResultEnum.No;
            //    response.Message = $"上传没有图片！";
            //    return response;
            //}
            //if (request.Temp.Modeling == "")
            //{
            //    response.Result = ResultEnum.No;
            //    response.Message = $"上传没有填写建模唯一标识！";
            //    return response;
            //}

            try
            {
                // 提取Base64数据，并去掉前缀
                ///9j/4WcNRXhpZgAASUkqAAgAAAALABsBBQABAAAAkgAAABoB
                
                //var base64Data = request.Temp.Image.Split(',')[1];

                //var imageBytes = Convert.FromBase64String(base64Data);

                //string directoryPath = AppDomain.CurrentDomain.BaseDirectory + Path.Combine("LoadImage");
                //if (!Directory.Exists(directoryPath))
                //{
                //    Directory.CreateDirectory(directoryPath);
                //}
                //string formatSpecifier = base64Data.Substring(5, base64Data.IndexOf(';') - 5);
                //var fileExtension = formatSpecifier.Split('/')[1];

                //string fileName = $"{response.Modeling}.{fileExtension}";
                //string filePath = Path.Combine(directoryPath, fileName);

                //System.IO.File.WriteAllBytes(filePath, imageBytes);
                //request.Temp.FilePath = filePath;
                //request.Temp.Image = base64Data;
                //FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                //List<ImageTable> imageTables =
                //freeSqlControl.SelectAsync<ImageTable>
                //(a => a.Modeling == request.Temp.Modeling).Result;
                //if (imageTables.Count == 0)
                //{
                //    response.Result = ResultEnum.Yes;
                //    response.Message = "建模唯一标识已经存在";
                //    return response;
                //}
                //ImageTable SqlResult = request.Temp.Insert().Result;

                //if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{"图片表"}，新增失败";
                //    return response;
                //}

                response.Result = ResultEnum.Yes;
                response.Message = $"{"图片表"}，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }

        [HttpPost]
        public ImageUploadResponse Post(ImageUploadRequest request)
        {
            ImageUploadResponse response = new()
            {
                MessageID = request.MessageID,
                Message = $"",
                Result = ResultEnum.Error,
                // Modeling = request.Temp.Modeling
            };
            //if (request == null || string.IsNullOrEmpty(request.Temp.Image))
            //{
            //    response.Result = ResultEnum.No;
            //    response.Message = $"上传没有图片！";
            //    return response;
            //}
            //if (request.Temp.Modeling == "")
            //{
            //    response.Result = ResultEnum.No;
            //    response.Message = $"上传没有填写建模唯一标识！";
            //    return response;
            //}

            try
            {
                // 提取Base64数据，并去掉前缀
                ///9j/4WcNRXhpZgAASUkqAAgAAAALABsBBQABAAAAkgAAABoB
                
                //var jsonImageData = JObject.Parse(request.Temp.Image);
                //var base64Data = (string)jsonImageData["image"];

                //if (string.IsNullOrEmpty(base64Data))
                //{
                //    response.Message = "图片数据无效";
                //    return response;
                //}
                //string formatSpecifier = base64Data.Substring(5, base64Data.IndexOf(';') - 5);
                //var fileExtension = formatSpecifier.Split('/')[1];
                //if (base64Data.StartsWith("data:image"))
                //{
                //    int index = base64Data.IndexOf("base64,") + 7;
                //    base64Data = base64Data.Substring(index);
                //}


                //byte[] imageBytes = Convert.FromBase64String(base64Data);

                //if (imageBytes == null)
                //{
                //    response.Message = "图片数据无效，无法进行Base64解码";
                //    return response;
                //}

                //string directoryPath = AppDomain.CurrentDomain.BaseDirectory + Path.Combine("LoadImage");
                //if (!Directory.Exists(directoryPath))
                //{
                //    Directory.CreateDirectory(directoryPath);
                //}
                //string fileName = $"{response.Modeling}.{fileExtension}";
                //string filePath = Path.Combine(directoryPath, fileName);

                //System.IO.File.WriteAllBytes(filePath, imageBytes);
                //request.Temp.FilePath = filePath;
                //request.Temp.Image = base64Data;

                //FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                //List<ImageTable> imageTables =
                //freeSqlControl.SelectAsync<ImageTable>
                //(a => a.Modeling == request.Temp.Modeling).Result;
                //if (imageTables.Count != 0)
                //{
                //    response.Result = ResultEnum.Yes;
                //    response.Message = "建模唯一标识已经存在";
                //    return response;
                //}
                //ImageTable SqlResult = request.Temp.Insert().Result;

                //if (SqlResult.Result == FreeSqlDateResultEnum.NG)
                //{
                //    response.Message = $"{"图片表"}，新增失败";
                //    return response;
                //}

                response.Result = ResultEnum.Yes;
                response.Message = $"{"图片表"}，新增成功";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }
        }



        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }


        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }

    public class ImageUploadResponse : GeneralResponseBase
    {
        public string Modeling { get; set; }
        public string Image { get; set; }
    }


    public class ImageUploadRequest : GeneralRequestBase
    {
        //public ImageTable Temp { get; set; }
    }

}
