namespace FisioMobile.Infrastructure.DataAccess.Configurations;

using FisioMobile.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("paciente");

        builder.HasKey(p => new { p.Id });

        builder.Property(p => p.Id)
            .HasColumnName("id_paciente")
            .IsRequired();

        builder.Property(p => p.TipoDocumento)
            .HasColumnName("tipo_documento")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(p => p.NumeroDocumento)
            .HasColumnName("numero_documento")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.FechaNacimiento)
            .HasColumnName("fecha_nacimiento")
            .IsRequired();

        builder.Property(p => p.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();
    }
}
