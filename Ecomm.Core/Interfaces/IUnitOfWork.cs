using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Core.Interfaces
{
    public interface IUnitOfWork
    {
        public ICategroyRepositray CategroyRepositray { get; }
        public IProductRepositray ProductRepositray { get; }
        public IPhotoRepositray PhotoRepositray { get; }
    }
}
