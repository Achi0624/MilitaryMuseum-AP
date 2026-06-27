using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Services.Util;

namespace SimplCommerce.Module.Core.Services
{
    public interface IERPApiService
    {
        GetExtenalExample GetExtenalExample(string apiKey, string secret, string parameterA);
    }
}
