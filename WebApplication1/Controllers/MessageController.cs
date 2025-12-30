using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using ShippingMode.Server.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Autho.JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly ILogger<MessageController> _logger;

        public MessageController(IMessageService messageService, ILogger<MessageController> logger)
        {
            _messageService = messageService;
            _logger = logger;
        }

        /// <summary>
        /// 获取队列中所有SN
        /// </summary>
        /// <returns>SN列表</returns>
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllSns()
        {
            var sns = await _messageService.GetAllSnsAsync();
            _logger.LogDebug("获取所有SN，数量：{Count}", sns.Count());
            return Ok(sns);
        }

        [HttpPost("addSn")]
        public async Task<IActionResult> AddSn(string sn)
        {
            if (string.IsNullOrWhiteSpace(sn))
            {
                return BadRequest("SN不能为空");
            }

            var success = await _messageService.EnqueueSnAsync(sn);

            if (success)
            {
                return Ok($"SN {sn} 已加入处理队列");
            }
            else
            {
                return Conflict("SN队列已满或处理失败");
            }
        }

        [HttpDelete("removeSn")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveSn(string sn)
        {
            if (string.IsNullOrWhiteSpace(sn))
            {
                return BadRequest("SN不能为空");
            }

            var success = await _messageService.RemoveSnAsync(sn);

            if (success)
            {
                return Ok($"SN {sn} 已成功处理并删除");
            }
            else
            {
                return NotFound($"未找到SN {sn} 或处理失败");
            }
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetSnCount()
        {
            var count = await _messageService.GetCurrentSnCountAsync();
            return Ok(new { Count = count });
        }
    }
}
