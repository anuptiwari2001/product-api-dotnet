namespace Mango.Services.ShoppingCartApi.Models.Dto
{
    public class CartDto
    {
        public required CartHeaderDto CartHeader { get; set; }
        public required IEnumerable<CartDetailsDto> CartDetails { get; set; }
    }
}
