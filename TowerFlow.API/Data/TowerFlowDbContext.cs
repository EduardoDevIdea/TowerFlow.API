using Microsoft.EntityFrameworkCore;
using TowerFlow.API.Models;
using TowerFlow.API.Services;

namespace TowerFlow.API.Data;

public class TowerFlowDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider; 

    public TowerFlowDbContext(DbContextOptions<TowerFlowDbContext> options, ITenantProvider tenantProvider)
        : base(options) 
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<Condominio> Condominios { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Pessoa> Pessoas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        //===== CONDOMINIO Configuração =====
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

        // CONDOMINIO SEED: Condomínio X e Y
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


        //===== USUARIO Configuração =====
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.IdUsuario);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Sobrenome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CpfCnpj).IsRequired().HasMaxLength(18);
            entity.HasIndex(e => e.CpfCnpj).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.SenhaHash).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Papel).IsRequired().HasMaxLength(20);
            entity.HasOne(e => e.Condominio)
                  .WithMany()
                  .HasForeignKey(e => e.IdCondominio)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // USUARIO SEED - 1 Usuario suporte, 2 Usuarios para cada condominio (1 administrador e 1 portaria).
        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { 
                IdUsuario = 1, 
                IdCondominio = null, 
                Nome = "Suporte", 
                Sobrenome = "X", 
                CpfCnpj = "00.000.000/0001-00", 
                Email = "suporte@x.com", 
                SenhaHash = "$2a$11$0AKVpkUDPzZpYDKjS0PACuV6LVK6J2pgqPAff0q9zXqobB37QMu1e", 
                Ativo = true, 
                Papel = "suporte" 
            },
            new Usuario { 
                IdUsuario = 2, 
                IdCondominio = 1, 
                Nome = "Admin", 
                Sobrenome = "X", 
                CpfCnpj = "11.111.111/0001-11", 
                Email = "administrador@x.com", 
                SenhaHash = "$2a$11$SJVuTrsZDn1X6a0iN8uOYet/j1R5RUDJ6t1Kd1X0Ev7U9h3seLa7W", 
                Ativo = true, 
                Papel = "administrador" 
            },
            new Usuario { 
                IdUsuario = 3, 
                IdCondominio = 1, 
                Nome = "Portaria", 
                Sobrenome = "X", 
                CpfCnpj = "22.222.222/0001-22", 
                Email = "portaria@x.com", 
                SenhaHash = "$2a$11$9HsZDP9IMz4J49z8eXQIEu0Ll0g1y1eBiFiLovZY5P78/3ufWqSQy", 
                Ativo = true, 
                Papel = "portaria" 
            },
            new Usuario { 
                IdUsuario = 4, 
                IdCondominio = 2, 
                Nome = "Admin", 
                Sobrenome = "Y", 
                CpfCnpj = "33.333.333/0001-33", 
                Email = "administrador@y.com", 
                SenhaHash = "$2a$11$SJVuTrsZDn1X6a0iN8uOYet/j1R5RUDJ6t1Kd1X0Ev7U9h3seLa7W", 
                Ativo = true, 
                Papel = "administrador" 
            },
            new Usuario { 
                IdUsuario = 5, 
                IdCondominio = 2, 
                Nome = "Portaria", 
                Sobrenome = "Y", 
                CpfCnpj = "44.444.444/0001-44", 
                Email = "portaria@y.com", 
                SenhaHash = "$2a$11$9HsZDP9IMz4J49z8eXQIEu0Ll0g1y1eBiFiLovZY5P78/3ufWqSQy", 
                Ativo = true, 
                Papel = "portaria" 
            }
        );


        //===== PESSOA Configuração =====

        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.ToTable("Pessoas");
            entity.HasKey(e => e.IdPessoa);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Sobrenome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CpfCnpj).IsRequired().HasMaxLength(18);
            entity.HasIndex(e => new { e.IdCondominio, e.CpfCnpj }).IsUnique();//somente quando IdCondominio e CpfCnpj forem simultaneamente iguais é que há conflito. Assim, o mesmo CpfCnpj pode existir no condomínio X e no condomínio Y, mas não pode se repetir dentro do mesmo condomínio.
            entity.Property(e => e.Telefone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.HasIndex(e => new { e.IdCondominio, e.Email }).IsUnique();
            entity.HasOne(e => e.Condominio)
                  .WithMany()
                  .HasForeignKey(e => e.IdCondominio)
                  .OnDelete(DeleteBehavior.Restrict);

            // Filtro global: só retorna pessoas do condomínio do usuário logado
            // Para suporte (CurrentCondominioId == null), nenhuma pessoa é retornada
            entity.HasQueryFilter(p =>
                _tenantProvider.CurrentCondominioId != null &&
                p.IdCondominio == _tenantProvider.CurrentCondominioId);


            // PESSOA SEED
            modelBuilder.Entity<Pessoa>().HasData(GerarSeedPessoas());

        });

    }

    // Método auxiliar para gerar seed de pessoas
    private static List<Pessoa> GerarSeedPessoas()
    {
        var pessoas = new List<Pessoa>();
        var id = 1;
        var random = new Random(42); // seed fixa para reprodutibilidade

        // Distribuição dos 80 por condomínio:
        // 20 apenas morador, 15 apenas proprietário, 10 apenas síndico,
        // 15 morador+proprietário, 10 morador+síndico, 5 síndico+proprietário, 5 os três
        var combinacoes = new (bool morador, bool sindico, bool proprietario)[]
        {
        (true, false, false),   // 20
        (false, false, true),   // 15
        (false, true, false),   // 10
        (true, false, true),    // 15
        (true, true, false),    // 10
        (false, true, true),    // 5
        (true, true, true)      // 5
        };
        var quantidades = new[] { 20, 15, 10, 15, 10, 5, 5 };

        var nomes = new[] { "Ana", "Bruno", "Carla", "Daniel", "Eduarda", "Felipe", "Gabriela", "Henrique", "Isabela", "João" };
        var sobrenomes = new[] { "Silva", "Santos", "Oliveira", "Souza", "Lima", "Pereira", "Costa", "Ferreira", "Rodrigues", "Almeida" };

        for (var c = 0; c < 2; c++)
        {
            var idCondominio = c + 1; // 1 = X, 2 = Y
            var prefixo = c == 0 ? "X" : "Y";

            for (var i = 0; i < combinacoes.Length; i++)
            {
                for (var j = 0; j < quantidades[i]; j++)
                {
                    var nome = nomes[random.Next(nomes.Length)];
                    var sobrenome = sobrenomes[random.Next(sobrenomes.Length)];

                    pessoas.Add(new Pessoa
                    {
                        IdPessoa = id++,
                        IdCondominio = idCondominio,
                        Nome = nome,
                        Sobrenome = sobrenome,
                        CpfCnpj = $"{id:D3}.{random.Next(100, 999)}.{random.Next(100, 999)}-{random.Next(10, 99)}",
                        Telefone = $"(11) 9{random.Next(1000, 9999)}-{random.Next(1000, 9999)}",
                        Email = $"{nome.ToLower()}.{sobrenome.ToLower()}.{prefixo}{id}@email.com",
                        Morador = combinacoes[i].morador,
                        Sindico = combinacoes[i].sindico,
                        Proprietario = combinacoes[i].proprietario
                    });
                }
            }
        }

        return pessoas;
    }
}