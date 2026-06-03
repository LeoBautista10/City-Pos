using ITNS.ERP.Model;
using ITNS.ERP.Services.ReportsServices.Entities.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class EcommerceEntities
    {
        public static void UpdateArticleEcommerce(this Ecommerce_Cat_Article a, EcommerceItemVM vm, int CompanyId, int UserId, bool New)
        {
            a.Cat_CompanyId_FK = CompanyId;
            a.Name = vm.Name;
            a.NameUS = vm.NameUS;
            a.Description = vm.Description;
            a.DescriptionUS = vm.DescriptionUS;
            a.Active = vm.Active;
            if (New)
            {
                a.Code = vm.Code;
                a.Created_User = UserId;
                a.Created_Date = DateTime.Now;
            }
            else
            {
                if (vm.CodeAutogenerate == false)
                    a.Code = vm.Code;

                a.Modified_User = UserId;
                a.Modified_Date = DateTime.Now;
            }

            a.Ecommerce_Cat_ThirdGroupId_FK = vm.ThirdgroupId;
            a.Ecommerce_Cat_SubGroupId_FK = vm.SubgroupId.Value;
            a.Ecommerce_Cat_Classification_1Id_FK = vm.Classification_1;
            a.Ecommerce_Cat_Classification_2Id_FK = vm.Classification_2;
            a.Ecommerce_Cat_Classification_3Id_FK = vm.Classification_3;
            a.Ecommerce_Cat_Classification_4Id_FK = vm.Classification_4;
            a.Ecommerce_Cat_Classification_5Id_FK = vm.Classification_5;
            a.Ecommerce_Cat_Classification_6Id_FK = vm.Classification_6;
            a.Ecommerce_Cat_Classification_7Id_FK = vm.Classification_7;
            a.Ecommerce_Cat_Classification_8Id_FK = vm.Classification_8;
            a.Ecommerce_Cat_Classification_9Id_FK = vm.Classification_9;
            a.Ecommerce_Cat_Classification_10Id_FK = vm.Classification_10;
            a.Ecommerce_Cat_Classification_11Id_FK = vm.Classification_11;
            a.Ecommerce_Cat_Classification_12Id_FK = vm.Classification_12;
            a.Ecommerce_Cat_Classification_13Id_FK = vm.Classification_13;
            a.Ecommerce_Cat_Classification_14Id_FK = vm.Classification_14;
            a.Ecommerce_Cat_Classification_15Id_FK = vm.Classification_15;

           
        }

    }
}