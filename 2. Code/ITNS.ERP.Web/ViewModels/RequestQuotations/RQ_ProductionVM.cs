using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_ProductionVM
    {
        public bool? ProcessingCapacity { get; set; }
        public bool? InstallationCapacity { get; set; }
        public int? EstimatedAmountForMonthlyDelivery { get; set; }
        public int? PartsHours { get; set; }
        public decimal? Time { get; set; }
        public bool? AgreeTypeTooling { get; set; }
        public bool? AgreeTypeMachinery { get; set; }
        public bool? Presentation { get; set; }
        public string ProductionObservation { get; set; }

        public List<RQ_ProductionProcessVM> ProductionProcessList { get; set; }

        public RQ_ProductionVM(RequestQuotation rq)
        {
            List<RQ_ProductionProcessVM> Processes = new List<RQ_ProductionProcessVM>();

            this.ProcessingCapacity = rq.RequestQuotationProduction?.ProcessingCapacity;
            this.InstallationCapacity = rq.RequestQuotationProduction?.InstallationCapacity;
            this.EstimatedAmountForMonthlyDelivery = rq.RequestQuotationProduction?.EstimatedAmountForMonthlyDelivery;
            this.PartsHours = rq.RequestQuotationProduction?.PartsHours;
            this.Time = rq.RequestQuotationProduction?.Time;
            this.AgreeTypeTooling = rq.RequestQuotationProduction?.TypeTooling;
            this.AgreeTypeMachinery = rq.RequestQuotationProduction?.TypeMachinery;
            this.Presentation = rq.RequestQuotationProduction?.Presentation;
            this.ProductionObservation = rq.RequestQuotationProduction?.Observation;

            if (rq.RQ_ProcessItem != null)
                foreach (var item in rq.RQ_ProcessItem)
                    Processes.Add(new RQ_ProductionProcessVM(item));
            this.ProductionProcessList = Processes.OrderBy(a => a.Order).ToList();
        }

        public RQ_ProductionVM(IEnumerable<RequestQuotationProcessItem> rqpi)
        {
            List<RQ_ProductionProcessVM> Processes = new List<RQ_ProductionProcessVM>();

            foreach (var item in rqpi)
                Processes.Add(new RQ_ProductionProcessVM(item));
            this.ProductionProcessList = Processes.OrderBy(a => a.Order).ToList();
        }

    public RQ_ProductionVM() { }
    }
}