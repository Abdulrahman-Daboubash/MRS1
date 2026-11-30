using Application.Repositories;
using Application.Services.TechnicianService.Dto;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.TechnicianService
{
    public class TechnicianService : ITechnicianService
    {
        private readonly IGenericRepository<TechnicianCategory> _technicianRepository;

        public TechnicianService (IGenericRepository<TechnicianCategory> technicianRepository)
        {
            _technicianRepository = technicianRepository;
        }

        public async Task AddTechnician(Guid technicianId, Guid categoryId)
        {
            if(await _technicianRepository.GetAll().AnyAsync(x => x.TechnicianId == technicianId && x.CategoryId == categoryId))
            {
                throw new Exception("Technician already assigned to this category");
            }

            var technician = new TechnicianCategory
            {
                Id = Guid.NewGuid(),
                TechnicianId = technicianId,
                CategoryId = categoryId
            };

            await _technicianRepository.InsertAsync(technician);
            await _technicianRepository.SaveChangesAsync();
        }

        public async Task DeleteTechnician(Guid id)
        {
            var technician = await _technicianRepository.GetByIdAsync(id);

            if (technician == null)
            {
                throw new Exception("Technician not found");
            }

            _technicianRepository.Delete(technician);
            await _technicianRepository.SaveChangesAsync();
        }

        public async Task<GetTechnicianDto> GetTechnicianById(Guid id)
        {
            var technician = await _technicianRepository.GetAll().Where(x => x.TechnicianId == id).Include(x => x.Technician).Include(x => x.category).FirstOrDefaultAsync();

            if (technician == null)
            {
                throw new Exception("Technician not found");
            }

            var result = new GetTechnicianDto
            {
                TechnicianName = technician.Technician.Name,
                CategoryName = technician.category.Name
            };

            return result;
        }

        public async Task<List<GetTechnicianDto>> GetTechnicians()
        {
            var technician = _technicianRepository.GetAll().Include(x => x.Technician).Include(x => x.category);

            var result = technician.Select(data => new GetTechnicianDto
            {
                TechnicianName = data.Technician.Name,
                CategoryName = data.category.Name
            }).ToList();

            return result;
        }
    }
}
