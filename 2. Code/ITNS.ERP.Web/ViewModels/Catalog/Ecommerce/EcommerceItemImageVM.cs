using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class EcommerceItemImageVM
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public string ImageUrl { get; set; }
        public int? VariantId { get; set; }

        public EcommerceItemImageVM(EcommerceArticleImage a) 
        {
            this.Id = a.Id;
            this.ArticleId = a.Ecommerce_Cat_ArticleId_FK;
            this.NameFile = a.NameFile;
            this.Active = a.Active;
            this.VariantId = 9410;
        }
        public EcommerceItemImageVM() { }
    }
}