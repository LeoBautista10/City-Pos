using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Reestructura
{
    public class CreResultadoReestructuraVM
    {
        public int Semana { get; set; }
        public string PagoActual { get; set; }
        public double PagoNuevo { get; set; }

        public double TotalPago { get; set; }
        public double Capital { get; set; }
        public double Intereses { get; set; }
        public double CapitalPendiente { get; set; }
        public double InteresesPendientes { get; set; }
        public double AhorroDelCliente { get; set; }
    }
}
