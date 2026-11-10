using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Index(nameof(RequestId), IsUnique = true)]
    public class RequestHistory
    {
        public Guid Id { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Comment { get; set; }
        public RequestStatus OldStatus { get; set; }
        public RequestStatus NewStatus { get; set; }
        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public User user { get; set; }
        public Guid RequestId { get; set; }
        [ForeignKey("RequestId")]
        public Request request { get; set; }


    }
}
