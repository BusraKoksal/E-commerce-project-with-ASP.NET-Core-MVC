using AutoMapper;
using Entities.Dtos;
using Entities.Models;

namespace StoreApp.Infastructe.Mapper
{
    public class MappingProile: Profile
    {
        public MappingProile()
        {
            CreateMap<ProductDtoForInsertion, Product>(); //dto->entity
            CreateMap<ProductDtoForUpdate, Product>().ReverseMap();
        }
    }
}