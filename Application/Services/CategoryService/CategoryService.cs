using Application.Repositories;
using Application.Services.CategoryService.Dto;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.CategoryService
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _categoryRepository;

        public CategoryService (IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<GetCategoryDto>> GetCategories(string? name)
        {
            name = !string.IsNullOrEmpty(name) ? name.ToLower().Trim() : null;

            var data = _categoryRepository.GetAll();

            if (name != null)
            {
                data = data.Where(x => x.Name.ToLower().Trim() == name);
            }

            var result = data.Select(x => new GetCategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description= x.Description,
            }).ToList();

            return result;
        }

        public async Task<GetCategoryDto> GetCategoryById(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                throw new Exception("Category not found");
            }

            var result = new GetCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
            };

            return result;
        }
    }
}
