using ITNS.ERP.Web.ViewModels.Catalog.Manifiesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleManifiestoDiscountVM
    {
        public int Id { get; set; }
        public int? CustomerDiscountId { get; set; }
        public int? Cat_DiscountId { get; set; }
        public string Cat_Discount { get; set; }
        public bool Percentage { get; set; }
        public decimal? Value { get; set; }
        public SaleManifiestoDiscountVM(Model.CustomerDiscountItems i) {
            
            this.CustomerDiscountId = i.Id;
            this.Cat_Discount = i.Discounts.Name;
            this.Cat_DiscountId = i.Cat_DiscountId_FK;
            this.Percentage = i.Percentage;
            this.Value = i.Value;
        }
        public SaleManifiestoDiscountVM(Model.Sale_ManifiestoDiscountItems i)
        {

            this.Id = i.Id;
            this.Cat_Discount = i.Discounts.Name;
            this.Cat_DiscountId = i.Cat_DiscountId_FK;
            this.Percentage = i.Percentage;
            this.Value = i.Value;
        }
        
        public SaleManifiestoDiscountVM() { }
    }
}