using Microsoft.EntityFrameworkCore;
using TowerFlow.API.Models;

namespace TowerFlow.API.Data;

public class TowerFlowDbContext : DbContext
{
    public TowerFlowDbContext(DbContextOptions<TowerFlowDbContext> options)
        : base(options) { }

    public DbSet<Condominio> Condominios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Condominio>(entity =>
        {
            entity.ToTable("Condominios");
            entity.HasKey(e => e.IdCondominio);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Cnpj).IsRequired().HasMaxLength(18);
            entity.HasIndex(e => e.Cnpj).IsUnique();
            entity.Property(e => e.TelefoneAdm).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TelefonePortaria).HasMaxLength(20);
            entity.Property(e => e.Cep).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Logradouro).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Numero).HasMaxLength(20);
            entity.Property(e => e.Complemento).HasMaxLength(100);
            entity.Property(e => e.Bairro).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Cidade).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Estado).IsRequired().HasMaxLength(2);
            entity.Property(e => e.Assinatura).HasMaxLength(50);
            entity.Property(e => e.DataHoraCadastro).IsRequired();
        });

        // Seed: Condomínio X e Y
        modelBuilder.Entity<Condominio>().HasData(
            new Condominio
            {
                IdCondominio = 1,
                Nome = "Condomínio X",
                Cnpj = "11.111.111/0001-11",
                TelefoneAdm = "(11) 1111-1111",
                TelefonePortaria = "(11) 1111-1112",
                Ativo = true,
                Cep = "01001-000",
                Logradouro = "Rua A",
                Numero = "100",
                Bairro = "Centro",
                Cidade = "São Paulo",
                Estado = "SP",
                DataHoraCadastro = new DateTime(2026, 1, 1, 0, 0, 0)
            },
            new Condominio
            {
                IdCondominio = 2,
                Nome = "Condomínio Y",
                Cnpj = "22.222.222/0001-22",
                TelefoneAdm = "(21) 2222-2222",
                TelefonePortaria = "(21) 2222-2223",
                Ativo = true,
                Cep = "20040-000",
                Logradouro = "Rua B",
                Numero = "200",
                Bairro = "Copacabana",
                Cidade = "Rio de Janeiro",
                Estado = "RJ",
                DataHoraCadastro = new DateTime(2026, 1, 1, 0, 0, 0)
            }
        );
    }
}