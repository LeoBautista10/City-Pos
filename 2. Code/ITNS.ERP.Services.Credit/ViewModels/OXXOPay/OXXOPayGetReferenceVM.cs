using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.OXXOPay
{
    public class OXXOPayGetReferenceVM
    {
        public string Referencia { get; set; }
        public DateTime? FechaVencim { get; set; }
        public string OXXOPayCustomerId{ get; set; }

    }
}
