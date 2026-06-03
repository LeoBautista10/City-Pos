using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class Ecommerce_Article_Classification1VM
    {
        public int itemId { get; set; }
        public string Atributo { get; set; }
        public decimal Existences { get; set; }
        public decimal Price { get; set; }
        public List<EcommerceArticleImageVM> Images { get; set; }

        public Ecommerce_Article_Classification1VM()
        {
            Images = new List<EcommerceArticleImageVM>();
        }

        public Ecommerce_Article_Classification1VM(
      Ecommerce_Article_Classification1 a,
      int? WarehousePriceList_Id)
        {
            this.itemId = a.Cat_ArticleId_FK;
            this.Atributo = a.Ecommerce_Classification_1.Name;
            this.Existences = a.Existence;

            var priceItem = a.Article.PriceListItems
                .FirstOrDefault(c => c.Cat_PriceListId_FK == WarehousePriceList_Id);

            this.Price = priceItem != null ? priceItem.Price : -1;

            var images = a.EcommerceArticle.EcommerceArticleImage?
                .Where(img =>
                    img.Active &&
                    img.Cat_ArticleOreiginalId_FK == a.Cat_ArticleId_FK
                );

            this.Images = images != null
                ? images.Select(img => new EcommerceArticleImageVM(img)).ToList()
                : new List<EcommerceArticleImageVM>();
        }

    }

}