using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers; 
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
using ITNS.ERP.Web.ConsultaCFDI;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.ViewModels.Finance; 
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels.Sync;
using System.Transactions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Web.ViewModels.Bank; 
using System.Data.Entity; 

namespace ITNS.ERP.Web.Areas.ProviderP.Controllers
{
    public class AdvanceController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoiceFile> _PPInvoiceFileRepository;
        private readonly IEntityBaseRepository<PPInvoiceOC> _PPInvoiceOCRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<Model.BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService; 

        #endregion

        #region Constructor 
        public AdvanceController(
            IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<PPInvoiceFile> PPInvoiceFileRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<Model.BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<Model.Account> AccountRepository
            , IComboBox IComboBox
            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork
            , IEntityBaseRepository<PPInvoiceOC> PPInvoiceOCRepository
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
            _PPInvoiceOCRepository = PPInvoiceOCRepository;
            _ParameterRepository = ParameterRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _BankRepository = BankRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _AccountRepository = AccountRepository;
        }
        #endregion
         
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime EndDate = DateTime.Now.AddMonths(1).AddDays(-1);
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true); 
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.StatusAdvance = _IComboBox.GetStatusPPInvoiceAdvance();
            ViewBag.TypeInvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
               w.Value != Const_TypeInvoceProvider.Anticipo + ""
               && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
               && w.Value != Const_TypeInvoceProvider.producto + ""
               && w.Value != 27 + "");

            try
            {
                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                                          && (w.Advance == true ) 
                                           && (w.InvoiceDate >= StartDate && w.InvoiceDate <= EndDate)))
                {
                    var pp = new PPInvoiceVM(item, prefixPO, CurrentPortalPURL, false);
                    if (pp.FromPortalP)
                        pp.Policy = _SyncPOLRepository.GetAll().Any(s => s.ReferenceId == pp.ID && (s.Sys_PolicyProcessTypeId_FK == 220
                        || s.Sys_PolicyProcessTypeId_FK == 221
                        || s.Sys_PolicyProcessTypeId_FK == 222
                        || s.Sys_PolicyProcessTypeId_FK == 223));
                    Result.Add(pp);
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Advance;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception e)
            { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Status, int? Currency, int? Provider, int? Invoiced, int? Policy, int? PurchaseOrder, int? StatusAdv, int? TypeInvoice,int? PurchaseOrderId)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice"; 
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.StatusAdvance = _IComboBox.GetStatusPPInvoiceAdvance();
            ViewBag.TypeInvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
               w.Value != Const_TypeInvoceProvider.Anticipo + ""
               && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
               && w.Value != Const_TypeInvoceProvider.producto + ""
               && w.Value != 27 + "");

            try
            {
                List<SelectListItem> Prov = new List<SelectListItem>();

                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                               && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd) 
                               && (w.Cat_CurrencyId_FK == Currency || Currency == null)
                               && (w.Cat_ProviderId_FK == Provider || Provider == null)
                               && (w.PP_InvoiceStatusID_FK == Status || Status == null)
                               && (w.PP_AdvanceStatusID_FK == StatusAdv || StatusAdv == null) 
                               && (w.Advance == true )
                               && (w.Cat_TypeInvoiceId_FK == TypeInvoice || TypeInvoice == null)
                               && (PurchaseOrderId == null || w.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == PurchaseOrderId))
                               ))
                {
                    var ppInv = new PPInvoiceVM(item, prefixPO, CurrentPortalPURL, false)
                    {
                        Policy = _SyncPOLRepository.GetAll().Any(s => s.Concept.Contains(item.InvoiceFolio) && s.Sys_PolicyProcessTypeId_FK == 251)
                    };
                    Result.Add(ppInv);
                }

                if (Invoiced == 1)
                    Result = Result.Where(w => w.Third_PartiesList.Count() == 0).ToList();
                if (Invoiced == 2)
                    Result = Result.Where(w => w.Third_PartiesList.Count() != 0).ToList();

                if (Policy == 1)
                    Result = Result.Where(w => w.Policy == false && w.StatusID != 9 && w.StatusID != 13).ToList();
                if (Policy == 2)
                    Result = Result.Where(w => w.Policy == true).ToList();

                if (PurchaseOrder == 1)
                    Result = Result.Where(w => w.POId.Count == 0 && w.StatusID != 9 && w.StatusID != 13).ToList();
                if (PurchaseOrder == 2)
                    Result = Result.Where(w => w.POId.Count >= 1).ToList();

            }
            catch (Exception E)
            { }

            return View(Result);
        }

        #region Formulario 
        public ActionResult NewAdvance()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.ActionMenuOperation = "Write";
            Result.Advance = true;
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewAdvance(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.ActionMenuOperation = "Write";

            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth; 
            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);

            try
            { 
                vm.Third_Parties = false;

                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0 && vm.xml == null)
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

                    if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                    {
                        if (_PPInvoiceRepository.GetAll().Any(a => a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("FolioInvoice", Resource.Required);
                    }

                    if (Period == 0)
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(vm.InvoiceDateTime) < StartDate)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                    }
                    else
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (Convert.ToDateTime(vm.InvoiceDateTime) < StartDate)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                    }
                }

                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    NewInvoice.UsedPediment = false;
                    NewInvoice.PP_AdvanceStatusID_FK = 100;
                    if (vm.poId.Count > 0)
                    {
                        foreach (var po in vm.poId)
                        {
                            if (po != 0)
                            {
                                PPInvoiceOC POID = new PPInvoiceOC();
                                POID.PO_PurchaseOrderId_FK = po;
                                NewInvoice.PPInvoiceOC.Add(POID);
                            }
                        }
                    }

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
                            NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                            NewInvoice.TotalProduct = vm.TotalProduct;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                            NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                            NewInvoice.Comment = vm.Comment;
                            NewInvoice.Advance = vm.Advance;
                            NewInvoice.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.Anticipo;
                            NewInvoice.Third_Parties = vm.Third_Parties; 

                            DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate).Date;
                            if (Curr.Id != 1)
                            {
                                if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                {
                                    NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                                }
                            } 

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

                            foreach (var concept in ds.Conceptos)
                            {
                                if (concept.Impuestos != null)
                                {
                                    if (concept.Impuestos.Traslados != null)
                                        if (concept.Impuestos.Traslados != null)
                                            foreach (var iva in concept.Impuestos.Traslados)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = true;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = false;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }

                                    if (concept.Impuestos.Retenciones != null)
                                        foreach (var iva in concept.Impuestos.Retenciones)
                                        {
                                            PPTaxs PPT = new PPTaxs();
                                            PPT.IVA = false;
                                            PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                            PPT.TaxCodeSAT = iva.Impuesto;
                                            PPT.Retention = true;
                                            PPT.Total = Convert.ToDecimal(iva.Importe);
                                            PPT.Created_Date = DateTime.Now;
                                            PPT.Created_User = 1;
                                            NewInvoice.PPTaxs.Add(PPT);
                                        }
                                }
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
                    else
                    {
                        NewInvoice.Comment = vm.Comment;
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
                        NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                        NewInvoice.TotalProduct = vm.TotalProduct;
                        NewInvoice.Advance = vm.Advance;
                        NewInvoice.Third_Parties = vm.Third_Parties; 

                        DateTime InvoDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                        {
                            NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                        }
                        else
                        {
                            NewInvoice.Rate = Curr.ExchangeRate;
                        }  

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
                        NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                        NewInvoice.Comment = vm.Comment;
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
                    NewInvoice.Advance = true;
                    if (vm.Advance == false)
                    { 
                        NewInvoice.Cat_TypeInvoiceId_FK = 30;
                    }
                    _PPInvoiceRepository.Add(NewInvoice); 
                    _unitOfWork.Commit();
                      
                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(vm);
        }
        #endregion

        #region detalle  
        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            AdvanceVM Result = new AdvanceVM();  
            ViewBag.ActionMenuOperation = "Detail";
            try
            {
                var DataInvoiceAdvance = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                if (DataInvoiceAdvance == null)
                    return RedirectToAction("Index");

                Result = new AdvanceVM(DataInvoiceAdvance, true,CurrentPortalPURL);
            }
            catch { }

            return View(Result);
        }
        #endregion

        #region Devolution
        public ActionResult Devolution(int Id, bool Warranty)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPFilterVM Result = new CXPFilterVM();
            ViewBag.ActionMenuOperation = "Detail";
            int CurrencyId = 1;
            try
            {
                var advance = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                 
                Result.BKT.DateBank = DateTime.Now;
                Result.BKT.Deposit = Warranty==true? advance.Warranty: (advance.Amount-advance.PPInvoiceAdv_ADV.Sum(s=> s.Amount*s.ExchangeRate));
                Result.BKT.ExchangeRate = advance.Currency.ExchangeRate;
                Result.Id = Id;
                Result.Warranty = Warranty;
                Result.BKT.TypeTransactionId = 3;
                CurrencyId = advance.Cat_CurrencyId_FK;

                if (Warranty == true )
                {
                    if (advance.PPInvoiceOC.Any(w => w.PurchaseOrder.PPInvoiceOC.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 30)))
                    {
                        var po = advance.PPInvoiceOC.SelectMany(w => w.PurchaseOrder.PPInvoiceOC).ToList();
                        PPInvoice PPWarranty = po.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 30).FirstOrDefault().PPInvoice;

                        CurrencyId = PPWarranty.Cat_CurrencyId_FK;
                        Result.BKT.Deposit = PPWarranty.Amount;
                        Result.BKT.ExchangeRate = PPWarranty.Currency.ExchangeRate;
                    }
                }
            }
            catch { }

            ViewBag.Bank = _BankRepository.FindBy(f => f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Devolution(CXPFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPFilterVM Result = new CXPFilterVM();
            ViewBag.ActionMenuOperation = "Detail";
            int CurrencyId = 1;
            try
            {
                Model.Bank BK = _BankRepository.GetSingle(s => s.Id == vm.BKT.BankId, s => s.Account);
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                if (Period == 0)
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(vm.BKT.DateBank) < StartDate)
                        ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.BKT.DateBank) < StartDate)
                        ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                }
                if (BK.Currency.ExchangeRate != 1)
                {
                    if (vm.BKT.ExchangeRate < 1)
                    {
                        ModelState.AddModelError("BKT.ExchangeRate", Resource.Required);
                    }

                }
                int id = 0;

                using (TransactionScope scope = new TransactionScope())
                {
                    if (ModelState.IsValid)
                    {
                        BankTransaction NewBT = new BankTransaction();
                        NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        BK.Balance = BK.Balance + vm.BKT.Deposit.Value;

                        NewBT.UpdateBankTransaction(vm.BKT, CurrentUserId, true);
                        NewBT.Cat_TypeTransactionId_FK = 3;
                        NewBT.Cat_AccountId_FK = null;
                        NewBT.ExchangeRate = BK.Currency.ExchangeRate == 1 ? 1 : vm.BKT.ExchangeRate;
                        NewBT.Balance = BK.Balance;
                        BK.BankTransaction.Add(NewBT);
                        _BankRepository.Edit(BK);
                        _unitOfWork.Commit();

                        var inv = _PPInvoiceRepository.GetSingle(s => s.Id == vm.Id);
                        PPTransactionDevolution Tinv = new PPTransactionDevolution();
                        Tinv.Bk_BankTransactionId_FK = NewBT.Id;
                        Tinv.PP_InvoiceId_FK = inv.Id;
                        Tinv.Amount = vm.BKT.Deposit.Value > inv.ToPay ? inv.ToPay : vm.BKT.Deposit.Value;
                        Tinv.ExchangeRate = BK.Currency.ExchangeRate == 1 ? 1 : vm.BKT.ExchangeRate;
                        Tinv.Advance = vm.Warranty == true ? false : true;

                        inv.PPTransactionDevolution.Add(Tinv);
                        inv.Modified_Date = DateTime.Now;
                        inv.Modified_User = CurrentUserId;

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.PP_InvoiceStatusID_FK = inv.PP_InvoiceStatusID_FK;
                        Newlog.Comments = Resource.BK_assigned + " : " + string.Format("{0}{1}", inv.Company.CompanyStartFolio.PrefixBankTran, NewBT.Folio);
                        inv.PPInvoiceHistorical.Add(Newlog);

                        if (vm.Warranty == true)
                        {
                            if (inv.PPInvoiceOC.Any(w => w.PurchaseOrder.PPInvoiceOC.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 30)))
                            {
                                var po = inv.PPInvoiceOC.SelectMany(w => w.PurchaseOrder.PPInvoiceOC).ToList();
                                PPInvoice PPWarranty = po.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 30).FirstOrDefault().PPInvoice;
                                PPWarranty.PP_AdvanceStatusID_FK = 105;
                                _PPInvoiceRepository.Edit(PPWarranty);
                            }
                        }

                        _PPInvoiceRepository.Edit(inv);
                        _unitOfWork.Commit();
                        id = NewBT.Id;
                        scope.Complete();
                    }
                }
                if(id!=0)
                    if(vm.Warranty)
                        _IPolicyService.CreatePolicy(234, id, CurrentCompanyId);
                    else
                        _IPolicyService.CreatePolicy(233, id, CurrentCompanyId);

                return RedirectToAction("Detail", new { Id = vm.Id });

            }
            catch { }

            ViewBag.Bank = _BankRepository.FindBy(f =>  f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();
            return View(Result);
        }
        #endregion

        #region Reportes
        public ActionResult ReportAdvance()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            List<AdvanceVM> Result = new List<AdvanceVM>();
            ViewBag.Provider = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetStatusPPInvoiceAdvance();
            ViewBag.TypeInvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
               w.Value != Const_TypeInvoceProvider.Anticipo + ""
               && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
               && w.Value != Const_TypeInvoceProvider.producto + ""
               && w.Value != 27 + "");
            try
            {
                DateTime StartDate = new DateTime(DateTime.Now.Year, 1, 1).AddMonths(-3);
                DateTime EndDate = DateTime.Now.AddMonths(1).AddDays(-1);
                string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);

                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                                       && (w.Advance == true) 
                                       && w.PP_AdvanceStatusID_FK != 103
                                       && (w.PP_InvoiceStatusID_FK != 9)
                                       && (w.InvoiceDate >= StartDate && w.InvoiceDate <= EndDate)))
                {
                    Result.Add(new AdvanceVM(item, true, CurrentPortalPURL));
                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportAdvance(DateTime DateStart, DateTime DateEnd, int? Provider, int? Invoiced, int? Policy, int? PurchaseOrder, int? PurchaseOrderId, int? Status,int? TypeInvoice)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            List<AdvanceVM> Result = new List<AdvanceVM>();
            ViewBag.Provider = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Status = _IComboBox.GetStatusPPInvoiceAdvance();
            ViewBag.TypeInvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
               w.Value != Const_TypeInvoceProvider.Anticipo + ""
               && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
               && w.Value != Const_TypeInvoceProvider.producto + ""
               && w.Value != 27 + "");
            try
            { 
                string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
                var invoice = _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                                     && (w.Advance == true) 
                                     && (w.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == PurchaseOrderId) || PurchaseOrderId == null)
                                     && (w.Cat_ProviderId_FK == Provider || Provider == null)
                                     && (w.PP_InvoiceStatusID_FK !=9)
                                     && (w.PP_AdvanceStatusID_FK == Status || Status == null)
                                     && (w.Cat_TypeInvoiceId_FK == TypeInvoice || TypeInvoice == null)
                                     && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)).ToList();
                foreach (var item in invoice)
                {
                    Result.Add(new AdvanceVM(item, true, CurrentPortalPURL));
                }

                if (Invoiced == 1)
                    Result = Result.Where(w => w.Third_Parties.Count() == 0 ).ToList();
                if (Invoiced == 2)
                    Result = Result.Where(w => w.Third_Parties.Count() != 0 ).ToList();
                 
                if (Policy == 1)
                    Result = Result.Where(w => w.PolicyFolio == "").ToList();
                if (Policy == 2)
                    Result = Result.Where(w => w.PolicyFolio != "").ToList();

                if (PurchaseOrder == 1)
                    Result = Result.Where(w => w.POFolio == "" || w.POFolio == null).ToList();
                if (PurchaseOrder == 2)
                    Result = Result.Where(w => w.POFolio != "" && w.POFolio!=null).ToList();
            }
            catch (Exception e)
            { }

            return View(Result);
        }
        #endregion

        #region AplicarFactura
        public ActionResult ApliAdvance(int PPInvoiceAdvanceId, int PPInvoiceId)
        {
            try
            {
                PPInvoiceAdv Tinv = new PPInvoiceAdv();
                PPInvoice Advance = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceAdvanceId, i=> i.PPInvoiceAdv_ADV);
                PPInvoice Third = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
                decimal Balance = Advance.AmountMXN - Advance.PPInvoiceAdv_ADV.Sum(s => s.Amount);
              
                if (Advance.Cat_CurrencyId_FK == Third.Cat_CurrencyId_FK)
                {
                    Tinv.PP_Invoice_ADV_Id_FK = PPInvoiceAdvanceId;
                    Tinv.PP_Invoice_THI_Id_FK = PPInvoiceId;
                    Tinv.Amount = Balance > Third.ToPay ? Third.ToPay : Balance;
                    Tinv.ExchangeRate = Third.Rate;

                    Third.ToPay = Third.ToPay - Tinv.Amount;
                }
                else if (Advance.Cat_CurrencyId_FK ==2)
                {
                    Balance = Balance * Advance.Rate;
                    Tinv.PP_Invoice_ADV_Id_FK = PPInvoiceAdvanceId;
                    Tinv.PP_Invoice_THI_Id_FK = PPInvoiceId;
                    Tinv.Amount = Balance > Third.ToPay ? Third.ToPay : Balance;
                    Tinv.ExchangeRate = Third.Rate; 
                    Third.ToPay = Third.ToPay - Tinv.Amount;
                }
                else if (Third.Cat_CurrencyId_FK == 2)
                {
                    Balance = Balance / Third.Rate;
                    Tinv.PP_Invoice_ADV_Id_FK = PPInvoiceAdvanceId;
                    Tinv.PP_Invoice_THI_Id_FK = PPInvoiceId;
                    Tinv.Amount = Balance > Third.ToPay ? Third.ToPay : Balance;
                    Tinv.ExchangeRate = Third.Rate;
                    Third.ToPay = Third.ToPay - Tinv.Amount;
                }


                if (Third.ToPay < 0)
                    Third.ToPay = 0;

                Third.PP_InvoiceStatusID_FK = Third.ToPay == 0 ? 5 : 6; 
                Third.PrograminDate = DateTime.Now;
                Third.Modified_Date = DateTime.Now;
                Third.Modified_User = CurrentUserId;

                Tinv.Created_Date = DateTime.Now;
                Tinv.Created_User = CurrentUserId;

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.PP_InvoiceStatusID_FK = Third.PP_InvoiceStatusID_FK;
                Newlog.Comments = Resource.BK_assigned + " : " + string.Format("{0}{1}", Third.Company.CompanyStartFolio.PrefixBankTran, Advance.InvoiceFolio);
                Third.PPInvoiceHistorical.Add(Newlog);
                Third.PPInvoiceAdv_THI.Add(Tinv);
                _PPInvoiceRepository.Edit(Third);

                _unitOfWork.Commit();

                return Content("1", "text/plain");
            }
            catch(Exception e)
            {
                return Content("0", "text/plain");
            }

        }
        #endregion

        #region ManualPlyce 
        public ActionResult ManualAdvancePolyce(int Id)
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            BankTransactionVM VM = new BankTransactionVM();
            VM.DateBank = DateTime.Now;
            VM.ExchangeRate = 1;
            Policy Policy = CreatePolicy230(Id);
            VM.PolicyVM = new PolicyVM(Policy);
            foreach (var p in VM.PolicyVM.PolicyItems)
            {
                VM.Concept = p.Concept;
                if(p.Account!="")
                p.AccountWithDescription = _IPolicyService._Helpers.GetAccount(p.Account).Description;
            }

            return View(VM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManualAdvancePolyce(BankTransactionVM vm)
        {
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ModelState.Clear();

            if (vm.Concept == "" || vm.Concept == null)
            {
                ModelState.AddModelError("Concept", Resource.Required);
            }

            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;


                if (Period == 0)
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                }

                if (ModelState.IsValid)
                {
                    int count = 1;
                    if (_SyncPOLRepository.GetAll().Any(w => w.Sys_PolicyProcessTypeId_FK == 251))
                        count = _SyncPOLRepository.GetAll().Where(w => w.Sys_PolicyProcessTypeId_FK == 251).Max(s => s.ReferenceId) + 1;

                    if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                    {
                        #region Póliza  

                        Policy Policy = new Policy();
                        Policy.Concept = vm.Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.RecordType = 251;
                        Policy.Sys_PolicyProcessTypeId_FK = 251;
                        Policy.OriginalDate = vm.DateBank;

                        List<PolicyItem> PolicyItems = new List<PolicyItem>();
                        foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                        {
                            PolicyItems.Add(new PolicyItem
                            {
                                Account = PolicyItemVM.Account,
                                Concept = PolicyItemVM.Concept,
                                MovementType = PolicyItemVM.MovementType,
                                Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2, 
                                DETREFERENCIA = PolicyItemVM.Reference
                            });
                        }
                        Policy.PolicyItems = PolicyItems;


                        int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, count);
                        if (newId != 0)
                        {
                            return RedirectToAction("Detail", "Accounting", new { id = newId , Area= "Sync" });
                        }
                        else
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                        }

                        #endregion
                    }
                    else
                    {
                        ModelState.AddModelError("", "El cargo y abono deben ser los mismos");
                    }


                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Action = "ManualAdvancePolyce";

            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);

            return View("ManualAdvancePolyce", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicy(BankTransactionVM vm, int? deleteItem)
        {
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ModelState.Clear();
            try
            {
                if (deleteItem != null)
                {
                    vm.PolicyVM.PolicyItems.RemoveAt(deleteItem.Value);
                }
                else
                {
                    if (vm.PolicyVM.Account != null)
                    {

                        var items = vm.PolicyVM.PolicyItems;
                        vm.PolicyVM.PolicyItems = null;
                        vm.PolicyVM.PolicyItems = items;

                        int c0 = Convert.ToInt32(vm.PolicyVM.Account);
                        Account Account = _AccountRepository.GetSingle(m => m.Id == c0);
                        string CuentaContable = string.Format("{0}{1}{2}{3}"
                        , Account.Position1
                        , Account.Position2
                        , Account.Position3
                        , Account.Position4
                        );

                        decimal ImporteCargo = Convert.ToDecimal(vm.PolicyVM.Ammount);
                        decimal ImporteAbono = Convert.ToDecimal(vm.PolicyVM.Ammount2);
                        int TipoMovimiento = ImporteCargo > ImporteAbono ? 1 : 2;


                        PolicyItemVM PolicyItem = new PolicyItemVM
                        {
                            Id = vm.PolicyVM.PolicyItems == null ? 1 : vm.PolicyVM.PolicyItems.Count() + 1,
                            Account = CuentaContable,
                            AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                            Ammount = TipoMovimiento == 1 ? ImporteCargo : ImporteAbono,
                            Ammount1 = ImporteCargo,
                            Ammount2 = ImporteAbono,
                            Concept = vm.PolicyVM.Concept2,
                            Reference = vm.PolicyVM.Reference,
                            MovementType = TipoMovimiento
                        };

                        if (vm.PolicyVM.PolicyItems == null)
                            vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                        vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                    }
                }

            }
            catch { }

            vm.PolicyVM.Ammount = 0;
            vm.PolicyVM.Ammount2 = 0;
            vm.PolicyVM.Concept2 = "";
            vm.PolicyVM.Account = "";


            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("ManualAdvancePolyce", vm);
        }
        #endregion

        #region Complement
        public ActionResult AddComplementAdvance() {

            List<string> result = new List<string>();
            try {

                int Id = Convert.ToInt32(Request.Form["Id"]);
                decimal Total = Convert.ToDecimal(Request.Form["Amount"]);
                decimal Amount = 0;
                string Comment = Request.Form["Comment"];
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    PPInvoice NewInvoice = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileStream = file.InputStream;
                    Amount = NewInvoice.Amount;
                    NewInvoice.PP_InvoiceStatusID_FK = 6;
                    NewInvoice.ToPay += Total;
                    NewInvoice.Amount += Total; 
                    NewInvoice.Modified_Date = DateTime.Now;
                    NewInvoice.Modified_User = CurrentUserId;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    NewInvoice.PPInvoiceFile.Add(NewFiles);

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    Newlog.Comments = "ANT_Complemento: " + string.Format("{0:c0} + {1:c0} ={2:c0} " + Resource.Comments+":{3}", Amount,Total,NewInvoice.Amount, Comment);
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);
                    _unitOfWork.Commit();
                }
                }
            catch
            { }
            string jsonData = JsonConvert.SerializeObject(new { Error = result });
            return Content(jsonData, "text/plain");
        }

        #endregion

        public ActionResult ChangeAdvanceStatus(int PPInvoiceId, bool Authorization, string Comment)
        {
            try
            {
                if (string.IsNullOrEmpty(Comment))
                    return Json(2);

                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);
                PIN.PP_AdvanceStatusID_FK = Authorization == true ? 102 : 104;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId;

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = Comment;
                Newlog.PP_InvoiceStatusID_FK = PIN.PP_AdvanceStatusID_FK.Value;
                PIN.PPInvoiceHistorical.Add(Newlog);
                 
                if (PIN.PP_AdvanceStatusID_FK == 102)
                {
                    if (PIN.PPInvoiceOC.Count() != 0)
                    {
                        int po = PIN.PPInvoiceOC.FirstOrDefault().PO_PurchaseOrderId_FK;
                        foreach (var i in _PPInvoiceRepository.GetAll().Where(w => 
                        w.PP_InvoiceStatusID_FK == 1
                        && w.Cat_ProviderId_FK == PIN.Cat_ProviderId_FK
                        && w.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == po)
                        ))
                        {
                            i.PP_InvoiceStatusID_FK = 2;

                            PPInvoiceHistorical Newlog2 = new PPInvoiceHistorical();
                            Newlog2.Created_Date = DateTime.Now;
                            Newlog2.Created_User = CurrentUserId;
                            Newlog2.Comments = Comment;
                            Newlog2.PP_InvoiceStatusID_FK = i.PP_InvoiceStatusID_FK;
                            i.PPInvoiceHistorical.Add(Newlog2);
                            _PPInvoiceRepository.Edit(i);
                        }
                    }
                }

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit();

                if (PIN.PP_AdvanceStatusID_FK == 104)
                {
                    var us = _UserRepository.GetSingle(s => s.Id == CurrentUserId);
                    _NotificationServices.AnticiposReject(PIN.Id, Comment, us.Email);
                }

                return Json(1);
            }
            catch { }
            return Json(0);
        }
        public ActionResult ChangeAdvanceCom(int PPInvoiceId, int StatusAdvID, string Comment)
        {
            try
            {
                if (string.IsNullOrEmpty(Comment))
                    return Json(2);

                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);
                PIN.PP_AdvanceStatusID_FK = StatusAdvID;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId;

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = Comment;
                Newlog.PP_InvoiceStatusID_FK = PIN.PP_AdvanceStatusID_FK.Value;
                PIN.PPInvoiceHistorical.Add(Newlog); 

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit(); 

                return Json(1);
            }
            catch { }
            return Json(0);
        }

        [HttpPost]
        public ActionResult GetPOData(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _PurchaseOrderRepository.GetAll().Where(w => (w.Folio + "").Contains(search)
                    && w.Sys_PurchaseStatusId_FK == 24
                    && (w.Received != true || w.Logistic.Count != 0)
                    ).ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixPurchaseOrder, s.Folio)
                            ,
                        Value = s.Id.ToString()
                    }).Take(30).ToList();

                result = Data;
            }
            catch (Exception e)
            {

            }
            return Json(result);
        }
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

                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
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

                    if (ds.Moneda != Curr.Code)
                    {
                        result.Add("La moneda seleccionada y la factura no coinciden");
                    }

                    if (Period == 0)
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(ds.Fecha) < StartDate)
                            result.Add(Resource.ErrorPeriod);
                    }
                    else
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (Convert.ToDateTime(ds.Fecha) < StartDate)
                            result.Add(Resource.ErrorPeriod);
                    }
                    if (CurrentConsultaCFDIService)
                    {
                        if (Convert.ToDateTime(ds.Fecha).Year == DateTime.Now.Year)
                        {
                            ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                            String Sello = ds.Sello.Substring((ds.Sello.Length - 8), 8);
                            string querySend = "?re=" + ds.Emisor.Rfc + "&rr=" + ds.Receptor.Rfc + "&tt=" + ds.Total + "&id=" + ds.Complemento.FirstOrDefault().UUID + "&fe=" + Sello;
                            Acuse ac = CFDI.Consulta(querySend);

                            if (ac.Estado != "Vigente")
                            {
                                result.Add("La factura no cumple los requerimientos del SAT." + ac.Estado);
                            }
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
        public Policy CreatePolicy230(int Id)
        { 
            int Sys_PolicyProcessTypeId_FK = 230;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            Policy Policy = new Policy();
            try
            {

                var NewBT = _PPInvoiceRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return Policy;

                decimal Ammount = NewBT.Amount;
                decimal Withdraw = NewBT.Amount;
                

                string Concept = "ANT: " + NewBT.InvoiceFolio.ToString() + " | " + NewBT.ProviderName;
                int Company = NewBT.Cat_CompanyId_FK;


                bool RetentionVal = false;
                bool IVA16 = false;
                bool IVA8 = false;
                decimal ValorOriginal = 0;

                List<PPInvoice> Thirt = new List<PPInvoice>();
                if (NewBT.PPInvoiceAdv_ADV.Count != 0)
                {
                    foreach (var TP in NewBT.PPInvoiceAdv_ADV.Select(s => s.PPInvoiceThird))
                    {
                        Thirt.Add(TP);
                    } 
                } 
                foreach (var fac in Thirt)
                {  
                    ValorOriginal += fac.Amount * fac.Rate;
                }

                if (Thirt.Any(a => a.Third_Parties==false && a.PP_InvoiceStatusID_FK == 5 && a.PPTaxs.Any(R => R.Retention && R.Tasa.ToString().Contains("4"))))
                    RetentionVal = true;

                if (Thirt.Any(a => a.Third_Parties == false && a.PP_InvoiceStatusID_FK == 5 && a.PPTaxs.Any(R => R.IVA && R.Tasa.ToString().Contains("16"))))
                    IVA16 = true;

                if (Thirt.Any(a => a.Third_Parties == false && a.PP_InvoiceStatusID_FK == 5 && a.PPTaxs.Any(R => R.IVA && R.Tasa.ToString().Contains("8"))))
                    IVA8 = true;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = Thirt.FirstOrDefault();
                Provider Prov = NewInvoice.Provider;
                
                #region seleccionamos la plantilla 
                PolicyTemplate PolicyTemplate = new PolicyTemplate();
                if (NewBT.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    if (IVA16)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "IV16";
                    }
                    if (IVA8)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "IV8";
                    }
                    if (RetentionVal)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "R";
                    }

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = DateTime.Now;
                    PolicyTemplate = _IPolicyService._Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = CurrentUserId;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _IPolicyService._Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _IPolicyService._Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _IPolicyService._Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                    if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                    {
                        ParentAccount = _IPolicyService._Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                        CustummerAccount = _IPolicyService._Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                    }
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _IPolicyService._Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewBT.Amount;
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Amount;
                     
                    int count = 0;
                    foreach (var I in Thirt)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.InvoiceFolio;
                        }
                        else
                        {
                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == CustummerAccount).FirstOrDefault();

                            PolicyItem NewItem = new PolicyItem();
                            NewItem.Ammount1 = Ejm.Ammount1;
                            NewItem.Ammount2 = Ejm.Ammount2;
                            NewItem.MovementType = Ejm.MovementType;
                            NewItem.Account = Ejm.Account;
                            NewItem.Concept = Ejm.Concept;
                            NewItem.Ammount = AmmountFac;
                            NewItem.DETREFERENCIA = I.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else if (NewBT.Cat_CurrencyId_FK == 3)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                     

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = DateTime.Now;
                    PolicyTemplate = _IPolicyService._Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = CurrentUserId;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _IPolicyService._Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _IPolicyService._Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _IPolicyService._Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                    if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                    {
                        ParentAccount = _IPolicyService._Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                        CustummerAccount = _IPolicyService._Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                    }
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _IPolicyService._Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewBT.Amount;
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Amount;

                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _IPolicyService._Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;
                      

                    int count = 0;
                    foreach (var I in Thirt)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.InvoiceFolio;
                        }
                        else
                        {
                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == CustummerAccount).FirstOrDefault();

                            PolicyItem NewItem = new PolicyItem();
                            NewItem.Ammount1 = Ejm.Ammount1;
                            NewItem.Ammount2 = Ejm.Ammount2;
                            NewItem.MovementType = Ejm.MovementType;
                            NewItem.Account = Ejm.Account;
                            NewItem.Concept = Ejm.Concept;
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1";


                  
                        if (RetentionVal)
                        {
                            PolicyTemplateCode = PolicyTemplateCode + "R";
                            if (IVA8)
                            {
                                PolicyTemplateCode = PolicyTemplateCode + "8";
                            }
                        }
                        else
                        {
                            if (IVA16)
                            {
                                PolicyTemplateCode = PolicyTemplateCode + "IV16";
                            }
                            else
                            if (IVA8)
                            {
                                PolicyTemplateCode = PolicyTemplateCode + "IV8";
                            }
                        } 

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = DateTime.Now;
                    PolicyTemplate = _IPolicyService._Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = CurrentUserId;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _IPolicyService._Helpers.GetPolicyItems(PolicyTemplate);
                    _IPolicyService._Helpers._PolicyDate = DateTime.Now;

                    string ParentAccount = _IPolicyService._Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _IPolicyService._Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                    string CustummerAccountANT = _IPolicyService._Helpers.GetAccountString(Prov.Cat_AccountANTId_FK.Value);

                    if (Policy.PolicyItems.Any(s => s.Account == ""))
                    Policy.PolicyItems.Single(s => s.Account == "").Account = CustummerAccountANT;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccountANT;

                    if (Policy.PolicyItems.Any(s => s.Account == ParentAccount))
                    {
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                        int count = 0;
                        foreach (var I in Thirt)
                        {
                            decimal AmmountFac = 0;
                            decimal FacNC = 0;
                            if (I.INV_PPInvoice.Count() != 0)
                            {
                                foreach (var NC in I.INV_PPInvoice)
                                {
                                    if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                    {
                                        FacNC += NC.CN_PPInvoice.Amount;
                                    }
                                }
                            }
                            AmmountFac = I.PPInvoiceAdv_THI.Sum(s => s.Amount);

                            if (count == 0)
                            {
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.InvoiceFolio;
                            }
                            else
                            {
                                PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == CustummerAccount).FirstOrDefault();

                                PolicyItem NewItem = new PolicyItem();
                                NewItem.Ammount1 = Ejm.Ammount1;
                                NewItem.Ammount2 = Ejm.Ammount2;
                                NewItem.MovementType = Ejm.MovementType;
                                NewItem.Account = Ejm.Account;
                                NewItem.Concept = Ejm.Concept;
                                NewItem.Ammount = AmmountFac;

                                NewItem.DETREFERENCIA = I.InvoiceFolio;
                                Policy.PolicyItems.Add(NewItem);
                            }
                            count++;
                        }
                    }

                }
                #endregion

                #region IVA 

                if (Thirt.Any(a => a.Third_Parties == false && a.PPTaxs.Count > 0))
                {
                    int count = 0;
                    foreach (var ppinc in Thirt.Where(a=> a.Third_Parties == false && a.PP_InvoiceStatusID_FK == 5))
                    {
                        decimal IVANC = 0;
                        if (ppinc.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in ppinc.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    if (NC.CN_PPInvoice.PPTaxs.Any(a => a.IVA))
                                        IVANC += NC.CN_PPInvoice.PPTaxs.Where(a => a.IVA).Sum(st => st.Total);
                                }
                            }
                        }
                        decimal IVa16 = ppinc.PPTaxs.Where(a => a.IVA).Sum(st => st.Total) - IVANC;
                        decimal InvoiceRate = ppinc.WinLostHistoryItem.Count == 0 ? ppinc.Rate : ppinc.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;

                        if (IVa16 != 0)
                        {
                            if (IVA16)
                            {
                                if (count == 0)
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;
                                    string PAGADO = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == PAGADO).Ammount = IVa16 * NewBT.Rate;
                                        Policy.PolicyItems.Single(s => s.Account == PAGADO).DETREFERENCIA = ppinc.InvoiceFolio;
                                    }
                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 17).Account;
                                    string ACREDITABLE = _IPolicyService._Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == ACREDITABLE).Ammount = IVa16 * InvoiceRate;
                                        Policy.PolicyItems.Single(s => s.Account == ACREDITABLE).DETREFERENCIA = ppinc.InvoiceFolio;
                                    }
                                }
                                else
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;
                                    string PAGADO = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == PAGADO).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.Rate;

                                        NewItem.DETREFERENCIA = ppinc.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }

                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 17).Account;
                                    string ACREDITABLE = _IPolicyService._Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == ACREDITABLE).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * InvoiceRate;

                                        NewItem.DETREFERENCIA = ppinc.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                }
                                count++;
                            }
                            if (IVA8)
                            {
                                if (count == 0)
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 43).Account;
                                    string PAGADO = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == PAGADO).Ammount = IVa16 * NewBT.Rate;
                                    }
                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 44).Account;
                                    string ACREDITABLE = _IPolicyService._Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == ACREDITABLE).Ammount = IVa16 * InvoiceRate;
                                    }
                                }
                                else
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 43).Account;
                                    string PAGADO = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == PAGADO).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.Rate;

                                        NewItem.DETREFERENCIA = ppinc.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }

                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault()
                                                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 44).Account;
                                    string ACREDITABLE = _IPolicyService._Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == ACREDITABLE).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * InvoiceRate;

                                        NewItem.DETREFERENCIA = ppinc.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                }
                                count++;
                            }
                        }
                    }
                }

                if (RetentionVal)
                {
                    int count = 0;
                    foreach (var ppinc in Thirt.Where(a => a.Third_Parties == false && a.PP_InvoiceStatusID_FK==5))
                    {
                        decimal InvoiceRate = ppinc.WinLostHistoryItem.Count == 0 ? ppinc.Rate : ppinc.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                        decimal RetentionNC = 0;
                        if (ppinc.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in ppinc.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    if (NC.CN_PPInvoice.PPTaxs.Any(a => a.Retention))
                                        RetentionNC += NC.CN_PPInvoice.PPTaxs.Where(a => a.Retention).Sum(st => st.Total);
                                }
                            }
                        }

                        if (ppinc.PPTaxs.Any(r => r.Retention))
                        {
                            decimal Retencion_Inv = ppinc.PPTaxs.Where(a => a.Retention).Sum(st => st.Total) - RetentionNC; ;
                            if (count == 0)
                            {
                                int ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 38).Cat_AccountId_FK;
                                string ReteAccount = _IPolicyService._Helpers.GetAccountString(ReteAccounId);
                                Policy.PolicyItems.Single(s => s.Account == ReteAccount).Ammount = Retencion_Inv * NewBT.Rate;
                                Policy.PolicyItems.Single(s => s.Account == ReteAccount).DETREFERENCIA = ppinc.InvoiceFolio;

                                int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 42).Cat_AccountId_FK;
                                string ReteAccountPago = _IPolicyService._Helpers.GetAccountString(ReteAccounPagoId);
                                Policy.PolicyItems.Single(s => s.Account == ReteAccountPago).Ammount = Retencion_Inv * InvoiceRate;
                                Policy.PolicyItems.Single(s => s.Account == ReteAccountPago).DETREFERENCIA = ppinc.InvoiceFolio;
                            }
                            else
                            {
                                int ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 38).Cat_AccountId_FK;
                                string ReteAccount = _IPolicyService._Helpers.GetAccountString(ReteAccounId);
                                if (Policy.PolicyItems.Any(s => s.Account == ReteAccount))
                                {
                                    PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == ReteAccount).FirstOrDefault();

                                    PolicyItem NewItem = new PolicyItem();
                                    NewItem.Ammount1 = Ejm.Ammount1;
                                    NewItem.Ammount2 = Ejm.Ammount2;
                                    NewItem.MovementType = Ejm.MovementType;
                                    NewItem.Account = Ejm.Account;
                                    NewItem.Concept = Ejm.Concept;
                                    NewItem.Ammount = Retencion_Inv * NewBT.Rate;

                                    NewItem.DETREFERENCIA = ppinc.InvoiceFolio;
                                    Policy.PolicyItems.Add(NewItem);
                                }

                                int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 42).Cat_AccountId_FK;
                                string ReteAccountPago = _IPolicyService._Helpers.GetAccountString(ReteAccounPagoId);

                                if (Policy.PolicyItems.Any(s => s.Account == ReteAccountPago))
                                {
                                    PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == ReteAccountPago).FirstOrDefault();

                                    PolicyItem NewItem = new PolicyItem();
                                    NewItem.Ammount1 = Ejm.Ammount1;
                                    NewItem.Ammount2 = Ejm.Ammount2;
                                    NewItem.MovementType = Ejm.MovementType;
                                    NewItem.Account = Ejm.Account;
                                    NewItem.Concept = Ejm.Concept;
                                    NewItem.Ammount = Retencion_Inv * InvoiceRate;

                                    NewItem.DETREFERENCIA = ppinc.InvoiceFolio;
                                    Policy.PolicyItems.Add(NewItem);
                                }
                            }
                            count++;
                        }
                    }
                }

                #endregion

                if (NewBT.Cat_CurrencyId_FK != 1)
                {
                    #region Ganacia Y Perdida 

                    string iWinLoss = "510";
                    decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida < 0)
                        {
                            GananciaPerdida = GananciaPerdida * -1;
                            iWinLoss = iWinLoss + "-2";
                        }
                        else
                        {
                            iWinLoss = iWinLoss + "-1";
                        }

                        PolicyTemplate PolicyTemplateGP = _IPolicyService._Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _IPolicyService._Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                    #endregion
                }

                 

                foreach (var item in Policy.PolicyItems)
                { 
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                return Policy;
            }
            catch (Exception ex) 
            { }

            return Policy;
        }         
        public ActionResult ChangeStatusInvoice(int PPInvoiceId, int PPInvoiceStatusId, string Comment)
        {
            try
            {
                if (string.IsNullOrEmpty(Comment))
                    return Json(2);
                 
                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);
                PIN.PP_AdvanceStatusID_FK = PPInvoiceStatusId;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId;

                if (PIN.PP_AdvanceStatusID_FK == 103)
                { 
                    PPInvoice Advance = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceAdv_ADV);
                    int po = PIN.PPInvoiceOC.FirstOrDefault().PO_PurchaseOrderId_FK;

                    if (PIN.PP_InvoiceStatusID_FK == 5)
                    {
                        foreach (var i in _PPInvoiceRepository.GetAll().Where(w =>
                        w.PP_InvoiceStatusID_FK != 5
                        && w.PP_InvoiceStatusID_FK != 9
                        && w.Cat_ProviderId_FK == PIN.Cat_ProviderId_FK
                        && w.Cat_TypeInvoiceId_FK != 26
                        && w.Cat_TypeInvoiceId_FK != 30
                        && w.NoAdvance==false
                        && w.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == po)))
                        {
                            PPInvoiceAdv Tinv = new PPInvoiceAdv();
                            PPInvoice Third = _PPInvoiceRepository.GetSingle(s => s.Id == i.Id);
                            decimal Balance = (decimal)((Advance.Amount * Advance.Rate) - Advance.PPInvoiceAdv_ADV.Sum(s => s.Amount * s.ExchangeRate) - Advance.PPTransactionDevolution.Where(w => w.Advance).Sum(s => s.BankTransaction.Deposit * s.PPInvoice.Rate));

                            if (Balance <= 0)
                                break;

                            if (Advance.Cat_CurrencyId_FK == Third.Cat_CurrencyId_FK)
                            {
                                Tinv.PP_Invoice_ADV_Id_FK = PIN.Id;
                                Tinv.PP_Invoice_THI_Id_FK = i.Id;
                                Tinv.Amount = Balance > Third.ToPay ? Third.ToPay : Balance;
                                Tinv.ExchangeRate = Third.Rate;
                                Third.ToPay = Third.ToPay - Tinv.Amount;
                            }
                            else if (Advance.Cat_CurrencyId_FK == 2 && Third.Cat_CurrencyId_FK == 1)
                            {
                                Balance = Balance;
                                Tinv.PP_Invoice_ADV_Id_FK = PIN.Id;
                                Tinv.PP_Invoice_THI_Id_FK = i.Id;
                                Tinv.Amount = Balance > Third.ToPay ? Third.ToPay : Balance;
                                Tinv.ExchangeRate = Third.Rate;
                                Third.ToPay = Third.ToPay - Tinv.Amount;
                            }
                            else if (Advance.Cat_CurrencyId_FK == 1 && Third.Cat_CurrencyId_FK == 2)
                            {
                                Balance = Balance / Third.Rate;
                                Tinv.PP_Invoice_ADV_Id_FK = PIN.Id;
                                Tinv.PP_Invoice_THI_Id_FK = i.Id;
                                Tinv.Amount = Balance > Third.ToPay ? Third.ToPay : Balance;
                                Tinv.ExchangeRate = Third.Rate;
                                Third.ToPay = Third.ToPay - Tinv.Amount;
                            }

                            if (Third.ToPay < 0)
                                Third.ToPay = 0;

                            Third.PP_InvoiceStatusID_FK = Third.ToPay == 0 ? 5 : 6;
                            Third.PrograminDate = DateTime.Now;
                            Third.Modified_Date = DateTime.Now;
                            Third.Modified_User = CurrentUserId;

                            Tinv.Created_Date = DateTime.Now;
                            Tinv.Created_User = CurrentUserId;

                            PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                            Newlog.Created_Date = DateTime.Now;
                            Newlog.Created_User = CurrentUserId;
                            Newlog.PP_InvoiceStatusID_FK = Third.PP_InvoiceStatusID_FK;
                            Newlog.Comments = Resource.BK_assigned + " : " + string.Format("{0}{1}", Third.Company.CompanyStartFolio.PrefixBankTran, Advance.InvoiceFolio);
                            Third.PPInvoiceHistorical.Add(Newlog);
                            Third.PPInvoiceAdv_THI.Add(Tinv);
                            _PPInvoiceRepository.Edit(Third);
                        }
                    }
                } 

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit();

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }


        public ActionResult DescartToAdvance(int PPInvoiceId)
        {
            try
            { 

                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);
                PIN.NoAdvance = true;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId; 

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit();

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        #region Notification  
        public ActionResult NotPendingInvoice(int Id)
        { 
             
            try
            {
                _NotificationServices.AdvanceDetail(Id, false);
            }
            catch
            {
                return Json(0);
            }
            return Json(1);
        } 
        public ActionResult NotPendingDevolution(int Id)
        {  
            try
            {
                _NotificationServices.AdvanceDetail(Id, true);
            }
            catch
            {
                return Json(0);
            }
            return Json(1);
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetPOs(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _PurchaseOrderRepository.FindBy(w => (w.Folio + "").Contains(search)
                    && w.Sys_PurchaseStatusId_FK == 24
                    && (w.Received != true || w.Logistic.Count != 0)
                    ).ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixPurchaseOrder, s.Folio)
                            ,
                        Value = s.Id.ToString()
                    }).Take(30).ToList();

                result = Data;
            }
            catch (Exception e)
            {

            }
            return Json(result);
        }
        #endregion
    }
}
