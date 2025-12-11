using ProductOrderApi.Application.DTO.Requests;
using ProductOrderApi.Application.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductOrderApi.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<OrderResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    }
}
