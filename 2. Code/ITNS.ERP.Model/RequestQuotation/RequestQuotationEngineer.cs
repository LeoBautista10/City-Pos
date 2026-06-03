namespace ITNS.ERP.Model
{
    public class RequestQuotationEngineer : CommonTableTracking
    {
        public RequestQuotationEngineer() { }

        public int RQ_RequestQuotationId_FK { get; set; } 
        public bool TypeMaterial { get; set; }
        public bool TechnicalSpecification { get; set; }
        public decimal Cost { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
