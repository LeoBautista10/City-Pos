using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class ResponseOrderPaymentCardVM
    {
        public int Amount { get; set; }
        public string id { get; set; }
        public CkCard_CheckoutVM checkout { get; set; }


    }
    public class CkCard_CheckoutVM
    {
        public string id { get; set; }
        public long expires_at { get; set; }

    }




}
