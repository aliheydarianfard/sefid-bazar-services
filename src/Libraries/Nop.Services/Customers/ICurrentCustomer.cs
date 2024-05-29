using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Customers
{
    public interface ICurrentCustomer
    {

         string Email { get; }
         string Username { get; }
         string Guid { get; set; }
         string Role { get; set; }
    }
}
