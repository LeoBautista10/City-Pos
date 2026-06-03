using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Xsl;
using XSDToXML.Utils;


namespace ITNS.ERP.Services.Stamped.llenarXML.v4
{
    public class CreateXmlv4 : I_LlenarXML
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

        //private readonly string DefaulFolderXSLT = HttpContext.Current == null ? HostingEnvironment.MapPath("~/Files/SAT_Files/") : HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");
        
        static string GetSatFolder()
        {
            
            string ruta = System.Configuration.ConfigurationManager.AppSettings["SATFilesPath"];

            if (!string.IsNullOrWhiteSpace(ruta))
            {
                
                if (ruta.StartsWith("~") && HttpContext.Current != null)
                    return HttpContext.Current.Server.MapPath(ruta);

                return ruta; 
            }

      
            return HttpContext.Current == null
                ? HostingEnvironment.MapPath("~/Files/SAT_Files/")
                : HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");
        }
        private readonly string DefaulFolderXSLT = GetSatFolder();
        private List<XmlElement> Lst_Complementos = new List<XmlElement>();
        private List<XmlElement> Lst_Addendas = new List<XmlElement>();

        public void CreateXmls(bool CurrentAppPruduction)
        {

            
            //Llenar la clase COMPROBANTE--------------------------------------------------------
            cfdv40.Comprobante oComprobante = new cfdv40.Comprobante
            {
                Version = "4.0",
                Serie = string.IsNullOrEmpty(DataInvoice.DataComprobante.Serie) ? DataInvoice.DataComprobante.TipoDeComprobante : DataInvoice.DataComprobante.Serie, //DataInvoice.DataComprobante.TipoDeComprobante,
                Folio = FolioInvoice,
                Fecha = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),

                NoCertificado = DataInvoice.DataComprobante.NumeroCertificado,
                SubTotal = (DataInvoice.DataComprobante.TipoDeComprobante == "P" || DataInvoice.DataComprobante.TipoDeComprobante == "T") ? 0 : DataInvoice.DataComprobante.SubTotal,
                Moneda = (DataInvoice.DataComprobante.TipoDeComprobante == "P" || DataInvoice.DataComprobante.TipoDeComprobante == "T") ? "XXX" : DataInvoice.DataComprobante.Moneda,

                Total = DataInvoice.DataComprobante.Total,
                TipoDeComprobante = DataInvoice.DataComprobante.TipoDeComprobante,

                //Exportacion
                ///"01". no aplica
                /// "02", se debe incluir el“Complemento para Comercio Exterior”.
               // Exportacion = DataInvoice.ComercioExterior != null ? "02" : "01",
               Exportacion=DataInvoice.ComercioExterior20!= null ? "02" : "01",
                LugarExpedicion = DataInvoice.DataComprobante.CodigoPostal,
                

            };

            if (CurrentAppPruduction == false)
            {
                // Obtener la hora UTC actual
                DateTime utcNow = DateTime.UtcNow;

                // Buscar la zona horaria de Pacific Time
                TimeZoneInfo pacificZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

                // Convertir la hora UTC a Pacific Time (automáticamente ajusta DST)
                DateTime pacificTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, pacificZone);

                oComprobante.Fecha = pacificTime.ToString("yyyy-MM-ddTHH:mm:ss");
            }


            if (DataInvoice.DataComprobante.Descuento > 0)
            {
                oComprobante.Descuento = DataInvoice.DataComprobante.Descuento;
                oComprobante.DescuentoSpecified = true;
            }

            if (DataInvoice.DataComprobante.TipoDeComprobante != "P" && DataInvoice.DataComprobante.TipoDeComprobante != "T")
            {
                oComprobante.CondicionesDePago = DataInvoice.DataComprobante.CondicionesDePago;
                if (DataInvoice.DataComprobante.Moneda != "MXN")
                {
                    oComprobante.TipoCambio = DataInvoice.DataComprobante.TipoDeCambio;
                    oComprobante.TipoCambioSpecified = true;
                }

                oComprobante.FormaPago = DataInvoice.DataComprobante.FormaPago;// "99";//DataInvoice.DataComprobante.FormaPago;
                oComprobante.FormaPagoSpecified = true;
                oComprobante.MetodoPago = DataInvoice.DataComprobante.MetodoPago;// "PPD";//DataInvoice.DataComprobante.MetodoPago;
                oComprobante.MetodoPagoSpecified = true;
                oComprobante.CondicionesDePago = DataInvoice.DataComprobante.CondicionesDePago;//"30 dias";


            }


            ///oComprobante.LugarExpedicion = DataInvoice.DataComprobante.CodigoPostal;

            if (DataInvoice.CFDIRelacionados != null)
            {
                //oComprobante.CfdiRelacionados = new ComprobanteCfdiRelacionados
                //{
                //    TipoRelacion = DataInvoice.CFDIRelacionados.TipoRelacion,
                //    CfdiRelacionado = DataInvoice.CFDIRelacionados.ListCFDIRelacionado.ToArray()
                //};

                List<cfdv40.ComprobanteCfdiRelacionadosCfdiRelacionado> CfdiRelacionadosItem = new List<cfdv40.ComprobanteCfdiRelacionadosCfdiRelacionado>();

                foreach (var item in DataInvoice.CFDIRelacionados.ListCFDIRelacionado)
                {
                    CfdiRelacionadosItem.Add(new cfdv40.ComprobanteCfdiRelacionadosCfdiRelacionado()
                    {
                        UUID = item.UUID
                    });
                }



                List<cfdv40.ComprobanteCfdiRelacionados> CfdiRelacionados = new List<cfdv40.ComprobanteCfdiRelacionados>
                {
                    new cfdv40.ComprobanteCfdiRelacionados()
                    {
                        TipoRelacion = DataInvoice.CFDIRelacionados.TipoRelacion,
                        CfdiRelacionado = CfdiRelacionadosItem.ToArray()
                    }
                };



                oComprobante.CfdiRelacionados = CfdiRelacionados.ToArray();



            }

            oComprobante.Emisor = new cfdv40.ComprobanteEmisor
            {
                Rfc = DataInvoice.DataEmisor.RFCEmisor,
                Nombre = DataInvoice.DataEmisor.RazonSocial,
                //Nombre =Utilities.Helpers. SecuenciasDeEscape( DataInvoice.DataEmisor.RazonSocial),
                RegimenFiscal = DataInvoice.DataEmisor.RegimenFiscal
            };

            oComprobante.Receptor = new cfdv40.ComprobanteReceptor
            {
                //Nombre = Utilities.Helpers.SecuenciasDeEscape( DataInvoice.DataReceptor.RazonSocial),
                Nombre = DataInvoice.DataReceptor.RazonSocial,

                Rfc = DataInvoice.DataReceptor.RFC,
                UsoCFDI = DataInvoice.DataComprobante.TipoDeComprobante == "P" ? "CP01" : DataInvoice.DataReceptor.UsoCFDI,///CP01 para pagos, obligatorio
                NumRegIdTrib = DataInvoice.DataReceptor.NumRegIdTrib,
                ResidenciaFiscal = DataInvoice.DataReceptor.RecidenciaFIscal,
                ResidenciaFiscalSpecified = true,
                DomicilioFiscalReceptor = DataInvoice.DataReceptor.DomicioFIscal,
                RegimenFiscalReceptor = DataInvoice.DataReceptor.RegimenFiscalReceptor// "601",


            };

            //oComprobante.Conceptos = DataInvoice.ListDataComprobanteConcepto.ListConceptos.ToArray();// lstConceptos.ToArray();

            List<cfdv40.ComprobanteConcepto> Lst_conceptos = new List<cfdv40.ComprobanteConcepto>();
            List<cfdv40.ComprobanteConceptoImpuestosTraslado> LstAll_TaxTrasladados = new List<cfdv40.ComprobanteConceptoImpuestosTraslado>();

            List<cfdv40.ComprobanteImpuestosRetencion> lstImpuestosRetencions = new List<cfdv40.ComprobanteImpuestosRetencion>();

            cfdv40.ComprobanteImpuestos oIMPUESTOS = new cfdv40.ComprobanteImpuestos();
            //cfdv40.ComprobanteImpuestosTraslado oIT = new cfdv40.ComprobanteImpuestosTraslado();
            cfdv40.ComprobanteImpuestosRetencion IR = new cfdv40.ComprobanteImpuestosRetencion();

            decimal Impuesto = 0, ImpuestoRetencion = 0, TasaRetencionIva = 0;
            bool AddTax = false, addTaxRetention = false;
            if (DataInvoice.ListDataComprobanteConcepto.ListConceptos != null)
            {
                bool _Impuesto = true;

                if (DataInvoice.DataComprobante.TipoDeComprobante == "P" || DataInvoice.DataComprobante.TipoDeComprobante == "T")
                    _Impuesto = false;

             
                foreach (var item in DataInvoice.ListDataComprobanteConcepto.ListConceptos.AsParallel())
                {
                    /*
                     * 01 No objeto de impuesto.
                     * 02 Sí objeto de impuesto.
                     * 03 Sí objeto de impuesto y no obligado al desglose.
                     * 04 Sí objeto del impuesto y no causa impuesto.
                     */
                    var concepto = new cfdv40.ComprobanteConcepto()
                    {
                        ClaveProdServ = item.ClaveProdServ,
                        ClaveUnidad = item.ClaveUnidad.TrimEnd(),
                        Cantidad = item.Cantidad,
                        //Unidad = item.Unidad?.TrimEnd(),

                        Descripcion = Utilities.Helpers.SecuenciasDeEscape( item.Descripcion.TrimEnd()),
                        ValorUnitario = item.ValorUnitario,
                        Descuento = item.Descuento,
                        DescuentoSpecified = item.DescuentoSpecified,
                        Importe = item.Importe,
                        ObjetoImp = _Impuesto ? "02" : "01"
                        //ObjetoImp = DataInvoice.DataComprobante.TipoDeComprobante=="P"?"01": "02"//Si objeto de impuesto


                    };
                  

                    if ((item.Descuento == item.Importe) && _Impuesto)
                    {
                        concepto.ObjetoImp = "04";
                    }

                    if(DataInvoice.ComercioExterior20 != null && item.Descuento == item.Importe)
                    {
                        concepto.ObjetoImp = "01";
                    }


                    if (!string.IsNullOrEmpty(item.Unidad))
                        concepto.Unidad = Utilities.Helpers.SecuenciasDeEscape(item.Unidad.TrimEnd());



                    if (!string.IsNullOrEmpty(item.NoIdentificacion))
                        concepto.NoIdentificacion = item.NoIdentificacion;
                    //  item.Impuestos

            
                    if (item.Impuestos != null && concepto.ObjetoImp == "02")
                    {
                        concepto.Impuestos = new cfdv40.ComprobanteConceptoImpuestos();

                        if (item.Impuestos.Traslados != null)
                        {
                            //concepto.Impuestos.Traslados = new cfdv40.ComprobanteConceptoImpuestosTraslado();
                            List<cfdv40.ComprobanteConceptoImpuestosTraslado> imp_trasladados = new List<cfdv40.ComprobanteConceptoImpuestosTraslado>();

                            foreach (var ImpTras in item.Impuestos.Traslados.AsParallel())
                            {
                                imp_trasladados.Add(new cfdv40.ComprobanteConceptoImpuestosTraslado()
                                {
                                    Base = ImpTras.Base,
                                    Importe =decimal.Round( ImpTras.Importe,6),
                                    ImporteSpecified = ImpTras.ImporteSpecified,
                                    Impuesto = ImpTras.Impuesto,
                                    TasaOCuota = ImpTras.TasaOCuota,
                                    TasaOCuotaSpecified = ImpTras.TasaOCuotaSpecified,
                                    TipoFactor = ImpTras.TipoFactor
                                });



                            }

                            LstAll_TaxTrasladados.AddRange(imp_trasladados);
                            concepto.Impuestos.Traslados = imp_trasladados.ToArray();


                            Impuesto += item.Impuestos.Traslados.Sum(a => a.Importe);
                            AddTax = true;
                        }

                        if (item.Impuestos.Retenciones != null)
                        {
                            List<cfdv40.ComprobanteConceptoImpuestosRetencion> lst_retenciones = new List<cfdv40.ComprobanteConceptoImpuestosRetencion>();
                            foreach (var RetencionItem in item.Impuestos.Retenciones)
                            {
                                lst_retenciones.Add(new cfdv40.ComprobanteConceptoImpuestosRetencion()
                                {
                                    Base = RetencionItem.Base,
                                    Importe =decimal.Round( RetencionItem.Importe,6),
                                    Impuesto = RetencionItem.Impuesto,
                                    TasaOCuota = RetencionItem.TasaOCuota,
                                    TipoFactor = RetencionItem.TipoFactor,
                                });

                                //lstImpuestosRetencions.Add(new cfdv40.ComprobanteImpuestosRetencion()
                                //{
                                //    Importe = RetencionItem.Importe,
                                //    Impuesto = RetencionItem.Impuesto, 

                                //});

                            }
                            concepto.Impuestos.Retenciones = lst_retenciones.ToArray();

                            ImpuestoRetencion += item.Impuestos.Retenciones.Sum(a => a.Importe);
                            addTaxRetention = true;
                            TasaRetencionIva = item.Impuestos.Retenciones.Select(a => a.TasaOCuota).FirstOrDefault();
                        }

                    }

                    Lst_conceptos.Add(concepto);

                }
            }

            oComprobante.Conceptos = Lst_conceptos.ToArray();
            /*===============================================================================*/
            /*-------------Agregar Nodo impuestos--------------------------------------------*/
            /*===============================================================================*/
            if (AddTax)
            {
                List<cfdv40.ComprobanteImpuestosTraslado> lstImpuestoTRANSLADADOS = new List<cfdv40.ComprobanteImpuestosTraslado>();
                List<cfdv40.ComprobanteImpuestosRetencion> lstImpuestoRETENCION = new List<cfdv40.ComprobanteImpuestosRetencion>();


               var LstImpuestosTrasladados= oComprobante.Conceptos.Where(a => a.Impuestos.Traslados.Count() > 0)
                                      .Select(a => a.Impuestos.Traslados)
                                      .ToList();

                
                


                foreach (var tax in LstAll_TaxTrasladados.GroupBy(a => new { a.Impuesto, a.TipoFactor, a.TasaOCuota }))
                {
                    var TaxByType = LstAll_TaxTrasladados.Where(a => a.Impuesto == tax.Key.Impuesto && a.TipoFactor == tax.Key.TipoFactor && a.TasaOCuota == tax.Key.TasaOCuota);
                    lstImpuestoTRANSLADADOS.Add(new cfdv40.ComprobanteImpuestosTraslado
                    {
                        Base=Math.Round( TaxByType.Sum(a => a.Base),2,MidpointRounding.AwayFromZero),
                        Importe =Math.Round( TaxByType.Sum(a=>a.Importe),2, MidpointRounding.AwayFromZero),
                        ImporteSpecified=true,
                        TasaOCuota = tax.Key.TasaOCuota,
                        TasaOCuotaSpecified=true,
                        TipoFactor = tax.Key.TipoFactor,
                        
                        Impuesto =tax.Key.Impuesto
                    });
                }

        
                oIMPUESTOS.TotalImpuestosTrasladados = Math.Round(Impuesto, 2,MidpointRounding.AwayFromZero); //Utilities.Tofixed._Tofixed(Impuesto, 2);
                oIMPUESTOS.TotalImpuestosTrasladadosSpecified = true;

                //////////oIT.Importe = Impuesto;
                //////////oIT.ImporteSpecified = true;
                //////////oIT.Impuesto = "002";
                //////////oIT.TipoFactor = "Tasa";
                ////////////oIT.TasaOCuota = 0.160000m;
                //////////oIT.TasaOCuota = DataInvoice.ListDataComprobanteConcepto.ListConceptos.FirstOrDefault().Impuestos.Traslados.FirstOrDefault().TasaOCuota;
                //////////oIT.TasaOCuotaSpecified = true;
                ////////////oIT.Base = lstImpuestoTRANSLADADOS.Sum(a => a.Base);
                //////////oIT.Base = oComprobante.Conceptos.Sum(a => a.Importe);


                oIMPUESTOS.Traslados = lstImpuestoTRANSLADADOS.ToArray();

                if (addTaxRetention)
                {
                    oIMPUESTOS.TotalImpuestosRetenidos = Utilities.Tofixed._Tofixed(ImpuestoRetencion, 2);
                    oIMPUESTOS.TotalImpuestosRetenidosSpecified = true;
                    IR.Importe = ImpuestoRetencion;
                    IR.Impuesto = "002";///Si objeto de impuesto, se tiene que desglosar los impuestos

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
                    if (DataInvoice.ComercioExterior20 != null)
                    {
                        foreach(var item in DataInvoice.ComercioExterior20.Mercancias)
                        {
                            item.CantidadAduana = decimal.Round(item.CantidadAduana, 2);
                            item.ValorUnitarioAduana= decimal.Round(item.ValorUnitarioAduana, 2);
                            item.ValorDolares = decimal.Round(item.ValorDolares, 2);
                        }

                        ComercioExteior = true;

                        XmlDocument docComercioExt20 = new XmlDocument();
                        XmlSerializerNamespaces xmlNameSpaceComercioExt = new XmlSerializerNamespaces();
                        xmlNameSpaceComercioExt.Add("cce20", "http://www.sat.gob.mx/ComercioExterior20");

                        using (XmlWriter writer = docComercioExt20.CreateNavigator().AppendChild())
                        {
                            new XmlSerializer(DataInvoice.ComercioExterior20.GetType()).Serialize(writer, DataInvoice.ComercioExterior20, xmlNameSpaceComercioExt);
                        }

                        Lst_Complementos.Add(docComercioExt20.DocumentElement);
                     
                    }





                    #endregion

                    #region Complemento Traslado(carta porte)

                    //if (DataInvoice.CartaPorte != null)
                    if (DataInvoice.CartaPorte31 != null)
                    {
                        //CartaPorte oCartaPorte = DataInvoice.CartaPorte;
                        //CartPorte30.CartaPorte oCartaPorte = DataInvoice.CartaPorte30;
                        CartaPorte31.CartaPorte oCartaPorte = DataInvoice.CartaPorte31;

                        oComprobante.Complemento = new cfdv40.ComprobanteComplemento[1];
                        oComprobante.Complemento[0] = new cfdv40.ComprobanteComplemento();

                        XmlDocument docCaratPorte = new XmlDocument();
                        XmlSerializerNamespaces xmlNameSpaceCartaP = new XmlSerializerNamespaces();
                        //xmlNameSpaceCartaP.Add("cartaporte20", "http://www.sat.gob.mx/CartaPorte20");
                        //xmlNameSpaceCartaP.Add("cartaporte30", "http://www.sat.gob.mx/CartaPorte30");
                        xmlNameSpaceCartaP.Add("cartaporte31", "http://www.sat.gob.mx/CartaPorte31");

                        using (XmlWriter writer = docCaratPorte.CreateNavigator().AppendChild())
                        {
                            new XmlSerializer(oCartaPorte.GetType()).Serialize(writer, oCartaPorte, xmlNameSpaceCartaP);
                        }


                        Lst_Complementos.Add(docCaratPorte.DocumentElement);
                    }
                    #endregion


                    #region Complemento ImpuestoLocal

                    //if (DataInvoice.CartaPorte != null)
                    if (DataInvoice.Imp_local != null)
                    {
                        Imp_local.ImpuestosLocales oImp_local = DataInvoice.Imp_local;

                        oComprobante.Complemento = new cfdv40.ComprobanteComplemento[1];
                        oComprobante.Complemento[0] = new cfdv40.ComprobanteComplemento();

                        XmlDocument docoImp_local = new XmlDocument();
                        XmlSerializerNamespaces xmlNameSpaceCartaP = new XmlSerializerNamespaces(); 
                        xmlNameSpaceCartaP.Add("implocal", "http://www.sat.gob.mx/implocal");

                        using (XmlWriter writer = docoImp_local.CreateNavigator().AppendChild())
                        {
                            new XmlSerializer(oImp_local.GetType()).Serialize(writer, oImp_local, xmlNameSpaceCartaP);
                        }


                        Lst_Complementos.Add(docoImp_local.DocumentElement);
                    }
                    #endregion

                    break;
                case "E":
                    break;
                case "P":

                    #region Complemento Pagos

                    PagosPago oPago = new PagosPago
                    {
                        MonedaP = DataInvoice.DataComprobante.Moneda,
                        TipoCambioP = 1,
                        TipoCambioPSpecified = true

                    };
                    //
                    //decimal TCPago = 1;
                    //if (DataInvoice.DataComprobante.Moneda != "MXN")
                    //TCPago = DataInvoice.DataComprobante.TipoDeCambio;




                    decimal _EquivalenciaDR = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.FirstOrDefault(a => a.EquivalenciaDRSpecified).EquivalenciaDR;
                    decimal tc = 1;// DataInvoice.DataComprobante.TipoDeCambio;
                    //DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.FirstOrDefault(a => a.EquivalenciaDRSpecified).EquivalenciaDR= Utilities.Tofixed._Tofixed(_EquivalenciaDR,6);


                    if (oPago.MonedaP != "MXN")
                    {
                        oPago.TipoCambioP = Utilities.Tofixed._Tofixed(DataInvoice.DataComprobante.TipoDeCambio, 4);
                        oPago.TipoCambioPSpecified = true;
                        tc = oPago.TipoCambioP;

                    }

                    Pagos oPagos = new Pagos
                    {
                        Totales = new PagosTotales()
                    };

                    List<PagosPagoImpuestosPTrasladoP> ImpuestosP_TrasladosP = new List<PagosPagoImpuestosPTrasladoP>();

                    List<PagosPagoImpuestosPRetencionP> ImpuestosP_RetenidosP = new List<PagosPagoImpuestosPRetencionP>();

                    #region Impuestos Retenidos


                    foreach (var item in DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Where(a => a.ImpuestosDR.RetencionesDR != null))
                    {
                        foreach (var retencion in item.ImpuestosDR.RetencionesDR)
                        {
                            var yy = retencion.ImpuestoDR;
                            if (ImpuestosP_RetenidosP.Any(a => a.ImpuestoP == retencion.ImpuestoDR))
                            {
                                ImpuestosP_RetenidosP.Where(a => a.ImpuestoP == retencion.ImpuestoDR).FirstOrDefault().ImporteP += decimal.Round(retencion.ImporteDR * tc, 2);
                            }
                            else
                            {
                                ImpuestosP_RetenidosP.Add(new PagosPagoImpuestosPRetencionP()
                                {
                                    ImporteP = decimal.Round(retencion.ImporteDR * tc, 2),
                                    ImpuestoP = retencion.ImpuestoDR

                                });
                            }


                        }
                    }
                    //001=ISR
                    //002=IVA
                    //003=IEPS
                    oPagos.Totales.TotalRetencionesISRSpecified = ImpuestosP_RetenidosP.Any(a => a.ImpuestoP == "001");
                    oPagos.Totales.TotalRetencionesISR = oPagos.Totales.TotalRetencionesISRSpecified ? ImpuestosP_RetenidosP.Where(a => a.ImpuestoP == "001").Sum(a => a.ImporteP) : 0;

                    oPagos.Totales.TotalRetencionesIVASpecified = ImpuestosP_RetenidosP.Any(a => a.ImpuestoP == "002");
                    oPagos.Totales.TotalRetencionesIVA = oPagos.Totales.TotalRetencionesIVASpecified ? ImpuestosP_RetenidosP.Where(a => a.ImpuestoP == "002").Sum(a => a.ImporteP) : 0;

                    oPagos.Totales.TotalRetencionesIEPSSpecified = ImpuestosP_RetenidosP.Any(a => a.ImpuestoP == "003");
                    oPagos.Totales.TotalRetencionesIEPS = oPagos.Totales.TotalRetencionesISRSpecified ? ImpuestosP_RetenidosP.Where(a => a.ImpuestoP == "003").Sum(a => a.ImporteP) : 0;




                    #endregion

                    #region Impuestos trasladados

                    //IVA Excento
                    if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Any(a => a.ImpuestosDR.TrasladosDR.Any(b => !b.TasaOCuotaDRSpecified)))
                    {
                        oPagos.Totales.TotalTrasladosBaseIVAExento = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => !b.TasaOCuotaDRSpecified && b.ImporteDRSpecified).Sum(c => c.ImporteDR));
                        oPagos.Totales.TotalTrasladosBaseIVAExentoSpecified = true;
                    }

                    ///IVA 0
                    if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Any(a => a.ImpuestosDR.TrasladosDR.Any(b => b.TasaOCuotaDR == 0)))
                    {
                        decimal _TotalTrasladosBaseIVA0 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 0.0000m).Sum(c => c.BaseDR/a.EquivalenciaDR));

                        decimal _TotalTrasladosImpuestoIVA0 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 0.0000m).Sum(c => c.ImporteDR/a.EquivalenciaDR));

                        if (DataInvoice.DataComprobante.Moneda == DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.FirstOrDefault().MonedaDR)
                        {
                            //_TotalTrasladosBaseIVA0 = decimal.Round(_TotalTrasladosBaseIVA0, 2);
                            //_TotalTrasladosImpuestoIVA0 = decimal.Round(_TotalTrasladosImpuestoIVA0, 2);

                            _TotalTrasladosBaseIVA0 = Math.Round(_TotalTrasladosBaseIVA0, 2, MidpointRounding.AwayFromZero);
                            _TotalTrasladosImpuestoIVA0 = Math.Round(_TotalTrasladosImpuestoIVA0, 2, MidpointRounding.AwayFromZero);

                            oPagos.Totales.TotalTrasladosBaseIVA0 = _TotalTrasladosBaseIVA0;
                            oPagos.Totales.TotalTrasladosImpuestoIVA0 = _TotalTrasladosImpuestoIVA0;

                            oPagos.Totales.TotalTrasladosBaseIVA0 *= oPago.TipoCambioP;
                            oPagos.Totales.TotalTrasladosBaseIVA0Specified = true;

                            oPagos.Totales.TotalTrasladosImpuestoIVA0 *= oPago.TipoCambioP;
                            ////// oPagos.Totales.TotalTrasladosImpuestoIVA16 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2);
                            oPagos.Totales.TotalTrasladosImpuestoIVA0Specified = true;

                            ///oPagos.Totales.MontoTotalPagos += decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA0 + oPagos.Totales.TotalTrasladosImpuestoIVA0, 2);
                           oPagos.Totales.MontoTotalPagos += Math.Round(oPagos.Totales.TotalTrasladosBaseIVA0 + oPagos.Totales.TotalTrasladosImpuestoIVA0, 2, MidpointRounding.AwayFromZero);

                            ////oPagos.Totales.TotalTrasladosImpuestoIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA0, 2);
                            oPagos.Totales.TotalTrasladosImpuestoIVA0 = Math.Round(oPagos.Totales.TotalTrasladosImpuestoIVA0, 2,MidpointRounding.AwayFromZero);
                            ////oPagos.Totales.TotalTrasladosBaseIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA0, 2);
                             oPagos.Totales.TotalTrasladosBaseIVA0 = Math.Round(oPagos.Totales.TotalTrasladosBaseIVA0, 2,MidpointRounding.AwayFromZero);

                            ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                            {

                                BaseP = _TotalTrasladosBaseIVA0,
                                ImpuestoP = "002",
                                TipoFactorP = "Tasa",
                                TasaOCuotaP = 0.000000m,
                                ImporteP = _TotalTrasladosImpuestoIVA0,
                                TasaOCuotaPSpecified = true,
                                ImportePSpecified = true,

                            });

                            // oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos, 2);
                        }
                        else
                        {

                            oPagos.Totales.TotalTrasladosBaseIVA0 = _TotalTrasladosBaseIVA0;
                            oPagos.Totales.TotalTrasladosImpuestoIVA0 = _TotalTrasladosImpuestoIVA0;


                            if (_EquivalenciaDR != oPago.TipoCambioP)
                            {
                                if (_EquivalenciaDR > 0 )
                                    tc = 1 / _EquivalenciaDR; 



                                oPagos.Totales.TotalTrasladosBaseIVA0 *= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA0, 2);
                                oPagos.Totales.TotalTrasladosBaseIVA0Specified = true;
                                oPagos.Totales.TotalTrasladosImpuestoIVA0 *= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA0, 2);





                                oPagos.Totales.MontoTotalPagos += oPagos.Totales.TotalTrasladosBaseIVA0 + oPagos.Totales.TotalTrasladosImpuestoIVA0;

                                //oPagos.Totales.TotalTrasladosBaseIVA16 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2);
                                //oPagos.Totales.TotalTrasladosImpuestoIVA16 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2);
                                oPagos.Totales.TotalTrasladosImpuestoIVA0Specified = true;



                                //decimal _baseP = decimal.Round(_TotalTrasladosBaseIVA16 * tc, 2);
                                ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                                {

                                    BaseP = oPagos.Totales.TotalTrasladosBaseIVA0,//decimal.Round(_TotalTrasladosBaseIVA16 * tc, 2),
                                    ImpuestoP = "002",
                                    TipoFactorP = "Tasa",
                                    TasaOCuotaP = 0.000000m,
                                    ImporteP = oPagos.Totales.TotalTrasladosImpuestoIVA0,//decimal.Round(_TotalTrasladosImpuestoIVA16 * tc,2),//decimal.Round(_baseP * .16m, 2),
                                    TasaOCuotaPSpecified = true,
                                    ImportePSpecified = true,

                                });

                                /// oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos, 2);


                            }
                            else
                            {

                                oPagos.Totales.TotalTrasladosBaseIVA0 = _TotalTrasladosBaseIVA0;
                                oPagos.Totales.TotalTrasladosImpuestoIVA0 = _TotalTrasladosImpuestoIVA0;



                                tc = _EquivalenciaDR;

                                oPagos.Totales.TotalTrasladosBaseIVA0 /= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA0, 2);
                                oPagos.Totales.TotalTrasladosBaseIVA0Specified = true;
                                oPagos.Totales.TotalTrasladosBaseIVA0 *= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA0, 2);

                                oPagos.Totales.TotalTrasladosImpuestoIVA0 /= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA0, 2);
                                oPagos.Totales.TotalTrasladosImpuestoIVA0Specified = true;
                                oPagos.Totales.TotalTrasladosImpuestoIVA0 *= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA0 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA0, 2);

                                oPagos.Totales.MontoTotalPagos += oPagos.Totales.TotalTrasladosBaseIVA0 + oPagos.Totales.TotalTrasladosImpuestoIVA0;


                                decimal _baseP = decimal.Round(_TotalTrasladosBaseIVA0 / tc, 2);
                                ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                                {

                                    BaseP = _baseP,
                                    //Utilities.Tofixed._Tofixed(_TotalTrasladosBaseIVA16 / tc, 2),//Utilities.Tofixed._Tofixed(_TotalTrasladosBaseIVA16 * tc,2), //decimal.Round(_TotalTrasladosBaseIVA16 * tc,6),

                                    ImpuestoP = "002",
                                    TipoFactorP = "Tasa",
                                    TasaOCuotaP = 0.000000m,
                                    ImporteP = decimal.Round(_baseP * .16m, 2),
                                    //decimal.Round(_TotalTrasladosImpuestoIVA16 * tc, 6),
                                    //Utilities.Tofixed._Tofixed(_TotalTrasladosImpuestoIVA16 / tc, 2),//decimal.Round(_TotalTrasladosImpuestoIVA16*tc,2),
                                    TasaOCuotaPSpecified = true,
                                    ImportePSpecified = true,

                                });

                            }

                            //oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos / tc, 2);



                        }



                    }

                    //IVA 8
                    if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Any(a => a.ImpuestosDR.TrasladosDR.Any(b => b.TasaOCuotaDR == 0.08M)))
                    {
                        //oPagos.Totales.TotalTrasladosBaseIVA8 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 8 && b.ImporteDRSpecified).Sum(c => c.ImporteDR));
                        //oPagos.Totales.TotalTrasladosBaseIVA8Specified = true;

                        decimal _TotalTrasladosBaseIVA8 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 0.080000m).Sum(c => c.BaseDR));

                        decimal _TotalTrasladosImpuestoIVA8 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 0.080000m).Sum(c => c.ImporteDR));

                        if (DataInvoice.DataComprobante.Moneda == DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.FirstOrDefault().MonedaDR)
                        {
                            _TotalTrasladosBaseIVA8 = decimal.Round(_TotalTrasladosBaseIVA8, 2);
                            _TotalTrasladosImpuestoIVA8 = decimal.Round(_TotalTrasladosImpuestoIVA8, 2);

                            oPagos.Totales.TotalTrasladosBaseIVA8 = _TotalTrasladosBaseIVA8;
                            oPagos.Totales.TotalTrasladosImpuestoIVA8 = _TotalTrasladosImpuestoIVA8;

                            oPagos.Totales.TotalTrasladosBaseIVA8 *= oPago.TipoCambioP;
                            oPagos.Totales.TotalTrasladosBaseIVA8Specified = true;

                            oPagos.Totales.TotalTrasladosImpuestoIVA8*= oPago.TipoCambioP;
                            oPagos.Totales.TotalTrasladosImpuestoIVA8Specified = true;

                            oPagos.Totales.MontoTotalPagos += decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA8 + oPagos.Totales.TotalTrasladosImpuestoIVA8, 2, MidpointRounding.AwayFromZero);

                            oPagos.Totales.TotalTrasladosImpuestoIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA8, 2);
                            oPagos.Totales.TotalTrasladosBaseIVA8 = Math.Round(oPagos.Totales.TotalTrasladosBaseIVA8, 2, MidpointRounding.AwayFromZero);
                            //decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2);

                            ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                            {

                                BaseP = _TotalTrasladosBaseIVA8,
                                ImpuestoP = "002",
                                TipoFactorP = "Tasa",
                                TasaOCuotaP = 0.080000m,
                                ImporteP = _TotalTrasladosImpuestoIVA8,
                                TasaOCuotaPSpecified = true,
                                ImportePSpecified = true,

                            });

                            // oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos, 2);
                        }
                        else
                        {

                            oPagos.Totales.TotalTrasladosBaseIVA8 = _TotalTrasladosBaseIVA8;
                            oPagos.Totales.TotalTrasladosImpuestoIVA8 = _TotalTrasladosImpuestoIVA8;


                            if (_EquivalenciaDR != oPago.TipoCambioP)
                            {
                                if (_EquivalenciaDR > 0)
                                    tc = 1 / _EquivalenciaDR;



                                oPagos.Totales.TotalTrasladosBaseIVA8 *= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA8, 2, MidpointRounding.AwayFromZero);
                                oPagos.Totales.TotalTrasladosBaseIVA8Specified = true;
                                oPagos.Totales.TotalTrasladosImpuestoIVA8 *= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA8, 2, MidpointRounding.AwayFromZero);





                                oPagos.Totales.MontoTotalPagos += decimal.Round((_TotalTrasladosBaseIVA8 + _TotalTrasladosImpuestoIVA8) * tc, 2, MidpointRounding.AwayFromZero);// oPagos.Totales.TotalTrasladosBaseIVA16 + oPagos.Totales.TotalTrasladosImpuestoIVA16;

                                oPagos.Totales.TotalTrasladosImpuestoIVA8Specified = true;



                                //decimal _baseP = decimal.Round(_TotalTrasladosBaseIVA16 * tc, 2);
                                ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                                {

                                    BaseP = oPagos.Totales.TotalTrasladosBaseIVA8,//decimal.Round(_TotalTrasladosBaseIVA16 * tc, 2),
                                    ImpuestoP = "002",
                                    TipoFactorP = "Tasa",
                                    TasaOCuotaP = 0.160000m,
                                    ImporteP = oPagos.Totales.TotalTrasladosImpuestoIVA8,//decimal.Round(_TotalTrasladosImpuestoIVA16 * tc,2),//decimal.Round(_baseP * .16m, 2),
                                    TasaOCuotaPSpecified = true,
                                    ImportePSpecified = true,

                                });

                                /// oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos, 2);


                            }
                            else
                            {

                                oPagos.Totales.TotalTrasladosBaseIVA8 = _TotalTrasladosBaseIVA8;
                                oPagos.Totales.TotalTrasladosImpuestoIVA8 = _TotalTrasladosImpuestoIVA8;



                                tc = _EquivalenciaDR;

                                oPagos.Totales.TotalTrasladosBaseIVA8 /= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA8, 2, MidpointRounding.AwayFromZero);
                                oPagos.Totales.TotalTrasladosBaseIVA8Specified = true;
                                oPagos.Totales.TotalTrasladosBaseIVA8 *= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA8, 2, MidpointRounding.AwayFromZero);

                                oPagos.Totales.TotalTrasladosImpuestoIVA8 /= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA8, 2, MidpointRounding.AwayFromZero);
                                oPagos.Totales.TotalTrasladosImpuestoIVA8Specified = true;
                                oPagos.Totales.TotalTrasladosImpuestoIVA8 *= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA8 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA8, 2, MidpointRounding.AwayFromZero);

                                oPagos.Totales.MontoTotalPagos += oPagos.Totales.TotalTrasladosBaseIVA8 + oPagos.Totales.TotalTrasladosImpuestoIVA8;


                                decimal _baseP = decimal.Round(_TotalTrasladosBaseIVA8 / tc, 2);
                                ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                                {

                                    BaseP = _baseP,
                                    //Utilities.Tofixed._Tofixed(_TotalTrasladosBaseIVA16 / tc, 2),//Utilities.Tofixed._Tofixed(_TotalTrasladosBaseIVA16 * tc,2), //decimal.Round(_TotalTrasladosBaseIVA16 * tc,6),

                                    ImpuestoP = "002",
                                    TipoFactorP = "Tasa",
                                    TasaOCuotaP = 0.080000m,
                                    ImporteP = decimal.Round(_baseP * .08m, 2),
                                    TasaOCuotaPSpecified = true,
                                    ImportePSpecified = true,

                                });

                            }

                            //oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos / tc, 2);



                        }

                    }

                    //IVA 16
                    if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Any(a => a.ImpuestosDR.TrasladosDR.Any(b => b.TasaOCuotaDR == 0.16m)))
                    {

                        decimal _TotalTrasladosBaseIVA16 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 0.160000m).Sum(c => c.BaseDR));

                        decimal _TotalTrasladosImpuestoIVA16 = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Sum(a => a.ImpuestosDR.TrasladosDR.Where(b => b.TasaOCuotaDR == 0.160000m).Sum(c => c.ImporteDR));

                        if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Select(s => s.MonedaDR).Distinct().Count() > 1)
                        {
                            oPagos.Totales.MontoTotalPagos = 0;
                            foreach (var Con in DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Where(a => a.ImpuestosDR.TrasladosDR.Any(b => b.TasaOCuotaDR == 0.16m)))
                            {
                                _EquivalenciaDR = Con.EquivalenciaDR;
                                if (oPago.MonedaP == Con.MonedaDR)
                                {
                                    oPagos.Totales.MontoTotalPagos += Con.ImpPagado;

                                }
                                else
                                if (_EquivalenciaDR != oPago.TipoCambioP)
                                {
                                    if (_EquivalenciaDR > 0)
                                        tc = 1 / _EquivalenciaDR;

                                    oPagos.Totales.MontoTotalPagos += Con.ImpPagado * tc;
                                }
                                else
                                {
                                    oPagos.Totales.MontoTotalPagos += Con.ImpPagado * tc;

                                }
                            }
                            _TotalTrasladosBaseIVA16 = oPagos.Totales.MontoTotalPagos / (decimal)1.16;
                            _TotalTrasladosImpuestoIVA16 = _TotalTrasladosBaseIVA16 * (decimal)0.16;
                        }

                        if (DataInvoice.DataComprobante.Moneda == DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.FirstOrDefault().MonedaDR)
                        {
                            _TotalTrasladosBaseIVA16 = Math.Round(_TotalTrasladosBaseIVA16, 2, MidpointRounding.AwayFromZero);
                            _TotalTrasladosImpuestoIVA16 = Math.Round(_TotalTrasladosImpuestoIVA16, 2, MidpointRounding.AwayFromZero);

                            oPagos.Totales.TotalTrasladosBaseIVA16 = _TotalTrasladosBaseIVA16;
                            oPagos.Totales.TotalTrasladosImpuestoIVA16 = _TotalTrasladosImpuestoIVA16;


                            oPagos.Totales.TotalTrasladosBaseIVA16 *= oPago.TipoCambioP;
                            oPagos.Totales.TotalTrasladosBaseIVA16Specified = true;

                            oPagos.Totales.TotalTrasladosImpuestoIVA16 *= oPago.TipoCambioP;
                            oPagos.Totales.TotalTrasladosImpuestoIVA16Specified = true;

                            if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Select(s => s.MonedaDR).Distinct().Count() == 1)
                            {
                                oPagos.Totales.MontoTotalPagos += Math.Round(oPagos.Totales.TotalTrasladosBaseIVA16 + oPagos.Totales.TotalTrasladosImpuestoIVA16, 2, MidpointRounding.AwayFromZero);

                            }
                            oPagos.Totales.TotalTrasladosImpuestoIVA16 = Math.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2, MidpointRounding.AwayFromZero);
                            oPagos.Totales.TotalTrasladosBaseIVA16 = Math.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2, MidpointRounding.AwayFromZero);
                            //decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2);

                            ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                            {

                                BaseP = _TotalTrasladosBaseIVA16,
                                ImpuestoP = "002",
                                TipoFactorP = "Tasa",
                                TasaOCuotaP = 0.160000m,
                                ImporteP = _TotalTrasladosImpuestoIVA16,
                                TasaOCuotaPSpecified = true,
                                ImportePSpecified = true,

                            });

                            // oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos, 2);
                        }
                        else
                        {

                            oPagos.Totales.TotalTrasladosBaseIVA16 = _TotalTrasladosBaseIVA16;
                            oPagos.Totales.TotalTrasladosImpuestoIVA16 = _TotalTrasladosImpuestoIVA16;


                            if (_EquivalenciaDR != oPago.TipoCambioP)
                            {
                                if (_EquivalenciaDR > 0)
                                    tc = 1 / _EquivalenciaDR;



                                oPagos.Totales.TotalTrasladosBaseIVA16 *= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA16 = Math.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2, MidpointRounding.AwayFromZero);
                                oPagos.Totales.TotalTrasladosBaseIVA16Specified = true;
                                oPagos.Totales.TotalTrasladosImpuestoIVA16 *= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA16 = Math.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2, MidpointRounding.AwayFromZero);




                                if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Select(s => s.MonedaDR).Distinct().Count() == 1)
                                {
                                    oPagos.Totales.MontoTotalPagos += Math.Round((_TotalTrasladosBaseIVA16 + _TotalTrasladosImpuestoIVA16) * tc, 2, MidpointRounding.AwayFromZero);// oPagos.Totales.TotalTrasladosBaseIVA16 + oPagos.Totales.TotalTrasladosImpuestoIVA16;
                                }
                                //oPagos.Totales.TotalTrasladosBaseIVA16 = decimal.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2);
                                //oPagos.Totales.TotalTrasladosImpuestoIVA16 = decimal.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2);
                                oPagos.Totales.TotalTrasladosImpuestoIVA16Specified = true;



                                //decimal _baseP = decimal.Round(_TotalTrasladosBaseIVA16 * tc, 2);
                                ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                                {

                                    BaseP = oPagos.Totales.TotalTrasladosBaseIVA16,//decimal.Round(_TotalTrasladosBaseIVA16 * tc, 2),
                                    ImpuestoP = "002",
                                    TipoFactorP = "Tasa",
                                    TasaOCuotaP = 0.160000m,
                                    ImporteP = oPagos.Totales.TotalTrasladosImpuestoIVA16,//decimal.Round(_TotalTrasladosImpuestoIVA16 * tc,2),//decimal.Round(_baseP * .16m, 2),
                                    TasaOCuotaPSpecified = true,
                                    ImportePSpecified = true,

                                });

                                /// oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos, 2);


                            }
                            else
                            {

                                oPagos.Totales.TotalTrasladosBaseIVA16 = _TotalTrasladosBaseIVA16;
                                oPagos.Totales.TotalTrasladosImpuestoIVA16 = _TotalTrasladosImpuestoIVA16;



                                tc = _EquivalenciaDR;

                                oPagos.Totales.TotalTrasladosBaseIVA16 /= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA16 = Math.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2, MidpointRounding.AwayFromZero);
                                oPagos.Totales.TotalTrasladosBaseIVA16Specified = true;
                                oPagos.Totales.TotalTrasladosBaseIVA16 *= tc;
                                oPagos.Totales.TotalTrasladosBaseIVA16 = Math.Round(oPagos.Totales.TotalTrasladosBaseIVA16, 2, MidpointRounding.AwayFromZero);

                                oPagos.Totales.TotalTrasladosImpuestoIVA16 /= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA16 = Math.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2, MidpointRounding.AwayFromZero);
                                oPagos.Totales.TotalTrasladosImpuestoIVA16Specified = true;
                                oPagos.Totales.TotalTrasladosImpuestoIVA16 *= tc;
                                oPagos.Totales.TotalTrasladosImpuestoIVA16 = Math.Round(oPagos.Totales.TotalTrasladosImpuestoIVA16, 2, MidpointRounding.AwayFromZero);
                                if (DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.Select(s => s.MonedaDR).Distinct().Count() == 1)
                                {
                                    oPagos.Totales.MontoTotalPagos += oPagos.Totales.TotalTrasladosBaseIVA16 + oPagos.Totales.TotalTrasladosImpuestoIVA16;
                                }
                                decimal _baseP = Math.Round(_TotalTrasladosBaseIVA16 / tc, 2, MidpointRounding.AwayFromZero);
                                ImpuestosP_TrasladosP.Add(new PagosPagoImpuestosPTrasladoP()
                                {

                                    BaseP = _baseP,
                                    //Utilities.Tofixed._Tofixed(_TotalTrasladosBaseIVA16 / tc, 2),//Utilities.Tofixed._Tofixed(_TotalTrasladosBaseIVA16 * tc,2), //decimal.Round(_TotalTrasladosBaseIVA16 * tc,6),

                                    ImpuestoP = "002",
                                    TipoFactorP = "Tasa",
                                    TasaOCuotaP = 0.160000m,
                                    ImporteP = Math.Round(_baseP * .16m, 2, MidpointRounding.AwayFromZero),
                                    //decimal.Round(_TotalTrasladosImpuestoIVA16 * tc, 6),
                                    //Utilities.Tofixed._Tofixed(_TotalTrasladosImpuestoIVA16 / tc, 2),//decimal.Round(_TotalTrasladosImpuestoIVA16*tc,2),
                                    TasaOCuotaPSpecified = true,
                                    ImportePSpecified = true,

                                });

                            }

                            //oPago.Monto += decimal.Round(oPagos.Totales.MontoTotalPagos / tc, 2);



                        }




                    }

                    #endregion


                    oPagos.Totales.MontoTotalPagos = Math.Round(oPagos.Totales.MontoTotalPagos, 2, MidpointRounding.AwayFromZero);

                        //decimal.Round(oPagos.Totales.MontoTotalPagos, 2, MidpointRounding.AwayFromZero);


                    List<PagosPago> lstPagos = new List<PagosPago>();


                    oPago.FormaDePagoP = DataInvoice.DataComprobante.FormaPago;
                    oPago.Monto = Math.Round(DataInvoice.DataComprobante.TotalPago, 2, MidpointRounding.AwayFromZero);

                    oPago.FechaPago = string.Format("{0:yyyy-MM-ddTHH:mm:ss }", DataInvoice.DataComprobante.FechaPago);

                    //oPago.FechaPago =DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

                    if (DataInvoice.DataComprobante.numOperacion != "")
                        oPago.NumOperacion = DataInvoice.DataComprobante.numOperacion;

                    if (oPago.FormaDePagoP == "02" || oPago.FormaDePagoP == "03" || oPago.FormaDePagoP == "04" || oPago.FormaDePagoP == "05" || oPago.FormaDePagoP == "28" || oPago.FormaDePagoP == "29")
                        oPago.RfcEmisorCtaBen = DataInvoice.DataComprobante.RfcEmisorCtaBen;

                    oPago.DoctoRelacionado = DataInvoice.ListDataComprobantePagoRelacion.ListRelacion40.ToArray();

                    PagosPagoImpuestosP impuestosNodo = new PagosPagoImpuestosP();

                    if (ImpuestosP_TrasladosP != null)
                        impuestosNodo.TrasladosP = ImpuestosP_TrasladosP.ToArray();

                    if (ImpuestosP_RetenidosP != null && ImpuestosP_RetenidosP.Count > 0)
                        impuestosNodo.RetencionesP = ImpuestosP_RetenidosP.ToArray();

                    oPago.ImpuestosP = impuestosNodo;

                    lstPagos.Add(oPago);




                    oPagos.Pago = lstPagos.ToArray();

                    oComprobante.Complemento = new cfdv40.ComprobanteComplemento[1];
                    oComprobante.Complemento[0] = new cfdv40.ComprobanteComplemento();

                    XmlDocument docPago = new XmlDocument();
                    XmlSerializerNamespaces xmlNameSpacePago = new XmlSerializerNamespaces();
                    xmlNameSpacePago.Add("pago20", "http://www.sat.gob.mx/Pagos20");


                    using (XmlWriter writer = docPago.CreateNavigator().AppendChild())
                    {
                        new XmlSerializer(oPagos.GetType()).Serialize(writer, oPagos, xmlNameSpacePago);
                    }





                    //oComprobante.Complemento[0].Any = new XmlElement[1];
                    //oComprobante.Complemento[0].Any[0] = docPago.DocumentElement;
                    Lst_Complementos.Add(docPago.DocumentElement);

                    #endregion

                    break;
                case "T":
                    oComprobante.SubTotal = 0m;
                    oComprobante.Total = 0m;

                    #region Complemento Traslado(carta porte)

                    //if (DataInvoice.CartaPorte != null)
                    if (DataInvoice.CartaPorte31 != null)
                    {
                        //CartPorte30.CartaPorte oCartaPorte = DataInvoice.CartaPorte30;
                        CartaPorte31.CartaPorte oCartaPorte = DataInvoice.CartaPorte31;

                        oComprobante.Complemento = new cfdv40.ComprobanteComplemento[1];
                        oComprobante.Complemento[0] = new cfdv40.ComprobanteComplemento();

                        XmlDocument docCaratPorte = new XmlDocument();
                        XmlSerializerNamespaces xmlNameSpaceCartaP = new XmlSerializerNamespaces();
                        //xmlNameSpaceCartaP.Add("cartaporte20", "http://www.sat.gob.mx/CartaPorte20");
                        xmlNameSpaceCartaP.Add("cartaporte31", "http://www.sat.gob.mx/CartaPorte31");

                        using (XmlWriter writer = docCaratPorte.CreateNavigator().AppendChild())
                        {
                            new XmlSerializer(oCartaPorte.GetType()).Serialize(writer, oCartaPorte, xmlNameSpaceCartaP);
                        }


                        Lst_Complementos.Add(docCaratPorte.DocumentElement);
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
                        if (oComprobante.Complemento == null)
                        {
                            oComprobante.Complemento = new cfdv40.ComprobanteComplemento[1];
                            oComprobante.Complemento[0] = new cfdv40.ComprobanteComplemento();
                        }
                        else
                        {
                            oComprobante.Complemento = new cfdv40.ComprobanteComplemento[oComprobante.Complemento.Length + 1];
                            oComprobante.Complemento[oComprobante.Complemento.Length - 1] = new cfdv40.ComprobanteComplemento();
                        }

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

                        Lst_Complementos.Add(doc.DocumentElement);

                        InvoiceLegend = true;
                    }

                }

            }

            #endregion


            /*================================================================================*/
            /*-----------se agregan los nodos de complemento ------------*/
            /*===============================================================================*/


            if (Lst_Complementos != null && Lst_Complementos.Count > 0)
            {
                oComprobante.Complemento = new cfdv40.ComprobanteComplemento[1];
                oComprobante.Complemento[0] = new cfdv40.ComprobanteComplemento
                {
                    Any = Lst_Complementos.ToArray()
                };
            }

            #endregion


            /*================================================================================*/
            /*-------------Agregar Nodo Addendas---------*/
            /*===============================================================================*/

            #region Addendas

            #region Mabe
            if (oComprobante.TipoDeComprobante == "I" && oComprobante.Receptor.Rfc == "CMA811126AW9")
            {



                AddendaMabe Factura = new AddendaMabe
                {
                    Version = "1.0",
                    tipoDocumento = "FACTURA",
                    folio = "CFDI" + FolioInvoice,
                    fecha = DateTime.Now.ToString("yyyy-MM-dd"),
                    referencia1 = DataInvoice?.DataComprobante?.PurchaseOrder,
                    Moneda = new Moneda(),

                };
                Factura.Moneda.tipoMoneda = oComprobante.Moneda;
                Factura.ordenCompra = "9100015425";//"9100002238";
                Factura.Proveedor = new Proveedor
                {
                    codigo = "1001917",

                };
                Factura.Entrega = new Entrega
                {
                    plantaEntrega = "W002"
                };
                Factura.Detalles = new Detalles
                {
                    Detalle = new Detalle[oComprobante.Conceptos.Count()]
                };

                int i = 1;
                foreach (var item in oComprobante.Conceptos)
                {
                    Detalle D = new Detalle
                    {
                        noLineaArticulo = i.ToString(),
                        codigoArticulo = item.ClaveProdServ,
                        descripcion = item.Descripcion,
                        unidad = "UN",//item.Unidad, UN=obligatorio,lo pidio mabe 
                        cantidad = item.Cantidad.ToString(),
                        precioSinIva = item.ValorUnitario.ToString(),
                        importeSinIva = item.Importe.ToString()
                    };
                    Factura.Detalles.Detalle[i - 1] = D;
                }
                Factura.Subtotal = new Subtotal
                {
                    importe = oComprobante.SubTotal.ToString()
                };
                Factura.Total = new Total
                {
                    importe = oComprobante.Total.ToString()
                };


                if (oComprobante.Impuestos != null)
                {

                    Factura.Traslados = new Traslados
                    {
                        Traslado = new Traslado[1]
                    };
                    Factura.Traslados.Traslado[0] = new Traslado
                    {
                        importe = oComprobante.Impuestos.Traslados.FirstOrDefault().Importe.ToString(),
                        tipo = "IVA",
                        tasa = oComprobante.Impuestos.Traslados.FirstOrDefault().TasaOCuota.ToString()
                    };
                }


                XmlDocument doc = new XmlDocument();


                XmlSerializerNamespaces xmlNameSpace = new XmlSerializerNamespaces();


                xmlNameSpace.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");
                xmlNameSpace.Add("mabe", "http://recepcionfe.mabempresa.com/cfd/addenda/v1");
                string SchemaLocation = "http://recepcionfe.mabempresa.com/cfd/addenda/v1 http://recepcionfe.mabempresa.com/cfd/addenda/v1/mabev1.xsd";

                Factura.xsiSchemaLocation = SchemaLocation;

                XmlSerializer xmlSerializer = new XmlSerializer(typeof(AddendaMabe));
                string sXlm = "";
                using (var sww = new StringWriterWithEncoding(Encoding.UTF8))
                {
                    using (XmlWriter writter = XmlWriter.Create(sww))
                    {

                        xmlSerializer.Serialize(writter, Factura, xmlNameSpace);
                        sXlm = sww.ToString();
                    }

                }
                doc.LoadXml(sXlm);



                Lst_Addendas.Add(doc.DocumentElement);





            }
            #endregion

            if (Lst_Addendas != null && Lst_Addendas.Count > 0)
            {
                oComprobante.Addenda = new cfdv40.ComprobanteAddenda
                {
                    Any = Lst_Addendas.ToArray()
                };
            }

            #endregion


            //Creamos el xml
            CreateXML(oComprobante, Url_Initial);


            string cadenaOriginal = "";


            XslCompiledTransform transformador = new XslCompiledTransform(true);

            string pathxsl = Path.Combine(DefaulFolderXSLT, "cadenaoriginal_4_0.xslt");
            transformador.Load(pathxsl);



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

        private void CreateXML(cfdv40.Comprobante comprobante, string pathXML)
        {

            XmlSerializerNamespaces xmlNameSpace = new XmlSerializerNamespaces();
            xmlNameSpace.Add("cfdi", "http://www.sat.gob.mx/cfd/4");
            //xmlNameSpace.Add("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
            xmlNameSpace.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");


            string SchemaLocation = "http://www.sat.gob.mx/cfd/4 http://www.sat.gob.mx/sitio_internet/cfd/4/cfdv40.xsd";

            switch (comprobante.Serie.ToString())
            {
                case "I":

                    if (InvoiceLegend)
                    {
                        xmlNameSpace.Add("leyendasFisc", "http://www.sat.gob.mx/leyendasFiscales");
                        SchemaLocation += " http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd "; ;

                    }

                    if (ComercioExteior)
                    {
                        //xmlNameSpace.Add("cce11", "http://www.sat.gob.mx/ComercioExterior11");
                        //SchemaLocation += " http://www.sat.gob.mx/ComercioExterior11 http://www.sat.gob.mx/sitio_internet/cfd/ComercioExterior11/ComercioExterior11.xsd";

                        xmlNameSpace.Add("cce20", "http://www.sat.gob.mx/ComercioExterior20");
                        SchemaLocation += " http://www.sat.gob.mx/ComercioExterior20 http://www.sat.gob.mx/sitio_internet/cfd/ComercioExterior20/ComercioExterior20.xsd";

                    }

                    //comprobante.xsiSchemaLocation = SchemaLocation;
                    break;
                case "P":
                    SchemaLocation += " http://www.sat.gob.mx/Pagos20 http://www.sat.gob.mx/sitio_internet/cfd/Pagos/Pagos20.xsd";
                    xmlNameSpace.Add("pago20", "http://www.sat.gob.mx/Pagos20");
                    break;
                case "T":
                    xmlNameSpace.Add("cartaporte20", "http://www.sat.gob.mx/CartaPorte20");
                    SchemaLocation += " http://www.sat.gob.mx/CartaPorte20 http://www.sat.gob.mx/sitio_internet/cfd/CartaPorte/CartaPorte20.xsd";
                    //comprobante.xsiSchemaLocation = SchemaLocation;

                    break;



            }
            comprobante.xsiSchemaLocation = SchemaLocation;


            XmlSerializer xmlSerializer = new XmlSerializer(typeof(cfdv40.Comprobante));

            string sXlm = "";

            XmlWriterSettings SettingXmlOutPut = new XmlWriterSettings
            {
                Indent = true
            };


            using (var sww = new StringWriterWithEncoding(Encoding.UTF8))
            {
                using (XmlWriter writter = XmlWriter.Create(sww, SettingXmlOutPut))
                {
                    xmlSerializer.Serialize(writter, comprobante, xmlNameSpace);
                    sXlm = sww.ToString();
                }

            }


            File.WriteAllText(pathXML, sXlm);
        }

        public cfdv40.Comprobante XMlToClassSAT(string pathXML)
        {
            cfdv40.Comprobante oComprobante;
            try
            {
                string fullPath = HttpContext.Current == null ? HostingEnvironment.MapPath(pathXML) : HttpContext.Current.Server.MapPath(pathXML);

                XmlSerializer oSerializer = new XmlSerializer(typeof(cfdv40.Comprobante));

                using (StreamReader reader = new StreamReader(fullPath))
                {
                    //aqui deserializamos
                    oComprobante = (cfdv40.Comprobante)oSerializer.Deserialize(reader);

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

       

    }
}
