using ITNS.ERP.Model;
using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Production.ProductionData
{
    public class ProductionDataArticleVM
    {
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public int? ProviderId { get; set; }
        public string Provider { get; set; }
        public string UM { get; set; }
        public decimal? Quantity { get; set; }
        public string ArticleCode { get; set; }
        public string Code { get; set; }
        public int? Index { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? Total_Cost { get; set; }

        public ProductionDataArticleVM(ProductionDataArticle pda)
        {
            this.ArticleId = pda.Car_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", pda.Article.Code, pda.Article.Name);
            this.UM = pda.Article.UnitOfMeasure.Code;
            this.ProviderId = pda.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} - {1}", pda.Provider.Code, pda.Provider.Name);
            this.Quantity = pda.Quantity;
            this.UnitCost = pda.Article.AverageCost;
            this.Total_Cost = this.UnitCost * this.Quantity;
        }

        public ProductionDataArticleVM(ProductionData_HistoryArticle pdha)
        {
            this.ArticleId = pdha.Car_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", pdha.Article.Code, pdha.Article.Name);
            this.UM = pdha.Article.UnitOfMeasure.Code;
            this.ProviderId = pdha.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} - {1}", pdha.Provider.Code, pdha.Provider.Name);
            this.Quantity = pdha.Quantity;
        }

        public ProductionDataArticleVM() { }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Article)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.ArticleId)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.ProviderId)] = Resource.Provider,
                [MemberInfoGetting.GetMemberName(() => this.Provider)] = Resource.Provider,
                [MemberInfoGetting.GetMemberName(() => this.Quantity)] = Resource.Quantity
            };

            return Dic;
        }
    }
}