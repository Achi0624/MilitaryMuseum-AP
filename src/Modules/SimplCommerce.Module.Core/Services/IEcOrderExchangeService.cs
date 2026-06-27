using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderExchangeService;


namespace SimplCommerce.Module.Core.Services
{
    public interface IEcOrderExchangeService
    {
        GetExtenalOrderExchangeAPI22 GetAPI22(string apiKey, string secret, EcOrderExchangeViewModel req);

        Task<GetExtenalOrderExchangeAPI22> TestApi22(EcOrderExchangeView form);
    }
}
