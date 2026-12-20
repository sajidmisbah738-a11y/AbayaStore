
using Microsoft.EntityFrameworkCore;

namespace AbayaStore.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string Size { get; set; } = string.Empty;

        public string Length { get; set; } = string.Empty;

        public Order? Order { get; set; }
    }
}
