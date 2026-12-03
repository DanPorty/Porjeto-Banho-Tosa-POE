
using BanhoTosaDomain.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BanhoTosaRepository.Mapping
{
    public class AgendamentoMap : IEntityTypeConfiguration<Agendamento>
    {
        public void Configure(EntityTypeBuilder<Agendamento> builder)
        {
            builder.ToTable("Agendamentos");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Data)
                .IsRequired();

            builder.Property(a => a.Status)
                .IsRequired();

            builder.HasOne(a => a.Pet)
                .WithMany(p => p.Agendamentos)
                .HasForeignKey("PetId")
                .IsRequired();

            builder.HasOne(a => a.Servico)
                .WithMany(s => s.Agendamentos)
                .HasForeignKey("ServicoId")
                .IsRequired();

            builder.HasOne(a => a.DescontoServico)
                .WithMany(d => d.Agendamentos)
                .HasForeignKey("DescontoServicoId")
                .IsRequired(false);

            builder.HasOne(a => a.Pagamento)
                .WithOne(p => p.Agendamento)
                .HasForeignKey<Pagamento>("AgendamentoId")
                .IsRequired();
        }
    }
}
