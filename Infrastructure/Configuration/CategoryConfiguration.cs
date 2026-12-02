using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Configuration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure (EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                
                new Category
                {
                    Id = Guid.Parse("009deb0a-2249-4cff-887f-a05e9bbd5dc7"),
                    Name = "Electrical",
                    CategoryType = Domain.Enums.TypeCategory.Electrical,
                    Description = "Issues with lighting fixtures, power outlets, circuit breakers, and internal wiring."
                },
                new Category
                {
                    Id = Guid.Parse("b82a2b34-1385-4105-a189-4bf076aaacc5"),
                    Name = "Plumbing",
                    CategoryType = Domain.Enums.TypeCategory.Plumbing,
                    Description = "Water leaks, clogged drains, faulty faucets, and water heater malfunctions."
                },
                new Category
                {
                    Id = Guid.Parse("3530c821-24b0-40d8-ad52-2420284d7a16"),
                    Name = "HVAC",
                    CategoryType = Domain.Enums.TypeCategory.HVAC,
                    Description = "Heating or cooling issues, air conditioner refrigerant or water leaks, and filter maintenance."
                },
                new Category
                {
                    Id = Guid.Parse("707778e1-ab36-4589-be46-df22d7cd270d"),
                    Name = "Carpentry & Doors",
                    CategoryType = Domain.Enums.TypeCategory.CarpentryAndDoors,
                    Description = "Broken locks, hinges, doors, windows, and wooden fixtures or furniture."
                },
                new Category
                {
                    Id = Guid.Parse("b3f717c3-1496-4d01-ac90-a29b7fba7628"),
                    Name = "IT & Network",
                    CategoryType = Domain.Enums.TypeCategory.ITAndNetwork,
                    Description = "Internet outages, Wi-Fi access point issues, printers, and workstation hardware or software problems."
                },
                new Category
                {
                    Id = Guid.Parse("79b60a18-a95d-4ce2-9934-14f573ba8457"),
                    Name = "Appliances & Equipment",
                    CategoryType = Domain.Enums.TypeCategory.AppliancesAndEquipment,
                    Description = "Operational faults in site appliances or specialized equipment."
                },
                new Category
                {
                    Id = Guid.Parse("3ff5a657-0a59-46c3-b616-ef386612b6b0"),
                    Name = "General Maintenance",
                    CategoryType = Domain.Enums.TypeCategory.GeneralMaintenance,
                    Description = "Minor repairs and upkeep that do not fall under a specific trade, such as touch-up painting or basic finishing."
                },
                new Category
                {
                    Id = Guid.Parse("3469b944-934c-47ed-b2fd-e257dc2712a9"),
                    Name = "Other",
                    CategoryType = Domain.Enums.TypeCategory.Other,
                    Description = "Maintenance requests that do not fit any of the predefined categories or require manual triage by an admin."
                }
                );
        }
    }
}
