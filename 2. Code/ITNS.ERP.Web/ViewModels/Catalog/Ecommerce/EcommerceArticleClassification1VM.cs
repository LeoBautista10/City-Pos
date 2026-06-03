using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class EcommerceArticleClassification1VM
    {
        public int Cat_ArticleId_FK { get; set; }
        public int Cat_Classification_1Id_FK { get; set; }
        public string ClassificationName { get; set; }
        public decimal Existence { get; set; }
        public int? VariantId { get; set; }
        public EcommerceArticleClassification1VM()
        {

        }

        public EcommerceArticleClassification1VM(Ecommerce_Article_Classification1 a)
        {
            this.Cat_ArticleId_FK = a.Cat_ArticleId_FK;
            this.Cat_Classification_1Id_FK = a.Cat_Classification_1Id_FK;
            this.ClassificationName = a.Ecommerce_Classification_1.Name;
            this.Existence = a.Existence;
            this.VariantId=a.Ecommerce_Cat_ArticleId_FK;

        }

    }
}