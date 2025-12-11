using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DreamLanka.Domain.Entities;

namespace DreamLanka.Infrastructure.Data.Configurations;

public class BankDetailConfiguration : IEntityTypeConfiguration<BankDetail>
{
    public void Configure(EntityTypeBuilder<BankDetail> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.BankName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.AccountNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.AccountHolderName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.BranchName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(b => b.UserId)
            .IsUnique();
    }
}


