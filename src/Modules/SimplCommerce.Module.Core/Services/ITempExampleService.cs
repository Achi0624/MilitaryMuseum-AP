using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.TempExampleService;

namespace SimplCommerce.Module.Core.Services
{
    public interface ITempExampleService
    {
        GetExtenalExampleAPI12 GetExampleAPI12(string apiKey, string secret, string parameterA);
    }
}
