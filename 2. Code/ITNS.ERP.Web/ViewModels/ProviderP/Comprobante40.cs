
using System.Xml.Serialization;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    [XmlRootAttribute(ElementName = "Comprobante", Namespace = "http://www.sat.gob.mx/cfd/4")]
    public partial class Comprobante40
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
        public string Descuento;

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

        [XmlElementAttribute()]
        public Complemento Complemento;
         
    }

 
}
