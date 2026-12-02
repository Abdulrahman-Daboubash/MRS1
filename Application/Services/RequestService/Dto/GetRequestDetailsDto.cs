using Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService.Dto
{
    public class GetRequestDetailsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public RequestStatus Status { get; set; }
        public string UserName { get; set; }
        public string? TechnicianName { get; set; }
        public string CategoryName { get; set; }
        public string? Location { get; set; }
        public string? TechnicianNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? Rating { get; set; }         
        public List<RequestHistoryDto> History { get; set; }
        public string? Image { get; set; }
    }
}
