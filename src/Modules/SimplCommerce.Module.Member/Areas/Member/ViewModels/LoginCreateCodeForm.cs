using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Xml.Linq;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class LoginCreateCodeForm
    {
        public string Account { get; set; }

        public string Hash { get; set; }

        public string SessId { get; set; }

        public string CheckCode { get; set; }
    }
}
