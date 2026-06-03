using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_TonizedVM
    {

        public string Estatus { get; set; }
        public int EstatusId { get; set; }

        public string NumOrden { get; set; }
        public decimal Monto { get; set; }
        public string NomTarjeta { get; set; }
        public int? ExpTarjetaMes { get; set; }

        public int? ExpTarjetaAnio { get; set; }

        public int? UltimosDigitos { get; set; }

        public DateTime? CreatedDate { get; set; }
        public CKCard_TonizedVM(){ }
        public CKCard_TonizedVM(Cre_ConektaTarjetaOrdenDePago OrdenPago, ConektaEstatusOrdenPagoTarjeta? Estatus = null)
        {
            this.Estatus = Utilities.GetDisplayName(Estatus.HasValue ? Estatus :OrdenPago.Estatus);
            this.EstatusId = (int)OrdenPago.Estatus;

            this.NumOrden = OrdenPago.NumeroOrden;
            this.Monto = OrdenPago.Monto;
            this.NomTarjeta = OrdenPago.NombreTarjeta;
            this.ExpTarjetaMes = OrdenPago.MesExpiracionTarjeta;
            this.ExpTarjetaAnio = OrdenPago.AnioExpiracionTarjeta;
            this.UltimosDigitos = OrdenPago.UltimosDigitosTarjeta;
            this.CreatedDate = OrdenPago.Created_Date;


        }
    }
}
