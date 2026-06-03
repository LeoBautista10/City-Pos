using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_PlanningVM
    {
        public int? SamplesTE { get; set; }
        public int? ProductionTE { get; set; }
        public string PlanningObservation { get; set; }
        public int? CalculationOfMaterial { get; set; }
        public List<RQ_PlanningMaterialVM> RQ_PlanningMaterialList { get; set; }

        public RQ_PlanningVM(RequestQuotation rq)
        {
            List<RQ_PlanningMaterialVM> Material = new List<RQ_PlanningMaterialVM>();

            this.SamplesTE = rq.RequestQuotationPlanning.SamplesTE;
            this.ProductionTE = rq.RequestQuotationPlanning.ProductionTE;
            this.CalculationOfMaterial = rq.RequestQuotationPlanning.CalculationOfMaterial;
            this.PlanningObservation = rq.RequestQuotationPlanning.Observation;

            if (rq.RQ_PurchasesItem != null)
                foreach (var item in rq.RQ_PurchasesItem)
                    Material.Add(new RQ_PlanningMaterialVM(item));

            this.RQ_PlanningMaterialList = Material;
        }

    public RQ_PlanningVM(IEnumerable<RequestQuotationPurchasesItems> rqpi)
    {
        List<RQ_PlanningMaterialVM> Material = new List<RQ_PlanningMaterialVM>();

        if (rqpi != null)
            foreach (var item in rqpi)
                Material.Add(new RQ_PlanningMaterialVM(item));

        this.RQ_PlanningMaterialList = Material;
    }

    public RQ_PlanningVM() { }
    }
}