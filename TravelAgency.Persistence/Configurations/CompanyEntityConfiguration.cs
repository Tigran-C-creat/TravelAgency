using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Persistence.Configurations
{
    public class CompanyEntityConfiguration : IEntityTypeConfiguration<CompanyEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyEntity> builder)
        {
            builder.ToTable("company");
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.Inn)
                .IsUnique()
                .HasDatabaseName("ux_company_inn");

            // Связь Company (1) → Clients (N)
            builder
                .HasMany(c => c.Clients)
                .WithOne(c => c.Company)
                .HasForeignKey(c => c.CompanyId);
        }
    }
}
