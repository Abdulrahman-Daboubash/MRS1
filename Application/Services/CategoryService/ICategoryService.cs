using Application.Services.CategoryService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.CategoryService
{
    public interface ICategoryService
    {
        Task<List<GetCategoryDto>> GetCategories(string? name);
        Task<GetCategoryDto> GetCategoryById (Guid id);
        Task CreateCategory (CreateCategoryDto input);
        Task UpdateCategory (Guid id, CreateCategoryDto input);
        Task DeleteCategory (Guid id);

    }
}
