
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AbayaStore.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        // Link order to the logged-in customer
        public int? CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 4)]
        public string PostalCode { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Precision(10, 2)]
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";

        public List<OrderItem> Items { get; set; } = new();
    }
}
