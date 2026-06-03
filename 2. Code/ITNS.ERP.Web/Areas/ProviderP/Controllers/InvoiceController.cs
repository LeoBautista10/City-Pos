using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Serialization;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.IO;
using ITNS.ERP.Services.Notification; 
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ConsultaCFDI;

namespace ITNS.ERP.Web.Areas.ProviderP.Controllers
{
    public class InvoiceController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoiceFile> _PPInvoiceFileRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;

        #endregion

        #region Constructor 
        public InvoiceController(
            IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<PPInvoiceFile> PPInvoiceFileRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IComboBox IComboBox
            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _CompanyRepository = CompanyRepository;
            _ProviderRepository = ProviderRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _PPInvoiceFileRepository = PPInvoiceFileRepository;
            _UserRepository = UserRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _CurrencyRepository = CurrencyRepository;
            _IPolicyService = IPolicyService;
        }
        #endregion
         
        #region NewInvoice

        public ActionResult NewNormalInvoince()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
           
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewNormalInvoince(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true); 

            try
            {
                #region Validaciones del modelo
                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0)
                    ModelState.AddModelError("Amount", Resource.Required);
   
                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                    if (vm.pdf == null)
                    {
                        ModelState.AddModelError("pdf", Resource.Required);
                        ModelState.AddModelError("", "PDF: " + Resource.Required);
                    }
                }
                else
                {
                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }
                #endregion
                 
                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);

                    #region Creacion de registro
                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                            ds = (Comprobante33)serial.Deserialize(fileContent);

                            NewInvoice.AddInvoice(ds, CurrentUserId, true);
                            NewInvoice.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }
                            NewInvoice.Complement = vm.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }
                    #endregion

                    #region otros documentos
                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }
                    #endregion

                    #region Historico de Factura
                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);
                    #endregion

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    //Generamos Poliza.
                    _IPolicyService.CreatePolicy(Convert.ToInt32(AccountingPolicyProcessType.FacturaProveedor), NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice", "ProviderP");
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(vm);
        }

        #endregion

        #region CreditNote
         
        public ActionResult NewCreditNote()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewCreditNote(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            try
            {
                #region Validaciones del modelo
                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0)
                    ModelState.AddModelError("Amount", Resource.Required);

                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                    if (vm.pdf == null)
                    {
                        ModelState.AddModelError("pdf", Resource.Required);
                        ModelState.AddModelError("", "PDF: " + Resource.Required);
                    }
                }
                else
                {
                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }
                #endregion

                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);

                    #region Creacion de registro
                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                            ds = (Comprobante33)serial.Deserialize(fileContent);

                            NewInvoice.AddInvoice(ds, CurrentUserId, true);
                            NewInvoice.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            } 
                            NewInvoice.CreditNote = true;
                            NewInvoice.Complement = false;
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = false;
                        NewInvoice.CreditNote = true;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }
                    #endregion

                    #region otros documentos
                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }
                    #endregion

                    #region Historico de Factura
                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);
                    #endregion

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    //Generamos Poliza.
                    _IPolicyService.CreatePolicy(224, NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice", "ProviderP");
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(vm);
        }
        #endregion

        #region NewRetencion

        public ActionResult NewInvoinceRet()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProviderRet(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInvoinceRet(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
            try
            {
                if (vm.Retention <= 0 || vm.Retention == null)
                    ModelState.AddModelError("Retention", Resource.Required);

                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0)
                    ModelState.AddModelError("Amount", Resource.Required);
                 
                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                    if (vm.pdf == null)
                    {
                        ModelState.AddModelError("pdf", Resource.Required);
                        ModelState.AddModelError("", "PDF: " + Resource.Required);
                    }
                }
                else
                {
                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }

                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                            ds = (Comprobante33)serial.Deserialize(fileContent);

                            NewInvoice.AddInvoice(ds, CurrentUserId, true);
                            NewInvoice.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }
                            NewInvoice.Complement = vm.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }


                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    _IPolicyService.CreatePolicy(Convert.ToInt32(AccountingPolicyProcessType.FacturaProveedor), NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice", "Provider");
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(vm);
        }

        #endregion

        #region NewInvoincePediment

        public ActionResult NewInvoincePediment()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInvoincePediment(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
            try
            {  
                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0)
                    ModelState.AddModelError("Amount", Resource.Required);

                if (vm.Tax)
                {
                    if (vm.Amount != (vm.IVA + vm.Tax_Amount))
                    {
                        ModelState.AddModelError("IVA", Resource.ErrorIVA);
                        ModelState.AddModelError("Tax_Amount", Resource.ErrorIVA);
                    }
                }

                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                }
                else
                {
                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }

                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                            ds = (Comprobante33)serial.Deserialize(fileContent);

                            NewInvoice.AddInvoice(ds, CurrentUserId, true);
                            NewInvoice.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }
                            NewInvoice.Complement = vm.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }


                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    int Account = 220;

                    if (vm.Impo)
                        Account = 220;
                    else
                        Account = 223;

                    _IPolicyService.CreatePolicy(Account, NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice", "Provider");
                }

            }
            catch
            { }

            return View(vm);
        }

        #endregion
         
        #region NewInvoinceHonorario

        public ActionResult NewInvoinceHonorario()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInvoinceHonorario(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
            try
            {
                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0)
                    ModelState.AddModelError("Amount", Resource.Required);

                if (vm.Tax)
                {
                    if (vm.Amount != (vm.IVA + vm.Tax_Amount))
                    {
                        ModelState.AddModelError("IVA", Resource.ErrorIVA);
                        ModelState.AddModelError("Tax_Amount", Resource.ErrorIVA);
                    }
                }

                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                }
                else
                {
                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }

                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                            ds = (Comprobante33)serial.Deserialize(fileContent);

                            NewInvoice.AddInvoice(ds, CurrentUserId, true);
                            NewInvoice.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }
                            NewInvoice.Complement = vm.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }


                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    int Account = 0;

                    if (vm.Impo)
                        Account = 221;
                    else
                        Account = 222;

                    _IPolicyService.CreatePolicy(Account, NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice", "Provider");
                }

            }
            catch
            { }

            return View(vm);
        }

        #endregion

        #region Manejo de archivos  

        public ActionResult ValidCFDI()
        {
            List<string> result = new List<string>();

            try
            {
                decimal Total = Convert.ToDecimal(Request.Form["Amount"]);
                int Currency = Convert.ToInt32(Request.Form["Currency"]);
                int Provider = Convert.ToInt32(Request.Form["Provider"]);
                decimal Amount = Total + 1;
                Comprobante33 ds = new Comprobante33();

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);

                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                    ds = (Comprobante33)serial.Deserialize(fileContent);
                    Provider prov = _ProviderRepository.GetSingle(s => s.Id == Provider);
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == Currency);

                    if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds.Receptor.Rfc && a.Id == CurrentCompanyId))
                    {
                        result.Add("La factura no corresponde a la compañia seleccionada.");
                    }
                    if (!_ProviderRepository.GetAll().Any(a => a.RFC == prov.RFC && a.RFC == ds.Emisor.Rfc))
                    {
                        result.Add("La factura no coincide con el proveedor.");
                    }

                    if (ds.Complemento.Count() == 1)
                        if (ds.Complemento[0].UUID != "" && ds.Complemento[0].UUID != null)
                        {
                            string UUID = ds.Complemento[0].UUID;
                            if (_PPInvoiceRepository.GetAll().Any(a => a.ProviderRFC == ds.Emisor.Rfc && a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9))
                            {
                                result.Add("La factura ya existe en el sistema.");
                            }
                        }

                    decimal total = Convert.ToDecimal(ds.Total);
                    if (total > Amount)
                    {
                        result.Add("EL monto capturado y la factura no coinciden");
                    }
                    if (ds.Moneda != Curr.Code)
                    {
                        result.Add("La moneda seleccionada y la factura no coinciden");
                    }
                    if (CurrentConsultaCFDIService)
                    {
                        ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                        String Sello = ds.Sello.Substring((ds.Sello.Length - 8), 8);
                        string querySend = "?re=" + ds.Emisor.Rfc + "&rr=" + ds.Receptor.Rfc + "&tt=" + ds.Total + "&id=" + ds.Complemento.FirstOrDefault().UUID + "&fe=" + Sello;
                        Acuse ac = CFDI.Consulta(querySend);

                        if (ac.Estado != "Vigente")
                        {
                            result.Add("La factura no cumple los requerimientos del SAT.");
                        }
                    }

                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
            catch
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
        }
        #endregion
    }
}