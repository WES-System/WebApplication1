using System;
using System.Collections.Generic;
using System.Linq;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 获取模板位置查询
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class GetModelingQueryTestController : ControllerBase
    {

        [HttpPost]
        //[Authorize("Permission")]
        public GetModelingResponse Post(GeneralRequest request)
        {
            GetModelingResponse response = new()
            {
                Interviewer = request.Interviewer,
                WireTokens = request.WireTokens,
                MessageID = request.MessageID,
                Message = $"",
                Result = ResultEnum.Error
            };
            try
            {
                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();

                List<ModelingTable> tempList =
                freeSqlControl.SelectAsync<ModelingTable, ModelingLableTable>(a => true, b => b.ModelingLableList).Result;
                if (tempList.Count == 0)
                {
                    response.Message = $"当前数据不存在";
                    return response;

                }
                else 
                {
                    ModelingTable modelingMessageFirst = tempList.First();
                    if (modelingMessageFirst.Result == FreeSqlDateResultEnum.NG)
                    {
                        response.Message = $"{modelingMessageFirst.Error}";
                        return response;
                    }
                    else
                    {
                        response.Modeling = modelingMessageFirst.Modeling;
                        response.PositiveRotation = modelingMessageFirst.PositiveRotation;
                        response.FireLabel = modelingMessageFirst.FireLabel;
                        response.ModelingLength = modelingMessageFirst.ModelingLength;
                        response.ModelingWidth = modelingMessageFirst.ModelingWidth;
                        response.ModelingHeight = modelingMessageFirst.ModelingHeight;
                        response.ModelingLableList = new List<ModelingInterfaceCommunicationDerivedData>();

                        foreach (var item in modelingMessageFirst.ModelingLableList)
                        {
                            response.ModelingLableList.Add(new ModelingInterfaceCommunicationDerivedData
                            {
                                Name = item.Name,
                                ModelingX = item.ModelingX,
                                ModelingY = item.ModelingY,
                                PointX = item.PointX,
                                PointY = item.PointY
                            });
                        }
                        response.Result = ResultEnum.Yes;
                        response.Message = "查找成功";
                        return response;

                    }
                }
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }

        }
    }

   
}
