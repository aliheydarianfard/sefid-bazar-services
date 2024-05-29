using System.ComponentModel.DataAnnotations;
using Nop.Core.Domain.Customers;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.API.DTOs.Customer
{
    public class LoginRequestDTO
    {

        public string Username { get; set; }

        public string Password { get; set; }

    }
}
