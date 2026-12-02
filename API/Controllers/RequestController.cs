using Application.Services.RequestService;
using Application.Services.RequestService.Dto;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public RequestController (IRequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequests ([FromForm] CreateRequestDto input)
        {
            await _requestService.CreateRequest(input);

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateRequest (Guid id ,[FromForm] UpdateRequestDto input)
        {
            await _requestService.UpdateRequest(id , input);

            return Ok();
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetRequests ()
        {
            var requests = await _requestService.GetRequests();

            return Ok(requests);
        }
        [Authorize(Roles = "Admin")]
        [HttpPatch("{requestId}/{technicianId}")]
        public async Task<IActionResult> UpdateTechnician (Guid requestId , Guid technicianId)
        {
            await _requestService.UpdateTechnician(requestId , technicianId);

            return Ok();
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyRequests ()
        {
            var data = await _requestService.GetMyRequests();

            return Ok(data);
        }
        [Authorize(Roles = "Admin,Technician")]
        [HttpPatch("{id}/Status")]
        public async Task<IActionResult> UpdateStatus(Guid id ,[FromBody] UpdateStatusDto input)
        {
            await _requestService.UpdateStatus(id , input);

            return Ok();
        }

        [Authorize(Roles = "Technician")]
        [HttpGet("assigned")]
        public async Task<IActionResult> GetAssignedRequests()
        {
            var data = await _requestService.GetAssignedRequests();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRequestDetails(Guid id)
        {
            var data = await _requestService.GetRequestDetails(id);
            return Ok(data);
        }

        [HttpPatch("{id}/Cancel")]
        public async Task<IActionResult> CancelRequest(Guid id)
        {
            await _requestService.CancelRequest(id);
            return Ok();
        }

        [HttpPatch("{id}/Close")]
        public async Task<IActionResult> CloseRequest(Guid id,[FromBody] CloseRequestDto input)
        {
            await _requestService.CloseRequest(id, input);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest (Guid id)
        {
            await _requestService.DeleteRequest(id);

            return Ok();
        }

        [HttpPatch("DeleteImage/{id}")]
        public async Task<IActionResult> DeleteImage (Guid id)
        {
            await _requestService.DeleteImage(id);

            return Ok();
        }

        [HttpPatch("UpdateImage/{id}")]
        public async Task<IActionResult> UpdateImage(Guid id ,[FromForm] IFormFile image)
        {
            await _requestService.UpdateImage(id , image);

            return Ok();
        }
    }
}
