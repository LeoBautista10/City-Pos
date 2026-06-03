using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.PaymentsClubPago
{
    public class ClubPagoResponse: BaseResponse
    {



        public int Monto { get; set; }
        public bool Parcial { get; set; }
        public string Referencia { get; set; }

        public ClubPagoResponse() { }

        public ClubPagoResponse(CodigosRespuesta Codigo, string Mensaje, decimal Monto, string Referencia, int Transaccion) {

            decimal _total = decimal.Round(Monto, 2);
            _total *= 100;


            this.Codigo =(int) Codigo;
            this.Mensaje = Mensaje;
            this.Monto = (int)Math.Round(_total, 0);
            this.Referencia = Referencia;
            this.Transaccion = Transaccion;
            this.Parcial = false;
        }

    }

    public  enum CodigosRespuesta
    {
        OperacionExitosa = 0,
        TokenInvalido = 1,
        OrigenDesconocido = 2,
        ReferenciaEspecial = 12,
        ReferenciaSinAdeudo = 13,
        ReferenciaFueraDeVigencia = 14,
        ReferenciaConErrorFormato = 15,
        MontoInvalido=30,
        AdquirienteInvalido = 40,
        ErrorDeSistema = 50,
        CancelacionFallida=60
    }
}