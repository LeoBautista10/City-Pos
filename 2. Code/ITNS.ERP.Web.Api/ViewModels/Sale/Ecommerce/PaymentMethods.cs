using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Ecommerce
{
    public class PaymentMethods
    {
        public string PaymentMethod_Code { get; set; }
        public decimal? Amount { get; set; }
        public string Reference { get; set; }
        public PaymentMethods() { }
    }
}