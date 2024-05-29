using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;

namespace Nop.Services.IPG
{
    public interface IIPGService
    {
        public Task<string> GetPaymentUrl(Order order);
        Task<long> VerifyPayment(int orderId, string authority);
    }
}
