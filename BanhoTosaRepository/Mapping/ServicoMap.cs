
using BanhoTosaDomain.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BanhoTosaRepository.Mapping
{
    public class ServicoMap : IEntityTypeConfiguration<Servico>
    {
        public void Configure(EntityTypeBuilder<Servico> builder)
        {
            builder.ToTable("Servicos");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Tarefa)
                .IsRequired();

            builder.Property(s => s.Valor)
                .IsRequired();

            builder.HasMany(s => s.Agendamentos)
                .WithOne(a => a.Servico)
                .HasForeignKey("ServicoId")
                .IsRequired();
        }
    }
}
