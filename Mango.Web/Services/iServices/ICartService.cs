using Mango.Web.Models;

namespace Mango.Web.Services.iServices
{
    public interface ICartService : IBaseService
    {
        Task<T> GetCartByUserIdAsync<T>(string userId, string? token = null) where T : ResponseDto, new();
        Task<T> AddToCartAsync<T>(CartDto cartDto, string? token = null) where T : ResponseDto, new();
        Task<T> UpdateCartAsync<T>(CartDto cartDto, string? token = null) where T : ResponseDto, new();
        Task<T> RemoveFromCartAsync<T>(int cartId, string? token = null) where T : ResponseDto, new();
    }
}
