using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ComponentArticleVM
    {
        public ComponentArticleVM() { }
        public int? ArticleId { get; set; }
        public string Article { get; set; } 
        public string UM { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Cost { get; set; }
        public string ArticleCode { get; set; } 
        public int? Index { get; set; } 
        public ComponentArticleVM(ArticleComponent AC)
        {
            ArticleId = AC.Soon_ArticleId_FK;
            Article = AC.SoonArticle.Name;
            UM = AC.SoonArticle.UnitOfMeasure.Code;
            Quantity = AC.Quantity;
            Cost = AC.SoonArticle.AverageCost;
            ArticleCode = AC.SoonArticle.Code;
        }
    }
}