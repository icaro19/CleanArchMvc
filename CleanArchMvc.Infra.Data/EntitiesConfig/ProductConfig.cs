using CleanArchMvc.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Infra.Data.EntitiesConfig
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(n => n.Name).IsRequired().HasMaxLength(50);
            builder.Property(n => n.Description).IsRequired().HasMaxLength(50);
            builder.Property(n => n.Price).HasPrecision(10,2);
            builder.HasOne(k => k.Category).WithMany(k => k.Products).HasForeignKey(k => k.CategoryId);
        }
    }
}
