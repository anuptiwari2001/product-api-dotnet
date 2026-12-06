using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.ShppingCartApi
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                //config.CreateMap<ProductDto, Product>();
                //config.CreateMap<Product, ProductDto>();
            }, NullLoggerFactory.Instance);
            return mappingConfig;
        }
    }
}
