using Microsoft.EntityFrameworkCore;
using BanhoTosaRepository.Mapping;
using System;
using System.Collections.Generic;
using System.Text;
using BanhoTosaDomain.Classes;
//classe responsavel por conectar os dados eo banco de dados

namespace BanhoTosaRepository.Context
{
    public class MyDBContext : DbContext //ao herdar DbContext a classe pode usar os recursos do EntityFramework (alterações com o banco)
    {
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Dono> Donos { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<DescontoServico> DescontosServicos { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dono>(new DonoMap().Configure);
            modelBuilder.Entity<Pet>(new PetMap().Configure);
            modelBuilder.Entity<Agendamento>(new AgendamentoMap().Configure);
            modelBuilder.Entity<Servico>(new ServicoMap().Configure);
            modelBuilder.Entity<Pagamento>(new PagamentoMap().Configure);
            modelBuilder.Entity<DescontoServico>(new DescontoServicoMap().Configure);
        }
    }
}
