using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class DocumentWarehouseItemVM
    {
        public int Id { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public decimal? Quantity { get; set; }
        public string Observations { get; set; }
        public decimal? ToleranceA { get; set; }
        public decimal? ToleranceB { get; set; }

        public DocumentWarehouseItemVM(DocumentWarehouseItem dwi)
        {
            this.Id = dwi.Id;
            this.ArticleId = dwi.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1} | {2}", dwi.Article.Code, dwi.Article.Name, dwi.Article.UnitOfMeasure.Code);
            this.Quantity = dwi.Quantity;
            this.Observations = dwi.Observations;
            this.ToleranceA = dwi.ToleranceA;
            this.ToleranceB = dwi.ToleranceB;
        }

        public DocumentWarehouseItemVM() { }
    }
}