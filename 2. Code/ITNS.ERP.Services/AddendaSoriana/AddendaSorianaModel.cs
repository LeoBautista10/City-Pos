using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ITNS.ERP.Services
{
    class AddendaSorianaModel
    {
    }

    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/DSCargaRemisionProv.xsd", IsNullable = false)]
    public class DSCargaRemisionProv
    {

        public SorianaRemision Remision { get; set; }
        public SorianaPedidos Pedidos { get; set; }
        private SorianaArticulos[] _articulos { get; set; }

        [XmlElement("Articulos")]
        public SorianaArticulos[] Articulos
        {
            get
            {
                return this._articulos;
            }
            set
            {
                this._articulos = value;
            }
        }

        public DSCargaRemisionProv()
        {
            Remision = new SorianaRemision();
            Pedidos = new SorianaPedidos();

        }

    }

    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/DSCargaRemisionProv.xsd", IsNullable = false)]
    public class DSCargaRemisionProvConPedido
    {

        public SorianaRemisionConPedido Remision { get; set; }
        public SorianaPedidos Pedidos { get; set; }
        private SorianaArticulos[] _articulos { get; set; }

        [XmlElement("Articulos")]
        public SorianaArticulos[] Articulos
        {
            get
            {
                return this._articulos;
            }
            set
            {
                this._articulos = value;
            }
        }

        public DSCargaRemisionProvConPedido()
        {
            Remision = new SorianaRemisionConPedido();
            Pedidos = new SorianaPedidos();

        }

    }

    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/DSCargaRemisionProv.xsd", IsNullable = false)]
    public class DSCargaRemisionProvSinPedido
    {

        public SorianaRemisionSinPedido Remision { get; set; }
        public SorianaPedidos Pedidos { get; set; }
        private SorianaArticulos[] _articulos { get; set; }

        [XmlElement("Articulos")]
        public SorianaArticulos[] Articulos
        {
            get
            {
                return this._articulos;
            }
            set
            {
                this._articulos = value;
            }
        }

        public DSCargaRemisionProvSinPedido()
        {
            Remision = new SorianaRemisionSinPedido();
            Pedidos = new SorianaPedidos();

        }

    }

    public class SorianaPedidos
    {
        public string Proveedor { get; set; } = "0";
        public string Remision { get; set; } = string.Empty;
        public string FolioPedido { get; set; } = string.Empty;
        public string Tienda { get; set; } = string.Empty;
        public int CantidadArticulos { get; set; } = 1;
        public SorianaPedidos() { }

    }
    public class SorianaArticulos
    {
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Id { get; set; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string RowOrder { get; set; }
        public string Proveedor { get; set; }
        public string Remision { get; set; }
        public string FolioPedido { get; set; } = string.Empty;
        public string Tienda { get; set; } = string.Empty;
        public string Codigo { get; set; }
        public string CantidadUnidadCompra { get; set; } = "0";
        public string CostoNetoUnidadCompra { get; set; } = "0";
        public string PorcentajeIEPS { get; set; } = "0";
        public string PorcentajeIVA { get; set; } = "0";
    }


    public class SorianaRemision
    {
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Id { get; set; } = "Remision0";

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int RowOrder { get; set; } = 0;
        public string Proveedor { get; set; } = "0";
        public string Remision { get; set; }
        public int Consecutivo { get; set; } = 0;
        public string FechaRemision { get; set; }
        public string Tienda { get; set; } = string.Empty;
        public int TipoMoneda { get; set; } = 1;
        public int TipoBulto { get; set; } = 1;
        public string EntregaMercancia { get; set; } = string.Empty;
        public string CumpleReqFiscales { get; set; } = "true";
        public double CantidadBultos { get; set; }
        public string Subtotal { get; set; }
        public string Descuentos { get; set; }
        public string IEPS { get; set; }
        public string IVA { get; set; }
        public string OtrosImpuestos { get; set; }
        public string Total { get; set; }
        public int CantidadPedidos { get; set; } = 1;
        public string FechaEntregaMercancia { get; set; }

        public SorianaRemision() { }

    }

    public class SorianaRemisionConPedido : SorianaRemision {

        public string Cita { get; set; } = "0";

    }

    public class SorianaRemisionSinPedido : SorianaRemision
    {

        public string FolioNotaEntrada { get; set; } = "0";

    }

}
