using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductOrderApi.Domain.Exceptions
{
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string productName, int available, int requested)
            : base($"Insufficient stock for product '{productName}'. Available: {available}, Requested: {requested}")
        {
        }
    }
}
