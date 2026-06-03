using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Dashboard.Purchases
{
    public class DashboardPurchaseReception
    {
        public DashboardPurchaseReception() {
            PO = new List<PurchaseOrderArticleVM>();
            REC = new List<ReceptionForArticleVM>();
        }
        public List<PurchaseOrderArticleVM> PO { get; set; }
        public List<DashboardPR> PO_provider { get; set; }
        public List<DashboardPR> PO_artcile { get; set; }
        public List<ReceptionForArticleVM> REC { get; set; }
        public List<DashboardPR> REC_provider { get; set; }
        public List<DashboardPR> REC_artcile { get; set; }
    }

    public class DashboardPR
    {
        public DashboardPR() { }
        public string Name { get; set; }
        public decimal Value { get; set; }
    }
}