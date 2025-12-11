using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductOrderApi.Domain.Enums;


namespace ProductOrderApi.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public DateTime OrderDate { get; private set; }
        public OrderStatus Status { get; private set; }
        public decimal TotalAmount { get; private set; }

        // Navigation property
        private readonly List<OrderItem> _orderItems = new();
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

        // EF Core requires parameterless constructor
        private Order() { }

        // Factory method
        public static Order Create()
        {
            return new Order
            {
                Id = Guid.NewGuid(),
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                TotalAmount = 0
            };
        }

        // Business logic: Add item to order
        public void AddItem(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

            var orderItem = OrderItem.Create(this.Id, product.Id, product.Price, quantity);
            _orderItems.Add(orderItem);

            RecalculateTotal();
        }

        // Business logic: Confirm order
        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be confirmed");

            if (!_orderItems.Any())
                throw new InvalidOperationException("Cannot confirm an order with no items");

            Status = OrderStatus.Confirmed;
        }

        // Business logic: Cancel order
        public void Cancel()
        {
            if (Status == OrderStatus.Completed)
                throw new InvalidOperationException("Cannot cancel a completed order");

            Status = OrderStatus.Cancelled;
        }

        private void RecalculateTotal()
        {
            TotalAmount = _orderItems.Sum(item => item.Subtotal);
        }
    }
}
