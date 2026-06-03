using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class LogItemVM
    {
        public int? LogId { get; set; }
        public string ItemId { get; set; }
        public string SKU { get; set; } // SKU seller center
        public string Series { get; set; }
        public string Extra1 { get; set; }
        public string Extra2 { get; set; }
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }
        public DateTime CreateDate { get; set; }

       public LogItemVM(Model.LogItem li)
        {
            this.LogId = li.Id;
            this.ItemId = li.ItemId;
            this.SKU = li.SKU;
            this.OperationSuccessful = li.OperationSuccessful;
            this.Comments = li.Comments;
            this.CreateDate = li.Created_Date;
        }
        public LogItemVM()
        {
        }
    }
}