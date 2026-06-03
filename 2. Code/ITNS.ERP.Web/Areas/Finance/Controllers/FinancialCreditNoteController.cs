using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog.Taxes;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class FinancialCreditNoteController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _invoiceItemsRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceRelation> _CFDI_InvoiceRelationRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _RepositorySAT_TypeRelation;
        private readonly IDataToSync _IDataToSync;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;
        private readonly IEntityBaseRepository<CreditNoteConcept> _CreditNoteConceptRepository;
        #endregion

        #region Constructor
        public FinancialCreditNoteController(
             IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> invoiceItemsRepository
            , IEntityBaseRepository<CFDI_InvoiceRelation> CFDI_InvoiceRelationRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IComboBox ComboBoxExtensions
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<SAT_TypeRelation> RepositorySAT_TypeRelation
            , IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            , IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository
            , IEntityBaseRepository<CreditNoteConcept> CreditNoteConceptRepository

            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork _iunitOfWork
            , IDataToSync iDataToSync
            ) : base(_iunitOfWork)
        {
            _invoiceItemsRepository = invoiceItemsRepository;
            _InvoiceRepository = InvoiceRepository;
            _CFDI_InvoiceRelationRepository = CFDI_InvoiceRelationRepository;
            _CustomerRepository = CustomerRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _UserRepository = UserRepository;
            _NotificationServices = NotificationServices;
            _IPolicyService = IPolicyService;
            _ArticleRepository = ArticleRepository;
            _CompanyRepository = CompanyRepository;
            _RepositorySAT_TypeRelation = RepositorySAT_TypeRelation;
            _IDataToSync = iDataToSync;
            _ValueTaxesRepository = ValueTaxesRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
            _CreditNoteConceptRepository = CreditNoteConceptRepository;
        }
        #endregion

        #region Actions 
        public ActionResult Index()
        {
            ICollection<FinancialCreditNoteVM> CN = new List<FinancialCreditNoteVM>();
            ViewBag.cmbCustomer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Finance/FinancialCreditNote/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                int? SellerId = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;


                DateTime DateStart = DateTime.Now.AddMonths(-2);
                DateTime DateEnd = DateTime.Now;

                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 2, i => i.ExchangeRateHistoric);
                Currency MNX = _CurrencyRepository.GetSingle(a => a.Id == 1, i => i.ExchangeRateHistoric);
                var data = _InvoiceRepository.GetCreditNote(DateStart, DateEnd, null, CurrentCompanyId, SellerId);

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        List<int> InvoiceIdAPP = item.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null)
                                                                        .Select(s => s.InvoiceId_AP.Value)
                                                                        .ToList();

                        List<SelectListItem> InvoiceAPP = _InvoiceRepository.FindBy(f => InvoiceIdAPP.Contains(f.Id))
                                                                            .Select(s => new SelectListItem { Text = s.Company.CompanyStartFolio.PrefixInvoice + s.Folio + "", Value = s.Id + "" }).ToList();

                        List<int> InvoiceIdOR = item.InvoiceRelationNC.Where(w => w.InvoiceId_OR != null)
                                                                     .Select(s => s.InvoiceId_OR.Value)
                                                                     .ToList();

                        List<SelectListItem> InvoiceOri = _InvoiceRepository.FindBy(f => InvoiceIdOR.Contains(f.Id))
                                                                            .Select(s => new SelectListItem { Text = s.Company.CompanyStartFolio.PrefixInvoice + s.Folio + "", Value = s.Id + "" }).ToList();
                        CN.Add(new FinancialCreditNoteVM(item, USD, MNX, InvoiceAPP, InvoiceOri));
                    }
                }

            }
            catch { }
            return View("Index", CN);
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? cmbCustomer)
        {
            ViewBag.ActionMenuUrl = "/Finance/FinancialCreditNote/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<FinancialCreditNoteVM> FinancialCreditNoteVM = new List<FinancialCreditNoteVM>();
            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 2, i => i.ExchangeRateHistoric);
                Currency MNX = _CurrencyRepository.GetSingle(a => a.Id == 1, i => i.ExchangeRateHistoric);
                int? SellerId = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                var data = _InvoiceRepository.GetCreditNote(DateStart, DateEnd, cmbCustomer, CurrentCompanyId, SellerId);
                foreach (var item in data)
                {
                    List<int> InvoiceIdAPP = item.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null).Select(s => s.InvoiceId_AP.Value).ToList();
                    List<SelectListItem> InvoiceAPP = _InvoiceRepository.FindBy(f => InvoiceIdAPP.Contains(f.Id))
                        .Select(s => new SelectListItem { Text = s.Company.CompanyStartFolio.PrefixInvoice + s.Folio + "", Value = s.Id + "" }).ToList();

                    List<int> InvoiceIdOR = item.InvoiceRelationNC.Where(w => w.InvoiceId_OR != null).Select(s => s.InvoiceId_OR.Value).ToList();
                    List<SelectListItem> InvoiceOri = _InvoiceRepository.FindBy(f => InvoiceIdOR.Contains(f.Id))
                        .Select(s => new SelectListItem { Text = s.Company.CompanyStartFolio.PrefixInvoice + s.Folio + "", Value = s.Id + "" }).ToList();
                    FinancialCreditNoteVM.Add(new FinancialCreditNoteVM(item, USD, MNX, InvoiceAPP, InvoiceOri));
                }

            }
            catch
            {

            }
            ViewBag.cmbCustomer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            return View("Index", FinancialCreditNoteVM);
        }
        //V1
        public ActionResult CreditNote()
        {
            FinancialCreditNoteVM vm = new FinancialCreditNoteVM();
            ViewBag.ActionMenuUrl = "/Finance/FinancialCreditNote/Index";
            ViewBag.ActionMenuOperation = "Write";
            var CompanyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).AsNoTracking().FirstOrDefault();
            bool InEnglish = CompanyData.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;


                vm.User = CurrentUserFullName;
                vm.Date = DateTime.Now;
                vm.Folio = "000000";
                vm.InEnglish= InEnglish;
                var DefaultIva = _ParameterRepository.GetParameter("Admin", "IVA");

                ViewBag.InEnglish = InEnglish;
                ViewBag.IVA = DefaultIva;
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
                ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
                ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
                ViewBag.Ivas = _ComboBoxExtensions.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Trasladado, Model.System.enums.TaxesConfig.eTaxes.IVA, true, decimal.Parse(DefaultIva));
            ViewBag.CompanyHandleManifiesto = CompanyData.CompanySystemAlteration.IsManifiesto;
            ViewBag.Action = "CreditNote";
            ViewBag.Title = Resource.CreditNoteFinancial;
            return View("CreditNote", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreditNote(FinancialCreditNoteVM vm)
        {
            try
            {


                var CompanyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).AsNoTracking().FirstOrDefault();
                var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;
                bool InEnglish = CompanyData.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
                ViewBag.ActionMenuUrl = "/Finance/FinancialCreditNote/Index";
                ViewBag.ActionMenuOperation = "Write";
                ViewBag.CompanyHandleManifiesto = CompanyData.CompanySystemAlteration.IsManifiesto;
                ViewBag.InEnglish = InEnglish;
                ViewBag.IVA = _ParameterRepository.GetParameter("Admin", "IVA");
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
                ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Action = "CreditNote";
                ViewBag.Title = Resource.CreditNoteFinancial;
                ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
                ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
                ViewBag.Ivas = _ComboBoxExtensions.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Trasladado, Model.System.enums.TaxesConfig.eTaxes.IVA, true);


                decimal IvaTemp = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")); ;
                if (vm.TaxId != null && vm.ZeroRate == false && vm.Invoice == 0)
                {
                    var TaxValue = _ValueTaxesRepository.GetTaxValueById(vm.TaxId.Value);
                    if (TaxValue != null)
                        IvaTemp = TaxValue.Value;
                }
                vm.InEnglish = InEnglish;
                if (InEnglish)
                {
                    vm.PaymentMethodId = _SAT_PaymentMethodRepository.GetSingle(x => x.Id == 1).Id;

                    vm.CreditNoteConceptId = _CreditNoteConceptRepository.GetSingle(x => x.Id == 3).Id;
                }
                var ItemDefaultToNC = _ArticleRepository.GetSingle(a => a.Code == "DES" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (ItemDefaultToNC == null)
                    ModelState.AddModelError("", "No se ha encontrado el articulo con codigo DES, favor de agregarlo");

                if (vm.Invoice != 0)//1 NC-muchas facturas
                {
                    if (string.IsNullOrEmpty(vm.JsonItems) || string.IsNullOrWhiteSpace(vm.JsonItems))
                        ModelState.AddModelError("", Resource.AnUnexpectedError);

                    if (!ModelState.IsValid)
                        goto _return;

                    var ListItem = new JavaScriptSerializer().Deserialize<List<NCInvoiceItemsVM>>(vm.JsonItems);

                    if (ListItem != null)
                        vm.ItemsList = ListItem;

                    if (ListItem.Any(a => a.AmountTotal < 0))
                        ModelState.AddModelError("", Resource.Error2FinancialCreditNote);
                    decimal ExchangeRate = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId).ExchangeRate;

                    for (int i = 0; i < vm.ItemsList.Count(); i++)
                    {
                        int  InvoiceId= vm.ItemsList[i].InvoiceId.Value;
                        var InvoiceDataToValidate = _InvoiceRepository.FindBy(a => a.Id == InvoiceId &&
                                                                         a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                          a.InvoiceStatusId_FK != 8 &&
                                                                          a.InvoiceStatusId_FK != 9 &&
                                                                          a.InvoiceStatusId_FK != 10)
                                                            .AsNoTracking()
                                                            .FirstOrDefault();

                        if (InvoiceDataToValidate == null)
                        {
                            ModelState.AddModelError("ItemsList[" + i + "].FolioInvoice", string.Format("{0} ({1}) {2}", Resource.Invoice, vm.ItemsList[i].FolioInvoice, Resource.NotFound));
                            continue;
                        }

                        
                        if (vm.ItemsList[i].NewBalance < 0)
                            ModelState.AddModelError("", Resource.Error2FinancialCreditNote);

                        if (decimal.Round(InvoiceDataToValidate.ToPay,2) < decimal.Round(vm.ItemsList[i].AmountTotal??0,2))
                            ModelState.AddModelError("", string.Format("{0} {1} {2}", Resource.Error, Resource.TotalAmount, Resource.Invoice));


                    }


                    if (!ModelState.IsValid)
                        goto _return;


                    using (TransactionScope scope = new TransactionScope())
                    {

                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        int NewCalcelId = 0;

                        Comprobante comprobante = new Comprobante();
                        Stamped timbre = new Stamped();
                        CFDI_Invoice creditNoteReturn = new CFDI_Invoice();

                        var  FirtsInvoice = vm.ItemsList.First();
                        var _InvoiceData = _InvoiceRepository.FindBy(a => a.Id == FirtsInvoice.InvoiceId &&
                                                                      a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.InvoiceStatusId_FK != 8 &&
                                                                       a.InvoiceStatusId_FK != 9 &&
                                                                       a.InvoiceStatusId_FK != 10)
                                                         .AsNoTracking()
                                                         .FirstOrDefault();

                        vm.IVA = _InvoiceData.IVA;
                        FirtsInvoice.ArticleId = ItemDefaultToNC.Id;
                        vm.ZeroRate = _InvoiceData.ZeroRate;

                        creditNoteReturn.NewCreditNoteReturn(vm, CurrentUserId, Folio, ExchangeRate,ItemDefaultToNC.Id);
                        creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                        creditNoteReturn.Cat_PaymentTermsId_FK = _InvoiceData.Cat_PaymentTermsId_FK;

                        creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;

                        if (StampInvoice == false)
                            creditNoteReturn.UUID = Guid.NewGuid().ToString().ToUpper();

                        _InvoiceRepository.Add(creditNoteReturn);
                        _unitOfWork.Commit();

                        List<CFDI_InvoiceRelation> Lst_InvoiceRelation = new List<CFDI_InvoiceRelation>();

                        bool FromPos = false;

                        foreach (var item in vm.ItemsList)
                        {

                            

                  
                            
                            var InvoiceData = _InvoiceRepository.FindBy(a => a.Id == item.InvoiceId &&
                                                                       a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.InvoiceStatusId_FK != 8 &&
                                                                        a.InvoiceStatusId_FK != 9 &&
                                                                        a.InvoiceStatusId_FK != 10)
                                                          .FirstOrDefault();

                            if (InvoiceData == null)
                            {
                                ModelState.AddModelError("Factura {0} No localizada..", item.FolioInvoice);
                                goto _return;
                            }


                            if (!FromPos)
                            {
                                if (InvoiceData.SA_POSInvoice.Count() > 0 ||
                                    InvoiceData.SA_POSPayJoyBalance.Count() > 0 ||
                                    InvoiceData.SA_POSPJB_PACommission.Count() > 0 ||
                                    InvoiceData.SA_POSPJB_POCommission.Count() > 0)
                                    FromPos = true;
                            }


                            CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                            {
                                InvoiceId_NC = creditNoteReturn.Id,
                                InvoiceId_OR = InvoiceData.Id,
                                InvoiceId_AP = InvoiceData.Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Amount = item.Equivalent.Value + item.Imp.Value
                            };

                            Lst_InvoiceRelation.Add(InvoiceRelation); ;
                            ////////_CFDI_InvoiceRelationRepository.Add(InvoiceRelation);
                            ////////_unitOfWork.Commit();




                            decimal originalToPay = InvoiceData.ToPay;
                            InvoiceData.ToPay = (item.NewBalance * ExchangeRate) / InvoiceData.Currency.ExchangeRate;
                            InvoiceData.InvoiceStatusId_FK = InvoiceData.ToPay <= 0 ? 3 : InvoiceData.InvoiceStatusId_FK;

                            #region Limite de credito

                            if (InvoiceData.Customer.CreditLimit)
                            {

                                InvoiceData.Customer.CreditUsed -= (((originalToPay - InvoiceData.ToPay) * ExchangeRate) / InvoiceData.Currency.ExchangeRate) * InvoiceData.ExchangeRate;
                                InvoiceData.Customer.CreditUsed = InvoiceData.Customer.CreditUsed < 0 ? 0 : InvoiceData.Customer.CreditUsed;

                                _CustomerRepository.Edit(InvoiceData.Customer);

                            }
                            #endregion

                            _InvoiceRepository.Edit(InvoiceData);
                            _unitOfWork.Commit();



                          
                        }
                        _CFDI_InvoiceRelationRepository.AddRange(Lst_InvoiceRelation);
                        _unitOfWork.Commit();

                        ResponseStamped ResponseInvoice = new ResponseStamped();
                        if (StampInvoice)
                        {
                            if (FromPos)
                            {
                                ResponseInvoice = SendInvoicePackV2(creditNoteReturn.Id);
                            }
                            else
                            {
                                ResponseInvoice = SendInvoicePack(creditNoteReturn.Id);
                            }


                            if (!ResponseInvoice.Error)
                            {
                                NewCalcelId = creditNoteReturn.Id;
                            }
                            else
                            {
                                ModelState.AddModelError("", ResponseInvoice.Msj);
                                return View("CreditNote", vm);
                            }
                        }
                    



                        if (NewCalcelId > 0)
                        {
                            var Cancel = _InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

                            if (Cancel != null)
                            {
                                /*
                                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathTemp = Patxml;

                                Patxml += "/" + Cancel.Cat_CompanyId_FK + "/Egreso/" + Cancel.Folio + "/" + Cancel.Folio + "_Timbrado.xml";
                                comprobante = timbre.XMlToClassSAT(Patxml);

                                string uuid = comprobante.TimbreFiscalDigital.UUID;
                                */
                                //string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                //string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));



                                //string uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();

                                //if (uuid != "")
                                //{
                                //    Cancel.UUID = uuid;
                                //    _InvoiceRepository.Edit(Cancel);
                                //    _unitOfWork.Commit();
                                //}

                                string uuid = "";

                                if (StampInvoice)
                                {
                                    string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                    string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));

                                    uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();
                                }
                                else
                                {
                                    uuid = Guid.NewGuid().ToString().ToUpper();
                                }

                                if (!string.IsNullOrEmpty(uuid))
                                {
                                    Cancel.UUID = uuid;
                                    _InvoiceRepository.Edit(Cancel);
                                    _unitOfWork.Commit();
                                }

                            }

                            /*
                           *  Póliza Contable
                           *  
                           *  Parámetros requeridos por la función CreatePolicy():
                           *  
                           *      Id Compañía
                           *      Cuenta contable Cargo
                           *      Cuenta contable Abono
                           *      Importe total de la póliza en moneda nacional
                           *      Concepto de la póliza
                           *      
                           */

                            _IPolicyService.CreatePolicy(200, creditNoteReturn.Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, creditNoteReturn.Id, CurrentUserId, CurrentCompanyId);

                            foreach(var item in vm.ItemsList)
                                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, item.InvoiceId.Value, CurrentUserId, CurrentCompanyId);



                        }

                        scope.Complete();
                    }

                    return RedirectToAction("Index");


                }
                else
                {
                    if (ModelState.IsValid)
                    {
                        int NewCalcelId = 0;

                        Comprobante comprobante = new Comprobante();
                        Stamped timbre = new Stamped();

                        CFDI_Invoice creditNoteReturn = new CFDI_Invoice();
                        decimal ExchangeRate = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId).ExchangeRate;

                        using (TransactionScope scope = new TransactionScope())
                        {
                            decimal IVA = IvaTemp;

                            CFDI_Invoice Invoice = new CFDI_Invoice();
                            if (StampInvoice == false)
                                Invoice.UUID = Guid.NewGuid().ToString().ToUpper();

                            int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                            vm.IVA = IVA;//decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                            if (vm.ZeroRate == true)
                                vm.IVA = 0;


                            NCInvoiceItemsVM item = new NCInvoiceItemsVM();

                            var customer = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId);

                            if (!customer.Foreign && !vm.ZeroRate)
                            {
                                if (customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                                    item.Imp = 0;
                                else
                                    item.Imp = vm.DiscountAmount * (IVA / 100);

                            }
                            else
                                item.Imp = 0;


                            item.Equivalent = vm.DiscountAmount;
                            item.ArticleId = _ArticleRepository.GetSingle(s => s.Code == "DES").Id;
                            creditNoteReturn.NewCreditNoteReturn(vm, item, CurrentUserId, Folio, ExchangeRate);
                            creditNoteReturn.Cat_SAT_UseCFDIId_FK = customer.Cat_SAT_UseCFDIId_FK.Value;

                            creditNoteReturn.InvoiceStatusId_FK = 1;
                            creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                            creditNoteReturn.Cat_PaymentTermsId_FK = _CustomerRepository.GetSingle(s => s.Id == vm.CustomerId).Cat_PaymentTermsId_FK.Value;
                            creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                            if (StampInvoice == false)
                                creditNoteReturn.UUID = Guid.NewGuid().ToString().ToUpper();

                            CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                            {
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Amount = item.Equivalent.Value + item.Imp.Value
                            };

                            creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);


                            _InvoiceRepository.Add(creditNoteReturn);

                            _unitOfWork.Commit();
                            if (StampInvoice)
                            {
                                var PaqResul = SendInvoicePack(creditNoteReturn.Id);
                                if (!PaqResul.Error)
                                {
                                    NewCalcelId = creditNoteReturn.Id;

                                    if (customer.CreditLimit)
                                    {

                                        customer.CreditUsed -= (creditNoteReturn.SubTotal * creditNoteReturn.ExchangeRate);
                                        customer.CreditUsed = customer.CreditUsed < 0 ? 0 : customer.CreditUsed;

                                        //if (Invoice.Customer.Suspended)
                                        //    Invoice.Customer.Suspended = Invoice.Customer.CreditLimitValue <= Invoice.Customer.CreditUsed;

                                        _CustomerRepository.Edit(customer);

                                    }

                                }
                                else
                                {
                                    ModelState.AddModelError("", PaqResul.Msj);
                                    return View("CreditNote", vm);
                                }

                            }
                           

                            scope.Complete();

                        }

                        if (NewCalcelId > 0)
                        {
                            var Cancel = _InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

                            if (Cancel != null)
                            {
                                /*
                                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathTemp = Patxml;

                                Patxml += "/" + Cancel.Cat_CompanyId_FK + "/Egreso/" + Cancel.Folio + "/" + Cancel.Folio + "_Timbrado.xml";
                                comprobante = timbre.XMlToClassSAT(Patxml);

                                string uuid = comprobante.TimbreFiscalDigital.UUID;
                                */

                                //string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                //string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));



                                //string uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();
                                //if (uuid != "")
                                //{
                                //    Cancel.UUID = uuid;

                                //    _InvoiceRepository.Edit(Cancel);
                                //    _unitOfWork.Commit();
                                //}

                                string uuid = "";

                                if (StampInvoice)
                                {
                                    string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                    string PathXml = Path.Combine(PathSystem, Cancel.Cat_CompanyId_FK.ToString(), "Egreso", Cancel.Folio.ToString(), string.Format("{0}_Timbrado.xml", Cancel.Folio));

                                    uuid = new XMlToClassCFDI(Cancel.CurrentCfdiVersion, PathXml).Get_UUID();
                                }
                                else
                                {
                                    uuid = Guid.NewGuid().ToString().ToUpper();
                                }

                                if (!string.IsNullOrEmpty(uuid))
                                {
                                    Cancel.UUID = uuid;
                                    _InvoiceRepository.Edit(Cancel);
                                    _unitOfWork.Commit();
                                }


                            }

                            /*
                           *  Póliza Contable
                           *  
                           *  Parámetros requeridos por la función CreatePolicy():
                           *  
                           *      Id Compañía
                           *      Cuenta contable Cargo
                           *      Cuenta contable Abono
                           *      Importe total de la póliza en moneda nacional
                           *      Concepto de la póliza
                           *      
                           */

                            _IPolicyService.CreatePolicy(200, Cancel.Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, Cancel.Id, CurrentUserId, CurrentCompanyId);



                        }
                        return RedirectToAction("Index");
                    }

                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:

           
            vm.User = CurrentUserFullName;
            vm.Date = DateTime.Now;
            vm.Folio = "000000";


            return View("CreditNote", vm);
        }


        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/Finance/FinancialCreditNote/Index";
            ViewBag.ActionMenuOperation = "Detail";
            

            FinancialCreditNoteVM vM = new FinancialCreditNoteVM();
         
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId,
                                                            a => a.SAT_PaymentMethod,
                                                            a => a.SAT_WayToPay,
                                                            a => a.SAT_UseCFDI,
                                                            a => a.Company,
                                                            a => a.Customer,
                                                            a => a.CFDI_InvoiceItem.Select(s => s.Article),
                                                            a => a.InvoiceRelationNC.Select(s => s.Invoice_OR),
                                                            a => a.InvoiceRelationNC.Select(s => s.Invoice_AP));

                if (data == null)
                    return RedirectToAction("Index");

                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 2, i => i.ExchangeRateHistoric);
                Currency MNX = _CurrencyRepository.GetSingle(a => a.Id == 1, i => i.ExchangeRateHistoric);

               



                List<int> InvoiceIdAPP = data.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null).Select(s => s.InvoiceId_AP.Value).ToList();
                List<SelectListItem> InvoiceAPP = _InvoiceRepository.FindBy(f => InvoiceIdAPP.Contains(f.Id))
                    .Select(s => new SelectListItem { Text = s.Company.CompanyStartFolio.PrefixInvoice + s.Folio + "", Value = s.Id + "" }).ToList();

                List<int> InvoiceIdOR = data.InvoiceRelationNC.Where(w => w.InvoiceId_OR != null).Select(s => s.InvoiceId_OR.Value).ToList();
                List<SelectListItem> InvoiceOri = _InvoiceRepository.FindBy(f => InvoiceIdOR.Contains(f.Id))
                    .Select(s => new SelectListItem { Text = s.Company.CompanyStartFolio.PrefixInvoice + s.Folio + "", Value = s.Id + "" }).ToList();

                vM = new FinancialCreditNoteVM(data, USD );

                vM.Invoice = string.IsNullOrEmpty(vM.JsonItems) ? 0 : 1;
                if (_ValueTaxesRepository.GetAll().Any(s => s.Taxes.Name == "IVA" && s.Value == vM.IVA) && vM.TaxId == null)
                    vM.TaxId = _ValueTaxesRepository.GetSingle(s => s.Taxes.Name == "IVA" && s.Value == vM.IVA).Id;
                 
         

            var CompanyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).AsNoTracking().FirstOrDefault();
            bool InEnglish = CompanyData.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.CreditNoteFinancial;

            ViewBag.IVA = _ParameterRepository.GetParameter("Admin", "IVA");
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Concept = _ComboBoxExtensions.GetCreditNoteConcept(CurrentCompanyId, true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
         
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);

            
            ViewBag.Ivas = _ComboBoxExtensions.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Trasladado, Model.System.enums.TaxesConfig.eTaxes.IVA, true);
            ViewBag.CompanyHandleManifiesto = CompanyData.CompanySystemAlteration.IsManifiesto;


            return View("CreditNote", vM);
        }

        public ActionResult PdfCreditNote(int Id)
        {
            InvoicePDF vm = new InvoicePDF();

            CFDI_Invoice data = new CFDI_Invoice();
            string PathTemp = "";
            try
            {
                data = _InvoiceRepository.GetSingle(a => a.Id == Id &&
                                                         a.Cat_CompanyId_FK == CurrentCompanyId,
                                                         a => a.SAT_PaymentMethod,
                                                         a => a.SAT_WayToPay,
                                                         a => a.SAT_UseCFDI,
                                                         a => a.Company,
                                                         a => a.Customer,
                                                         a => a.CFDI_InvoiceItem.Select(s => s.Article),
                                                         a => a.InvoiceRelationNC.Select(s => s.Invoice_OR)
                                                         );

                if (data == null)
                    return RedirectToAction("Index");
                if (data.Company.CompanySystemAlteration.StampInvoice == false)
                    return RedirectToAction("GetNonTaxInvoiceCreditNotePDF", new { InvoiceId = Id });

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;
                Patxml += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);


                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI.GetDataCfdi_33())
                        {
                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                } 

                ViewBag.IVA = data.IVA;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, data.Currency.Code == "MXN" ? "pesos" :"", data.Currency.Code);
                }

                //ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp; 

            }
            catch
            {
                return RedirectToAction("Index");
            } 

            PDFResult builder;
            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfCreditNote", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfCreditNote", vm); 

            var pdf = builder.GetPdf();
            System.IO.File.Delete(PathTemp);
            return pdf; 
        }
        public ActionResult GetNonTaxInvoiceCreditNotePDF(int InvoiceId)
        {
            ViewBag.FormatDate = CurrentFormatDate;
            InvoicePDF vm = new InvoicePDF();

            CFDI_Invoice data = new CFDI_Invoice();
            data = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId &&
                                                        a.Cat_CompanyId_FK == CurrentCompanyId,
                                                        a => a.SAT_PaymentMethod,
                                                        a => a.SAT_WayToPay,
                                                        a => a.SAT_UseCFDI,
                                                        a => a.Company,
                                                        a => a.Customer,
                                                        a => a.CFDI_InvoiceItem.Select(s => s.Article),
                                                        a => a.InvoiceRelationNC.Select(s => s.Invoice_OR)
                                                        );

            string PathTemp = "";
            try {

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;
        

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);


                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                       
                        vm = new InvoicePDF(data)
                        {
                           
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                     
                        vm = new InvoicePDF(data)
                        {
                           
                        };
                        break;
                }

                ViewBag.IVA = data.IVA;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, data.Currency.Code == "MXN" ? "pesos" : "", data.Currency.Code);
                }

                //ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                //Image img = Base64ToImage(vm.QR_Base64);
                //img.Save(PathTemp);
                //ViewBag.IMG = PathTemp;

            }
            catch
            {
                return RedirectToAction("Index");
            }

            PDFResult builder;
            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfCreditNoteNonTax", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfCreditNoteNonTax", vm);

            var pdf = builder.GetPdf();
            //System.IO.File.Delete(PathTemp);
            return pdf;

        }


        public ActionResult DowloadXML(int Id)
        {
            try
            {
                var CustomerRequest = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (CustomerRequest == null)
                    return Content("No file name provided");


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + CustomerRequest.Cat_CompanyId_FK + "/Egreso/" + CustomerRequest.Folio + "/" + CustomerRequest.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, CustomerRequest.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DowloadXMLCancellation(int Id)
        {
            try
            {
                var DataCdi = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataCdi == null)
                    return Content("No file name provided");


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + DataCdi.Cat_CompanyId_FK + "/Cancelacion/" + DataCdi.Folio + "/" + DataCdi.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, DataCdi.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetInvoices(int CustomerId, int CurrencyId, bool Percentage, decimal DiscountAmount, DateTime DateStart, DateTime DateEnd, string Folio)
        {
             List<FinancialCreditNoteVM> vm = new List<FinancialCreditNoteVM>();
            List<object> lst = new List<object>();
            try
            {

                var data = _InvoiceRepository.GetInvoicesCN(DateStart, DateEnd, CustomerId, CurrentCompanyId, CurrencyId, new List<int>() { 1, 4, 5 }, Folio).ToList();
                if (!data.Any())
                    return Json(-1);

                var CurrencyValue = _CurrencyRepository.GetSingle(a => a.Id == CurrencyId).ExchangeRate;
                 
                Currency USD = _CurrencyRepository.GetSingle(a => a.Id == 2, i => i.ExchangeRateHistoric);
                bool band = false;
                decimal NewBalance = 0;
                decimal Imp = 0;
                decimal DiscountTotal = 0;
                foreach (var item in data)
                {
                    decimal IVA = item.IVA;

                    if (Percentage)
                    {
                        var AmountTotal = ((item.ToPay * item.Currency.ExchangeRate) / CurrencyValue);
                        DiscountTotal = ((AmountTotal * DiscountAmount) / 100);
                        if (!item.Customer.Foreign)
                        {
                            if (item.CustomerShipTo != null)
                            {
                                if (item.CustomerShipTo.TypeOperationId != 1 && !item.ZeroRate)
                                {
                                    Imp = DiscountTotal * (IVA / 100);
                                }
                            }
                            else if (item.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                            {
                                if (item.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.CustomerShipTo.TypeOperationId != 1 && !item.CFDI_InvoiceItem.FirstOrDefault().SaleItem.ZeroRate)
                                {
                                    Imp = DiscountTotal * (IVA / 100);
                                }
                            }
                            else
                            {
                                Imp = DiscountTotal * (IVA / 100);
                            }
                        }
                        NewBalance = ((item.ToPay * item.Currency.ExchangeRate) / CurrencyValue) - (DiscountTotal + Imp);
                    }
                    else
                    {
                        var AmountTotal = ((item.ToPay * item.Currency.ExchangeRate) / CurrencyValue);
                        DiscountTotal = DiscountAmount;
                        if (item.IVA !=0)
                        {
                            Imp = DiscountTotal * (IVA / 100);
                        }
                        NewBalance = ((item.ToPay * item.Currency.ExchangeRate) / CurrencyValue) - (DiscountTotal + Imp);
                    }
                    NewBalance = decimal.Round(NewBalance, 2);
                    if (NewBalance >= 0)
                    {
                        FinancialCreditNoteVM Fac = new FinancialCreditNoteVM(item, CurrencyValue, DiscountAmount, IVA, Percentage, USD)
                        {
                            Imp = Imp,
                            NewBalance = NewBalance,
                            Equivalent =decimal.Round( DiscountTotal,2),
                            IVA =decimal.Round( IVA,2)
                        };
                        Fac.AmountTotal =decimal.Round( (Fac.Equivalent + Fac.Imp)??0,2);
                        vm.Add(Fac);
                    }
                    else
                        band = true;
                }

                var jsonResult = Json(new { vm, CustomerForeig = vm.Select(a => a.Foreign).FirstOrDefault(), band });
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetCustomerDataDefult(int customerId)
        {
            var CustomerData = _CustomerRepository.GetSingle(a => a.Id == customerId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
            if (CustomerData == null)
                return Json(0);

            return Json(new
            {
                CurrencyId = CustomerData.Cat_CurrencyId_FK,
                CustomerData.Foreign,
                SAT_WayToPayId = CustomerData.Cat_SAT_WayToPayId_FK
            });
        }

        [HttpPost]
        public ActionResult GetCustomerForeing(int customerId)
        {
            try
            {
                var data = _CustomerRepository.FindBy(a => a.Id == customerId).FirstOrDefault();
                if (data != null)
                    return Json(data.Foreign);
                else
                    return Json(0);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetWayTopay(int CustomerId)
        {
            try
            {
                var data = _CustomerRepository.GetSingle(a => a.Id == CustomerId);
                if (data == null)
                    return Json(0);

                return Json(data.Cat_SAT_WayToPayId_FK);

            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetCustomerCurrency(int CustomerId)
        {
            try
            {
                var Customer = _CustomerRepository.GetSingle(a => a.Id == CustomerId);

                if (Customer != null)
                    return Json(Customer.Cat_CurrencyId_FK);
                else
                    return Json(0);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetCustomerForeig(int CustomerId)
        {
            try
            {
                var Customer = _CustomerRepository.GetSingle(a => a.Id == CustomerId);

                if (Customer != null)
                {
                    if (!Customer.Foreign)
                    {
                        if (Customer.CustomerShipTo.Any(s => s.TypeOperationId == 1))
                        {
                            return Json(true);
                        }
                    }
                    return Json(Customer.Foreign);
                }
                else
                    return Json(0);
            }
            catch
            {
                return Json(0);
            }
        }
        #endregion

        #region CancelCNF
        [HttpPost]
        public ActionResult GetDataInvoice(int Id)
        {
            try
            {
                var data = _InvoiceRepository.GetSingle(a =>
                                                            a.Id == Id &&
                                                            a.InvoiceStatusId_FK != 8 &&
                                                            a.InvoiceStatusId_FK != 9 &&
                                                            a.InvoiceStatusId_FK != 10
                                                        );

                if (data == null)
                    return Json(0);

                string PrefixInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);

                return Json(string.Format("{0}{1}", PrefixInvoice, data.Folio));

            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult CancelCFDI(int Id, string Comments)
        {
            try
            {
                if (Comments == "" || Comments == null)
                    return Json(new ResponseStamped(string.Format("{0} {1}", Resource.Observations, Resource.Required2), true));

                var data =
                    _InvoiceRepository.FindBy(a =>
                                                a.Id == Id &&
                                                a.InvoiceStatusId_FK != 8 &&
                                                a.InvoiceStatusId_FK != 9 &&
                                                a.InvoiceStatusId_FK != 10 &&
                                                a.Cat_SAT_TypeDocumentId_FK == 2 &&
                                                a.Cat_SAT_TypeRelationId_FK == 1)
                                                .Include(a =>
                                                             a.InvoiceRelationNC.Select(s => s.Invoice_OR))
                                                .Include(a =>
                                                             a.InvoiceRelationNC.Select(s => s.Invoice_AP)
                                                             ).FirstOrDefault();

                if (data == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true)); 

                CFDI_Invoice Factura = new CFDI_Invoice(); 

                if (data.InvoiceRelationNC.FirstOrDefault().Invoice_AP != null)
                    Factura = data.InvoiceRelationNC.FirstOrDefault().Invoice_AP;
                  
                var cancelado = SendInvoiceCancel(Id); 

                if (!cancelado.Error)
                {
                    #region Limite de credito

                    if (data.Customer.CreditLimit)
                    {
                        data.Customer.CreditUsed += (data.ToPay * data.ExchangeRate);
                       
                        _CustomerRepository.Edit(data.Customer);
                    }

                    using (TransactionScope scope = new TransactionScope())
                    {

                        if (cancelado.Msj == "9")
                        {
                            data.InvoiceStatusId_FK = 9;

                            try
                            {
                                if (Factura != null && Factura.Id > 0)
                                {
                                    Factura.ToPay += data.Total;

                                    if (Factura.BankTransaction.Any())
                                        Factura.InvoiceStatusId_FK = 6; ///se Pasa a Pago parcial
                                    else
                                        Factura.InvoiceStatusId_FK = 1;   ///se Pasa a Inicial


                                }
                            }
                            catch
                            {
                                data.InvoiceStatusId_FK = 10; ///se  cancelo con errores
                            }
                        }
                        else
                        {
                            data.InvoiceStatusId_FK = 8;
                            data.StatusCancelPolicy = false;
                        }

                        data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.CancellationComments, Comments);
                        data.Modified_Date = DateTime.Now;
                        data.Modified_User = CurrentUserId;
                        _unitOfWork.Commit();
                        scope.Complete();
                    }


                    try
                    {
                        if (cancelado.Msj == "9")
                        { 
                            _IPolicyService.CreatePolicy(112, Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, Id, CurrentUserId, CurrentCompanyId);
                        }
                    }
                    catch
                    {
                    }

                }
                return Json(cancelado);
            }
            catch
            {

                return Json(0);
            }
        }
        #endregion
        #endregion //

        #region Private
        private ResponseStamped SendInvoicePack(int Id)
        {
            try
            {
                int Company = 0;
                //string FolioInvoice = "";
                RingingData dataTosend = new RingingData();
                var dataCreditNote = _InvoiceRepository.GetSingle(a => a.Id == Id, 
                    a => a.SAT_PaymentMethod, 
                    a => a.SAT_WayToPay, 
                    a => a.SAT_UseCFDI, 
                    a => a.Company, 
                    a=>a.Company.SAT_TaxRegime,
                    a => a.Customer, 
                    a => a.CFDI_InvoiceItem.Select(s => s.Article));

                if (dataCreditNote == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataCreditNote.Cat_CompanyId_FK;

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");


                if (dataCreditNote.InvoiceRelationNC.Any(a => a.InvoiceId_AP != null))
                {
                    var cfdiRelacionado = dataCreditNote.InvoiceRelationNC.Select(a => new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = a.Invoice_AP.UUID }); 
                    ///Facturas relacionadas
                    ///
                    dataTosend.CFDIRelacionados = new CFDIRelacionados();
                    List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                    string ParameterInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote); 

                    list.AddRange(cfdiRelacionado); 

                    dataTosend.CFDIRelacionados.ListCFDIRelacionado = list;
                    dataTosend.CFDIRelacionados.TipoRelacion = "01";
                }
                 
                ///Emisor
                dataTosend.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataCreditNote.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataCreditNote.Company.LegalName
                };

                if (dataCreditNote.Company.SAT_TaxRegime != null)
                    dataTosend.DataEmisor.RegimenFiscal = dataCreditNote.Company.SAT_TaxRegime.Name;

                //receptor
                dataTosend.DataReceptor = new DataReceptor
                {
                    RFC = dataCreditNote.Customer.RFC,
                    UsoCFDI = dataCreditNote.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataCreditNote.Customer.SAT_TaxRegime?.Code, 
                };

                //XEXX010101000

                if (dataCreditNote.Customer.Foreign)
                    dataTosend.DataReceptor.RFC = "XEXX010101000";
                else
                    dataTosend.DataReceptor.RFC = dataCreditNote.Customer.RFC;

                if (dataCreditNote.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                dataTosend.DataReceptor.RazonSocial = dataCreditNote.Customer.CustomerBillTo.LegalName;
                dataTosend.DataReceptor.DomicioFIscal = dataCreditNote.Customer.CustomerBillTo.PostalCode; 

                if (dataTosend.DataReceptor.RFC == "XAXX010101000" || dataTosend.DataReceptor.RFC == "XEXX010101000")
                    dataTosend.DataReceptor.DomicioFIscal = dataCreditNote.Company.PostalCode;

                //concepto
                decimal TasaCouta = dataCreditNote.IVA;
                if (dataCreditNote.ZeroRate || dataCreditNote.Customer.Foreign)
                    TasaCouta = 0.000000m;


                if (TasaCouta > 0)
                    TasaCouta /= 100;



                if (dataCreditNote.CFDI_InvoiceItem != null)
                {
                    dataTosend.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos
                   
                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            Importe = Tofixed._Tofixed(item.Amount, 2),  
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = item.Quantity, 
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Descripcion = dataCreditNote.Observations != "" && dataCreditNote.Observations != null ? dataCreditNote.Observations : item.Article.SAT_ProdServ_KeyDescription,//oConcepto.Descripcion = "Un misil para la guerra";
                             
                            ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 2) 
                        }; 

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _invoiceItemsRepository.Edit(item);

                        if (dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                        {

                            TasaCouta = dataCreditNote.InvoiceRelationNC.FirstOrDefault().Invoice_OR.IVA/100;

                            if (TasaCouta==0)
                                TasaCouta = 0.000000m;

                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {
                                Base = Tofixed._Tofixed(item.Amount, 2),
                                TasaOCuota = TasaCouta,//0.160000m,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * TasaCouta), 2)
                            };

                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray()
                            };
                        }
                        else
                        {
                            if (dataCreditNote.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1))
                                TasaCouta = 0.000000m;

                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {
                                Base = Tofixed._Tofixed(item.Amount, 2),
                                TasaOCuota = TasaCouta,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * TasaCouta), 2)
                            };

                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray()
                            };
                        } 
                        lstConceptos.Add(oConcepto);
                    } 
                    dataTosend.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                } 
                ///Comprobante
                ///
                dataTosend.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code,//// "PUE";
                    CondicionesDePago = dataCreditNote.PaymentTerms?.Name,

                }; 
                if (dataCreditNote.Currency.Code != "MXN")
                    dataTosend.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate)); 

                dataTosend.DataComprobante.CodigoPostal = dataCreditNote.Company.PostalCode.ToString(); 
                dataTosend.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio);
                dataTosend.DataComprobante.FormaPago = dataCreditNote.SAT_WayToPay.Code;
                dataTosend.DataComprobante.SubTotal = Tofixed._Tofixed(dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);
                dataTosend.DataComprobante.Descuento = 0.0m;
                dataTosend.DataComprobante.Moneda = dataCreditNote.Currency.Code;

                dataTosend.DataComprobante.Total = Tofixed._Tofixed(dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);

                decimal sub = dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                decimal impuesto = 0;
                if (dataTosend.ListDataComprobanteConcepto.ListConceptos.FirstOrDefault().Impuestos != null)
                {
                    impuesto = dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));
                }

                dataTosend.DataComprobante.Total = Tofixed._Tofixed((impuesto + sub), 2); ////el IVA se busacara por cliente

                dataCreditNote.Total = dataTosend.DataComprobante.Total;
                dataCreditNote.ToPay = dataTosend.DataComprobante.Total;
                dataCreditNote.SubTotal = dataTosend.DataComprobante.SubTotal;

                if (dataCreditNote.SubTotal < dataCreditNote.Total)
                {
                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        item.IVA = Tofixed._Tofixed((item.Amount * TasaCouta), 2);
                        _invoiceItemsRepository.Edit(item);
                    }
                }
                _InvoiceRepository.Edit(dataCreditNote); 
                _unitOfWork.Commit();

                string Patxml1 = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                Stamped timbre1 = new Stamped();
                 
                string PassSAT = dataCreditNote.Company.PasswordSAT;
                string PathCER = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Cer;
                string PathKEY = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                if (dataCreditNote.Company.ConfigPACS.Any(a => a.PACId == dataCreditNote.Company.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = dataCreditNote.Company.ConfigPACS.Where(a => a.PACId == dataCreditNote.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = dataCreditNote.Company.UserNamePac;
                    PassPaq = dataCreditNote.Company.UserPasswordPac;
                }

                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    dataTosend,
                    Patxml,
                    Company,
                    dataCreditNote.Folio.ToString(),
                    UserPAQ,
                    PassPaq,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentCfdiVersion,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentPAC
                    ); 
            } 
            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

        private ResponseStamped SendInvoicePackV2(int CreditNoteId)
        {
            try
            {

                int Company = 0;
                //string FolioInvoice = "";
                RingingData dataTosend = new RingingData();
                var dataCreditNote = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId,
                                                                  a => a.SAT_PaymentMethod,
                                                                  a => a.SAT_WayToPay,
                                                                  a => a.SAT_UseCFDI,
                                                                  a => a.Company,
                                                                  a=>a.Company.SAT_TaxRegime,
                                                                  a => a.Customer,
                                                                  a => a.CFDI_InvoiceItem.Select(s => s.Article)
                                                                  );

                if (dataCreditNote == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataCreditNote.Cat_CompanyId_FK;

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                ///Facturas relacionadas
                ///
               
                

                Stamped timbre = new Stamped();

                if (dataCreditNote.InvoiceRelationNC.Any(a => a.InvoiceId_AP != null))
                {
                    var cfdiRelacionado = dataCreditNote.InvoiceRelationNC.Select(a => new ComprobanteCfdiRelacionadosCfdiRelacionado() { UUID = a.Invoice_AP.UUID });
                    ///Facturas relacionadas
                    ///
                    dataTosend.CFDIRelacionados = new CFDIRelacionados();
                    List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                    list.AddRange(cfdiRelacionado);


                    dataTosend.CFDIRelacionados.ListCFDIRelacionado = list;
                    dataTosend.CFDIRelacionados.TipoRelacion = "01";
                }




                ///Emisor
                dataTosend.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataCreditNote.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataCreditNote.Company.LegalName
                };
                if (dataCreditNote.Company.SAT_TaxRegime != null)
                    dataTosend.DataEmisor.RegimenFiscal = dataCreditNote.Company.SAT_TaxRegime.Name;


                //receptor
                dataTosend.DataReceptor = new DataReceptor
                {
                    RFC = dataCreditNote.Customer.RFC,
                    UsoCFDI = dataCreditNote.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataCreditNote.Customer.SAT_TaxRegime?.Code,


                };

                //XEXX010101000

                if (dataCreditNote.Customer.Foreign)
                    dataTosend.DataReceptor.RFC = "XEXX010101000";
                else
                    dataTosend.DataReceptor.RFC = dataCreditNote.Customer.RFC;

                if (dataCreditNote.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                dataTosend.DataReceptor.RazonSocial = dataCreditNote.Customer.CustomerBillTo.LegalName;
                dataTosend.DataReceptor.DomicioFIscal = dataCreditNote.Customer.CustomerBillTo.PostalCode;
                //data.DataReceptor.UsoCFDI = dataCreditNote.SAT_UseCFDI.Code;// "P01"


                if (dataTosend.DataReceptor.RFC == "XAXX010101000" || dataTosend.DataReceptor.RFC == "XEXX010101000")
                    dataTosend.DataReceptor.DomicioFIscal = dataCreditNote.Company.PostalCode;

                //concepto
                //decimal TasaCouta = CfdiOrigin.IVA;

                decimal TasaCouta = dataCreditNote.IVA;

                if (TasaCouta > 0)
                    TasaCouta /= 100;

                if (dataCreditNote.CFDI_InvoiceItem != null)
                {
                    dataTosend.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            Importe = Tofixed._Tofixed(item.Amount, 2),   //oConcepto.Importe = 10m;
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = item.Quantity,//oConcepto.Cantidad = 1;
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,

                            Descripcion = dataCreditNote.Observations != "" && dataCreditNote.Observations != null ? dataCreditNote.Observations : item.Article.SAT_ProdServ_KeyDescription,//oConcepto.Descripcion = "Un misil para la guerra";
                            ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 2)//oConcepto.ValorUnitario = 10m;
                        };
                        //oConcepto.Descuento = 0.0m;

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _invoiceItemsRepository.Edit(item);



                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                        {
                            Base = Tofixed._Tofixed(item.Amount, 2),
                            TasaOCuota = TasaCouta,
                            TipoFactor = "Tasa",
                            Impuesto = "002",
                            Importe = decimal.Round((item.Amount * TasaCouta), 2)
                        };

                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                        oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                        {
                            Traslados = lstImpuestosTrasladados.ToArray()
                        };


                        lstConceptos.Add(oConcepto);
                    }

                    dataTosend.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                dataTosend.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code,//// "PUE";
                    CondicionesDePago = dataCreditNote.PaymentTerms?.Name
                };


                if (dataCreditNote.Currency.Code != "MXN")
                    dataTosend.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));


                dataTosend.DataComprobante.CodigoPostal = dataCreditNote.Company.PostalCode.ToString();

                dataTosend.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio);
                dataTosend.DataComprobante.FormaPago = dataCreditNote.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                dataTosend.DataComprobante.SubTotal = Tofixed._Tofixed(dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                dataTosend.DataComprobante.Descuento = 0.0m;
                dataTosend.DataComprobante.Moneda = dataCreditNote.Currency.Code;

                dataTosend.DataComprobante.Total = Tofixed._Tofixed(dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

                if (dataCreditNote.Customer.Foreign)
                    dataTosend.DataComprobante.Total = Tofixed._Tofixed(dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                else
                {
                    decimal sub = dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                    decimal impuesto = 0;
                    impuesto = dataTosend.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));
                    dataTosend.DataComprobante.Total = decimal.Round(impuesto + sub, 2);

                }

                dataCreditNote.Total = dataTosend.DataComprobante.Total;
                dataCreditNote.ToPay = dataTosend.DataComprobante.Total;
                dataCreditNote.SubTotal = dataTosend.DataComprobante.SubTotal;

                if (dataCreditNote.SubTotal < dataCreditNote.Total)
                {
                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        item.IVA = decimal.Round((item.Amount * TasaCouta), 2); //Tofixed._Tofixed((item.Amount * CfdiOrigin.IVA), 2);
                        _invoiceItemsRepository.Edit(item);
                    }
                }
                _InvoiceRepository.Edit(dataCreditNote);


                _unitOfWork.Commit();

                string Patxml1 = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                Stamped timbre1 = new Stamped();


                //string UserPAQ = dataCreditNote.Company.UserNamePac;
                //string PassPaq = dataCreditNote.Company.UserPasswordPac;
                string PassSAT = dataCreditNote.Company.PasswordSAT;
                string PathCER = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Cer;
                string PathKEY = dataCreditNote.Cat_CompanyId_FK + @"\" + dataCreditNote.Company.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                if (dataCreditNote.Company.ConfigPACS.Any(a => a.PACId == dataCreditNote.Company.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = dataCreditNote.Company.ConfigPACS.Where(a => a.PACId == dataCreditNote.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = dataCreditNote.Company.UserNamePac;
                    PassPaq = dataCreditNote.Company.UserPasswordPac;
                }

                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    dataTosend,
                    Patxml,
                    Company,
                    dataCreditNote.Folio.ToString(),
                    UserPAQ,
                    PassPaq,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentCfdiVersion,
                    dataCreditNote.Company.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }
        public Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            return Image.FromStream(ms, true);

        }

        private ResponseStamped SendInvoiceCancel(int Id)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                string PathFiles = Path.Combine(Server.MapPath("~/Files/SAT_Files/"), Path.Combine(CurrentCompanyId.ToString(), CurrentCompanyId + ".pfx"));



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


                if (!System.IO.File.Exists(PathFiles))
                {
                    PFX pfx = new PFX();
                    string DirectoryOPenSSL = _ParameterRepository.GetParameter("Admin", "DirectoryOPenSSL");

                    var Response = pfx.GeneratePFX(PathCER, PathKEY, PassSAT, CurrentCompanyId, DirectoryOPenSSL);

                    if (Response.Error)
                        return new ResponseStamped(Response.Msj, Response.Error);
                }
                var CurrenPAc = DtaCompany.CompanySystemAlteration.CurrentPAC;

                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }

                CancelInvoice cancel = new CancelInvoice(); 
                return cancel.Cancel(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC, data.Company.RFC, UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);

            }
            catch
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }
        #endregion

        #region CreditNote POS
        public ActionResult PdfCreditNotePOS(int InvoiceId)
        {
            InvoicePDFPOSVM vm = new InvoicePDFPOSVM();

            CFDI_Invoice data = new CFDI_Invoice();
            string PathTemp = "";
            try
            {
                data = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));

                if (data == null)
                    return RedirectToAction("Index");


                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;
                Patxml += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Egreso/" + data.Folio + "/" + data.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);


                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDFPOSVM(data, _XMlToClassCFDI.GetDataCfdi_33())
                        {
                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDFPOSVM(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                }

                vm.Impuestos = Tofixed._Tofixed(Math.Round(vm.Impuestos, 2, MidpointRounding.ToEven), 2);



                ViewBag.IVA = data.IVA;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, data.Currency.Code == "MXN" ? "pesos" : "", data.Currency.Code);
                }




                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;





            }
            catch
            {
                return RedirectToAction("Index");
            }


            PDFResult builder;
            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "~/Areas/Sales/Views/Invoices/GetPdfInvoicePOS.cshtml", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "~/Areas/Sales/Views/Invoices/GetPdfInvoicePOS.cshtml", vm);



            var pdf = builder.GetPdf();
            System.IO.File.Delete(PathTemp);
            return pdf;



            //return View("GetPdfInvoice",vm);
        }



        #endregion
    }
}