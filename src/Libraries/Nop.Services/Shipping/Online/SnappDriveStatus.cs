using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.Shipping.Online
{
    public enum SnappDriveStatus
    {
        STARTED = 1,
        ACCEPTED = 2,
        ARRIVED = 3,
        BOARDED = 4,
        FINISHED = 5,
        CANCELLEDBYCUSTOMER = 6,
        CANCELLEDBYDRIVER = 7,
        NOBODYACCEPTED = 9
    }
}
