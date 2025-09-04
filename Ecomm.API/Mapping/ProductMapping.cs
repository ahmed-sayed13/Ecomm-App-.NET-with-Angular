using AutoMapper;
using Ecomm.Core.DTO;
using Ecomm.Core.Entites.Product;
using Ecomm.Infrasttucture.Data.Config;

namespace Ecomm.API.Mapping
{
    public class ProductMapping:Profile
    {
        public ProductMapping()
        {
            CreateMap <Product,ProductDTO>().ForMember(x=>x.CategroyName,opt=>opt.MapFrom(src=>src.Category.Name)).ReverseMap();
            CreateMap<Photo, PhotoDTO>().ReverseMap();
            CreateMap<AddProductDTO, Product>().ForMember(x => x.Photos, opt => opt.Ignore()).ReverseMap();
            CreateMap<UpdateCategoryDTO, Product>().ForMember(x => x.Photos, opt => opt.Ignore()).ReverseMap();
        }
    }
}
