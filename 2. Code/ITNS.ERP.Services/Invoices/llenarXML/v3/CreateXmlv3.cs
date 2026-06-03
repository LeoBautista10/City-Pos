using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using XSDToXML.Utils;

namespace ITNS.ERP.Services.Stamped.llenarXML.v3
{
    public class CreateXmlv3 : I_LlenarXML
    {
        public string Url_Initial { get; set; }
        public string Url_Final { get; set; }
        public double VersionCfdi { get; set; }
        public string FolioInvoice { get; set; }
        public RingingData DataInvoice { get; set; }
        public string PathCer { get; set; }
        public string PathKey { get; set; }
        public string PrivateKey { get; set; }


        private bool InvoiceLegend = false;
        private bool ComercioExteior = false;

        private readonly string DefaulFolderXSLT = HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");
        
       public void CreateXmls() {

            //Llenar la clase COMPROBANTE--------------------------------------------------------
            Comprobante oComprobante = new Comprobante
            {
                Version = "3.3",
                Serie = DataInvoice.DataComprobante.TipoDeComprobante,
                Folio = FolioInvoice,
                Fecha = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),

                NoCertificado = DataInvoice.DataComprobante.NumeroCertificado,
                SubTotal = (DataInvoice.DataComprobante.TipoDeComprobante == "P" || DataInvoice.DataComprobante.TipoDeComprobante == "T") ? 0 : DataInvoice.DataComprobante.SubTotal,
                Moneda = (DataInvoice.DataComprobante.TipoDeComprobante == "P" || DataInvoice.DataComprobante.TipoDeComprobante == "T") ? "XXX" : DataInvoice.DataComprobante.Moneda,

                Total = DataInvoice.DataComprobante.Total,
                TipoDeComprobante = DataInvoice.DataComprobante.TipoDeComprobante,

            };

            if (DataInvoice.DataComprobante.Descuento > 0)
                oComprobante.Descuento = DataInvoice.DataComprobante.Descuento;

            if (DataInvoice.DataComprobante.TipoDeComprobante != "P" && DataInvoice.DataComprobante.TipoDeComprobante != "T")
            {
                if (DataInvoice.DataComprobante.Moneda != "MXN")
                    oComprobante.TipoCambio = DataInvoice.DataComprobante.TipoDeCambio;

                oComprobante.FormaPago = DataInvoice.DataComprobante.FormaPago;
                oComprobante.MetodoPago = DataInvoice.DataComprobante.MetodoPago;
                //if (DataInvoice.DataComprobante.TipoDeComprobante != "T")
                //{
                //    //if(oComprobante.Descuento>0)
                //    //oComprobante.Descuento = 0.0m;
                //}
            }


            oComprobante.LugarExpedicion = DataInvoice.DataComprobante.CodigoPostal;

            if (DataInvoice.CFDIRelacionados != null)
            {
                oComprobante.CfdiRelacionados = new ComprobanteCfdiRelacionados
                {
                    TipoRelacion = DataInvoice.CFDIRelacionados.TipoRelacion,
                    CfdiRelacionado = DataInvoice.CFDIRelacionados.ListCFDIRelacionado.ToArray()
                };

            }

            ComprobanteEmisor oEmisor = new ComprobanteEmisor
            {
                Rfc = DataInvoice.DataEmisor.RFCEmisor,
                Nombre = DataInvoice.DataEmisor.RazonSocial,
                RegimenFiscal = DataInvoice.DataEmisor.RegimenFiscal
            };

            ComprobanteReceptor oReceptor = new ComprobanteReceptor
            {
                Nombre = DataInvoice.DataReceptor.RazonSocial,

                Rfc = DataInvoice.DataReceptor.RFC,
                UsoCFDI = DataInvoice.DataReceptor.UsoCFDI,
                NumRegIdTrib = DataInvoice.DataReceptor.NumRegIdTrib,
                ResidenciaFiscal = DataInvoice.DataReceptor.RecidenciaFIscal,
                ResidenciaFiscalSpecified = true
            };

            //asigno emisor y receptor
            oComprobante.Emisor = oEmisor;
            oComprobante.Receptor = oReceptor;

            oComprobante.Conceptos = DataInvoice.ListDataComprobanteConcepto.ListConceptos.ToArray();// lstConceptos.ToArray();


            List<ComprobanteImpuestosTraslado> lstImpuestoTRANSLADADOS = new List<ComprobanteImpuestosTraslado>();
            List<ComprobanteImpuestosRetencion> lstImpuestosRetencions = new List<ComprobanteImpuestosRetencion>();

            ComprobanteImpuestos oIMPUESTOS = new ComprobanteImpuestos();
            ComprobanteImpuestosTraslado oIT = new ComprobanteImpuestosTraslado();
            ComprobanteImpuestosRetencion IR = new ComprobanteImpuestosRetencion();

            decimal Impuesto = 0, ImpuestoRetencion = 0, TasaRetencionIva = 0;
            bool AddTax = false, addTaxRetention = false;
            if (DataInvoice.ListDataComprobanteConcepto.ListConceptos != null)
            {
                foreach (var item in DataInvoice.ListDataComprobanteConcepto.ListConceptos)
                {
                   
                    if (item.Impuestos != null)
                    {
                        if (item.Impuestos.Traslados != null)
                        {
                            Impuesto += item.Impuestos.Traslados.Sum(a => a.Importe);
                            AddTax = true;
                        }

                        if (item.Impuestos.Retenciones != null)
                        {
                            ImpuestoRetencion += item.Impuestos.Retenciones.Sum(a => a.Importe);
                            addTaxRetention = true;
                            TasaRetencionIva = item.Impuestos.Retenciones.Select(a => a.TasaOCuota).FirstOrDefault();
                        }

                    }

                }
            }
            /*===============================================================================*/
            /*-------------Agregar Nodo impuestos--------------------------------------------*/
            /*===============================================================================*/
            if (AddTax)
            {
                foreach (var taxLst in DataInvoice.ListDataComprobanteConcepto.ListConceptos)
                {
                    if (taxLst.Impuestos.Traslados.Any())
                    {
                        foreach (var tax in taxLst.Impuestos.Traslados)
                        {
                            if (lstImpuestoTRANSLADADOS.Count > 0)
                            {
                                if (lstImpuestoTRANSLADADOS.Any(a => a.Impuesto == tax.Impuesto && a.TipoFactor == tax.TipoFactor && a.TasaOCuota == tax.TasaOCuota))
                                {
                                    lstImpuestoTRANSLADADOS.FirstOrDefault(
                                                                        a => a.Impuesto == tax.Impuesto &&
                                                                        a.TipoFactor == tax.TipoFactor &&
                                                                        a.TasaOCuota == tax.TasaOCuota).Importe += tax.Importe;


                                }
                                else
                                {
                                    lstImpuestoTRANSLADADOS.Add(new ComprobanteImpuestosTraslado
                                    {
                                        Importe = tax.Importe,
                                        TasaOCuota = tax.TasaOCuota,
                                        TipoFactor = tax.TipoFactor,
                                        Impuesto = tax.Impuesto
                                    });
                                }
                            }
                            else
                            {
                                //se agrega 
                                lstImpuestoTRANSLADADOS.Add(new ComprobanteImpuestosTraslado
                                {
                                    Importe = tax.Importe,
                                    TasaOCuota = tax.TasaOCuota,
                                    TipoFactor = tax.TipoFactor,
                                    Impuesto = tax.Impuesto
                                });
                            }
                        }



                    }
                }

                oIMPUESTOS.TotalImpuestosTrasladados = Utilities.Tofixed._Tofixed(Impuesto, 2);
                oIT.Importe = Impuesto;
                oIT.Impuesto = "002";
                oIT.TipoFactor = "Tasa";
                //oIT.TasaOCuota = 0.160000m;
                oIT.TasaOCuota = DataInvoice.ListDataComprobanteConcepto.ListConceptos.FirstOrDefault().Impuestos.Traslados.FirstOrDefault().TasaOCuota;

                //lstImpuestoTRANSLADADOS.Add(oIT);
                oIMPUESTOS.Traslados = lstImpuestoTRANSLADADOS.ToArray();

                if (addTaxRetention)
                {
                    oIMPUESTOS.TotalImpuestosRetenidos = Utilities.Tofixed._Tofixed(ImpuestoRetencion, 2);
                    IR.Importe = ImpuestoRetencion;
                    IR.Impuesto = "002";

                    lstImpuestosRetencions.Add(IR);
                    oIMPUESTOS.Retenciones = lstImpuestosRetencions.ToArray();
                }




                //agregamos impuesto a comprobante
                oComprobante.Impuestos = oIMPUESTOS;
            }


            /*================================================================================*/
            /*-------------Agregar Nodo Complementos,Comercio Exterior, pagos etc etc---------*/
            /*===============================================================================*/
            #region complementos


            switch (DataInvoice.DataComprobante.TipoDeComprobante)
            {
                case "I":

                    #region Complemento comercio exterior
                    ////////////if (DataInvoice.ComercioExterior != null)
                    ////////////{
                    ////////////    ComercioExteior = true;
                    ////////////    ComercioExterior comercioExterior = new ComercioExterior()
                    ////////////    {
                    ////////////        //MotivoTraslado=
                    ////////////        TotalUSD = DataInvoice.ComercioExterior.Commodity.Sum(a => a.ValorDolares),
                    ////////////        TipoCambioUSD = DataInvoice.ComercioExterior.ExchangeRateUSD,
                    ////////////        Subdivision = 0,
                    ////////////        Incoterm = DataInvoice.ComercioExterior.Incoterm,
                    ////////////        CertificadoOrigen = (DataInvoice.ComercioExterior.NumCertificadoOrigen != "" && DataInvoice.ComercioExterior.NumCertificadoOrigen != null) ? 1 : 0,
                    ////////////        NumCertificadoOrigen = DataInvoice.ComercioExterior.NumCertificadoOrigen,
                    ////////////        ClaveDePedimentoSpecified = true,
                    ////////////        ClaveDePedimento = "A1",
                    ////////////        TipoCambioUSDSpecified = true,
                    ////////////        TotalUSDSpecified = true,
                    ////////////        IncotermSpecified = true,
                    ////////////        SubdivisionSpecified = true,
                    ////////////        TipoOperacion = "2",///Exportacion
                    ////////////        CertificadoOrigenSpecified = true

                    ////////////    };


                    ////////////    comercioExterior.Emisor.Domicilio = new ComercioExteriorEmisorDomicilio()
                    ////////////    {
                    ////////////        CodigoPostal = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.PostalCode,
                    ////////////        Pais = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.Country,
                    ////////////        Estado = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.State,
                    ////////////        Municipio = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.City,
                    ////////////        MunicipioSpecified = true,
                    ////////////        // Localidad = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.Locality,
                    ////////////        NumeroExterior = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.N_Exterior,
                    ////////////        Calle = DataInvoice.ComercioExterior.DataEmisor.ForeignTrade.Street
                    ////////////    };
                    ////////////    comercioExterior.Receptor.Domicilio = new ComercioExteriorReceptorDomicilio()
                    ////////////    {
                    ////////////        CodigoPostal = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.PostalCode,
                    ////////////        Pais = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.Country,
                    ////////////        Estado = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.State,
                    ////////////        Municipio = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.City,
                    ////////////        Colonia = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.Colony,
                    ////////////        NumeroExterior = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.N_Exterior,
                    ////////////        Calle = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.Street,
                    ////////////        Referencia = DataInvoice.ComercioExterior.DataReceptor.ForeignTrade.Referencia,
                    ////////////    };

                    ////////////    List<ComercioExteriorDestinatario> Destinatarios = new List<ComercioExteriorDestinatario>
                    ////////////        {
                    ////////////            new ComercioExteriorDestinatario()
                    ////////////            {
                    ////////////                Nombre = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.Name,
                    ////////////                 NumRegIdTrib=DataInvoice.ComercioExterior. DataReceptor.RequestedRecipient.NumRegIdTrib
                    ////////////            }
                    ////////////        };

                    ////////////    comercioExterior.Destinatario = Destinatarios.ToArray();



                    ////////////    List<ComercioExteriorDestinatarioDomicilio> exteriorDestinatarioDomicilios = new List<ComercioExteriorDestinatarioDomicilio>();


                    ////////////    ComercioExteriorDestinatarioDomicilio destinatarioDomicilio = new ComercioExteriorDestinatarioDomicilio()
                    ////////////    {
                    ////////////        Pais = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.Country,
                    ////////////        Estado = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.State,
                    ////////////        CodigoPostal = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.PostalCode,
                    ////////////        Municipio = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.City,
                    ////////////        Colonia = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.Colony,
                    ////////////        NumeroExterior = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.N_Exterior,
                    ////////////        Calle = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.Street,
                    ////////////        Referencia = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.Referencia,
                    ////////////    };

                    ////////////    exteriorDestinatarioDomicilios.Add(destinatarioDomicilio);

                    ////////////    comercioExterior.Destinatario[0].Domicilio = exteriorDestinatarioDomicilios.ToArray();

                    ////////////    if (DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.NumRegIdTrib != "" && DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.NumRegIdTrib != null)
                    ////////////        comercioExterior.Destinatario[0].NumRegIdTrib = DataInvoice.ComercioExterior.DataReceptor.RequestedRecipient.NumRegIdTrib;

                    ////////////    List<ComercioExteriorMercancia> comercioExteriorMercancias = new List<ComercioExteriorMercancia>();

                    ////////////    foreach (var mercancia in DataInvoice.ComercioExterior.Commodity)
                    ////////////    {
                    ////////////        List<ComercioExteriorMercanciaDescripcionesEspecificas> Marcas = new List<ComercioExteriorMercanciaDescripcionesEspecificas>();

                    ////////////        foreach (var marca in mercancia.Marca)
                    ////////////            Marcas.Add(new ComercioExteriorMercanciaDescripcionesEspecificas() { Marca = marca });

                    ////////////        ComercioExteriorMercancia exteriorMercancia = new ComercioExteriorMercancia()
                    ////////////        {
                    ////////////            CantidadAduana = mercancia.CantidadAduana,
                    ////////////            CantidadAduanaSpecified = true,
                    ////////////            FraccionArancelaria = mercancia.FraccionArancelaria,
                    ////////////            FraccionArancelariaSpecified = true,
                    ////////////            NoIdentificacion = mercancia.NoIdentificacion,
                    ////////////            UnidadAduana = mercancia.UnidadAduana,
                    ////////////            UnidadAduanaSpecified = true,
                    ////////////            ValorDolares = mercancia.ValorDolares,
                    ////////////            ValorUnitarioAduana = mercancia.ValorUnitarioAduana,
                    ////////////            ValorUnitarioAduanaSpecified = true,
                    ////////////            DescripcionesEspecificas = Marcas.ToArray()
                    ////////////        };


                    ////////////        comercioExteriorMercancias.Add(exteriorMercancia);
                    ////////////    }
                    ////////////    comercioExterior.Mercancias = comercioExteriorMercancias.ToArray();

                    ////////////    oComprobante.Complemento = new ComprobanteComplemento[1];
                    ////////////    oComprobante.Complemento[0] = new ComprobanteComplemento();

                    ////////////    XmlDocument docComercioExt = new XmlDocument();
                    ////////////    XmlSerializerNamespaces xmlNameSpaceComercioExt = new XmlSerializerNamespaces();
                    ////////////    xmlNameSpaceComercioExt.Add("cce11", "http://www.sat.gob.mx/ComercioExterior11");

                    ////////////    using (XmlWriter writer = docComercioExt.CreateNavigator().AppendChild())
                    ////////////    {
                    ////////////        new XmlSerializer(comercioExterior.GetType()).Serialize(writer, comercioExterior, xmlNameSpaceComercioExt);
                    ////////////    }
                    ////////////    oComprobante.Complemento[0].Any = new XmlElement[1];

                    ////////////    oComprobante.Complemento[0].Any[0] = docComercioExt.DocumentElement;

                    ////////////}

                    #endregion

                    break;
                case "E":
                    break;
                case "P":

                    #region Complemento Pagos
                    Pagos oPagos = new Pagos("1.0");
                    List<PagosPago> lstPagos = new List<PagosPago>();
                    PagosPago oPago = new PagosPago
                    {
                        MonedaP = DataInvoice.DataComprobante.Moneda
                    };

                    if (oPago.MonedaP != "MXN")
                    {
                        oPago.TipoCambioP = DataInvoice.DataComprobante.TipoDeCambio;
                        oPago.TipoCambioPSpecified = true;
                    }

                    oPago.FormaDePagoP = DataInvoice.DataComprobante.FormaPago;

                    if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacionFac != null)
                    {
                        if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacionFac.Count() != 0)
                            oPago.Monto = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion.Sum(s => s.ImpPagado);

                    }
                    else
                        if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion.Any(s => s.TipoCambioDR < 1 && s.TipoCambioDR != 0))
                        oPago.Monto = decimal.Round(DataInvoice.ListDataComprobantePagoRelacion.ListRelacion.Sum(s => s.ImpPagado / s.TipoCambioDR), 2);// DataInvoice.DataComprobante.TotalPago;
                    else
                        oPago.Monto = DataInvoice.DataComprobante.TotalPago;

                    oPago.FechaPago = DataInvoice.DataComprobante.FechaPago.Value.ToString("yyyy-MM-ddTHH:mm:ss");

                    if (DataInvoice.DataComprobante.numOperacion != "")
                        oPago.NumOperacion = DataInvoice.DataComprobante.numOperacion;

                    if (oPago.FormaDePagoP == "02" || oPago.FormaDePagoP == "03" || oPago.FormaDePagoP == "04" || oPago.FormaDePagoP == "05" || oPago.FormaDePagoP == "28" || oPago.FormaDePagoP == "29")
                        oPago.RfcEmisorCtaBen = DataInvoice.DataComprobante.RfcEmisorCtaBen;

                    oPago.DoctoRelacionado = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion.ToArray();

                    lstPagos.Add(oPago);

                    if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacionFac != null)
                    {
                        PagosPago oPagoFac = new PagosPago
                        {
                            MonedaP = DataInvoice.DataComprobante.Moneda,
                            Monto = DataInvoice.ListDataComprobantePagoRelacion.ListRelacionFac.Sum(s => s.ImpPagado)
                        };

                        if (oPagoFac.MonedaP != "MXN")
                        {
                            oPagoFac.TipoCambioP = DataInvoice.DataComprobante.TipoDeCambio;
                            oPagoFac.TipoCambioPSpecified = true;
                        }

                        oPagoFac.FormaDePagoP = "17";
                        oPagoFac.FechaPago = DataInvoice.DataComprobante.FechaPago.Value.ToString("yyyy-MM-ddTHH:mm:ss");
                        if (DataInvoice.DataComprobante.numOperacion != "")
                            oPago.NumOperacion = DataInvoice.DataComprobante.numOperacion;

                        if (oPagoFac.FormaDePagoP == "02" || oPagoFac.FormaDePagoP == "03" || oPagoFac.FormaDePagoP == "04" || oPagoFac.FormaDePagoP == "05" || oPagoFac.FormaDePagoP == "28" || oPagoFac.FormaDePagoP == "29")
                            oPagoFac.RfcEmisorCtaBen = DataInvoice.DataComprobante.RfcEmisorCtaBen;

                        oPagoFac.DoctoRelacionado = DataInvoice.ListDataComprobantePagoRelacion.ListRelacionFac.ToArray();

                        lstPagos.Add(oPagoFac);
                    }

                    oPagos.Pago = lstPagos.ToArray();

                    oComprobante.Complemento = new ComprobanteComplemento[1];
                    oComprobante.Complemento[0] = new ComprobanteComplemento();

                    XmlDocument docPago = new XmlDocument();
                    XmlSerializerNamespaces xmlNameSpacePago = new XmlSerializerNamespaces();
                    xmlNameSpacePago.Add("pago10", "http://www.sat.gob.mx/Pagos");

                    using (XmlWriter writer = docPago.CreateNavigator().AppendChild())
                    {
                        new XmlSerializer(oPagos.GetType()).Serialize(writer, oPagos, xmlNameSpacePago);
                    }
                    oComprobante.Complemento[0].Any = new XmlElement[1];
                    oComprobante.Complemento[0].Any[0] = docPago.DocumentElement;
                    #endregion

                    break;
                case "T":
                    #region Complemento Traslado(carta porte)

                    if (DataInvoice.CartaPorte != null)
                    {
                        CartaPorte oCartaPorte = DataInvoice.CartaPorte;


                        oComprobante.Complemento = new ComprobanteComplemento[1];
                        oComprobante.Complemento[0] = new ComprobanteComplemento();

                        XmlDocument docCaratPorte = new XmlDocument();
                        XmlSerializerNamespaces xmlNameSpaceCartaP = new XmlSerializerNamespaces();
                        xmlNameSpaceCartaP.Add("cartaporte20", "http://www.sat.gob.mx/CartaPorte20");

                        using (XmlWriter writer = docCaratPorte.CreateNavigator().AppendChild())
                        {
                            new XmlSerializer(oCartaPorte.GetType()).Serialize(writer, oCartaPorte, xmlNameSpaceCartaP);
                        }
                        oComprobante.Complemento[0].Any = new XmlElement[1];

                        oComprobante.Complemento[0].Any[0] = docCaratPorte.DocumentElement;

                    }



                    #endregion
                    break;

            }


            /*================================================================================*/
            /*-----------Se agrega Nodod leyendas Fiscales, asi como sus nameSpace------------*/
            /*===============================================================================*/
            #region Leyendas

            if (DataInvoice.DataComprobante.TipoDeComprobante == "I")
            {
                if (DataInvoice.DataLeyendasFiscales != null)
                {
                    if (DataInvoice.DataLeyendasFiscales.leyendasFisc != null && DataInvoice.DataLeyendasFiscales.leyendasFisc.Leyenda.Count() > 0)
                    {
                        oComprobante.Complemento = new ComprobanteComplemento[1];
                        oComprobante.Complemento[0] = new ComprobanteComplemento();
                        XmlDocument doc = new XmlDocument();


                        XmlSerializerNamespaces xmlNameSpace = new XmlSerializerNamespaces();


                        //xmlNameSpace.Add("xsi", "http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd");
                        xmlNameSpace.Add("leyendasFisc", "http://www.sat.gob.mx/leyendasFiscales");

                        XmlSerializer xmlSerializer = new XmlSerializer(typeof(LeyendasFiscales));
                        string sXlm = "";
                        using (var sww = new StringWriterWithEncoding(Encoding.UTF8))
                        {
                            using (XmlWriter writter = XmlWriter.Create(sww))
                            {

                                xmlSerializer.Serialize(writter, DataInvoice.DataLeyendasFiscales.leyendasFisc, xmlNameSpace);
                                sXlm = sww.ToString();
                            }

                        }
                        doc.LoadXml(sXlm);
                        oComprobante.Complemento[0].Any = new XmlElement[1];
                        oComprobante.Complemento[0].Any[0] = doc.DocumentElement;

                        InvoiceLegend = true;
                    }

                }

            }

            #endregion

            #endregion

            //196
            //95
            //50

            //Creamos el xml
            CreateXML(oComprobante, Url_Initial);



            string cadenaOriginal = "";

            XslCompiledTransform transformador = new XslCompiledTransform(true);
            //try
            //{
            //    string pathxsl = Path.Combine(DefaulFolderXSLT, "cadenaoriginal_3_3.xslt");
            //    transformador.Load(pathxsl);
            //}
            //catch 
            //{
            string pathxsl = Path.Combine(DefaulFolderXSLT, "_cadenaoriginal_3_3.xslt");
            transformador.Load(pathxsl);

            //}


            using (StringWriter sw = new StringWriter())
            using (XmlWriter xwo = XmlWriter.Create(sw, transformador.OutputSettings))
            {
                transformador.Transform(Url_Initial, xwo);
                cadenaOriginal = sw.ToString();
            }


            SelloDigital oSelloDigital = new SelloDigital();
            oComprobante.Certificado = oSelloDigital.Certificado(this.PathCer);
            oComprobante.Sello = oSelloDigital.Sellar(cadenaOriginal, this.PathKey, this.PrivateKey);

            CreateXML(oComprobante, Url_Initial);



        }

        private void CreateXML(Comprobante comprobante, string pathXML)
        {

            XmlSerializerNamespaces xmlNameSpace = new XmlSerializerNamespaces();
            xmlNameSpace.Add("cfdi", "http://www.sat.gob.mx/cfd/3");
            xmlNameSpace.Add("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
            xmlNameSpace.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");


            string SchemaLocation = "http://www.sat.gob.mx/cfd/3 http://www.sat.gob.mx/sitio_internet/cfd/3/cfdv33.xsd";

            switch (comprobante.Serie.ToString())
            {
                case "I":

                    if (InvoiceLegend)
                    {
                        xmlNameSpace.Add("leyendasFisc", "http://www.sat.gob.mx/leyendasFiscales");
                        SchemaLocation += " http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd "; ;
                        //comprobante.xsiSchemaLocation = " http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd";
                    }

                    if (ComercioExteior)
                    {
                        xmlNameSpace.Add("cce11", "http://www.sat.gob.mx/ComercioExterior11");
                        SchemaLocation += " http://www.sat.gob.mx/ComercioExterior11 http://www.sat.gob.mx/sitio_internet/cfd/ComercioExterior11/ComercioExterior11.xsd";
                    }

                    comprobante.xsiSchemaLocation = SchemaLocation;
                    break;
                case "P":
                    comprobante.xsiSchemaLocation = "http://www.sat.gob.mx/cfd/3 http://www.sat.gob.mx/sitio_internet/cfd/3/cfdv33.xsd  http://www.sat.gob.mx/Pagos http://www.sat.gob.mx/sitio_internet/cfd/Pagos/Pagos10.xsd";
                    xmlNameSpace.Add("pago10", "http://www.sat.gob.mx/Pagos");
                    break;
                case "T":
                    xmlNameSpace.Add("cartaporte20", "http://www.sat.gob.mx/CartaPorte20");
                    SchemaLocation += " http://www.sat.gob.mx/CartaPorte20 http://www.sat.gob.mx/sitio_internet/cfd/CartaPorte/CartaPorte20.xsd";
                    //SchemaLocation = "http://www.sat.gob.mx/cfd/3 http://www.sat.gob.mx/sitio_internet/cfd/3/cfdv33.xsd http://www.sat.gob.mx/CartaPorte20 http://www.sat.gob.mx/sitio_internet/cfd/CartaPorte/CartaPorte20.xsd";
                    comprobante.xsiSchemaLocation = SchemaLocation;

                    break;

            }



            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Comprobante));

            string sXlm = "";

            using (var sww = new StringWriterWithEncoding(Encoding.UTF8))
            {
                using (XmlWriter writter = XmlWriter.Create(sww))
                {
                    xmlSerializer.Serialize(writter, comprobante, xmlNameSpace);
                    sXlm = sww.ToString();
                }

            }


            File.WriteAllText(pathXML, sXlm);
        }

        public Comprobante XMlToClassSAT(string fullPathXML)
        {
            Comprobante oComprobante;
            try
            {
                //string fullPath = pathXML;//HttpContext.Current.Server.MapPath(pathXML);

                XmlSerializer oSerializer = new XmlSerializer(typeof(Comprobante));

                using (StreamReader reader = new StreamReader(fullPathXML))
                {
                    //aqui deserializamos
                    oComprobante = (Comprobante)oSerializer.Deserialize(reader);

                    //complementos
                    foreach (var oComplemento in oComprobante.Complemento)
                    {
                        foreach (var oComplementoInterior in oComplemento.Any)
                        {
                            if (oComplementoInterior.Name.Contains("TimbreFiscalDigital"))
                            {

                                XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
                                using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                                {

                                    oComprobante.TimbreFiscalDigital =
                                          (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
                                }

                            }
                        }
                    }

                    return oComprobante;
                }
            }
            catch (Exception e)
            {
                return null;
            }


        }

     
        public Comprobante XMlToClassSATWithOutTimbreFiscalDigital(string fullPathXML)
        {
            Comprobante oComprobante;
            try
            {


                XmlSerializer oSerializer = new XmlSerializer(typeof(Comprobante));

                using (StreamReader reader = new StreamReader(fullPathXML))
                {
                    //aqui deserializamos
                    oComprobante = (Comprobante)oSerializer.Deserialize(reader);

                    return oComprobante;
                }
            }
            catch (Exception e)
            {
                return null;
            }


        }

        public string GeneradorCadenas(string PathXMLTimbrado)
        {
            //Cargar el XML



            StreamReader reader = new StreamReader(PathXMLTimbrado);

            XPathDocument myXPathDoc = new XPathDocument(reader);

            //Cargando el XSLT
            XslCompiledTransform myXslTrans = new XslCompiledTransform();
            //try
            //{
            string pathxsl = DefaulFolderXSLT + "_cadenaoriginal_3_3.xslt";
            myXslTrans.Load(pathxsl);
            //}
            //catch
            //{

            //    string pathxsl = DefaulFolderXSLT + "1_cadenaoriginal_3_3.xslt";
            //    myXslTrans.Load(pathxsl);
            //}


            StringWriter str = new StringWriter();
            XmlTextWriter myWriter = new XmlTextWriter(str);

            //Aplicando transformacion
            myXslTrans.Transform(myXPathDoc, null, myWriter);

            //Resultado
            string result = str.ToString();

            //Fin del programa.

            return result;
        }

    }
}
