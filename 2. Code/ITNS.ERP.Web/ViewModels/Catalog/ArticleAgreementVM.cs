using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticleAgreementVM
    {
        public int? Index { get; set; }
        public string Code { get; set; }
        public int? ProviderId { get; set; }
        public string Provider { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public decimal? Cost { get; set; }
        public bool Expire { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Active { get; set; }
        public string ArticleCode { get; set; }


        public ArticleAgreementVM(ArticleProviderAgreement ap)
        {
            this.ProviderId = ap.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}", ap.Provider.Code, ap.Provider.Name);
            this.CurrencyId = ap.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0} | {1}", ap.Currency.Code, ap.Currency.Name);
            this.Cost = ap.Cost;
            this.Expire = ap.Expire;
            this.StartDate = ap.StartDate;
            this.EndDate = ap.EndDate;
            this.Active = ap.Active;
        }

        public ArticleAgreementVM() { }

        public IDictionary<string, string> GetUtility()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.ProviderId)] = Resource.Provider,
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.Cost)] = Resource.UnitCost,
                [MemberInfoGetting.GetMemberName(() => this.Expire)] = Resource.Expires,
                [MemberInfoGetting.GetMemberName(() => this.StartDate)] = Resource.DateStart,
                [MemberInfoGetting.GetMemberName(() => this.EndDate)] = Resource.DateEnd
            };

            return Dic;
        }
    }
}