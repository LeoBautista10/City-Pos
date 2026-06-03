using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticleCustumerVM
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public int CustomerId { get; set; }
        public string Customer { get; set; }
        public int CurrencyId { get; set; }
        public string Currency { get; set; }
        public int ArticlePriceId { get; set; }
        public string ArticlePrice { get; set; }
        public decimal Price { get; set; }


        public ArticleCustumerVM(ArticleCustomer ac)
        {
            this.Id = ac.Id;
            this.ArticleId = ac.ArticlePrice.Cat_ArticleId_FK; ;
            this.Article = string.Format("{0} | {1} | {2}", ac.ArticlePrice.Article.Code, ac.ArticlePrice.Article.Name, ac.ArticlePrice.Article.UnitOfMeasure.Code);
            this.CustomerId = ac.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", ac.Customer.Code, ac.Customer.Name);
            this.CurrencyId = ac.ArticlePrice.Cat_CurrencyId_FK.Value;
            this.Currency = string.Format("{0} | {1}", ac.ArticlePrice.Currency.Code, ac.ArticlePrice.Currency.Name);
            this.ArticlePriceId = ac.Cat_ArticlePriceId_FK;
            this.ArticlePrice = ac.ArticlePrice.Name;
            this.Price = ac.ArticlePrice.Price.Value;
        }

        public ArticleCustumerVM() { }
    }
}