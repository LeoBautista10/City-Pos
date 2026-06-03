using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Ponderacion
{
    public class CreditPointsVM
    {
        public int? Puntos { get; set; }
        public CalificacionCredito CalificacionCredito { get; set; }
        public decimal? Ponderacion { get; set; }
        public decimal? PuntosPonderados { get; set; }
        public CreditPointsVM( )
        {
            this.Puntos = 0;
            this.Ponderacion = 0;
            this.PuntosPonderados = 0;

        }
        public CreditPointsVM(Cre_DinamicoPuntosCreditos PuntosCredito)
        {
            this.Puntos = PuntosCredito.Puntos;
            this.CalificacionCredito = PuntosCredito.CalificacionCredito;
            this.Ponderacion = PuntosCredito.Cre_Dinamico.PonderacionCredito;
            this.PuntosPonderados = Puntos * (Ponderacion / 100m);
        }
    }
}
