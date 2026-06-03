using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderFilesVM
    {
        public int Id { get; set; }
        public int PO_PurchaseOrderId { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }

        public PurchaseOrderFilesVM(PurchaseOrderFile file) 
        {
            this.Id = file.Id;
            this.PO_PurchaseOrderId = file.PO_PurchaseOrderId_FK;
            this.Name = file.Name;
            this.Comments = file.Comments;
        }
        public PurchaseOrderFilesVM() { }

    }
}