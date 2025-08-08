using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database;

public class OvenConfiguration : IEntityTypeConfiguration<OvenEntity>
{
    public void Configure(EntityTypeBuilder<OvenEntity> builder)
    {
        builder.ToTable("ovens");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.MacAddress)
            .IsRequired()
            .HasMaxLength(30)
            .HasColumnName("mac_address");

        builder.Property(p => p.Temperature)
            .IsRequired()
            .HasColumnName("temperature");
        
        builder.Property(p => p.TS)
            .HasColumnName("ts")
            .IsRequired();


        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at");
    }
}