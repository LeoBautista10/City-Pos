using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Admin.Log.SellerCenter
{
    public class LogSyncSellerCenterItemVM
    {
        public int LogSellerCenterId { get; set; }
        public string OrderItemId { get; set; }//FolioOrder Item seller center
        public string SKU { get; set; } // SKU seller center
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }
        public DateTime CreateDate { get; set; }
        public LogSyncSellerCenterItemVM(Model.LogSyncSellerCenterItem i) {
            this.LogSellerCenterId = i.LogSellerCenterId_FK;
            this.OrderItemId = i.OrderItemId;
            this.SKU = i.SKU;
            this.OperationSuccessful = i.OperationSuccessful;
            this.Comments = i.Comments;
            this.CreateDate = i.Created_Date;
        }
        public LogSyncSellerCenterItemVM() { }
    }
}