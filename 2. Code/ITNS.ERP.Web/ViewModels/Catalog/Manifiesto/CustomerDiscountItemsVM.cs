using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Manifiesto
{
    public class CustomerDiscountItemsVM
    {
        public int? Id { get; set; }
        public int? Cat_CustomerDiscountId { get; set; }
        public int? Cat_DiscountId { get; set; }
        public bool Percentage { get; set; }
        public decimal? Value { get; set; }

        public CustomerDiscountItemsVM(Model.CustomerDiscountItems i) {
            this.Id = i.Id;
            this.Cat_CustomerDiscountId = i.Cat_CustomerDiscountId_FK;
            this.Cat_DiscountId = i.Cat_DiscountId_FK;
            this.Percentage = i.Percentage;
            this.Value = i.Value;
        }

        public CustomerDiscountItemsVM() { }

    }


}