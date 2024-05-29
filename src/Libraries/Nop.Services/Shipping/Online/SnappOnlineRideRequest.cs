public class SnappOnlineRideRequest
{
    public decimal origin_lat { get; set; }
    public decimal origin_lng { get; set; }
    public decimal destination_lat { get; set; }
    public decimal destination_lng { get; set; }
    public double? extra_destination_lat { get; set; }
    public double? extra_destination_lng { get; set; }
    public double? destination_place_id { get; set; }
    public double? voucher_code { get; set; }
    public double? round_trip { get; set; }
    public double? waiting { get; set; }
    public double? tag { get; set; }
}
public class SnappOnlineTakeRideRequest
{
    public decimal origin_lat { get; set; }
    public decimal origin_lng { get; set; }
    public decimal destination_lat { get; set; }
    public decimal destination_lng { get; set; }
    public decimal? extra_destination_lat { get; set; }
    public decimal? extra_destination_lng { get; set; }
    public bool round_trip { get; set; }
    public string waiting { get; set; }
    public string contact_name { get; set; }
    public string contact_mobile { get; set; }
    public bool by_credit { get; set; }
    public string service_type { get; set; }
    public string voucher_code { get; set; }
}