using AppointMe.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointMe.Api.Data.Configurations;

public class BusinessDayConfiguration : IEntityTypeConfiguration<BusinessDay>
{
    public void Configure(EntityTypeBuilder<BusinessDay> builder)
    {
        builder.ToTable("business_days");

        builder.HasKey(bd => new {bd.BusinessId, bd.Date});

        builder.HasOne<Business>()
            .WithMany()
            .HasForeignKey(bd => bd.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        // xmin в PostgreSQL
        builder.Property(bd => bd.Version)
            .IsRowVersion();
    }
}