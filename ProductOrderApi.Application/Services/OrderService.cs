using ProductOrderApi.Application.DTO.Requests;
using ProductOrderApi.Application.DTO.Responses;
using ProductOrderApi.Application.Interfaces.Repository;
using ProductOrderApi.Application.Interfaces.Services;
using ProductOrderApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductOrderApi.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken);

            if (order == null)
                throw new KeyNotFoundException($"Order with ID {id} not found");

            return MapToResponse(order);
        }

        public async Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync(cancellationToken);
            return orders.Select(MapToResponse);
        }

        public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Start transaction for atomic operation
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                // Create order
                var order = Order.Create();

                // Process each item
                foreach (var item in request.Items)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken);

                    if (product == null)
                        throw new KeyNotFoundException($"Product with ID {item.ProductId} not found");

                    // Reserve stock (throws exception if insufficient)
                    product.ReserveStock(item.Quantity);

                    // Add item to order
                    order.AddItem(product, item.Quantity);

                    // Update product stock
                    await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
                }

                // Confirm order
                order.Confirm();

                // Save order
                await _unitOfWork.Orders.AddAsync(order, cancellationToken);

                // Commit transaction
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                // Reload order with items to get complete data
                var savedOrder = await _unitOfWork.Orders.GetByIdAsync(order.Id, cancellationToken);
                return MapToResponse(savedOrder!);
            }
            catch
            {
                // Rollback on any error
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        private static OrderResponse MapToResponse(Order order)
        {
            return new OrderResponse
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                Items = order.OrderItems.Select(item => new OrderItemResponse
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Subtotal = item.Subtotal
                }).ToList()
            };
        }
    }
}
