using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_PurchaseVM
    {
        public string PurchaseObservation { get; set; }
        public decimal? TC { get; set; }
        public List<RQ_PurchaseMaterialVM> RQ_PurchaseMaterial { get; set; }

        public RQ_PurchaseVM(RequestQuotation rq, decimal? typeChange)
        {
            List<RQ_PurchaseMaterialVM> PurchaseMaterial = new List<RQ_PurchaseMaterialVM>();

            this.PurchaseObservation = rq.RequestQuotationPurchase.Observation;

            if (rq.RQ_PurchasesItem != null)
                foreach (var item in rq.RQ_PurchasesItem)
                    PurchaseMaterial.Add(new RQ_PurchaseMaterialVM(item, typeChange));

            this.RQ_PurchaseMaterial = PurchaseMaterial;
            this.TC = rq.RequestQuotationPurchase.ExchangeRate;
        }

        public RQ_PurchaseVM() { }
    }
}