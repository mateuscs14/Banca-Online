using Banca_online.Models;
using Microsoft.EntityFrameworkCore;

namespace Banca_online.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas => Set<Pessoa>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Professor> Professores => Set<Professor>();
        public DbSet<Responsavel> Responsaveis => Set<Responsavel>();
        public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
        public DbSet<RegistroAcesso> RegistrosAcesso => Set<RegistroAcesso>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pessoa>(entity =>
            {
                entity.ToTable("Pessoas");
                entity.HasKey(p => p.Id);
            });

            modelBuilder.Entity<Professor>(entity =>
            {
                entity.ToTable("Professores");
                entity.HasBaseType<Pessoa>();
                entity.Property(p => p.ValorBaseAula).HasPrecision(10, 2);
                entity.Property(p => p.AcrescimoPorMateria).HasPrecision(10, 2);
            });

            modelBuilder.Entity<Responsavel>(entity =>
            {
                entity.ToTable("Responsaveis");
                entity.HasBaseType<Pessoa>();
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Perfil).HasConversion<string>();
            });

            modelBuilder.Entity<Agendamento>(entity =>
            {
                entity.ToTable("Agendamentos");
                entity.Property(a => a.Modalidade).HasConversion<string>();
                entity.Property(a => a.Estado).HasConversion<string>();
                entity.Property(a => a.ValorBruto).HasPrecision(10, 2);
                entity.Property(a => a.TaxaPlataforma).HasPrecision(10, 2);
                entity.Property(a => a.ValorLiquidoProfessor).HasPrecision(10, 2);
            });

            modelBuilder.Entity<RegistroAcesso>(entity =>
            {
                entity.ToTable("RegistrosAcesso");
            });
        }
    }
}
