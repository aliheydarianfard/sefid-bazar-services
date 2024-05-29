using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Shipping.Online
{
    public class OnlineRideRequestDTO
    {

        public decimal DestinationLat { get; set; }
        public decimal DestinationLng { get; set; }
    }
    public class OnlineRideResponseDTO
    {
        public string PhotoUrl { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }}
    public class OnlineTakeRideRequestDTO
    {

        public decimal DestinationLat { get; set; }
        public decimal DestinationLng { get; set; }
        public string ServiceType { get; set; }
    }

}
