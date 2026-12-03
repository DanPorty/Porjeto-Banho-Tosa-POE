
using BanhoTosaDomain.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BanhoTosaRepository.Mapping
{
    public class PetMap : IEntityTypeConfiguration<Pet>
    {
        public void Configure(EntityTypeBuilder<Pet> builder)
        {
            builder.ToTable("Pets");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Especie)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(p => p.Porte)
                .IsRequired();

            builder.HasOne(p => p.Dono)
                .WithMany(d => d.Pets)
                .HasForeignKey("DonoId")
                .IsRequired();
        }
    }
}
