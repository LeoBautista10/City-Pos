using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Ponderacion
{
    public class RenewalPointsVM
    {
        public int DiasRango { get; set; }
        public int? Puntos { get; set; }
        public int DIasTerminadoCredito { get; set; }
        public decimal? Ponderacion { get; set; }
        public decimal? PuntosPonderados { get; set; }
        public RenewalPointsVM()
        {
            this.DiasRango = 0;
            this.Puntos = 0;
            this.DIasTerminadoCredito = 0;
            this.Ponderacion = 0;
            this.PuntosPonderados = 0;

        }
        public RenewalPointsVM(Cre_DinamicoPuntosRenovacion PuntosRenovacion,int DiasTerminacion)
        {
            this.DiasRango = PuntosRenovacion.Valor;
            this.Puntos = PuntosRenovacion.Puntos;
            this.DIasTerminadoCredito = DiasTerminacion;
            this.Ponderacion = PuntosRenovacion.Cre_Dinamico.PonderacionRenovacion;
            this.PuntosPonderados = Puntos * (Ponderacion / 100m);
        }
    }
}
