using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.CategoryService.Dto
{
    public class GetCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
