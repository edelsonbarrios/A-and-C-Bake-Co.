using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public sealed class StaffConfiguration : IEntityTypeConfiguration<Staff>
    {
        public void Configure(EntityTypeBuilder<Staff> builder)
        {
            // Table name
            builder.ToTable("staffs");

            // Primary Key
            builder.HasKey(e => e.Id);

            //Constraints
            builder.HasIndex(e => e.Username).IsUnique();

            builder.Property(e => e.Username).IsRequired().HasMaxLength(255);
            builder.Property(e => e.HashedPassword).IsRequired().HasMaxLength(255);
            builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Role).IsRequired();
            builder.Property(e => e.CreatedBy).IsRequired();

            builder.Property(e => e.Version).IsRowVersion();
        }
    }
}
