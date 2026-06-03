using ITNS.ERP.Model;
using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticlePriceVM
    {
        public int Id { get; set; }
        public int? CurrencyId { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public bool Active { get; set; }
        public string ArticleCode { get; set; }


        public ArticlePriceVM(ArticlePrice ap)
        {
            this.Id = ap.Id;
            this.CurrencyId = ap.Cat_CurrencyId_FK;
            this.Index = ap.Index;
            this.Name = ap.Name;
            this.Price = ap.Price;
            this.Active = ap.Active;
        }

        public ArticlePriceVM(int Index)
        {
            this.Id = -1;
            this.Index = Index;
            this.Name = Index.ToString();
            this.Price = 1;
            this.Active = false;
        }

        public ArticlePriceVM() { }

        public IDictionary<string, string> GetDataUtilities()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.Index)] = Resource.Index,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Price)] = Resource.Price,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active
            };

            return Dic;
        }
    }
}