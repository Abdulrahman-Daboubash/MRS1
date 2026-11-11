using Application.Services.RequestService;
using Application.Services.RequestService.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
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
        public async Task<IActionResult> CreateRequests (CreateRequestDto input)
        {
            await _requestService.CreateRequest(input);

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateRequest (Guid id , UpdateRequestDto input)
        {
            await _requestService.UpdateRequest(id , input);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetRequests ()
        {
            var requests = await _requestService.GetRequests();

            return Ok(requests);
        }

        [HttpPatch("{requestId}/{technicianId}")]
        public async Task<IActionResult> UpdateTechnician (Guid requestId , Guid technicianId)
        {
            await _requestService.UpdateTechnician(requestId , technicianId);

            return Ok();
        }
    }
}
