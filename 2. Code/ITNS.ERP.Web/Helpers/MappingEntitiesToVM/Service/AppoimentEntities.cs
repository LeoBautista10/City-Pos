using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class AppoimentEntities
    {
        public static void UpdateAppoiment(this Appoiment mi, AppoimentVM vm, int UserId, int CompanyId, bool Create)
        {
            mi.NameCustomer = vm.Item.Select(x => x.NameCustomer).FirstOrDefault();
            mi.Phone= vm.Item.Select(x => x.Phone).FirstOrDefault();
            mi.Email = vm.Item.Select(x => x.Email).FirstOrDefault();
            mi.Direction = vm.Item.Select(x => x.Ubication).FirstOrDefault();
            mi.Date = vm.Date;

            ICollection<Appoiment_Folios> Items = new List<Appoiment_Folios>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                {
                    if (item.Id == null || vm.Id == null)
                    {
                        Appoiment_Folios _item = new Appoiment_Folios()
                        {
                            AppoimentId_Fk = mi.Id,
                            FoliosId_Fk=item.Id.Value,
                            Ubication = mi.Direction,
                            Created_User = UserId,
                            Created_Date = DateTime.Now
                        };
                        mi.Appoiment_Folios.Add(_item);
                    }


                }
            }


            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.CompanyId_Fk = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
    }
}