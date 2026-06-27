using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class UserHashHistory : IEntityWithTypedId<long>
    {
        public UserHashHistory() 
        {
            CreatedOn = DateTime.Now;
        }

        public long Id { get; set; }

        public long UserId { get; set; }

        public virtual User User { get; set; }

        public string PasswordHash { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime ExpiredDate { get; set; }
    }
}
