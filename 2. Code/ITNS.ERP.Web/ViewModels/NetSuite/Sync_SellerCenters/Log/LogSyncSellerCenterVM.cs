using ITNS.ERP.Web.ViewModels.NetSuite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sale.Sync_SellerCenters.Log
{
    public class LogSyncSellerCenterVM
    {
        public int? Cat_CompanyId { get; set; }
        public int? Cat_SellerCenterId { get; set; }
        public string OrderFolio { get; set; }
        public bool AddModify { get; set; }//Add=true Modifi=false
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }

        public List<LogSyncSellerCenterItemVM> Items { get; set; }

        public LogSyncSellerCenterVM(SaleFullIFields vm, int SellerCenterId, bool Add,bool OperationSuccessful, string error)
        {
            this.Cat_CompanyId = vm.CompanyId;
            this.Cat_SellerCenterId = SellerCenterId;
            this.OrderFolio = vm.PurchaseOrderCustomer;
            this.AddModify = Add;
            this.OperationSuccessful = OperationSuccessful;
            this.Comments = error;


            if (vm.ItemsFull != null)
            {
                List<LogSyncSellerCenterItemVM> lst_ItemLog = new List<LogSyncSellerCenterItemVM>();
                foreach (var item in vm.ItemsFull)
                {
                    lst_ItemLog.Add(new LogSyncSellerCenterItemVM(
                        item, OperationSuccessful
                        ));
                }

                this.Items = lst_ItemLog;
            }
        }

        public LogSyncSellerCenterVM() 
        {
        
        
        }
    }
}