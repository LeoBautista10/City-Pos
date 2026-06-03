using System;

namespace ITNS.ERP.Model
{
    public class ArticleProviderAgreement : CommonTableTrackingWithId
    {
        public ArticleProviderAgreement()
        {
        }

        public int Cat_ArticleId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public decimal Cost { get; set; }
        public bool Expire { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Active { get; set; }


        public virtual Article Article { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual Currency Currency { get; set; }
    }
}
