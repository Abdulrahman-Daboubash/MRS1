using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.CategoryService.Dto
{
    public class CreateCategoryDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
