using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Shipping.Online
{
    public class GetShippingDrive
    {
        public decimal OriginLat { get; set; }
        public decimal OriginLng { get; set; }
        public decimal DestinationLat { get; set; }
        public decimal DestinationLng { get; set; }
        public decimal? DriverLat { get; set; }
        public decimal? DriverLng { get; set; }
        public int State { get; set; }
        public int OrderStatusId { get; set; }
    }
}
