using Application.Services.TechnicianService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicianController : ControllerBase
    {
        private readonly ITechnicianService _technicianService;

        public TechnicianController (ITechnicianService technicianService)
        {
            _technicianService = technicianService;
        }

        [HttpPost]
        public async Task<IActionResult> AddTechnician(Guid technicianId, Guid categoryId)
        {
            await _technicianService.AddTechnician(technicianId, categoryId);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetTechnicians ()
        {
            var technicians = await _technicianService.GetTechnicians();

            return Ok(technicians);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTechnicianById (Guid id)
        {
            var technician = await _technicianService.GetTechnicianById(id);

            return Ok(technician);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTechnician (Guid id)
        {
            await _technicianService.DeleteTechnician(id);

            return Ok();
        }
    }
}
