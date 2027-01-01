using Mango.Services.ShppingCartApi.DbContexts;
using Microsoft.EntityFrameworkCore;
using CartDto = Mango.Services.ShoppingCartApi.Models.Dto.CartDto;
using CartDetailsDto = Mango.Services.ShoppingCartApi.Models.Dto.CartDetailsDto;
using CartDetailsEntity = Mango.Services.ShoppingCartApi.Models.CartDetailsDto;
using ProductDto = Mango.Services.ShoppingCartApi.Models.Dto.ProductDto;
using CartHeaderEntity = Mango.Services.ShoppingCartApi.Models.CartHeaderDto;
using CartProductEntity = Mango.Services.ShoppingCartApi.Models.Cart;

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

            return MapCart(cartHeader ?? new CartHeaderEntity { UserId = userId });
        }

        public async Task<CartDto> CreateUpdateCart(CartDto cartDto)
        {
            ArgumentNullException.ThrowIfNull(cartDto);
            ArgumentNullException.ThrowIfNull(cartDto.CartHeader);
            ArgumentNullException.ThrowIfNull(cartDto.CartDetails);
            ArgumentException.ThrowIfNullOrWhiteSpace(cartDto.CartHeader.UserId);

            var requestedDetails = cartDto.CartDetails.ToList();
            if (requestedDetails.Count == 0)
            {
                throw new ArgumentException("At least one product is required to create or update a cart.", nameof(cartDto));
            }

            if (requestedDetails.Any(item => item.ProductId <= 0 || item.Count <= 0 || item.Product is null))
            {
                throw new ArgumentException("Each cart item must have a valid product, product ID, and positive quantity.", nameof(cartDto));
            }

            var userId = cartDto.CartHeader.UserId;
            var cartHeader = await _db.CartHeaders
                .Include(header => header.CartDetails)
                    .ThenInclude(details => details.Product)
                .FirstOrDefaultAsync(header => header.UserId == userId);

            if (cartHeader is null)
            {
                cartHeader = new CartHeaderEntity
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

            var identityInsertEnabled = false;
            var connectionOpened = false;
            try
            {
                foreach (var requestedGroup in requestedDetails.GroupBy(item => item.ProductId))
                {
                    var requestedItem = requestedGroup.First();
                    var requestedCount = requestedGroup.Aggregate(0, (total, item) => checked(total + item.Count));
                    var productDetails = requestedItem.Product!;
                    var product = await _db.Products
                        .FirstOrDefaultAsync(item => item.ProductId == requestedItem.ProductId);

                    if (product is null)
                    {
                        if (!identityInsertEnabled)
                        {
                            await _db.Database.OpenConnectionAsync();
                            connectionOpened = true;
                            await _db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Products] ON");
                            identityInsertEnabled = true;
                        }

                        product = new CartProductEntity
                        {
                            ProductId = requestedItem.ProductId,
                            Name = productDetails.Name,
                            Description = productDetails.Description,
                            CategoryName = productDetails.CategoryName,
                            Price = productDetails.Price,
                            ImageUrl = productDetails.ImageUrl
                        };
                        _db.Products.Add(product);
                    }

                    product.Name = productDetails.Name;
                    product.Description = productDetails.Description;
                    product.CategoryName = productDetails.CategoryName;
                    product.Price = productDetails.Price;
                    product.ImageUrl = productDetails.ImageUrl;

                    var existingItem = cartHeader.CartDetails
                        .FirstOrDefault(item => item.ProductId == requestedItem.ProductId);

                    if (existingItem is null)
                    {
                        cartHeader.CartDetails.Add(new CartDetailsEntity
                        {
                            CartHeader = cartHeader,
                            ProductId = product.ProductId,
                            Product = product,
                            Count = requestedCount
                        });
                    }
                    else
                    {
                        existingItem.Count = checked(existingItem.Count + requestedCount);
                        existingItem.Product = product;
                    }
                }

                cartHeader.CartTotal = cartHeader.CartDetails
                    .Sum(item => Convert.ToDecimal(item.Product.Price) * item.Count);

                await _db.SaveChangesAsync();
            }
            finally
            {
                try
                {
                    if (identityInsertEnabled)
                    {
                        await _db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Products] OFF");
                    }
                }
                finally
                {
                    if (connectionOpened)
                    {
                        await _db.Database.CloseConnectionAsync();
                    }
                }
            }

            return await GetCartByUserId(userId);
        }

        public async Task<bool> RemoveFromCart(string userId, int cartDetailsId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);
            if (cartDetailsId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cartDetailsId), "Cart item ID must be positive.");
            }

            var cartItem = await _db.CartDetails
                .Include(details => details.CartHeader)
                    .ThenInclude(header => header.CartDetails)
                        .ThenInclude(details => details.Product)
                .FirstOrDefaultAsync(details => details.CartDetailsId == cartDetailsId && details.CartHeader.UserId == userId);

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

        private static CartDto MapCart(CartHeaderEntity cartHeader)
        {
            var cartDetails = cartHeader.CartDetails
                .Select(item => new CartDetailsDto
                {
                    CartDetailsId = item.CartDetailsId,
                    CartHeaderId = item.CartHeaderId,
                    ProductId = item.ProductId,
                    Count = item.Count,
                    Product = new ProductDto
                    {
                        ProductId = item.Product.ProductId,
                        Name = item.Product.Name,
                        Description = item.Product.Description,
                        CategoryName = item.Product.CategoryName,
                        Price = item.Product.Price,
                        ImageUrl = item.Product.ImageUrl
                    }
                })
                .ToList();

            return new CartDto
            {
                CartHeader = new Mango.Services.ShoppingCartApi.Models.Dto.CartHeaderDto
                {
                    CartHeaderId = cartHeader.CartHeaderId,
                    UserId = cartHeader.UserId,
                    CouponCode = cartHeader.CouponCode,
                    Discount = cartHeader.Discount,
                    CartTotal = cartHeader.CartTotal
                },
                CartDetails = cartDetails
            };
        }
    }
}
