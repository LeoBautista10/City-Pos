using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RSaleProcessCtVM
    {
        public DateTime Fecha { get; set; }
        public string WarehouseName { get; set; }
        public int TotalFotos { get; set; } // Verificaciones de metamap, customer onboarding
        public int FotosExitosas { get; set; } // Verificaciones exitosas de metamap, customer onboarding
        public int EvaluacionesExitosasBuro { get; set; }
        public int CreditosPreautorizados { get; set; }
        public int CreditosActivadosMismoDiaCreadosMismoDia { get; set; }
        public int CreditosActivadosMismoDiaCreadosDiferenteDia { get; set; }
        public RSaleProcessCtVM() { }
        public RSaleProcessCtVM(RSaleProcessCtVM salesProccessCtVM)
        {
            this.Fecha = salesProccessCtVM.Fecha;
            this.WarehouseName = salesProccessCtVM.WarehouseName;
            this.TotalFotos = salesProccessCtVM.TotalFotos;
            this.FotosExitosas = salesProccessCtVM.FotosExitosas;
            this.CreditosPreautorizados = salesProccessCtVM.CreditosPreautorizados;
            this.CreditosActivadosMismoDiaCreadosMismoDia = salesProccessCtVM.CreditosActivadosMismoDiaCreadosMismoDia;
            this.CreditosActivadosMismoDiaCreadosDiferenteDia = salesProccessCtVM.CreditosActivadosMismoDiaCreadosDiferenteDia;
        }

    }
}
