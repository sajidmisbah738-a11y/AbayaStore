
namespace AbayaStore.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Image { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string Size { get; set; } = string.Empty;

        public string Length { get; set; } = string.Empty;
    }
}
