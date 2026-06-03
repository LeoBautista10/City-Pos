using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_PlanningMaterialVM
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? CalculationOfMaterial { get; set; }

        public RQ_PlanningMaterialVM(RequestQuotationPurchasesItems rqpi)
        {
            this.Id = rqpi.Id;
            this.ArticleId = rqpi.RQ_MaterialID_FK;
            this.ArticleCode = string.Format("{0} | {1}", rqpi.Article.Code, rqpi.Article.Name);
            this.UnitOfMeasure = rqpi.Article.UnitOfMeasure.Code;
            this.CalculationOfMaterial = rqpi.CalculationOfMaterial;
        }

        public RQ_PlanningMaterialVM() { }
    }
}