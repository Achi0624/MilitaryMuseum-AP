using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class RegisterUserDeviceToken
    {
        public string ApiToken { get; set; }
        public string DeviceType { get; set; }
        public string DeviceToken { get; set; }
    }
}
