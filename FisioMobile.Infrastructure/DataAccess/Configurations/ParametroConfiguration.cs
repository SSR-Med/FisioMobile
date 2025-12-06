namespace FisioMobile.Infrastructure.DataAccess.Configurations;

using FisioMobile.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ParametroConfiguration : IEntityTypeConfiguration<Parametro>
{
    public void Configure(EntityTypeBuilder<Parametro> builder)
    {
        builder.ToTable("parametro");

        builder.HasKey(p => p.Key)
            .HasName("pk_parametro");

        builder.Property(p => p.Key)
            .HasColumnName("key")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.Value)
            .HasColumnName("value")
            .HasColumnType("json")
            .IsRequired();
    }
}
