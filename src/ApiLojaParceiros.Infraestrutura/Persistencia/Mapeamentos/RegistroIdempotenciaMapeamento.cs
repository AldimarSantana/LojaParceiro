using ApiLojaParceiros.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Mapeamentos;

public class RegistroIdempotenciaMapeamento
    : IEntityTypeConfiguration<RegistroIdempotencia>
{
    public void Configure(EntityTypeBuilder<RegistroIdempotencia> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Operacao)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Chave)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(r => r.HashRequisicao)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(r => r.RespostaJson)
            .IsRequired();

        builder.Property(r => r.DataRegistro)
            .IsRequired();

        builder.HasIndex(r => new { r.Operacao, r.Chave })
            .IsUnique();
    }
}
