using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ExternalConnection:CommonCat
    {
        public ExternalConnection()
        {
            this.ArticleSellerCenter = new HashSet<ArticleSellerCenter>();
            this.LogSyncSellerCenter = new HashSet<LogSyncSellerCenter>();
            this.CustomerShipTo = new HashSet<CustomerShipTo>();
            this.RetailTypeSale = new HashSet<RetailTypeSale>();
        }
        public string  Url { get; set; }
        public string PublicKey { get; set; } //Client ID || User ID || Public Key
        public string PrivateKey { get; set; }//Secret Id || Api key || Private Key
        public int? CustomerId_FK { get; set; }
        public DateTime? LastSynchronization { get; set; }

        public string ApiCode { get; set; }
        public string Operator { get; set; }

        public virtual Company Company { get; set; }
        public virtual ICollection<ArticleSellerCenter> ArticleSellerCenter { get; set; }
        
        public virtual Customer Customer { get; set; }
        public virtual ICollection<CustomerShipTo> CustomerShipTo { get; set; }
        public virtual ICollection<LogSyncSellerCenter> LogSyncSellerCenter { get; set; }
        public virtual ICollection<RetailTypeSale> RetailTypeSale { get; set; }
    }
}
