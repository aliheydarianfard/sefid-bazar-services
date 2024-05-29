using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Shipping.Online
{
    using System.Collections.Generic;

    public class Service
    {
        public string type { get; set; }
        public string name { get; set; }
        public string photo_url { get; set; }
        public string description { get; set; }
        public bool is_ride_options_enabled { get; set; }
        public bool can_use_voucher { get; set; }
        public bool is_enabled { get; set; }
        public bool need_additional_info { get; set; }
        public bool is_new { get; set; }
        public string tooltip { get; set; }
        public string long_description { get; set; }
    }

    public class Texts
    {
        public string free_ride { get; set; }
        public string free_ride_footer { get; set; }
        public string discounted_price { get; set; }
        public string discounted_price_footer { get; set; }
        public string surge { get; set; }
        public string surge_footer { get; set; }
        public object surge_link { get; set; }
        public string promotion_message { get; set; }
        public string promotion_message_footer { get; set; }
        public string post_price { get; set; }
        public string post_price_footer { get; set; }
    }

    public class Price
    {
        public int final { get; set; }
        public Service service { get; set; }
        public bool is_free_ride { get; set; }
        public bool is_discounted_price { get; set; }
        public bool is_surged { get; set; }
        public bool is_hurry_enable { get; set; }
        public bool is_post_price { get; set; }
        public string? tag { get; set; }
        public Texts texts { get; set; }
        public int distance { get; set; }
        public string eta { get; set; }
        public List<object> items { get; set; }
        public string promotion_error { get; set; }
        public int voucher_type { get; set; }
    }

    public class Waiting
    {
        public string key { get; set; }
        public int price { get; set; }
        public string text { get; set; }
    }

    public class Data
    {
        public List<Price> prices { get; set; }
        public int? tag { get; set; }
        public bool confirm_before_ride { get; set; }
        public string confirm_before_ride_message { get; set; }
        public List<Waiting> waiting { get; set; }
    }

    public class SnappOnlineResponse
    {
        public int status { get; set; }
        public Data data { get; set; }
    }
    public class SnappOnlineTakeRideResponse
    {
        public string ride_id { get; set; }
    }

}
