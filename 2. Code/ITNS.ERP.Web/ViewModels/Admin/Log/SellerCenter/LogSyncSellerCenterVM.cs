using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Admin.Log.SellerCenter
{
    public class LogSyncSellerCenterVM
    {
        public int? Cat_CompanyId { get; set; }
        public int? Cat_SellerCenterId { get; set; }
        public string SellerCenter { get; set; }
        public string OrderFolio { get; set; }
        public bool AddModify { get; set; }//Add=true Modifi=false
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }

        public List<LogSyncSellerCenterItemVM> Items { get; set; }

        public LogSyncSellerCenterVM(Model.LogSyncSellerCenter log)
        {
            this.Cat_CompanyId = log.Cat_CompanyId_FK;
            this.Cat_SellerCenterId = log.Cat_SellerCenterId_FK;
            this.SellerCenter = log.ExternalConnection?.Name;
            this.OrderFolio = log.OrderFolio;
            this.AddModify = log.AddModify;
            this.OperationSuccessful = log.OperationSuccessful;
            this.Comments = log.Comments;

            if (log.LogSyncSellerCenterItem != null)
            {
                List<LogSyncSellerCenterItemVM> list_temp = new List<LogSyncSellerCenterItemVM>();
                foreach(var item in log.LogSyncSellerCenterItem)
                    list_temp.Add(new LogSyncSellerCenterItemVM(item));

                this.Items = list_temp;
            }
        }

        public LogSyncSellerCenterVM()
        {

        }
    }
}