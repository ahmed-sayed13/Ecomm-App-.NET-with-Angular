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
    public class CategoryConfigurtion : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(e => e.Name).IsRequired().HasMaxLength(30);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.HasData(
                new Category { Id = 1, Name = "Books", Description = "Printed and digital books" });

        }    
    }
}
