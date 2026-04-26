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
    public class AttendeesConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.Property(a => a.HomeAddress).HasComputedColumnSql("[Street] + ', ' + [City] + ', ' + [Country] + ' ' + [PostalCode]");
        }
    }
}
