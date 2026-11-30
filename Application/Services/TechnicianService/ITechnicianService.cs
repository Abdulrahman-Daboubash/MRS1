using Application.Services.TechnicianService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.TechnicianService
{
    public interface ITechnicianService
    {
        Task AddTechnician(Guid technicianId, Guid categoryId);
        Task<List<GetTechnicianDto>> GetTechnicians();
        Task<GetTechnicianDto> GetTechnicianById(Guid id);
        Task DeleteTechnician(Guid id);
    }
}
