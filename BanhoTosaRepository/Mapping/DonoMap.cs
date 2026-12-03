
using BanhoTosaDomain.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BanhoTosaRepository.Mapping
{
    public class DonoMap : IEntityTypeConfiguration<Dono>
    {
        public void Configure(EntityTypeBuilder<Dono> builder)
        {
            builder.ToTable("Donos");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(d => d.CPF)
                .HasMaxLength(11)
                .IsRequired();

            builder.HasIndex(d => d.CPF)
                .IsUnique();

            builder.Property(d => d.Telefone)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(d => d.QntServicos)
                .IsRequired();
        }
    }
}
