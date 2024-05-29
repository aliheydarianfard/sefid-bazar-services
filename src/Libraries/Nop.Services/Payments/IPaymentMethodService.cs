using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Payments;

namespace Nop.Services.Payments
{
    public interface IPaymentMethodService
    {
        Task<IList<PaymentMethod>> GetMethods();
        Task<PaymentMethod> GetPaymentMethodByIdAsync(int id);
    }
}
