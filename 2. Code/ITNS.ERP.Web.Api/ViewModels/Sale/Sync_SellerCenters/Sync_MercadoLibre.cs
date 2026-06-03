using ITNS.ERP.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sync_MercadoLibre : B_Sync_SellerCenters
    {
        public override string Url { get; set; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }

        public Sync_MercadoLibre(string Url, string PrivateKey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(PrivateKey);
            this.PublicKey = PublicKey;
        }

        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            throw new NotImplementedException();
        }
        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {
            throw new NotImplementedException();
        }

       
    }
}