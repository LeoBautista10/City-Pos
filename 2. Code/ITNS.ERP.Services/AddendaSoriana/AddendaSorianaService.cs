using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;

namespace ITNS.ERP.Services
{
    public interface IAddendaSorianaService
    {
        string Crear(CfdiVersion versionCfdi, string XmlFilePath);
        string Crear(CfdiVersion versionCfdi, string XmlFilePath, string OC);
        string Crear(CFDI_Invoice Invoice, string XmlFilePath);
        string Crear(CFDI_Invoice Invoice);
        bool Crear(AddendaSoriana.DatosAddendaSoriana DatosAddendaSoriana, string XmlFilePath);
    }

    public class AddendaSorianaService : IAddendaSorianaService
    {
        private string _oc = "";
        private CfdiVersion _versionCfdi = 0;
        private string _xmlFilePath = string.Empty;
        private List<Atributos> _atributos = new List<Atributos>();
        private CFDI_Invoice _Invoice;
        private AddendaSoriana.DatosAddendaSoriana _DatosAddendaSoriana;
        public AddendaSorianaService() { }

        public string Crear(CfdiVersion versionCfdi, string XmlFilePath)
        {
            _versionCfdi = versionCfdi; _xmlFilePath = XmlFilePath; ListaAtributos(); return CFDI();
        }
        public string Crear(CfdiVersion versionCfdi, string XmlFilePath, string OC)
        {
            _oc = OC; _versionCfdi = versionCfdi; _xmlFilePath = XmlFilePath; ListaAtributos(); return CFDI();
        }

        public string Crear(CFDI_Invoice Invoice, string XmlFilePath)
        {
            _Invoice = Invoice; _oc = _Invoice.PurchaseOrder; _versionCfdi = _Invoice.CurrentCfdiVersion; _xmlFilePath = XmlFilePath; ListaAtributos(); return CFDI();
        }

        public string Crear(CFDI_Invoice Invoice)
        {
            _Invoice = Invoice; _oc = _Invoice.PurchaseOrder; _versionCfdi = _Invoice.CurrentCfdiVersion; ListaAtributos(); return CFDI();
        }

        public bool Crear(AddendaSoriana.DatosAddendaSoriana DatosAddendaSoriana, string XmlFilePath)
        {
            bool result = true;

            try {

                string xmlAddendaSrc = string.Empty;

                _DatosAddendaSoriana = DatosAddendaSoriana; _oc = DatosAddendaSoriana.Pedido; _versionCfdi = DatosAddendaSoriana.CfdiVersion; ListaAtributos();

                switch (DatosAddendaSoriana.TipoAddenda)
                {
                    case AddendaSoriana.TipoAddendaSoriana.ConPedido:
                        xmlAddendaSrc = CFDI_Con_Pedido();
                        break;

                    case AddendaSoriana.TipoAddendaSoriana.SinPedido:
                        xmlAddendaSrc = CFDI_Sin_Pedido();
                        break;

                    default:
                        xmlAddendaSrc = string.Empty;
                        break;
                }

                if (!string.IsNullOrEmpty(xmlAddendaSrc))
                {
                    result = ModificarXML(XmlFilePath, xmlAddendaSrc);
                }

            }
            catch { result = false; }

            return result;
        }

        private string CFDI_Con_Pedido()
        {
            string result = string.Empty;

            try {
                DSCargaRemisionProvConPedido Addenda = new DSCargaRemisionProvConPedido();

                var Serie = _DatosAddendaSoriana.Serie;
                var Folio = _DatosAddendaSoriana.Folio;
                var Total = _DatosAddendaSoriana.Total;
                var Fecha = _DatosAddendaSoriana.Fecha;
                var Proveedor = _DatosAddendaSoriana.Proveedor;
                var Pedido = _DatosAddendaSoriana.Pedido;
                var Tienda = _DatosAddendaSoriana.Tienda;
                var CantidadBultos = _DatosAddendaSoriana.CantidadBultos;

                Addenda.Remision.Total = Total.ToString("F", CultureInfo.InvariantCulture);
                Addenda.Remision.Proveedor = Proveedor;
                Addenda.Remision.Remision = $"{Serie}-{Folio}";
                Addenda.Remision.FechaRemision = Fecha.ToString("yyyy-MM-dd") + "T00:00:00";
                Addenda.Remision.Tienda = Tienda;
                Addenda.Remision.EntregaMercancia = _DatosAddendaSoriana.Tienda;
                Addenda.Remision.FechaEntregaMercancia = _DatosAddendaSoriana.FechaEntregaMercancia.ToString("yyyy-MM-dd") + "T00:00:00";
                Addenda.Remision.Cita = _DatosAddendaSoriana.Cita;
                Addenda.Remision.CantidadBultos = CantidadBultos;

                Addenda.Pedidos.FolioPedido = Pedido;
                Addenda.Pedidos.Remision = $"{Serie}-{Folio}";
                Addenda.Pedidos.Proveedor = Proveedor;
                Addenda.Pedidos.CantidadArticulos = _DatosAddendaSoriana.Items.Select(a => a.Codigo).Distinct().Count();
                Addenda.Pedidos.Tienda = Tienda;

                List<SorianaArticulos> Articulos = new List<SorianaArticulos>();

                int c = 0;
                foreach (var concepto in _DatosAddendaSoriana.Items)
                {
                    c++;
                    var ClaveProdServ = string.Empty;
                    if (_versionCfdi == CfdiVersion.cfdi_40)
                    {
                        ClaveProdServ = concepto.CodigoSoriana;
                    }
                    var Cantidad = concepto.Cantidad;
                    var ValorUnitario = concepto.Precio;
                    var Articulo = new SorianaArticulos
                    {
                        Id = "Articulos" + c.ToString(),
                        RowOrder = c.ToString(),
                        Proveedor = Proveedor,
                        Remision = $"{Serie}-{Folio}",
                        CantidadUnidadCompra = Cantidad.ToString("F", CultureInfo.InvariantCulture),
                        Codigo = ClaveProdServ,
                        CostoNetoUnidadCompra = ValorUnitario.ToString("F", CultureInfo.InvariantCulture),
                        FolioPedido = Pedido,
                        Tienda = Tienda
                    };
                    Articulos.Add(Articulo);

                }
                Addenda.Articulos = Articulos.ToArray();
                result = SerializeToXml(Addenda);
            }
            catch { result = string.Empty; }

            return result;
        }

        private string CFDI_Sin_Pedido()
        {
            string result = string.Empty;

            try {
                DSCargaRemisionProvSinPedido Addenda = new DSCargaRemisionProvSinPedido();

                var Serie = _DatosAddendaSoriana.Serie;
                var Folio = _DatosAddendaSoriana.Folio;
                var Total = _DatosAddendaSoriana.Total;
                var Fecha = _DatosAddendaSoriana.Fecha;
                var Proveedor = _DatosAddendaSoriana.Proveedor;
                var Pedido = _DatosAddendaSoriana.Pedido;
                var Tienda = _DatosAddendaSoriana.Tienda;
                var CantidadBultos = _DatosAddendaSoriana.CantidadBultos;

                Addenda.Remision.Total = Total.ToString("F", CultureInfo.InvariantCulture);
                Addenda.Remision.Proveedor = Proveedor;
                Addenda.Remision.Remision = $"{Serie}-{Folio}";
                Addenda.Remision.FechaRemision = Fecha.ToString("yyyy-MM-dd") + "T00:00:00";
                Addenda.Remision.Tienda = Tienda;
                Addenda.Remision.EntregaMercancia = _DatosAddendaSoriana.Tienda;
                Addenda.Remision.FechaEntregaMercancia = _DatosAddendaSoriana.FechaEntregaMercancia.ToString("yyyy-MM-dd") + "T00:00:00";
                Addenda.Remision.FolioNotaEntrada = _DatosAddendaSoriana.FolioNotaEntrada;
                Addenda.Remision.CantidadBultos = CantidadBultos;

                Addenda.Pedidos.FolioPedido = Pedido;
                Addenda.Pedidos.Remision = $"{Serie}-{Folio}";
                Addenda.Pedidos.Proveedor = Proveedor;
                Addenda.Pedidos.CantidadArticulos = _DatosAddendaSoriana.Items.Select(a => a.Codigo).Distinct().Count();
                Addenda.Pedidos.Tienda = Tienda;

                List<SorianaArticulos> Articulos = new List<SorianaArticulos>();

                int c = 0;
                foreach (var concepto in _DatosAddendaSoriana.Items)
                {
                    c++;
                    var ClaveProdServ = string.Empty;
                    if (_versionCfdi == CfdiVersion.cfdi_40)
                    {
                        ClaveProdServ = concepto.CodigoSoriana;
                    }
                    var Cantidad = concepto.Cantidad;
                    var ValorUnitario = concepto.Precio;
                    var Articulo = new SorianaArticulos
                    {
                        Id = "Articulos" + c.ToString(),
                        RowOrder = c.ToString(),
                        Proveedor = Proveedor,
                        Remision = $"{Serie}-{Folio}",
                        CantidadUnidadCompra = Cantidad.ToString("F", CultureInfo.InvariantCulture),
                        Codigo = ClaveProdServ,
                        CostoNetoUnidadCompra = ValorUnitario.ToString("F", CultureInfo.InvariantCulture),
                        FolioPedido = Pedido,
                        Tienda = Tienda
                    };
                    Articulos.Add(Articulo);

                }
                Addenda.Articulos = Articulos.ToArray();
                result = SerializeToXml(Addenda);
            }
            catch { result = string.Empty; }
            return result;
        }

        private string CFDI()
        {
            string result = string.Empty;
            DSCargaRemisionProvConPedido Addenda = new DSCargaRemisionProvConPedido();

            var Serie = _DatosAddendaSoriana.Serie;
            var Folio = _DatosAddendaSoriana.Folio;
            var Total = _DatosAddendaSoriana.Total;
            var Fecha = _DatosAddendaSoriana.Fecha;
            var Proveedor = _DatosAddendaSoriana.Proveedor;

            Addenda.Remision.Total = Total.ToString("F", CultureInfo.InvariantCulture);
            Addenda.Remision.Proveedor = Proveedor;
            Addenda.Remision.Remision = $"{Serie}-{Folio}";
            Addenda.Remision.FechaRemision = Fecha.ToString("yyyy-MM-dd") + "T00:00:00";
            Addenda.Remision.Tienda = _DatosAddendaSoriana.Tienda;
            Addenda.Remision.EntregaMercancia = _DatosAddendaSoriana.Tienda;
            Addenda.Remision.FechaEntregaMercancia = _DatosAddendaSoriana.FechaEntregaMercancia.ToString("yyyy-MM-dd") + "T00:00:00";
            Addenda.Remision.Cita = _DatosAddendaSoriana.Cita;

            Addenda.Pedidos.FolioPedido = _Invoice.PurchaseOrder;
            Addenda.Pedidos.Remision = $"{Serie}-{Folio}";

            List<SorianaArticulos> Articulos = new List<SorianaArticulos>();

            int c = 0;
            foreach (var concepto in _DatosAddendaSoriana.Items)
            {
                c++;
                var ClaveProdServ = string.Empty;
                if (_versionCfdi == CfdiVersion.cfdi_40)
                {
                    ClaveProdServ = concepto.Codigo;
                }
                var Cantidad = concepto.Cantidad;
                var ValorUnitario = concepto.Precio;
                var Articulo = new SorianaArticulos
                {
                    Id = "Articulos" + c.ToString(),
                    RowOrder = c.ToString(),
                    Proveedor = Proveedor,
                    CantidadUnidadCompra = Cantidad.ToString("F", CultureInfo.InvariantCulture),
                    Codigo = ClaveProdServ,
                    CostoNetoUnidadCompra = ValorUnitario.ToString("F", CultureInfo.InvariantCulture),
                    FolioPedido = _Invoice.PurchaseOrder
                };
                Articulos.Add(Articulo);

            }
            Addenda.Articulos = Articulos.ToArray();
            result = SerializeToXml(Addenda);
            return result;
        }

        private string ModificarXML_a(string XmlFilePath, string Addenda) {
            string result = string.Empty;

            XmlDocument xml = new XmlDocument();
            XmlNamespaceManager nms = new XmlNamespaceManager(xml.NameTable);
            nms.AddNamespace("cfdi", CfdiNameSpace());
            xml.Load(XmlFilePath);
            var NodoAddenda = xml.SelectSingleNode("cfdi:Addenda", nms);
            if (NodoAddenda == null)
            {
                NodoAddenda = xml.CreateElement("DSCargaRemisionProv");
                NodoAddenda.InnerXml = Addenda;
            }
            else {
                NodoAddenda.InnerXml = string.Empty;
            }
            xml.DocumentElement.AppendChild(NodoAddenda);
            return result;

        }

        private bool ModificarXML(string XmlFilePath, string Addenda)
        {
            bool result = true;
            string tempFilePath = XmlFilePath + ".tmp";  

            try
            {
                var cfdiNameSpace = CfdiNameSpace();
                XmlDocument xmlAddenda = new XmlDocument();
                xmlAddenda.LoadXml(Addenda);
                XmlDocument xml = new XmlDocument();
                XmlNamespaceManager nms = new XmlNamespaceManager(xml.NameTable);
                nms.AddNamespace("cfdi", cfdiNameSpace);

                
                using (FileStream fs = new FileStream(XmlFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    xml.Load(fs);
                }

                var NodoAddenda = xml.DocumentElement.SelectSingleNode("//cfdi:Addenda", nms);
                if (NodoAddenda != null)
                {
                    xml.DocumentElement.RemoveChild(NodoAddenda);
                }

                NodoAddenda = xml.CreateElement("DSCargaRemisionProv");
                NodoAddenda.InnerXml = xmlAddenda.DocumentElement.InnerXml;
                var cfdiAddenda = xml.CreateElement("cfdi:Addenda", cfdiNameSpace);
                cfdiAddenda.AppendChild(NodoAddenda);
                xml.DocumentElement.AppendChild(cfdiAddenda);

            
                xml.Save(tempFilePath);

                
                GC.Collect();
                GC.WaitForPendingFinalizers();

               
                if (File.Exists(XmlFilePath))
                {
                    File.Delete(XmlFilePath);  
                }

                File.Move(tempFilePath, XmlFilePath);  
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                result = false;
            }

            return result;
        }



        private string CFDI_a()
        {
            string result = string.Empty;
            DSCargaRemisionProvConPedido Addenda = new DSCargaRemisionProvConPedido();

            var Serie = string.IsNullOrEmpty(_Invoice.Company.CompanyStartFolio.PrefixInvoice) ? "I" : _Invoice.Company.CompanyStartFolio.PrefixInvoice;
            var Folio = _Invoice.Folio;
            var Total = _Invoice.Total;
            var Fecha = _Invoice.Created_Date;
            var Proveedor = _Invoice.Customer.Code;

            Addenda.Remision.Total = Total.ToString("F", CultureInfo.InvariantCulture);
            Addenda.Remision.Proveedor = Proveedor;
            Addenda.Remision.Remision = $"{Serie}-{Folio}";
            Addenda.Remision.FechaRemision = Fecha.ToString("yyyy-MM-dd") + "T00:00:00";
            Addenda.Remision.Tienda = _Invoice.CustomerShipTo.TAxId;
            Addenda.Remision.EntregaMercancia = _Invoice.CustomerShipTo.TAxId;
            Addenda.Remision.FechaEntregaMercancia = _Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CommitmentDate.ToString("yyyy-MM-dd") + "T00:00:00";
            Addenda.Remision.Cita = "127423483";

            Addenda.Pedidos.FolioPedido = _Invoice.PurchaseOrder;
            Addenda.Pedidos.Remision = $"{Serie}-{Folio}";

            List<SorianaArticulos> Articulos = new List<SorianaArticulos>();

            int c = 0;
            foreach (var concepto in _Invoice.CFDI_InvoiceItem)
            {
                c++;
                var ClaveProdServ = string.Empty;
                if (_versionCfdi == CfdiVersion.cfdi_40)
                {
                    ClaveProdServ = concepto.Article.UPC;
                }
                var Cantidad = concepto.Quantity;
                var ValorUnitario = concepto.UnitPrice;
                var Articulo = new SorianaArticulos
                {
                    Id = "Articulos" + c.ToString(),
                    RowOrder = c.ToString(),
                    Proveedor = Proveedor,
                    CantidadUnidadCompra = Cantidad.ToString("F", CultureInfo.InvariantCulture),
                    Codigo = ClaveProdServ,
                    CostoNetoUnidadCompra = ValorUnitario.ToString("F", CultureInfo.InvariantCulture),
                    FolioPedido = _Invoice.PurchaseOrder
            };
                Articulos.Add(Articulo);

            }
            Addenda.Articulos = Articulos.ToArray();
            result = SerializeToXml(Addenda);
            return result;
        }

        //private string CFDI_b()
        //{
        //    string result = string.Empty;
        //    DSCargaRemisionProv Addenda = new DSCargaRemisionProv();
        //    var Serie = _Invoice.Company.CompanyStartFolio.PrefixInvoice;
        //    var Folio = _Invoice.Folio;
        //    var Total = _Invoice.Total;
        //    var Fecha = _Invoice.Created_Date;
        //    Addenda.Remision.Total = Total.ToString();
        //    Addenda.Remision.Proveedor = _Invoice.Customer.Code;
        //    Addenda.Remision.Remision = $"{Serie}-{Folio}";
        //    Addenda.Remision.FechaRemision = Fecha.ToString("yyyy-MM-dd") + " 00:00:00";
        //    Addenda.Pedidos.FolioPedido = _oc;
        //    Addenda.Pedidos.Remision = $"{Serie}-{Folio}";
        //    List<SorianaArticulos> Articulos = new List<SorianaArticulos>();
        //    foreach (var concepto in _Invoice.CFDI_InvoiceItem ) {
        //        var ClaveProdServ = string.Empty;
        //        if (_versionCfdi == CfdiVersion.cfdi_40)
        //        {
        //            ClaveProdServ = concepto.Article.Code;
        //        }
        //        var Cantidad = concepto.Quantity;
        //        var ValorUnitario = concepto.UnitPrice;
        //        var Articulo = new SorianaArticulos
        //        {
        //            CantidadUnidadCompra = Cantidad.ToString(),
        //            Codigo = ClaveProdServ,
        //            CostoNetoUnidadCompra = ValorUnitario.ToString("F", CultureInfo.InvariantCulture),
        //            FolioPedido = _oc
        //        };
        //        Articulos.Add(Articulo);

        //    }

        //    Addenda.Articulos = Articulos.ToArray();


        //    result = SerializeToXml(Addenda);
        //    return result;
        //}

        //private string CFDI_a()
        //{
        //    string result = string.Empty;
        //    XmlDocument xml = new XmlDocument();
        //    XmlNamespaceManager nms = new XmlNamespaceManager(xml.NameTable);
        //    nms.AddNamespace("cfdi", CfdiNameSpace());
        //    xml.Load(_xmlFilePath);
        //    var Comprobante = xml.DocumentElement;
        //    DSCargaRemisionProv Addenda = new DSCargaRemisionProv();
        //    var Serie = Atributo(Comprobante, "Serie");
        //    var Folio = Atributo(Comprobante, "Folio");
        //    var Total = Atributo(Comprobante, "Total");
        //    var Fecha = Atributo(Comprobante, "Fecha");
        //    var FechaRemision = DateTime.Parse(Fecha.Replace("T", " "));
        //    Addenda.Remision.Total = Total;
        //    Addenda.Remision.Proveedor = 43372;
        //    Addenda.Remision.Remision = $"{Serie}-{Folio}";
        //    Addenda.Remision.FechaRemision = FechaRemision.ToString("yyyy-MM-dd") + " 00:00:00";
        //    Addenda.Pedidos.FolioPedido = _oc;
        //    Addenda.Pedidos.Remision = $"{Serie}-{Folio}";
        //    List<SorianaArticulos> Articulos = new List<SorianaArticulos>();
        //    XmlNodeList Conceptos = xml.SelectNodes("//cfdi:Concepto", nms);
        //    foreach (XmlNode Concepto in Conceptos)
        //    {
        //        var ClaveProdServ = string.Empty;
        //        if (_versionCfdi == CfdiVersion.cfdi_40)
        //        {
        //            ClaveProdServ = Atributo(Concepto, "ClaveProdServ");
        //        }
        //        var Cantidad = Convert.ToDouble(Atributo(Concepto, "Cantidad"));
        //        var ValorUnitario = Convert.ToDouble(Atributo(Concepto, "ValorUnitario"));
        //        var Importe = Convert.ToDouble(Atributo(Concepto, "Importe"));
        //        var Articulo = new SorianaArticulos
        //        {
        //            CantidadUnidadCompra = Cantidad,
        //            Codigo = ClaveProdServ,
        //            CostoNetoUnidadCompra = ValorUnitario,
        //            FolioPedido = _oc
        //        };
        //        Articulos.Add(Articulo);
        //    }
        //    Addenda.Articulos = Articulos.ToArray();


        //    result = SerializeToXml(Addenda);
        //    return result;
        //}

        private void ListaAtributos()
        {

            //  CfdiVersion.cfdi_33

            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Comprobante",
                AtributoXml = "fecha",
                Atributo = "FECHA"

            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Comprobante",
                AtributoXml = "total",
                Atributo = "TOTAL"

            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Comprobante",
                AtributoXml = "serie",
                Atributo = "SERIE"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Comprobante",
                AtributoXml = "folio",
                Atributo = "FOLIO"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Concepto",
                AtributoXml = "cantidad",
                Atributo = "CANTIDAD"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Concepto",
                AtributoXml = "valorUnitario",
                Atributo = "VALORUNITARIO"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_33,
                Nodo = "Concepto",
                AtributoXml = "importe",
                Atributo = "IMPORTE"
            });


            //  CfdiVersion.cfdi_40

            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Comprobante",
                AtributoXml = "Fecha",
                Atributo = "FECHA"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Comprobante",
                AtributoXml = "Total",
                Atributo = "TOTAL"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Comprobante",
                AtributoXml = "Serie",
                Atributo = "SERIE"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Comprobante",
                AtributoXml = "Folio",
                Atributo = "FOLIO"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Concepto",
                AtributoXml = "Cantidad",
                Atributo = "CANTIDAD"
            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Concepto",
                AtributoXml = "ValorUnitario",
                Atributo = "VALORUNITARIO"

            });
            _atributos.Add(new Atributos
            {
                VersionCfdi = CfdiVersion.cfdi_40,
                Nodo = "Concepto",
                AtributoXml = "Importe",
                Atributo = "IMPORTE"
            });

        }

        private string CfdiNameSpace()
        {
            switch (_versionCfdi)
            {
                case CfdiVersion.cfdi_33:
                    return "http://www.sat.gob.mx/cfd/3";
                case CfdiVersion.cfdi_40:
                    return "http://www.sat.gob.mx/cfd/4";
                default:
                    break;
            }
            return string.Empty;
        }

        private string Atributo(XmlNode XmlNode, string Atributo)
        {
            string result = string.Empty;
            var att = _atributos.Where(a => a.Nodo == XmlNode.Name.Replace("cfdi:", "") && a.Atributo == Atributo.ToUpper() && a.VersionCfdi == _versionCfdi).FirstOrDefault();
            if (att != null)
            {
                result = XmlNode.Attributes[att.AtributoXml].InnerText.Trim();
            }
            return result;
        }

        private string SerializeToXml(object input)
        {
            string result = string.Empty;
            XmlSerializer ser = new XmlSerializer(input.GetType());
            using (MemoryStream memStm = new MemoryStream())
            {
                ser.Serialize(memStm, input);
                memStm.Position = 0;
                result = new StreamReader(memStm).ReadToEnd();
            }
            return result;
        }

        internal class Atributos
        {
            public CfdiVersion VersionCfdi { get; set; }
            public string Atributo { get; set; }
            public string AtributoXml { get; set; }
            public string Nodo { get; set; }
        }

    }

}
