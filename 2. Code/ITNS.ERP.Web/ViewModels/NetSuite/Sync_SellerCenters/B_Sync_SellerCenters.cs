using ITNS.ERP.Web.ViewModels.NetSuite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sale.Sync_SellerCenters
{
   public abstract class B_Sync_SellerCenters
    {
        public abstract string Url { get; set; }
        public abstract string PrivateKey { get; set; }
        public abstract string PublicKey { get; set; }
        
        public abstract List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate);
        public abstract List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate);


    }
     
}