using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    public class Request
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public RequestStatus Status { get; set; } 
        public Guid UserId { get; set; }
        public User user { get; set; }
        public Guid? TechnicianId { get; set; }
        public User technician { get; set; }
        public Guid CategoryId { get; set; }
        public Category category { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? Rating { get; set; }
        public string? RatingComment { get; set; }
        public ICollection<RequestHistory> requestHistory { get; set; }
    }
}
