using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Core.DTO
{
    public record CategoryDTO
    (string name , string Decription);
    public record UpdateCategoryDTO
    (int id , string name, string Decription);
}
