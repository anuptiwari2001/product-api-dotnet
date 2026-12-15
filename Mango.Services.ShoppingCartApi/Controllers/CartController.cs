using Mango.Services.ShoppingCartApi.Models;
using Mango.Services.ShoppingCartApi.Models.Dto;
using Mango.Services.ShoppingCartApi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Services.ShoppingCartApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController(ICartRepository cartRepository) : ControllerBase
    {
        private readonly ICartRepository _cartRepository = cartRepository;

        [HttpGet("GetCart/{userId}")]
        [Authorize]
        public async Task<ResponseDto> GetCart(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "User ID is required.",
                        Result = null!,
                        ErrorMessages = new List<string> { "User ID cannot be null or empty." }
                    };
                }

                var cart = await _cartRepository.GetCartByUserId(userId);
                return new ResponseDto
                {
                    IsSuccess = true,
                    Result = cart
                };
            }
            catch (KeyNotFoundException ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = ex.Message,
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = "An error occurred while retrieving the cart.",
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
        }

        [HttpPost("AddCart")]
        [Authorize]
        public async Task<ResponseDto> AddCart([FromBody] Models.CartDto cartDto)
        {
            try
            {
                if (cartDto == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Cart data is required.",
                        Result = null!,
                        ErrorMessages = new List<string> { "Cart cannot be null." }
                    };
                }

                var cart = await _cartRepository.CreateUpdateCart(cartDto);
                return new ResponseDto
                {
                    IsSuccess = true,
                    Result = cart,
                    DisplayMessage = "Cart updated successfully."
                };
            }
            catch (ArgumentException ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = ex.Message,
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
            catch (KeyNotFoundException ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = ex.Message,
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = "An error occurred while updating the cart.",
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
        }

        [HttpPost("UpdateCart")]
        [Authorize]
        public async Task<ResponseDto> UpdateCart([FromBody] Models.CartDto cartDto)
        {
            try
            {
                if (cartDto == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Cart data is required.",
                        Result = null!,
                        ErrorMessages = new List<string> { "Cart cannot be null." }
                    };
                }

                var cart = await _cartRepository.CreateUpdateCart(cartDto);
                return new ResponseDto
                {
                    IsSuccess = true,
                    Result = cart,
                    DisplayMessage = "Cart updated successfully."
                };
            }
            catch (ArgumentException ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = ex.Message,
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
            catch (KeyNotFoundException ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = ex.Message,
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = "An error occurred while updating the cart.",
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
        }

        [HttpDelete("RemoveCart/{cartDetailsId}")]
        [Authorize]
        public async Task<ResponseDto> RemoveCart(int cartDetailsId)
        {
            try
            {
                if (cartDetailsId <= 0)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Invalid cart item ID.",
                        Result = null!,
                        ErrorMessages = new List<string> { "Cart item ID must be a positive integer." }
                    };
                }

                var removed = await _cartRepository.RemoveFromCart(cartDetailsId);
                if (!removed)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Cart item not found.",
                        Result = null!,
                        ErrorMessages = new List<string> { $"No cart item found with ID {cartDetailsId}." }
                    };
                }

                return new ResponseDto
                {
                    IsSuccess = true,
                    Result = true,
                    DisplayMessage = "Item removed from cart successfully."
                };
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = ex.Message,
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = "An error occurred while removing the item from cart.",
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
        }

        [HttpDelete("ClearCart/{userId}")]
        [Authorize]
        public async Task<ResponseDto> ClearCart(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "User ID is required.",
                        Result = null!,
                        ErrorMessages = new List<string> { "User ID cannot be null or empty." }
                    };
                }

                var cleared = await _cartRepository.ClearCart(userId);
                if (!cleared)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        DisplayMessage = "Cart not found for this user.",
                        Result = null!,
                        ErrorMessages = new List<string> { $"No cart found for user {userId}." }
                    };
                }

                return new ResponseDto
                {
                    IsSuccess = true,
                    Result = true,
                    DisplayMessage = "Cart cleared successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    DisplayMessage = "An error occurred while clearing the cart.",
                    Result = null!,
                    ErrorMessages = new List<string> { ex.Message }
                };
            }
        }
    }
}
