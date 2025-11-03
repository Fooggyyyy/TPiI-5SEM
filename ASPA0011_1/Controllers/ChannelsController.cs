using ASPA0011_1.Models;
using ChannelServiceLibary;
using GuidChannelServiceLibary;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ASPA0011_1.Models.DTO;

namespace ASPA0011_1.Controllers
{
    [ApiController]
    [Route("api/")]
    public class ChannelsController : Controller
    {
        private readonly IGuidChannelService IGuidChannelService;
        private readonly IChannelService IChannelService;
        public ChannelsController(IGuidChannelService IGuidChannelService, IChannelService IChannelService)
        {
            this.IGuidChannelService = IGuidChannelService;
            this.IChannelService = IChannelService;
        }

        [HttpGet("channels")]
        public async Task<IActionResult> GetAllChannels()
        {
            var result = await IChannelService.GetAllChannels();
            return Ok(result);
        }

        [HttpGet("channels/guid")]
        public async Task<IActionResult> GetGuidChannels()
        {
            var result = await IGuidChannelService.GetQueue();
            if (result is null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost("channels")]
        public async Task<IActionResult> AddChanels([FromBody] AddChannelRequestDTO request)
        {
            var result = await IChannelService.AddChannel(request.Command, request.Name, request.State, request.Description);
            if (request.State == ChannelServiceLibary.State.CLOSED)
                return NoContent();
            if (result is ChannelServiceLibary.ErrorMessage error)
                return StatusCode(500, error);
            return Ok(result);
        }

        [HttpPut("channels")]
        public async Task<IActionResult> UpdateChannels([FromBody] UpdateChannelRequestDTO request)
        {
            var result = await IChannelService.UpdateItems(request.Command, request.id, request.State, request.reason);
            if (result is ChannelServiceLibary.ErrorMessage error)
                return StatusCode(500, error);
            return Ok(result);
        }

        [HttpDelete("channels")]
        public async Task<IActionResult> DeleteChannels([FromBody] DeleteAllClosedChannelsDTO request)
        {
            var result = await IChannelService.DeleteAllClosedChannels(request.command, request.State);
            if (result is ChannelServiceLibary.ErrorMessage error)
                return StatusCode(500, error);
            return Ok(result);
        }

        [HttpPost("queue")]
        public async Task<IActionResult> QueueOperation([FromBody] QueueOperationDTO request)
        {
            var result = await IGuidChannelService.QueueOperation(request.Command, request.id, request.data);
            if (result is GuidChannelServiceLibary.ErrorMessage error)
                return StatusCode(500, error);
            return Ok(result);
        }
    }

    

}
