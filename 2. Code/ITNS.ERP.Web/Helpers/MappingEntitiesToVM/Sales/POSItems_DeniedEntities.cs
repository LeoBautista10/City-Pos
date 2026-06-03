
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ITNS.ERP.Web.Helpers
{
    public static class POSItems_DeniedEntities
    {
        public static void NewItemDenied(this POSItems_Denied p, POSItems_DeniedVM vm,int? CustomerId, int UserId, bool create, int CompanyId )
        {
            p.Cat_ItemId_FK = vm.Cat_ItemId;
            p.Cat_CustomerId_FK = CustomerId;
            p.Code = vm.Code;
            p.Name = vm.Name;
            p.Observation = vm.Observation;
            p.Quantity = vm.Quantity;
            p.Price = vm.Price;
            p.ProductLine = vm.ProductLine;
            p.Category = vm.Category;
            p.Cat_BrandId_Fk = vm.Cat_BrandId;
            p.Model = vm.Model;
            p.Description = vm.Description;
            p.Cat_WarehouseId_FK = vm.Cat_WarehouseId;
            p.Cat_CompanyId_FK = CompanyId;
            p.Atributo_Cat_Classification1Id_FK = vm.Atributo_CatC1_Id;
            p.Cat_SubGroupId_FK = vm.Cat_SubGrupoId;
            p.Cat_ThirdGroupId_FK = vm.Cat_ThirdgrupoId;
            p.Model_Cat_Classification4Id_FK = vm.Model_CatC4_Id;


            if (create)
            {
                p.Created_User = UserId;
                p.Created_Date = DateTime.Now;
            }
            else
            {
                p.Modified_User = UserId;
                p.Modified_Date = DateTime.Now;
            }
        }
    }
}