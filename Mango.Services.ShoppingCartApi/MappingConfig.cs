using AutoMapper;
using Mango.Services.ShoppingCartApi.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.ShppingCartApi
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Cart, Product>().ReverseMap();
                config.CreateMap<CartHeader, CartHeaderDto>().ReverseMap();
                config.CreateMap<CartDetails, CartDetailsDto>().ReverseMap();
                config.CreateMap<Cart, CartDto>().ReverseMap();
            }, NullLoggerFactory.Instance);
            return mappingConfig;
        }
    }
}
