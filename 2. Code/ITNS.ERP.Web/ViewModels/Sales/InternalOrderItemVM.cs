using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class InternalOrderItemVM
    {
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public string UM { get; set; }
        public int? UMId { get; set; }
        public DateTime? RequiredDate { get; set; }
        public decimal? Quantity { get; set; }
        public string Comments { get; set; }


        public InternalOrderItemVM(SaleItem si)
        {
            this.ArticleId = si.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                ,si.Article.Code
                ,si.Article.Name
                );
            this.UMId = si.Cat_UnitOfMeasureId_FK;
            this.UM = string.Format("{0} | {1}"
                ,si.UnitOfMeasure.Code
                ,si.UnitOfMeasure.Name
                );
            this.RequiredDate = si.RequiredDate;
            this.Quantity = si.Quantity;
            this.Comments = si.Comments;
        }

        public InternalOrderItemVM() {}
    }
}