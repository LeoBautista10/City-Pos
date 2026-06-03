using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderAuthorizationVM
    {
        public string User { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        public string DateS { get; set; }
        public string Comments { get; set; }


        public PurchaseOrderAuthorizationVM(PurchaseOrderHistorical poh)
        {
            this.User = poh.User.FullName;
            this.Status = poh.Status ? Resource.Authorized+" "+ poh.Level : Resource.Rejected;

            switch (poh.Level)
            {
                case 0:
                    if (poh.PurchaseOrder.Quotation.Direct == true)
                        this.Status = Resource.PurchaseOrderDirectAuthorization;
                    else
                        this.Status = Resource.Edited;
                    break;
                case 4:
                    this.Status = Resource.PurchaseOrderChangeUnitCost;
                    break;
                case 5:
                    if (poh.PurchaseOrder.PurchaseOrderHistorical.Count == 1 && (poh.PurchaseOrder.Sys_PurchaseStatusId_FK == 24 || poh.PurchaseOrder.Sys_PurchaseStatusId_FK == 26))
                        this.Status = Resource.BornAuthorized ;
                    else
                        this.Status= Resource.DirectPurchase;
                    break;
                case 9:
                    this.Status = Resource.Cancelled;
                    break;
                case 10:
                    this.Status = Resource.Edit +" "+ Resource.Draft;
                    break;
                case 11:
                    this.Status = Resource.Draft;
                    break;
            }
            this.DateS = poh.Created_Date.ToString();
            this.Date = poh.Created_Date;
            this.Comments = poh.Comments;
        }

        public PurchaseOrderAuthorizationVM() { }
    }
}