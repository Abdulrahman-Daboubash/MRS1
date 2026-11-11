using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Index(nameof(RequestId), IsUnique = true)]
    public class RequestDetail
    {
        public Guid Id { get; set; }
        public string Location { get; set; }
        public string? UserNotes { get; set; }
        public string? TechnicianNotes { get; set; }
        public Guid RequestId { get; set; }
        [ForeignKey("RequestId")]
        public Request request { get; set; }
        public string? PhotoURL { get; set; }
    }
}
