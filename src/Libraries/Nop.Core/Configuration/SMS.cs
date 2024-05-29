using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Core.Configuration
{
    public class SMS:IConfig
    {
        public string APIKEY { get; set; }
        public  int VerifyCodeTemplate { get; set; }
        public  int OrderNotificationAdmin { get; set; }
        public  int OrderNotificationCustomer { get; set; }
        public  int FindVehicle { get; set; }
        public  int Boarded { get; set; }
        public  int CompleteOrderCustomer { get; set; }
        public  int CompleteOrderAdmin { get; set; }
        public  int VerifyResgiterCustomer { get; set; }
    }
}
