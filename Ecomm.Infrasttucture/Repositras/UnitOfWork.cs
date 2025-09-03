using Ecomm.Core.Interfaces;
using Ecomm.Infrasttucture.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Infrasttucture.Repositras
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public ICategroyRepositray CategroyRepositray { get; }

        public IProductRepositray ProductRepositray { get; }

        public IPhotoRepositray PhotoRepositray { get; }
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            CategroyRepositray = new CategroyRepositray(_context);
            ProductRepositray = new ProductRepositray(_context);
            PhotoRepositray = new PhotoRepositray(_context);
        }
    }
}
