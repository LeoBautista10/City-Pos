using ITNS.ERP.Web.ViewModels.NetSuite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sale.Sync_SellerCenters.Log
{
    public class LogSyncSellerCenterItemVM
    {
        public int LogSellerCenterId { get; set; }
        public string OrderItemId { get; set; }//FolioOrder Item seller center
        public string SKU { get; set; } // SKU seller center
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }


        public LogSyncSellerCenterItemVM(SaleItemFullFields vm, bool OperationSuccessful)
        {
            this.OrderItemId=vm.Article;
            this.SKU=vm.Code;
            this.OperationSuccessful= OperationSuccessful;
            this.Comments = vm.Comments;

        }
        public LogSyncSellerCenterItemVM()
        {

        }
    }
}