using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticleSellerCenterVM
    {
        public int? Id { get; set; }
        public string SKU { get; set; }
        public int? SellerCenterId { get; set; }
        public int? ArticleId { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public int? Gift_ArticleId { get; set; }//Fk to Item qith Gift=true
        public bool? Active { get; set; }
        

        public ArticleSellerCenterVM(Model.ArticleSellerCenter c)
        {
            this.Id = c.Id;
            this.SKU = c.SKU;
            this.SellerCenterId = c.SellerCenterId_FK;
            this.ArticleId = c.ArticleId_Fk;
            this.Description = c.Description;
            this.Price = c.Price;
            this.Active = c.Active;
            this.Gift_ArticleId = c.Gift_ArticleId_FK;

        }
        public ArticleSellerCenterVM() { }

    }
}