using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class PrivilegeDetail : EntityBase
    {
        public long FunctionDetailId { get; set; }

        public FunctionDetail FunctionDetail { get; set; }

        public long RoleId { get; set; }

        public Role Role { get; set; }

        public long LatestUpdatedById { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }
}
