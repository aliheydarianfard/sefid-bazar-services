using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Payments;
using Nop.Data;

namespace Nop.Services.Payments
{
    public class PaymentMethodService : IPaymentMethodService
    {
        #region Fields

        private readonly IRepository<PaymentMethod> _paymentMethod;

        public PaymentMethodService(IRepository<PaymentMethod> paymentMethod)
        {
            _paymentMethod = paymentMethod;
        }

        #endregion
        public async Task<IList<PaymentMethod>> GetMethods()
        {
            return await _paymentMethod.Table.Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }
        public async Task<PaymentMethod> GetPaymentMethodByIdAsync(int id)
        {
            return await _paymentMethod.GetByIdAsync(id);
        }
    }
}
