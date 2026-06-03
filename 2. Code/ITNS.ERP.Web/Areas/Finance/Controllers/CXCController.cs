using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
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
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Finance.Cost;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Transactions;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class CXCController : BaseController
    {
        #region Properties
        private Dictionary<string, string> Errors;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _invoiceItemsRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<ExchangeRateHistoric> _ExchangeRateHistoricRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _ComboBoxExtensions;
        protected readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _RepositorySAT_TypeRelation;
        private readonly IEntityBaseRepository<CXCCXPHistory> _CXCCXPHistory;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IDataToSync _IDataToSync;
        #endregion

        #region Constructor
        public CXCController(
             IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> invoiceItemsRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<ExchangeRateHistoric> ExchangeRateHistoricRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SAT_TypeRelation> RepositorySAT_TypeRelation
            , IEntityBaseRepository<CXCCXPHistory> CXCCXPHistory
            , IEntityBaseRepository<Model.PickingList> PickingList
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_Reserved
            , IComboBox ComboBoxExtensions
            , PolicyService IPolicyService
            , IUnitOfWork _iunitOfWork
            , INotificationServices NotificationServices
            , IDataToSync iDataToSync
            ) : base(_iunitOfWork)
        {
            _PickingListRepository = PickingList;
            _Warehouse_ReservedRepository = Warehouse_Reserved;
            _invoiceItemsRepository = invoiceItemsRepository;
            _InvoiceRepository = InvoiceRepository;
            _CustomerRepository = CustomerRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _CompanyRepository = CompanyRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _BankRepository = BankRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _ExchangeRateHistoricRepository = ExchangeRateHistoricRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _NotificationServices = NotificationServices;
            _UserRepository = UserRepository;
            _SaleRepository = SaleRepository;
            _RepositorySAT_TypeRelation = RepositorySAT_TypeRelation;
            _CXCCXPHistory = CXCCXPHistory;
            _IDataToSync = iDataToSync;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {

            CXCFilterVM vm = new CXCFilterVM();
            ICollection<CXCVM> InvoiceVM = new List<CXCVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            try
            {
                foreach (var item in _InvoiceRepository
                    .FindBy(w => (w.Cat_CurrencyId_FK == vm.cmbCurrencyId || vm.cmbCurrencyId == null)
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Cat_CustomerId_FK == vm.cmbCustomerId || vm.cmbCustomerId == null)
                    && (w.InvoiceStatusId_FK == 1 || w.InvoiceStatusId_FK == 6 || w.InvoiceStatusId_FK == 6)).OrderBy(o => o.Folio))

                    vm.CXCVM.Add(new CXCVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo CXC;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionView = "/Finance/CXC/Index";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(CXCFilterVM vm)
        {
            ICollection<CXCVM> InvoiceVM = new List<CXCVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            try
            {

                foreach (var item in _InvoiceRepository
                    .FindBy(w => (w.Cat_CurrencyId_FK == vm.cmbCurrencyId || vm.cmbCurrencyId == null)
                    && (w.Cat_CustomerId_FK == vm.cmbCustomerId || vm.cmbCustomerId == null)
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.InvoiceStatusId_FK == 1 || w.InvoiceStatusId_FK == 6 || w.InvoiceStatusId_FK == 6)).OrderBy(o => o.Folio))

                    vm.CXCVM.Add(new CXCVM(item));
            }
            catch { }
            ViewBag.ActionView = "/Finance/CXC/Index";
            return View(vm);
        }

        public ActionResult Conciliation()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, true);
                ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
                ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Sellers = GetUserByRoleSeller();
            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXC/Conciliation";
            return View(new CXCFilterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Conciliation(CXCFilterVM vm)
        {



            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, true);
            string PrefixInv = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
            string PrefixSale = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Sellers = GetUserByRoleSeller();

            try
            {

                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    vm.cmbSellerId = CurrentUserId;


                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                      (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value) &&
                                      (a.InvoiceStatusId_FK == vm.StatusInvoiceCC || vm.StatusInvoiceCC == null) &&
                                      (a.Created_Date >= vm.StartDate && a.Created_Date <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                      (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId) &&
                                      (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                      && (vm.cmbSellerId == null || a.CFDI_InvoiceItem.Any(b => b.SaleItem.Sale.SellerId_FK == vm.cmbSellerId.Value))
                                      ).Include(i=> i.InvoiceRelationOR.Select(s=> s.Invoice_NC))

                                      .OrderByDescending(a => a.Created_Date).ToList();

                foreach (var item in Result)
                    vm.CXCVM.Add(new CXCVM(item));

            }
            catch
            { }

            ViewBag.ActionView = "/Finance/CXC/Conciliation";
            return View(vm);
        }

        public ActionResult TransactionDetail()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/TransactionDetail";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransactionDetail(CXCFilterVM vm)
        {

            ViewBag.ActionMenuUrl = "/Finance/CXC/TransactionDetail";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            try
            {
                //int? cmbSeller = null;
                //if ((User.IsInRole("Ventas") || User.IsInRole("Vendedor")) && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                //    cmbSeller = CurrentUserId;

                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                      (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value) &&
                                    (a.Created_Date >= vm.StartDate && a.Created_Date <= vm.EndDate)
                                    ).OrderBy(a => a.Created_Date).ToList();

                foreach (var item in Result)
                    vm.CXCVM.Add(new CXCVM(item));


            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }

        public ActionResult ConcilationC()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ConcilationC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConcilationC(CXCFilterVM vm)
        {

            ViewBag.ActionMenuUrl = "/Finance/CXC/ConcilationC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, true);

            //if (vm.cmbCurrencyId == null)
            //{
            //    ModelState.AddModelError("cmbCurrencyId", Resource.Required);
            //}
            if (ModelState.IsValid)
            {
                try
                {

                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                         && (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value)
                                         && (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId)
                                         && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                         && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                        .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in Result)
                        vm.CXCVM.Add(new CXCVM(item));

                    ViewBag.Paying = vm.CXCVM.Where(w => w.FolioBankTran != "" && w.FolioBankTran != null).Sum(s => s.AmountER);
                    ViewBag.Pending = vm.CXCVM.Where(w => w.FolioBankTran == "" || w.FolioBankTran == null).Sum(s => s.AmountER);
                }
                catch
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                }
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PayInvoice(CXCFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ConcilationC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPayCXC(true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            ViewBag.Exchange = 0;

            List<CXCVM> Invoices = new List<CXCVM>();
            try
            {

                if (vm.InvoiceList != null)
                {
                    List<string> Invoice = vm.InvoiceList.Split(',').ToList();

                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                        && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                        && Invoice.Contains(a.Id + "")
                                                                        ).OrderByDescending(a => a.Created_Date)
                                                                        .ToList();

                    if (Result.Count() > 0)
                    {
                        ViewBag.Exchange = Result.FirstOrDefault().ExchangeRate == 1 ? 1 : Result.FirstOrDefault().Currency.ExchangeRate;
                    }

                    foreach (var item in Result)
                        Invoices.Add(new CXCVM(item));
                }
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            return View(Invoices);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PayInvoiceSave(List<CXCVM> vm)
        {

            ViewBag.ActionMenuUrl = "/Finance/CXC/ConcilationC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPayCXC(true);
            try
            {

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }

        public ActionResult ReportCXC()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ReportCXC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Seller = _ComboBoxExtensions.GetUserSellers(CurrentCompanyId);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportCXC(CXCFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ReportCXC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Seller = _ComboBoxExtensions.GetUserSellers(CurrentCompanyId);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            try
            {
                List<int> RespondID = new List<int>();
                int? SellerId = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                {
                    RespondID = _UserRepository.GetSingle(s => s.Id == CurrentUserId).UserInCharge_Parent.Select(s => s.UserChildId_Fk).ToList();
                    RespondID.Add(CurrentUserId);
                }

                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                        && (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value)
                                                                        && (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value)
                                                                        && (vm.cmbWarehouseId == null || a.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value || a.CFDI_InvoiceItem.Any(n=> n.SaleItem.Sale.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value))
                                                                        && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                        && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                         && (RespondID.Count == 0 || a.CFDI_InvoiceItem.Any(b => RespondID.Contains(b.SaleItem.Sale.SellerId_FK.Value)))
                                                                        ).OrderByDescending(a => a.Created_Date).ToList();

                foreach (var item in Result)
                    vm.CXCVM.Add(new CXCVM(item));

                if (! _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, I => I.CompanySystemAlteration).CompanySystemAlteration.Branch)
                {

                    List<CFDI_Invoice> ResultNC = _InvoiceRepository.GetInvoiceCreditNoteClient(null, CurrentCompanyId).Where(a =>
                                            (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value) &&
                                            (vm.cmbWarehouseId == null || a.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value) &&
                                            (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value))
                        .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in ResultNC)
                    {
                        CXCVM c = new CXCVM(item);
                        c.Amount = c.Amount * -1;
                        c.AmountER = c.AmountER * -1;
                        vm.CXCVMNC.Add(c);
                    }
                }


                var Advanceinv = _InvoiceRepository.GetInvoiceAdvance(vm.cmbCustomerId, CurrentCompanyId)
                    .Where(w => w.InvoiceStatusId_FK == 5 &&
                    (vm.cmbWarehouseId == null || w.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value));

                foreach (var item in Advanceinv)
                {
                    CXCVM c = new CXCVM(item);
                    c.Amount = c.Amount * -1;
                    c.AmountER = c.AmountER * -1;
                    c.ToPay = c.ToPay * -1;
                    vm.CXCVMADV.Add(c);
                }

                if (vm.cmbSellerId != null)
                {
                    vm.CXCVM = vm.CXCVM.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                    vm.CXCVMNC = vm.CXCVMNC.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                    vm.CXCVMADV = vm.CXCVMNC.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                }

                switch (vm.Intime)
                {
                    case 2:
                        vm.CXCVM = vm.CXCVM.Where(w => w.PaymentDaysActual >= 0).ToList();
                        break;
                    case 3:
                        vm.CXCVM = vm.CXCVM.Where(w => w.PaymentDaysActual < 0).ToList();
                        break;
                }
                vm.Customer.AddRange(vm.CXCVM.Select(s=> s.Customer));
                vm.Customer.AddRange(vm.CXCVMNC.Select(s => s.Customer));
                vm.Customer.AddRange(vm.CXCVMADV.Select(s => s.Customer));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }

         
        public ActionResult GetExcelReportCXC(CXCFilterVM vm)
        {
             
            try
            {
                List<int> RespondID = new List<int>();
                int? SellerId = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                {
                    RespondID = _UserRepository.GetSingle(s => s.Id == CurrentUserId).UserInCharge_Parent.Select(s => s.UserChildId_Fk).ToList();
                    RespondID.Add(CurrentUserId);
                }

                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                        && (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value)
                                                                        && (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value)
                                                                        && (vm.cmbWarehouseId == null || a.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value || a.CFDI_InvoiceItem.Any(n => n.SaleItem.Sale.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value))
                                                                        && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                        && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                         && (RespondID.Count == 0 || a.CFDI_InvoiceItem.Any(b => RespondID.Contains(b.SaleItem.Sale.SellerId_FK.Value)))
                                                                        ).OrderByDescending(a => a.Created_Date).ToList();

                foreach (var item in Result)
                    vm.CXCVM.Add(new CXCVM(item));

                if (!_CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, I => I.CompanySystemAlteration).CompanySystemAlteration.Branch)
                {

                    List<CFDI_Invoice> ResultNC = _InvoiceRepository.GetInvoiceCreditNoteClient(null, CurrentCompanyId).Where(a =>
                                            (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value) &&
                                            (vm.cmbWarehouseId == null || a.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value) &&
                                            (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value))
                        .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in ResultNC)
                    {
                        CXCVM c = new CXCVM(item);
                        c.Amount = c.Amount * -1;
                        c.AmountER = c.AmountER * -1;
                        vm.CXCVMNC.Add(c);
                    }
                }


                var Advanceinv = _InvoiceRepository.GetInvoiceAdvance(vm.cmbCustomerId, CurrentCompanyId)
                    .Where(w => w.InvoiceStatusId_FK == 5 &&
                    (vm.cmbWarehouseId == null || w.WHS_WarehouseId_FK == vm.cmbWarehouseId.Value));

                foreach (var item in Advanceinv)
                {
                    CXCVM c = new CXCVM(item);
                    c.Amount = c.Amount * -1;
                    c.AmountER = c.AmountER * -1;
                    c.ToPay = c.ToPay * -1;
                    vm.CXCVMADV.Add(c);
                }

                if (vm.cmbSellerId != null)
                {
                    vm.CXCVM = vm.CXCVM.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                    vm.CXCVMNC = vm.CXCVMNC.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                    vm.CXCVMADV = vm.CXCVMNC.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                }

                switch (vm.Intime)
                {
                    case 2:
                        vm.CXCVM = vm.CXCVM.Where(w => w.PaymentDaysActual >= 0).ToList();
                        break;
                    case 3:
                        vm.CXCVM = vm.CXCVM.Where(w => w.PaymentDaysActual < 0).ToList();
                        break;
                }
                vm.Customer.AddRange(vm.CXCVM.Select(s => s.Customer));
                vm.Customer.AddRange(vm.CXCVMNC.Select(s => s.Customer));
                vm.Customer.AddRange(vm.CXCVMADV.Select(s => s.Customer));


                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(Resource.Invoice, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.Remarks, typeof(string));
                DT.Columns.Add(Resource.ShipTo, typeof(string));
                DT.Columns.Add(Resource.SaleOrder, typeof(string));
                DT.Columns.Add(Resource.PaymentDays, typeof(string));
                DT.Columns.Add(Resource.BillingDate, typeof(DateTime));
                DT.Columns.Add(Resource.CollectionDate, typeof(DateTime));
                DT.Columns.Add(Resource.DaysOutstanding, typeof(int)); 
                DT.Columns.Add(Resource.Amount, typeof(decimal));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.Value, typeof(decimal));
                DT.Columns.Add(Resource.Aware, typeof(decimal));
                DT.Columns.Add("30 " +Resource.Days, typeof(decimal));
                DT.Columns.Add("60 " + Resource.Days, typeof(decimal));
                DT.Columns.Add("90 " + Resource.Days, typeof(decimal));
                DT.Columns.Add("% " + Resource.UsedCredit, typeof(decimal));
                DT.Columns.Add("% " + Resource.PastDuePortfolio, typeof(decimal));



                foreach (var client in vm.Customer.Distinct())
                { 
                    foreach (var item in vm.CXCVM.Where(w => w.Customer == client))
                    {
                        DT.Rows.Add(
                            client,
                            item.FolioInvoice,
                            item.Warehouse,
                            item.Seller,
                            item.Observation,
                            item.ShipTo,
                            item.SaleFolio,
                            item.PaymentDays,
                            item.PaymentDate,
                            item.LimitPaymentDate,
                            item.PaymentDaysActual,
                            item.Amount,
                            item.Currency,
                            item.ExchangeRate,
                            item.Amount * item.ExchangeRate,
                            item.PaymentDaysActual >= 0 ? item.Amount * item.ExchangeRate : 0,
                            item.PaymentDaysActual < 0 && item.PaymentDaysActual >= -30 ? item.Amount * item.ExchangeRate :0,
                            item.PaymentDaysActual < -30 && item.PaymentDaysActual >= -60 ? item.Amount * item.ExchangeRate : 0,
                            item.PaymentDaysActual < -60 ? item.Amount * item.ExchangeRate : 0,
                            item.CreditLimit != null && item.CreditLimit != 0 && item.CreditLimit > 1 ? vm.CXCVM.Where(a => a.Customer == client).Sum(b => b.Amount) / item.CreditLimit : 0,
                            item.CreditLimit
                            ) ;
                    }
                }

                        string FileName = string.Format("{0} {1}", Resource.Inventory, Resource.Detail);
                byte[] FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch (Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult ReportWeek()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ReportWeek";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportWeek(CXCFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ReportWeek";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            try
            {
                int? SellerId = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;


                DateTime ToDay = DateTime.Now;

                DateTime Monday = getMonday(ToDay);
                DateTime Sunday = getSunday(ToDay);
                for (int i = 1; i < 5; i++)
                {
                    DateWeek DW = new DateWeek();
                    switch (i)
                    {
                        case 1:
                            DW.position = 1;
                            vm.week1 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                        case 2:
                            DW.position = 2;
                            vm.week2 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                        case 3:
                            DW.position = 3;
                            vm.week3 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                        case 4:
                            DW.position = 4;
                            vm.week4 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                    }
                    DW.Monday = Monday;
                    DW.Sunday = Sunday;
                    Monday = Sunday.AddDays(1);
                    Sunday = Monday.AddDays(6);
                    vm.DateWeek.Add(DW);
                }

                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value)
                                                                        && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                        && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                        && (SellerId == null || a.CFDI_InvoiceItem.Any(b => b.SaleItem.Sale.SellerId_FK == SellerId))
                                                                        )
                                                                        .OrderByDescending(a => a.Created_Date).ToList();

                foreach (var item in Result)
                {
                    CXCVM c = new CXCVM(item);

                    if (c.LimitPaymentDate.Date > vm.DateWeek.Max(w => w.Sunday.Date))
                    {
                        c.position = 5;
                    }
                    else
                    {
                        var week = vm.DateWeek.FirstOrDefault(w =>
                            c.LimitPaymentDate.Date >= w.Monday.Date && c.LimitPaymentDate.Date <= w.Sunday.Date);

                        c.position = week != null ? week.position : 0;
                    }

                    vm.CXCVM.Add(c);
                }


                List<CFDI_Invoice> ResultNC = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId.Value)
                                                                        && (a.Cat_TypeInvoiceId_FK == 2 || a.Cat_TypeInvoiceId_FK == 3)
                                                                        && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                                        && a.InvoiceRelationNC.Any(s => s.InvoiceId_AP == null)
                                                                        )
                                                                        .OrderByDescending(a => a.Created_Date).ToList();


                foreach (var item in ResultNC)
                {
                    CXCVM c = new CXCVM(item);
                    c.Amount = c.Amount * -1;
                    c.AmountER = c.AmountER * -1;
                    c.position = vm.DateWeek.Where(w => c.LimitPaymentDate >= w.Monday && c.LimitPaymentDate <= w.Sunday).Count() != 0 ? vm.DateWeek.Single(w => c.LimitPaymentDate >= w.Monday && c.LimitPaymentDate <= w.Sunday).position : 0;
                    vm.CXCVMNC.Add(c);
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(vm);
        }

        public ActionResult Factoring()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/Factoring";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomerFac(CurrentCompanyId, true);
            ViewBag.Provider = _ComboBoxExtensions.GetProviderFac(CurrentCompanyId, true);
            try
            {

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Factoring(CXCFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/Factoring";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomerFac(CurrentCompanyId, true);
            ViewBag.Provider = _ComboBoxExtensions.GetProviderFac(CurrentCompanyId, true);

            int newInvoiceId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            if (vm.InvoiceList != null)
            {
                List<string> Invoice = vm.InvoiceList.Split(',').ToList();
                try
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        var dataInvoiceLocal = _PPInvoiceRepository.GetSingle(
                                                   a => a.Id == vm.cmbProviderFacId.Value
                                                   , a => a.PPFactoring
                                                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice)
                                                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.Customer)
                                                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.SAT_WayToPay)
                                                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.TransactionInvoice.Select(b => b.BankTransaction.Bank.Currency))
                                                   , a => a.Company
                                                   );

                        foreach (var ppinv in Invoice)
                        {
                            int idInv = Convert.ToInt32(ppinv);
                            CFDI_Invoice INV = _InvoiceRepository.GetSingle(s => s.Id == idInv);
                            PPInvoice PPINV = _PPInvoiceRepository.GetSingle(s => s.Id == vm.cmbProviderFacId.Value);
                            PPFactoring PPF = new PPFactoring();
                            PPF.Amount = INV.ToPay;
                            PPF.CFDI_InvoiceId_FK = INV.Id;
                            PPF.PP_InvoiceId_FK = vm.cmbProviderFacId.Value;
                            INV.ToPay = 0;
                            INV.InvoiceStatusId_FK = 11;

                            PPINV.PPFactoring.Add(PPF);
                            _InvoiceRepository.Edit(INV);
                            _PPInvoiceRepository.Edit(PPINV);
                            _unitOfWork.Commit();
                        }

                        BankTransaction NewBT = new BankTransaction();
                        NewBT = dataInvoiceLocal.PPFactoring.Select(s => s.CFDI_Invoice.TransactionInvoice.Select(SI => SI.BankTransaction)).FirstOrDefault().FirstOrDefault();

                        CFDI_Invoice NewInvoice = new CFDI_Invoice();
                        NewInvoice.CurrentCfdiVersion = CurrentCfdiVersion;
                        NewInvoice.NewCP(NewBT, CurrentUserId, 0, 0);
                        NewInvoice.Cat_SAT_WayToPayId_FK = 1;
                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                        NewInvoice.Folio = Folio;
                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                        _InvoiceRepository.Add(NewInvoice);
                        _unitOfWork.Commit();
                        foreach (var BTL in dataInvoiceLocal.PPFactoring.Select(s => s.CFDI_Invoice.TransactionInvoice.Select(SI => SI.BankTransaction)))
                        {
                            foreach (var BT in BTL)
                            {
                                BT.CFDI_InvoiceId_FK = NewInvoice.Id;
                                _BankTransactionRepository.Edit(BT);
                                _unitOfWork.Commit();
                            }
                        }

                        ResponseStamped stamped = SendInvoicePackFac(vm.cmbProviderFacId.Value);

                        if (!stamped.Error)
                        {
                            newInvoiceId = NewInvoice.Id;
                            var Invoicev = _InvoiceRepository.FindBy(a => a.Id == newInvoiceId).FirstOrDefault();

                            if (Invoicev != null)
                            {
                                /*
                                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathTemp = Patxml;


                                Patxml += "/" + Invoicev.Cat_CompanyId_FK + "/Pago/" + Invoicev.Folio + "/" + Invoicev.Folio + "_Timbrado.xml";
                                comprobante = timbre.XMlToClassSAT(Patxml);

                                string uuid = comprobante.TimbreFiscalDigital.UUID;
                                */
                                string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                string PathXml = Path.Combine(PathSystem, Invoicev.Cat_CompanyId_FK.ToString(), "Pago", Invoicev.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoicev.Folio));


                                string uuid = new XMlToClassCFDI(Invoicev.CurrentCfdiVersion, PathXml).Get_UUID();

                                if (uuid != "")
                                {
                                    Invoicev.UUID = uuid;
                                    _InvoiceRepository.Edit(Invoicev);
                                    _unitOfWork.Commit();
                                }

                            }
                            scope.Complete();
                        }
                        else
                            ModelState.AddModelError("Gral", stamped.Msj);
                    }
                }
                catch
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                }

            }

            return View(vm);
        }

        public ActionResult CXCProfitAndLoss()
        {
            ViewBag.MenuActionUrl = "Finance/CXC/CXCProfitAndLoss";
            ICollection<CXCProfitAndLossVM> Result = new List<CXCProfitAndLossVM>();

            try
            {
                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now.AddMonths(2);

                foreach (var item in _BankTransactionRepository.GetProfitAndLost(DateStart, DateEnd, null, CurrentCompanyId))
                {
                    if (item.TransactionInvoice.Count() > 0)
                    {
                        foreach (var i in item.TransactionInvoice)
                        {
                            Result.Add(new CXCProfitAndLossVM(i));
                        }
                    }
                }

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CXCProfitAndLoss(DateTime DateStart, DateTime DateEnd, int? CustomerId)
        {
            ViewBag.MenuActionUrl = "Finance/CXC/CXCProfitAndLoss";
            ICollection<CXCProfitAndLossVM> Result = new List<CXCProfitAndLossVM>();

            try
            {
                foreach (var item in _BankTransactionRepository.GetProfitAndLost(DateStart, DateEnd, CustomerId, CurrentCompanyId))
                {
                    if (item.TransactionInvoice.Count() > 0)
                    {
                        foreach (var i in item.TransactionInvoice)
                        {
                            Result.Add(new CXCProfitAndLossVM(i));
                        }
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            return View(Result);
        }

        public ActionResult CustomerTransactionDetail()
        {
            ViewBag.MenuActionUrl = "Finance/CXC/CustomerTransactionDetail";
            CXCFilterVM VM = new CXCFilterVM();
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            return View(VM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CustomerTransactionDetail(CXCFilterVM vm)
        {
            ViewBag.MenuActionUrl = "Finance/CXC/CustomerTransactionDetail";

            try
            {
                var VerifySO = _SaleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                && (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId)
                && (a.Created_Date >= vm.StartDate && a.Created_Date <= vm.EndDate)
                && (a.SaleItem.FirstOrDefault().CFDI_InvoiceItem.Count() == 0 ||
                   (a.SaleItem.Sum(s => s.Quantity) - a.SaleItem.Sum(s => s.CFDI_InvoiceItem.Sum(ins => ins.Quantity)) > 10))
                && a.SA_StatusId_FK != 1
                && a.SA_StatusId_FK != 3
                && a.SA_StatusId_FK != 7
                );

                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                && (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId)
                && (a.Created_Date >= vm.StartDate && a.Created_Date <= vm.EndDate)
                ).ToList();


                List<BankTransaction> ResultBK = _BankTransactionRepository.FindBy(a => a.Bank.Cat_CompanyId_FK == CurrentCompanyId
                && (vm.cmbCustomerId == null || a.TransactionInvoice.Any(aw => aw.Invoice.Cat_CustomerId_FK == vm.cmbCustomerId))
                && a.CFDI_InvoiceId_FK == null
                && a.Deposit != 0
                && a.TransactionInvoice.Count != 0
                && (a.Date_Bank >= vm.StartDate && a.Date_Bank <= vm.EndDate)
                ).ToList();

                foreach (var item in Result)
                {
                    vm.CXCVM.Add(new CXCVM(item));
                }

                foreach (var item in ResultBK)
                {
                    vm.CXCVM.Add(new CXCVM(item));
                }

                foreach (var item in VerifySO)
                {
                    vm.CXCVM.Add(new CXCVM(item));
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            return View(vm);
        }


        public ActionResult HistoricsCXC()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ReportCXC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Seller = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HistoricsCXC(CXCFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXC/ReportCXC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Seller = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            try
            {
                int? SellerId = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                List<CXCCXPHistory> Result = _CXCCXPHistory.GetAll().Where(w => w.Created_Date == vm.StartDate && w.CFDI_Invoice != null).Where(a => a.CFDI_Invoice.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                             (vm.cmbCustomerId == null || a.CFDI_Invoice.Cat_CustomerId_FK == vm.cmbCustomerId.Value) &&
                                                                              (SellerId == null || a.CFDI_Invoice.CFDI_InvoiceItem.Any(b => b.SaleItem.Sale.SellerId_FK == SellerId))
                                                                        ).OrderByDescending(a => a.CFDI_Invoice.Created_Date).ToList();

                foreach (var item in Result)
                    vm.CXCVM.Add(new CXCVM(item));


                if (vm.cmbSellerId != null)
                {
                    vm.CXCVM = vm.CXCVM.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                    vm.CXCVMNC = vm.CXCVMNC.Where(w => w.SellerId == vm.cmbSellerId).ToList();
                }

                switch (vm.Intime)
                {
                    case 2:
                        vm.CXCVM = vm.CXCVM.Where(w => w.PaymentDaysActual >= 0).ToList();
                        break;
                    case 3:
                        vm.CXCVM = vm.CXCVM.Where(w => w.PaymentDaysActual < 0).ToList();
                        break;
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }

        #region Pasar a Pagadas


        public ActionResult PenddingToPay()
        {
            //ViewBag.ActionMenuUrl = "/Finance/CXC/ConcilationC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            CXCFilterVM vm = new CXCFilterVM();

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PenddingToPay(CXCFilterVM vm)
        {

            //ViewBag.ActionMenuUrl = "/Finance/CXC/ConcilationC";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, true);

            if (vm.cmbCurrencyId == null)
            {
                ModelState.AddModelError("cmbCurrencyId", Resource.Required);
            }
            if (ModelState.IsValid)
            {
                try
                {

                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                         && (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value)
                                         && (vm.cmbCustomerId == null || a.Cat_CustomerId_FK == vm.cmbCustomerId)
                                         && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                         && (a.InvoiceStatusId_FK == 6)
                                           && a.ToPay < 1)
                                        .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in Result)
                        vm.CXCVM.Add(new CXCVM(item));

                    ViewBag.Paying = vm.CXCVM.Where(w => w.FolioBankTran != "" && w.FolioBankTran != null).Sum(s => s.AmountER);
                    ViewBag.Pending = vm.CXCVM.Where(w => w.FolioBankTran == "" || w.FolioBankTran == null).Sum(s => s.AmountER);
                }
                catch
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                }
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePenddingToPay(List<int> InvoiceList)
        {
            try
            {

                List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                     && InvoiceList.Contains(a.Id)
                                     && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                     && a.InvoiceStatusId_FK == 6
                                     && a.ToPay < 1)
                                    .OrderByDescending(a => a.Created_Date).ToList();

                foreach (var item in Result)
                {
                    item.InvoiceStatusId_FK = 5;
                    //item.Paid += item.ToPay;
                    item.ToPay = 0;
                }
                _unitOfWork.Commit();
            }
            catch
            {
                return Json(0);
            }

            return Json(1);
        }

        #endregion
        #endregion

        #region Ajax

        #region Get
        public ActionResult GetBanks()
        {
            List<SelectListItem> BankList = new List<SelectListItem>();
            try
            {
                BankList = _BankRepository.FindBy(f => f.Active == true && !f.Is_PettyCash
                                                           && f.Cat_CompanyId_FK == CurrentCompanyId).OrderBy(o => o.Orderby)
                                               .Select(s =>
                                               new SelectListItem
                                               {
                                                   Text = s.Name + " | $" + s.Balance,
                                                   Value = s.Id + ""
                                               }
                                               ).ToList();
            }
            catch { }
            return Json(BankList);
        }

        public ActionResult GetAdvance(InvoceAdvanceVM Com)
        {
            decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
            decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
            ViewBag.Confirmet = false;
            List<InvoiceVM> Advance = new List<InvoiceVM>();
            try
            {
                var Advanceinv = _InvoiceRepository.GetInvoiceAdvance(Com.CustomerId, CurrentCompanyId).Where(w => w.InvoiceStatusId_FK != 9);
                foreach (var i in Advanceinv)
                {
                    Advance.Add(new InvoiceVM(i, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList)));
                }
            }
            catch
            { }

            return Json(Advance);
        }

        public ActionResult GetCreditNote(InvoceAdvanceVM Com)
        {
            decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
            decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
            ViewBag.Confirmet = false;
            List<InvoiceVM> Advance = new List<InvoiceVM>();
            try
            {
                var Advanceinv = _InvoiceRepository.GetInvoiceCreditNoteClient(Com.CustomerId, CurrentCompanyId);
                foreach (var i in Advanceinv)
                {
                    Advance.Add(new InvoiceVM(i, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList)));
                }
            }
            catch
            { }

            return Json(Advance);
        }

        public ActionResult GetBankTansaction(int CurrencyId)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                List<BankTransaction> BK = _BankTransactionRepository.FindBy(f => f.Bank.Cat_CurrencyId_FK == CurrencyId
                                                        && f.Bank.Active == true
                                                        && f.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                                        && f.Bank.Cat_CurrencyId_FK == CurrencyId
                                                        && f.Deposit != 0
                                                        && f.TransactionInvoice.Sum(s => s.Amount) < f.Deposit
                                                        ).ToList();
                foreach (var bt in BK)
                {
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }

                List<BankTransaction> BKNew = _BankTransactionRepository.FindBy(f => f.Bank.Cat_CurrencyId_FK == CurrencyId
                                                          && f.Bank.Active == true
                                                          && f.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                                          && f.Bank.Cat_CurrencyId_FK == CurrencyId
                                                          && f.Deposit != 0
                                                          && f.TransactionInvoice.Count == 0
                                                          ).ToList();

                foreach (var bt in BKNew)
                {
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }
            }
            catch { }
            return Json(BankTran);
        }
        #endregion

        #region Concilacion
        [HttpPost]
        public ActionResult ConcilationInvoiceClient(BankTransactionVM BKT, List<CXCVM> Invoices, int WayToPayId)
        {
            StringBuilder errors;
            BankTransaction NewBT = new BankTransaction();
            int NewBTId = 0;
            int newInvoiceId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            string Period = _ParameterRepository.GetParameter("SyncPOL", "Period");
            List<int> InvoiceId = new List<int>();
            try
            {
                var dataInvoiceLocal = default(BankTransaction);
                if (WayToPayId == 0)
                    ModelState.AddModelError("WayToPayId", Resource.Required);


                if (Period == "1")
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(BKT.DateBank) < StartDate)
                        ModelState.AddModelError("DateBank", Resource.ErrorPeriod);
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    Model.Bank BK = _BankRepository.GetSingle(s => s.Id == BKT.BankId);
                    InvoiceId = Invoices.Select(si => si.InvoiceId).ToList();
                    List<CFDI_Invoice> Invoice = _InvoiceRepository.FindBy(s => InvoiceId.Contains(s.Id)).ToList();
                    if (Invoice.Select(s => s.Cat_CurrencyId_FK).Distinct().Count() == 1)
                    {
                        if (BK.Currency.ExchangeRate != 1 || Invoice.Any(s => s.Currency.ExchangeRate != 1))
                        {
                            if (BKT.ExchangeRate <= 1)
                                ModelState.AddModelError("ExchangeRate", Resource.Required);
                        }
                    }

                    if (ModelState.IsValid)
                    {
                        decimal DepositBK = 0, DepositIN = 0;
                        if (Invoice.Any(s => s.Cat_CurrencyId_FK == BK.Cat_CurrencyId_FK))
                        {
                            DepositBK = BKT.Deposit.Value;
                            DepositIN = BKT.Deposit.Value;
                        }
                        else if (BK.Currency.ExchangeRate == 1)
                        {
                            DepositBK = BKT.Deposit.Value * BKT.ExchangeRate;
                            DepositIN = BKT.Deposit.Value;
                        }
                        else
                        {
                            DepositIN = BKT.Deposit.Value;
                            DepositBK = BKT.Deposit.Value / BKT.ExchangeRate;
                        }

                        NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        BK.Balance = BK.Balance + decimal.Round(DepositBK, 2);
                        BKT.Withdraw = 0;
                        BKT.Deposit = DepositBK;
                        NewBT.UpdateBankTransaction(BKT, CurrentUserId, true);
                        NewBT.Cat_AccountId_FK = null;
                        NewBT.ExchangeRate = BKT.ExchangeRate <= 0 ? 1 : BKT.ExchangeRate;
                        NewBT.Balance = BK.Balance;
                        BK.BankTransaction.Add(NewBT);
                        _BankRepository.Edit(BK);
                        _unitOfWork.Commit();

                        if (Invoice.Select(s => s.Cat_CurrencyId_FK).Distinct().Count() > 1)
                        {
                            decimal MXN = Invoices.Where(w => w.CurrencyId == BK.Cat_CurrencyId_FK).Sum(s => s.ToPay);

                            decimal USD = Invoices.Where(w => w.CurrencyId != BK.Cat_CurrencyId_FK).Sum(s => s.ToPay);

                            decimal TC = decimal.Round((DepositBK - MXN) / USD,6);

                            foreach (var inv in Invoice)
                            {
                                decimal SelectTP = Invoices.Single(s => s.InvoiceId == inv.Id).ToPay;
                                CFDI_TransactionInvoice Tinv = new CFDI_TransactionInvoice
                                {
                                    Bk_BankTransactionId_FK = NewBT.Id,
                                    CFDI_InvoiceId_FK = inv.Id,
                                    ExchangeRate = NewBT.ExchangeRate <= 0 ? 1 : BK.Cat_CurrencyId_FK == inv.Cat_CurrencyId_FK? NewBT.ExchangeRate.Value : TC ,
                                    Amount = SelectTP
                                };
                                Tinv.ToPay = inv.ToPay - SelectTP;
                                if (Tinv.ToPay < 0)
                                    Tinv.ToPay = 0;

                                inv.TransactionInvoice.Add(Tinv);

                                inv.ToPay = inv.ToPay - SelectTP;

                                if (inv.ToPay < 0)
                                    inv.ToPay = 0;

                                inv.InvoiceStatusId_FK = inv.ToPay == 0 ? 5 : 6;
                                inv.Modified_Date = DateTime.Now;
                                inv.Modified_User = CurrentUserId;
                                 
                                if (inv.Customer.CreditLimit)
                                {
                                    inv.Customer.CreditUsed -= (Tinv.Amount * Tinv.ExchangeRate);
                                    inv.Customer.CreditUsed = inv.Customer.CreditUsed < 0 ? 0 : inv.Customer.CreditUsed; 
                                }


                                if (inv.Customer.Company.CompanySystemAlteration.Branch &&
                                    inv.SA_POSInvoice.Count() == 0 && inv.SA_POSPayJoyBalance.Count() == 0 &&
                                    inv.SA_POSPJB_PACommission.Count() == 0 && inv.SA_POSPJB_POCommission.Count() == 0 &&
                                    inv.PaymentTerms?.Days == 0 &&
                                    inv.CFDI_InvoiceItem.Any(a => a.Pil_PickingItemId_FK != null))

                                {
                                    foreach (var item in inv.CFDI_InvoiceItem)
                                    {
                                        var invoy = _PickingListRepository.GetSingle(a => a.Id == item.PickingListItem.Pil_PickingListId_FK);

                                        invoy.Invoiced = true;

                                        switch (invoy.Sale.Sys_TypeSaleId_FK)
                                        {
                                            case 1:
                                            case 4:
                                                foreach (var piking in invoy.PickingListItem)
                                                {
                                                    piking.Invoiced = true;
                                                    foreach (var loteRe in piking.PickingListItemLot)
                                                    {
                                                        var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                                        if (reservado != null)
                                                        {
                                                            reservado.UpdateWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, inv.Id, CurrentUserId, false, false, inv.Folio);
                                                            _Warehouse_ReservedRepository.Edit(reservado);
                                                        }
                                                    }
                                                }
                                                break;
                                        }
                                        _PickingListRepository.Edit(invoy);
                                    }
                                }
                            }
                        }
                        else
                        { 
                            foreach (var inv in Invoice)
                            {
                                decimal SelectTP = Invoices.Single(s => s.InvoiceId == inv.Id).ToPay;
                                CFDI_TransactionInvoice Tinv = new CFDI_TransactionInvoice
                                {
                                    Bk_BankTransactionId_FK = NewBT.Id,
                                    CFDI_InvoiceId_FK = inv.Id,
                                    ExchangeRate = NewBT.ExchangeRate <= 0 ? 1 : NewBT.ExchangeRate.Value,
                                    Amount = SelectTP
                                };
                                Tinv.ToPay = inv.ToPay - SelectTP;
                                if (Tinv.ToPay < 0)
                                    Tinv.ToPay = 0;

                                inv.TransactionInvoice.Add(Tinv);

                                inv.ToPay = inv.ToPay - SelectTP;

                                if (inv.ToPay < 0)
                                    inv.ToPay = 0;

                                inv.InvoiceStatusId_FK = inv.ToPay == 0 ? 5 : 6;
                                inv.Modified_Date = DateTime.Now;
                                inv.Modified_User = CurrentUserId;

                                //_InvoiceRepository.Edit(inv);

                                if (inv.Customer.CreditLimit)
                                {
                                    inv.Customer.CreditUsed -= (Tinv.Amount * Tinv.ExchangeRate);
                                    inv.Customer.CreditUsed = inv.Customer.CreditUsed < 0 ? 0 : inv.Customer.CreditUsed;
                                    //_CustomerRepository.Edit(inv.Customer);
                                }


                                if (inv.Customer.Company.CompanySystemAlteration.Branch &&
                                    inv.SA_POSInvoice.Count() == 0 && inv.SA_POSPayJoyBalance.Count() == 0 &&
                                    inv.SA_POSPJB_PACommission.Count() == 0 && inv.SA_POSPJB_POCommission.Count() == 0 &&
                                    inv.PaymentTerms?.Days == 0 &&
                                    inv.CFDI_InvoiceItem.Any(a => a.Pil_PickingItemId_FK != null))

                                {
                                    foreach (var item in inv.CFDI_InvoiceItem)
                                    {
                                        var invoy = _PickingListRepository.GetSingle(a => a.Id == item.PickingListItem.Pil_PickingListId_FK);

                                        invoy.Invoiced = true;

                                        switch (invoy.Sale.Sys_TypeSaleId_FK)
                                        {
                                            case 1:
                                            case 4:
                                                foreach (var piking in invoy.PickingListItem)
                                                {
                                                    piking.Invoiced = true;
                                                    foreach (var loteRe in piking.PickingListItemLot)
                                                    {
                                                        var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                                        if (reservado != null)
                                                        {
                                                            reservado.UpdateWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, inv.Id, CurrentUserId, false, false, inv.Folio);
                                                            _Warehouse_ReservedRepository.Edit(reservado);
                                                        }
                                                    }
                                                }
                                                break;
                                        }
                                        _PickingListRepository.Edit(invoy);
                                    }
                                }
                            }
                        }

                        _unitOfWork.Commit();

                        dataInvoiceLocal = _BankTransactionRepository.GetSingle(
                                               a => a.Id == NewBT.Id
                                               , a => a.TransactionInvoice
                                               , a => a.Bank
                                               , a => a.Bank.Company
                                               , a => a.Bank.Currency
                                               , a => a.TransactionInvoice.Select(s => s.Invoice)
                                               , a => a.TransactionInvoice.Select(s => s.Invoice.Customer)
                                               );

                        if (WayToPayId != 22)
                        {
                            if (!dataInvoiceLocal.TransactionInvoice.FirstOrDefault().Invoice.Customer.Factoring)
                            {
                                CFDI_Invoice NewInvoice = new CFDI_Invoice();
                                NewInvoice.NewCP(dataInvoiceLocal, CurrentUserId, NewBT.Folio, 0);
                                NewInvoice.CurrentCfdiVersion = CurrentCfdiVersion;
                                NewInvoice.Cat_SAT_PaymentMethodId_FK = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().Invoice.Cat_SAT_PaymentMethodId_FK;
                                NewInvoice.Cat_SAT_WayToPayId_FK = WayToPayId;
                                int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                                NewInvoice.Folio = Folio;
                                NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                _InvoiceRepository.Add(NewInvoice);
                                _unitOfWork.Commit();

                                dataInvoiceLocal.CFDI_InvoiceId_FK = NewInvoice.Id;
                                _BankTransactionRepository.Edit(dataInvoiceLocal);
                                _unitOfWork.Commit();

                                if (dataInvoiceLocal.TransactionInvoice.FirstOrDefault().Invoice.Company.CompanySystemAlteration.StampedPaymentComplement
                                    && dataInvoiceLocal.TransactionInvoice.Any(b => b.Invoice.SAT_PaymentMethod.Code == "PPD"))
                                {
                                    ResponseStamped stamped = SendInvoicePack(NewBT.Id);

                                    if (!stamped.Error)
                                    {
                                        NewBTId = NewBT.Id;
                                        newInvoiceId = NewInvoice.Id;
                                        var Invoicev = _InvoiceRepository.FindBy(a => a.Id == newInvoiceId).FirstOrDefault();

                                        if (Invoicev != null)
                                        {
                                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                                            string PathXml = Path.Combine(PathSystem, Invoicev.Cat_CompanyId_FK.ToString(), "Pago", Invoicev.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoicev.Folio));

                                            string uuid = new XMlToClassCFDI(Invoicev.CurrentCfdiVersion, PathXml).Get_UUID();

                                            if (uuid != "")
                                            {
                                                Invoicev.UUID = uuid;
                                                _InvoiceRepository.Edit(Invoicev);
                                                _unitOfWork.Commit();
                                            }

                                        }
                                        scope.Complete();
                                    }
                                    else
                                        ModelState.AddModelError("Gral", stamped.Msj);
                                }
                                else
                                {
                                    NewBTId = NewBT.Id;
                                    scope.Complete();
                                }
                            }
                            else
                            {
                                NewBTId = NewBT.Id;
                                _unitOfWork.Commit();
                                scope.Complete();
                            }
                        }
                        else
                        {

                            NewBTId = NewBT.Id;
                            _unitOfWork.Commit();
                            scope.Complete();
                        }
                    }
                }

                if (NewBTId != 0)
                {
                    #region Póliza
                    /*
                     *  Póliza Contable
                     *  
                     *  Parámetros enviados a la función:
                     *  
                     *      Id Compañía
                     *      Cuenta contable Cargo
                     *      Cuenta contable Abono
                     *      Importe total de la póliza en moneda nacional
                     *      Concepto de la póliza
                     *      
                     */

                    Model.Bank BK = _BankRepository.GetSingle(s => s.Id == BKT.BankId);
                    decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;

                    if (Ammount > 0)
                        _IPolicyService.CreatePolicy(190, NewBT.Id, CurrentCompanyId);

                    if (dataInvoiceLocal.TransactionInvoice.Any(b => b.Invoice.SAT_PaymentMethod.Code == "PPD"))
                        SendMailCP(NewBT.Id);

                    InvoiceId.ForEach(a => {
                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, a, CurrentUserId, CurrentCompanyId);
                    });

                    #endregion 
                }
                else
                {
                    Errors = new Dictionary<string, string>();
                    foreach (KeyValuePair<string, ModelState> state in ModelState)
                    {
                        if (state.Value.Errors.Count > 0)
                        {
                            errors = new StringBuilder();
                            foreach (ModelError err in state.Value.Errors)
                            {
                                errors.AppendLine(err.ErrorMessage);
                            }
                            this.Errors.Add(state.Key, errors.ToString());
                        }
                    }
                    return Json(new { success = false, issue = BKT, errors = Errors });
                }
                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false });
            }
        }

        public ActionResult ConcilationInvoiceSelect(int InvoiceId, int BankTransactionId)
        {
            CFDI_Invoice Invoice = _InvoiceRepository.GetSingle(s => s.Id == InvoiceId);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            BankTransaction BankTransaction = _BankTransactionRepository.GetSingle(s => s.Id == BankTransactionId);

            try
            {

                CFDI_TransactionInvoice Tinv = new CFDI_TransactionInvoice();
                Tinv.Bk_BankTransactionId_FK = BankTransaction.Id;
                Tinv.CFDI_InvoiceId_FK = Invoice.Id;
                Tinv.ExchangeRate = Invoice.Currency.ExchangeRate;

                Invoice.TransactionInvoice.Add(Tinv);

                Invoice.ToPay = Invoice.ToPay - (BankTransaction.Bank.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK ? BankTransaction.Deposit : BankTransaction.Deposit / Tinv.ExchangeRate);
                if (Invoice.ToPay < 0)
                    Invoice.ToPay = 0;
                Invoice.InvoiceStatusId_FK = Invoice.ToPay == 0 ? 5 : 6;
                Invoice.Modified_Date = DateTime.Now;
                Invoice.Modified_User = CurrentUserId;

                _InvoiceRepository.Edit(Invoice);
                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult SaveNC(int InvoiceList, int NCList)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    CFDI_Invoice CreditNote = _InvoiceRepository.GetAll().Where(w => w.Id == NCList).FirstOrDefault();
                    CFDI_Invoice Invoice = _InvoiceRepository.GetAll().Where(w => w.Id == InvoiceList).FirstOrDefault();

                    decimal AdvanceTotal = CreditNote.ToPay;
                    decimal ExchangeRate = CreditNote.Currency.ExchangeRate;

                    if (Invoice != null)
                    {

                        CFDI_InvoiceRelation InvoiceRelation = CreditNote.InvoiceRelationNC.FirstOrDefault();
                        if (InvoiceRelation != null)
                        {
                            InvoiceRelation.InvoiceId_AP = Invoice.Id;
                            InvoiceRelation.Modified_Date = DateTime.Now;
                            InvoiceRelation.Modified_User = CurrentUserId;
                            InvoiceRelation.Amount = CreditNote.ToPay >= Invoice.ToPay ? Invoice.ToPay : CreditNote.Total;
                            AdvanceTotal = InvoiceRelation.Amount;
                        }
                        else
                        {
                            CFDI_InvoiceRelation InvoiceRelationNew = new CFDI_InvoiceRelation();
                            InvoiceRelationNew.InvoiceId_AP = Invoice.Id;
                            InvoiceRelationNew.Created_Date = DateTime.Now;
                            InvoiceRelationNew.Created_User = CurrentUserId;
                            InvoiceRelationNew.Amount = CreditNote.ToPay >= Invoice.ToPay ? Invoice.ToPay : CreditNote.Total;
                            CreditNote.InvoiceRelationNC.Add(InvoiceRelationNew);
                            AdvanceTotal = InvoiceRelationNew.Amount;

                        }

                        Invoice.ToPay = Invoice.ToPay - AdvanceTotal;
                        CreditNote.ToPay = CreditNote.ToPay - AdvanceTotal;
                        if (Invoice.ToPay < (decimal)0.06)
                        {
                            Invoice.InvoiceStatusId_FK = 5;
                            Invoice.ToPay = 0;
                        }
                        else
                        {
                            Invoice.InvoiceStatusId_FK = 6;
                        }

                        if (CreditNote.ToPay < (decimal)0.06)
                        {
                            CreditNote.InvoiceStatusId_FK = 7;
                            CreditNote.ToPay = 0;
                        }

                        _InvoiceRepository.Edit(CreditNote);
                        _InvoiceRepository.Edit(Invoice);
                        _unitOfWork.Commit();

                    }
                    scope.Complete();
                }

            }
            catch
            {
                return Json(new { success = false });
            }

            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, InvoiceList, CurrentUserId, CurrentCompanyId);
            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, NCList, CurrentUserId, CurrentCompanyId);
            return Json(new { success = true });
        }
        #endregion

        #region Files

        public ActionResult GetPdfInvoiceId(int Id)
        {



            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();

            //Comprobante comprobante = new Comprobante();
            //string fullPath = "";


            string PathTemp = "";

            try
            { 
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id);

                var dataBk = _BankTransactionRepository.GetSingle(a => a.CFDI_InvoiceId_FK == Id, a => a.Bank.Company, a => a.TransactionInvoice.Select(s => s.Invoice));

                if (data == null)
                    return RedirectToAction("Index");

                /*vm = new InvoicePDF(data)
                {
                    Folio = data.Folio.ToString()
                };*/




                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;


                Patxml += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + ".png";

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

                if (dataBk.TransactionInvoice.Count > 0)
                {
                    vm.InvoiceVM = new List<InvoiceVM>();
                    foreach (var i in dataBk.TransactionInvoice.Select(s => s.Invoice))
                    {
                        InvoiceVM inv = new InvoiceVM(i, dataBk.Bank.Company.CompanyStartFolio.PrefixInvoice, 0)
                        {
                            Total = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Amount,
                            ToPay = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().ToPay,
                            Observations = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Invoice.Observations
                        };
                        vm.InvoiceVM.Add(inv);
                    }
                    vm._InvoicePayVM = new InvoicePayVM
                    {
                        Bank_RFC = dataBk.Bank.Bank_RFC,
                        ExchangeRate = dataBk.TransactionInvoice.First().ExchangeRate,
                        Total = dataBk.Deposit,
                        DateBank = dataBk.Date_Bank.Value.ToShortDateString()
                    };
                }
                vm.Folio = data.Folio.ToString();



                //string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                //string PathTemp = Patxml;


                //Patxml += "/" + dataBk.Bank.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                //PathTemp += "/" + dataBk.Bank.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + ".png";

                //comprobante = timbre.XMlToClassSAT(Patxml);

                //ViewBag.DataXML = comprobante;

                ViewBag.IVA = data.IVA; //_ParameterRepository.GetParameter("Admin", "IVA");
                /*
                vm.CertificationDate = comprobante.Fecha;
                vm.Comprobante = comprobante;
                vm.IssuerCertificate = comprobante.NoCertificado;
                vm.SATcertificate = comprobante.Certificado;
                vm.Currency = data.Currency.Code;*/


                decimal Total = 0, SubTotal = 0, Impuestos = 0;
                /*
                if (comprobante != null)
                {
                    Total += comprobante.Conceptos.Sum(a => a.Importe);
                    SubTotal = Total;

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

                    vm.Folio = comprobante.Folio;
                }*/

                ViewBag.Total = Total;
                ViewBag.SubTotal = SubTotal;
                ViewBag.Impuestos = Impuestos;

                /*
                fullPath = Server.MapPath(PathTemp);
                comprobante.PathTempQR = fullPath;

                if (Impuestos == 0)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                else
                    ViewBag.Numbertxt = NumberToText_ES.Convert(Total, false, "", data.Currency.Code);


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(comprobante.QR);
                img.Save(fullPath);
                ViewBag.IMG = fullPath;

                */
                //vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);
                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                }




                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;


            }
            catch (Exception e)
            {

                return RedirectToAction("Index");
            }
            var builder = new PDFResult(this, "PdfComplement", vm);

            var pdf = builder.GetPdf();



            return pdf;

        }
        public ActionResult DowloadXMLId(int Id)
        {
            try
            {
                var CustomerRequest = _BankTransactionRepository.GetSingle((a => a.CFDI_InvoiceId_FK == Id));
                if (CustomerRequest == null)
                    return null;

                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + CustomerRequest.Bank.Cat_CompanyId_FK + "/Pago/" + CustomerRequest.CFDI_Invoice.Folio + "/" + CustomerRequest.CFDI_Invoice.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);

                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, CustomerRequest.CFDI_Invoice.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        public ActionResult GetPdfInvoice(int Id)
        {



            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();

            //Comprobante comprobante = new Comprobante();
            //string fullPath = "";


            string PathTemp = "";

            try
            {
                var dataBk = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.Bank.Company, a => a.TransactionInvoice.Select(s => s.Invoice));
                var data = _InvoiceRepository.GetSingle(a => a.Id == dataBk.CFDI_InvoiceId_FK);

                if (data == null)
                    return RedirectToAction("Index");

                /*vm = new InvoicePDF(data)
                {
                    Folio = data.Folio.ToString()
                };*/




                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;


                Patxml += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + ".png";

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

                if (dataBk.TransactionInvoice.Count > 0)
                {
                    vm.InvoiceVM = new List<InvoiceVM>();
                    foreach (var i in dataBk.TransactionInvoice.Select(s => s.Invoice))
                    {
                        InvoiceVM inv = new InvoiceVM(i, dataBk.Bank.Company.CompanyStartFolio.PrefixInvoice, 0)
                        {
                            Total = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Amount,
                            ToPay = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().ToPay,
                            Observations = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Invoice.Observations
                        };
                        vm.InvoiceVM.Add(inv);
                    }
                    vm._InvoicePayVM = new InvoicePayVM
                    {
                        Bank_RFC = dataBk.Bank.Bank_RFC,
                        ExchangeRate = dataBk.TransactionInvoice.First().ExchangeRate,
                        Total = dataBk.Deposit,
                        DateBank = dataBk.Date_Bank.Value.ToShortDateString()
                    };
                }
                vm.Folio = data.Folio.ToString();



                //string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                //string PathTemp = Patxml;


                //Patxml += "/" + dataBk.Bank.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                //PathTemp += "/" + dataBk.Bank.Cat_CompanyId_FK + "/Pago/" + vm.Folio + "/" + vm.Folio + ".png";

                //comprobante = timbre.XMlToClassSAT(Patxml);

                //ViewBag.DataXML = comprobante;

                ViewBag.IVA = data.IVA; //_ParameterRepository.GetParameter("Admin", "IVA");
                /*
                vm.CertificationDate = comprobante.Fecha;
                vm.Comprobante = comprobante;
                vm.IssuerCertificate = comprobante.NoCertificado;
                vm.SATcertificate = comprobante.Certificado;
                vm.Currency = data.Currency.Code;*/


                decimal Total = 0, SubTotal = 0, Impuestos = 0;
                /*
                if (comprobante != null)
                {
                    Total += comprobante.Conceptos.Sum(a => a.Importe);
                    SubTotal = Total;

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

                    vm.Folio = comprobante.Folio;
                }*/

                ViewBag.Total = Total;
                ViewBag.SubTotal = SubTotal;
                ViewBag.Impuestos = Impuestos;

                /*
                fullPath = Server.MapPath(PathTemp);
                comprobante.PathTempQR = fullPath;

                if (Impuestos == 0)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(Total, false, "", data.Currency.Code);
                else
                    ViewBag.Numbertxt = NumberToText_ES.Convert(Total, false, "", data.Currency.Code);


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(comprobante.QR);
                img.Save(fullPath);
                ViewBag.IMG = fullPath;

                */
                //vm.Folio = string.Format("{0}{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), data.Folio);
                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                }




                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;


            }
            catch (Exception e)
            {

                return RedirectToAction("Index");
            }
            var builder = new PDFResult(this, "PdfComplement", vm);

            var pdf = builder.GetPdf();



            return pdf;

        }

        public ActionResult DowloadXML(int Id)
        {
            try
            {
                var CustomerRequest = _BankTransactionRepository.GetSingle((a => a.Id == Id));
                if (CustomerRequest == null)
                    return null;

                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePath = DefaulFolder + "/" + CustomerRequest.Bank.Cat_CompanyId_FK + "/Pago/" + CustomerRequest.CFDI_Invoice.Folio + "/" + CustomerRequest.CFDI_Invoice.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePath);

                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, CustomerRequest.CFDI_Invoice.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        #endregion

        #region Cancelations

        [HttpPost]
        public ActionResult GetDataInvoice(int Id)
        {
            try
            {
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id);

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

        ///#checar que hace///
        [HttpPost]
        public ActionResult CancelCFDI(int Id, string Observations)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return Json(new ResponseStamped("No existen datos", true));



                var cancelado = SendInvoiceCancel(Id);

                if (!cancelado.Error)
                {
                    if (cancelado.Msj == "9")
                    {
                        data.InvoiceStatusId_FK = 9;
                    }
                    else
                    {
                        data.InvoiceStatusId_FK = 8;
                        data.StatusCancelPolicy = false;

                    }

                    data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.Comments + " " + Resource.CancellationComments, Observations);
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    _unitOfWork.Commit();
                }

                return Json(cancelado);
            }
            catch
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetTC(DateTime Date, int CurrencyId)
        {
            try
            {
                if (CurrencyId != 1)
                {
                    Model.ExchangeRateHistoric EX = _CurrencyRepository.GetSingle(s => s.Id == CurrencyId).ExchangeRateHistoric.Single(w => w.Created_Date == Date);
                    return Json(EX.ExchangeRate);
                }

            }
            catch { }
            return Json(1);
        }
        #endregion

        #region Factoring
        public ActionResult GetInvoices(int? ProviderId)
        {
            List<SelectListItem> InvoiceList = new List<SelectListItem>();
            try
            {
                if (ProviderId != null)
                {
                    InvoiceList = _PPInvoiceRepository.FindBy(f => f.Cat_ProviderId_FK == ProviderId.Value
                                                               && f.PPFactoring.Sum(s => s.Amount) != f.Amount)
                                                   .Select(s =>
                                                   new SelectListItem
                                                   {
                                                       Text = s.InvoiceFolio + " | $" + s.Amount,
                                                       Value = s.Id + ""
                                                   }
                                                   ).ToList();
                }

            }
            catch (Exception e)
            { }
            return Json(InvoiceList);
        }

        public ActionResult GetClientInvoices(int? CustomerId)
        {
            List<CXCVM> InvoiceList = new List<CXCVM>();
            try
            {
                if (CustomerId != null)
                {
                    foreach (var item in _InvoiceRepository.FindBy(f => f.Cat_CustomerId_FK == CustomerId.Value && f.InvoiceStatusId_FK == 6).ToList())
                    {
                        InvoiceList.Add(new CXCVM(item));
                    }
                }

            }
            catch (Exception e)
            { }
            return Json(InvoiceList);
        }
        #endregion

        #endregion

        #region Private
        private ResponseStamped SendInvoicePack(int Id)
        {
            try
            {

                int Company = 0;
                string FolioInvoice = "";
                RingingData data = new RingingData();

                var dataInvoiceLocal = _BankTransactionRepository.GetSingle(
                   a => a.Id == Id
                   , a => a.TransactionInvoice//.Where(b=>b.Invoice.SAT_PaymentMethod.Code=="PPD")
                   , a => a.Bank
                   , a => a.Bank.Company
                   , a => a.Bank.Company.SAT_TaxRegime
                   , a => a.Bank.Currency
                   , a => a.TransactionInvoice.Select(s => s.Invoice)
                   , a => a.TransactionInvoice.Select(s => s.Invoice.Customer)
                   , a => a.CFDI_Invoice
                   , a => a.CFDI_Invoice.SAT_WayToPay
                   );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataInvoiceLocal.Bank.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.CFDI_Invoice.Folio.ToString();

                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataInvoiceLocal.Bank.Company.RFC,// .CustomerRequest.Company.RFC;
                    RegimenFiscal = "601", //dataInvoiceLocal.Company. CustomerRequest.Company.TaxRegime.Code.ToString();// "601";
                    RazonSocial = dataInvoiceLocal.Bank.Company.LegalName
                };

                if (dataInvoiceLocal.Bank.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataInvoiceLocal.Bank.Company.SAT_TaxRegime.Name;


                Customer Customer = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                //receptor
                data.DataReceptor = new DataReceptor();



                bool Foreign = Customer.Foreign;
                //XEXX010101000
                if (Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";
                else
                    data.DataReceptor.RFC = Customer.RFC;

                if (Customer.CustomerBillTo != null)
                {
                    data.DataReceptor.RazonSocial = Customer.CustomerBillTo.LegalName;
                    data.DataReceptor.UsoCFDI = "P01"; // siempre tiene ir qeste valor
                    data.DataReceptor.RegimenFiscalReceptor = Customer.SAT_TaxRegime?.Code;
                    data.DataReceptor.DomicioFIscal = Customer.CustomerBillTo.PostalCode;
                }
                else
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);


                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Bank.Company.PostalCode;

                //concepto


                data.ListDataComprobanteConcepto = new DataComprobanteConcepto
                {
                    ListConceptos = new List<ComprobanteConcepto>()
                    {
                        new ComprobanteConcepto
                        {
                             ClaveProdServ = "84111506",
                            Cantidad = 1,
                            ClaveUnidad = "ACT",
                            Descripcion = "Pago",
                            ValorUnitario = 0,
                            Importe = 0,
                            //Descuento = 0.0m
                        }
                    }
                };


                List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado();

                ////Pagos relacion 
                //Documentos relacionados aqui se agregan
                var InvoicesToProcess = dataInvoiceLocal.TransactionInvoice.Where(a => a.Invoice.SAT_PaymentMethod.Code == "PPD").ToList();

                switch (CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        List<PagosPagoDoctoRelacionado> lstDoctos = new List<PagosPagoDoctoRelacionado>();
                        foreach (var inv in InvoicesToProcess)
                        {
                            PagosPagoDoctoRelacionado oDoctoRelacionado = new PagosPagoDoctoRelacionado
                            {
                                IdDocumento = inv.Invoice.UUID,
                                MonedaDR = inv.Invoice.Currency.Code,
                                ImpPagado = Tofixed._Tofixed(inv.Amount, 2),
                                ImpSaldoAnt = Tofixed._Tofixed(inv.Amount + (inv.ToPay == null ? 0 : inv.ToPay.Value), 2)
                            };
                            oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionado.ImpPagado - oDoctoRelacionado.ImpSaldoAnt, 2);

                            if (inv.Invoice.SAT_PaymentMethod.Code == "PPD")
                            {
                                oDoctoRelacionado.ImpSaldoAntSpecified = true;
                                oDoctoRelacionado.ImpSaldoInsolutoSpecified = true;
                                oDoctoRelacionado.NumParcialidad = inv.Invoice.TransactionInvoice.Count().ToString();
                            }

                            if (inv.Invoice.Cat_CurrencyId_FK != dataInvoiceLocal.Bank.Cat_CurrencyId_FK)
                            {
                                oDoctoRelacionado.ImpPagado = Tofixed._Tofixed(inv.Amount, 2);
                                oDoctoRelacionado.ImpSaldoAnt = Tofixed._Tofixed(inv.Amount + (inv.ToPay == null ? 0 : inv.ToPay.Value), 2);
                                oDoctoRelacionado.NumParcialidad = inv.Invoice.TransactionInvoice.Count().ToString();
                                oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionado.ImpPagado - oDoctoRelacionado.ImpSaldoAnt, 2);
                                oDoctoRelacionado.TipoCambioDR = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().ExchangeRate;
                                if (inv.Invoice.Cat_CurrencyId_FK == 2)
                                {
                                    oDoctoRelacionado.TipoCambioDR = decimal.Round(1 / dataInvoiceLocal.TransactionInvoice.FirstOrDefault().ExchangeRate, 6);
                                }
                                oDoctoRelacionado.TipoCambioDRSpecified = true;
                            }

                            oDoctoRelacionado.MetodoDePagoDR = inv.Invoice.SAT_PaymentMethod.Code;

                            lstDoctos.Add(oDoctoRelacionado);

                        }
                        data.ListDataComprobantePagoRelacion = new DataComprobantePagoRelacion
                        {
                            ListRelacion = new List<PagosPagoDoctoRelacionado>()
                        };
                        data.ListDataComprobantePagoRelacion.ListRelacion = lstDoctos;
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado> lstDoctos20 = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado>();


                        foreach (var inv in InvoicesToProcess)
                        {
                            if (string.IsNullOrEmpty(inv.Invoice.UUID))
                                return new ResponseStamped(string.Format("la factura con folio: {0}{1}, no cuenta con un UUID Valido", inv.Invoice.Company.CompanyStartFolio.PrefixInvoice, inv.Invoice.Folio), true);


                            #region Impuestos
                            decimal NetoAbuscar = 0, tasaIVA = 0, tasaRetIVA = 0;// tasaRetISR = 0, tasaRetImpEst =0; 

                            decimal _base = 0, TotalIva = 0, subtotal = 0, RetIVA = 0, total = 0;//RetISR = 0, RetImpEst = 0,

                            decimal base_F = 100, iva_F = 0, subtotal_F = 0, RetIVA_F = 0, total_F = 0;//RetISR_F = 0, RetImpEst_F = 0,
                            decimal proporcion = 0;

                            NetoAbuscar = decimal.Round(inv.Amount, 2);

                            tasaIVA = inv.Invoice.IVA / 100;
                            tasaRetIVA = inv.Invoice.Retention ? (inv.Invoice.RetentionRate.Value / 100) : 0;

                            ///====================================================
                            ///===============Calcula proporciones=================
                            ///====================================================
                            iva_F = base_F * tasaIVA;
                            subtotal_F = base_F + iva_F;
                            RetIVA_F = base_F * tasaRetIVA;

                            total_F = subtotal_F - RetIVA_F;

                            proporcion = total_F / base_F;

                            ///====================================================
                            ///===============Calculo de proporciones==============
                            ///====================================================

                            _base = NetoAbuscar / proporcion;
                            TotalIva = _base * tasaIVA;
                            subtotal = _base + TotalIva;
                            RetIVA = _base * tasaRetIVA;
                            total = subtotal - RetIVA;

                            #endregion




                            Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado pagosPagoDoctoRelacionado = new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado()
                            {

                                IdDocumento = inv.Invoice.UUID,
                                //Serie = "",
                                Folio = string.Format("{0}{1}", inv.Invoice.Company.CompanyStartFolio.PrefixInvoice, inv.Invoice.Folio),
                                EquivalenciaDR = 1m,
                                EquivalenciaDRSpecified = true,


                                NumParcialidad = inv.Invoice.TransactionInvoice.Count().ToString(),
                                MonedaDR = inv.Invoice?.Currency.Code,

                                ImpPagado = decimal.Round(inv.Amount, 2),
                                ImpSaldoAnt = decimal.Round(inv.Amount + (inv.ToPay == null ? 0 : inv.ToPay.Value), 2),

                                ObjetoImpDR = "02",//Si objeto de impuesto
                                ImpuestosDR = new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDR()
                                {
                                    TrasladosDR = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRTrasladoDR>
                                    {
                                        new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRTrasladoDR()
                                        {
                                            BaseDR =decimal.Round(_base,6),
                                            ImpuestoDR = "002",//IVA
                                            TipoFactorDR = "Tasa",
                                            TasaOCuotaDR =decimal.Parse( tasaIVA.ToString("0.000000")),//decimal.Round( (inv.Invoice.IVA/100),6),//,
                                            TasaOCuotaDRSpecified = true,
                                            ImporteDR =decimal.Round( TotalIva,6),
                                            ImporteDRSpecified = true,
                                        }
                                    }.ToArray(),
                                }
                            };

                            if (inv.Invoice.Retention)
                            { 
                                pagosPagoDoctoRelacionado.ImpuestosDR.RetencionesDR = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRRetencionDR>
                                    {
                                        new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRRetencionDR()
                                        {
                                            BaseDR =decimal.Round( _base,6),//subtotal,
                                            ImpuestoDR="002",//IVA
                                            TipoFactorDR="Tasa",//
                                            TasaOCuotaDR= decimal.Round((inv.Invoice.RetentionRate.Value / 100),6),//.ToString("0.000000")),
                                            ImporteDR =decimal.Round( RetIVA,2),

                                        }
                                    }.ToArray(); 
                            }

                            //pagosPagoDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(pagosPagoDoctoRelacionado.ImpPagado - pagosPagoDoctoRelacionado.ImpSaldoAnt, 2);


                            pagosPagoDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(pagosPagoDoctoRelacionado.ImpSaldoAnt - pagosPagoDoctoRelacionado.ImpPagado, 2);

                            if (inv.Invoice.Cat_CurrencyId_FK != dataInvoiceLocal.Bank.Cat_CurrencyId_FK)
                            {
                                decimal ExchangeRate = dataInvoiceLocal.TransactionInvoice.Where(w => w.CFDI_InvoiceId_FK == inv.CFDI_InvoiceId_FK).FirstOrDefault().ExchangeRate;
                                pagosPagoDoctoRelacionado.EquivalenciaDR = ExchangeRate;
                                pagosPagoDoctoRelacionado.EquivalenciaDRSpecified = true;


                                if (inv.Invoice.Cat_CurrencyId_FK != 1)//cuando sea diferente a MXN
                                {
                                    pagosPagoDoctoRelacionado.EquivalenciaDR = Tofixed._Tofixed(1 / ExchangeRate, 10);
                                    //pagosPagoDoctoRelacionado.EquivalenciaDR = Math.Round(1 / ExchangeRate, 10, MidpointRounding.AwayFromZero);
                                }



                            }

                            lstDoctos20.Add(pagosPagoDoctoRelacionado);

                        }

                        data.ListDataComprobantePagoRelacion = new DataComprobantePagoRelacion
                        { 
                            ListRelacion40 = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado>(),

                        };
                        data.ListDataComprobantePagoRelacion.ListRelacion40 = lstDoctos20;
                        //data.ListDataComprobantePagoRelacion.ListRelacion40 = lstDoctos20;
                        break;

                }


                ///Comprobante
                /////datos de comprobamte 
                data.DataComprobante = new DataComprobante
                {
                    TipoDeComprobante = "P",
                    FechaPago = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().BankTransaction.Date_Bank,
                    numOperacion = dataInvoiceLocal.OperationNumber ?? "",

                    
                    RfcEmisorCtaBen = dataInvoiceLocal.Bank.Bank_RFC != "XEXX010101000" ? dataInvoiceLocal.Bank.Bank_RFC:null,
                    CodigoPostal = dataInvoiceLocal.Bank.Company.PostalCode ,
                         

                    FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Bank.Company.Prefix, "SO", dataInvoiceLocal.CFDI_Invoice.Folio),
                    Moneda = dataInvoiceLocal.Bank.Currency.Code,
                    FormaPago = dataInvoiceLocal.CFDI_Invoice.SAT_WayToPay.Code,
                    MetodoPago = Customer.SAT_PaymentMethod.Code,//// "PUE";,
                    SubTotal = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), //decimal.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2),
                    Descuento = 0.0m,
                    TotalPago = dataInvoiceLocal.Deposit, //InvoicesToProcess.Sum(a=>a.Amount),///dataInvoiceLocal.Deposit,//decimal.Round(dataInvoiceLocal.Deposit, 2),
                    CondicionesDePago = dataInvoiceLocal.CFDI_Invoice.PaymentTerms?.Name,
                    Total = 0
                };
                if (InvoicesToProcess.Where(a => a.Invoice.Currency.Code != dataInvoiceLocal.Bank.Currency.Code).Count() == 0)
                {
                    data.DataComprobante.TotalPago = InvoicesToProcess.Sum(a => a.Amount);
                }

                if (dataInvoiceLocal.Bank.Company.CompanySystemAlteration.Branch)// funciona para pagos de payjoy
                {
                    data.DataComprobante.TotalPago = InvoicesToProcess.Sum(a => a.Amount);///dataInvoiceLocal.Deposit,//decimal.Round(dataInvoiceLocal.Deposit, 2),
                }

                if (dataInvoiceLocal.Bank.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = dataInvoiceLocal.ExchangeRate.Value;

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                //Timbre timbre = new Timbre();



                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                //string UserPAQ = DtaCompany.UserNamePac;
                //string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = dataInvoiceLocal.Bank.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = dataInvoiceLocal.Bank.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;
                string UserPAQ = "";
                string PassPaq = "";
                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = DtaCompany.UserNamePac;
                    PassPaq = DtaCompany.UserPasswordPac;
                }

                var totals = Tofixed._Tofixed(data.ListDataComprobantePagoRelacion.ListRelacion40.Sum(s => s.ImpPagado / s.EquivalenciaDR), 2);
                if (totals != data.DataComprobante.TotalPago)
                {
                    var diff = data.DataComprobante.TotalPago - totals;
                    var add = data.DataComprobante.TotalPago - data.ListDataComprobantePagoRelacion.ListRelacion40.Where(w => w.MonedaDR == dataInvoiceLocal.Bank.Currency.Code).Sum(s=> s.ImpPagado);
                    var NewEquivalenciaDR = Tofixed._Tofixed(data.ListDataComprobantePagoRelacion.ListRelacion40.Where(w => w.MonedaDR != dataInvoiceLocal.Bank.Currency.Code).Sum(s => s.ImpPagado) / add,10);

                    foreach (var edr in data.ListDataComprobantePagoRelacion.ListRelacion40.Where(w => w.MonedaDR != dataInvoiceLocal.Bank.Currency.Code))
                    {
                        if(edr.EquivalenciaDR<1)
                        edr.EquivalenciaDR = NewEquivalenciaDR;
                    }
                    totals = Tofixed._Tofixed(data.ListDataComprobantePagoRelacion.ListRelacion40.Sum(s => s.ImpPagado / s.EquivalenciaDR), 2);
                      
                }
                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    data,
                    Patxml,
                    Company,
                    FolioInvoice,
                    UserPAQ,
                    PassPaq,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    DtaCompany.CompanySystemAlteration.CurrentCfdiVersion,
                    DtaCompany.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch (Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }


        private ResponseStamped SendInvoicePackFac(int Id)
        {
            try
            {

                int Company = 0;
                string FolioInvoice = "";
                RingingData data = new RingingData();

                var dataInvoiceLocal = _PPInvoiceRepository.GetSingle(
                   a => a.Id == Id
                   , a => a.PPFactoring
                   , a => a.Provider
                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice)
                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.Customer)
                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.SAT_WayToPay)
                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.TransactionInvoice.Select(b => b.BankTransaction.Bank.Currency))
                   , a => a.PPFactoring.Select(s => s.CFDI_Invoice.TransactionInvoice.Select(b => b.BankTransaction.CFDI_Invoice.SAT_WayToPay))
                   , a => a.Company
                   ,a=>a.Company.SAT_TaxRegime
                   );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataInvoiceLocal.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.PPFactoring.First().CFDI_Invoice.TransactionInvoice.FirstOrDefault().BankTransaction.CFDI_Invoice.Folio.ToString();

                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataInvoiceLocal.Company.RFC,// .CustomerRequest.Company.RFC;
                    RegimenFiscal = "601", //dataInvoiceLocal.Company. CustomerRequest.Company.TaxRegime.Code.ToString();// "601";
                    RazonSocial = dataInvoiceLocal.Company.LegalName
                };

                if (dataInvoiceLocal.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataInvoiceLocal.Company.SAT_TaxRegime.Name;



                Provider Customer = dataInvoiceLocal.Provider;
                Model.Bank Bank = dataInvoiceLocal.PPFactoring.First().CFDI_Invoice.TransactionInvoice.FirstOrDefault().BankTransaction.Bank;
                //receptor
                data.DataReceptor = new DataReceptor();
                bool Foreign = Customer.Foreign;
                //XEXX010101000
                if (Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";
                else
                    data.DataReceptor.RFC = Customer.RFC;

                data.DataReceptor.RazonSocial = Customer.LegalName;
                data.DataReceptor.UsoCFDI = "P01"; // siempre tiene ir qeste valor

                //concepto 
                data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                //Conceptos 

                ComprobanteConcepto oConcepto = new ComprobanteConcepto
                {
                    ClaveProdServ = "84111506",
                    Cantidad = 1,
                    ClaveUnidad = "ACT",
                    Descripcion = "Pago",
                    ValorUnitario = 0,
                    Importe = 0
                };
                // oConcepto.Descuento = 0.0m;

                List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado();

                lstConceptos.Add(oConcepto);
                data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;

                ////Pagos relacion 

                //Documentos relacionados aqui se agregan
                List<PagosPagoDoctoRelacionado> lstDoctos = new List<PagosPagoDoctoRelacionado>();
                int i = 0;
                string UUID = "";
                foreach (var inv in dataInvoiceLocal.PPFactoring.SelectMany(s => s.CFDI_Invoice.TransactionInvoice).OrderByDescending(s => s.Invoice.Total))
                {
                    PagosPagoDoctoRelacionado oDoctoRelacionado = new PagosPagoDoctoRelacionado();
                    oDoctoRelacionado.IdDocumento = inv.Invoice.UUID;
                    oDoctoRelacionado.MonedaDR = inv.Invoice.Currency.Code;
                    oDoctoRelacionado.ImpPagado = Tofixed._Tofixed(inv.Invoice.Total, 2);
                    oDoctoRelacionado.ImpSaldoAnt = Tofixed._Tofixed(inv.Invoice.Total, 2);
                    if (i == 0)
                    {
                        oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(dataInvoiceLocal.Amount, 2);
                        oDoctoRelacionado.ImpPagado = Tofixed._Tofixed(inv.Invoice.Total - oDoctoRelacionado.ImpSaldoInsoluto, 2);
                        UUID = inv.Invoice.UUID;
                    }
                    else
                        oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionado.ImpPagado - oDoctoRelacionado.ImpSaldoAnt, 2);

                    if (inv.Invoice.SAT_PaymentMethod.Code == "PPD")
                    {
                        oDoctoRelacionado.ImpSaldoAntSpecified = true;
                        oDoctoRelacionado.ImpSaldoInsolutoSpecified = true;
                        oDoctoRelacionado.NumParcialidad = "1";
                    }

                    if (inv.Invoice.Cat_CurrencyId_FK != inv.BankTransaction.Bank.Cat_CurrencyId_FK)
                    {
                        oDoctoRelacionado.ImpPagado = Tofixed._Tofixed(inv.Invoice.Total, 2);
                        oDoctoRelacionado.ImpSaldoAnt = Tofixed._Tofixed(inv.Invoice.Total, 2);
                        if (i == 0)
                        {
                            oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(dataInvoiceLocal.Amount, 2);
                            oDoctoRelacionado.ImpPagado = Tofixed._Tofixed(inv.Invoice.Total - oDoctoRelacionado.ImpSaldoInsoluto, 2);
                            UUID = inv.Invoice.UUID;
                        }
                        else
                            oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionado.ImpPagado - oDoctoRelacionado.ImpSaldoAnt, 2);
                        oDoctoRelacionado.TipoCambioDR = inv.ExchangeRate;
                        if (inv.Invoice.Cat_CurrencyId_FK == 2)
                        {
                            oDoctoRelacionado.TipoCambioDR = Tofixed._Tofixed(1 / inv.ExchangeRate, 2);
                        }
                        oDoctoRelacionado.TipoCambioDRSpecified = true;
                    }

                    oDoctoRelacionado.MetodoDePagoDR = inv.Invoice.SAT_PaymentMethod.Code;

                    lstDoctos.Add(oDoctoRelacionado);
                    i++;
                }
                data.ListDataComprobantePagoRelacion = new DataComprobantePagoRelacion();
                data.ListDataComprobantePagoRelacion.ListRelacion = new List<PagosPagoDoctoRelacionado>();
                data.ListDataComprobantePagoRelacion.ListRelacion = lstDoctos;

                #region DocumentosFactoraje
                List<PagosPagoDoctoRelacionado> lstDoctosFac = new List<PagosPagoDoctoRelacionado>();

                PagosPagoDoctoRelacionado oDoctoRelacionadoFac = new PagosPagoDoctoRelacionado
                {
                    IdDocumento = UUID,
                    MonedaDR = dataInvoiceLocal.Currency.Code,
                    ImpPagado = Tofixed._Tofixed(dataInvoiceLocal.Amount, 2),
                    ImpSaldoAnt = Tofixed._Tofixed(dataInvoiceLocal.Amount, 2)
                };
                oDoctoRelacionadoFac.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionadoFac.ImpPagado - oDoctoRelacionadoFac.ImpSaldoAnt, 2);

                if (dataInvoiceLocal.PPFactoring.SelectMany(s => s.CFDI_Invoice.TransactionInvoice).First().Invoice.SAT_PaymentMethod.Code == "PPD")
                {
                    oDoctoRelacionadoFac.ImpSaldoAntSpecified = true;
                    oDoctoRelacionadoFac.ImpSaldoInsolutoSpecified = true;
                    oDoctoRelacionadoFac.NumParcialidad = "1";
                }

                if (dataInvoiceLocal.Cat_CurrencyId_FK != Bank.Cat_CurrencyId_FK)
                {
                    oDoctoRelacionadoFac.ImpPagado = Tofixed._Tofixed(dataInvoiceLocal.Amount, 2);
                    oDoctoRelacionadoFac.ImpSaldoAnt = Tofixed._Tofixed(dataInvoiceLocal.Amount, 2);
                    oDoctoRelacionadoFac.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionadoFac.ImpPagado - oDoctoRelacionadoFac.ImpSaldoAnt, 2);
                    oDoctoRelacionadoFac.TipoCambioDR = dataInvoiceLocal.Rate;

                    if (dataInvoiceLocal.Cat_CurrencyId_FK == 2)
                    {
                        oDoctoRelacionadoFac.TipoCambioDR = Tofixed._Tofixed(1 / dataInvoiceLocal.Rate, 2);
                    }
                    oDoctoRelacionadoFac.TipoCambioDRSpecified = true;
                }

                oDoctoRelacionadoFac.MetodoDePagoDR = dataInvoiceLocal.PPFactoring.SelectMany(s => s.CFDI_Invoice.TransactionInvoice).First().Invoice.SAT_PaymentMethod.Code;

                lstDoctosFac.Add(oDoctoRelacionadoFac);

                data.ListDataComprobantePagoRelacion.ListRelacionFac = new List<PagosPagoDoctoRelacionado>();
                data.ListDataComprobantePagoRelacion.ListRelacionFac = lstDoctosFac;
                #endregion

                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {

                    //datos de comprobamte 
                    TipoDeComprobante = "P",
                    numOperacion = "",
                    RfcEmisorCtaBen = Bank.Bank_RFC,

                    MetodoPago = "PPD" //Customer.SAT_PaymentMethod.Code;//// "PUE";
                };
                if (Bank.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = dataInvoiceLocal.Rate;

                data.DataComprobante.TotalPago = Tofixed._Tofixed(dataInvoiceLocal.PPFactoring.Sum(s => s.CFDI_Invoice.BankTransaction.Sum(w => w.Deposit)), 2);
                data.DataComprobante.CodigoPostal = Bank.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", Bank.Company.Prefix, "SO", dataInvoiceLocal.PPFactoring.FirstOrDefault().CFDI_Invoice.Folio);
                data.DataComprobante.FormaPago = dataInvoiceLocal.PPFactoring.First().CFDI_Invoice.TransactionInvoice.FirstOrDefault().BankTransaction.CFDI_Invoice.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Descuento = 0.0m;
                data.DataComprobante.Moneda = Bank.Currency.Code;

                data.DataComprobante.Total = 0;

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                //Timbre timbre = new Timbre();
                Security security = new Security();


                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                //string UserPAQ = DtaCompany.UserNamePac;
                //string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = DtaCompany.UserNamePac;
                    PassPaq = DtaCompany.UserPasswordPac;
                }

                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    data,
                    Patxml,
                    Company,
                    FolioInvoice,
                    UserPAQ,
                    PassPaq,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    DtaCompany.CompanySystemAlteration.CurrentCfdiVersion,
                    DtaCompany.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch (Exception e)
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

        public ActionResult AJAXSendMailCPWInvoice(int Id)
        {
            try
            {
                bool result = SendMailCPWInvoice(Id);

            }
            catch
            {
                return Json(0);
            }

            return RedirectToAction("Index");
        }

        public bool SendMailCP(int InvoiceId)
        {
            try
            {
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();
                string InvoicePathImg = "";
                try
                {
                    var dataBk = _BankTransactionRepository.GetSingle(a => a.Id == InvoiceId, a => a.Bank.Company, a => a.TransactionInvoice.Select(s => s.Invoice));
                    var data = _InvoiceRepository.GetSingle(a => a.Id == dataBk.CFDI_InvoiceId_FK, i => i.SAT_TypeDocument);

                    if (data == null)
                        return false;
                    string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    InvoicePathImg = Patxml;


                    Patxml += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                    InvoicePathImg += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + ".png";

                    InvoicePathImg = Server.MapPath(InvoicePathImg);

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

                    if (dataBk.TransactionInvoice.Count > 0)
                    {
                        vm.InvoiceVM = new List<InvoiceVM>();
                        foreach (var i in dataBk.TransactionInvoice.Select(s => s.Invoice))
                        {
                            InvoiceVM inv = new InvoiceVM(i, dataBk.Bank.Company.CompanyStartFolio.PrefixInvoice, 0)
                            {
                                Total = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Amount,
                                ToPay = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().ToPay,
                                Observations = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Invoice.Observations
                            };
                            vm.InvoiceVM.Add(inv);
                        }
                        vm._InvoicePayVM = new InvoicePayVM();
                        vm._InvoicePayVM.Bank_RFC = dataBk.Bank.Bank_RFC;
                        vm._InvoicePayVM.ExchangeRate = dataBk.TransactionInvoice.First().ExchangeRate;
                        vm._InvoicePayVM.Total = dataBk.Deposit;
                        vm._InvoicePayVM.DateBank = dataBk.Date_Bank.Value.ToShortDateString();
                    }
                    vm.Folio = data.Folio.ToString();


                    ViewBag.IVA = data.IVA; //_ParameterRepository.GetParameter("Admin", "IVA");

                    decimal Total = 0, SubTotal = 0, Impuestos = 0;


                    ViewBag.Total = Total;
                    ViewBag.SubTotal = SubTotal;
                    ViewBag.Impuestos = Impuestos;


                    if (!data.Customer.ReportES_IN)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                    }

                    Image img = Base64ToImage(vm.QR_Base64);
                    img.Save(InvoicePathImg);
                    ViewBag.IMG = InvoicePathImg;

                    List<Attachment> lst = new List<Attachment>();

                    PDFResult builder;

                    builder = new PDFResult(this, "PdfComplement", vm);

                    lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                    lst.Add(new Attachment(Server.MapPath(Patxml), System.Net.Mime.MediaTypeNames.Application.Octet
                    ));

                    bool responseMail = _NotificationServices.SendInvoice(data.Id, lst);

                    if (System.IO.File.Exists(InvoicePathImg))
                        System.IO.File.Delete(InvoicePathImg);

                    return responseMail;

                }
                catch (Exception e)
                {

                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool SendMailCPWInvoice(int InvoiceId)
        {
            try
            {
                InvoicePDF vm = new InvoicePDF();
                Stamped timbre = new Stamped();
                string InvoicePathImg = "";
                try
                {
                    var dataBk = _BankTransactionRepository.GetSingle(a => a.CFDI_InvoiceId_FK == InvoiceId, a => a.Bank.Company, a => a.TransactionInvoice.Select(s => s.Invoice));
                    var data = _InvoiceRepository.GetSingle(a => a.Id == dataBk.CFDI_InvoiceId_FK, i => i.SAT_TypeDocument);

                    if (data == null)
                        return false;
                    string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                    InvoicePathImg = Patxml;


                    Patxml += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                    InvoicePathImg += "/" + data.Cat_CompanyId_FK + "/Pago/" + data.Folio + "/" + data.Folio + ".png";

                    InvoicePathImg = Server.MapPath(InvoicePathImg);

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

                    if (dataBk.TransactionInvoice.Count > 0)
                    {
                        vm.InvoiceVM = new List<InvoiceVM>();
                        foreach (var i in dataBk.TransactionInvoice.Select(s => s.Invoice))
                        {
                            InvoiceVM inv = new InvoiceVM(i, dataBk.Bank.Company.CompanyStartFolio.PrefixInvoice, 0)
                            {
                                Total = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Amount,
                                ToPay = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().ToPay,
                                Observations = dataBk.TransactionInvoice.Where(s => s.CFDI_InvoiceId_FK == i.Id).FirstOrDefault().Invoice.Observations
                            };
                            vm.InvoiceVM.Add(inv);
                        }
                        vm._InvoicePayVM = new InvoicePayVM();
                        vm._InvoicePayVM.Bank_RFC = dataBk.Bank.Bank_RFC;
                        vm._InvoicePayVM.ExchangeRate = dataBk.TransactionInvoice.First().ExchangeRate;
                        vm._InvoicePayVM.Total = dataBk.Deposit;
                        vm._InvoicePayVM.DateBank = dataBk.Date_Bank.Value.ToShortDateString();
                    }
                    vm.Folio = data.Folio.ToString();


                    ViewBag.IVA = data.IVA; //_ParameterRepository.GetParameter("Admin", "IVA");

                    decimal Total = 0, SubTotal = 0, Impuestos = 0;


                    ViewBag.Total = Total;
                    ViewBag.SubTotal = SubTotal;
                    ViewBag.Impuestos = Impuestos;


                    if (!data.Customer.ReportES_IN)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                    {
                        if (ViewBag.Language == 2)
                            ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                        else
                            ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                    }

                    Image img = Base64ToImage(vm.QR_Base64);
                    img.Save(InvoicePathImg);
                    ViewBag.IMG = InvoicePathImg;

                    List<Attachment> lst = new List<Attachment>();

                    PDFResult builder;

                    builder = new PDFResult(this, "PdfComplement", vm);

                    lst.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix, vm.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                    lst.Add(new Attachment(Server.MapPath(Patxml), System.Net.Mime.MediaTypeNames.Application.Octet
                    ));

                    bool responseMail = _NotificationServices.SendInvoice(data.Id, lst);

                    if (System.IO.File.Exists(InvoicePathImg))
                        System.IO.File.Delete(InvoicePathImg);

                    return responseMail;

                }
                catch (Exception e)
                {

                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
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


                return cancel.Cancel(PathFiles, PassSAT, data.UUID, data.Customer.Foreign == true ? "XEXX010101000" : data.Customer.RFC, data.Company.RFC,
                    UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);
            }
            catch (Exception)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }

        private IEnumerable<SelectListItem> GetUserByRoleSeller()
        {
            var data = _UserRepository.FindBy(a => a.UserRole.Any(b => b.Role.Name == "Ventas" || b.Role.Name == "Vendedor") && a.Locked != true && a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId)).ToList();

            foreach (var item in data)
                yield return new SelectListItem { Text = item.FullName, Value = item.Id.ToString() };


        }


        #region Helpers
        public static DateTime FirstDateOfWeek(int year, int weekOfYear, System.Globalization.CultureInfo ci)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = (int)ci.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;
            DateTime firstWeekDay = jan1.AddDays(daysOffset);
            int firstWeek = ci.Calendar.GetWeekOfYear(jan1, ci.DateTimeFormat.CalendarWeekRule, ci.DateTimeFormat.FirstDayOfWeek);
            if ((firstWeek <= 1 || firstWeek >= 52) && daysOffset >= -3)
            {
                weekOfYear -= 1;
            }
            return firstWeekDay.AddDays(weekOfYear * 7);
        }
        int numeroSemana(DateTime time)
        {
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        DateTime getMonday(DateTime fecha)
        {
            int diaSemana = (int)fecha.DayOfWeek - 1;
            var lunes = fecha.AddDays(-diaSemana);
            return lunes;
        }
        DateTime getSunday(DateTime fecha)
        {
            int diaSemana = 7 - ((int)fecha.DayOfWeek);
            var domingo = fecha.AddDays(diaSemana);
            return domingo;
        }

        #endregion
        #endregion
    }
}