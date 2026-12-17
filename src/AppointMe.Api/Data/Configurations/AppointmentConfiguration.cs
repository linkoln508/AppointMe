using AppointMe.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointMe.Api.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("appointments");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Время без часового пояса
        builder.Property(a => a.StartTime).HasColumnType("timestamp without time zone");
        builder.Property(a => a.EndTime).HasColumnType("timestamp without time zone");
        builder.Property(a => a.CancelledAt).HasColumnType("timestamp without time zone");
        builder.Property(a => a.CreatedAt)
            .HasColumnType("timestamp without time zone")
            .HasDefaultValueSql("now()");

        builder.HasOne<Business>()
            .WithMany()
            .HasForeignKey(a => a.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne<Service>()
            .WithMany()
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Записи бизнеса за день (WHERE)
        builder.HasIndex(a => new { a.BusinessId, a.StartTime });

        // Записи клиента по времени
        builder.HasIndex(a => new { a.CustomerId, a.StartTime });
    }
}