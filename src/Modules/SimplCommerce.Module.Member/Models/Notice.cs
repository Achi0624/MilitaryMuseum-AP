using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Models
{
    public class Notice : EntityBase
    {
        public string Type { get; set; }

        public string Name { get; set; }

        public string Content { get; set; }

        public bool IsPublished { get; set; }

        public DateTime? PublishedOn { get; set; }

        public string Version { get; set; }

        public DateTime VersionDate { get; set; }

        public long? CreatedById { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public int Sort { get; set; }
    }
}
