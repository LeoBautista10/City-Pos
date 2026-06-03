using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Ponderacion
{
    public class DownPaymentInterestVM
    {
        public decimal BeneficioEnganche { get; set; }
        public decimal BeneficioIntereses { get; set; }
        public decimal PuntosObtenidos { get; set; }

        public ClientPointsResultVM PuntosCliente { get; set; }
        public CreditPointsVM PuntosCredito { get; set; }
        public RenewalPointsVM PuntosRenovacion { get; set; }

        public DownPaymentInterestVM()
        {
            this.BeneficioIntereses = 0;
            this.BeneficioEnganche = 0;
            this.PuntosObtenidos = 0;

        }
        public DownPaymentInterestVM(Cre_DinamicoBeneficios Benefits,decimal FinalPoints, ClientPointsResultVM PuntosCliente, CreditPointsVM PuntosCredito, RenewalPointsVM PuntosRenovacion)
        {
            this.BeneficioIntereses = Benefits.Intereses;
            this.BeneficioEnganche = Benefits.Enganche;
            this.PuntosObtenidos = FinalPoints;

            this.PuntosCliente = PuntosCliente;
            this.PuntosCredito = PuntosCredito;
            this.PuntosRenovacion = PuntosRenovacion;
        }

    }
}
