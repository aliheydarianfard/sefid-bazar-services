using Autofac.Core;
using DocumentFormat.OpenXml.Spreadsheet;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Nop.API.DTOs.Customer;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using Microsoft.AspNetCore.Authorization;
using System.Net;
using Azure.Core;
using Nop.Services.Sms;
using System.Linq;
using System;
using DocumentFormat.OpenXml.Wordprocessing;
using Nop.Core.Domain.Common;
using Nop.Services.Common;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Shipping;
using static Nop.API.DTOs.Customer.CustomerOrderDetailsDTO;
using Nop.Services.Catalog;
using Nop.Services.Media;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        #region Fileds

        private readonly ICustomerRegistrationService _customerRegistrationService;
        private readonly ICustomerService _customerService;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly ISmsService _smsService;
        private readonly IAddressService _addressService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IPictureService _pictureService;

        public CustomerController(ICustomerRegistrationService customerRegistrationService, ICustomerService customerService, ICurrentCustomer currentCustomer, ISmsService smsService, IAddressService addressService, IOrderService orderService, IProductService productService, IPictureService pictureService)
        {
            _customerRegistrationService = customerRegistrationService;
            _customerService = customerService;
            _currentCustomer = currentCustomer;
            _smsService = smsService;
            _addressService = addressService;
            _orderService = orderService;
            _productService = productService;
            _pictureService = pictureService;
        }


        #endregion

        #region Methods

        #region Login / logout
        [HttpPost("Login")]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public virtual async Task<IActionResult> Signin(LoginRequestDTO model)
        {
            var customerUserName = model.Username?.Trim();

            var loginResult = await _customerRegistrationService.ValidateCustomerAsync(model.Username, model.Password);
            if (loginResult == CustomerLoginResults.Successful)
            {
                var customer = await _customerService.GetCustomerByUsernameAsync(customerUserName);

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes("almas_takhfif_api_secret");
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                                new Claim("Id", customer.Id.ToString()),
                                new Claim("Guid", customer.CustomerGuid.ToString()),
                                new Claim("Username", customer.Username),
                                new Claim("Email", customer.Email),
                                new Claim("Role", "Customer")
                    }),

                    Issuer = "api.almastakhfif.ir",
                    Expires = DateTime.UtcNow.AddDays(30),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);

                string accessToken = tokenHandler.WriteToken(securityToken);

                return Ok(new ResponseBase<LoginResponseDTO>()
                {
                    Code = HttpStatusCode.OK,
                    Succeeded = true,
                    Data = new LoginResponseDTO()
                    {
                        AccessToken = accessToken
                    }
                });
            }



            return BadRequest(new ResponseBase<String>()
            {
                Code = HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = "نام کاربری یا رمز عبور وجود ندارد",
                Data = null
            });
        }
        [HttpPost("LoginDevice")]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public virtual async Task<IActionResult> LoginDevice(LoginDeviceDTO model)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("almas_takhfif_api_secret");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                                new Claim("DeviceId", model.DeviceId.ToString()),
                                new Claim("DeviceType", model.DeviceType.ToString()),
                                new Claim("Role", "Guest")
                }),

                Issuer = "api.almastakhfif.ir",
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            string accessToken = tokenHandler.WriteToken(securityToken);
            return Ok(new ResponseBase<LoginResponseDTO>()
            {
                Code = HttpStatusCode.OK,
                Succeeded = true,
                Data = new LoginResponseDTO()
                {
                    AccessToken = accessToken
                }
            });

        }

        [HttpGet("GetVerificationCode")]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public virtual async Task<IActionResult> GetVerificationCode([FromQuery] string username)
        {
            var customer = await _customerService.GetCustomerByUsernameAsync(username);
            if (customer is null)
                customer = await _customerService.InsertSimpleRegisteredCustomer(username);

            var code = await _smsService.SendVerifySendAsync(username);
            await _customerService.InsertVerificationCode(customer, code);

            return Ok(new ResponseBase<bool>
            {
                Data = customer == null ? false : true,
                Succeeded = true,
                Code = HttpStatusCode.OK,
            });

        }
        [HttpPost("CheckVerificationCode")]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public virtual async Task<IActionResult> CheckVerificationCode(CheckVerificationDTO model)
        {
            var customer = await _customerService.GetCustomerByUsernameAsync(model.Username);


            if (customer is not null)
            {
                var isCorrect = await _customerService.CheckVerificationCode(customer, model.VerificationCode);

                if (isCorrect)
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.ASCII.GetBytes("almas_takhfif_api_secret");
                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new Claim[]
                        {
                                new Claim("Guid", customer.CustomerGuid.ToString()),
                                new Claim("Username", customer.Username),
                                new Claim("Role", "Registered")
                        }),

                        Issuer = "api.almastakhfif.ir",
                        Expires = DateTime.UtcNow.AddYears(1),
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    };
                    var securityToken = tokenHandler.CreateToken(tokenDescriptor);

                    string accessToken = tokenHandler.WriteToken(securityToken);


                    return Ok(new ResponseBase<string>
                    {
                        Data = accessToken,
                        Succeeded = true,
                        Code = HttpStatusCode.BadRequest,
                    });
                }
                else
                    return BadRequest(new ResponseBase<bool>
                    {
                        Data = false,
                        Succeeded = false,
                        Code = HttpStatusCode.BadRequest,
                        Message = "کد وارد شده اشتباه است"
                    });

            }

            else
            {

                return BadRequest(new ResponseBase<bool>
                {
                    Data = false,
                    Succeeded = false,
                    Code = HttpStatusCode.BadRequest,
                    Message = "کاربری یافت نشد"
                });

            }
        }

        #endregion

        [HttpGet("GetCustomer/{guid}")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> GetCustomer(Guid guid)
        {
            if (_currentCustomer.Guid == guid.ToString())
            {
                var customer = await _customerService.GetCustomerByGuidAsync(guid);
                if (customer != null)
                {
                    var address = await _customerService.GetAddressesByCustomerIdAsync(customer.Id);
                    var data = new CustomerDTO
                    {
                        Id = customer.Id,
                        UserName = customer.Username,
                        Email = customer.Email,
                        FirstName = customer.FirstName,
                        LastName = customer.LastName,
                        Gender = customer.Gender,
                        PhoneNumber = address.Count > 0 ? address.First().PhoneNumber : "",
                        Address = address.Count > 0 ? address.First().Address1 : "",
                        City = address.Count > 0 ? address.First().City : "",
                        DateOfBirth = customer.DateOfBirth,
                        ZipPostalCode = address.Count > 0 ? address.First().ZipPostalCode : ""
                    };
                    return Ok(new ResponseBase<CustomerDTO>()
                    {
                        Code = HttpStatusCode.OK,
                        Succeeded = true,
                        Data = data
                    });

                }
                return BadRequest(new ResponseBase<String>()
                {
                    Code = HttpStatusCode.NotFound,
                    Succeeded = false,
                    Message = "مشتری یافت نشد",
                    Data = null
                });
            }
            else
            {
                return BadRequest(new ResponseBase<String>()
                {
                    Code = HttpStatusCode.NotFound,
                    Succeeded = false,
                    Message = "دسترسی ندارید",
                    Data = null
                });
            }

        }

        [HttpPut("UpdateCustomer")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> UpdateCustomer(CustomerUpdateDTO customerDTO)
        {
            var customer = await _customerService.GetCustomerByUsernameAsync(customerDTO.UserName);
            if (customer != null)
            {
                customer.FirstName = customerDTO.FirstName ?? customer.FirstName;
                customer.LastName = customerDTO.LastName ?? customer.LastName;
                customer.Email = customerDTO.Email ?? customer.Email;
                customer.DateOfBirth = customerDTO.DateOfBirth ?? customer.DateOfBirth;
                customer.Gender = customerDTO.Gender ?? customer.Gender;
                await _customerService.UpdateCustomerAsync(customer);

                return Ok(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.OK,
                    Succeeded = true,
                    Message = "اطلاعات با موفقیت به روز رسانی شد",
                    Data = null
                });
            }
            else
            {

                return BadRequest(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.NotFound,
                    Succeeded = false,
                    Message = "مشتری یافت نشد",
                    Data = null
                });
            }

        }


        [HttpGet("GetAddresses")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> GetAddresses()
        {

            if (!string.IsNullOrEmpty(_currentCustomer.Guid))
            {
                var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
                var address = await _addressService.GetAddressByCustomerId(customer.Id);
                var addressDTO = address.Select(p => new CustomerAddressDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Address = p.Address1,
                    City = p.City,
                    Lng = p.Lng,
                    Lat = p.Lat,
                    PhoneNumber = p.PhoneNumber,

                }).ToList();

                return Ok(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.OK,
                    Succeeded = true,
                    Message = "",
                    Data = addressDTO
                });
            }
            else
            {
                return BadRequest(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.NotFound,
                    Succeeded = false,
                    Message = "کاربری یافت نشد",
                    Data = null
                });
            }


        }

        [HttpPost("RegisterAddress")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> RegisterAddress(CustomerAddressRegisteDTO customerAddressRegisteDTO)
        {

            if (!string.IsNullOrEmpty(_currentCustomer.Guid))
            {
                var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
                var address = new Address
                {
                    CountryId = 106,
                    City = "شاهین شهر",
                    Address1 = customerAddressRegisteDTO.Address,
                    Lat = customerAddressRegisteDTO.Lat,
                    Lng = customerAddressRegisteDTO.Lng,
                    Title = customerAddressRegisteDTO.Title,
                    FirstName = !string.IsNullOrEmpty(customer.FirstName) ? customer.FirstName : customer.Username,
                    LastName = !string.IsNullOrEmpty(customer.LastName) ? customer.LastName : customer.Username,
                    PhoneNumber = customer.Username
                };
                await _addressService.InsertAddressAndCustomerAsync(address, customer.Id);



                return Ok(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.OK,
                    Succeeded = true,
                    Message = "آدرس با موفقیت ثبت  شد",
                    Data = null
                });
            }
            else
            {
                return BadRequest(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.NotFound,
                    Succeeded = false,
                    Message = "کاربری یافت نشد",
                    Data = null
                });
            }


        }

        [HttpDelete("DeleteAddress")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> DeleteAddress([FromQuery] int id)
        {
            var address = await _addressService.GetAddressByIdAsync(id);
            if (address == null)
            {
                return BadRequest(new ResponseBase<String>()
                {
                    Code = HttpStatusCode.BadRequest,
                    Succeeded = false,
                    Message = "آدرسی یافت نشد",
                    Data = null
                });

            }
            else
            {
                await _addressService.DeleteAddressAsync(address);
                return Ok(new ResponseBase<object>()
                {
                    Code = HttpStatusCode.OK,
                    Succeeded = true,
                    Message = "آدرس با موفقیت حذف شد",
                });
            }


        }

        [HttpPut("UpdateAddress")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> UpdateAddress(CustomerAddressRegisteDTO customerAddressRegisteDTO)
        {
            if (customerAddressRegisteDTO.Id is not null && customerAddressRegisteDTO.Id > 0)
            {

                var address = await _addressService.GetAddressByIdAsync(customerAddressRegisteDTO.Id.Value);
                if (address == null)
                {
                    return BadRequest(new ResponseBase<String>()
                    {
                        Code = HttpStatusCode.BadRequest,
                        Succeeded = false,
                        Message = "آدرسی یافت نشد",
                    });

                }
                else
                {
                    address.Address1 = customerAddressRegisteDTO.Address;
                    address.Lng = customerAddressRegisteDTO.Lng;
                    address.Lat = customerAddressRegisteDTO.Lat;
                    address.Title = customerAddressRegisteDTO.Title;

                    await _addressService.UpdateAddressAsync(address);
                    return Ok(new ResponseBase<object>()
                    {
                        Code = HttpStatusCode.OK,
                        Succeeded = true,
                        Message = "آدرس با موفقیت ویرایش شد",
                    });
                }
            }
            else
            {
                return BadRequest(new ResponseBase<String>()
                {
                    Code = HttpStatusCode.BadRequest,
                    Succeeded = false,
                    Message = "شناسه آدرس اشتباه است",
                });
            }


        }

        [HttpGet("GetOrders")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> GetOrders()
        {
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var orders = await _orderService.SearchOrdersAsync(customerId: customer.Id);
            var data = orders.Select(p => new CustomerOrderDTO
            {
                Id = p.Id,
                OrderDate = p.CreatedOnUtc,
                Status = p.OrderStatus.ToString(),
                StatusId = p.OrderStatusId,
                TotalPrice = p.OrderTotal
            }).ToList();
            return Ok(new ResponseBase<IList<CustomerOrderDTO>>
            {
                Code = HttpStatusCode.OK,
                Data = data,
                Succeeded = true,
            });
        }

        [HttpGet("GetOrderDetil")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> GetOrderDetil([FromQuery] int Id)
        {
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var order = await _orderService.GetOrderByIdAsync(Id);
            var address = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            var orderItems = await _orderService.GetOrderItemsAsync(orderId: Id);

            var productIds = orderItems.Select(p => p.ProductId).ToArray();
            var products = await _productService.GetProductsByIdsAsync(productIds);
            var productImages = await _productService.GetProductsImagesIdsAsync(productIds);

            List<int> pictureIds = productImages
                        .Where(kvp => kvp.Value != null && kvp.Value.Length > 0)
                         .Select(kvp => kvp.Value[0])
                             .ToList();

            var productvirtualPath = await _pictureService.GetPicturesUrlsAsync(pictureIds);

            var data = new CustomerOrderDetailsDTO
            {
                Address = new OrderAddress
                {
                    Addreess = address.Address1,
                    lat = address.Lat,
                    lng = address.Lng,
                    Title = address.Title
                },

                Payment = new CustomerOrderDetailsDTO.OrderPayment
                {
                    PaymentName = order.PaymentMethodSystemName,
                    StatusId = (int)order.PaymentStatus,
                    StatusName = order.PaymentStatus.ToString(),
                },

                Shipping = new CustomerOrderDetailsDTO.OrderShipping
                {
                    StatusId = order.ShippingStatusId,
                    ShippingName = order.ShippingMethod,
                    StatusName = order.ShippingStatus.ToString(),
                },

                Products = orderItems.Select(p => new OrderProducts
                {
                    Id = p.ProductId,
                    Price = p.UnitPriceInclTax,
                    Name = products.First(x => x.Id == p.ProductId).Name,
                    Quantity = p.Quantity,
                    Total = p.PriceInclTax,
                    picture = productvirtualPath.Where(x => x.Key == productImages.Where(s => s.Key == p.ProductId).FirstOrDefault().Value.FirstOrDefault()).FirstOrDefault().Value
                }).ToList()
            };




            return Ok(new ResponseBase<CustomerOrderDetailsDTO>
            {
                Code = HttpStatusCode.OK,
                Data = data,
                Succeeded = true,
            });
        }


        [HttpPost("SendRegisterCustomerVerify/{customerId}")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> SendRegisterCustomerVerify(int customerId)
        {
            var currentCustomer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var isAdmin = await _customerService.isAdmin(currentCustomer.Id);
            if (isAdmin)
            {

                var newcustomer = await _customerService.GetCustomerByIdAsync(customerId);
                if (newcustomer != null)
                {
                    await _smsService.SendRegisterCustomerVerify(newcustomer);
                    return Ok();
                }
                else
                {
                    return BadRequest();
                }
            }
            else
            {
                return Forbid();
            }

        }
        #endregion
    }
}
