using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_PurchaseMaterialVM
    {
        public int MaterialId { get; set; }
        public string MaterialCode { get; set; }
        public string UnitofMeasure { get; set; }
        public int AssignedProviderId { get; set; }
        public string AssignedProvider { get; set; }
        public decimal? CostFreeOnBoard { get; set; }
        public decimal? CostFreeOnBoardUsa { get; set; }
        public decimal? AmountQuoted { get; set; }
        public int? DeliveryTime { get; set; }
        public int? SampleDeliveryTime { get; set; }
        public decimal? CostFree { get; set; }

        public RQ_PurchaseMaterialVM(RequestQuotationPurchasesItems rqpi,decimal? typeChange)
        {
            this.MaterialCode = string.Format("{0} | {1}", rqpi.Article.Code, rqpi.Article.Name);
            this.UnitofMeasure = string.Format("{0} | {1}",rqpi.Article.UnitOfMeasure.Code, rqpi.Article.UnitOfMeasure.Name);
            this.AssignedProvider = string.Format("{0} | {1}", rqpi.Provider.Code, rqpi.Provider.Name);
            this.CostFreeOnBoard = rqpi.CostFreeOnBoard;
            this.CostFreeOnBoardUsa = rqpi.CostFreeOnBoard / (decimal)typeChange;
            this.AmountQuoted = rqpi.AmountQuoted;
            this.DeliveryTime = rqpi.DeliveryTime;
            this.SampleDeliveryTime = rqpi.SampleDeliveryTime;
            this.CostFree = rqpi.CostFree;
        }

        public RQ_PurchaseMaterialVM() { }
    }
}