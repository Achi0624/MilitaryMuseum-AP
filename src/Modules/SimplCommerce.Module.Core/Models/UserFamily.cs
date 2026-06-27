using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using Org.BouncyCastle.Bcpg;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class UserFamily : EntityBase
    {
        public long MilitaryUserId { get; set; }

        public long FamilyUserId { get; set; }

        public User FamilyUser { get; set; }

        public int Sort { get; set; }

        public string Phone { get; set; }

        public string Relationship { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public bool? IsDisplay { get; set; }

        public DateTimeOffset? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public long CreatedById { get; set; }

        public User CreatedBy { get; set; }
    }
}
