using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string? Location { get; set; }
        public Guid RoleId { get; set; }
        [ForeignKey("RoleId")]
        public Role role { get; set; }
        public ICollection<Request> request { get; set; }
        public ICollection<TechnicianCategory> technicianCategory { get; set; }

    }
}
