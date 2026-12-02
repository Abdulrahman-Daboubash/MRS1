using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService.Dto
{
    public class UpdateRequestDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Guid? CategoryId { get; set; }
        public string? Location { get; set; }
        public IFormFile? Image { get; set; }
    }
}
