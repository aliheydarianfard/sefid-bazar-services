using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Humanizer;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Nop.Core.Configuration;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.IPG;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Shipping.Online;
using Nop.Services.Sms;

namespace Nop.Services.Shipping
{
    public class SnappShippingsService : IOnlineShippingsService
    {

        #region fileds
        private readonly HttpClient _httpClient;
        private readonly SnappService _snappService;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly ICustomerService _customerService;
        private readonly IRepository<Warehouse> _wareHouseRepository;
        private readonly IAddressService _addressService;
        private readonly IOrderService _orderService;
        private readonly ISmsService _smsService;
        private readonly IRepository<CustomerRole> _customerRoleRepository;
        private readonly IRepository<CustomerCustomerRoleMapping> _customerCustomerRoleMapping;
        private readonly ILogger _logger;
        private string refreshToken;

        public SnappShippingsService(HttpClient httpClient, ICurrentCustomer currentCustomer, ICustomerService customerService, IRepository<Warehouse> wareHouseRepository, IAddressService addressService, IOrderService orderService, ISmsService smsService, IRepository<CustomerRole> customerRoleRepository, IRepository<CustomerCustomerRoleMapping> customerCustomerRoleMapping, ILogger logger)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            _snappService = appSettings.Get<SnappService>();
            _httpClient = httpClient;

            _currentCustomer = currentCustomer;
            _customerService = customerService;
            _wareHouseRepository = wareHouseRepository;
            _addressService = addressService;
            _orderService = orderService;
            _smsService = smsService;
            _customerRoleRepository = customerRoleRepository;
            _customerCustomerRoleMapping = customerCustomerRoleMapping;
            Authenticate();
            _logger = logger;
        }


        private void Authenticate()
        {
            var model = new SnappAuthenticateModel
            {
                UserName = "info@almastakhfif.ir",
                Password = _snappService.Password,
            };
            var jsonContent = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = _httpClient.PostAsync($"{_snappService.BaseUrl}api/v2/auth/login", content).Result;

            if (response.IsSuccessStatusCode)
            {
                var responseString = response.Content.ReadAsStringAsync().Result;
                var snappOnlineResponse = JsonConvert.DeserializeObject<SnappAuthenticateResultModel>(responseString);
                refreshToken = snappOnlineResponse.refresh_token;

                if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    _httpClient.DefaultRequestHeaders.Remove("Authorization");
                }

                _httpClient.DefaultRequestHeaders.Add("Authorization", snappOnlineResponse.token);
            }

        }
        private void RefreshToken()
        {
            var model = new RefreshToken
            {
                refresh_token = refreshToken
            };
            var jsonContent = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = _httpClient.PostAsync($"{_snappService.BaseUrl}api/v2/auth/refresh-token", content).Result;

            if (response.IsSuccessStatusCode)
            {
                var responseString = response.Content.ReadAsStringAsync().Result;
                var snappOnlineResponse = JsonConvert.DeserializeObject<SnappAuthenticateResultModel>(responseString);
                refreshToken = snappOnlineResponse.refresh_token;

                if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    _httpClient.DefaultRequestHeaders.Remove("Authorization");
                }

                _httpClient.DefaultRequestHeaders.Add("Authorization", snappOnlineResponse.token);
            }

        }

        #endregion
        #region methods
        #endregion

        public async Task<OnlineRideResponseDTO> CalculatePrice(OnlineRideRequestDTO onlineRideRequestDTO)
        {

            var warehouse = await _wareHouseRepository.Table.FirstOrDefaultAsync();
            var warehouseAddress = await _addressService.GetAddressByIdAsync(warehouse.AddressId);
            var model = new SnappOnlineRideRequest()
            {
                origin_lat = warehouseAddress.Lat,
                origin_lng = warehouseAddress.Lng,
                destination_lat = onlineRideRequestDTO.DestinationLat,
                destination_lng = onlineRideRequestDTO.DestinationLng,


            };

            // Serialize the DTO to JSON
            var jsonContent = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_snappService.BaseUrl}api/v2/ride/price", content);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var snappOnlineResponse = JsonConvert.DeserializeObject<SnappOnlineResponse>(responseString);
                //Type 5 is box
                var snappBox = snappOnlineResponse.data.prices.Where(p => p.service.type == "5" || p.service.type == "1").MinBy(p => p.final);

                var rideResponse = new OnlineRideResponseDTO()
                {
                    PhotoUrl = snappBox.service.photo_url,
                    Price = snappBox.final,
                    Name = snappBox.service.name,
                };

                return rideResponse;

            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                RefreshToken();
                return await CalculatePrice(onlineRideRequestDTO);

            }
            else
                throw new Exception();

        }



        public async Task TakeRide(int orderId, int customerId)
        {

            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            var warehouse = await _wareHouseRepository.Table.FirstOrDefaultAsync();
            var warehouseAddress = await _addressService.GetAddressByIdAsync(warehouse.AddressId);
            var order = await _orderService.GetOrderByIdAsync(orderId);
            var shippingAddressId = await _addressService.GetAddressByIdAsync(order.ShippingAddressId.Value);

            var warehouseManagerRoleId = await _customerRoleRepository.Table.Where(p => p.Name == "Warehouse").FirstOrDefaultAsync();
            var foundedCWareHouseManager = await _customerCustomerRoleMapping.Table.Where(p => p.CustomerRoleId == warehouseManagerRoleId.Id).FirstOrDefaultAsync();
            var wareHouseManager = await _customerService.GetCustomerByIdAsync(foundedCWareHouseManager.CustomerId);

            var model = new SnappOnlineTakeRideRequest
            {
                by_credit = true,
                contact_mobile = wareHouseManager.Username,
                origin_lat = warehouseAddress.Lat,
                origin_lng = warehouseAddress.Lng,
                destination_lat = shippingAddressId.Lat,
                destination_lng = shippingAddressId.Lng,
                service_type = "1",
                contact_name = $"فروشگاه الماس تخفیف ({wareHouseManager.FirstName} {wareHouseManager.LastName})",
                round_trip = false,
                extra_destination_lat = null,
                extra_destination_lng = null,
                voucher_code = null,
                waiting = null,

            };


            var jsonContent = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_snappService.BaseUrl}api/v2/ride/request", content);
            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var snappOnlineResponse = JsonConvert.DeserializeObject<SnappOnlineTakeRideResponse>(responseString);


                order.ShippingRideId = snappOnlineResponse.ride_id;
                order.RideStatusId = (int)SnappDriveStatus.STARTED;
                await _orderService.UpdateOrderAsync(order);
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                RefreshToken();
                await TakeRide(orderId, customerId);

            }
        }
        public async Task RefreshRide(Order order)
        {
            try
            {


                var response = await _httpClient.GetAsync($"{_snappService.BaseUrl}api/v2/ride/{order.ShippingRideId}/refresh");
                _logger.Information(response.ToString());
                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    _logger.Information(responseString.ToString());
                    var snappResponse = JsonConvert.DeserializeObject<SnappRefreshResponse>(responseString);

                    if (order.RideStatusId != (int)SnappDriveStatus.ACCEPTED && snappResponse.ride_info.current_state == (int)SnappDriveStatus.ACCEPTED)
                    {
                        order.DriverData = JsonConvert.SerializeObject(snappResponse.driver);
                        order.RideStatusId = (int)SnappDriveStatus.ACCEPTED;
                        await _orderService.UpdateOrderAsync(order);
                    }
                    else if (order.RideStatusId != (int)SnappDriveStatus.ARRIVED && snappResponse.ride_info.current_state == (int)SnappDriveStatus.ARRIVED)
                    {
                        order.RideStatusId = (int)SnappDriveStatus.ARRIVED;
                        await _smsService.SendFindVehicleNotificationToAdmin(order.Id, snappResponse.driver.cellphone, snappResponse.driver.driver_name, $"{snappResponse.driver.plate.part_a} {snappResponse.driver.plate.character} {snappResponse.driver.plate.part_b} |{snappResponse.driver.plate.iran_id} ", snappResponse.driver.vehicle_model);
                        await _orderService.UpdateOrderAsync(order);
                    }
                    else if (order.RideStatusId != (int)SnappDriveStatus.BOARDED && snappResponse.ride_info.current_state == (int)SnappDriveStatus.BOARDED)
                    {

                        order.ShippingStatusId = (int)ShippingStatus.Shipping;
                        order.RideStatusId = (int)SnappDriveStatus.BOARDED;
                        //await _smsService.SendBoardedOrderNotificationToCustomer(order.CustomerId);
                        await _orderService.UpdateOrderAsync(order);

                    }
                    else if (order.RideStatusId != (int)SnappDriveStatus.FINISHED && snappResponse.ride_info.current_state == (int)SnappDriveStatus.FINISHED)
                    {
                        order.ShippingStatusId = (int)ShippingStatus.Shipped;
                        order.OrderStatusId = (int)OrderStatus.Complete;
                        order.RideStatusId = (int)SnappDriveStatus.FINISHED;

                        await _smsService.SendCompelteOrderNotificationToCustomer(order.CustomerId);
                        await _smsService.SendComepelteNotificationToAdmin(order.Id);
                        await _orderService.UpdateOrderAsync(order);
                    }
                    else if (order.RideStatusId != (int)SnappDriveStatus.CANCELLEDBYDRIVER && snappResponse.ride_info.current_state == (int)SnappDriveStatus.CANCELLEDBYDRIVER)
                    {
                        order.RideStatusId = snappResponse.ride_info.current_state;
                        order.OrderStatus = OrderStatus.Pending;
                        await _orderService.UpdateOrderAsync(order);
                        await TakeRide(order.Id, order.CustomerId);
                    }
                    else if (order.RideStatusId != (int)SnappDriveStatus.NOBODYACCEPTED && snappResponse.ride_info.current_state == (int)SnappDriveStatus.NOBODYACCEPTED)
                    {
                        order.RideStatusId = snappResponse.ride_info.current_state;
                        order.OrderStatus = OrderStatus.Pending;
                        await _orderService.UpdateOrderAsync(order);
                        await TakeRide(order.Id, order.CustomerId);
                    }

                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    RefreshToken();
                    await RefreshRide(order);

                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());

                throw new Exception(ex.ToString());
            }

        }

        public async Task<GetShippingDrive> GetShippingDrive(Order order)
        {
            if (!string.IsNullOrEmpty(order.ShippingRideId))
            {


                var response = await _httpClient.GetAsync($"{_snappService.BaseUrl}api/v2/ride/{order.ShippingRideId}/refresh");
                _logger.Information(response.ToString());
                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    var snappResponse = JsonConvert.DeserializeObject<SnappRefreshResponse>(responseString);

                    decimal? driverLat = snappResponse.driver_location_info?.lat;
                    decimal? driverLng = snappResponse.driver_location_info?.lng;

                    var model = new GetShippingDrive
                    {
                        OriginLat = snappResponse.ride_info.origin.lat,
                        OriginLng = snappResponse.ride_info.origin.lng,
                        DestinationLat = snappResponse.ride_info.destination.lat,
                        DestinationLng = snappResponse.ride_info.destination.lng,
                        DriverLat = driverLat ?? 0,
                        DriverLng = driverLng ?? 0,
                        State = snappResponse.ride_info.current_state,
                        OrderStatusId = order.OrderStatusId,
                    };
                    return model;
                }
                return null;
            }
            else
            {
                var wearehouse = await _wareHouseRepository.Table.FirstOrDefaultAsync();
                var wareHouseAddress = await _addressService.GetAddressByIdAsync(wearehouse.AddressId);
                var customerAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
                var model = new GetShippingDrive
                {
                    OriginLat = wareHouseAddress.Lat,
                    OriginLng = wareHouseAddress.Lng,
                    DestinationLat = customerAddress.Lat,
                    DestinationLng = customerAddress.Lng,
                    DriverLat = 0,
                    DriverLng = 0,
                    State = 0,
                    OrderStatusId = order.OrderStatusId,
                };
                return model;
            }

        }
    }
}
