using AutoMapper;
using OMSApp.BLL.Dtos;
using OMSApp.DAL.Entities;

namespace OMSApp.BLL.Mapper
{
    public class CustomProfile:Profile
    {
            public CustomProfile()
            {
            // CreateMap<Source, Destination>();
            // Example:
             CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Customer, CustomerDto>().ReverseMap();
        }
    }
}
