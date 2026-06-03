using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Web.ViewModels.Catalog.Manifiesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Manifiesto
{
    public static class CustomerDiscountEntities
    {
        public static void AddCustomerDiscount(this CustomerDiscount Cd, CustomerDiscountsVM vm, bool Create, int UserId)
        {
            Cd.Name = vm.Name;
            Cd.Cat_CustomerId_FK = vm.Cat_CustomerId.Value;
            Cd.Active = vm.Active;
            Cd.ApplyTo = vm.ApplyTo.Value;
            

            ICollection<CustomerDiscountItems> Items = new List<CustomerDiscountItems>();

            vm.ItemsDiscount.ForEach(item => Items.Add(new CustomerDiscountItems()
            {
                Cat_DiscountId_FK = item.Cat_DiscountId.Value,
                Percentage = item.Percentage,
                Value = item.Value.Value,
                Created_Date=DateTime.Now,
                Created_User=UserId
            }));

            Cd.CustomerDiscountItems = Items;

            if (Create)
            {
                Cd.Created_User = UserId;
                Cd.Created_Date = DateTime.Now;
            }
            else
            {
                Cd.Modified_Date = DateTime.Now;
                Cd.Modified_User = UserId;
            }

        
        }
    }
}