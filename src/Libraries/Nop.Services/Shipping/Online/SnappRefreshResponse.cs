using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Shipping.Online
{
    public class Destination
    {
        public decimal lat { get; set; }
        public decimal lng { get; set; }
        public string formatted_address { get; set; }
        public string details { get; set; }
    }

    public class Driver
    {
        public string driver_name { get; set; }
        public string cellphone { get; set; }
        //public string image_url { get; set; }
        public string vehicle_model { get; set; }
        //public string vehicle_color_hex { get; set; }
        public Plate plate { get; set; }
        //public string plate_number_url { get; set; }
    }

    public class DriverLocationInfo
    {
        public decimal lat { get; set; }
        public decimal lng { get; set; }
    }

    public class FriendInfo
    {
        public bool is_for_friend { get; set; }
        public string name { get; set; }
        public string cellphone { get; set; }
    }

    public class Origin
    {
        public decimal lat { get; set; }
        public decimal lng { get; set; }
        public string formatted_address { get; set; }
        public string details { get; set; }
    }

    public class Plate
    {
        public string character { get; set; }
        public int type { get; set; }
        public int part_a { get; set; }
        public int part_b { get; set; }
        public int iran_id { get; set; }
    }

    public class RideInfo
    {
        //public string ride_id { get; set; }
        public int current_state { get; set; }
        //public string name { get; set; }
        //public string cellphone { get; set; }
        //public int service_type { get; set; }
        //public bool is_delivery { get; set; }
        //public object sub_service_type { get; set; }
        //public int final_price { get; set; }
        //public bool can_use_ride_voucher { get; set; }
        //public string start_time { get; set; }
        //public string shareurl { get; set; }
        //public int payment_type { get; set; }
        public Origin origin { get; set; }
        public Destination destination { get; set; }
        //public FriendInfo friend_info { get; set; }
    }

    public class SnappRefreshResponse
    {
        public RideInfo ride_info { get; set; }
        //public ServiceType service_type { get; set; }
        //public object options { get; set; }
        public Driver driver { get; set; }
        public DriverLocationInfo? driver_location_info { get; set; }
        //public List<Waiting> waitings { get; set; }
        //public List<object> tips { get; set; }
    }

    public class ServiceType
    {
        public string name { get; set; }
        public string type { get; set; }
        public string tooltip { get; set; }
        public string photo_url { get; set; }
        public string description { get; set; }
        public string long_description { get; set; }
        public bool is_new { get; set; }
        public bool can_use_voucher { get; set; }
        public bool is_ride_options_enabled { get; set; }
        public bool need_additional_information { get; set; }
        public bool can_change_regular_offer_state { get; set; }
        public bool is_surged { get; set; }
        public object surge { get; set; }
    }




}
