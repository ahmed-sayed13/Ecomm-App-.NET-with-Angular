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
    public class CategroyRepositray : GenericRepositray<Category>, ICategroyRepositray
    {
        public CategroyRepositray(ApplicationDbContext context) : base(context)
        {
        }
    }
}
