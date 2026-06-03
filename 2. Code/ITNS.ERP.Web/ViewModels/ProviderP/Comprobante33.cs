using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    [XmlRootAttribute(ElementName = "Comprobante", Namespace = "http://www.sat.gob.mx/cfd/3")]
    public partial class Comprobante33
    {
        [XmlAttributeAttribute(AttributeName = "schemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string schemaLocation;

        [XmlAttributeAttribute()]
        public string Version;

        [XmlAttributeAttribute()]
        public string Serie;

        [XmlAttributeAttribute()]
        public string Folio;

        [XmlAttributeAttribute()]
        public string Fecha;

        [XmlAttributeAttribute()]
        public string Sello;

        [XmlAttributeAttribute()]
        public string SubTotal;

        [XmlAttributeAttribute()]
        public string Moneda;

        [XmlAttributeAttribute()]
        public string Total;

        [XmlAttributeAttribute()]
        public string TipoDeComprobante;

        [XmlAttributeAttribute()]
        public string FormaPago;

        [XmlAttributeAttribute()]
        public string MetodoPago;

        [XmlAttributeAttribute()]
        public string CondicionesDePago;

        [XmlAttributeAttribute()]
        public string LugarExpedicion;

        [XmlAttributeAttribute()]
        public string TipoCambio;

        [XmlAttributeAttribute()]
        public string NoCertificado;

        [XmlAttributeAttribute()]
        public string Certificado;

        [XmlElementAttribute()]
        public TEmisor33 Emisor;

        [XmlElementAttribute()]
        public TReceptor33 Receptor;

        [XmlArrayItemAttribute("Concepto")]
        public TConcepto33[] Conceptos;

        [XmlElementAttribute()]
        public TCfdiRelacionado CfdiRelacionados;

        [XmlElementAttribute()]
        public TImpuestos33 Impuestos;
          
        [XmlArrayItemAttribute("TimbreFiscalDigital", Namespace = "http://www.sat.gob.mx/TimbreFiscalDigital")]
        public TimbreFiscalDigital33[] Complemento;

        [XmlArrayItemAttribute("ImpuestosLocales")]
        public ImpuestosLocales[] TrasladosLocales;
    }

    #region comprobante 
    public partial class TCfdiRelacionado
    {
        [XmlAttributeAttribute()]
        public string TipoRelacion;

        [XmlElementAttribute()]
        public TCFDIRelacionado CfdiRelacionado;
    }
    public partial class TCFDIRelacionado
    {
        [XmlAttributeAttribute()]
        public string UUID; 
    }
    public partial class TEmisor33
    {
        [XmlAttributeAttribute()]
        public string Rfc;

        [XmlAttributeAttribute()]
        public string Nombre;

        [XmlAttributeAttribute()]
        public string RegimenFiscal; 
    }

    public partial class TReceptor33
    {
        [XmlAttributeAttribute()]
        public string Rfc;

        [XmlAttributeAttribute()]
        public string Nombre;

        [XmlAttributeAttribute()]
        public string ResidenciaFiscal;

        [XmlAttributeAttribute()]
        public string NumRegIdTrib;

        [XmlAttributeAttribute()]
        public string UsoCFDI;

        public TReceptor33()
        {
            this.Rfc = "";
            this.Nombre = "";
            this.UsoCFDI = "G01";
        }
    }

    public partial class TConcepto33
    {
        [XmlAttributeAttribute()]
        public string ClaveProdServ;

        [XmlAttributeAttribute()]
        public string ClaveUnidad;

        [XmlAttributeAttribute()]
        public string Cantidad;

        [XmlAttributeAttribute()]
        public string Unidad;

        [XmlAttributeAttribute()]
        public string Descripcion;

        [XmlAttributeAttribute()]
        public string ValorUnitario;

        [XmlAttributeAttribute()]
        public string Importe;

        [XmlElementAttribute()]
        public TImpuestos33 Impuestos;

        [XmlElementAttribute("InformacionAduanera")]
        public TInformacionAduanera33[] InformacionAduanera;



    }

    public partial class TImpuestos33
    {
        [XmlArrayItemAttribute("Traslado")]
        public TTraslado33[] Traslados;

        [XmlArrayItemAttribute("Retencion")]
        public TRetencion33[] Retenciones;

        [XmlAttributeAttribute()]
        public string TotalImpuestosTrasladados;

        [XmlAttributeAttribute()]
        public string TotalImpuestosRetenidos;

    }

    public partial class TTraslado33
    {

        [XmlAttributeAttribute()]
        public string Base;

        [XmlAttributeAttribute()]
        public string Impuesto;

        [XmlAttributeAttribute()]
        public string TipoFactor;

        [XmlAttributeAttribute()]
        public string TasaOCuota;

        [XmlAttributeAttribute()]
        public string Importe;


    }

    public partial class TRetencion33
    {

        [XmlAttributeAttribute()]
        public string Base;

        [XmlAttributeAttribute()]
        public string Impuesto;

        [XmlAttributeAttribute()]
        public string TipoFactor;

        [XmlAttributeAttribute()]
        public string TasaOCuota;

        [XmlAttributeAttribute()]
        public string Importe;


    }
    public partial class TCuentaP33
    {
        [XmlAttributeAttribute()]
        public string Numero;

    }

    public partial class TInformacionAduanera33
    {
        [XmlAttributeAttribute()]
        public string NumeroPedimento;

    }
    #endregion

    #region Complemento  
    public partial class Complemento
    {
        [XmlElementAttribute("TimbreFiscalDigital", Namespace = "http://www.sat.gob.mx/TimbreFiscalDigital")]
        public TimbreFiscalDigital33 TimbreFiscalDigital;

        [XmlElementAttribute("ImpuestosLocales", Namespace = "http://www.sat.gob.mx/implocal")]
        public ImpuestosLocales  ImpuestosLocales;

    }
    public partial class TimbreFiscalDigital33
    {
        [XmlAttributeAttribute()]
        public string Version;

        [XmlAttributeAttribute()]
        public string SelloSAT;

        [XmlAttributeAttribute()]
        public string NoCertificadoSAT;

        [XmlAttributeAttribute()]
        public string SelloCFD;

        [XmlAttributeAttribute()]
        public string FechaTimbrado;

        [XmlAttributeAttribute()]
        public string RfcProvCertif;

        [XmlAttributeAttribute()]
        public string UUID;

    }

    public partial class ImpuestosLocales
    {
        //[XmlElementAttribute("TrasladosLocales", Namespace = "http://www.sat.gob.mx/implocal")]
        //public TrasladosLocales TrasladosLocales; 

        [XmlElementAttribute("TrasladosLocales", Namespace = "http://www.sat.gob.mx/implocal")]
        public TrasladosLocales TrasladosLocales;

        [XmlAttributeAttribute()]
        public string TotaldeRetenciones;

        [XmlAttributeAttribute()]
        public string TotaldeTraslados;

        [XmlAttributeAttribute()]
        public string version;
    }
    public partial class TrasladosLocales
    { 
        [XmlAttributeAttribute()]
        public string ImpLocTrasladado;

        [XmlAttributeAttribute()]
        public string TasadeTraslado;

        [XmlAttributeAttribute()]
        public string Importe; 
    }
    #endregion

}
