using EFCore_Assignment2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment2.Configuration
{
    public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {

            builder.HasOne(o => o.Organizer)
                   .WithOne(op => op.OrganizerProfile)
                   .HasForeignKey<OrganizerProfile>(op => op.OrganizerId);

        }
    }
}
