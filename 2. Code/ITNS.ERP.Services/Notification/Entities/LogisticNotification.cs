using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Services.Notification.Entities
{
    class LogisticNotification
    {
        [NotificationEmailField("POFolio")]
        public string POFolio { get; set; }
          
        [NotificationEmailField("Url")]
        public string Url { get; set; }
        

        public LogisticNotification(Logistic r)
        {  
            this.Url = r.Id+"";
            this.POFolio = r.PurchaseOrder.Folio+"";
        }

        public LogisticNotification() { }
    }
    class LogisticBuyerNotification
    {
        [NotificationEmailField("POFolio")]
        public string POFolio { get; set; }

        [NotificationEmailField("Buyer")]
        public string Buyer { get; set; }

        [NotificationEmailField("Provider")]
        public string Provider { get; set; }

        [NotificationEmailField("Custumer")]
        public string Custumer { get; set; }

        [NotificationEmailField("Product")]
        public string Product { get; set; }

        [NotificationEmailField("Incoterm")]
        public string Incoterm { get; set; }

        [NotificationEmailField("ETA")]
        public string ETA { get; set; }

        [NotificationEmailField("DateOV")]
        public string DateOV { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }


        public LogisticBuyerNotification(Logistic r)
        { 
            this.POFolio = r.PurchaseOrder.Folio + "";
            this.Company = r.PurchaseOrder.Company.LegalName;
            if (r.Buyers != null)
                Buyer = r.Buyers.Name;
            this.Provider = r.PurchaseOrder.Provider.Name;
            this.Incoterm = r.PurchaseOrder.Incoterm==null?"": r.PurchaseOrder.Incoterm.Name;
            this.ETA = r.ETA==null?"": r.ETA.Value.ToShortDateString();
            var Sale = r.PurchaseOrder.Sale.FirstOrDefault();
            if (Sale != null)
            {
                this.Custumer = Sale.Customer.Name;
                this.DateOV = Sale.CommitmentDate.ToShortDateString();
            }
            else
            {
                this.Custumer = "";
                this.DateOV = ""; 
            }
        }

        public LogisticBuyerNotification() { }
    }
}
