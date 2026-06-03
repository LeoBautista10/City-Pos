using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class PurchaseOrderFilesEntities
    {
        public static void AddPurchaseOrder(this PurchaseOrderFile po, int PO_Id,string Name, string Observations, int UserId)
        {
            po.Name = Name;
            po.Comments = Observations;
            po.PO_PurchaseOrderId_FK = PO_Id;
            po.Created_User = UserId;
            po.Created_Date = DateTime.Now;
        }
    }
}