using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class Retail_Article_PayjoyModelVM
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string ArticleName { get; set; }
        public int? PayjoyModelId { get; set; }
        public string PayJoyModel { get; set; }

        public Retail_Article_PayjoyModelVM(Retail_Article_PayjoyModel rt)
        {
            this.Id = rt.Id;
            this.ArticleId = rt.Cat_ArticleId_FK;
            this.ArticleName = rt.Article.GetFullName_POS;
            this.PayjoyModelId = rt.Cat_Retail_PayjoyModelId_FK;
            this.PayJoyModel = rt.Retail_PayjoyModel.Code;

        }
    }
}