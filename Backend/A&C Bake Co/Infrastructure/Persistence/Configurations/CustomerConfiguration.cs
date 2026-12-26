using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            // Table name
            builder.ToTable("customers");

            // Primary Key
            builder.HasKey(e => e.Id);

            // Constraints
            builder.Property(e => e.LastName).IsRequired().HasMaxLength(255);
            builder.Property(e => e.FirstName).IsRequired().HasMaxLength(255);
            builder.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(11);
            builder.Property(e => e.Email).HasMaxLength(255);
        }
    }
}
