using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.Arcadial
{
   public class ResponseSaleOrdeDTO
    {
        public VentaResponse VentaResponse { get; set; }
    }
    public class VentaResponse
    {
        public Respuesta Respuesta { get; set; }
        public TransactionInfo TransactionInfo { get; set; }
    }
    public class TransactionInfo
    {
        public string IdCadena { get; set; }
        public string IdTienda { get; set; }
        public string IdTerminal { get; set; }
        public string Referencia { get; set; }
        public string SkuCode { get; set; }
        public string Autorizacion { get; set; }
        public double Monto { get; set; }
        public double Comision { get; set; }
        public string FechaLocal { get; set; }
        public string Folio { get; set; }
       public string InformacionAdicional  { get; set; }
    }
    //public class InformacionAdicional
    //{
    //    public string MensajeTicket { get; set; }
    //}

}
