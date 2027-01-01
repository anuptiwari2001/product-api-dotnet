using System.Security.Claims;
using System.Text.Json;
using Mango.Web.Models;
using Mango.Web.Services.iServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Web.Controllers
{
    [Authorize]
    public class ShoppingCartController(ICartService cartService) : Controller
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private readonly ICartService _cartService = cartService;

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (userId is null)
            {
                return Challenge();
            }

            var response = await _cartService.GetCartByUserIdAsync<ResponseDto>(userId, await GetAccessTokenAsync());
            var cart = new CartDto
            {
                CartHeader = new CartHeaderDto { UserId = userId },
                CartDetails = []
            };

            if (response is { IsSuccess: true, Result: not null })
            {
                cart = JsonSerializer.Deserialize<CartDto>(response.Result.ToString()!, JsonOptions)
                    ?? throw new JsonException("The Shopping Cart API returned an empty cart response.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, GetResponseError(response, "Unable to load your shopping cart."));
            }

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int count)
        {
            if (productId <= 0 || count <= 0)
            {
                TempData["Error"] = "Select a valid product and quantity.";
                return RedirectToAction("ProductIndex", "Product");
            }

            var userId = GetUserId();
            if (userId is null)
            {
                return Challenge();
            }

            var cart = new CartDto
            {
                CartHeader = new CartHeaderDto { UserId = userId },
                CartDetails = [new CartDetailsDto { ProductId = productId, Count = count }]
            };
            var response = await _cartService.AddToCartAsync<ResponseDto>(cart, await GetAccessTokenAsync());

            if (response is { IsSuccess: true })
            {
                TempData["Success"] = "Product added to your cart.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = GetResponseError(response, "Unable to add this product to your cart.");
            return RedirectToAction("Details", "Product", new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int cartDetailsId)
        {
            if (cartDetailsId <= 0)
            {
                TempData["Error"] = "A valid cart item is required.";
                return RedirectToAction(nameof(Index));
            }

            var response = await _cartService.RemoveFromCartAsync<ResponseDto>(cartDetailsId, await GetAccessTokenAsync());
            if (response is { IsSuccess: true })
            {
                TempData["Success"] = "One item removed from your cart.";
            }
            else
            {
                TempData["Error"] = GetResponseError(response, "Unable to remove the item from your cart.");
            }

            return RedirectToAction(nameof(Index));
        }

        private string? GetUserId() =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        private async Task<string> GetAccessTokenAsync()
        {
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException(
                    "The signed-in session has no Shopping Cart API access token. Sign out and sign in again.");
            }

            return accessToken;
        }

        private static string GetResponseError(ResponseDto? response, string fallbackMessage)
        {
            var errorMessage = response?.ErrorMessages?
                .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message));
            if (!string.IsNullOrWhiteSpace(errorMessage))
            {
                return errorMessage;
            }

            return !string.IsNullOrWhiteSpace(response?.DisplayMessage)
                ? response.DisplayMessage
                : fallbackMessage;
        }
    }
}
