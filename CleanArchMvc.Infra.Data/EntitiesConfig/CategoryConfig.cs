using CleanArchMvc.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Infra.Data.EntitiesConfig
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(n => n.Name).HasMaxLength(50).IsRequired();

            builder.HasData(
                new Category(1, "Casa"),
                new Category(2, "Eletrônicos"),
                new Category(3, "Autos")
            );
        }
    }
}
