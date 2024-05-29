using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Core.Configuration
{
    public class IPG : IConfig
    {
        public string MerchantId { get; set; }
        public string CallbackUrl { get; set; }
        public string BaseUrl { get; set; }
        public string GateWayUrl { get; set; }
    }
}
