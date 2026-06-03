using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.PaymentsClubPago
{
    public class BaseResponse
    {
        public int Codigo { get; set; }
        public string Mensaje { get; set; }
    
        public int Transaccion { get; set; }
        
    }
}