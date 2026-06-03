using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TranformationMaterials
{
    public static class TransformationMaterials
    {
        public static void UpdateTransformationMaterials(this TransformationMaterial m, TransformationMaterialVM vm,int companyId , int UserId, bool Create)
        {

            m.Folio = vm.Folio;
            m.WarehouseId_FK = vm.WarehouseId.Value;
            m.Cat_CompanyId_FK = companyId;

            m.Comments = vm.Comments;

            if (Create)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserId;
                m.Modified_Date = DateTime.Now;
            }


        }
    }
}