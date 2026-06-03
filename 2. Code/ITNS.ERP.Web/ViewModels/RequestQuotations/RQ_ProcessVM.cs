using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_ProcessVM
    {
        public bool? ProcessType { get; set; }
        public bool? ToolingType { get; set; }
        public bool? Tolerance { get; set; }
        public bool? CompleteDraw { get; set; }
        public bool? RecivedSample { get; set; }
        public bool? MeasurementEquip { get; set; }
        public int? Cavities { get; set; }
        public decimal? PiecesPerPresentation { get; set; }
        public string Observation { get; set; }
        public List<RQ_ProcessItemVM> ProcessItem { get; set; }

        public RQ_ProcessVM(RequestQuotation rq)
        {
            this.ProcessType = rq.RequestQuotationProcess.ProcessType;
            this.ToolingType = rq.RequestQuotationProcess.ToolingType;
            this.Tolerance = rq.RequestQuotationProcess.Tolerance;
            this.CompleteDraw = rq.RequestQuotationProcess.CompleteDraw;
            this.RecivedSample = rq.RequestQuotationProcess.RecivedSample;
            this.MeasurementEquip = rq.RequestQuotationProcess.MeasurementEquip;
            this.PiecesPerPresentation = rq.RequestQuotationProcess.PiecesPerPresentation;
            this.Observation = rq.RequestQuotationProcess.Observation;
            this.Cavities = rq.RequestQuotationProcess.Cavities;

            List<RQ_ProcessItemVM> ProcessItem = new List<RQ_ProcessItemVM>();
            if (rq.RQ_ProcessItem != null)
                foreach (var item in rq.RQ_ProcessItem)
                    ProcessItem.Add(new RQ_ProcessItemVM(item));
            this.ProcessItem = ProcessItem;
        }

        public RQ_ProcessVM() { }
    }
}