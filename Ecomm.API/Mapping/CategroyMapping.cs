using AutoMapper;
using Ecomm.Core.DTO;
using Ecomm.Core.Entites.Product;
namespace Ecomm.API.Mapping
{
    public class CategroyMapping : Profile
    {
        public CategroyMapping()
        {
            CreateMap<Category,CategoryDTO>().ReverseMap();
            CreateMap<Category, UpdateCategoryDTO>().ReverseMap();
        }
    }
}
