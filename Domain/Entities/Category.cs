using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Category
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public TypeCategory CategoryType { get; set; }
        public ICollection<Request> request { get; set; }
        public ICollection<TechnicianCategory> technicianCategory { get; set; }

    }
}
