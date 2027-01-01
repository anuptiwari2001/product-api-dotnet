using Mango.Web.Models;
using Mango.Web.Services.iServices;

namespace Mango.Web.Services
{
    public class CartService : BaseService, ICartService
    {
        public CartService(IHttpClientFactory httpClient) : base(httpClient)
        {
        }

        public async Task<T> GetCartByUserIdAsync<T>(string userId, string? token = null) where T : ResponseDto, new()
        {
            return await SendAsync<T>(new ApiRequest()
            {
                ApiType = SD.ApiType.GET,
                Url = SD.ShoppingCartAPIBase + "/api/cart/GetCart/" + Uri.EscapeDataString(userId),
                AccessToken = token ?? string.Empty
            });
        }

        public async Task<T> AddToCartAsync<T>(CartDto cartDto, string? token = null) where T : ResponseDto, new()
        {
            return await SendAsync<T>(new ApiRequest()
            {
                ApiType = SD.ApiType.POST,
                Data = cartDto,
                Url = SD.ShoppingCartAPIBase + "/api/cart/AddCart",
                AccessToken = token ?? string.Empty
            });
        }

        public async Task<T> UpdateCartAsync<T>(CartDto cartDto, string? token = null) where T : ResponseDto, new()
        {
            return await SendAsync<T>(new ApiRequest()
            {
                ApiType = SD.ApiType.POST,
                Data = cartDto,
                Url = SD.ShoppingCartAPIBase + "/api/cart/UpdateCart",
                AccessToken = token ?? string.Empty
            });
        }

        public async Task<T> RemoveFromCartAsync<T>(int cartId, string? token = null) where T : ResponseDto, new()
        {
            return await SendAsync<T>(new ApiRequest()
            {
                ApiType = SD.ApiType.DELETE,
                Url = SD.ShoppingCartAPIBase + "/api/cart/RemoveCart/" + cartId,
                AccessToken = token ?? string.Empty
            });
        }
    }
}
