namespace FisioMobile.Infrastructure.DataAccess.Configurations;

using FisioMobile.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DiagnosticoConfiguration : IEntityTypeConfiguration<Diagnostico>
{
    public void Configure(EntityTypeBuilder<Diagnostico> builder)
    {
        builder.ToTable("diagnostico");

        builder.HasKey(d => d.Id)
            .HasName("pk_diagnostico");

        builder.Property(d => d.Id)
            .HasColumnName("id_diagnostico")
            .IsRequired();

        builder.Property(d => d.PacienteId)
            .HasColumnName("paciente_id")
            .IsRequired();

        builder.Property(d => d.Patalogia)
            .HasColumnName("patalogia")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(d => d.NumeroTerapias)
            .HasColumnName("numero_terapias")
            .IsRequired();

        builder.Property(d => d.FechaAlta)
            .HasColumnName("fecha_alta")
            .IsRequired();

        builder.Property(d => d.Sesion)
            .HasColumnName("sesion")
            .HasColumnType("json")
            .IsRequired();
    }
}
