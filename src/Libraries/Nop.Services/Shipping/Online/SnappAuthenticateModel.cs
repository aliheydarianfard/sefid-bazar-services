using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Shipping.Online
{
    internal class SnappAuthenticateModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }

    }
    internal class RefreshToken
    {
        public string refresh_token { get; set; }

    }
    internal class SnappAuthenticateResultModel
    {
        public string token { get; set; }
        public string refresh_token { get; set; }
        public bool need_reset { get; set; }

    }
}
