using Medgrupo.Contacts.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Medgrupo.Contacts.Infrastructure.Data;

public class ContextoBancoDados : DbContext
{
    public ContextoBancoDados(DbContextOptions<ContextoBancoDados> options) : base(options)
    {
    }

    public DbSet<Contato> Contatos => Set<Contato>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contato>(entity =>
        {
            entity.ToTable("Contatos");

            entity.HasKey(contato => contato.Id);

            entity.Property(contato => contato.Nome)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(contato => contato.DataNascimento)
                .IsRequired();

            entity.Property(contato => contato.Sexo)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(contato => contato.Ativo)
                .IsRequired();

            entity.Property(contato => contato.CriadoEm)
                .IsRequired();

            entity.Property(contato => contato.AtualizadoEm);

            entity.Ignore(contato => contato.Idade);
        });
    }
}
