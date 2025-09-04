using Ecomm.Core.Entites.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Infrasttucture.Data.Config
{
    public class ProductConfigrtion : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(e => e.Name).IsRequired().HasMaxLength(30);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.NewPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.HasData(new Product { Id = 1, Name = "book1", Description = "New book1", NewPrice = 12, categoryId = 1 });
        
        }
    }
}
