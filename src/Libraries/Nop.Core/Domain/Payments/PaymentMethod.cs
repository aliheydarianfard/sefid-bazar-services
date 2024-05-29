using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Core.Domain.Payments
{
    public class PaymentMethod: BaseEntity
    {

        public string Name { get; set; }
        public string Description{ get; set; }
        public string Image{ get; set; }
        public decimal AdditionalFee { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsGateWay { get; set; }
    }
}
