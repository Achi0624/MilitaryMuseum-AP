using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class Catalog_Menu : EntityBase
    {
        [StringLength(256)]
        public string MenuName { get; set; }

        public int MenuLevel { get; set; }

        public long? ParentMenuId { get; set; }

        [StringLength(256)]
        public string MenuType { get; set; }

        public bool IsPublished { get; set; }

        public long? CreatedById { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public Catalog_Menu ParentMenu { get; set; }

        public string ImageName { get; set; }

        public string ImageUrl { get; set; }

        public int MenuRank { get; set; }

        public bool IsAvailable { get; set; }

        public IList<Catalog_Menu> Children { get; set; } = new List<Catalog_Menu>();
    }
}
