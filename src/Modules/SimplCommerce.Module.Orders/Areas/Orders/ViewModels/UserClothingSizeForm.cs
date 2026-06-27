using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class UserClothingSizeForm
    {
        public DateTime latestUpdateOn { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string Shoe { get; set; }
        public decimal Head { get; set; }
        public decimal Neck { get; set; }
        public decimal Sleeve { get; set; }
        public decimal Waist { get; set; }
        public decimal Hip { get; set; }
        public decimal Thigh { get; set; }
        public decimal Inseam { get; set; }
    }
}
