using ApiLojaParceiros.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Mapeamentos;

public class ClienteMapeamento : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.CPF)
            .IsRequired()
            .HasMaxLength(11);

        builder.Property(c => c.Telefone)
            .HasMaxLength(20);

        builder.Property(c => c.DataCadastro)
            .IsRequired();

        builder.Property(c => c.Ativo)
            .IsRequired();

        builder.HasIndex(c => c.Email);
        builder.HasIndex(c => c.CPF);
    }
}