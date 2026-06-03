using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class SyncPOLDetailVM
    {
        public int Id { get; set; }
        public int Sys_SyncPOLId { get; set; }   // Id de referencia


        /*******************************************
         * 
         *         Estructura SyncPOL
         * 
         *******************************************/

        // DATOS DE LA EMPRESA ORIGEN

        public string IDEMPRESA { get; set; }
        public string NOMEMPRESA { get; set; }

        // ENCABEZADO POLIZA

        public string ENCIDPOLIZA { get; set; }
        public string ENCAJUSTE { get; set; }
        public string ENCCLASE { get; set; }
        public string ENCCONCEPTO { get; set; }
        public string ENCDIARIO { get; set; }
        public DateTime ENCFECHA { get; set; }    // Fecha original del registro que se está insertando en formato dd-mm-yyyy
        public string ENCIMPRESA { get; set; }
        public string ENCNUMERO { get; set; }
        public string ENCSISTORIGEN { get; set; }
        public string ENCTIPO { get; set; }
        public string ENCUUID { get; set; }
        public string ENCUUIDADIC { get; set; }

        // MOVIMIENTOS POLIZA

        public string DETCTACODIGO { get; set; }
        public string DETCTACODIGOCTAACUMULADA { get; set; }
        public string DETCTAAPLICASEGNEGOCIO { get; set; }
        public string DETCTADEMAYOR { get; set; }
        public string DETCTAAGRUPADORSAT { get; set; }
        public string DETCTADIGITOAGRUPADOR { get; set; }
        public string DETCTADIGITOFISCAL1 { get; set; }
        public string DETCTADIGITOFISCAL2 { get; set; }
        public string DETCTABAJA { get; set; }
        public string DETCTAMONEDA { get; set; }
        public string DETCTANOMBRE { get; set; }
        public string DETCTASEGMENTONEGOCIO { get; set; }
        public string DETCTASISTEMAORIGEN { get; set; }
        public string DETCTATIPO { get; set; }
        public string DETCODIGODIARIO { get; set; }
        public string DETCONCEPTO { get; set; }
        public string DETDIARIO { get; set; }
        public decimal DETIMPORTE { get; set; }
        public decimal DETIMPORTEME { get; set; }
        public string DETREFERENCIA { get; set; }
        public string DETSEGMENTONEGOCIO { get; set; }
        public string DETUUID { get; set; }
        public string DETUUIDADIC { get; set; }
        public string DETTIPOMOVTO { get; set; }

        // EGRESO

        public string EGRFOLIO { get; set; }
        public string EGRORIGEN { get; set; }
        public string EGRFECHA { get; set; }    // Fecha original del registro que se está insertando en formato dd-mm-yyyy
        public string EGRCODIGOPERSONA { get; set; }
        public string EGRBENEFICIARIOPAGADOR { get; set; }
        public string EGRIDCUENTACHEQUES { get; set; }
        public string EGRCODIGOMONEDATIPOCAMBIO { get; set; }
        public decimal EGRTOTAL { get; set; }
        public string EGRREFERENCIA { get; set; }
        public string EGREJERCICIO { get; set; }
        public string EGRPERIODO { get; set; }
        public string EGRMETODOPAGO { get; set; }
        public string EGRBANCODESTINO { get; set; }
        public string EGRCTADESTINO { get; set; }
        public decimal EGRTIPOCAMBIO { get; set; }

        // CHEQUE

        public string CHQFOLIO { get; set; }
        public string CHQFECHA { get; set; }    // Fecha original del registro que se está insertando en formato dd-mm-yyyy
        public string CHQCODIGOPERSONA { get; set; }
        public string CHQBENEFICIARIOPAGADOR { get; set; }
        public string CHQIDCUENTACHEQUES { get; set; }
        public string CHQCODIGOMONEDATIPOCAMBIO { get; set; }
        public decimal CHQTOTAL { get; set; }
        public string CHQREFERENCIA { get; set; }
        public string CHQEJERCICIO { get; set; }
        public string CHQPERIODO { get; set; }
        public decimal CHQTIPOCAMBIO { get; set; }

        // INGRESO

        public string INGFOLIO { get; set; }
        public string INGORIGEN { get; set; }
        public string INGFECHA { get; set; }    // Fecha original del registro que se está insertando en formato dd-mm-yyyy
        public string INGCODIGOPERSONA { get; set; }
        public string INGBENEFICIARIOPAGADOR { get; set; }
        public string INGIDCUENTACHEQUES { get; set; }
        public string INGCODIGOMONEDATIPOCAMBIO { get; set; }
        public decimal INGTOTAL { get; set; }
        public string INGREFERENCIA { get; set; }
        public string INGEJERCICIO { get; set; }
        public string INGPERIODO { get; set; }
        public string INGMETODOPAGO { get; set; }
        public string INGBANCOORIGEN { get; set; }
        public string INGCTAORIGEN { get; set; }
        public decimal INGTIPOCAMBIO { get; set; }
        public string INGNUMEROCHEQUE { get; set; }
        public int CargoAbono { get; set; }
        public int? IdCuentaContable { get; set; }


        public SyncPOLDetailVM(SyncPOLDetail detail)
        {
            Id = detail.Id;
            CHQBENEFICIARIOPAGADOR = detail.CHQBENEFICIARIOPAGADOR;
            CHQCODIGOMONEDATIPOCAMBIO = detail.CHQCODIGOMONEDATIPOCAMBIO;
            CHQCODIGOPERSONA = detail.CHQCODIGOPERSONA;
            CHQEJERCICIO = detail.CHQEJERCICIO;
            CHQFECHA = detail.CHQFECHA;
            CHQFOLIO = detail.CHQFOLIO;
            CHQIDCUENTACHEQUES = detail.CHQIDCUENTACHEQUES;
            CHQPERIODO = detail.CHQPERIODO;
            CHQREFERENCIA = detail.CHQREFERENCIA;
            CHQTIPOCAMBIO = detail.CHQTIPOCAMBIO;
            CHQTOTAL = detail.CHQTOTAL;
            DETCODIGODIARIO = detail.DETCODIGODIARIO;
            DETCONCEPTO = detail.DETCONCEPTO;
            DETCTAAGRUPADORSAT = detail.DETCTAAGRUPADORSAT;
            DETCTAAPLICASEGNEGOCIO = detail.DETCTAAPLICASEGNEGOCIO;
            DETCTABAJA = detail.DETCTABAJA;
            DETCTACODIGO = string.Format("{0}-{1}-{2}-{3}", detail.Account.Position1, detail.Account.Position2, detail.Account.Position3, detail.Account.Position4);// FormatAccount(detail.Account);
            DETCTACODIGOCTAACUMULADA = detail.DETCTACODIGOCTAACUMULADA;
            DETCTADEMAYOR = detail.DETCTADEMAYOR;
            DETCTADIGITOAGRUPADOR = detail.DETCTADIGITOAGRUPADOR;
            DETCTADIGITOFISCAL1 = detail.DETCTADIGITOFISCAL1;
            DETCTADIGITOFISCAL2 = detail.DETCTADIGITOFISCAL2;
            DETCTAMONEDA = detail.DETCTAMONEDA;
            DETCTANOMBRE = detail.DETCTANOMBRE;
            DETCTASEGMENTONEGOCIO = detail.DETCTASEGMENTONEGOCIO;
            DETCTASISTEMAORIGEN = detail.DETCTASISTEMAORIGEN;
            DETCTATIPO = detail.DETCTATIPO;
            DETDIARIO = detail.DETDIARIO;
            DETIMPORTE = detail.DETIMPORTE;
            DETIMPORTEME = detail.DETIMPORTEME;
            DETREFERENCIA = detail.DETREFERENCIA;
            DETSEGMENTONEGOCIO = detail.DETSEGMENTONEGOCIO;
            DETTIPOMOVTO = detail.DETTIPOMOVTO;
            DETUUID = detail.DETUUID;
            DETUUIDADIC = detail.DETUUIDADIC;
            EGRBANCODESTINO = detail.EGRBANCODESTINO;
            EGRBENEFICIARIOPAGADOR = detail.EGRBENEFICIARIOPAGADOR;
            EGRCODIGOMONEDATIPOCAMBIO = detail.EGRCODIGOMONEDATIPOCAMBIO;
            EGRCODIGOPERSONA = detail.EGRCODIGOPERSONA;
            EGRCTADESTINO = detail.EGRCTADESTINO;
            EGREJERCICIO = detail.EGREJERCICIO;
            EGRFECHA = detail.EGRFECHA;

            EGRFOLIO = detail.EGRFOLIO;
            EGRIDCUENTACHEQUES = detail.EGRIDCUENTACHEQUES;
            EGRMETODOPAGO = detail.EGRMETODOPAGO;
            EGRORIGEN = detail.EGRORIGEN;
            EGRPERIODO = detail.EGRPERIODO;
            EGRREFERENCIA = detail.EGRREFERENCIA;
            EGRTIPOCAMBIO = detail.EGRTIPOCAMBIO;
            EGRTOTAL = detail.EGRTOTAL;
            ENCAJUSTE = detail.ENCAJUSTE;
            ENCCLASE = detail.ENCCLASE;
            ENCCONCEPTO = detail.ENCCONCEPTO;
            ENCDIARIO = detail.ENCDIARIO;
            ENCFECHA = detail.ENCFECHA;
            ENCIDPOLIZA = detail.ENCIDPOLIZA;
            ENCIMPRESA = detail.ENCIMPRESA;
            ENCNUMERO = detail.ENCNUMERO;
            ENCSISTORIGEN = detail.ENCSISTORIGEN;
            ENCTIPO = detail.ENCTIPO;
            ENCUUID = detail.ENCUUID;
            ENCUUIDADIC = detail.ENCUUIDADIC;
            //item.Id = detail.Id;
            IDEMPRESA = detail.IDEMPRESA;
            INGBANCOORIGEN = detail.INGBANCOORIGEN;
            INGBENEFICIARIOPAGADOR = detail.INGBENEFICIARIOPAGADOR;
            INGCODIGOMONEDATIPOCAMBIO = detail.INGCODIGOMONEDATIPOCAMBIO;
            INGCODIGOPERSONA = detail.INGCODIGOPERSONA;
            INGCTAORIGEN = detail.INGCTAORIGEN;
            INGEJERCICIO = detail.INGEJERCICIO;
            INGFECHA = detail.INGFECHA;
            INGFOLIO = detail.INGFOLIO;
            INGIDCUENTACHEQUES = detail.INGIDCUENTACHEQUES;
            INGMETODOPAGO = detail.INGMETODOPAGO;
            INGNUMEROCHEQUE = detail.INGNUMEROCHEQUE;
            INGORIGEN = detail.INGORIGEN;
            INGPERIODO = detail.INGPERIODO;
            INGREFERENCIA = detail.INGREFERENCIA;
            INGTIPOCAMBIO = detail.INGTIPOCAMBIO;
            INGTOTAL = detail.INGTOTAL;
            NOMEMPRESA = detail.NOMEMPRESA;
            CargoAbono = detail.CargoAbono;
            IdCuentaContable = detail.IdCuentaContable;
        }

        public SyncPOLDetailVM() { }

        private string FormatAccount(string Account)
        {
            double dAccount = Convert.ToInt64(Account);
            return dAccount.ToString("0000-000-0000");
        }
    }
}