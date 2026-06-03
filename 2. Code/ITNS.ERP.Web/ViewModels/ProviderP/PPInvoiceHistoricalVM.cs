using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class PPInvoiceHistoricalVM
    {
        public PPInvoiceHistoricalVM()
        { }

        public string User { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
        public string CreateDate { get; set; }

        public PPInvoiceHistoricalVM(PPInvoiceHistorical pih)
        {
            this.User = pih.User.FullName;
            this.Comment = pih.Comments;
            this.Status = pih.PPInvoiceStatus.Name;
            this.CreateDate = pih.Created_Date.ToString();
        }

        public PPInvoiceHistoricalVM(PackingBoxLog pih)
        {
            this.User = pih.User.FullName;
            this.Comment = pih.Comments;
            this.Status = pih.PackingBoxStatus.Name;
            this.CreateDate = pih.Created_Date.ToString();
        }
    }
}