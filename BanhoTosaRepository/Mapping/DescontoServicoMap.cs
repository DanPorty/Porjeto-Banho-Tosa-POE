
using BanhoTosaDomain.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BanhoTosaRepository.Mapping
{
    public class DescontoServicoMap : IEntityTypeConfiguration<DescontoServico>
    {
        public void Configure(EntityTypeBuilder<DescontoServico> builder)
        {
            builder.ToTable("DescontosServicos");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Porcentagem)
                .IsRequired();

            builder.Property(d => d.Tipo)
                .IsRequired();
        }
    }
}
