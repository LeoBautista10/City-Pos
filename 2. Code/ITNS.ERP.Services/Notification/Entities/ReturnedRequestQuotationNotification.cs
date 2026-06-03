

namespace ITNS.ERP.Services.Notification.Entities
{
    class ReturnedRequestQuotationNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }
        [NotificationEmailField("Department")]
        public string Department { get; set; }
        [NotificationEmailField("ReasonReturn")]
        public string ReasonReturn { get; set; }

        public ReturnedRequestQuotationNotification(Model.RequestQuotation rq)
        {
            this.User = rq.User.FullName;
            this.Folio = string.Format("{0}", rq.Folio);
            switch (rq.RequestQuotationStatus.Id)
            {
                case 3://Compras
                    this.Department = rq.RequestQuotationStatus.Name;
                    break;
                case 5://Ingenieria
                    this.Department = rq.RequestQuotationStatus.Name;
                    break;
                case 7://Produccion
                    this.Department = rq.RequestQuotationStatus.Name;
                    break;
                case 9://Planeacion
                    this.Department = rq.RequestQuotationStatus.Name;
                    break;
                case 11://Cotizador
                    this.Department = rq.RequestQuotationStatus.Name; //verificar con eduardo
                    break;
            }
            //this.ReasonReturn = <-- cuando ya esten los regresos continuar en esta parte
        }
    }
}
