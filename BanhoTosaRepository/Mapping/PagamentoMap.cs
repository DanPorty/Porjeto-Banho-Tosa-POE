
using BanhoTosaDomain.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BanhoTosaRepository.Mapping
{
    public class PagamentoMap : IEntityTypeConfiguration<Pagamento>
    {
        public void Configure(EntityTypeBuilder<Pagamento> builder)
        {
            builder.ToTable("Pagamentos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.ValorTotal)
                .IsRequired();

            builder.Property(p => p.MetodoPag)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(p => p.FoiPago)
                .IsRequired();
        }
    }
}
