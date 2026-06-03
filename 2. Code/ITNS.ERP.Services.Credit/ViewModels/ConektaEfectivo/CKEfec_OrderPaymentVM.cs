using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo
{
    public class CKEfec_OrderPaymentVM
    {
        public string Referencia { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencim { get; set; }
    }
}
