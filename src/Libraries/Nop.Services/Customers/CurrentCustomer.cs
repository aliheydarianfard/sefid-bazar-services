using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Nop.Services.Customers
{
    public class CurrentCustomer : ICurrentCustomer
    {

        public string Email { get; }
        public string Username { get; }
        public string Guid { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }

        public CurrentCustomer(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor?.HttpContext == null)
                return;
            var token = httpContextAccessor.HttpContext.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrEmpty(token))
            {
                if (token.StartsWith("Bearer "))
                    token = token.Substring(7);

                Token = token;
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                Guid = GetClaimValue(jwtToken, "Guid");
                Username = GetClaimValue(jwtToken, "Username");
                Email = GetClaimValue(jwtToken, "Email");
                Role = GetClaimValue(jwtToken, "Role");

            }
        }
        private string GetClaimValue(JwtSecurityToken jwtToken, string claimType)
        {
            var claim = jwtToken.Claims.FirstOrDefault(c => c.Type == claimType);
            return claim != null ? claim.Value : null;
        }

    }
}
