using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_EngineerVM
    {
        public int? RequestQuotationId_FK { get; set; }
        public bool? TypeMaterial { get; set; }
        public bool? TechnicalSpecification { get; set; }
        public decimal? Cost { get; set; }

        public RQ_EngineerVM(RequestQuotation rq)
        {
            this.TypeMaterial = rq.RequestQuotationEngineer.TypeMaterial;
            this.TechnicalSpecification = rq.RequestQuotationEngineer.TechnicalSpecification;
            this.Cost = rq.RequestQuotationEngineer.Cost;
        }

        public RQ_EngineerVM() { }
    }
}