
namespace ITNS.ERP.Model
{
    public class RequestQuotationPlanning:CommonTableTracking
    {
        public RequestQuotationPlanning() { }

        public int RequestQuotationId_FK { get; set; }
        public int SamplesTE { get; set; }
        public int ProductionTE { get; set; }
        public int CalculationOfMaterial { get; set; }
        public string Observation { get; set; }

        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
