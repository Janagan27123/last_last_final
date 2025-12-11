using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DreamLanka.Domain.Entities;

namespace DreamLanka.Infrastructure.Data.Configurations;

public class KYCDetailConfiguration : IEntityTypeConfiguration<KYCDetail>
{
    public void Configure(EntityTypeBuilder<KYCDetail> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(k => k.NICFrontPhotoUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(k => k.NICBackPhotoUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(k => k.SelfiePhotoUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(k => k.AddressProofUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(k => k.UserId)
            .IsUnique();
    }
}


