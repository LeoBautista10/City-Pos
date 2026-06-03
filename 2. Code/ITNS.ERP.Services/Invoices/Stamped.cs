using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Web;
using System.Xml.Xsl;
using System.Xml;
using System.Xml.Serialization;

using System.Xml.XPath;
using XSDToXML.Utils;
using ITNS.ERP.Services.Stamped.llenarXML.v3;
using ITNS.ERP.Services.Stamped.llenarXML.v4;
using System.Web.Hosting;

namespace ITNS.ERP.Services.Stamped
{
    /// <summary>
    /// Cuando el SAT agregue una actualizacion o agregue una nueva funcionalidad, favor de checar las referencias en utileriasSAT
    /// se encuentre el nuevo archivo xslt agregado por el SAT, de no ser asi hay que descargar el archivo y ponerla en esa carpeta
    /// y agregar la referencia en el archivo _cadenaoriginal_3_3.xslt o el archivo en el que se este facturando
    /// </summary>
    public class Stamped
    {
        static private string patXML_SinTimbre = "";
        static private string patXML_ConTimbre = "";
        //static private readonly string DefaulFolderXSLT = HttpContext.Current==null? HostingEnvironment.MapPath("~/Files/SAT_Files/") :HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");
        static private readonly string DefaulFolderXSLT = GetSatFolder();
        private string pathString = "";
        string pathCerxx = "";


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


        #region Actions
        public ResponseStamped NewStamped(RingingData data,
           string pathXML,
           int company,
           string FolioInvoice,
           string UserPAQ,
           string PassPaq,
           string PassSAT,
           string PathCER,
           string PathKEY,
           bool CurrentAppPruduction,
           Model.System.enums.CfdiVersion VersionCfdi,
           Model.System.enums.PacTimbrado CurrentPac
           )
        {
            
            ResponseStamped responseStamped = new ResponseStamped();
            try
            {

                ///*****Crear directorio para los archivos a generar********
                string DefaulFolder = System.Configuration.ConfigurationManager.AppSettings["InvoicePathSave"];
                if (string.IsNullOrWhiteSpace(DefaulFolder))
                {
                    DefaulFolder = HttpContext.Current == null ? HostingEnvironment.MapPath(pathXML) : HttpContext.Current.Server.MapPath(pathXML);
                }

                if (!Directory.Exists(DefaulFolder))
                    Directory.CreateDirectory(DefaulFolder);





                string NameFolder = "";
                string NameFolderToreadXmlFinal = "";

                switch (data.DataComprobante.TipoDeComprobante)
                {
                    case "I":
                        NameFolder = "Ingreso";
                        break;
                    case "E":
                        NameFolder = "Egreso";
                        break;
                    case "T":
                        NameFolder = "Traslado";
                        break;
                    case "N":
                        NameFolder = "Nomina";
                        break;
                    case "P":
                        NameFolder = "Pago";
                        break;

                }
                pathString = Path.Combine(DefaulFolder, company.ToString(), NameFolder, FolioInvoice);
                Directory.CreateDirectory(pathString);
                NameFolderToreadXmlFinal = Path.Combine(pathXML,company.ToString(), NameFolder, FolioInvoice);
                NameFolderToreadXmlFinal+= @"\"+FolioInvoice + "_Timbrado.xml";
          

                if (!File.Exists(pathString + @"\" + FolioInvoice + "_Base.xml"))
                {
                    FileStream fs = null;
                    FileStream fs1 = null;
                    using (fs = File.Create(pathString + @"\" + FolioInvoice + "_Base.xml"))
                    {
                    }

                    using (fs1 = File.Create(pathString + @"\" + FolioInvoice + "_Timbrado.xml"))
                    {
                    }

                }



                patXML_SinTimbre = pathString + @"\" + FolioInvoice + "_Base.xml";
                patXML_ConTimbre = pathString + @"\" + FolioInvoice + "_Timbrado.xml";


                string pathCer = Path.Combine(DefaulFolderXSLT + PathCER);
                string pathKey = Path.Combine(DefaulFolderXSLT + PathKEY);
                string clavePrivada = PassSAT;

                pathCerxx = pathCer;
                /*===============================================================================*/
                /*------------Obtener numero certificado con OPenSSL, NOTA: En el server se debe de
                  tener instalado OpenSSl --------------------------------------------------------*/
                /*===============================================================================*/

                string numeroCertificado, aa, b, c;
                SelloDigital.leerCER(pathCer, out aa, out b, out c, out numeroCertificado);
                data.DataComprobante.NumeroCertificado = numeroCertificado;

                switch (VersionCfdi)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        CreateXmlv3 xmlv3 = new CreateXmlv3
                        {
                            DataInvoice = data,
                            FolioInvoice = FolioInvoice,
                            PathCer = pathCer,
                            PathKey = pathKey,
                            PrivateKey = clavePrivada,
                            Url_Initial = patXML_SinTimbre,
                            Url_Final = patXML_ConTimbre,
                            VersionCfdi = 3.3,
                        };


                        xmlv3.CreateXmls();
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        CreateXmlv4 xmlv4 = new CreateXmlv4
                        {
                            DataInvoice = data,
                            FolioInvoice = FolioInvoice,
                            PathCer = pathCer,
                            PathKey = pathKey,
                            PrivateKey = clavePrivada,
                            Url_Initial = patXML_SinTimbre,
                            Url_Final = patXML_ConTimbre,
                            VersionCfdi = 4.0,
                        };
                        
                        xmlv4.CreateXmls(CurrentAppPruduction);
                        break;
                }



                byte[] bXML = File.ReadAllBytes(patXML_SinTimbre);

                //int CurrentPac = 1;//deafult

                
                switch (CurrentPac)
                {
                    case Model.System.enums.PacTimbrado.FacturaCenter:
                        ServiceReferenceFact.RespuestaCFDi respuestaCFDI = new ServiceReferenceFact.RespuestaCFDi();


                        ServiceReferenceFact.TimbradoClient oTimbrado = new ServiceReferenceFact.TimbradoClient();



                        if (CurrentAppPruduction)
                        {
                            ///productivo
                            respuestaCFDI = oTimbrado.Timbrar(UserPAQ, PassPaq, bXML);
                        }
                        else
                        {
                            //pruebas
                            respuestaCFDI = oTimbrado.TimbrarTest(UserPAQ, PassPaq, bXML);
                        }


                        if (respuestaCFDI.Documento == null)
                        {
                            FileStream fs = null;
                            using (fs = File.Create(pathString + "/" + FolioInvoice + "_log_timbrado.txt"))
                            {
                            }
                            string log = pathString + "/" + FolioInvoice + "_log_timbrado.txt";

                            using (StreamWriter writer =
                            new StreamWriter(log))
                            {
                                writer.Write(DateTime.Now);
                                writer.WriteLine(FolioInvoice);
                                writer.WriteLine(respuestaCFDI.Mensaje);
                            }
                            //return false;
                            responseStamped.Error = true;
                            responseStamped.Msj = respuestaCFDI.Mensaje;

                        }
                        else
                        {
                            File.WriteAllBytes(patXML_ConTimbre, respuestaCFDI.Documento);
                            #region Addenda old
                            //switch (VersionCfdi)
                            //{
                            //    case Model.System.enums.CfdiVersion.cfdi_33:
                            //        CreateXmlv3 xmlv3 = new CreateXmlv3();
                            //        var oComprobante = xmlv3.XMlToClassSAT(patXML_ConTimbre);

                            //        #region Adenda Mabe
                            //        if (data.DataComprobante.TipoDeComprobante == "I" && data.DataReceptor.RFC == "CMA811126AW9")
                            //        {
                            //            string xml = patXML_ConTimbre;
                            //            XmlDocument doc = new XmlDocument();
                            //            doc.Load(xml);//Leer el XML
                            //            AddendaMabe Factura = new AddendaMabe
                            //            {
                            //                Version = "1.0",
                            //                tipoDocumento = "FACTURA",
                            //                folio = "CFDI" + FolioInvoice,
                            //                fecha = DateTime.Now.ToString("yyyy-MM-dd"),
                            //                referencia1 = data.DataComprobante.PurchaseOrder,

                            //                Moneda = new Moneda()
                            //            };
                            //            Factura.Moneda.tipoMoneda = data.DataComprobante.Moneda;
                            //            Factura.ordenCompra = "9100002238";
                            //            Factura.Proveedor = new Proveedor
                            //            {
                            //                codigo = "1001917"
                            //            };
                            //            Factura.Entrega = new Entrega
                            //            {
                            //                plantaEntrega = "W002"
                            //            };
                            //            Factura.Detalles = new Detalles
                            //            {
                            //                Detalle = new Detalle[data.ListDataComprobanteConcepto.ListConceptos.Count()]
                            //            };

                            //            int i = 1;
                            //            foreach (var item in data.ListDataComprobanteConcepto.ListConceptos)
                            //            {
                            //                Detalle D = new Detalle
                            //                {
                            //                    noLineaArticulo = i.ToString(),
                            //                    codigoArticulo = item.ClaveProdServ,
                            //                    descripcion = item.Descripcion,
                            //                    unidad = item.Unidad,
                            //                    cantidad = item.Cantidad.ToString(),
                            //                    precioSinIva = item.ValorUnitario.ToString(),
                            //                    importeSinIva = item.Importe.ToString()
                            //                };
                            //                Factura.Detalles.Detalle[i - 1] = D;
                            //            }
                            //            Factura.Subtotal = new Subtotal
                            //            {
                            //                importe = data.DataComprobante.SubTotal.ToString()
                            //            };
                            //            Factura.Total = new Total
                            //            {
                            //                importe = data.DataComprobante.Total.ToString()
                            //            };


                            //            if (oComprobante.Impuestos != null)
                            //            {
                            //                Factura.Traslados = new Traslados();
                            //                Factura.Traslados.Traslado = new Traslado[1];
                            //                Factura.Traslados.Traslado[0] = new Traslado();
                            //                Factura.Traslados.Traslado[0].importe = oComprobante.Impuestos.Traslados.FirstOrDefault().Importe.ToString();
                            //                Factura.Traslados.Traslado[0].tipo = "IVA";
                            //                Factura.Traslados.Traslado[0].tasa = oComprobante.Impuestos.Traslados.FirstOrDefault().TasaOCuota.ToString();
                            //            }

                            //            XmlDocument Addenda = new XmlDocument();
                            //            XmlElement addenda = doc.CreateElement("cfdi:Addenda", "http://www.sat.gob.mx/cfd/3");
                            //            XmlSerializerNamespaces xmlNameSpacePago = new XmlSerializerNamespaces();
                            //            xmlNameSpacePago.Add("mabe", "http://recepcionfe.mabempresa.com/cfd/addenda/v1");
                            //            xmlNameSpacePago.Add("schemaLocation", "http://recepcionfe.mabempresa.com/cfd/addenda/v1 http://recepcionfe.mabempresa.com/cfd/addenda/v1/mabev1.xsd");

                            //            using (XmlWriter writer = Addenda.CreateNavigator().AppendChild())
                            //            {
                            //                new XmlSerializer(Factura.GetType()).Serialize(writer, Factura, xmlNameSpacePago);
                            //            }

                            //            XmlElement node = Addenda.DocumentElement;
                            //            XmlNode importNode = addenda.OwnerDocument.ImportNode(node, true);
                            //            addenda.AppendChild(importNode);
                            //            doc.DocumentElement.AppendChild(addenda);
                            //            doc.Save(xml);//Guardar XML
                            //        }
                            //        #endregion
                            //        break;
                            //    case Model.System.enums.CfdiVersion.cfdi_40:
                            //        CreateXmlv4 xmlv40 = new CreateXmlv4();

                            //        var oComprobante40 = xmlv40.XMlToClassSAT(patXML_ConTimbre);

                            //        #region Adenda Mabe
                            //        if (data.DataComprobante.TipoDeComprobante == "I" && data.DataReceptor.RFC == "CMA811126AW9")
                            //        {
                            //            string xml = patXML_ConTimbre;
                            //            XmlDocument doc = new XmlDocument();
                            //            doc.Load(xml);//Leer el XML
                            //            AddendaMabe Factura = new AddendaMabe
                            //            {
                            //                Version = "1.0",
                            //                tipoDocumento = "FACTURA",
                            //                folio = "CFDI" + FolioInvoice,
                            //                fecha = DateTime.Now.ToString("yyyy-MM-dd"),
                            //                referencia1 = data.DataComprobante.PurchaseOrder,

                            //                Moneda = new Moneda(),

                            //            };
                            //            Factura.Moneda.tipoMoneda = data.DataComprobante.Moneda;
                            //            Factura.ordenCompra = "9100002238";
                            //            Factura.Proveedor = new Proveedor
                            //            {
                            //                codigo = "1001917"
                            //            };
                            //            Factura.Entrega = new Entrega
                            //            {
                            //                plantaEntrega = "W002"
                            //            };
                            //            Factura.Detalles = new Detalles
                            //            {
                            //                Detalle = new Detalle[data.ListDataComprobanteConcepto.ListConceptos.Count()]
                            //            };

                            //            int i = 1;
                            //            foreach (var item in data.ListDataComprobanteConcepto.ListConceptos)
                            //            {
                            //                Detalle D = new Detalle
                            //                {
                            //                    noLineaArticulo = i.ToString(),
                            //                    codigoArticulo = item.ClaveProdServ,
                            //                    descripcion = item.Descripcion,
                            //                    unidad = item.Unidad,
                            //                    cantidad = item.Cantidad.ToString(),
                            //                    precioSinIva = item.ValorUnitario.ToString(),
                            //                    importeSinIva = item.Importe.ToString()
                            //                };
                            //                Factura.Detalles.Detalle[i - 1] = D;
                            //            }
                            //            Factura.Subtotal = new Subtotal
                            //            {
                            //                importe = data.DataComprobante.SubTotal.ToString()
                            //            };
                            //            Factura.Total = new Total
                            //            {
                            //                importe = data.DataComprobante.Total.ToString()
                            //            };


                            //            if (oComprobante40.Impuestos != null)
                            //            {
                            //                Factura.Traslados = new Traslados
                            //                {
                            //                    Traslado = new Traslado[1]
                            //                };
                            //                Factura.Traslados.Traslado[0] = new Traslado
                            //                {
                            //                    importe = oComprobante40.Impuestos.Traslados.FirstOrDefault().Importe.ToString(),
                            //                    tipo = "IVA",
                            //                    tasa = oComprobante40.Impuestos.Traslados.FirstOrDefault().TasaOCuota.ToString()
                            //                };
                            //            }

                            //            XmlDocument Addenda = new XmlDocument();
                            //            XmlElement addenda = doc.CreateElement("cfdi:Addenda", "http://www.sat.gob.mx/cfd/3");
                            //            XmlSerializerNamespaces xmlNameSpacePago = new XmlSerializerNamespaces();
                            //            xmlNameSpacePago.Add("mabe", "http://recepcionfe.mabempresa.com/cfd/addenda/v1");
                            //            xmlNameSpacePago.Add("schemaLocation", "http://recepcionfe.mabempresa.com/cfd/addenda/v1 http://recepcionfe.mabempresa.com/cfd/addenda/v1/mabev1.xsd");

                            //            using (XmlWriter writer = Addenda.CreateNavigator().AppendChild())
                            //            {
                            //                new XmlSerializer(Factura.GetType()).Serialize(writer, Factura, xmlNameSpacePago);
                            //            }

                            //            XmlElement node = Addenda.DocumentElement;
                            //            XmlNode importNode = addenda.OwnerDocument.ImportNode(node, true);
                            //            addenda.AppendChild(importNode);
                            //            doc.DocumentElement.AppendChild(addenda);
                            //            doc.Save(xml);//Guardar XML
                            //        }
                            //        #endregion
                            //        break;


                            //}

                            #endregion

                            responseStamped.Error = false;

                        }
                        break;
                    case Model.System.enums.PacTimbrado.SolucionFactible:
                        //bool produccion = CurrentAppPruduction;
                        string prod_endpoint = "TimbradoEndpoint_PRODUCCION";
                        string test_endpoint = "TimbradoEndpoint_TESTING";

                        //Si recibe error 417 deberá descomentar la linea a continuación
                        //System.Net.ServicePointManager.Expect100Continue = false;

                        //El paquete o namespace en el que se encuentran las clases
                        //será el que se define al agregar la referencia al WebService,
                        TimbrarCFDIPac2.TimbradoPortTypeClient portClient = null;
                        portClient = (CurrentAppPruduction)
                            ? new TimbrarCFDIPac2.TimbradoPortTypeClient(prod_endpoint)
                            : portClient = new TimbrarCFDIPac2.TimbradoPortTypeClient(test_endpoint);

                        try
                        {
                            byte[] bytes = Encoding.UTF8.GetBytes(System.IO.File.ReadAllText(patXML_SinTimbre));
                            System.Console.WriteLine("Sending request...");
                            System.Console.WriteLine("EndPoint = " + portClient.Endpoint.Address);
                            TimbrarCFDIPac2.CFDICertificacion response = portClient.timbrar(UserPAQ, PassPaq, bytes, false);

                            System.Console.WriteLine("Información de la transacción");
                            System.Console.WriteLine(response.status);
                            System.Console.WriteLine(response.mensaje);
                            System.Console.WriteLine("Resultados recibidos" + response.resultados.Length);
                            TimbrarCFDIPac2.CFDIResultadoCertificacion[] resultados = response.resultados;

                            Console.WriteLine(resultados);

                            if (resultados[0].status == 200)
                            {
                              
                                    File.WriteAllBytes(patXML_ConTimbre, resultados[0].cfdiTimbrado);


                                responseStamped.Error = false;
                                //resultados[0].cfdiTimbrado
                            }
                            else
                            {
                                FileStream fs = null;
                                using (fs = File.Create(pathString + "/" + FolioInvoice + "_log_timbrado.txt"))
                                {
                                }
                                string log = pathString + "/" + FolioInvoice + "_log_timbrado.txt";

                                

                                using (StreamWriter writer =
                                new StreamWriter(log))
                                {
                                    writer.Write(DateTime.Now);
                                    writer.WriteLine(FolioInvoice);
                                    writer.WriteLine(response.mensaje +"/ "+ resultados[0].mensaje);
                                }
                                //return false;
                                responseStamped.Error = true;
                                responseStamped.Msj = response.mensaje + "/ " + resultados[0].mensaje;
                            }
                            //Clases a usar en cancelación:
                            //com.sf.ws.Timbrado.CFDICancelacion
                            //com.sf.ws.Timbrado.CFDIResultadoCancelacion

                        }
                        catch (Exception ex)
                        {

                            FileStream fs = null;
                            using (fs = File.Create(pathString + "/" + FolioInvoice + "_log_timbrado.txt"))
                            {
                            }
                            string log = pathString + "/" + FolioInvoice + "_log_timbrado.txt";

                            using (StreamWriter writer =
                            new StreamWriter(log))
                            {
                                writer.Write(DateTime.Now);
                                writer.WriteLine(FolioInvoice);
                                writer.WriteLine(ex.StackTrace);
                            }
                            //return false;
                            responseStamped.Error = true;
                            responseStamped.Msj = ex.StackTrace;
                        
                        //System.Console.WriteLine(ex.StackTrace);
                        }
                        break;
                }

            }
            catch (Exception e)
            {
                FileStream fs = null;
                using (fs = File.Create(pathString + "/" + FolioInvoice + "_log_gral.txt"))
                {
                }
                string log = pathString + "/" + FolioInvoice + "_log_gral.txt";

                using (StreamWriter writer =
                 new StreamWriter(log))
                {
                    writer.Write(DateTime.Now);
                    writer.WriteLine(FolioInvoice);
                    writer.WriteLine(e.Message);
                    writer.WriteLine("PATH: " + pathCerxx);
                }
                //return false;
                responseStamped.Error = true;
                responseStamped.Msj = e.Message;
            }
            return responseStamped;
        }

     
        public Comprobante XMlToClassSAT(string pathXML)
        {
            Comprobante oComprobante;
            try
            {
                string fullPath = HttpContext.Current == null ? HostingEnvironment.MapPath(pathXML) : HttpContext.Current.Server.MapPath(pathXML);

                XmlSerializer oSerializer = new XmlSerializer(typeof(Comprobante));

                using (StreamReader reader = new StreamReader(fullPath))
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
        #endregion


     
    }
}
