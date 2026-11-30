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

        public async Task CreateCategory(CreateCategoryDto input)
        {
            
            if(await _categoryRepository.GetAll().AnyAsync(x => x.Name.ToLower().Trim() == input.Name.ToLower().Trim()))
            {
                throw new Exception("Category Already Exist");
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                Description = input.Description,
            };

            await _categoryRepository.InsertAsync(category);
            await _categoryRepository.SaveChangesAsync();
        }

        public async Task DeleteCategory(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                throw new Exception("Category not found");
            }

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveChangesAsync();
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

        public async Task UpdateCategory(Guid id, CreateCategoryDto input)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            var x = "string";

            if (await _categoryRepository.GetAll().AnyAsync(x => x.Name.ToLower().Trim() == input.Name.ToLower().Trim() && x.Id != id))
            {
                throw new Exception("Name Already Exist");
            }

            if (category == null)
            {
                throw new Exception("Category not found");
            }

            if (input.Name != x)
            {
                category.Name = input.Name;
            }

            if (input.Description != x)
            {
                category.Description = input.Description;
            }

            await _categoryRepository.UpdateAsync(category);
            await _categoryRepository.SaveChangesAsync();
        }
    }
}
