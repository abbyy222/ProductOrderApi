using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductOrderApi.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>(); // Concurrency token
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // EF Core requires a parameterless constructor
        private Product() { }

        // Factory method for creating new products
        public static Product Create(string name, string description, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty", nameof(name));

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero", nameof(price));

            if (stockQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));

            return new Product
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description ?? string.Empty,
                Price = price,
                StockQuantity = stockQuantity,
                CreatedAt = DateTime.UtcNow
            };
        }

        // Business logic: Update product details
        public void Update(string name, string description, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty", nameof(name));

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero", nameof(price));

            if (stockQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));

            Name = name;
            Description = description ?? string.Empty;
            Price = price;
            StockQuantity = stockQuantity;
            UpdatedAt = DateTime.UtcNow;
        }

        // Business logic: Reserve stock (called during order placement)
        public void ReserveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

            if (StockQuantity < quantity)
                throw new InvalidOperationException($"Insufficient stock for product {Name}. Available: {StockQuantity}, Requested: {quantity}");

            StockQuantity -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        // Business logic: Return stock (in case order is cancelled)
        public void ReturnStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

            StockQuantity += quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
