using Ecomm.Core.Entites.Product;
using Ecomm.Core.Interfaces;
using Ecomm.Infrasttucture.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Infrasttucture.Repositras
{
    public class ProductRepositray : GenericRepositray<Product>, IProductRepositray
    {
        public ProductRepositray(ApplicationDbContext context) : base(context)
        {
        }
    }
}
