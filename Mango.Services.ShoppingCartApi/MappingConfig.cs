using AutoMapper;
using Mango.Services.ShoppingCartApi.Models;
using CartDetailsEntity = Mango.Services.ShoppingCartApi.Models.CartDetailsDto;
using CartDetailsTransfer = Mango.Services.ShoppingCartApi.Models.Dto.CartDetailsDto;
using CartHeaderEntity = Mango.Services.ShoppingCartApi.Models.CartHeaderDto;
using CartHeaderTransfer = Mango.Services.ShoppingCartApi.Models.Dto.CartHeaderDto;
using CartTransfer = Mango.Services.ShoppingCartApi.Models.Dto.CartDto;
using ProductTransfer = Mango.Services.ShoppingCartApi.Models.Dto.ProductDto;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.ShppingCartApi
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Cart, ProductTransfer>().ReverseMap();
                config.CreateMap<CartHeaderEntity, CartHeaderTransfer>().ReverseMap();
                config.CreateMap<CartDetailsEntity, CartDetailsTransfer>().ReverseMap();
                config.CreateMap<Mango.Services.ShoppingCartApi.Models.CartDto, CartTransfer>().ReverseMap();
            }, NullLoggerFactory.Instance);
            return mappingConfig;
        }
    }
}
