namespace Mango.Web.Models
{
    public class CartDto
    {
        public required CartHeaderDto CartHeader { get; set; }
        public required IEnumerable<CartDetailsDto> CartDetails { get; set; }
    }
}
