using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.CaseList.Models
{
    public class NonEcSource : Entity
    {
        public string SourceName { get; set; }

        public string Remark { get; set; }

        public long CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public long LatestUpdatedById { get; set; }

        public DateTime LatestUpdatedOn { get; set; }

        public User CreatedBy { get; set; }

        public User LatestUpdatedBy { get; set; }
     }
}
