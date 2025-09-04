using Ecomm.Core.DTO;
using Ecomm.Core.Entites.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Core.Interfaces
{
    public interface IProductRepositray : IGenericRepositray<Product>
    {
        Task<bool> AddAsync(AddProductDTO productDTO);
        Task<bool> UpdateAsync(UpdateProductDTO updateProductDTO);
    }
}
