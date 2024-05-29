using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Core.Configuration
{
    public class CloudStorage : IConfig
    {
        public string AccessKey { get; private set; }
        public string SecretKey { get; private set; }
        public string EndPoint { get; private set; }
        public string Buket { get; private set; }
        public bool IsActive { get; set; }
    }
}
