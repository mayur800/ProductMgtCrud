using AutoMapper;
using ProductMgtCrud.Dto;
using ProductMgtCrud.Entity;

namespace ProductMgtCrud
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductReadDto>();
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();

        }
    }
}
