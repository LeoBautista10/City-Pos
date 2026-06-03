using ITNS.ERP.Localization;
namespace ITNS.ERP.Services.Notification.Entities
{
    class DepartmentQuotationNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        [NotificationEmailField("DepartmentActually")]
        public string DepartmentActually { get; set; }

        [NotificationEmailField("Department")]
        public string Department { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public DepartmentQuotationNotification(Model.RequestQuotation rq, string DepartmentActually)
        {
            this.User = string.Format("{0}", rq.User.FullName);
            this.Folio = string.Format("{0}", rq.Folio);
            this.Company = rq.Company.LegalName;
            this.DepartmentActually = DepartmentActually;

            switch (rq.RequestQuotationStatus.Id)
            {
                case 2://VentasInicio --> Compras
                    this.Department = Resource.Purchases;
                    break;
                case 4://ComprasProcesando --> Ingenieria
                    this.Department = Resource.Engineer;
                    break;
                case 6://IngenieriaProcesando --> Proceso
                    this.Department = Resource.Process;
                    break;
                case 8://ProcesoProcesando --> Produccion
                    this.Department = Resource.Production;
                    break;
                case 10://ProduccionProcesando --> Planeacion
                    this.Department = Resource.Planning;
                    break;
                case 12://PlaneacionProcesando --> Cotizador
                    this.Department = Resource.Quoter;
                    break;
                case 14://CotizadorProcesando --> Ventas Final
                    this.Department = Resource.Sales + "-" + Resource.PendingAuthorization;
                   
                    break;
            }
        }

        public DepartmentQuotationNotification() { }
    }
}
