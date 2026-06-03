
namespace ITNS.ERP.Model
{
    public class RequestQuotationProduction:CommonTableTracking
    {
        public RequestQuotationProduction() { }

        public int RQ_RequestQuotationId_FK { get; set; }

        public bool ProcessingCapacity { get; set; }
        public bool InstallationCapacity { get; set; }
        public int EstimatedAmountForMonthlyDelivery { get; set; }
        public int PartsHours { get; set; }
        public decimal Time { get; set; }
        public string Observation { get; set; }
        public bool TypeMachinery { get; set; }
        public bool TypeTooling { get; set; }
        public bool Presentation { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
