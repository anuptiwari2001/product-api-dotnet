using System.Security.Claims;
using System.Text.Json;
using System.Net.Http.Json;
using Mango.Services.ShoppingCartApi.Models.Dto;
using Mango.Services.ShoppingCartApi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CartRequestDto = Mango.Services.ShoppingCartApi.Models.Dto.CartDto;

namespace Mango.Services.ShoppingCartApi.Controllers
{
    [ApiController]
    [Authorize(Policy = "ApiScope")]
    [Route("api/[controller]")]
    public class CartController(ICartRepository cartRepository, IHttpClientFactory httpClientFactory) : ControllerBase
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private readonly ICartRepository _cartRepository = cartRepository;
        private readonly HttpClient _productApiClient = httpClientFactory.CreateClient("ProductAPI");

        [HttpGet("GetCart/{userId}")]
        public async Task<ActionResult<ResponseDto>> GetCart(string userId)
        {
            var authenticatedUserId = GetAuthenticatedUserId();
            if (authenticatedUserId is null)
            {
                return Unauthorized();
            }

            if (!string.Equals(userId, authenticatedUserId, StringComparison.Ordinal))
            {
                return Forbid();
            }

            var cart = await _cartRepository.GetCartByUserId(authenticatedUserId);
            return Ok(Success(cart));
        }

        [HttpPost("AddCart")]
        public async Task<ActionResult<ResponseDto>> AddCart([FromBody] CartRequestDto? cartDto)
        {
            var authenticatedUserId = GetAuthenticatedUserId();
            if (authenticatedUserId is null)
            {
                return Unauthorized();
            }

            if (cartDto is null || cartDto.CartHeader is null || cartDto.CartDetails is null)
            {
                return BadRequest(Failure("Cart data is required."));
            }

            var requestedDetails = cartDto.CartDetails.ToList();
            if (requestedDetails.Count == 0)
            {
                return BadRequest(Failure("At least one product is required to add to the cart."));
            }

            foreach (var item in requestedDetails)
            {
                if (item.ProductId <= 0 || item.Count <= 0)
                {
                    return BadRequest(Failure("Each cart item must have a valid product ID and a positive quantity."));
                }

                using var request = new HttpRequestMessage(HttpMethod.Get, $"api/products/{item.ProductId}");
                var authorizationHeader = Request.Headers.Authorization.ToString();
                if (!string.IsNullOrWhiteSpace(authorizationHeader))
                {
                    request.Headers.TryAddWithoutValidation("Authorization", authorizationHeader);
                }

                using var productResponse = await _productApiClient.SendAsync(request, HttpContext.RequestAborted);
                if (productResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(Failure($"Product with ID {item.ProductId} was not found."));
                }

                if (!productResponse.IsSuccessStatusCode)
                {
                    return StatusCode(StatusCodes.Status502BadGateway, Failure("The Product API could not provide product details."));
                }

                var productEnvelope = await productResponse.Content.ReadFromJsonAsync<ResponseDto>(JsonOptions, HttpContext.RequestAborted);
                if (productEnvelope is not { IsSuccess: true, Result: JsonElement productElement })
                {
                    return StatusCode(StatusCodes.Status502BadGateway, Failure("The Product API returned an invalid product response."));
                }

                item.Product = productElement.Deserialize<ProductDto>(JsonOptions);
                if (item.Product is null || item.Product.ProductId != item.ProductId)
                {
                    return StatusCode(StatusCodes.Status502BadGateway, Failure("The Product API returned mismatched product details."));
                }
            }

            cartDto.CartHeader.UserId = authenticatedUserId;
            var cart = await _cartRepository.CreateUpdateCart(cartDto);
            return Ok(Success(cart, "Cart updated successfully."));
        }

        [HttpPost("UpdateCart")]
        public Task<ActionResult<ResponseDto>> UpdateCart([FromBody] CartRequestDto? cartDto) => AddCart(cartDto);

        [HttpDelete("RemoveCart/{cartDetailsId:int}")]
        public async Task<ActionResult<ResponseDto>> RemoveCart(int cartDetailsId)
        {
            var authenticatedUserId = GetAuthenticatedUserId();
            if (authenticatedUserId is null)
            {
                return Unauthorized();
            }

            if (cartDetailsId <= 0)
            {
                return BadRequest(Failure("Cart item ID must be a positive integer."));
            }

            var removed = await _cartRepository.RemoveFromCart(authenticatedUserId, cartDetailsId);
            return removed
                ? Ok(Success(true, "Item removed from cart successfully."))
                : NotFound(Failure("Cart item was not found."));
        }

        [HttpDelete("ClearCart/{userId}")]
        public async Task<ActionResult<ResponseDto>> ClearCart(string userId)
        {
            var authenticatedUserId = GetAuthenticatedUserId();
            if (authenticatedUserId is null)
            {
                return Unauthorized();
            }

            if (!string.Equals(userId, authenticatedUserId, StringComparison.Ordinal))
            {
                return Forbid();
            }

            var cleared = await _cartRepository.ClearCart(authenticatedUserId);
            return cleared
                ? Ok(Success(true, "Cart cleared successfully."))
                : NotFound(Failure("Cart was not found."));
        }

        private string? GetAuthenticatedUserId() =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        private static ResponseDto Success(object result, string message = "") => new()
        {
            IsSuccess = true,
            Result = result,
            DisplayMessage = message
        };

        private static ResponseDto Failure(string message) => new()
        {
            IsSuccess = false,
            DisplayMessage = message,
            ErrorMessages = [message]
        };
    }
}
