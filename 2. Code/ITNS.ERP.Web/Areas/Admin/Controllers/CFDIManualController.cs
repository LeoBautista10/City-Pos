using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.TaxesConfig;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Synchronizer.valida_cfdi_sat;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNSPDF;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using XSDToXML.Utils;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class CFDIManualController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CFDI_Manual> _CFDI_ManualRepository;
        private readonly IEntityBaseRepository<SAT_TypeDocument> _SAT_TypeDocumentRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItemTaxes> _CFDI_InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _RepositorySAT_TypeRelation;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Model.ValueTaxes> _ValueTaxesRepository;
        private readonly IStampedServices _IStampedServices;
        #endregion

        #region Constructor
        public CFDIManualController(
            IEntityBaseRepository<Company> CompanygRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CFDI_Manual> CFDI_ManualRepository
            , IEntityBaseRepository<SAT_TypeDocument> SAT_TypeDocumentRepository
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxesRepository
            , IEntityBaseRepository<SAT_TypeRelation> RepositorySAT_TypeRelation
            , IUnitOfWork unitOfWork
            , INotificationServices NotificationServices
            , IStampedServices IStampedServices
            , IEntityBaseRepository<Model.ValueTaxes> ValueTaxesRepository
            , IComboBox IComboBox
            ) : base(unitOfWork)
        {
            _CompanyRepository = CompanygRepository;
            _ParameterRepository = ParameterRepository;
            _CFDI_ManualRepository = CFDI_ManualRepository;
            _SAT_TypeDocumentRepository = SAT_TypeDocumentRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _CFDI_InvoiceItemTaxesRepository = CFDI_InvoiceItemTaxesRepository;
            _NotificationServices = NotificationServices;
            _IStampedServices = IStampedServices;
            _RepositorySAT_TypeRelation = RepositorySAT_TypeRelation;
            _ValueTaxesRepository = ValueTaxesRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions
        // GET: Admin/CFDIManual
        public ActionResult Index()
        {
            List<CFDIManualVM> vm = new List<CFDIManualVM>();
            try
            {


                foreach (var item in _CFDI_ManualRepository.Get_CFDI_Manual(DateTime.Now.AddMonths(-2), DateTime.Now, CurrentCompanyId, null, null))
                    vm.Add(new CFDIManualVM(item));
            }
            catch
            {
            }
            ViewBag.ActionMenuUrl = "/Admin/CFDIManual/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", vm);

        }

        public ActionResult Create_CFDIManual()
        {
            ViewBag.ActionMenuUrl = "/Admin/CFDIManual/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Action = "Create_CFDIManual";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create_CFDIManual(CFDIManualVM vm, HttpPostedFileBase fileToUpload)
        {
            ViewBag.Action = "Create_CFDIManual";
            ViewBag.ActionMenuUrl = "/Admin/CFDIManual/Index";
            ViewBag.ActionMenuOperation = "Write";

            int newInvoiceId = 0;
            try
            {
                if (fileToUpload == null)
                    ModelState.AddModelError("File", Resource.Required);

                if (Path.GetExtension(fileToUpload.FileName) != ".xml")
                    ModelState.AddModelError("File", Resource.OnlyFile + " .xml");


                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string physicalPath_Base = "", Path_Timbrado = "";
                string DefaulFolderXSLT = HttpContext.Server.MapPath("~/Files/SAT_Files/");
                string DefaulFolder = Server.MapPath(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"));
                Stamped timbre = new Stamped();
                ResponseStamped response = new ResponseStamped();

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {


                        string RFC_CUstomer = "", NameCUstomer = "", TipoDeComprobante = "", Moneda = "";
                        string SubTotal = "", Total = "";



                        XmlNodeList xmlnodeReceptor;
                        XmlNodeList XMLNodeComprobante;
                        XmlNodeList XMlNodeTimbreFiscal;

                        string resultReadXML = string.Empty;

                        using (BinaryReader b = new BinaryReader(fileToUpload.InputStream))
                        {
                            byte[] binData = b.ReadBytes(fileToUpload.ContentLength);
                            resultReadXML = System.Text.Encoding.UTF8.GetString(binData);
                        }
                        XmlDocument xmldoc = new XmlDocument();
                        xmldoc.LoadXml(resultReadXML);


                        XMLNodeComprobante = xmldoc.GetElementsByTagName("cfdi:Comprobante");

                        var AttributesComprobante = XMLNodeComprobante[0].Attributes;

                        if (AttributesComprobante.GetNamedItem("SubTotal") != null)
                            SubTotal = AttributesComprobante.GetNamedItem("SubTotal").Value;

                        if (AttributesComprobante.GetNamedItem("Total") != null)
                            Total = AttributesComprobante.GetNamedItem("Total").Value;

                        if (AttributesComprobante.GetNamedItem("Moneda") != null)
                            Moneda = AttributesComprobante.GetNamedItem("Moneda").Value;

                        if (AttributesComprobante.GetNamedItem("TipoDeComprobante") != null)
                            TipoDeComprobante = AttributesComprobante.GetNamedItem("TipoDeComprobante").Value;



                        xmlnodeReceptor = xmldoc.GetElementsByTagName("cfdi:Receptor");


                        var AttributesReceptor = xmlnodeReceptor[0].Attributes;

                        if (AttributesReceptor.GetNamedItem("Rfc") != null)
                            RFC_CUstomer = AttributesReceptor.GetNamedItem("Rfc").Value;

                        if (AttributesReceptor.GetNamedItem("Nombre") != null)
                            NameCUstomer = AttributesReceptor.GetNamedItem("Nombre").Value;



                        string UUID_OLD = "NA";


                        XMlNodeTimbreFiscal= xmldoc.GetElementsByTagName("tfd:TimbreFiscalDigital");

                        if (XMlNodeTimbreFiscal != null)
                        {
                           string _UUID_OLD = XMlNodeTimbreFiscal[0]?.Attributes?.GetNamedItem("UUID")?.Value;
                            if (!string.IsNullOrEmpty(_UUID_OLD))
                                UUID_OLD = _UUID_OLD;
                        }

                        

                        CFDI_Manual cFDI_Manual = new CFDI_Manual
                        {
                            Folio = _CFDI_ManualRepository.NextCode(CurrentCompanyId),
                            InvoiceStatusId_FK=1,
                            UUID_OLD= UUID_OLD,
                            CompanyId_FK = CurrentCompanyId,
                            Customer = NameCUstomer,
                            RFC_Customer = RFC_CUstomer,
                            Subtotal = SubTotal == "" ? 0 : decimal.Parse(SubTotal),
                            Total = Total == "" ? 0 : decimal.Parse(Total),
                            Sys_TypeDocumentId_FK = _SAT_TypeDocumentRepository.GetSingle(a => a.Code == TipoDeComprobante).Id,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            Currency = Moneda,
                            IsCancellation=false,
                            Cat_TypeInvoiceId_FK=3///solo es iformativo

                        };

                        /*
                          CFDI_Manual cFDI_Manual = new CFDI_Manual
                                            {
                                                Folio = _CFDI_ManualRepository.NextCode(CurrentCompanyId),
                                                CompanyId_FK = CurrentCompanyId,
                                                Customer = Cfdi_document.Customer.Name,
                                                RFC_Customer = Cfdi_document.Customer.RFC,
                                                Subtotal = Cfdi_document.SubTotal,
                                                Total = Cfdi_document.Total,
                                                Sys_TypeDocumentId_FK = Cfdi_document.Cat_SAT_TypeDocumentId_FK,
                                                Created_Date = DateTime.Now,
                                                Created_User = CurrentUserId,
                                                Currency = Cfdi_document.Currency.Code,
                                                CFDI_InvoiceId_FK = Cfdi_document.Id,
                                                Cat_TypeInvoiceId_FK = Cfdi_document.Cat_TypeInvoiceId_FK.Value,
                                                IsCancellation = true,
                                                UUID_OLD = UUID,
                                                InvoiceStatusId_FK = int.Parse(responseStamped.Msj)
                                            };

                                            _CFDI_ManualRepository.Add(cFDI_Manual);
                                            _unitOfWork.Commit();

                                            var DataCFDIManual = _CFDI_ManualRepository.FindBy(a => a.Id == cFDI_Manual.Id).Include(a => a.InvoiceStatus).FirstOrDefault();
                                            NewItemm = new CFDIManualVM()
                                            {
                                                Folio = DataCFDIManual.Folio,
                                                Error = false,
                                                Index = _Index,
                                                UUID_OLD = UUID,
                                                MsjError = "",
                                                Status = DataCFDIManual.InvoiceStatus.Name
                                            };
                         */

                        _CFDI_ManualRepository.Add(cFDI_Manual);
                        _unitOfWork.Commit();


                        #region UploadFile

                        if (fileToUpload != null)
                        {

                            string pathString = Path.Combine(DefaulFolder, CurrentCompanyId.ToString(), "CFDI_Manual", cFDI_Manual.Folio.ToString());
                            physicalPath_Base = Path.Combine(pathString, cFDI_Manual.Folio + "_Base.xml");

                            Directory.CreateDirectory(pathString);

                            FileStream f1;

                            // 
                            using (FileStream f2 = System.IO.File.Create(physicalPath_Base)) ;

                            xmldoc.ChildNodes[1].Attributes["NoCertificado"].Value = "";
                            xmldoc.ChildNodes[1].Attributes["Certificado"].Value = "";
                            xmldoc.ChildNodes[1].Attributes["Sello"].Value = "";
                            xmldoc.ChildNodes[1].Attributes["Fecha"].Value = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

                            #region CrearSellos
                            string cadenaOriginal = "";

                            var DtaCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                            string clavePrivada = DtaCompany.PasswordSAT;
                            string PathCER = Path.Combine(DefaulFolderXSLT, CurrentCompanyId.ToString(), DtaCompany.FileName_Cer);
                            string PathKEY = Path.Combine(DefaulFolderXSLT, CurrentCompanyId.ToString(), DtaCompany.FileName_Key);

                            string numeroCertificado, aa, b, c;
                            SelloDigital.leerCER(PathCER, out aa, out b, out c, out numeroCertificado);

                            xmldoc.ChildNodes[1].Attributes["NoCertificado"].Value = numeroCertificado;

                            byte[] bytes = Encoding.Default.GetBytes(xmldoc.OuterXml);
                            System.IO.File.WriteAllBytes(physicalPath_Base, bytes);
                            XslCompiledTransform transformador = new XslCompiledTransform(true);
                            string pathxsl = "";
                            switch (xmldoc.ChildNodes[1].Attributes["Version"].Value)
                            {
                                case "3.3":
                                    pathxsl = Path.Combine(DefaulFolderXSLT, "_cadenaoriginal_3_3.xslt");
                                    break;
                                case "4.0":
                                default:
                                    pathxsl = Path.Combine(DefaulFolderXSLT, "cadenaoriginal_4_0.xslt");
                                    break;

                            }

                            

                            
                            transformador.Load(pathxsl);



                            using (StringWriter sw = new StringWriter())
                            using (XmlWriter xwo = XmlWriter.Create(sw, transformador.OutputSettings))
                            {
                                transformador.Transform(physicalPath_Base, xwo);
                                cadenaOriginal = sw.ToString();
                            }



                            SelloDigital oSelloDigital = new SelloDigital();
                            string Certificado = oSelloDigital.Certificado(PathCER);
                            string Sello = oSelloDigital.Sellar(cadenaOriginal, PathKEY, clavePrivada);

                            xmldoc.ChildNodes[1].Attributes["Certificado"].Value = Certificado;
                            xmldoc.ChildNodes[1].Attributes["Sello"].Value = Sello;

                            byte[] bytes1 = Encoding.Default.GetBytes(xmldoc.OuterXml);
                            System.IO.File.WriteAllBytes(physicalPath_Base, bytes1);

                            #endregion




                            Path_Timbrado = Path.Combine(pathString, cFDI_Manual.Folio + "_Timbrado.xml");
                            using (f1 = System.IO.File.Create(Path_Timbrado))
                            {
                            }

                        }

                        #endregion


                        if (physicalPath_Base != "" && Path_Timbrado != "")
                            response = StampedManual(physicalPath_Base, Path_Timbrado);
                        else
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                            return View(vm);
                        }


                        if (!response.Error)
                        {
                            newInvoiceId = cFDI_Manual.Id;
                            scope.Complete();
                        }
                        else
                        {
                            ModelState.AddModelError("", response.Msj);
                        }



                    }

                    if (newInvoiceId > 0)
                    {
                        XmlDocument xml_Timbrado = new XmlDocument();

                        xml_Timbrado.Load(Path_Timbrado);

                        var XMLNodeTimbreFiscalDigital = xml_Timbrado.GetElementsByTagName("tfd:TimbreFiscalDigital");

                        string uuid = "";

                        var AttributesXMLTimbreFiscalDigital = XMLNodeTimbreFiscalDigital[0].Attributes;

                        if (AttributesXMLTimbreFiscalDigital.GetNamedItem("UUID") != null)
                            uuid = AttributesXMLTimbreFiscalDigital.GetNamedItem("UUID").Value;

                        if (uuid != "")
                        {
                            var Manual = _CFDI_ManualRepository.GetSingle(a => a.Id == newInvoiceId);
                            Manual.UUID_New = uuid;
                            _CFDI_ManualRepository.Edit(Manual);
                            _unitOfWork.Commit();
                        }


                    }

                    if (!response.Error)
                        return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }

            return View(vm);
        }


        public ActionResult CreateCFDIFromXls()
        {



            ViewBag.Action = "CreateCFDIFromXls";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCFDIFromXls(HttpPostedFileBase fileToUpload)
        {
            List<CFDIManualVM> LST_CFDIManualVM = new List<CFDIManualVM>();
            try
            {


                string FileExtension = "";
                string DefaulFolderXSLT = HttpContext.Server.MapPath("~/Files/SAT_Files/");
                if (fileToUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileToUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }


                #region Preparing data
                ISheet sheet_CFDI;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileToUpload.InputStream);
                    sheet_CFDI = hssfwb.GetSheetAt(1);//GetSheet("CFDI");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream);
                    sheet_CFDI = hssfwb.GetSheetAt(1);//.GetSheet("CFDI");
                }
                #endregion


                if (ModelState.IsValid)
                {
                    #region Load Data
                    Services.ServiceReferenceFact.TimbradoClient oTimbrado = new Services.ServiceReferenceFact.TimbradoClient();
                    CFDIManualVM NewItemm = null;
                    var DtaCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
                    ResponseStamped responseStamped = new ResponseStamped();

                    for (int row = 1; row < sheet_CFDI.LastRowNum + 1; row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_CFDI.GetRow(row) != null)
                            {
                                if (Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(0)) == "")
                                    continue;

                                _Index = Convert.ToInt32(sheet_CFDI.GetRow(row).GetCell(0).NumericCellValue);

                                string UUID = Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(1));
                                string FindUUIDandReemplace = Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(2));

                                if (UUID == "")
                                    break;

                                UUID = UUID.Replace(" ", "");

                                var Cfdi_document = _CFDI_InvoiceRepository.FindBy(a => a.UUID == UUID).FirstOrDefault();


                                if (Cfdi_document != null)
                                {
                                    //validar cancelacion
                                    bool ItsCancelled = false;
                               
                                        var respuestaCFDI = oTimbrado.VerStatus(Cfdi_document.Company.UserNamePac, Cfdi_document.Company.UserPasswordPac, Cfdi_document.UUID, double.Parse(Cfdi_document.Total.ToString()), Cfdi_document.Company.RFC, (Cfdi_document.Customer.Foreign ? "XEXX010101000" : Cfdi_document.Customer.RFC));

                                        //////if (!CurrentAppPruduction)// si no esta en produccion pasa en atumatico a vigente, esto para poder hacer pruebas
                                        //////    respuestaCFDI.Mensaje = "Cancelado";

                                        
                                        if (respuestaCFDI.Mensaje == "Cancelado")
                                            ItsCancelled = true;
                           



                                    NewItemm = new CFDIManualVM(Cfdi_document)
                                    {
                                        ItsCancelled = ItsCancelled,
                                        MsjError = (!ItsCancelled ? "Error:No se proceso,¡Este documento actualmente tiene un status Vigente ante al SAT!" : ""),
                                        Error = !ItsCancelled,
                                        Index = _Index,
                                         FindUUIDandReemplace= FindUUIDandReemplace
                                    };
                                }
                                else
                                    NewItemm = new CFDIManualVM()
                                    {
                                        UUID_OLD = UUID,
                                        Error = true,
                                        Index = _Index,
                                        MsjError = "Error: No se proceso, este UUID no se encuentra en la DB"
                                    };



                                LST_CFDIManualVM.Add(NewItemm);

                            }
                        }
                        catch (Exception e)
                        {

                            ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                        }
                    }
                    #endregion

                    #region Respaldo/ Timbrado cfdi


                    if (LST_CFDIManualVM.Any())
                    {
                        //string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string pathFilesOld = "", PathFileBaseOld = "", SAT_TypeDocument = "", Path_Timbrado = "", pathStringManual_Base = "", pathStringManual;

                        foreach (var item in LST_CFDIManualVM.Where(a => !a.Error && a.ItsCancelled))
                        {
                            try
                            {
                                

                                switch (item.SAT_TypeDocumentCode)
                                {
                                    case "I":
                                        SAT_TypeDocument = "Ingreso";
                                        break;
                                    case "E":
                                        SAT_TypeDocument = "Egreso";
                                        break;
                                    case "T":
                                        SAT_TypeDocument = "Traslado";
                                        break;
                                    case "N":
                                        SAT_TypeDocument = "Nomina";
                                        break;
                                    case "P":
                                        SAT_TypeDocument = "Pago";
                                        break;

                                }

                                pathFilesOld = Path.Combine(CurrentPathFiles, "Financial", "Invoice", "Company", item.CompanyId.ToString(), SAT_TypeDocument, item.Folio.ToString());


                                //string FullPath = Server.MapPath(pathString);
                                DirectoryInfo _Directory = new DirectoryInfo(pathFilesOld);


                                if (_Directory.Exists)
                                {


                                    _Directory.CreateSubdirectory("Backup");

                                  

                                    //ADD Data TB_CFDIManual

                                    CFDI_Manual cFDI_Manual = new CFDI_Manual
                                    {
                                        Folio = _CFDI_ManualRepository.NextCode(CurrentCompanyId),
                                        CompanyId_FK = CurrentCompanyId,
                                        Customer = item.Customer,
                                        RFC_Customer = item.RFC_Customer,
                                        Subtotal = item.Subtotal,
                                        Total = item.Total,
                                        Sys_TypeDocumentId_FK = item.TypeDocumentId,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId,
                                        Currency = item.Currency,
                                        CFDI_InvoiceId_FK = item.Id,
                                        Cat_TypeInvoiceId_FK = item.TypeInvoiceId,
                                        IsCancellation = false,
                                        UUID_OLD = item.UUID_OLD,

                                        InvoiceStatusId_FK = 1
                                    };



                                    pathStringManual = Path.Combine(CurrentPathFiles, "Financial", "Invoice", "Company", item.CompanyId.ToString(), "Manual", SAT_TypeDocument, item.Folio.ToString());

                                    Directory.CreateDirectory(pathStringManual);


                                    PathFileBaseOld = Path.Combine(pathFilesOld, string.Format("{0}_Base.xml", item.Folio));
                                    pathStringManual_Base = Path.Combine(pathStringManual, string.Format("{0}_Base.xml", item.Folio));


                                    System.IO.File.Copy(PathFileBaseOld, pathStringManual_Base, true);



                                    #region Leer XML y agregar nodos faltantes
                                    Stamped stamped = new Stamped();
                                    Comprobante comprobante = new Comprobante();
                                    comprobante = stamped.XMlToClassSATWithOutTimbreFiscalDigital(pathStringManual_Base);
                                    comprobante.Fecha = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                                    comprobante.Folio = string.Format("s_{0}", comprobante.Folio);

                                    #region Se agrega CFDI relacion tipo 04

                                    switch (item.SAT_TypeDocumentCode)
                                    {
                                        case "I":
                                        case "T":
                                        case "N":
                                        case "P":
                                            if (comprobante.CfdiRelacionados == null)
                                                comprobante.CfdiRelacionados = new ComprobanteCfdiRelacionados();

                                            ComprobanteCfdiRelacionados comprobanteCfdiRelacionados = new ComprobanteCfdiRelacionados();

                                            List<ComprobanteCfdiRelacionadosCfdiRelacionado> UUID_relacionados = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();

                                            ComprobanteCfdiRelacionadosCfdiRelacionado comprobanteCfdiRelacionadosCfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado
                                            {
                                                UUID = item.UUID_OLD
                                            };

                                            UUID_relacionados.Add(comprobanteCfdiRelacionadosCfdiRelacionado);

                                            comprobanteCfdiRelacionados.CfdiRelacionado = UUID_relacionados.ToArray();
                                            comprobanteCfdiRelacionados.TipoRelacion = "04";

                                            comprobante.CfdiRelacionados = comprobanteCfdiRelacionados;

                                            if (item.SAT_TypeDocumentCode == "P")
                                            {
                                                if (comprobante.Complemento != null)
                                                {

                                                    foreach (var itemComplemento in comprobante.Complemento)
                                                    {
                                                        foreach (var itemPago in itemComplemento.Any)
                                                        {

                                                            XmlNodeList DoctoRelacionados = itemPago.GetElementsByTagName("pago10:DoctoRelacionado");
                                                            if (DoctoRelacionados != null)
                                                            {
                                                                foreach (XmlElement docValueAtribuutes in DoctoRelacionados)
                                                                {
                                                                    XmlNode docValue = docValueAtribuutes.Attributes.GetNamedItem("IdDocumento");


                                                                    string UUID = docValue.Value;

                                                                    if (item.FindUUIDandReemplace == "1")
                                                                    {

                                                                        var UUID_New = _CFDI_ManualRepository.GetSingle(a => a.UUID_OLD == UUID && a.Sys_TypeDocumentId_FK == 1 && a.IsCancellation == false && a.UUID_New != null);

                                                                        if (UUID_New != null)
                                                                            docValueAtribuutes.Attributes.GetNamedItem("IdDocumento").Value = UUID_New.UUID_New;
                                                                        else
                                                                        {
                                                                            var dataOld = _CFDI_InvoiceRepository.GetSingle(a => a.UUID == docValue.Value && a.Folio < 3000);

                                                                            if (dataOld == null)
                                                                            {
                                                                                item.Error = true;
                                                                                item.MsjError += " No se encuentra el UUID el reemplazo(UUID Nuevo) del sig UUID " + UUID;
                                                                            }
                                                                            else
                                                                                docValueAtribuutes.Attributes.GetNamedItem("IdDocumento").Value = docValue.Value;


                                                                        }
                                                                    }else
                                                                        docValueAtribuutes.Attributes.GetNamedItem("IdDocumento").Value = docValue.Value;
                                                                }
                                                            }
                                                            //dDocumento
                                                        }


                                                    }
                                                }


                                            }
                                            break;

                                        case "E":
                                            ///se buscara los uuid nuevos que corresponden a los que estan en este nodo
                                            ///

                                            if (comprobante.CfdiRelacionados != null)
                                            {
                                                for (int i = 0; i < comprobante.CfdiRelacionados.CfdiRelacionado.Count(); i++)
                                                {
                                                    string UUID_Relation_NC = comprobante.CfdiRelacionados.CfdiRelacionado[i].UUID;
                                                    //item_UUIDRelacionados
                                                    if (item.FindUUIDandReemplace == "1")
                                                    {
                                                        var DataUUIDRelacionado = _CFDI_ManualRepository.GetSingle(a => a.UUID_OLD == UUID_Relation_NC && a.Sys_TypeDocumentId_FK == 1 && a.IsCancellation == false && a.UUID_New != null);

                                                        if (DataUUIDRelacionado != null)
                                                            comprobante.CfdiRelacionados.CfdiRelacionado[i].UUID = DataUUIDRelacionado.UUID_New;
                                                        else
                                                        {
                                                            item.Error = true;
                                                            item.MsjError += " No se encuentra el UUID el reemplazo(UUID Nuevo) del sig UUID" + UUID_Relation_NC;
                                                        }
                                                    }
                                                    else
                                                        comprobante.CfdiRelacionados.CfdiRelacionado[i].UUID = UUID_Relation_NC;

                                                }
                                            }

                                            break;

                                    }


                                    #endregion

                                    #region Se agrega tasa cero a los Items y suma impuesto de  Gral

                                    switch (item.SAT_TypeDocumentCode)
                                    {
                                        case "I":
                                        case "E":
                                        case "T":
                                        case "N":
                                            List<ComprobanteImpuestosTraslado> lst_ImpuestoGral = new List<ComprobanteImpuestosTraslado>();
                                            decimal ImporteGral = 0;
                                            foreach (var Concepto in comprobante.Conceptos)
                                            {
                                                Concepto.Impuestos = new ComprobanteConceptoImpuestos();
                                                ComprobanteConceptoImpuestosTraslado comprobanteConceptoImpuestosTraslado = new ComprobanteConceptoImpuestosTraslado
                                                {
                                                    Base = Concepto.Importe,
                                                    Impuesto = "002",
                                                    TipoFactor = "Tasa",
                                                    TasaOCuota = 0.000000m,
                                                    Importe = 0.00m
                                                };

                                                ImporteGral += comprobanteConceptoImpuestosTraslado.Importe;
                                                List<ComprobanteConceptoImpuestosTraslado> lst_trasladados = new List<ComprobanteConceptoImpuestosTraslado>
                                            {
                                                comprobanteConceptoImpuestosTraslado
                                            };

                                                Concepto.Impuestos.Traslados = lst_trasladados.ToArray();
                                            }

                                            lst_ImpuestoGral.Add(new ComprobanteImpuestosTraslado()
                                            {
                                                Importe = ImporteGral,
                                                Impuesto = "002",
                                                TasaOCuota = 0.000000m,
                                                TipoFactor = "Tasa",
                                            });

                                            comprobante.Impuestos = new ComprobanteImpuestos
                                            {
                                                TotalImpuestosTrasladados = lst_ImpuestoGral.Sum(a => a.Importe), //0.00m,
                                                Traslados = lst_ImpuestoGral.ToArray()
                                            };
                                            break;
                                        case "P":
                                            break;

                                    }


                                    #endregion

                                    if (item.Error)
                                        continue;

                                    #region Sellar CFDI

                                    string clavePrivada = DtaCompany.PasswordSAT;
                                    string PathCER = Path.Combine(DefaulFolderXSLT, CurrentCompanyId.ToString(), DtaCompany.FileName_Cer);
                                    string PathKEY = Path.Combine(DefaulFolderXSLT, CurrentCompanyId.ToString(), DtaCompany.FileName_Key);

                                    string numeroCertificado, aa, b, c;
                                    SelloDigital.leerCER(PathCER, out aa, out b, out c, out numeroCertificado);

                                    comprobante.NoCertificado = numeroCertificado;



                                    CreateXML(comprobante, pathStringManual_Base, false, false);



                                    string cadenaOriginal = "";

                                    XslCompiledTransform transformador = new XslCompiledTransform(true);

                                    string pathxsl = Path.Combine(DefaulFolderXSLT, "_cadenaoriginal_3_3.xslt");
                                    transformador.Load(pathxsl);




                                    using (StringWriter sw = new StringWriter())
                                    using (XmlWriter xwo = XmlWriter.Create(sw, transformador.OutputSettings))
                                    {
                                        transformador.Transform(pathStringManual_Base, xwo);
                                        cadenaOriginal = sw.ToString();
                                    }


                                    SelloDigital oSelloDigital = new SelloDigital();
                                    comprobante.Certificado = oSelloDigital.Certificado(PathCER);
                                    comprobante.Sello = oSelloDigital.Sellar(cadenaOriginal, PathKEY, clavePrivada);

                                    CreateXML(comprobante, pathStringManual_Base, false, false);



                                    #endregion

                                    #endregion


                                    #region Timbrado

                                    if (item.Error)
                                        continue;

                                    FileStream FS_Timbrado;
                                    Path_Timbrado = Path.Combine(pathStringManual, string.Format("{0}_Timbrado.xml", item.Folio));
                                    using (FS_Timbrado = System.IO.File.Create(Path_Timbrado))
                                    {
                                    }

                                    responseStamped = StampedManual(pathStringManual_Base, Path_Timbrado);

                                    if (!responseStamped.Error)
                                    {
                                        
                                        //    newInvoiceId = cFDI_Manual.Id;


                                        Stamped _Stamped = new Stamped();
                                        Comprobante _Comprobante = new Comprobante();

                                        string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                        string PathTemp = Patxml;

                                        Patxml += "/" + cFDI_Manual.CompanyId_FK + "/Manual/" + SAT_TypeDocument + "/" + item.Folio + "/" + item.Folio + "_Timbrado.xml";


                                        _Comprobante = _Stamped.XMlToClassSAT(Patxml);
                                        cFDI_Manual.UUID_New = _Comprobante.TimbreFiscalDigital.UUID;
                                        ///dataInvoice.CFDI_Invoice.UUID= _Comprobante.TimbreFiscalDigital.UUID;//cambio UUID documento trasaccionOriginal
                                        cFDI_Manual.InvoiceStatusId_FK = 7;
                                        cFDI_Manual.Modified_Date = DateTime.Now;
                                        cFDI_Manual.Modified_User = CurrentUserId;
                                        _CFDI_ManualRepository.Add(cFDI_Manual);
                                        _unitOfWork.Commit();
                                        

                                        var dataManualCFDI = _CFDI_ManualRepository.FindBy(a => a.Id == cFDI_Manual.Id).Include(a=>a.InvoiceStatus).FirstOrDefault();

                                        dataManualCFDI.CFDI_Invoice.UUID = _Comprobante.TimbreFiscalDigital.UUID;//cambio UUID documento trasaccionOriginal
                                        _CFDI_InvoiceRepository.Edit(dataManualCFDI.CFDI_Invoice);
                                        _unitOfWork.Commit();

                                        // var DataInvoiceAplicado= _CFDI_ManualRepository.FindBy(a => a.Id == newInvoiceId).Include(a=>a.InvoiceStatus).FirstOrDefault();

                                        item.UUID_New = dataManualCFDI.UUID_New;
                                        item.Status = dataManualCFDI.InvoiceStatus.Name;

                                        #region BAckUp archivos Base(orginales a reemplazar)

                                        //BackupArchivos con tasa excenta
                                        foreach (var _File in _Directory.GetFiles("*.xml"))
                                        {
                                            try
                                            {
                                                System.IO.File.Copy(_File.FullName, Path.Combine(pathFilesOld, "Backup", _File.Name), true);
                                            }
                                            catch (IOException e)
                                            {
                                                item.Error = true;
                                                item.MsjError += " Se timbro y genero los archivos, pero ocurrio un error al tratar de hacer el backup";
                                                Console.WriteLine(e.Message);
                                            }
                                        }

                                        //reemplazo acrvhivos 
                                        // ="", 

                                        string Path_Timbrado_reemplaza = Path.Combine(pathFilesOld, string.Format("{0}_Timbrado.xml", item.Folio));
                                        string Path_Base_reemplaza = Path.Combine(pathFilesOld, string.Format("{0}_Base.xml", item.Folio));
                                        item.Folio = cFDI_Manual.Folio;
                                        try
                                        {
                                            System.IO.File.Copy(pathStringManual_Base, Path_Base_reemplaza, true);
                                            System.IO.File.Copy(Path_Timbrado, Path_Timbrado_reemplaza, true);
                                        }
                                        catch (IOException e)
                                        {

                                            Console.WriteLine(e.Message);
                                            item.Error = true;
                                            item.MsjError += " Ocurrio un erro a tratar de reemplazar los archivos";
                                        }


                                        #endregion

                                    }
                                    else
                                    {
                                        item.Error = true;
                                        item.MsjError = responseStamped.Msj;
                                        continue;
                                    }
                                    #endregion
                                    //}


                                }


                            }
                            catch (Exception e)
                            {
                                item.Error = true;
                                item.MsjError += "Error gral" + e.Message;
                                ModelState.AddModelError("", e.Message);
                            }
                        }
                    }

                    #endregion
                }

            }
            catch (Exception e)
            {

                ModelState.AddModelError("", e.Message);
            }
            ViewBag.Action = "CreateCFDIFromXls";
            return View(LST_CFDIManualVM);
        }


        public ActionResult CreateCfdiWithIvaManual()
        {
            ViewBag.Iva = _IComboBox.GetValueTaxes(eClassTaxes.Trasladado,eTaxes.IVA, true);
            ViewBag.Action = "CreateCfdiWithIvaManual";
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CreateCfdiWithIvaManual(HttpPostedFileBase fileToUpload, int IVAId)
        {
            List<CFDIManualVM> LST_CFDIManualVM = new List<CFDIManualVM>();
            try
            {
                string FileExtension = "";


                if (fileToUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileToUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }


                #region Preparing data
                ISheet sheet_CFDI;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileToUpload.InputStream);
                    sheet_CFDI = hssfwb.GetSheetAt(0);//GetSheet("CFDI");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream);
                    sheet_CFDI = hssfwb.GetSheetAt(0);//.GetSheet("CFDI");
                }
                #endregion

                var tax = _ValueTaxesRepository.GetSingle(a => a.Id == IVAId);
                var DtaCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                if (!ModelState.IsValid)
                    goto _return;

                for (int row = 1; row < sheet_CFDI.LastRowNum + 1; row++)
                {
                    int _Index = 0;
                    try
                    {
                        if (sheet_CFDI.GetRow(row) != null)
                        {
                            if (Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(0)) == "")
                                continue;

                            _Index = Convert.ToInt32(sheet_CFDI.GetRow(row).GetCell(0).NumericCellValue);

                            string UuidARFeemplazar = Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(1));

                            UuidARFeemplazar = UuidARFeemplazar.Replace(" ", "");

                            if (string.IsNullOrEmpty(UuidARFeemplazar) || string.IsNullOrWhiteSpace(UuidARFeemplazar))
                                break;



                            var Cfdi_document = _CFDI_InvoiceRepository.GetSingle(a => a.UUID == UuidARFeemplazar &&
                                                                                       a.Cat_CompanyId_FK == CurrentCompanyId);

                            if (Cfdi_document == null)
                            {
                                LST_CFDIManualVM.Add(new CFDIManualVM()
                                {
                                    //CFDI_InvoiceId_FK=Cfdi_document.Id,
                                    UUID_OLD = UuidARFeemplazar,
                                    Error = true,
                                    Index = _Index,
                                    MsjError = "Error: No se proceso, este UUID no se encuentra en la DB"
                                });
                                continue;
                            }
                            //validar cancelacion
                            bool ItsCancelled = false;

                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathXml = Path.Combine(PathSystem, CurrentCompanyId.ToString(), "Ingreso", Cfdi_document.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cfdi_document.Folio));

                            var _DataCfdi = new XMlToClassCFDI(CurrentCfdiVersion, PathXml);
                            var DataCFDI = _DataCfdi.GetDataCfdi_40();
                            string _UUID = _DataCfdi.Get_UUID();

                            
                            ERP.Web.ConsultaCFDI.ConsultaCFDIServiceClient _ConsultaCFDI = new ERP.Web.ConsultaCFDI.ConsultaCFDIServiceClient();//new ConsultaCFDIServiceClient();


                            string Sello = DataCFDI.Sello.Substring((DataCFDI.Sello.Length - 8), 8);
                            string querySend = "?re=" + DataCFDI.Emisor.Rfc + "&rr=" + DataCFDI.Receptor.Rfc + "&tt=" + DataCFDI.Total + "&id=" + _DataCfdi.Get_UUID() + "&fe=" + Sello;
                            ERP.Web.ConsultaCFDI.Acuse acuse = _ConsultaCFDI.Consulta(querySend);

                            ItsCancelled = (acuse.Estado == "Cancelado");


                            if (CurrentAppPruduction == false)
                                ItsCancelled = true;


                            LST_CFDIManualVM.Add( new CFDIManualVM(Cfdi_document)
                            {
                                ItsCancelled = ItsCancelled,
                                MsjError = (!ItsCancelled ? "Error:No se proceso,¡Este documento actualmente tiene un status Vigente ante al SAT!" : ""),
                                Error = !ItsCancelled,
                                Index = _Index,

                            });



                            }
                     


                            

                        
                    }
                    catch (Exception e)
                    {

                        ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                    }
                }


                string DefaulFolderXSLT = HttpContext.Server.MapPath("~/Files/SAT_Files/");

                if (LST_CFDIManualVM.Count > 0)
                {



                    //string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                    List<CFDI_Manual> lstNewCfdiManual = new List<CFDI_Manual>();
                        foreach (var item in LST_CFDIManualVM.Where(a => !a.Error && a.ItsCancelled))
                        {

                        string pathFilesOld = "", SAT_TypeDocument = "";

                        var InvoiceToEditData = _CFDI_InvoiceRepository.GetSingle(a => a.Id == item.CFDI_InvoiceId_FK);


                        if (InvoiceToEditData.CFDI_InvoiceItem.All(a => a.SA_POSItemId_FK != null))//POS
                        {
                            foreach(var CfdiItem in InvoiceToEditData.CFDI_InvoiceItem)
                            {

                                if (CfdiItem.Article.Sys_TypeTaxeId_FK == 2) {

                                    _CFDI_InvoiceItemTaxesRepository.DeleteWhere(a => a.CFDI_InvoiceItemId_FK == CfdiItem.Id);

                                    decimal Total = CfdiItem.SA_POSItems.Total;
                                    decimal SubTotal = (Total / ((tax.Value / 100) + 1));
                                    decimal Impuesto = Total - SubTotal;


                                    decimal UnitPrice = CfdiItem.SA_POSItems.UnitPrice;

                                    decimal ImpuestoUnitario = UnitPrice - (UnitPrice / ((tax.Value / 100) + 1));

                                    CfdiItem.UnitPrice = (UnitPrice - ImpuestoUnitario);
                                   // CfdiItem.UnitPrice = CfdiItem.SA_POSItems.UnitPrice;
                                   
                                    CfdiItem.IVA = Impuesto;
                                    CfdiItem.Amount = Total;
                                    
                                    CfdiItem.CFDI_InvoiceItemTaxes = new List<CFDI_InvoiceItemTaxes> {
                                        new CFDI_InvoiceItemTaxes() {
                                                ValueTaxesId_FK=tax.Id,
                                                Value=tax.Value,
                                                Percentage=tax.Percentage,
                                                IvaValue=tax.IvaValue,
                                                Total=Impuesto,
                                                Iva=tax.Iva,

                                                Created_User = CurrentUserId,
                                                Created_Date = DateTime.Now,
                                        }
                                    };
                                }
                               
                                
                            }

                            InvoiceToEditData.Total = InvoiceToEditData.CFDI_InvoiceItem.Select(a => a.Amount).Sum();
                            InvoiceToEditData.ToPay = InvoiceToEditData.Total;
                            InvoiceToEditData.SubTotal = InvoiceToEditData.Total - InvoiceToEditData.CFDI_InvoiceItem.Select(a => a.IVA).Sum();
                            InvoiceToEditData.IVA = tax.Value;
                            InvoiceToEditData.InvoiceTaxSummary = true;

                            _CFDI_InvoiceRepository.Edit(InvoiceToEditData);
                            _unitOfWork.Commit();
                        }




                        try
                            {


                                switch (item.SAT_TypeDocumentCode)
                                {
                                    case "I":
                                        SAT_TypeDocument = "Ingreso";
                                        break;
                                    case "E":
                                        SAT_TypeDocument = "Egreso";
                                        break;
                                    case "T":
                                        SAT_TypeDocument = "Traslado";
                                        break;
                                    case "N":
                                        SAT_TypeDocument = "Nomina";
                                        break;
                                    case "P":
                                        SAT_TypeDocument = "Pago";
                                        break;

                                }

                                pathFilesOld = Path.Combine(CurrentPathFiles, "Financial", "Invoice", "Company", item.CompanyId.ToString(), SAT_TypeDocument, item.Folio.ToString());


                                //string FullPath = Server.MapPath(pathString);
                                DirectoryInfo _Directory = new DirectoryInfo(pathFilesOld);


                                if (_Directory.Exists)
                                {


                                    _Directory.CreateSubdirectory("Backup");





                                  string  PathFileBaseOld = Path.Combine(pathFilesOld, string.Format("{0}_Base.xml", item.Folio));
                                  string PathBackupBase = Path.Combine(pathFilesOld, "Backup", string.Format("{0}_Base.xml", item.Folio));
                                  System.IO.File.Move(PathFileBaseOld, PathBackupBase);

                                string PathTimbrado= Path.Combine(pathFilesOld, string.Format("{0}_Timbrado.xml", item.Folio));
                                string PathBakupTimbrado = Path.Combine(pathFilesOld, "Backup", string.Format("{0}_Timbrado.xml", item.Folio));
                                System.IO.File.Move(PathTimbrado, PathBakupTimbrado);



                            }

                           var responseStamped= _IStampedServices.StampedInvoice(InvoiceToEditData.Id, CurrentAppPruduction, new List<string> { item.UUID_OLD }, "04");

                            if (responseStamped.Error)
                            {
                                item.Error = true;
                                item.MsjError += "Error gral" + responseStamped.Msj;
                                
                            }
                            else
                            {
                                CFDI_Manual cFDI_Manual = new CFDI_Manual
                                {
                                    Folio = _CFDI_ManualRepository.NextCode(CurrentCompanyId),
                                    CompanyId_FK = CurrentCompanyId,
                                    Customer = item.Customer,
                                    RFC_Customer = item.RFC_Customer,
                                    Subtotal = item.Subtotal,
                                    Total = item.Total,
                                    Sys_TypeDocumentId_FK = item.TypeDocumentId,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                    Currency = item.Currency,
                                    CFDI_InvoiceId_FK = item.Id,
                                    Cat_TypeInvoiceId_FK = item.TypeInvoiceId,
                                    IsCancellation = false,
                                    UUID_OLD = item.UUID_OLD,

                                    InvoiceStatusId_FK = 1,

                                };
                                //lstNewCfdiManual.add(cFDI_Manual);


                                var Invoice = _CFDI_InvoiceRepository.GetSingle(a => a.Id == InvoiceToEditData.Id);
                                string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));


                                string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                                if (uuid != "")
                                {
                                    Invoice.UUID = uuid;
                                    _CFDI_InvoiceRepository.Edit(Invoice);
                                    _unitOfWork.Commit();

                                }
                                cFDI_Manual.UUID_New = uuid;
                                item.UUID_New = uuid;
                                lstNewCfdiManual.Add(cFDI_Manual);
                            }
                      


                        }
                        catch (Exception e)
                            {
                                item.Error = true;
                                item.MsjError += "Error gral" + e.Message;
                                ModelState.AddModelError("", e.Message);
                            }
                        }

                    if (lstNewCfdiManual.Count() > 0)
                    {
                        _CFDI_ManualRepository.AddRange(lstNewCfdiManual);
                        _unitOfWork.Commit();
                    }

                }



            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Iva = _IComboBox.GetValueTaxes(eClassTaxes.Trasladado, eTaxes.IVA, true);
            ViewBag.Action = "CreateCfdiWithIvaManual";
            return View(LST_CFDIManualVM);
        }

        public ActionResult CFDI_ManualDocuments()
        {
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            List<CFDIManualVM> lst_Manual = new List<CFDIManualVM>();
            try
            {

                var data = _CFDI_ManualRepository.FindBy(a => a.IsCancellation == false && a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1));
                foreach (var item in data)
                    lst_Manual.Add(new CFDIManualVM(item));


                ViewBag.Customers = CmbCustomers(data.Select(a => a.CFDI_Invoice.Customer).ToList());
                ViewBag.TypeCFDI = Get_TypeCFDI();
                ViewBag.StatusCFDI = GetInvoiceStatus();
            }
            catch
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(lst_Manual);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CFDI_ManualDocuments(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? TypeCFDI, int? StatusCFDI, bool SendEmail)
        {

            List<CFDIManualVM> lst_Manual = new List<CFDIManualVM>();
            try
            {

                var data = _CFDI_ManualRepository.FindBy(
                    a => !a.IsCancellation &&
                    a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                    (CustomerId == null || a.CFDI_Invoice.Cat_CustomerId_FK == CustomerId) &&
                    (TypeCFDI == null || a.Cat_TypeInvoiceId_FK == TypeCFDI) &&
                    (StatusCFDI == null || a.InvoiceStatusId_FK == StatusCFDI)
                    );

                foreach (var item in data)
                {
                    var E = new CFDIManualVM(item);
                    if (SendEmail)
                    {
                        if (item.CFDI_InvoiceId_FK != null)
                        {
                            if (item.Cat_TypeInvoiceId_FK == 1 && E.Email==false)
                                E.Email = T_SendMailInvoice(item.CFDI_InvoiceId_FK.Value); 
                            if (item.Cat_TypeInvoiceId_FK == 6 && E.Email == false)
                                E.Email = T_SendMailCP(item.CFDI_InvoiceId_FK.Value);
                        }
                    }
                    lst_Manual.Add(E);
                }

                _unitOfWork.Commit(); 
                ViewBag.Customers = CmbCustomers(data.Select(a => a.CFDI_Invoice.Customer).ToList());
            }
            catch
            {


            }
            ViewBag.TypeCFDI = Get_TypeCFDI();
            ViewBag.StatusCFDI = GetInvoiceStatus();
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(lst_Manual);
        }

        #region Cancelacion Manual
        public ActionResult CanceledDocuments()
        {

            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            List<CFDIManualVM> lst_Manual = new List<CFDIManualVM>();
            try
            {

                var data = _CFDI_ManualRepository.FindBy(a => a.IsCancellation && a.Created_Date >= DateStart && a.Created_Date < DateEnd);
                foreach (var item in data)
                    lst_Manual.Add(new CFDIManualVM(item));


                ViewBag.Customers = CmbCustomers(data.Select(a => a.CFDI_Invoice.Customer).ToList());
            }
            catch
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.TypeCFDI = Get_TypeCFDI();
            ViewBag.StatusCFDI = GetInvoiceStatus();
            return View(lst_Manual);
        }

        [HttpPost]
        public ActionResult CanceledDocuments(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? TypeCFDI, int? StatusCFDI)
        {


            List<CFDIManualVM> lst_Manual = new List<CFDIManualVM>();
            try
            {

                var data = _CFDI_ManualRepository.FindBy(
                    a => a.IsCancellation &&
                    a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                    (CustomerId == null || a.CFDI_Invoice.Cat_CustomerId_FK == CustomerId) &&
                    (TypeCFDI==null || a.Cat_TypeInvoiceId_FK== TypeCFDI) &&
                    (StatusCFDI==null || a.InvoiceStatusId_FK==StatusCFDI)
                    );

                foreach (var item in data)
                    lst_Manual.Add(new CFDIManualVM(item));

                ViewBag.Customers = CmbCustomers(data.Select(a => a.CFDI_Invoice.Customer).ToList());
                //ViewBag.TypeCFDI=_IComboBox.typed
                //ViewBag.StatusCFDI=
            }
            catch
            {


            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.TypeCFDI = Get_TypeCFDI();
            ViewBag.StatusCFDI = GetInvoiceStatus();
            return View(lst_Manual);
        }

        public ActionResult CancelCFDIFromXls()
        {
            ViewBag.Action = "CancelCFDIFromXls";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelCFDIFromXls(HttpPostedFileBase fileToUpload)
        {

            List<CFDIManualVM> LST_CFDIManualVM = new List<CFDIManualVM>();
            try
            {
                string FileExtension = "";
                if (fileToUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileToUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                if (ModelState.IsValid)
                {

                    #region Preparing data
                    ISheet sheet_CFDI;

                    if (FileExtension == ".xls")
                    {
                        HSSFWorkbook hssfwb = new HSSFWorkbook(fileToUpload.InputStream);
                        sheet_CFDI = hssfwb.GetSheetAt(0);//.GetSheet("CFDI");
                    }
                    else
                    {
                        XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream);
                        sheet_CFDI = hssfwb.GetSheetAt(0);//GetSheet("CFDI");
                    }
                    #endregion

                    #region Load Data
                    bool error = false;

                    for (int row = 1; row < sheet_CFDI.LastRowNum + 1; row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_CFDI.GetRow(row) != null)
                            {
                                if (Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(0)) == "")
                                    continue;

                                _Index = Convert.ToInt32(sheet_CFDI.GetRow(row).GetCell(0).NumericCellValue);

                                string UUID = Utilities.ValidateTextCellNPOI(sheet_CFDI.GetRow(row).GetCell(1));

                                if (UUID == "")
                                    break;

                                UUID = UUID.Replace(" ", "");

                                var Cfdi_document = _CFDI_InvoiceRepository.GetSingle(a => a.UUID == UUID && 
                                                                                      a.Cat_CompanyId_FK==CurrentCompanyId &&
                                                                                      a.InvoiceStatusId_FK!=8 &&
                                                                                      a.InvoiceStatusId_FK != 9 &&
                                                                                      a.InvoiceStatusId_FK != 10
                                                                                      );

                                if (Cfdi_document == null)
                                    error = true;


                                CFDIManualVM NewItemm = null;
                                if (!error)
                                {
                                    try
                                    {

                                        ResponseStamped responseStamped = SendInvoiceCancel(Cfdi_document.Id);

                                        if (!responseStamped.Error)
                                        {

                                            CFDI_Manual cFDI_Manual = new CFDI_Manual
                                            {
                                                Folio = _CFDI_ManualRepository.NextCode(CurrentCompanyId),
                                                CompanyId_FK = CurrentCompanyId,
                                                Customer = Cfdi_document.Customer.Name,
                                                RFC_Customer = Cfdi_document.Customer.RFC,
                                                Subtotal = Cfdi_document.SubTotal,
                                                Total = Cfdi_document.Total,
                                                Sys_TypeDocumentId_FK = Cfdi_document.Cat_SAT_TypeDocumentId_FK,
                                                Created_Date = DateTime.Now,
                                                Created_User = CurrentUserId,
                                                Currency = Cfdi_document.Currency.Code,
                                                CFDI_InvoiceId_FK = Cfdi_document.Id,
                                                Cat_TypeInvoiceId_FK = Cfdi_document.Cat_TypeInvoiceId_FK.Value,
                                                IsCancellation = true,
                                                UUID_OLD = UUID,
                                                InvoiceStatusId_FK = int.Parse(responseStamped.Msj)
                                            };

                                            _CFDI_ManualRepository.Add(cFDI_Manual);
                                            _unitOfWork.Commit();

                                            var DataCFDIManual = _CFDI_ManualRepository.FindBy(a => a.Id == cFDI_Manual.Id).Include(a => a.InvoiceStatus).FirstOrDefault();
                                            NewItemm = new CFDIManualVM()
                                            {
                                                Folio = DataCFDIManual.Folio,
                                                Error = false,
                                                Index = _Index,
                                                UUID_OLD = UUID,
                                                MsjError = "",
                                                Status = DataCFDIManual.InvoiceStatus.Name
                                            };
                                        }
                                        else
                                        {
                                            NewItemm = new CFDIManualVM()
                                            {
                                                Error = true,
                                                Index = _Index,
                                                UUID_OLD = UUID,
                                                MsjError = responseStamped.Msj,
                                            };
                                        }
                                    }
                                    catch (Exception e)
                                    {

                                        NewItemm = new CFDIManualVM()
                                        {
                                            Error = true,
                                            Index = _Index,
                                            UUID_OLD = UUID,
                                            MsjError = e.Message + " Message: " + e.Message + ", inner:" + e.InnerException + " STack:" + e.StackTrace,
                                        };


                                    }
                                }
                                else
                                {
                                    NewItemm = new CFDIManualVM()
                                    {
                                        UUID_OLD = UUID,
                                        Error = error,
                                        Index = _Index,
                                        MsjError = "Error: No se proceso, este UUID no se encuentra en la DB"
                                    };
                                }

                                LST_CFDIManualVM.Add(NewItemm);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                        }
                    }
                    #endregion
                }

            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError + " Message: " + e.Message + ", inner:" + e.InnerException + " STack:" + e.StackTrace);
            }
            ViewBag.Action = "CancelCFDIFromXls";
            return View(LST_CFDIManualVM);
        }

        #endregion


        public ActionResult DowloadXML(int Id)
        {
            try
            {
                var _Invoice = _CFDI_ManualRepository.GetSingle((a => a.Id == Id));
                if (_Invoice == null)
                    return null;

                string SAT_TypeDocument = "";
                switch (_Invoice.SAT_TypeDocument.Code)
                {
                    case "I":
                        SAT_TypeDocument = "Ingreso";
                        break;
                    case "E":
                        SAT_TypeDocument = "Egreso";
                        break;
                    case "T":
                        SAT_TypeDocument = "Traslado";
                        break;
                    case "N":
                        SAT_TypeDocument = "Nomina";
                        break;
                    case "P":
                        SAT_TypeDocument = "Pago";
                        break;

                }

                string fullPath = Path.Combine(CurrentPathFiles, "Financial", "Invoice", "Company", CurrentCompanyId.ToString(), "Manual",(_Invoice.IsCancellation? "Cancelacion" : SAT_TypeDocument),_Invoice.CFDI_Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml",_Invoice.CFDI_Invoice.Folio));
                //string fullPath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "CFDI_Manual", _Invoice.Folio.ToString(), _Invoice.Folio + "_Timbrado.xml");

                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet,string.Format("s_{0}_Timbrado.xml",_Invoice.CFDI_Invoice.Folio));
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        #endregion

        #region Private 

        private ResponseStamped StampedManual(string FilePathBase, string FilePathFinally)
        {
            ResponseStamped responseStamped = new ResponseStamped();
            try
            {


                var DataCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);


                byte[] bXML = System.IO.File.ReadAllBytes(FilePathBase);

                string UserPAQ = "";
                string PassPaq = "";
                if (DataCompany.ConfigPACS.Any(a => a.PACId == DataCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DataCompany.ConfigPACS.Where(a => a.PACId == DataCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = DataCompany.UserNamePac;
                    PassPaq = DataCompany.UserPasswordPac;
                }


                switch (DataCompany.CompanySystemAlteration.CurrentPAC)
                {
                    case Model.System.enums.PacTimbrado.FacturaCenter:


                        Services.ServiceReferenceFact.RespuestaCFDi respuestaCFDI = new Services.ServiceReferenceFact.RespuestaCFDi();

                        

                        Services.ServiceReferenceFact.TimbradoClient oTimbrado = new Services.ServiceReferenceFact.TimbradoClient();

                        if (CurrentAppPruduction)
                        {
                            ///productivo
                            respuestaCFDI = oTimbrado.Timbrar(UserPAQ, PassPaq, bXML);
                        }
                        else
                        {
                            //Pruebas
                            respuestaCFDI = oTimbrado.TimbrarTest(UserPAQ, PassPaq, bXML);
                        }


                        if (respuestaCFDI.Documento == null)
                        {
                            responseStamped.Error = true;
                            responseStamped.Msj = respuestaCFDI.Mensaje;
                        }
                        else
                        {
                            System.IO.File.WriteAllBytes(FilePathFinally, respuestaCFDI.Documento);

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



                        ITNS.ERP.Services.TimbrarCFDIPac2.TimbradoPortTypeClient portClient = null;
                        portClient = (CurrentAppPruduction)
                            ? new ITNS.ERP.Services.TimbrarCFDIPac2.TimbradoPortTypeClient(prod_endpoint)
                            : portClient = new ITNS.ERP.Services.TimbrarCFDIPac2.TimbradoPortTypeClient(test_endpoint);

                        try
                        {
                            //byte[] bytes = Encoding.UTF8.GetBytes(System.IO.File.ReadAllText(bXML));
                            System.Console.WriteLine("Sending request...");
                            System.Console.WriteLine("EndPoint = " + portClient.Endpoint.Address);
                         ITNS.ERP.Services.TimbrarCFDIPac2.CFDICertificacion response = portClient.timbrar(UserPAQ, PassPaq, bXML, false);

                            System.Console.WriteLine("Información de la transacción");
                            System.Console.WriteLine(response.status);
                            System.Console.WriteLine(response.mensaje);
                            System.Console.WriteLine("Resultados recibidos" + response.resultados.Length);
                           ITNS.ERP.Services.TimbrarCFDIPac2.CFDIResultadoCertificacion[] resultados = response.resultados;

                            Console.WriteLine(resultados);

                            if (resultados[0].status == 200)
                            {

                                

                                System.IO.File.WriteAllBytes(FilePathFinally, resultados[0].cfdiTimbrado);
                                responseStamped.Error = false;
                                //resultados[0].cfdiTimbrado
                            }
                            else
                            {
                                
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
                responseStamped.Error = true;
                responseStamped.Msj = e.Message;

            }
            return responseStamped;
        }

        private ResponseStamped SendInvoiceCancel(int Id)
        {
            try
            {
                var data = _CFDI_InvoiceRepository.GetSingle(a => a.Id == Id);

                string PathFiles = Path.Combine(Server.MapPath("~/Files/SAT_Files/"), Path.Combine(CurrentCompanyId.ToString(), CurrentCompanyId + ".pfx"));
                if (!System.IO.File.Exists(PathFiles))
                {
                    var PFX = GeneratePFX();
                    if (PFX.Error)
                        return new ResponseStamped(PFX.Msj, PFX.Error);
                }


                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                string UserPAQ = DtaCompany.UserNamePac;
                string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = CurrentCompanyId + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = CurrentCompanyId + @"\" + DtaCompany.FileName_Key;
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                var CurrenPAc = DtaCompany.CompanySystemAlteration.CurrentPAC;

                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }


                CancelInvoice cancel = new CancelInvoice(); 

                return cancel.Cancel(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC, data.Company.RFC,
                    UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY, true);


            }
            catch (Exception e)
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }

        public ResponseStamped GeneratePFX()
        {
            try
            {

                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);



                string DirectoryOPenSSL = _ParameterRepository.GetParameter("Admin", "DirectoryOPenSSL");
                string UserPAQ = DtaCompany.UserNamePac;
                string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = CurrentCompanyId + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = CurrentCompanyId + @"\" + DtaCompany.FileName_Key;


                PFX pfx = new PFX();

                return pfx.GeneratePFX(PathCER, PathKEY, PassSAT, CurrentCompanyId, DirectoryOPenSSL);
            }
            catch
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
            //
        }

        public ActionResult SyncSATCancel()
        {
            try
            {

                var cfdi = _CFDI_ManualRepository.FindBy(a => a.InvoiceStatusId_FK == 8 && a.IsCancellation).ToList();

                foreach (var item in cfdi)
                {
                    Services.ServiceReferenceFact.TimbradoClient oTimbrado = new Services.ServiceReferenceFact.TimbradoClient();

                    var respuestaCFDI = oTimbrado.VerStatus(item.Company.UserNamePac, item.Company.UserPasswordPac, item.UUID_OLD, double.Parse(item.Total.ToString()), item.Company.RFC, (item.CFDI_Invoice.Customer.Foreign? "XEXX010101000" : item.RFC_Customer));


                    switch (respuestaCFDI.Mensaje)
                    {
                        case "Cancelado":
                            item.InvoiceStatusId_FK = 9;
                            item.Modified_Date = DateTime.Now;
                            item.Modified_User = CurrentUserId;

                            if (respuestaCFDI.Documento != null)
                            {
                                string DefaulFolder = Server.MapPath(_ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles"));
                                string pathString = Path.Combine(DefaulFolder, CurrentCompanyId.ToString(), "Manual", "Cancelacion", item.CFDI_Invoice.Folio.ToString());

                                Directory.CreateDirectory(pathString);

                                string PatXML_ConTimbre = Path.Combine(pathString, item.CFDI_Invoice.Folio.ToString(), "_TimbradoAcuseFinal.xml");

                                if (!System.IO.File.Exists(PatXML_ConTimbre))
                                {
                                    FileStream fs = null;
                                    using (fs = System.IO.File.Create(PatXML_ConTimbre))
                                    {
                                    }
                                }

                                System.IO.File.WriteAllBytes(PatXML_ConTimbre, respuestaCFDI.Documento);
                            }
                            _CFDI_ManualRepository.Edit(item);
                            _unitOfWork.Commit();
                            break;
                            //case "Vigente":
                            //    item.InvoiceStatusId_FK = 1;
                            //    item.Modified_Date = DateTime.Now;
                            //    item.Modified_User = CurrentUserId;
                            //    break;
                    }

                }
            }
            catch (Exception e)
            {

                return Json(0);
            }

            return Json(1);
        }

        private IEnumerable<SelectListItem> CmbCustomers(List<Customer> customers)
        {
            if (customers != null)
            {
                foreach (var customer in customers.Distinct())
                    yield return new SelectListItem { Text = string.Format("{0} | {1}", customer.Code, customer.Name), Value = customer.Id.ToString() };
            }

        }

        private void CreateXML(Comprobante comprobante, string pathXML, bool InvoiceLegend, bool ComercioExteior)
        {

            XmlSerializerNamespaces xmlNameSpace = new XmlSerializerNamespaces();
            xmlNameSpace.Add("cfdi", "http://www.sat.gob.mx/cfd/3");
            xmlNameSpace.Add("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
            xmlNameSpace.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");

            if (comprobante.Serie == "P")
            {
                comprobante.xsiSchemaLocation = "http://www.sat.gob.mx/cfd/3 http://www.sat.gob.mx/sitio_internet/cfd/3/cfdv33.xsd  http://www.sat.gob.mx/Pagos http://www.sat.gob.mx/sitio_internet/cfd/Pagos/Pagos10.xsd";
                xmlNameSpace.Add("pago10", "http://www.sat.gob.mx/Pagos");
            }

            if (comprobante.Serie == "I")
            {
                string SchemaLocation = "http://www.sat.gob.mx/cfd/3 http://www.sat.gob.mx/sitio_internet/cfd/3/cfdv33.xsd";
                if (InvoiceLegend)
                {
                    xmlNameSpace.Add("leyendasFisc", "http://www.sat.gob.mx/leyendasFiscales");
                    SchemaLocation += " http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd"; ;
                    //comprobante.xsiSchemaLocation = " http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd http://www.sat.gob.mx/leyendasFiscales http://www.sat.gob.mx/sitio_internet/cfd/leyendasFiscales/leyendasFisc.xsd";
                }

                if (ComercioExteior)
                {
                    xmlNameSpace.Add("cce11", "http://www.sat.gob.mx/ComercioExterior11");
                    SchemaLocation += " http://www.sat.gob.mx/ComercioExterior11 http://www.sat.gob.mx/sitio_internet/cfd/ComercioExterior11/ComercioExterior11.xsd";
                }

                comprobante.xsiSchemaLocation = SchemaLocation;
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


            System.IO.File.WriteAllText(pathXML, sXlm);
        }

       
        public IEnumerable<SelectListItem> Get_TypeCFDI()
        {
            yield return new SelectListItem { Text = Resource.Invoice, Value = 1.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNoteFinancial, Value = 2.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNoteReturn, Value = 3.ToString() };
            yield return new SelectListItem { Text = Resource.PaymentComplement, Value = 6.ToString() };
        }

        public IEnumerable<SelectListItem> GetInvoiceStatus()
        {
            yield return new SelectListItem { Text = Resource.Pending2, Value = 1.ToString() };
            yield return new SelectListItem { Text = Resource.Applied, Value = 7.ToString() };
            yield return new SelectListItem { Text = Resource.PreCancel, Value = 8.ToString() };
            yield return new SelectListItem { Text = Resource.Cancelled, Value = 9.ToString() };
            yield return new SelectListItem { Text = Resource.CanceledWithErrors, Value = 10.ToString() };
        }

        #endregion

        #region SendEmail  
        public ActionResult SendMailInvoice(int InvoiceId)
        {
            try
            { 
                string Patxml = "";
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();
                Comprobante comprobante = new Comprobante();
                string fullPath = "";
                CFDI_Invoice data = new CFDI_Invoice();
                CFDI_Manual dataManual = new CFDI_Manual();

                try
                {
                    data = _CFDI_InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();
                    dataManual = _CFDI_ManualRepository.FindBy(a => a.CFDI_InvoiceId_FK == InvoiceId && a.IsCancellation==false).FirstOrDefault();

                    if (data == null)
                        return Json(false);

                    vm = new InvoicePDF(data)
                    {
                        Folio = data.Folio.ToString()
                    };
                    Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    string PathTemp = Patxml;


                    Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                    PathTemp += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + ".png";

                    comprobante = timbre.XMlToClassSAT(Patxml);

                    ViewBag.DataXML = comprobante;

                    vm.CertificationDate = comprobante.Fecha;

                    vm.IssuerCertificate = comprobante.NoCertificado;
                    vm.SATcertificate = comprobante.Certificado;
                    ViewBag.IVA = data.IVA;

                    decimal Total = 0, SubTotal = 0, Impuestos = 0;

                    vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);
                    if (comprobante != null)
                    {
                        Total += comprobante.Conceptos.Sum(a => a.Importe);
                        SubTotal = Total;

                        vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), comprobante.Folio);
                        if (comprobante.Impuestos != null)
                            Impuestos += comprobante.Impuestos.TotalImpuestosTrasladados;

                        Total += Impuestos;

                        if (comprobante.CfdiRelacionados != null)
                        {
                            if (vm.UUID_Relacionado == null)
                                vm.UUID_Relacionado = new List<InvoicePDF.CfdiRelacionados>();

                            foreach (var item in comprobante.CfdiRelacionados.CfdiRelacionado)
                            {
                                var dataRel = _RepositorySAT_TypeRelation.GetSingle(a => a.Code == comprobante.CfdiRelacionados.TipoRelacion.Trim());
                                if (dataRel != null)

                                    vm.UUID_Relacionado.Add(new InvoicePDF.CfdiRelacionados() { TipoRelacion = (dataRel != null ? dataRel.Name : ""), CodeRelation = comprobante.CfdiRelacionados.TipoRelacion, UUIDRelacionado = item.UUID });
                            }
                        }
                    }

                    ViewBag.Total = Total;
                    ViewBag.SubTotal = SubTotal;
                    ViewBag.Impuestos = Impuestos;

                    fullPath = Server.MapPath(PathTemp);
                    comprobante.PathTempQR = fullPath;


                    if (!data.Customer.ReportES_IN)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                    } 


                    ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                    Image img = Base64ToImage(comprobante.QR);
                    img.Save(fullPath);
                    ViewBag.IMG = fullPath;  

                }
                catch
                {
                    return Json(false);
                }

                string patXMLAttschent = Server.MapPath(Patxml);

                List<Attachment> lst = new List<Attachment>();

                PDFResult builder;

                builder = new PDFResult(this, "GetPdfInvoice", vm);
                 
                lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                lst.Add(new Attachment(patXMLAttschent, System.Net.Mime.MediaTypeNames.Application.Octet
                )); 

                var response = _NotificationServices.SendInvoice(InvoiceId, lst);
                System.IO.File.Delete(fullPath);
                if (response)
                {
                    dataManual.Email = response;
                    _CFDI_ManualRepository.Edit(dataManual);
                    _unitOfWork.Commit();
                }
                return Json(response);

            }
            catch
            {
                return Json(false);
            }
        }
         
        public ActionResult SendMailCP(int InvoiceId)
        {
            try
            { 
                string Patxml = "";
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();
                Comprobante comprobante = new Comprobante();
                string fullPath = "";
                CFDI_Invoice data = new CFDI_Invoice();
                CFDI_Manual dataManual = new CFDI_Manual();

                try
                {
                    data = _CFDI_InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();
                    dataManual = _CFDI_ManualRepository.FindBy(a => a.CFDI_InvoiceId_FK == InvoiceId && a.IsCancellation == false).FirstOrDefault();

                    if (data == null)
                        return Json(false);

                    vm = new InvoicePDF(data)
                    {
                        Folio = data.Folio.ToString()
                    };

                    if (data.BankTransaction.Count > 0)
                    {
                        vm.InvoiceVM = new List<InvoiceVM>();
                        foreach (var i in data.BankTransaction.FirstOrDefault().TransactionInvoice.Select(s => s.Invoice))
                        {
                            InvoiceVM inv = new InvoiceVM(i, data.BankTransaction.FirstOrDefault().Bank.Company.CompanyStartFolio.PrefixInvoice, 0);
                            inv.Total = data.BankTransaction.FirstOrDefault().TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Amount;
                            vm.InvoiceVM.Add(inv);
                        }
                        vm._InvoicePayVM = new InvoicePayVM();
                        vm._InvoicePayVM.Bank_RFC = data.BankTransaction.FirstOrDefault().Bank.Bank_RFC;
                        vm._InvoicePayVM.ExchangeRate = data.BankTransaction.FirstOrDefault().TransactionInvoice.First().ExchangeRate;
                        vm._InvoicePayVM.Total = data.BankTransaction.FirstOrDefault().Deposit;
                        vm._InvoicePayVM.DateBank = data.BankTransaction.FirstOrDefault().Date_Bank.Value.ToShortDateString();
                    }

                    Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    string PathTemp = Patxml;

                    Patxml += "/" + data.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                    PathTemp += "/" + data.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + ".png";

                    comprobante = timbre.XMlToClassSAT(Patxml);

                    ViewBag.DataXML = comprobante;

                    vm.CertificationDate = comprobante.Fecha;
                    vm.Comprobante = comprobante;
                    vm.IssuerCertificate = comprobante.NoCertificado;
                    vm.SATcertificate = comprobante.Certificado;
                    vm.Currency = data.Currency.Code;

                    decimal Total = 0, SubTotal = 0, Impuestos = 0;


                    vm.Folio = data.Folio.ToString();
                    if (comprobante != null)
                    {
                        Total += comprobante.Conceptos.Sum(a => a.Importe);
                        SubTotal = Total;

                        vm.Folio = comprobante.Folio;
                        if (comprobante.Impuestos != null)
                            Impuestos += comprobante.Impuestos.TotalImpuestosTrasladados;

                        Total += Impuestos;
                        if (comprobante.CfdiRelacionados != null)
                        {
                            if (vm.UUID_Relacionado == null)
                                vm.UUID_Relacionado = new List<InvoicePDF.CfdiRelacionados>();

                            foreach (var item in comprobante.CfdiRelacionados.CfdiRelacionado)
                            {
                                var dataRel = _RepositorySAT_TypeRelation.GetSingle(a => a.Code == comprobante.CfdiRelacionados.TipoRelacion.Trim());
                                if (dataRel != null)

                                    vm.UUID_Relacionado.Add(new InvoicePDF.CfdiRelacionados() { TipoRelacion = (dataRel != null ? dataRel.Name : ""), CodeRelation = comprobante.CfdiRelacionados.TipoRelacion, UUIDRelacionado = item.UUID });
                            }
                        }
                    }

                    ViewBag.Total = Total;
                    ViewBag.SubTotal = SubTotal;
                    ViewBag.Impuestos = Impuestos;

                    fullPath = Server.MapPath(PathTemp);
                    comprobante.PathTempQR = fullPath;

                    if (Impuestos == 0)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(Total, false, "", data.Currency.Code);
                    }


                    ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                    Image img = Base64ToImage(comprobante.QR);
                    img.Save(fullPath);
                    ViewBag.IMG = fullPath;
                     

                }
                catch
                {
                    return Json(false);
                }

                string patXMLAttschent = Server.MapPath(Patxml);

                List<Attachment> lst = new List<Attachment>();

                PDFResult builder;

                builder = new PDFResult(this, "PdfComplement", vm);


                lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                lst.Add(new Attachment(patXMLAttschent, System.Net.Mime.MediaTypeNames.Application.Octet
                ));

                var response = _NotificationServices.SendInvoice(InvoiceId, lst);
                System.IO.File.Delete(fullPath);
                if (response)
                {
                    dataManual.Email = response;
                    _CFDI_ManualRepository.Edit(dataManual);
                    _unitOfWork.Commit();
                }
                return Json(response);

            }
            catch (Exception e)
            {
                return Json(false);
            }
        }
        public Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            return Image.FromStream(ms, true);

        }


        public bool T_SendMailInvoice(int InvoiceId)
        {
            try
            {
                string Patxml = "";
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();
                Comprobante comprobante = new Comprobante();
                string fullPath = "";
                CFDI_Invoice data = new CFDI_Invoice();
                CFDI_Manual dataManual = new CFDI_Manual();

                try
                {
                    data = _CFDI_InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();
                    dataManual = _CFDI_ManualRepository.FindBy(a => a.CFDI_InvoiceId_FK == InvoiceId && a.IsCancellation == false).FirstOrDefault();

                    if (data == null)
                        return false;

                    vm = new InvoicePDF(data)
                    {
                        Folio = data.Folio.ToString()
                    };
                    Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    string PathTemp = Patxml;


                    Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                    PathTemp += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + ".png";

                    comprobante = timbre.XMlToClassSAT(Patxml);

                    ViewBag.DataXML = comprobante;

                    vm.CertificationDate = comprobante.Fecha;

                    vm.IssuerCertificate = comprobante.NoCertificado;
                    vm.SATcertificate = comprobante.Certificado;
                    ViewBag.IVA = data.IVA;

                    decimal Total = 0, SubTotal = 0, Impuestos = 0;

                    vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);
                    if (comprobante != null)
                    {
                        Total += comprobante.Conceptos.Sum(a => a.Importe);
                        SubTotal = Total;

                        vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), comprobante.Folio);
                        if (comprobante.Impuestos != null)
                            Impuestos += comprobante.Impuestos.TotalImpuestosTrasladados;

                        Total += Impuestos;

                        if (comprobante.CfdiRelacionados != null)
                        {
                            if (vm.UUID_Relacionado == null)
                                vm.UUID_Relacionado = new List<InvoicePDF.CfdiRelacionados>();

                            foreach (var item in comprobante.CfdiRelacionados.CfdiRelacionado)
                            {
                                var dataRel = _RepositorySAT_TypeRelation.GetSingle(a => a.Code == comprobante.CfdiRelacionados.TipoRelacion.Trim());
                                if (dataRel != null)

                                    vm.UUID_Relacionado.Add(new InvoicePDF.CfdiRelacionados() { TipoRelacion = (dataRel != null ? dataRel.Name : ""), CodeRelation = comprobante.CfdiRelacionados.TipoRelacion, UUIDRelacionado = item.UUID });
                            }
                        }
                    }

                    ViewBag.Total = Total;
                    ViewBag.SubTotal = SubTotal;
                    ViewBag.Impuestos = Impuestos;

                    fullPath = Server.MapPath(PathTemp);
                    comprobante.PathTempQR = fullPath;


                    if (!data.Customer.ReportES_IN)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                    }


                    ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                    Image img = Base64ToImage(comprobante.QR);
                    img.Save(fullPath);
                    ViewBag.IMG = fullPath;

                }
                catch
                {
                    return false;
                }

                string patXMLAttschent = Server.MapPath(Patxml);

                List<Attachment> lst = new List<Attachment>();

                PDFResult builder;

                builder = new PDFResult(this, "GetPdfInvoice", vm);

                lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                lst.Add(new Attachment(patXMLAttschent, System.Net.Mime.MediaTypeNames.Application.Octet
                ));

                var response = _NotificationServices.SendInvoice(InvoiceId, lst);
                if (response)
                {
                    dataManual.Email = response;
                    _CFDI_ManualRepository.Edit(dataManual);
                }
                System.IO.File.Delete(fullPath);
               
                return response;

            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool T_SendMailCP(int InvoiceId)
        {
            try
            {
                string Patxml = "";
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();
                Comprobante comprobante = new Comprobante();
                string fullPath = "";
                CFDI_Invoice data = new CFDI_Invoice();
                CFDI_Manual dataManual = new CFDI_Manual();

                try
                {
                    data = _CFDI_InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();
                    dataManual = _CFDI_ManualRepository.FindBy(a => a.CFDI_InvoiceId_FK == InvoiceId && a.IsCancellation == false).FirstOrDefault();

                    if (data == null)
                        return false;

                    vm = new InvoicePDF(data)
                    {
                        Folio = data.Folio.ToString()
                    };

                    if (data.BankTransaction.Count > 0)
                    {
                        vm.InvoiceVM = new List<InvoiceVM>();
                        foreach (var i in data.BankTransaction.FirstOrDefault().TransactionInvoice.Select(s => s.Invoice))
                        {
                            InvoiceVM inv = new InvoiceVM(i, data.BankTransaction.FirstOrDefault().Bank.Company.CompanyStartFolio.PrefixInvoice, 0);
                            inv.Total = data.BankTransaction.FirstOrDefault().TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Amount;
                            vm.InvoiceVM.Add(inv);
                        }
                        vm._InvoicePayVM = new InvoicePayVM();
                        vm._InvoicePayVM.Bank_RFC = data.BankTransaction.FirstOrDefault().Bank.Bank_RFC;
                        vm._InvoicePayVM.ExchangeRate = data.BankTransaction.FirstOrDefault().TransactionInvoice.First().ExchangeRate;
                        vm._InvoicePayVM.Total = data.BankTransaction.FirstOrDefault().Deposit;
                        vm._InvoicePayVM.DateBank = data.BankTransaction.FirstOrDefault().Date_Bank.Value.ToShortDateString();
                    }

                    Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    string PathTemp = Patxml;

                    Patxml += "/" + data.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                    PathTemp += "/" + data.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + ".png";

                    comprobante = timbre.XMlToClassSAT(Patxml);

                    ViewBag.DataXML = comprobante;

                    vm.CertificationDate = comprobante.Fecha;
                    vm.Comprobante = comprobante;
                    vm.IssuerCertificate = comprobante.NoCertificado;
                    vm.SATcertificate = comprobante.Certificado;
                    vm.Currency = data.Currency.Code;

                    decimal Total = 0, SubTotal = 0, Impuestos = 0;


                    vm.Folio = data.Folio.ToString();
                    if (comprobante != null)
                    {
                        Total += comprobante.Conceptos.Sum(a => a.Importe);
                        SubTotal = Total;

                        vm.Folio = comprobante.Folio;
                        if (comprobante.Impuestos != null)
                            Impuestos += comprobante.Impuestos.TotalImpuestosTrasladados;

                        Total += Impuestos;
                        if (comprobante.CfdiRelacionados != null)
                        {
                            if (vm.UUID_Relacionado == null)
                                vm.UUID_Relacionado = new List<InvoicePDF.CfdiRelacionados>();

                            foreach (var item in comprobante.CfdiRelacionados.CfdiRelacionado)
                            {
                                var dataRel = _RepositorySAT_TypeRelation.GetSingle(a => a.Code == comprobante.CfdiRelacionados.TipoRelacion.Trim());
                                if (dataRel != null)

                                    vm.UUID_Relacionado.Add(new InvoicePDF.CfdiRelacionados() { TipoRelacion = (dataRel != null ? dataRel.Name : ""), CodeRelation = comprobante.CfdiRelacionados.TipoRelacion, UUIDRelacionado = item.UUID });
                            }
                        }
                    }

                    ViewBag.Total = Total;
                    ViewBag.SubTotal = SubTotal;
                    ViewBag.Impuestos = Impuestos;

                    fullPath = Server.MapPath(PathTemp);
                    comprobante.PathTempQR = fullPath;

                    if (Impuestos == 0)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                    }


                    ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                    Image img = Base64ToImage(comprobante.QR);
                    img.Save(fullPath);
                    ViewBag.IMG = fullPath;


                }
                catch
                {
                    return false;
                }

                string patXMLAttschent = Server.MapPath(Patxml);

                List<Attachment> lst = new List<Attachment>();

                PDFResult builder;

                builder = new PDFResult(this, "PdfComplement", vm);


                lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                lst.Add(new Attachment(patXMLAttschent, System.Net.Mime.MediaTypeNames.Application.Octet
                ));

                var response = _NotificationServices.SendInvoice(InvoiceId, lst);
                System.IO.File.Delete(fullPath);
                if (response)
                {
                    dataManual.Email = response;
                    _CFDI_ManualRepository.Edit(dataManual); 
                }
                return response;

            }
            catch (Exception e)
            {
                return false;
            }
        }

        #endregion
    }
}