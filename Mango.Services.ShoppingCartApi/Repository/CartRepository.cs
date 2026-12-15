using Mango.Services.ShppingCartApi.DbContexts;
using Mango.Services.ShoppingCartApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.ShoppingCartApi.Repository
{
    public class CartRepository(ApplicationDbContext db) : ICartRepository
    {
        private readonly ApplicationDbContext _db = db;

        public async Task<CartDto> GetCartByUserId(string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var cartHeader = await _db.CartHeaders
                .AsNoTracking()
                .Include(header => header.CartDetails)
                    .ThenInclude(details => details.Product)
                .FirstOrDefaultAsync(header => header.UserId == userId);

            if (cartHeader is null)
            {
                throw new KeyNotFoundException($"No cart was found for user '{userId}'.");
            }

            return new CartDto
            {
                CartHeader = cartHeader,
                CartDetails = cartHeader.CartDetails
            };
        }

        public async Task<CartDto> CreateUpdateCart(CartDto cartDto)
        {
            ArgumentNullException.ThrowIfNull(cartDto);
            ArgumentException.ThrowIfNullOrWhiteSpace(cartDto.CartHeader.UserId);

            var requestedDetails = cartDto.CartDetails.ToList();
            if (requestedDetails.Count == 0)
            {
                throw new ArgumentException("At least one product is required to create or update a cart.", nameof(cartDto));
            }

            if (requestedDetails.Any(details => details.ProductId <= 0 || details.Count <= 0))
            {
                throw new ArgumentException("Each cart item must have a valid product ID and a positive quantity.", nameof(cartDto));
            }

            var userId = cartDto.CartHeader.UserId;
            var cartHeader = await _db.CartHeaders
                .Include(header => header.CartDetails)
                    .ThenInclude(details => details.Product)
                .FirstOrDefaultAsync(header => header.UserId == userId);

            if (cartHeader is null)
            {
                cartHeader = new CartHeaderDto
                {
                    UserId = userId,
                    CouponCode = cartDto.CartHeader.CouponCode,
                    Discount = cartDto.CartHeader.Discount
                };
                _db.CartHeaders.Add(cartHeader);
            }
            else
            {
                cartHeader.CouponCode = cartDto.CartHeader.CouponCode;
                cartHeader.Discount = cartDto.CartHeader.Discount;
            }

            foreach (var requestedItem in requestedDetails)
            {
                var product = await _db.Products
                    .FirstOrDefaultAsync(item => item.ProductId == requestedItem.ProductId);

                if (product is null)
                {
                    throw new KeyNotFoundException($"Product with ID {requestedItem.ProductId} was not found in the shopping cart database.");
                }

                var existingItem = cartHeader.CartDetails
                    .FirstOrDefault(item => item.ProductId == requestedItem.ProductId);

                if (existingItem is null)
                {
                    cartHeader.CartDetails.Add(new CartDetailsDto
                    {
                        CartHeader = cartHeader,
                        ProductId = product.ProductId,
                        Product = product,
                        Count = requestedItem.Count
                    });
                }
                else
                {
                    existingItem.Count = checked(existingItem.Count + requestedItem.Count);
                }
            }

            cartHeader.CartTotal = cartHeader.CartDetails
                .Sum(item => Convert.ToDecimal(item.Product.Price) * item.Count);

            await _db.SaveChangesAsync();
            return await GetCartByUserId(userId);
        }

        public async Task<bool> RemoveFromCart(int cartDetailsId)
        {
            if (cartDetailsId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cartDetailsId), "Cart item ID must be positive.");
            }

            var cartItem = await _db.CartDetails
                .Include(details => details.CartHeader)
                    .ThenInclude(header => header.CartDetails)
                        .ThenInclude(details => details.Product)
                .FirstOrDefaultAsync(details => details.CartDetailsId == cartDetailsId);

            if (cartItem is null)
            {
                return false;
            }

            if (cartItem.Count > 1)
            {
                cartItem.Count--;
            }
            else
            {
                _db.CartDetails.Remove(cartItem);
                cartItem.CartHeader.CartDetails.Remove(cartItem);
            }

            cartItem.CartHeader.CartTotal = cartItem.CartHeader.CartDetails
                .Sum(details => Convert.ToDecimal(details.Product.Price) * details.Count);

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ClearCart(string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var cartHeader = await _db.CartHeaders
                .FirstOrDefaultAsync(header => header.UserId == userId);

            if (cartHeader is null)
            {
                return false;
            }

            _db.CartHeaders.Remove(cartHeader);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
