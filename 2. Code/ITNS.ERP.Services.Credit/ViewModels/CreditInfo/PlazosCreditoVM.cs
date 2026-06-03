using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CreditInfo
{
    public class PlazosCreditoVM
    {
        public int SemanasPlazo { get; set; }
        public double PagoSemanal { get; set; }
        public double Capital { get; set; }
        public double Interes { get; set; }
        public double TotalCredito { get; set; }

    }
}
