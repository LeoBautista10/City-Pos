
using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Hosting;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace ITNS.ERP.Services.Stamped.Utilities
{
   public class XMlToClassCFDI
    {
        public CfdiVersion  CurrentCFDIVersion { get; set; }
        public string PathXML { get; set; }
        private readonly string DefaulFolderXSLT = "";// HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");
        private readonly bool CallFromWeb=true;
        public XMlToClassCFDI(CfdiVersion CurrentCfdiVersion, string PathXMltoParse, bool CallFromWeb=true)
        {
            Console.WriteLine("Entro a XMlToClassCFDI");
            this.CurrentCFDIVersion = CurrentCfdiVersion;
            this.PathXML = PathXMltoParse;
            this.CallFromWeb = CallFromWeb;
            if (CallFromWeb)
            {
                DefaulFolderXSLT = System.Configuration.ConfigurationManager.AppSettings["SATFilesPath"];
                if (string.IsNullOrWhiteSpace(DefaulFolderXSLT))
                {
                    DefaulFolderXSLT = HttpContext.Current == null ? HostingEnvironment.MapPath("~/Files/SAT_Files/") : HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");
                }
                if (!Directory.Exists(DefaulFolderXSLT))
                    Directory.CreateDirectory(DefaulFolderXSLT);


            }


            else
            {
                string PathInvoices = AppDomain.CurrentDomain.BaseDirectory;
                PathInvoices = PathInvoices.Replace("bin", "") + "/Files/SAT_Files/";
                DefaulFolderXSLT = PathInvoices;
                Console.WriteLine("DefaulFolderXSLT=> "+ DefaulFolderXSLT);
                //DefaulFolderXSLT = System.Reflection.Assembly.GetExecutingAssembly().Location + "/Files/SAT_Files/";
                //DefaulFolderXSLT = DefaulFolderXSLT.Replace(@"\bin\ITNS.ERP.Services.dll", "");
            }
        }


        public cfdv40.Comprobante GetDataCfdi_40()
        {

            cfdv40.Comprobante oComprobante;
            try
            {
                string fullPath =""; // HttpContext.Current.Server.MapPath(this.PathXML);

                if (CallFromWeb)
                {
                    string baseFolder = System.Configuration.ConfigurationManager.AppSettings["InvoicePathSave"];

                    if (!string.IsNullOrWhiteSpace(baseFolder))
                    {

                        if (System.IO.Path.IsPathRooted(this.PathXML))
                        {
                            fullPath = this.PathXML;
                        }
                        else
                        {
                            string relative = this.PathXML;

                            // quitar "~/" si existe
                            if (relative.StartsWith("~/"))
                                relative = relative.Substring(2);

                            // normalizar slashes
                            relative = relative.Replace("/", "\\");

                            // quitar prefijo que NO queremos
                            string remove = @"Files\Financial\Invoice\company\";
                            if (relative.StartsWith(remove, StringComparison.OrdinalIgnoreCase))
                                relative = relative.Substring(remove.Length);

                            fullPath = System.IO.Path.Combine(baseFolder, relative);
                        }
                    }
                    else
                    {
                        fullPath = HttpContext.Current == null ? HostingEnvironment.MapPath(this.PathXML) : HttpContext.Current.Server.MapPath(this.PathXML);
                    }

                    
                }
                    
                else
                {
                    fullPath = this.PathXML;
                    
                }

                if(!System.IO.File.Exists(fullPath))
                    return oComprobante=new cfdv40.Comprobante();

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

                            if (oComplementoInterior.Name.Contains("ComercioExterior"))
                            {
                                string version = "";
                               for (int i=0; i< oComplementoInterior.Attributes.Count; i++)
                                {
                                    if (oComplementoInterior.Attributes[i].Name == "Version")
                                    {
                                        version = oComplementoInterior.Attributes[i].Value;
                                        break;
                                    }

                                }

                                switch (version)
                                {
                                    case "1.1":
                                        XmlSerializer oSerializerComplemento11 = new XmlSerializer(typeof(ComercioExterior));
                                        using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                                        {

                                            oComprobante.ComercioExterior =
                                                  (ComercioExterior)oSerializerComplemento11.Deserialize(readerComplemento);
                                        }
                                        break;
                                    case "20":
                                    case "2.0":
                                        XmlSerializer oSerializerComplemento20 = new XmlSerializer(typeof(ComercioExterior20.ComercioExterior));
                                        using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                                        {

                                            oComprobante.ComercioExterior =
                                                  (ComercioExterior20.ComercioExterior)oSerializerComplemento20.Deserialize(readerComplemento);
                                        }
                                        break;
                                }
                                    
                               

                               

                            }
                        }
                    }

                    return oComprobante;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error " + e.Message);
                return null;
            }


        }

        public Comprobante GetDataCfdi_33()
        {

            Comprobante oComprobante;
            try
            {
                string fullPath = HttpContext.Current.Server.MapPath(this.PathXML);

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

        public string Get_UUID()
        {
            try
            {
                switch (CurrentCFDIVersion)
                {
                    case CfdiVersion.cfdi_33:
                        return GetDataCfdi_33().TimbreFiscalDigital.UUID;


                    case CfdiVersion.cfdi_40:
                        return GetDataCfdi_40().TimbreFiscalDigital.UUID;
                    default:
                        return "";
                }
            }
            catch (Exception)
            {

                return "";
            }

        }

        public string GeneradorCadenas(CfdiVersion CfdiVersion)
        {
            //Cargar el XML
            string fullPath = HttpContext.Current == null ? HostingEnvironment.MapPath(this.PathXML) : HttpContext.Current.Server.MapPath(this.PathXML);

            StreamReader reader = new StreamReader(fullPath);

            XPathDocument myXPathDoc = new XPathDocument(reader);

            //Cargando el XSLT
            XslCompiledTransform myXslTrans = new XslCompiledTransform();
            //try
            //{
            string pathxsl = "" ;
            // "_ =>es para los link locales, si queremos los de la web tendremos que quitar _";

            switch (CfdiVersion)
            {
                case CfdiVersion.cfdi_33:
                    pathxsl = string.Format("{0}_cadenaoriginal_3_3.xslt", DefaulFolderXSLT);
                    break;
                case CfdiVersion.cfdi_40:
                    //pathxsl = string.Format("{0}_cadenaoriginal_4_0.xslt", DefaulFolderXSLT);
                    pathxsl = string.Format("{0}cadenaoriginal_4_0.xslt", DefaulFolderXSLT);
                    break;
                    

            }
            if(!System.IO.File.Exists(pathxsl))
                return ""; ;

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

        public string ObtenerCadenaTimbre(CfdiVersion CfdiVersion)
        {
            try
            {
                string fullPath = HttpContext.Current == null ? HostingEnvironment.MapPath(this.PathXML) : HttpContext.Current.Server.MapPath(this.PathXML);
                if (!File.Exists(fullPath))
                    return string.Empty;

                XmlDocument doc = new XmlDocument();
                doc.Load(fullPath);

                XmlNamespaceManager ns = new XmlNamespaceManager(doc.NameTable);
                ns.AddNamespace("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");

                XmlNode nodoTimbre = doc.SelectSingleNode("//tfd:TimbreFiscalDigital", ns);
                if (nodoTimbre == null)
                    return "No se encontró el complemento TimbreFiscalDigital";

                // Convertir el nodo a XML legible
                string xmlTimbre = nodoTimbre.OuterXml;
                using (XmlReader reader = XmlReader.Create(new StringReader(xmlTimbre)))
                {
                    string pathxsl = Path.Combine(DefaulFolderXSLT, "cadenaoriginal_TFD_1_1.xslt");
                    if (!File.Exists(pathxsl))
                        return "No se encontró el archivo XSLT del timbre.";

                    XslCompiledTransform myXslTrans = new XslCompiledTransform();
                    myXslTrans.Load(pathxsl);

                    StringWriter sw = new StringWriter();
                    XmlWriterSettings settings = new XmlWriterSettings
                    {
                        ConformanceLevel = ConformanceLevel.Fragment,
                        OmitXmlDeclaration = true
                    };

                    using (XmlWriter xw = XmlWriter.Create(sw, settings))
                    {
                        myXslTrans.Transform(reader, null, xw);
                    }

                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                return $"Error al generar la cadena del timbre: {ex.Message}";
            }
        }


    }


}
