using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    [Table("Catalog_ProductHistory")]
    public class ProductHistory : EntityBase
    {

        public long ProductId { get; set; }

        public Product Product { get; set; }
        
        public string MaterialNumber { get; set; }

        public string Document { get; set; }
    }
}
