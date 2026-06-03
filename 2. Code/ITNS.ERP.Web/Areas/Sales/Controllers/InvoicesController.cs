using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Invoice.Reports;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Transactions;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Model.System.enums.TaxesConfig;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Services.Invoices;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Services.Financial;
using System.Configuration;
using ITNS.ERP.Model.System.enums.Sales.Sale;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class InvoicesController : BaseController
    {
        // GET: Sales/Invoices
        #region Properties

        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Sale_ProjectConcept> _Sale_ProjectConceptRepository;
        private readonly IEntityBaseRepository<Sale_ProjectConceptItem> _Sale_ProjectConceptItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<PickingListItemLot> _PickingListItemLotRepository;
        private readonly IEntityBaseRepository<PickingListItem_ProjectGroupItem> _PickingListItem_ProjectGroupItemRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _RepositorySAT_TypeRelation;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRelation;
        private readonly IEntityBaseRepository<CFDI_InvoiceItemTaxes> _CFDI_InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<IdentificacionVehicular> _IdentificacionVehicularRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoiceRepository;
        private readonly IEntityBaseRepository<SA_POSPayJoyBalance> _SA_POSPayJoyBalanceRepository;
        private readonly IEntityBaseRepository<SA_POSPayJoyBalanceItems> _SA_POSPayJoyBalanceItemsRepository;
        private readonly IEntityBaseRepository<SAT_WayToPay> _SAT_WayToPayRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly IDataToSync _IDataToSync;
        private readonly IAddendaSorianaService _AddendaSoriana;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Warehouse> _warehouseRepository;
        private readonly IStampedServices _IStampedServices;
        private readonly IManifiestoFinancialServices _ManifiestoFinancialServices;
        private readonly IEntityBaseRepository<ApiKey> _API_KeyRepository;
        #endregion

        #region Constructor
        public InvoicesController(
            IEntityBaseRepository<Sale> SaleRepository
            ,IEntityBaseRepository<SaleItem> SaleItemRepository
            ,IEntityBaseRepository<Sale_ProjectConcept> Sale_ProjectConceptRepository
            ,IEntityBaseRepository<Sale_ProjectConceptItem> Sale_ProjectConceptItemRepository
            ,IEntityBaseRepository<Parameter> Parameter
            ,IEntityBaseRepository<Model.PickingList> PickingListRepository
            ,IEntityBaseRepository<PickingListItem> PickingListItemRepository
            ,IEntityBaseRepository<PickingListItemLot> PickingListItemLotRepository
            ,IEntityBaseRepository<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItemRepository
            ,IEntityBaseRepository<CFDI_Invoice> InvoiceReposirotry
            ,IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            ,IEntityBaseRepository<Company> Companyrepository
            ,IEntityBaseRepository<Customer> CustomerRepository
            ,IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            ,IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            ,IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            , IEntityBaseRepository<SAT_TypeRelation> RepositorySAT_TypeRelation
            , IEntityBaseRepository<ArticleTaxes> ArticleTaxesRelation
            , IEntityBaseRepository<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxesRepository
            , IEntityBaseRepository<IdentificacionVehicular> IdentificacionVehicularRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<SA_POSInvoice> SA_POSInvoiceRepository
            , IEntityBaseRepository<SA_POSPayJoyBalance> SA_POSPayJoyBalanceRepository
            , IEntityBaseRepository<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItemsRepository
            , IEntityBaseRepository<SAT_WayToPay> SAT_WayToPayRepository
            , IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository
            , PolicyService IPolicyService
            ,INotificationServices NotificationServices
            ,IComboBox ComboBoxExtensions
            ,IDataToSync iDataToSync
            , IAddendaSorianaService AddendaSoriana
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Warehouse> warehouseRepository
            , IStampedServices IStampedServices
            , IManifiestoFinancialServices ManifiestoFinancialServices
            , IEntityBaseRepository<ApiKey> API_KeyRepository
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _Sale_ProjectConceptRepository = Sale_ProjectConceptRepository;
            _Sale_ProjectConceptItemRepository = Sale_ProjectConceptItemRepository;
            _ParameterRepository = Parameter;
            _PickingListRepository = PickingListRepository;
            _PickingListItemRepository = PickingListItemRepository;
            _PickingListItemLotRepository = PickingListItemLotRepository;
            _InvoiceRepository = InvoiceReposirotry;
            _InvoiceItemRepository = InvoiceItemRepository;
            _CompanyRepository = Companyrepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CustomerRepository = CustomerRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _CurrencyRepository = CurrencyRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _IPolicyService = IPolicyService;
            _NotificationServices = NotificationServices;
            _CustomerShipToRepository = CustomerShipToRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _PlanningHeadRepository = PlanningHeadRepository;
            _PickingListItem_ProjectGroupItemRepository = PickingListItem_ProjectGroupItemRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _RepositorySAT_TypeRelation = RepositorySAT_TypeRelation;
            _ArticleTaxesRelation = ArticleTaxesRelation;
            _CFDI_InvoiceItemTaxesRepository = CFDI_InvoiceItemTaxesRepository;
            _IdentificacionVehicularRepository = IdentificacionVehicularRepository;
            _AddendaSoriana = AddendaSoriana;
            _ArticleRepository = ArticleRepository;
            _IDataToSync = iDataToSync;
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _warehouseRepository = warehouseRepository;
            _IStampedServices = IStampedServices;
            _SA_POSInvoiceRepository = SA_POSInvoiceRepository;
            _SA_POSPayJoyBalanceRepository = SA_POSPayJoyBalanceRepository;
            _SA_POSPayJoyBalanceItemsRepository = SA_POSPayJoyBalanceItemsRepository;
            _SAT_WayToPayRepository = SAT_WayToPayRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
            _ManifiestoFinancialServices = ManifiestoFinancialServices;
            _API_KeyRepository = API_KeyRepository;

        }
        #endregion

        #region Actions
        
        public ActionResult GetDataExcel(InvoiceFilters filters)
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add("UUID", typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(Resource.ConsignedTo, typeof(string));
                DT.Columns.Add(Resource.BillingDate, typeof(DateTime));
                DT.Columns.Add("IVA", typeof(decimal));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.Quantity + " USD", typeof(decimal));
                DT.Columns.Add(Resource.Quantity + " MXN", typeof(decimal));
                DT.Columns.Add(Resource.PickingList, typeof(string));

                if ( User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                   filters.CmbSeller = CurrentUserId;
                if (filters.CmbStatus != null && filters.CmbStatus.Count() == 1 && filters.CmbStatus.First() == 0)
                    filters.CmbStatus = null;
                var Invoices = _InvoiceRepository.GetInvoices(filters.DateStart, filters.DateEnd,
                    filters.CmbCustomer, CurrentCompanyId,
                    filters.CmbApplicant, filters.CmbCurrency,
                    filters.CmbStatus,
                    filters.CmbSeller,
                     filters.WarehouseId,
                     filters.Folio,
                     filters.UUID
                    ).ToList();

                if (filters.Presentation == 1)
                    Invoices = Invoices
                   .Where(x => x.CFDI_InvoiceItem.Any(item => item.Pil_PickingItemId_FK == null))
                   .ToList();

                if (filters.Presentation == 2)
                    Invoices = Invoices
                    .Where(x => x.CFDI_InvoiceItem.Any(item => item.Pil_PickingItemId_FK != null))
                    .ToList();


                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string PrefixPickingList = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList);
                foreach (var item in Invoices)
                {
                    InvoiceVM DataVM = new InvoiceVM(
                        item,
                        USD, MNX, PrefixPickingList,
                        true);
      

                    DT.Rows.Add(
                        GetInvoiceStatus(DataVM.StatusID),
                        DataVM.UUID,
                        DataVM.FolioNomenclature,
                        DataVM.User,
                        DataVM.Customer,
                        DataVM.ShipTos,
                        DataVM.Date,
                        DataVM.ImpuestoIVA,
                        DataVM.Currency,
                        DataVM.ExchangeRate,
                        DataVM.AmountUSD,
                        DataVM.AmounMNX,
                        string.Format("{0},", DataVM.FolioNomenclature)
                        );
                }

                string FileName = string.Format("{0}_{1}_{2}", Resource.Invoices, filters.DateStart.ToString("yyyy_MM_dd"), filters.DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch (Exception e)
            {
                return Content("", e.Message);
            }
        }

        public ActionResult Index(int? xmlId)
        {
            
            var dataCOmpany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            InvoiceFilters InvoiceFilters = new InvoiceFilters();
            try
            {

                
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;

                DateTime DateStart = DateTime.Now.AddMonths(-1)
                    ;
                if (dataCOmpany.CompanySystemAlteration.Branch)
                    DateStart = DateTime.Now.AddDays(-5);
                

                DateTime DateEnd = DateTime.Now;

                int? cmbSeller = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var InvoicesData = _InvoiceRepository.GetInvoices(DateStart, DateEnd, null, CurrentCompanyId, null, null, null, cmbSeller,null,null,null).ToList();



                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                if (InvoicesData != null)
                {
                    ViewBag.Sellers = GetSellers(InvoicesData);
                    ViewBag.Users = GetUsers(InvoicesData);
                }
                string PrefixPickingList = dataCOmpany.CompanyStartFolio.PrefixPickingList;
               List< InvoiceVM> Lst_invoices = InvoicesData.Select(item => new InvoiceVM(item, USD, MNX, PrefixPickingList, true)).ToList();
                //foreach (var item in data)
                //    vm.Add(new InvoiceVM(item, USD, MNX, PrefixPickingList, true));


                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Invoice;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

                InvoiceFilters = new InvoiceFilters()
                {
                    LstInvoices = Lst_invoices,
                    CmbCurrency = null,
                    DateStart = DateStart,//DateTime.Now.AddMonths(-1),
                    DateEnd = DateEnd
                };
            }
            catch(Exception e) { }


            ViewBag.xmlId = xmlId;
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Branchs = dataCOmpany.CompanySystemAlteration.Branch;
            ViewBag.InvoiceWithTaxDirect = (dataCOmpany.CompanySystemAlteration.Branch && dataCOmpany.CompanySystemAlteration.Mayoreo);

           
            return View("Index", InvoiceFilters);
        }

        [HttpPost]
        public ActionResult Index(InvoiceFilters F)
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
               
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                ViewBag.AdminOrCXC = Admin;

                ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
                ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
                ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
                ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);

                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;

                if ( User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    F.CmbSeller = CurrentUserId;

                var data = _InvoiceRepository.GetInvoices(F.DateStart, F.DateEnd, F.CmbCustomer, CurrentCompanyId, F.CmbApplicant, F.CmbCurrency, F.CmbStatus,F.CmbSeller, F.WarehouseId,F.Folio,F.UUID);


                if (F.Presentation==1)
                     data = data
                    .Where(x => x.CFDI_InvoiceItem.Any(item => item.Pil_PickingItemId_FK == null))
                    .ToList();

                if (F.Presentation == 2)
                    data = data
                    .Where(x => x.CFDI_InvoiceItem.Any(item => item.Pil_PickingItemId_FK != null))
                    .ToList();


                var POS = data
                    .Where(x => x.CFDI_InvoiceItem.Any(item => item.Pil_PickingItemId_FK == null))
                    .ToList();

                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                //if (F.CmbStatus != null && F.CmbStatus.Count() >= 1)
                //{
                //    foreach (var item in data.Where(a => F.CmbStatus.Contains(a.InvoiceStatusId_FK)))
                //        vm.Add(new InvoiceVM(item, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), true));
                //}
                //else
                //{
                    foreach (var item in data)
                        vm.Add(new InvoiceVM(item, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), true));
                //}



                if (data != null)
                {
                    ViewBag.Sellers = GetSellers(data);
                    ViewBag.Users = GetUsers(data);
                }
                //else
                //    ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            F.LstInvoices = vm;
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Detail";
            var dataCOmpany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            ViewBag.InvoiceWithTaxDirect = (dataCOmpany.CompanySystemAlteration.Branch && dataCOmpany.CompanySystemAlteration.Mayoreo);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Branchs = dataCOmpany.CompanySystemAlteration.Branch;
            return View("Index", F);
        }

        //falta implementarlo
        public ActionResult GetExcelIndex(InvoiceFilters F)
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();
            try
            {
                bool Admin = true;
                if (User.IsInRole("CXC") || User.IsInRole("Admin"))
                    Admin = true;

                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);

                var data = _InvoiceRepository.GetInvoices(F.DateStart, F.DateEnd, F.CmbCustomer, CurrentCompanyId, F.CmbApplicant, F.CmbCurrency, F.CmbStatus,F.CmbSeller,null,null,null);

                decimal MNX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);

                if (F.CmbStatus != null && F.CmbStatus.Count() >= 1)
                {

                    foreach (var item in data.Where(a => F.CmbStatus.Contains(a.InvoiceStatusId_FK)))
                        vm.Add(new InvoiceVM(item, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), true));

                }
                else
                {

                    foreach (var item in data)
                        vm.Add(new InvoiceVM(item, USD, MNX, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), true));
                }
            }
            catch
            {
            }

            F.LstInvoices = vm;

            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            return View("Index", F);
        }

        public ActionResult InvoiceWitPickingList()
        {
          
            InvoiceVM vm = new InvoiceVM();
            try
            {
                var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
                vm.SaleProject = Company.CompanySystemAlteration.SaleProject;
                ViewBag.InvRetencionLocal = Company.CompanySystemAlteration.InvRetencionLocal;
                vm.MoreOneTypeOfSale = (Company.CompanySystemAlteration.SaleProject || Company.CompanySystemAlteration.ExitNote);
                vm.StartDateCanBeModifiedForCreditDays = Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays;
              

                //ViewBag.TypeSales = GetTypeSale(Company.CompanySystemAlteration);

                vm.ZeroRate = Company.CompanySystemAlteration.ZeroRate;

                vm.OrderReference = false;
                vm.Retention = false;
                vm.User = CurrentUserFullName;
                vm.FolioNomenclature = string.Format("{0}-{1}", _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), "0000");
                vm.Date = DateTime.Now;
                vm.StartDateForCreditDays = DateTime.Now;
                vm.WithCartaPorte = false;
                vm.DateStart = DateTime.Now.AddDays(-1);
                vm.DateEnd = DateTime.Now.AddDays(-1);

            }
            catch { }



            ViewBag.Title = Resource.New + " " + Resource.Invoice;
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "InvoiceWitPickingList";
            
            GetViewbags();

            return View("Invoices", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoiceWitPickingList(InvoiceVM vm)
        {
            /*
             *  Se agrega la variable newInvoiceId fuera del scope de la transacción para el proceso de generación de póliza.
             */
            int newInvoiceId = 0;
          
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            ResponseStamped stamped = new ResponseStamped();
            bool  SendMail=false;
            try
            {
                var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration); 
                ViewBag.InvRetencionLocal = Company.CompanySystemAlteration.InvRetencionLocal;
                bool Reserved = true;

                if (Company.CompanySystemAlteration.Branch || Company.CompanySystemAlteration.PickingListTakesInventory)
                    Reserved = false;

                if (!ModelState.IsValid)
                    goto _return;


                if (vm.Lst_items != null)
                {
                    if (vm.Lst_items.Any(a => a.Invoiced == true))
                    {
                        foreach (var item in vm.Lst_items.Where(a => a.Invoiced == true))
                        {
                            var pick = _PickingListRepository.GetSingle(a => a.Id == item.PickingListId);

                            if (pick == null)
                                ModelState.AddModelError("", string.Format("{0} Picking {1}", Resource.NoDataFound, item.FolioNomenclature));
                            else///|| pick.Invoiced!=true
                            {
                                if (pick.SA_StatusId_FK != 110)
                                    ModelState.AddModelError("", Resource.MsjInvoicesCancelPicking);

                                if (pick.Invoiced == true)
                                    ModelState.AddModelError("", string.Format(" el picking {0} ya ha sido facturado", item.FolioNomenclature));

                                if (pick.SA_StatusId_FK != 110 || pick.Invoiced == true)
                                    continue;

                                if (pick.ReservedItems == false)
                                    continue;

                                if (pick.Sale.Sys_TypeSaleId_FK == (int)EnumTypeSales.PedidoArticulo ||
                                    pick.Sale.Sys_TypeSaleId_FK == (int)EnumTypeSales.NotaSalida ||
                                        pick.Sale.Sys_TypeSaleId_FK == (int)EnumTypeSales.ManifiestoSalida)
                                {
                                    foreach (var piking in pick.PickingListItem)
                                    {

                                        foreach (var loteRe in piking.PickingListItemLot)
                                        {
                                            var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK && a.Quantity >= loteRe.Quantity).FirstOrDefault();

                                            if (reservado == null)
                                                ModelState.AddModelError("", string.Format("{0}: {1}", Resource.ErrorInvoiceReserved, loteRe.WHS_WarehouseLotItemId_FK));

                                        }
                                    }
                                }
                            }

                        }


                        if (vm.FromSellerCenter)
                        {
                            int PickingListId = vm.Lst_items.Where(b => b.Invoiced == true).FirstOrDefault().PickingListId.Value;
                            var picking = _PickingListRepository.GetSingle(a => a.Id == PickingListId);
                            if (picking != null)
                            {
                                if (picking.Sale.Sale_InvoiceTo != null)
                                {
                                    if (picking.Sale.Sale_InvoiceTo.SAT_WayToPayId_FK == null)
                                        ModelState.AddModelError("", "Ver que los datos de facturacion se encuentren completos, venta: " + string.Format("{0}{1}", picking.Sale.Company.CompanyStartFolio.PrefixSale, picking.Sale.Folio));
                                    if (picking.Sale.Sale_InvoiceTo.RFC.Trim() != "XAXX010101000")
                                    {
                                        if (picking.Sale.Sale_InvoiceTo.SAT_PaymentMethodId_FK == null || picking.Sale.Sale_InvoiceTo.SAT_UseCfdiId_FK == null)
                                            ModelState.AddModelError("", "Ver que los datos de facturacion se encuentren completos, venta: " + string.Format("{0}{1}", picking.Sale.Company.CompanyStartFolio.PrefixSale, picking.Sale.Folio));

                                    }

                                }
                                else
                                    ModelState.AddModelError("", "Ver que los datos de facturacion se encuentren completos, venta: " + string.Format("{0}{1}", picking.Sale.Company.CompanyStartFolio.PrefixSale, picking.Sale.Folio));
                            }
                        }

                    }
                    else
                        ModelState.AddModelError("Lst_items", Resource.YouMustBillAtLeastPnePicking);
                }


                var CustomerF = _CustomerRepository.FindBy(a => a.Id == vm.CustomerId).FirstOrDefault();



                if (CustomerF.SuspendedBilling || CustomerF.Suspended)
                    ModelState.AddModelError("CustomerId", Resource.Warning + ": " + Resource.MSJ_SuspendedBilling);




                if (!ModelState.IsValid)
                    goto _return;

                var StampInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;

                    var ImpuestoTRrasladadoIVA = _ValueTaxesRepository.GetSingle(a => a.Id == vm.ImpuestoTrasladadoId);

                    #region ProcesoPrincipal
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        vm.Foreign = CustomerF.Foreign;
                        var ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency(vm.Cat_CurrencyId.Value);
                        CustomerShipTo ShipData = null;
                        decimal ImpuestoIva = 0;

                        CFDI_Invoice NewInvoice = new CFDI_Invoice
                        {
                            Cat_CompanyId_FK = CurrentCompanyId,
                            Cat_PaymentTermsId_FK =vm.Cat_PaymentTermsId.Value,// CustomerF.Cat_PaymentTermsId_FK.Value,
                            Cat_SAT_UseCFDIId_FK = _CustomerRepository.GetSingle(s => s.Id == CustomerF.Id).Cat_SAT_UseCFDIId_FK.Value,
                            CurrentCfdiVersion = CurrentCfdiVersion
                        };

                    if (StampInvoice == false)
                        NewInvoice.UUID = Guid.NewGuid().ToString().ToUpper();
                    

                    switch ((EnumTypeSales)vm.TypeSale)
                    {
                        case EnumTypeSales.PedidoArticulo:
                        case EnumTypeSales.Proyecto:
                        case EnumTypeSales.NotaSalida:
                        case EnumTypeSales.ManifiestoSalida:
                            #region Facturacion ventas por picking y proyectos
                            var ListToInvoice = vm.Lst_items.Where(s => s.Invoiced == true).ToList();
                            ShipData = _CustomerShipToRepository.FindBy(a => a.Id == vm.ShipTo).FirstOrDefault();

                            if (vm.ValueTaxesId != null && vm.Retention == true && vm.Foreign == false && vm.ZeroRate == false)
                                vm.RetentionRate = _ValueTaxesRepository.GetSingle(a => a.Id == vm.ValueTaxesId).Value;
                            else
                            {
                                vm.ValueTaxesId = null;
                                vm.RetentionRate = null;
                                vm.Retention = false;
                            }


                            ImpuestoIva = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));


                            if (ShipData.TypeOperationId == 1)
                                vm.ZeroRate = true;
                            //ImpuestoIva = 0.000000m;

                            if (vm.FromSellerCenter)
                            {

                                ShipData.Active = false;
                                _CustomerShipToRepository.Edit(ShipData);
                                int PinckingId = ListToInvoice.FirstOrDefault().PickingListId.Value;
                                var picking = _PickingListRepository.GetSingle(a => a.Id == PinckingId);
                                if (picking != null)
                                {
                                    if (picking.Sale.Sale_InvoiceTo != null)
                                    {

                                        NewInvoice.Cat_SAT_WayToPayId_FK = picking.Sale.Sale_InvoiceTo.SAT_WayToPayId_FK.Value;
                                        if (picking.Sale.Sale_InvoiceTo.RFC.Trim() == "XAXX010101000")
                                        {
                                            NewInvoice.Cat_SAT_PaymentMethodId_FK = 1;//PUE-Pago en una sola exhibición
                                            ///NewInvoice.Cat_SAT_UseCFDIId_FK = 23;//S01-Sin efectos fiscales.. ; cfdi 4.0
                                            NewInvoice.Cat_SAT_UseCFDIId_FK = 22;//P01-por definir, cfdi 3.3
                                                                                 //SAT Regimen fiscal FK
                                        }
                                        else
                                        {
                                            NewInvoice.Cat_SAT_PaymentMethodId_FK = picking.Sale.Sale_InvoiceTo.SAT_PaymentMethodId_FK.Value;
                                            NewInvoice.Cat_SAT_UseCFDIId_FK = picking.Sale.Sale_InvoiceTo.SAT_UseCfdiId_FK.Value;
                                        }

                                    }
                                }
                            }

                            NewInvoice.Cat_LegentInvoiceId_FK = ShipData?.Cat_LegentInvoiceId_FK;

                            NewInvoice.IVA = ImpuestoIva;
                            NewInvoice.Cat_SAT_WayToPayId_FK = CustomerF.Company.CompanySystemAlteration.RewritingPaymentMethods ? vm.Cat_SAT_WayToPayId.Value : CustomerF.Cat_SAT_WayToPayId_FK.Value;
                            NewInvoice.Cat_SAT_PaymentMethodId_FK = CustomerF.Company.CompanySystemAlteration.RewritingPaymentMethods ? vm.Cat_SAT_PaymentMethodId.Value : CustomerF.Cat_SAT_PaymentMethodId_FK.Value;



                            NewInvoice.NewInvoice(vm, ListToInvoice, CurrentUserId, Folio, ExchangeRate, ShipData);

                            #region AddTax
                            foreach (var Itema in NewInvoice.CFDI_InvoiceItem)
                                foreach (var tax in _ArticleTaxesRelation.GetAll().Where(w => w.Cat_ArticleId_FK == Itema.Cat_ArticleId_FK))
                                {
                                    Itema.CFDI_InvoiceItemTaxes.Add(
                                        new CFDI_InvoiceItemTaxes
                                        {
                                            ValueTaxesId_FK = tax.Cat_ValueTaxesId_FK,
                                            Value = tax.ValueTaxes.Value,
                                            Percentage = tax.ValueTaxes.Percentage,
                                            Iva = tax.ValueTaxes.Iva,
                                            IvaValue = tax.ValueTaxes.IvaValue,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId,
                                            Total = 0,
                                            IvaTotal = 0,
                                        });
                                }

                            #endregion
                            #endregion

                            break;



                    }



                       
                         
                        _InvoiceRepository.Add(NewInvoice); 
                        _unitOfWork.Commit();

                     
                            foreach (var item in vm.Lst_items.Where(a => a.Invoiced == true))
                            {

                                var invoy = _PickingListRepository.GetSingle(a => a.Id == item.PickingListId);
                                invoy.Invoiced = true;

                                if (vm.ValueTaxesId != null && vm.Retention == true && vm.Foreign == false && vm.ZeroRate == false)
                                {
                                    invoy.Sale.Retention = true;
                                    invoy.Sale.RetentionRate = vm.RetentionRate;
                                    invoy.Sale.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;
                                }

                                if (!CustomerF.Company.CompanySystemAlteration.Branch || invoy.Sale.PaymentTerms.Days != 0)
                                {
                            switch ((EnumTypeSales)invoy.Sale.Sys_TypeSaleId_FK)
                            {
                                case EnumTypeSales.PedidoArticulo:
                                case EnumTypeSales.NotaSalida:
                                case EnumTypeSales.ManifiestoSalida:
                                    foreach (var piking in invoy.PickingListItem)
                                    {
                                        piking.Invoiced = true;

                                        if (invoy.ReservedItems == false)
                                            continue;

                                        foreach (var loteRe in piking.PickingListItemLot)
                                        {
                                            var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                            if (reservado != null)
                                            {
                                                reservado.UpdateWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, NewInvoice.Id, CurrentUserId, false, false, NewInvoice.Folio);
                                                _Warehouse_ReservedRepository.Edit(reservado);
                                            }
                                        }
                                    }
                                    break;
                            }
                                }
                                _PickingListRepository.Edit(invoy);

                            }
                            _unitOfWork.Commit();

                    if (StampInvoice)
                    {
                        stamped = SendInvoicePack(NewInvoice.Id);

                        if (!stamped.Error)
                        {
                            newInvoiceId = NewInvoice.Id;
                            scope.Complete();
                        }
                        else
                            ModelState.AddModelError("", stamped.Msj);
                    }
                    else
                    {
                        newInvoiceId = NewInvoice.Id;
                        scope.Complete();
                    }
                            
                      
                         
                    }
                    #endregion

                    #region Póliza
                    /*
                     *  Si hay una nueva factura, generar la póliza correspondiente
                     *  y enviar a la pantalla detalle de la factura
                     */
                    if (newInvoiceId > 0)
                    {
                    
                        
                     

                   

                        var Invoice = _InvoiceRepository.GetSingle(a => a.Id == newInvoiceId);

                        if (Invoice != null && StampInvoice)
                        {
                        
                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));


                            string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                            if (uuid != "")
                            {
                                Invoice.UUID = uuid;
                                _InvoiceRepository.Edit(Invoice);
                                _unitOfWork.Commit();
                            }
                        }
                        _IPolicyService.CreatePolicy(100, newInvoiceId, CurrentCompanyId);

                        //SendMailInvoice(newInvoiceId);
                        SendMail = true;
                    }
                    #endregion

                    #region Factura de Traslado

                    //if (Immex && newInvoiceId > 0)
                    if(vm.AddCfDI_Transfer == true && newInvoiceId > 0)
                    {
                        ResponseStamped stampe = TranferInvoice(newInvoiceId);

                        if (stampe.Error)
                            ModelState.AddModelError("", stampe.Msj);
                    }

                    if(SendMail)
                        SendMailInvoice(newInvoiceId);
                    #endregion

                    if (!stamped.Error)
                    {
                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, newInvoiceId, CurrentUserId, CurrentCompanyId);
                        return RedirectToAction("Detail", new { Id = newInvoiceId });
                    }
                
            }
            catch(Exception e) 
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            _return:
            ViewBag.Action = "InvoiceWitPickingList";
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.New + " " + Resource.Invoice;
            
            GetViewbags();

            return View("Invoices", vm);
        }

        /// <summary>
        /// Factura de traslado
        /// </summary>
        /// <param name="InvoiceId"></param>
        /// <returns></returns>
        public ResponseStamped TranferInvoice(int InvoiceId)
        {
            ResponseStamped stamped;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();

                if (data == null)
                    return new ResponseStamped(Resource.ErrorGenerateTransferDocument, true);

                CFDI_Invoice Invoice = new CFDI_Invoice
                {
                    CurrentCfdiVersion = CurrentCfdiVersion,
                    Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId),
                    ExchangeRate = data.ExchangeRate,
                    LastMonthExchangeRate = data.LastMonthExchangeRate,
                    Total = 0,
                    SubTotal = 0,
                    Paid = 0,
                    ToPay = 0,
                    Observations = "",
                    PurchaseOrder = null,
                    IVA = data.IVA,
                    UUID = "",
                    InvoiceStatusId_FK = 7,
                    Cat_CustomerId_FK = data.Cat_CustomerId_FK,
                    Cat_PaymentTermsId_FK = data.Cat_PaymentTermsId_FK,
                    CAT_CreditNoteConceptId_FK = data.CAT_CreditNoteConceptId_FK,
                    Cat_TypeInvoiceId_FK = 7,
                    Cat_SAT_TypeRelationId_FK = 5,
                    Cat_SAT_WayToPayId_FK = data.Cat_SAT_WayToPayId_FK,
                    Cat_SAT_PaymentMethodId_FK = data.Cat_SAT_PaymentMethodId_FK,
                    Cat_SAT_UseCFDIId_FK = 22,
                    Cat_SAT_TypeDocumentId_FK = 3,
                    Cat_CurrencyId_FK = data.Cat_CurrencyId_FK,
                    Cat_CompanyId_FK = data.Cat_CompanyId_FK,
                    Cat_CustomerShipToId_FK = null,
                    Cat_LegentInvoiceId_FK = null,
                    StatusCancelPolicy = null,
                    ParentId = InvoiceId,
                    Created_User = CurrentUserId,
                    Created_Date = DateTime.Now,
                   
                };

                if (data.CFDI_InvoiceTransferInformation != null)
                {
                    var InvoiceTransferInformation = new CFDI_InvoiceTransferInformation()
                    {
                        CFDI_InvoiceId_FK = Invoice.Id,
                        AutoTransporteId_FK = data.CFDI_InvoiceTransferInformation.AutoTransporteId_FK,
                        IdentificacionVehicularId_FK = data.CFDI_InvoiceTransferInformation.IdentificacionVehicularId_FK,
                        SeguroId_FK = data.CFDI_InvoiceTransferInformation.SeguroId_FK,
                        RemolqueId_FK = data.CFDI_InvoiceTransferInformation.RemolqueId_FK,
                        TiposFiguraTransporteId_FK = data.CFDI_InvoiceTransferInformation.TiposFiguraTransporteId_FK,
                        DistanciaRecorrida=data.CFDI_InvoiceTransferInformation.DistanciaRecorrida,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,

                    };


                    Invoice.CFDI_InvoiceTransferInformation = InvoiceTransferInformation;
                        



                }

                

                ICollection<CFDI_InvoiceItem> InvoiceItem = new List<CFDI_InvoiceItem>();

                foreach (var item in data.CFDI_InvoiceItem)
                {
                    CFDI_InvoiceItem invoiceItem = new CFDI_InvoiceItem()
                    {
                        InvoiceId_FK = Invoice.Id
                        ,
                        SA_SaleItemId_FK = null
                        ,
                        Pil_PickingItemId_FK = null
                        ,
                        Quantity = item.Quantity
                        ,
                        QuantityReturn = 0
                        ,
                        UnitPrice = 0
                        ,
                        AverageCost = 0
                        ,
                        Cat_ArticleId_FK = item.Cat_ArticleId_FK
                        ,
                        Amount = 0
                        ,
                        IVA = 0
                        ,
                        Observations = ""
                        ,
                        Created_User = CurrentUserId
                        ,
                        Created_Date = DateTime.Now
                    };
                    InvoiceItem.Add(invoiceItem);
                }
                Invoice.CFDI_InvoiceItem = InvoiceItem;

                

                _InvoiceRepository.Add(Invoice);
                _unitOfWork.Commit();

                ResponseStamped res = new ResponseStamped();

                res = SendInvoiceTransferPack(Invoice.Id, data);
                if (!res.Error)
                {
                    var InvoiceData = _InvoiceRepository.FindBy(a => a.Id == Invoice.Id).FirstOrDefault();

                    if (InvoiceData != null)
                    {
                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Traslado", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                        string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();
                        if (uuid != "")
                        {
                            InvoiceData.UUID = uuid;
                            _InvoiceRepository.Edit(InvoiceData);
                            _unitOfWork.Commit();
                        }

                    }
                }
                
                return res;
            }
            catch (Exception e)
            {
                return stamped = new ResponseStamped(Resource.ErrorGeneratingTransferInvoice, true);
            }


        }

        public ActionResult Detail(int Id)
        {
            InvoiceVM vm = new InvoiceVM();
            try
            {
                
               
                    var data = _InvoiceRepository.FindBy(a => a.Id == Id)
                                                  .Include(a=>a.InvoiceRelationNC)
                                                  .Include(a=>a.InvoiceInvoicesRelatedAP.Select(b=>b.Invoice_OR))
                                                  .Include(a => a.InvoiceInvoicesRelatedAP.Select(b => b.SAT_TypeRelation))
                                                  .FirstOrDefault();

             

                if (data == null)
                    return RedirectToAction("Index");

                vm = new InvoiceVM(data,data.IVA,true,data.Company.CompanySystemAlteration.DecimalPrecision);

            }
            catch(Exception e)
            {
                ///return RedirectToAction("Index");
            }
            
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.Invoice;
            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration); 
            ViewBag.InvRetencionLocal = Company.CompanySystemAlteration.InvRetencionLocal;
            GetViewbags();
            
        

            return View("Invoices", vm);
        }

        public ActionResult DetailExt(int Id)
        {
            InvoiceVM vm = new InvoiceVM();
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new InvoiceVM(
                                   data, data.IVA, true, data.Company.CompanySystemAlteration.DecimalPrecision
                                   );

            }
            catch
            {
                return RedirectToAction("Index");
            }


            
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "External";
            ViewBag.Title = Resource.Detail + " " + Resource.Invoice;
            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            ViewBag.InvRetencionLocal = Company.CompanySystemAlteration.InvRetencionLocal;


            GetViewbags();

            return View("Invoices", vm);
        }

        public ActionResult GetPdfInvoice(int Id, bool InvoiceTranslate = false)
        {
            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();

            string PathTemp = "";
            CFDI_Invoice data = new CFDI_Invoice();


            var CompanySystemAlteration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            //Comprobante comprobante = new Comprobante();

            data = _InvoiceRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                      .Include(a => a.InvoiceInvoicesRelatedAP.Select(b => b.Invoice_OR))
                      .Include(a => a.InvoiceInvoicesRelatedAP.Select(b => b.SAT_TypeRelation))
                .FirstOrDefault();

            if (data == null)
                return RedirectToAction("Index");

            if (data.SA_POSInvoice.Any())
                return RedirectToAction("GetPdfInvoicePOS", new { InvoiceId = Id });

            if (data.Company.CompanySystemAlteration.StampInvoice == false)
                return RedirectToAction("GetNonTaxInvoicePDF", new { InvoiceId = Id });

            string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
            PathTemp = Patxml;


            Patxml += "/" + data.Cat_CompanyId_FK + (InvoiceTranslate == false ? "/Ingreso/" : "/Traslado/") + data.Folio + "/" + data.Folio + "_Timbrado.xml";

            PathTemp += "/" + data.Cat_CompanyId_FK + (InvoiceTranslate == false ? "/Ingreso/" : "/Traslado/") + data.Folio + "/" + data.Folio + ".png";

            PathTemp = Server.MapPath(PathTemp);





            switch (data.CurrentCfdiVersion)
            {
                case Model.System.enums.CfdiVersion.cfdi_33:
                    XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                    vm = new InvoicePDF(data, _XMlToClassCFDI.GetDataCfdi_33())
                    {
                        CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion),
                        ObtenerCadenaTimbre = _XMlToClassCFDI.ObtenerCadenaTimbre(data.CurrentCfdiVersion),
                        InvoiceDecimals = CompanySystemAlteration.InvoiceDecimales
                    };
                    break;
                case Model.System.enums.CfdiVersion.cfdi_40:
                    XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                    vm = new InvoicePDF(data, _XMlToClassCFDI40.GetDataCfdi_40())
                    {
                        CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion),
                        ObtenerCadenaTimbre = _XMlToClassCFDI40.ObtenerCadenaTimbre(data.CurrentCfdiVersion),
                        InvoiceDecimals = CompanySystemAlteration.InvoiceDecimales
                    };
                    break;
            }

            Image img = Base64ToImage(vm.QR_Base64);
            img.Save(PathTemp);
            ViewBag.IMG = PathTemp;

            ViewBag.IVA = data.IVA;

            string _CurrencyCode = data.Currency.Code == "MXN" ? "MN" : data.Currency.Code;

            if (!data.Customer.ReportES_IN)
                ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
            else
            {
                if (ViewBag.Language == 2)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
                else
                    ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, _CurrencyCode == "MN" ? "pesos" : "", _CurrencyCode);
            }


            //ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));




            PDFResult builder;

            if (InvoiceTranslate)
                builder = new PDFResult(this, "GetPdfInvoiceTraslate", vm);

            else
            {
                int TypeSaleF = 0;
                if (data.CFDI_InvoiceItem.Any(a => a.SaleItem != null))
                    TypeSaleF = data.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.Sys_TypeSaleId_FK).FirstOrDefault();

                switch (data.Company.InvoicePDF)
                {
                    case 1:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, (TypeSaleF == 1 || TypeSaleF == 0 || TypeSaleF == 5) ? "GetPdfInvoice" : "GetPdfInvoiceProject", vm, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, (TypeSaleF == 1 || TypeSaleF == 0 || TypeSaleF == 5) ? "GetPdfInvoice" : "GetPdfInvoiceProject", vm);
                        break;
                    case 2:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice2" : "GetPdfInvoiceProject", vm, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice2" : "GetPdfInvoiceProject", vm);
                        break;
                    case 3:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice3" : "GetPdfInvoiceProject", vm, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice3" : "GetPdfInvoiceProject", vm);
                        break;
                    case 4:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, "GetPdfInvoice4", vm, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, "GetPdfInvoice4", vm);
                        break;
                    default:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice" : "GetPdfInvoiceProject", vm, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice" : "GetPdfInvoiceProject", vm);
                        break;
                }

            }

            FileContentResult pdf = builder.GetPdf();

            System.IO.File.Delete(PathTemp);
            return pdf;
        }

        public ActionResult DowloadXML(int Id, bool InvoiceTranslate = false)
        {
            try
            {
                var _Invoice = _InvoiceRepository.GetSingle((a => a.Id == Id));
                if (_Invoice == null)
                    return null;


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePathInvoice = DefaulFolder + "/" + _Invoice.Cat_CompanyId_FK + (InvoiceTranslate == false ? "/Ingreso/" : "/Traslado/") + _Invoice.Folio + "/" + _Invoice.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePathInvoice);

                //  Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, _Invoice.Folio + "_Timbrado.xml");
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
                var DataCdi = _InvoiceRepository.GetSingle((a => a.Id == Id));
                if (DataCdi == null)
                    return null;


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

        public ActionResult ReportInvoice()
        {
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
             
            List<InvoiceReportVM> lst = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            DateTime Star = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            try
            {
                foreach (var item in _InvoiceItemRepository.GetInvoicesReportForArticle(CurrentCompanyId, Star, DateTime.Now, null, null, null, null, null, null, 3))
                    lst.Add(
                           new InvoiceReportVM(
                               item
                               , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice)
                               , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale)
                               , USD_exchange
                               )
                           );


                foreach (var item in _InvoiceItemRepository.GetInvoicesReportNCReportForArticle(CurrentCompanyId, DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, null, null, null, null, null, null, 3))
                    lst.Add(
                           new InvoiceReportVM(
                               item
                               , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote)
                               , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale)
                               , USD_exchange
                               )
                           );
            }
            catch
            {


            }


            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };

            ViewBag.Currency = GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.FAForeign = 3;
            return View("ReportInvoice", lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportInvoice(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, int Foreign)
        {
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);

            ICollection<InvoiceReportVM> Result = new List<InvoiceReportVM>();
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {

                var companyPrefixesData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio;

                string PrefixInvoice = companyPrefixesData.PrefixInvoice;
                string PrefixSale = companyPrefixesData.PrefixSale;
                string PrefixCreditNote = companyPrefixesData.PrefixCreditNote;


                var InvoiceData = _InvoiceItemRepository.GetInvoicesReportForArticle(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign);

    

                foreach (var item in InvoiceData)
                    Result.Add(new InvoiceReportVM(item, PrefixInvoice, PrefixSale, USD_exchange));

                var CreditNoteData = _InvoiceItemRepository.GetInvoicesReportNCReportForArticle(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign);
                foreach (var item in CreditNoteData)
                    Result.Add(new InvoiceReportVM(item, PrefixCreditNote, PrefixSale, USD_exchange));
            }
            catch { }

            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };


            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Article = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.TypeInvoice = GetTypeInvoice();
            ViewBag.FAForeign = Foreign;
            return View("ReportInvoice", Result);
        }
        public ActionResult ReportInvoiceToExcel(DateTime DateStart, DateTime DateEnd, int? Customer, int? Article, int? Currency, int? cmbApplicant, int? ConsignedTo, int? CmbTypeInvoice, int? Foreign)
        {
            try
            {
                ICollection<InvoiceReportVM> Result = new List<InvoiceReportVM>();
                Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);

                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.Invoice, typeof(string));                
                dt.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Invoiced), typeof(DateTime));
                dt.Columns.Add(Resource.Order2, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Required), typeof(DateTime));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add(Resource.Client, typeof(string));
                dt.Columns.Add(Resource.ConsignedTo, typeof(string));
                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.Name, typeof(string));
                dt.Columns.Add(Resource.Quantity, typeof(decimal));
                dt.Columns.Add(Resource.Currency, typeof(string));
                dt.Columns.Add(Resource.ChangeType, typeof(decimal));
                dt.Columns.Add(Resource.UnitPrice, typeof(decimal));
                dt.Columns.Add(Resource.Subtotal, typeof(decimal));
                dt.Columns.Add(Resource.VAT, typeof(decimal));
                dt.Columns.Add(Resource.Total, typeof(decimal));
                dt.Columns.Add(Resource.Subtotal + "USD", typeof(decimal));
                dt.Columns.Add(Resource.Subtotal + "MXN", typeof(decimal));
                dt.Columns.Add(Resource.VAT + "MXN", typeof(decimal));
                dt.Columns.Add(Resource.UnitPrice + "MXN", typeof(decimal));
                dt.Columns.Add(string.Format("{0}{1}", Resource.UnitCost, Resource.Average), typeof(decimal));
                dt.Columns.Add(string.Format("{0}{1}", Resource.TotalCost, Resource.Standard), typeof(decimal));
                dt.Columns.Add(string.Format("{0}{1}", Resource.Cost, Resource.Real), typeof(decimal));
                dt.Columns.Add(string.Format("{0}{1}", Resource.Cost, Resource.Final), typeof(decimal));
                dt.Columns.Add(Resource.Utility, typeof(decimal));
                dt.Columns.Add(Resource.Utility + "%", typeof(decimal));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                foreach (var item in _InvoiceItemRepository.GetInvoicesReportForArticle(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign))
                {

                    InvoiceReportVM InvoReport=new InvoiceReportVM(item
                            , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice)
                            , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale)
                            , USD_exchange
                            );
                    dt.Rows.Add(
                        InvoReport.Invoice,
                        string.Format("{0:yyyy-MM-dd}", InvoReport.DateInvoice),
                        InvoReport.Order,
                        (InvoReport.SaleItemRequiredDate == null ? "1900-01-01" : string.Format("{0:yyyy-MM-dd}", InvoReport.SaleItemRequiredDate)),                        
                        InvoReport.Seller,
                        InvoReport.Customer,
                        InvoReport.ShipTo,
                        InvoReport.CodeProd,
                        InvoReport.Code,
                        InvoReport.Article,
                        InvoReport.Amount,
                        InvoReport.Currency,
                        InvoReport.ExchangeRate,
                        InvoReport.PU,
                        InvoReport.Subtotal,
                        InvoReport.IVA,
                        InvoReport.Total,
                        InvoReport.Subtotal_USD,
                        InvoReport.Subtotal_MX,
                        InvoReport.IVA_MX,
                        InvoReport.PU_MXN,
                        InvoReport.UnitCost,
                        InvoReport.CostTotalStandar,
                        InvoReport.CostReal,
                        InvoReport.CostFinal,
                        InvoReport.Utility,
                        InvoReport.UtilityPercentage
                        );
                }

                foreach (var item in _InvoiceItemRepository.GetInvoicesReportNCReportForArticle(CurrentCompanyId, DateStart, DateEnd, Customer, Article, Currency, cmbApplicant, ConsignedTo, CmbTypeInvoice, Foreign))
                {
                    InvoiceReportVM InvoReport2 = new InvoiceReportVM(item
                            , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote)
                            , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale)
                            , USD_exchange
                            );
                    dt.Rows.Add(
                        InvoReport2.Invoice,
                        string.Format("{0:yyyy-MM-dd}", InvoReport2.DateInvoice),
                        InvoReport2.Order,
                        (InvoReport2.SaleItemRequiredDate == null ? "1900-01-01" : string.Format("{0:yyyy-MM-dd}", InvoReport2.SaleItemRequiredDate)),
                        InvoReport2.Seller,
                        InvoReport2.Customer,
                        InvoReport2.ShipTo,
                        InvoReport2.CodeProd,
                        InvoReport2.Code,
                        InvoReport2.Amount,
                        InvoReport2.Article,
                        InvoReport2.Currency,
                        InvoReport2.ExchangeRate,
                        InvoReport2.PU,
                        InvoReport2.Subtotal,
                        InvoReport2.IVA,
                        InvoReport2.Total,
                        InvoReport2.Subtotal_USD,
                        InvoReport2.Subtotal_MX,
                        InvoReport2.IVA_MX,
                        InvoReport2.PU_MXN,
                        InvoReport2.UnitCost,
                        InvoReport2.CostTotalStandar,
                        InvoReport2.CostReal,
                        InvoReport2.CostFinal,
                        InvoReport2.Utility,
                        InvoReport2.UtilityPercentage
                        );
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.InvoiceForArticle, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }


        }

        public ResponseStamped InvoiceNCTotal(int InvoiceId, string Observations)
        {

            int NewCalcelId = 0;
            Comprobante comprobante = new Comprobante();
            Stamped timbre = new Stamped();
            CFDI_Invoice creditNoteReturn = new CFDI_Invoice();
            ResponseStamped response = new ResponseStamped();
            try
            {
                if (InvoiceId == 0)
                    ModelState.AddModelError("", Resource.SelectAtLeastOneInvoice);

                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();

                if (data == null)
                    return new ResponseStamped(Resource.AnUnexpectedError, true);

                decimal Tax = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));


                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                        creditNoteReturn.NewCreditNoteReturn(data, CurrentUserId, Folio);
                        creditNoteReturn.ToPay = data.ToPay;
                        creditNoteReturn.Total = data.Total;
                        creditNoteReturn.SubTotal = data.Total;
                        creditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                        creditNoteReturn.Cat_PaymentTermsId_FK = data.Cat_PaymentTermsId_FK;
                        creditNoteReturn.Observations = Observations;
                        creditNoteReturn.Cat_CustomerShipToId_FK = data.CFDI_InvoiceItem.Select(a => a.PickingListItem.SaleItem.Sale.CustomerShipTo.Id).FirstOrDefault();
                        creditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;
                        creditNoteReturn.ZeroRate = data.ZeroRate;

                        if (creditNoteReturn.ZeroRate)
                            Tax = 0.0m;

                        CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                        {
                            InvoiceId_OR = data.Id,
                            InvoiceId_AP = data.Id,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            Amount = data.Total
                        };

                        creditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);
                        _InvoiceRepository.Add(creditNoteReturn);

                        data.ToPay = 0;
                        data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.CancellationComments, Observations);
                        data.Modified_Date = DateTime.Now;
                        data.Modified_User = CurrentUserId;

                        data.InvoiceStatusId_FK = 3;
                        _InvoiceRepository.Edit(data);
                        _unitOfWork.Commit();

                        foreach (var item in data.CFDI_InvoiceItem)
                        {
                            switch (item.PickingListItem.SaleItem.Sale.Sys_TypeSaleId_FK) 
                            {
                                case 1://venta por producto
                                case 4://Nota de salida
                                    var itemFac = _InvoiceItemRepository.GetSingle(s => s.Id == item.Id);
                                    itemFac.QuantityReturn = itemFac.Quantity;
                                    _InvoiceItemRepository.Edit(item);

                                    item.PickingListItem.SaleItem.QuantityPickingList -= item.PickingListItem.AssortedQuantity.Value;

                                    item.PickingListItem.SaleItem.Sale.SA_StatusId_FK = 4;
                                    _SaleRepository.Edit(item.PickingListItem.SaleItem.Sale);
                                    _SaleItemRepository.Edit(item.PickingListItem.SaleItem);
                                    _unitOfWork.Commit();

                                    #region Inventario
                                    if (item.PickingListItem.PickingListItemLot != null)
                                    {
                                        foreach (var itemLot in item.PickingListItem.PickingListItemLot)
                                        {

                                            #region Inventario Fisico
                                            var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                            if (LotFisico != null)
                                            {
                                                LotFisico.CurrentQuantity += itemLot.Quantity;
                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                LotFisico.Finished = false;
                                                _Warehouse_LotItemRepository.Edit(LotFisico);
                                            }

                                            #region Historico de movimientos
                                            decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                            Warehouse_Historical _Historical = new Warehouse_Historical();
                                            _Historical.AddWarehouseHistorical(LotFisico, 11, creditNoteReturn.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, creditNoteReturn.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                            _Warehouse_HistoricalRepository.Add(_Historical);

                                            #endregion
                                            #endregion
                                            _unitOfWork.Commit();
                                        }
                                    }
                                    #endregion
                                    break;
                                case 2://venta por proyecto
                                    ////var Acomulados1 = _InvoiceItemRepository.FindBy(a =>
                                    ////                                                           a.PickingListItem.SaleItem.SA_SaleId_FK == item.SaleItem.SA_SaleId_FK &&
                                    ////                                                           a.PickingListItem.Pil_PickingListId_FK != item.PickingListItem.Pil_PickingListId_FK &&
                                    ////                                                           a.Invoice.InvoiceStatusId_FK != 10 &&
                                    ////                                                           a.Invoice.InvoiceStatusId_FK != 9
                                    ////                                                       ).OrderBy(a => a.PickingListItem.Created_Date);


                                    ////var AcomuladoCancel = item.PickingListItem.PickingList.PickingListItem_ProjectGroupItem;


                                    ////foreach (var item2 in Acomulados1)
                                    ////{
                                    ////    foreach (var acom in item2.PickingListItem.PickingList.PickingListItem_ProjectGroupItem)
                                    ////    {
                                    ////        var acomItem = AcomuladoCancel.Where(a => a.SA_ProjectGroupItemId_FK == acom.SA_ProjectGroupItemId_FK).FirstOrDefault();
                                    ////        if (acomItem != null)
                                    ////        {


                                    ////            acom.CumulativeEstimate -= acomItem.CumulativeEstimate;
                                    ////            _PickingListItem_ProjectGroupItemRepository.Edit(acom);

                                    ////        }
                                    ////    }
                                    ////}

                                    ////foreach (var item2 in item.PickingListItem.PickingList.PickingListItem_ProjectGroupItem)
                                    ////{
                                    ////    item2.Sale_ProjectGroupItem.CurrentQuantity += item2.Quantity;
                                    ////    _Sale_ProjectConceptItemRepository.Edit(item2.Sale_ProjectGroupItem);
                                    ////}

                                    ////_unitOfWork.Commit();

                                    break;
                            
                            }

 
                        }

                        _InvoiceRepository.Edit(data);

                        _unitOfWork.Commit();


                        response = SendInvoicePackNC(creditNoteReturn.Id, data);

                        if (!response.Error)
                        {
                            NewCalcelId = creditNoteReturn.Id;
                            scope.Complete();
                        }
                        else
                            ModelState.AddModelError("", response.Msj);
                    }

                    if (NewCalcelId > 0)
                    {
                        var CreditNote = _InvoiceRepository.FindBy(a => a.Id == NewCalcelId).FirstOrDefault();

                        if (CreditNote != null)
                        {
                            /*
                            string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathTemp = Patxml;


                            Patxml += "/" + CreditNote.Cat_CompanyId_FK + "/Egreso/" + CreditNote.Folio + "/" + CreditNote.Folio + "_Timbrado.xml";
                            comprobante = timbre.XMlToClassSAT(Patxml);

                            string uuid = comprobante.TimbreFiscalDigital.UUID;
                            */


                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathXml = Path.Combine(PathSystem, CreditNote.Cat_CompanyId_FK.ToString(), "Egreso", CreditNote.Folio.ToString(), string.Format("{0}_Timbrado.xml", CreditNote.Folio));


                            string uuid = new XMlToClassCFDI(CreditNote.CurrentCfdiVersion, PathXml).Get_UUID();

                            if (uuid != "")
                            {
                                CreditNote.UUID = uuid;
                                _InvoiceRepository.Edit(CreditNote);
                                _unitOfWork.Commit();

                            }

                            ////********************************
                            /////poliza aqui
                            ///////********************************

                           
                            _IPolicyService.CreatePolicy(111, CreditNote.Id, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, creditNoteReturn.Id, CurrentUserId, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, InvoiceId, CurrentUserId, CurrentCompanyId);

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Utilities.Log(0, ex, 0);
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
            return response;
        }

        public ResponseStamped InvoiceCancel(int InvoiceId, string Observations)
        {
            try
            {
                var CancelDataToReturn =new  ResponseStamped();
                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId && a.InvoiceStatusId_FK !=8 && a.InvoiceStatusId_FK !=9 && a.InvoiceStatusId_FK !=10).FirstOrDefault();
                if (data == null)
                {
                    CancelDataToReturn.Error = true;
                    CancelDataToReturn.Msj = Resource.NoDataFound;
                    return CancelDataToReturn;
                }

                bool ReturnProducts = data.Company.CompanySystemAlteration.ImmediateTaxCancellation;
                bool StampInvoice = data.Company.CompanySystemAlteration.StampInvoice;

                if (StampInvoice)
                {
                    CancelDataToReturn = SendInvoiceCancel(InvoiceId);
                }
                else
                {
                    CancelDataToReturn.Error = false;
                    CancelDataToReturn.Msj = "9";
                    
                }
                
                     
                data.ImmediateTaxCancellation = ReturnProducts;
                data.FromPortalC = false;

                if (!CancelDataToReturn.Error)
                {
                   
                    if (CancelDataToReturn.Msj == "9")
                    {
                        data.InvoiceStatusId_FK = 9;
                        ReturnProducts = true;
                        _ManifiestoFinancialServices.ReleaseValeFromInvoiceCancel(InvoiceId, CurrentUserId);
                    }
                    else
                    {
                        data.InvoiceStatusId_FK = 8;
                        data.StatusCancelPolicy = false;

                    }

                    if (ReturnProducts )
                    {
                        data.StatusCancelPolicy = null;
                        try
                        {



                            if (data.SA_POSInvoice != null && data.SA_POSInvoice.Count > 0)
                            {
                                var PosInvoicedId = data.SA_POSInvoice.Select(a => a.SA_POSId_FK).ToList();

                                string QueryUpdateSql = string.Format("UPDATE Tb_SA_POS SET Invoiced=0, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", PosInvoicedId));
                                Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        { "UserId", CurrentUserId },
                                    };


                                int posInvoiced = _SA_POSRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters);

                                var PosInvoicedToRemove = data.SA_POSInvoice.ToList();
                                _SA_POSInvoiceRepository.RemoveRange(PosInvoicedToRemove);

                                if (data.SA_POSPayJoyBalance != null && data.SA_POSPayJoyBalance.Count() > 0)
                                {

                                    var FirtsPJBalance = data.SA_POSPayJoyBalance.First();

                                    if (FirtsPJBalance != null)
                                    {
                                        FirtsPJBalance.CFDI_InvoiceId_FK = null;
                                        if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                            FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                        else
                                            FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;

                                        FirtsPJBalance.Modified_Date = DateTime.Now;
                                        FirtsPJBalance.Modified_User = CurrentUserId;

                                        List<int> ItemsToUpdateStatus = FirtsPJBalance.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "purchaseAmount" || a.TransactionType == "purchaseAmountRefund"))
                                                                                                  .Select(a => a.Id)
                                                                                                  .ToList();

                                        string QueryUpdateSqlUpdate = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=@StatusId, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                                        Dictionary<string, object> ParametersUpdate = new Dictionary<string, object>
                                                {
                                                    {"StatusId", (int)PayJoyBalanceItemStatus.Reconciled },
                                                    { "UserId", 1 },
                                                };
                                        int ItemsToUpdated = _SA_POSPayJoyBalanceItemsRepository.ExecuteSqlCommand(QueryUpdateSqlUpdate, ParametersUpdate);


                                        FirtsPJBalance.Modified_Date = DateTime.Now;
                                        FirtsPJBalance.Modified_User = CurrentUserId;
                                        _SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);
                                    }

                                    //_SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);

                                }
                                

                                //_unitOfWork.Commit();
                            }
                            else
                            {
                                using (TransactionScope scope = new TransactionScope())
                                {
                                    foreach (var item in data.CFDI_InvoiceItem)
                                    {
                                        EnumTypeSales TypeSale = (EnumTypeSales)item.PickingListItem.SaleItem.Sale.Sys_TypeSaleId_FK;
                                        switch (TypeSale)
                                        {
                                            case EnumTypeSales.PedidoArticulo: //venta por producto
                                            case EnumTypeSales.NotaSalida://Nota de salida
                                            case EnumTypeSales.ManifiestoSalida://
                                                bool AllCancelled = false;

                                                if (item.PickingListItem.SaleItem.Sale.PickingList.All(a => a.Invoiced == true))
                                                {
                                                    AllCancelled = item.PickingListItem.SaleItem.Sale.PickingList.All(a =>
                                                                                                        a.PickingListItem.All(b => b.CFDI_InvoiceItem.All(c =>
                                                                                                        c.Invoice.InvoiceStatusId_FK == 9))
                                                                                                        );

                                                }
                                                else
                                                {
                                                    var PickingInvoiced = item.PickingListItem.SaleItem.Sale.PickingList.Where(a => a.Invoiced==true);
                                                    var PickingListWithOutInvoice = item.PickingListItem.SaleItem.Sale.PickingList.Where(a => a.Invoiced !=true);

                                                    var _PickingInvoicedAllCancelled = PickingInvoiced.All(a => a.PickingListItem.All(b => b.CFDI_InvoiceItem.All(c => c.Invoice.InvoiceStatusId_FK == 9)));
                                                    var _PickingListWithOutInvoiceAllCancelled = PickingListWithOutInvoice.All(a => a.SA_StatusId_FK == 130);
                                                    
                                                    if (_PickingInvoicedAllCancelled && _PickingListWithOutInvoiceAllCancelled)
                                                    {
                                                        AllCancelled = true;
                                                    }

                                                }
                                                
                                                
                                                item.PickingListItem.SaleItem.Sale.SA_StatusId_FK = AllCancelled?2: 4;
                                                if (item.PickingListItem.Kit)
                                                {
                                                    item.PickingListItem.SaleItem.QuantityPickingList = 0;
                                                }
                                                else
                                                {
                                                    item.PickingListItem.SaleItem.QuantityPickingList -= item.PickingListItem.Quantity;
                                                }
                                                _SaleRepository.Edit(item.PickingListItem.SaleItem.Sale);
                                                _SaleItemRepository.Edit(item.PickingListItem.SaleItem);
                                                _unitOfWork.Commit();
                                                #region Inventario
                                                if (item.PickingListItem.Kit)
                                                {
                                                    foreach (var itemList in item.PickingListItem.PickingList.PickingListItem)
                                                    {
                                                        foreach (var itemLot in itemList.PickingListItemLot)
                                                        {

                                                            #region Inventario Fisico
                                                            var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                                            if (LotFisico != null)
                                                            {
                                                                LotFisico.CurrentQuantity += itemLot.Quantity;
                                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                                LotFisico.Finished = false;
                                                                _Warehouse_LotItemRepository.Edit(LotFisico);
                                                            }

                                                            #region Historico de movimientos
                                                            decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                            Warehouse_Historical _Historical = new Warehouse_Historical();
                                                            _Historical.AddWarehouseHistorical(LotFisico, 13, InvoiceId, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, data.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                                            //_Historical.AddWarehouseHistorical(LotFisico, 13, InvoiceId, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, data.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                                            _Warehouse_HistoricalRepository.Add(_Historical);

                                                            #endregion
                                                            #endregion
                                                            _unitOfWork.Commit();
                                                        }
                                                    }
                                                }
                                                else
                                                if (item.PickingListItem.PickingListItemLot != null)
                                                {
                                                    foreach (var itemLot in item.PickingListItem.PickingListItemLot)
                                                    {

                                                        #region Inventario Fisico
                                                        var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                                        if (LotFisico != null)
                                                        {
                                                            LotFisico.CurrentQuantity += itemLot.Quantity;
                                                            LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                            LotFisico.Finished = false;
                                                            _Warehouse_LotItemRepository.Edit(LotFisico);
                                                        }

                                                        #region Historico de movimientos
                                                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                        Warehouse_Historical _Historical = new Warehouse_Historical();
                                                        _Historical.AddWarehouseHistorical(LotFisico, 13, InvoiceId, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, data.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                                        _Warehouse_HistoricalRepository.Add(_Historical);

                                                        #endregion
                                                        #endregion
                                                        _unitOfWork.Commit();
                                                    }
                                                }
                                                #endregion
                                                break;
                                            case EnumTypeSales.Proyecto: //venta por proyecto
                                                item.PickingListItem.Invoiced = false;
                                                item.PickingListItem.PickingList.Invoiced = false;
                                                _PickingListItemRepository.Edit(item.PickingListItem);
                                                _PickingListRepository.Edit(item.PickingListItem.PickingList);


                                                break;
                                        }
                                    }
                                    _InvoiceRepository.Edit(data);
                                    _unitOfWork.Commit();
                                    scope.Complete();
                                }





                            }
                        }
                        catch(Exception e)
                        {
                            data.InvoiceStatusId_FK = 10;
                        }

                        try
                        {
                            /*
                           *  Póliza Contable 115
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

                            _IPolicyService.CreatePolicy(115, data.Id, CurrentCompanyId);

                        }
                        catch { }
                    }


                    data.Observations = string.Format("{0}*******{1}**********{2}", data.Observations, Resource.CancellationComments, Observations);
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;
                    _InvoiceRepository.Edit(data);


                    _unitOfWork.Commit();

                }
                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, InvoiceId, CurrentUserId, CurrentCompanyId);

                return CancelDataToReturn;

                

            }
            catch (Exception)
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

        public ActionResult Edit(int Id)
        {
            InvoiceVM vm = new InvoiceVM();
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new InvoiceVM(
                    data,data.IVA, true,data.Company.CompanySystemAlteration.DecimalPrecision
                    );

            }
            catch
            {
                return RedirectToAction("Index");
            }
           
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Title = Resource.Edit + " " + Resource.Invoice;
            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            ViewBag.InvRetencionLocal = Company.CompanySystemAlteration.InvRetencionLocal;

            GetViewbags();

            return View("Invoices", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(InvoiceVM vm)
        {
      

            try
            {
                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == vm.Id);
                if (Invoice == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (ModelState.IsValid)
                {
                    Invoice.Observations = vm.Observations;
                    Invoice.PurchaseOrder = vm.PurchaseOrder;
                    Invoice.Reference = vm.Reference;
                    Invoice.StartDateForCreditDays = vm.StartDateForCreditDays;
                    Invoice.Modified_Date = DateTime.Now;
                    Invoice.Modified_User = CurrentUserId;
                    if (vm.Date != null)
                        Invoice.Created_Date = vm.Date;

                    foreach (var picking in vm.Lst_items)
                    {
                        foreach(var pickinItem in picking.Lst_item_items)
                        {
                            CFDI_InvoiceItem InvoiceItem = Invoice.CFDI_InvoiceItem.Where(a => a.Id == pickinItem.Id).FirstOrDefault();

                            if (InvoiceItem != null)
                            {
                                InvoiceItem.Observations = pickinItem.Observation;
                                InvoiceItem.Modified_Date = DateTime.Now;
                                InvoiceItem.Modified_User = CurrentUserId;
                                _InvoiceItemRepository.Edit(InvoiceItem);

                            }
                        }
                    }
                    
                    _InvoiceRepository.Edit(Invoice);
                    _unitOfWork.Commit();
                    return RedirectToAction("Detail", new { Id = Invoice.Id });
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Sales/Invoices/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " " + Resource.Invoice;
            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            ViewBag.InvRetencionLocal = Company.CompanySystemAlteration.InvRetencionLocal;

            GetViewbags();
                       return View("Invoices", vm);
        }

        public ActionResult GetNonTaxInvoicePDF(int InvoiceId)
        {
           var invoiceData= _InvoiceRepository.GetSingle(a => a.Id == InvoiceId && a.Cat_CompanyId_FK == CurrentCompanyId);
            ViewBag.FormatDate = CurrentFormatDate;
            if (invoiceData == null)
                return RedirectToAction("Index");

            InvoicePDF vm = new InvoicePDF(invoiceData);

            string _CurrencyCode = invoiceData.Currency.Code == "MXN" ? "MN" : invoiceData.Currency.Code;

            if (!invoiceData.Customer.ReportES_IN)
                ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
            else
            {
                if (ViewBag.Language == 2)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
                else
                    ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, _CurrencyCode == "MN" ? "pesos" : "", _CurrencyCode);
            }
            PDFResult builder= new PDFResult(this, "GetPdfNonTaxInvoice", vm);
            FileContentResult pdf = builder.GetPdf();
            return pdf;
        }

        #endregion

        #region Ajax

        public ActionResult AJAXSendInvoice(int Id)
        {
            try
            {
               bool result =  SendMailInvoice(Id);
                
            }
            catch
            {
                return Json(0);
            }
            
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult SendMailByInvoice(int InvoiceId)
        {
            try
            {
                return Json(SendMailInvoice(InvoiceId));
            }
            catch 
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetDefaulValuesForCustomer(int CustomerId)
        {
            try
            {
                var data = _CustomerRepository.FindBy(a => a.Id == CustomerId).FirstOrDefault();
                if (data == null)
                    return Json(0);

                List<ViewModels.Catalog.CustomerShipToVM> ShipTo = new List<ViewModels.Catalog.CustomerShipToVM>();

                foreach (var item in data.CustomerShipTo.Where(a=>a.Active))
                    ShipTo.Add(new ViewModels.Catalog.CustomerShipToVM(item));

                return Json(
                            new
                            {
                                Currency = data.Cat_CurrencyId_FK,
                                CreditDays = data.Cat_PaymentTermsId_FK,
                                Incoterm = data.Cat_IncotermId_FK,
                                WayToPay = data.Cat_SAT_WayToPayId_FK,
                                PayMethod = data.Cat_SAT_PaymentMethodId_FK,
                                data.Foreign,
                                ShipTo,
                                data.SuspendedBilling,
                                data.Suspended,
                                data.Cat_SAT_UseCFDIId_FK

                            }
                            );
            }
            catch
            {
                return Json(0);
            }
        }

        [OutputCache(Duration = 20, VaryByParam = "*")]
        public ActionResult GetPickingListForInvoice(int CustomerId, 
            int CurrencyId, 
            int ShipToId, 
            int TypeSale, 
            int? RetentionId_OnlyProject, 
            bool ZeroRate,
            int PayTermsId,
            int? SaleId=null
            )
        {
            ICollection<InvoiceVM> lst = new List<InvoiceVM>();
            try
            {
                var ZeroRateCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;

                List<Model.PickingList> data = new List<Model.PickingList>();

           
                    data = _PickingListRepository
                   .FindBy(a =>
                       a.Sale.Cat_CustomerId_FK == CustomerId
                       && a.Sale.Customer.SuspendedBilling == false
                       && a.Sale.Cat_CurrencyId_FK == CurrencyId
                       && a.Invoiced != true
                       && a.Sale.Cat_CustomerShipToId_FK == ShipToId
                       && a.SA_StatusId_FK == 110
                       && a.Sale.Sys_TypeSaleId_FK == TypeSale
                       && a.Sale.Cat_PaymentTermsId_FK == PayTermsId
                       && (ZeroRateCompany == false || a.Sale.ZeroRate == ZeroRate)
                       && (SaleId==null || a.SA_SaleId_FK==SaleId.Value)
                   ).ToList();
                
                

                if(TypeSale==2 && RetentionId_OnlyProject!=null)//venta por producto
                    data = data.Where(a => a.Cat_ValueTaxesId_FK == RetentionId_OnlyProject).ToList();
                
                if (data == null)
                    return Json(1);

                string InvoiceToRFC="";
                decimal IVA16 = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));


                foreach (var item in data.OrderBy(a=>a.Id))
                {
                    
                    if (item.PickingListItem.Any(a => a.SaleItem.Article.Inventory))
                    {
                        if (item.PickingListItem.Any(a => a.AssortedQuantity > 0))
                        {

                            if (item.Sale.CustomerShipTo.SellerCenterId_FK != null)
                            {
                                bool Add = false;

                                if (InvoiceToRFC == "")
                                {
                                    InvoiceToRFC = item.Sale.Sale_InvoiceTo.RFC;
                                    Add = true;
                                }
                                else
                                {
                                    if (item.Sale.Sale_InvoiceTo.RFC == InvoiceToRFC)
                                        Add = true;
                                    else
                                        Add = false;
                                }

                                if (Add)
                                {

                                    lst.Add(new InvoiceVM(
                                        item
                                        , item.Sale.Company.CompanyStartFolio.PrefixPickingList
                                        , (ZeroRate ? 0 : IVA16)
                                    ));
                                }

                            }
                            else
                            {

                                lst.Add(new InvoiceVM(
                                    item
                                    , item.Sale.Company.CompanyStartFolio.PrefixPickingList
                                    , (ZeroRate ? 0 : IVA16)
                                ));
                            }
                        }
                    }
                    else
                    {

                        lst.Add(new InvoiceVM(
                            item
                            , item.Sale.Company.CompanyStartFolio.PrefixPickingList
                            , (ZeroRate ? 0 : IVA16)
                        ));
                    }
                }


                return Json(lst);
            }
            catch { return Json(0); }
        }

        
        [HttpPost]
        public ActionResult GetSaleOrders(string folio)
        {
           
               

                List<int> SAlesStatusValid = new List<int>
                {
                    (int)EnumSaleStatus.Autorizado,
                    (int)EnumSaleStatus.PickingParcial,
                    (int)EnumSaleStatus.PickingFinalizado,

                };

                string SalePrefix = _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId).PrefixSale;
                
                var data = _SaleRepository.FindBy(a =>
                   a.Cat_CompanyId_FK == CurrentCompanyId &&
                   SAlesStatusValid.Contains(a.SA_StatusId_FK) &&
                   a.PickingList.Any(b => b.Invoiced != true && b.SA_StatusId_FK == 110)&&
                   (a.Folio + "").Contains(folio) 
                   
               )
               .Take(50)
               .Select(a => new { a.Id, a.Folio })
               .AsEnumerable()
               .Select(s => new SelectListItem
               {
                   Text = $"{SalePrefix}{s.Folio}",
                   Value = s.Id.ToString()
               })
               .ToList();




                return Json(data);
           
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetDefaultDataBySaleId(int id)
        {
            List<int> SAlesStatusValid = new List<int>
                {
                    (int)EnumSaleStatus.Autorizado,
                    (int)EnumSaleStatus.PickingParcial,
                    (int)EnumSaleStatus.PickingFinalizado,

                };

            var saleData= _SaleRepository.FindBy(a => a.Id == id && a.Cat_CompanyId_FK == CurrentCompanyId &&
                              SAlesStatusValid.Contains(a.SA_StatusId_FK) 
                                    )
                            .AsNoTracking()
                            .FirstOrDefault();

            if (saleData == null)
                return Json(0);

            var ShipTo = new List<SelectListItem>
            {
                new SelectListItem()
                {
                    Text = saleData.CustomerShipTo.Name,
                    Value = saleData.Cat_CustomerShipToId_FK.ToString(),
                    Selected = true
                }
            };




            return Json(
                        new
                        {
                            Currency = saleData.Cat_CurrencyId_FK,
                            CreditDays = saleData.Cat_PaymentTermsId_FK,
                            Incoterm = saleData.Cat_IncotermId_FK,
                            WayToPay = saleData.Customer.Cat_SAT_WayToPayId_FK,
                            PayMethod = saleData.Customer.Cat_SAT_PaymentMethodId_FK,
                            saleData.Customer.Foreign,
                            ShipTo,
                            saleData.Customer.SuspendedBilling,
                            saleData.Customer.Suspended,
                            saleData.Customer.Cat_SAT_UseCFDIId_FK,
                            CustomerId = saleData.Cat_CustomerId_FK,
                            ShipToId = saleData.Cat_CustomerShipToId_FK,
                            
                        }
                        ); 
        }
        [HttpPost]
        public ActionResult GetShipTo(int CustomerId)
        {
            try
            {
                return Json(_ComboBoxExtensions.GetCustomerShipTo(CustomerId, true));

            }
            catch
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetImmexInShipTo(int ShiptToId) 
        {
            try
            {
                var data = _CustomerShipToRepository.GetSingle(a => a.Id == ShiptToId);

                if (data == null)
                    return Json(0);

                return Json(data.TypeOperationId == 1);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }
        
        [HttpPost]
        public ActionResult GetValueTaxes(int ValueTaxes)
        {
            try
            {
                var _ValueTaxes = _ValueTaxesRepository.GetSingle(a => a.Id == ValueTaxes);

                return Json(_ValueTaxes.Value);
            }
            catch { return Json(0); }
        }

        public ActionResult GetTaxesPerItem(int PickingId)
        {
            try
            {
                var ItemData = _PickingListRepository.GetSingle(a => a.Id == PickingId);


                if (ItemData == null)
                    return Json(1);

                List<ValueTaxesVM> taxes = new List<ValueTaxesVM>();

                foreach (var item in ItemData.PickingListItem.FirstOrDefault().SaleItem.Article.ArticleTaxes)
                    taxes.Add(new ValueTaxesVM(item.ValueTaxes));

                bool TaxInclude = (ItemData.PickingListItem.FirstOrDefault().SaleItem.Article.Sys_TypeTaxeId_FK == 2);

                return Json(new { Taxes=taxes, TaxInclude });

                //string.Format("{0} | {1} | {2}{3}", item.TaxClass.Name, item.Taxes.Name, item.Value, (item.Percentage ? "%" : ""))


            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult DeleteInvoice(int Id)
        {

            try
            {
                var item = _InvoiceRepository.GetSingle(i => i.Id == Id);
                item.InvoiceStatusId_FK = 9; 
                item.Modified_Date = DateTime.Now;
                item.Modified_User = CurrentUserId;

                if (!item.ImmediateTaxCancellation)///ImmediateTaxCancellation si es true significa que el producto ya se ha regresado al inventario
                {
                    foreach (var item1 in item.CFDI_InvoiceItem)
                    {
                        //context.Entry(item1.PickingListItem.SaleItem).CurrentValues.SetValues(item1.PickingListItem.SaleItem.QuantityPickingList -= item1.PickingListItem.AssortedQuantity.Value);
                        //context.Entry(item1.PickingListItem.SaleItem.Sale).CurrentValues.SetValues();

                        item1.PickingListItem.SaleItem.Sale.SA_StatusId_FK = 4;
                        if (item1.PickingListItem.Kit)
                        {
                            item1.PickingListItem.SaleItem.QuantityPickingList = 0;
                        }
                        else
                        {
                            item1.PickingListItem.SaleItem.QuantityPickingList -= item1.PickingListItem.AssortedQuantity.Value;
                        }
                        _SaleRepository.Edit(item1.PickingListItem.SaleItem.Sale);
                        _SaleItemRepository.Edit(item1.PickingListItem.SaleItem);

                        #region Inventario
                        if (item1.PickingListItem.PickingListItemLot != null)
                        {
                            foreach (var itemLot in item1.PickingListItem.PickingListItemLot)
                            {

                                #region Inventario Fisico
                                var LotFisico = _Warehouse_LotItemRepository.GetAll().Where(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                var LotFisicoOriginal = LotFisico;
                                if (LotFisico != null)
                                {
                                    LotFisico.CurrentQuantity += itemLot.Quantity;
                                    LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                    LotFisico.Finished = false;

                                    _Warehouse_LotItemRepository.Edit(LotFisico);
                                    //context.Entry(LotFisicoOriginal).CurrentValues.SetValues(LotFisico);

                                }

                                #region Historico de movimientos
                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical _Historical = new Warehouse_Historical
                                {
                                    WHS_WarehouseLotItemId_FK = LotFisico.Id,
                                    Sys_HistoricalTypeMovementId_FK = 13,
                                    OperationId = item.Id,
                                    Folio = item.Folio,
                                    Initial = (LotFisico.CurrentQuantity - itemLot.Quantity),
                                    GeneralInitial = (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity),
                                    CurrentAverageCost = AverageCost,
                                    NewAverageCost = AverageCost,
                                    Movement = itemLot.Quantity,
                                    Balance = (LotFisico.CurrentQuantity - itemLot.Quantity) + itemLot.Quantity,
                                    Ubication = LotFisico.Warehouse_Ubication == null ? "" : (LotFisico.Warehouse_Ubication.Ubication_X + LotFisico.Warehouse_Ubication.Ubication_Y + LotFisico.Warehouse_Ubication.Ubication_Z),
                                    GeneralBalance = (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity) + itemLot.Quantity,
                                    Created_Date = DateTime.Now,
                                    Created_User = item.Modified_User == null ? 1 : item.Modified_User.Value
                                };
                                _Warehouse_HistoricalRepository.Add(_Historical);
                                #endregion
                                #endregion
                            }
                        }
                        #endregion
                    }
                }
                _unitOfWork.Commit();
            }
            catch (Exception ex)
            { 
            }
            return Json(1);
        }

        public ActionResult GetAssuranceByVehicleIndentification(int VehicleIndentificationId)
        {
            try
            {
               var VehicleData= _IdentificacionVehicularRepository.GetSingle(a => a.Id == VehicleIndentificationId);

                if (VehicleData != null)
                    return Json(VehicleData.Cat_SegurosId_FK);

            }
            catch (Exception)
            {


            }

            return Json(0);
        }

        public ActionResult GetDataInvoiceTo(int PickingListId)
        {
            try
            {

                var PickingListData = _PickingListRepository.GetSingle(a => a.Id == PickingListId);

                if (PickingListData == null)
                    return Json(0);


                if (PickingListData.Sale.Sale_InvoiceTo == null)
                    return Json(1);

                int? PayMethod = 0;


                if (PickingListData.Sale.Sale_InvoiceTo.RFC == "XAXX010101000")
                    PayMethod = 1;//PUE-Pago en una sola exhibición
                else
                    PayMethod = PickingListData.Sale.Sale_InvoiceTo.SAT_PaymentMethodId_FK;
                

                return Json(
                                new
                                {
                                    WayToPay = PickingListData.Sale.Sale_InvoiceTo.SAT_WayToPayId_FK,
                                    PayMethod,
                                }
                            );
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult SendPacTraslateWitOutUUID(int IdTraslate, int Id_InvoiceParent)
        {
            try
            {
                var InvoiceParent_Data = _InvoiceRepository.GetSingle(a => a.Id == Id_InvoiceParent);
                var InvoiceTraslate_Data= _InvoiceRepository.GetSingle(a => a.Id == IdTraslate);
                if (InvoiceParent_Data == null)
                    return Json(0);

                ResponseStamped _Response = new ResponseStamped();

                _Response = SendInvoiceTransferPack(IdTraslate, InvoiceParent_Data);
            
                    

                 
                    if (!_Response.Error)
                    {
                        var InvoiceData = _InvoiceRepository.FindBy(a => a.Id == IdTraslate).FirstOrDefault();

                        if (InvoiceData != null)
                        {
                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathXml = Path.Combine(PathSystem, InvoiceTraslate_Data.Cat_CompanyId_FK.ToString(), "Traslado", InvoiceTraslate_Data.Folio.ToString(), string.Format("{0}_Timbrado.xml", InvoiceTraslate_Data.Folio));

                            string uuid = new XMlToClassCFDI(InvoiceTraslate_Data.CurrentCfdiVersion, PathXml).Get_UUID();
                            if (uuid != "")
                            {
                                InvoiceData.UUID = uuid;
                                _InvoiceRepository.Edit(InvoiceData);
                                _unitOfWork.Commit();
                            }

                        }
                    }
                

                return Json(_Response);

            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        #region POS
        [HttpPost]
        public ActionResult GetTicketsToInvoice(int CustomerId, int BranchOfficeId, DateTime DateStart, DateTime DateEnd,int? TaxId)
        {
            
            try
            {

                var BranchOfficeData = _warehouseRepository.GetSingle(a => a.Id == BranchOfficeId);
                
                if (BranchOfficeData == null )
                    return Json(0);

                //if (BranchOfficeData.ValueTaxes == null)
                //    return Json(2);

                var TaxesVal = _ValueTaxesRepository.GetSingle(a => a.Id == TaxId);

                
                if(TaxesVal==null)
                    return Json(2);

                IEnumerable<InvoicePOSVM> Items = new List<InvoicePOSVM>();
                Items = _SA_POSRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                               a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                               a.Cat_BranchOfficeId_FK == BranchOfficeId &&
                                                               a.Cat_CustomerId_FK == CustomerId &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.RetailTypeSale.ItsALayaway == false &&
                                                               a.RetailTypeSale.ItsAPayment == false &&
                                                               a.RetailTypeSale.ItsAReturn == false &&
                                                               a.RetailTypeSale.ItsACancel == false &&
                                                               a.RequireInvoice == false &&
                                                               a.Invoiced == false &&
                                                               a.SA_POSInvoice == null)
                                            .Include(a => a.Warehouse)
                                            .Include(a => a.Warehouse.ValueTaxes)
                                            .Include(a=>a.SA_POSCreditPayJoy)
                                            .Include(a=>a.SA_POSItems)
                                            .Include(a=>a.SA_POSItems.Select(b=>b.Article))
                                            .Include(a => a.SA_POSItems.Select(b => b.Article.UnitOfMeasure))
                                            .AsNoTracking()
                                            .ToList()
                                            .Select(a => new InvoicePOSVM(a, TaxesVal.Value));

                                                    //.ForEach(item => Items.Add(new InvoicePOSVM(item,TaxesVal.Value)));

                if(!Items.Any())
                    return Json(1);
                

                var vm= new InvoiceVM() {
                    Lst_PosItems = Items.ToList(), 
                    WithIVA = true, 
                    IVA =TaxesVal.Value
                };
                return PartialView("pvTbodyPosItemsToInvoice",  vm);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        #endregion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetInvoicesToLink(int CustomerId, int TypeRelationSAT)
        {
            List<int> StatusAEvitar = new List<int>{8,9,10,15};

            DateTime DateStar = DateTime.Now.AddMonths(-12);

            List<InvoicesRelatedVM> Invoices = new List<InvoicesRelatedVM>();
            string TypeRelationCodeSAT = _RepositorySAT_TypeRelation.FindBy(a => a.Id == TypeRelationSAT)
                                                                    .Select(a=>a.Code)
                                                                    .FirstOrDefault();
            if (string.IsNullOrEmpty(TypeRelationCodeSAT))
                return Json(0);

            switch (TypeRelationCodeSAT)
            {
                case "04"://Sustitución de los CFDI previos
                    Invoices = _InvoiceRepository.FindBy(a =>
                                                       a.Created_Date >= DateStar &&
                                                       a.Cat_CustomerId_FK == CustomerId &&
                                                       a.InvoiceStatusId_FK==9 &&
                                                       a.Cat_TypeInvoiceId_FK == 1 
                                                       )
                                             .AsNoTracking()
                                             .ToList().Select(a => new InvoicesRelatedVM(a))
                                             .ToList();
                    break;
                case "07"://CFDI por aplicación de anticipo
                    Invoices = _InvoiceRepository.FindBy(a =>
                                                       a.Created_Date >= DateStar &&
                                                       a.Cat_CustomerId_FK == CustomerId &&
                                                       !StatusAEvitar.Contains(a.InvoiceStatusId_FK) &&
                                                       (a.Cat_TypeInvoiceId_FK == 4) &&
                                                       ( a.InvoiceInvoicesRelatedOR.Any() == false || a.InvoiceInvoicesRelatedOR.All(b=>b.Invoice_AP.InvoiceStatusId_FK==9))
                                                       )

                                             .AsNoTracking()
                                             .ToList().Select(a => new InvoicesRelatedVM(a))
                                             .ToList();
                    break;
            }

           


            InvoiceVM vm = new InvoiceVM
            {
                Lst_InvoicesRelated = Invoices
            };

            return PartialView("_pvModalInvoicesToLinkTBody", vm);

        }
        #endregion

        #region Private

        public void GetViewbags()
        {

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);
            ViewBag.RetentionLocal = _ComboBoxExtensions.GetValueTaxes(eClassTaxes.RetencionLocal, eTaxes.IVA, true); 
            ViewBag.TaxesIVAT = _ComboBoxExtensions.GetValueTaxes(eClassTaxes.Trasladado, eTaxes.IVA, true);

            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");
            bool ZeroRate = CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.TypeSales = _ComboBoxExtensions.GetTypeSales(CurrentCompanyId);//GetTypeSale(DataCompany.CompanySystemAlteration);
            ViewBag.RewritingPaymentMethods = CompanySystemAlteration.RewritingPaymentMethods;
            ViewBag.DoesInvoicingHandleDiscount = CompanySystemAlteration.DoesInvoicingHandleDiscount;
            ViewBag.SummaryInvoice_ItemizedInvoice = CompanySystemAlteration.SummaryInvoice_ItemizedInvoice;

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true,false);//SOlo warehouses Facturables

            
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;

            ViewBag.InvRetencionLocal = CompanySystemAlteration.InvRetencionLocal;
            ViewBag.SatUsoCFDI = _ComboBoxExtensions.GetUsoCFDI(true);

            ///defaults
            ViewBag.SAT_WayToPayId = _SAT_PaymentMethodRepository.FindBy(x => x.Active).FirstOrDefault().Id;
            ViewBag.SAT_PaymentMethodId = _SAT_PaymentMethodRepository.FindBy(x => x.Active).FirstOrDefault().Id;
            ViewBag.SAT_TypeRelation = _ComboBoxExtensions.GetSAT_TypeRelation(true,new List<string>() { "04", "07"});


            ViewBag.DateConfig = false;

            if (User.IsInRole("DateConfig"))
                ViewBag.DateConfig = true;
        }
        private ResponseStamped SendInvoicePack(int IdInvoice)
        {
            try
            {
                var _Company = _CompanyRepository.GetSingle(x=>x.Id==CurrentCompanyId);


                int Company = 0;
                string FolioInvoice = "";
                RingingData data = new RingingData();
                decimal retention = 0;
                decimal Exchangerate_US = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                //var dataInvoiceLocal = _InvoiceRepository.FindBy(a => a.Id == IdInvoice).FirstOrDefault();

                var dataInvoiceLocal = _InvoiceRepository.GetSingle(
                   a => a.Id == IdInvoice
                   , a => a.SAT_WayToPay
                   , a => a.SAT_PaymentMethod
                   , a=>a.PaymentTerms
                   , a => a.Company
                   , a=>a.Company.SAT_TaxRegime
                   , a => a.CFDI_InvoiceItem
                   , a => a.SAT_UseCFDI
                   , a => a.CFDI_InvoiceItem.Select(s => s.Article)
                   , a=>a.CFDI_InvoiceItem.Select(s=>s.Article.UnitOfMeasure)
                   , a => a.CFDI_InvoiceItem.Select(b => b.PickingListItem.SaleItem.Sale)
                   , a=>a.LegendInvoice
                   , a => a.ValueTaxes_RL
                   , a=>a.InvoiceInvoicesRelatedAP.Select(b=>b.Invoice_OR)
                   , a => a.InvoiceInvoicesRelatedAP.Select(b => b.SAT_TypeRelation)
                   );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                if (dataInvoiceLocal.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);


                Company = dataInvoiceLocal.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.Folio.ToString();
                 
                
                ///Comprobante
                data.DataComprobante = new DataComprobante
                {


                    //datos de comprobamte 
                    TipoDeComprobante = "I",
                    MetodoPago = dataInvoiceLocal.SAT_PaymentMethod.Code,//// "PUE";
                    Serie = dataInvoiceLocal.Company.CompanyStartFolio.PrefixInvoice,
                    CondicionesDePago=dataInvoiceLocal.PaymentTerms.Name
                  
                };

                /// para irg y cliente  NILFISK DE MEXICO MANUFACTURING 
                if (_Company.RFC.Trim() == "IRG0706078Q1" && dataInvoiceLocal.Customer.RFC.Trim() == "NAM080908U60")
                {
                    data.DataComprobante.CondicionesDePago = dataInvoiceLocal.PurchaseOrder;
                }


                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataInvoiceLocal.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataInvoiceLocal.Company.LegalName
                };

                if (dataInvoiceLocal.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataInvoiceLocal.Company.SAT_TaxRegime.Name;

                //receptor
                data.DataReceptor = new DataReceptor
                {
                    RFC = dataInvoiceLocal.Customer.RFC,
                    UsoCFDI =dataInvoiceLocal.SAT_UseCFDI.Code, 
                    RegimenFiscalReceptor = dataInvoiceLocal.Customer.SAT_TaxRegime?.Code,
                    

                };

                /*=======================================================================================================================================================
             * Nodo UUIDs Relacionados
            ========================================================================================================================================================*/
                if (dataInvoiceLocal.InvoiceInvoicesRelatedAP.Any())
                {
                    data.CFDIRelacionados = new CFDIRelacionados();
                    

                    var  CfdisRelacionados = dataInvoiceLocal.InvoiceInvoicesRelatedAP.Select(a => new ComprobanteCfdiRelacionadosCfdiRelacionado() {UUID= a.Invoice_OR.UUID }).ToList();

                   


                    data.CFDIRelacionados.ListCFDIRelacionado = CfdisRelacionados;
                    data.CFDIRelacionados.TipoRelacion = dataInvoiceLocal.InvoiceInvoicesRelatedAP.First()?.SAT_TypeRelation.Code;

                }
                



                bool Foreign = dataInvoiceLocal.Customer.Foreign;
             
                data.DataReceptor.RazonSocial = dataInvoiceLocal.Customer.CustomerBillTo.LegalName;
                

                if(string.Equals(data.DataReceptor.RFC, "XAXX010101000"))
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Company.PostalCode;
                else
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Customer.CustomerBillTo.PostalCode;

                //XEXX010101000
                if (dataInvoiceLocal.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Sale_InvoiceTo != null)
                {
                    Sale_InvoiceTo sale_InvoiceTo = dataInvoiceLocal.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Sale_InvoiceTo;
                    data.DataReceptor.RFC = sale_InvoiceTo.RFC;
              
                    if (sale_InvoiceTo.RFC == "XAXX010101000" )
                        data.DataReceptor.DomicioFIscal = sale_InvoiceTo.Sale.Company.PostalCode;
                    else
                    {
                        data.DataReceptor.RazonSocial = sale_InvoiceTo.LegalName;
                        data.DataReceptor.DomicioFIscal = sale_InvoiceTo.PostalCode;
                    }
                }
                else
                {
                    if (Foreign)
                    {
                        data.DataReceptor.RFC = "XEXX010101000";
                        data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Customer.Company.PostalCode;

                        if (dataInvoiceLocal.CFDI_InvoiceItem != null)
                        {
                            if (dataInvoiceLocal.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.CustomerShipTo.TypeOperationId == 2)
                            {
                                data.DataReceptor.RecidenciaFIscal = dataInvoiceLocal.Customer.CustomerBillTo.City.State.Country.Code;
                                data.DataReceptor.NumRegIdTrib = dataInvoiceLocal.Customer.RFC;
                            }
                        }
                    }
                }


                if (dataInvoiceLocal.Retention_Local)
                {
                    data.Imp_local = new Imp_local.ImpuestosLocales();
                    data.Imp_local.TotaldeRetenciones = dataInvoiceLocal.RetentionAmount_Local.Value;
                    data.Imp_local.TotaldeTraslados = 0;

                    List<Imp_local.ImpuestosLocalesRetencionesLocales> regimenes = new List<Imp_local.ImpuestosLocalesRetencionesLocales>
                        {
                            new Imp_local.ImpuestosLocalesRetencionesLocales()
                            {
                                ImpLocRetenido = dataInvoiceLocal.ValueTaxes_RL.TaxClass.Name,
                                TasadeRetencion =  Tofixed._Tofixed(dataInvoiceLocal.ValueTaxes_RL.Value,2).ToString(),
                                Importe =  Tofixed._Tofixed(dataInvoiceLocal.RetentionAmount_Local.Value,2).ToString()
                            }
                        };
                    data.Imp_local.Items = regimenes.ToArray();
                }




                //List<Commodity> Commodities = new List<Commodity>();
                List<ComercioExterior20.ComercioExteriorMercancia> comercioExteriorMercancias = new List<ComercioExterior20.ComercioExteriorMercancia>();

                /*=======================================================================================================================================================
             * Nodo conceptos
            ========================================================================================================================================================*/


                if (dataInvoiceLocal.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceItem.Where(w=> w.UnitPrice!=0))
                    {

                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = decimal.Round(item.Quantity, 2),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Unidad = item.Article.UnitOfMeasure.DescriptionSAT,
                            Descripcion = _Company.RFC== "IAN8606128Y9"? item.Article.Name : item.Article.SAT_ProdServ_Key + "/" + item.Article.SAT_ProdServ_KeyDescription + "/" + item.Article.Name, //item.Article.Name,
                            ValorUnitario =decimal.Round(item.UnitPrice, 6)
                            
                             
                        };

                        if (!string.IsNullOrEmpty(item.Article.TariffFraction))
                            oConcepto.NoIdentificacion = item.Article.TariffFraction;

                            oConcepto.ValorUnitario =decimal.Round(oConcepto.ValorUnitario, 6);


                        oConcepto.Importe =decimal.Round(oConcepto.Cantidad * oConcepto.ValorUnitario, 6);
                        if (item.Discount != null)
                            oConcepto.Descuento = item.Discount.Value;
                            
                        
                        //oConcepto.Descuento = 0.0m;
                        item.UnitPrice = oConcepto.ValorUnitario; 
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _InvoiceItemRepository.Edit(item);

                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                        List<ComprobanteConceptoImpuestosRetencion> lstImpuestosRetenidos = new List<ComprobanteConceptoImpuestosRetencion>();

                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado();

                        //if (!item.PickingListItem.SaleItem.Sale.Customer.Foreign && item.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                        //{ 
                        decimal TasaIva = dataInvoiceLocal.IVA/100;///0.160000m;

                        if (item.PickingListItem.SaleItem.ZeroRate || 
                            item.PickingListItem.SaleItem.Sale.Customer.Foreign || 
                            item.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId==1)
                                TasaIva = 0.000000m; 

                        var BaseOperaciones = decimal.Round(item.Amount, 6);

                        if (item.Discount != null)
                        {
                            BaseOperaciones -= item.Discount.Value; 
                            oImpuestoTrasladado.Base = decimal.Round(BaseOperaciones, 6); 
                        }
                        else
                        {
                            oImpuestoTrasladado.Base = BaseOperaciones;//Tofixed._Tofixed(item.Amount, 2);
                        }  

                        if (item.CFDI_InvoiceItemTaxes!=null && item.CFDI_InvoiceItemTaxes.Any())
                        { 
                            if (item.PickingListItem.SaleItem.Article.Sys_TypeTaxeId_FK == 2)//impuestos incluidos
                            {
                                if(item.Invoice.InvoiceTaxSummary==false)//impuestos desglosados
                                {
                                    decimal UnitPriceTax = 0, IvaSubtotal = 0, UnitPriceWithTax = item.UnitPrice, BaseIva = 0;

                                    if (item.SaleItem != null)
                                        if (item.UnitPrice != item.SaleItem.UnitPrice)
                                        {
                                            UnitPriceWithTax = item.SaleItem.UnitPrice;
                                        }

                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                    {
                                        ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                            Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                        };

                                        impuestoTrasladado.Base = oConcepto.Cantidad;
                                        impuestoTrasladado.TasaOCuota = tax.Value;


                                        impuestoTrasladado.Importe = decimal.Round((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 6);

                                        tax.Total = impuestoTrasladado.Importe;

                                        _CFDI_InvoiceItemTaxesRepository.Edit(tax);

                                        if (tax.Iva)
                                        {
                                            BaseIva += (tax.Value * oConcepto.Cantidad);
                                            UnitPriceTax += decimal.Round(tax.Value, 6);
                                            IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                        }
                                        else
                                        {
                                            UnitPriceWithTax -= decimal.Round(tax.Value, 6);

                                        } 
                                        lstImpuestosTrasladados.Add(impuestoTrasladado);
                                    } 

                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                    { 
                                        oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                        oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();


                                        oImpuestoTrasladado.TasaOCuota = tax.Value;

                                        item.UnitPrice = (decimal.Round((UnitPriceWithTax / (1 + (tax.Value / 100))) - UnitPriceTax, 6));
                                        BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                        oImpuestoTrasladado.Base = decimal.Round( BaseIva,2);


                                        IvaSubtotal += (tax.Value * item.UnitPrice) / 100;

                                        oImpuestoTrasladado.TasaOCuota = TasaIva;
                                        oImpuestoTrasladado.Importe = decimal.Round(IvaSubtotal * oConcepto.Cantidad, 6); //((item.UnitPrice * tax.Value) / 100) * oImpuestoTrasladado.Base;

                                        tax.Total = oImpuestoTrasladado.Importe;

                                        oConcepto.ValorUnitario = decimal.Round(item.UnitPrice, 6);
                                        oConcepto.Importe = decimal.Round(item.UnitPrice * oConcepto.Cantidad, 6);


                                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);

                                        _CFDI_InvoiceItemTaxesRepository.Edit(tax);
                                    }
                                }
                                else//Resumen de simpuestos 
                                {
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                    decimal UnitPriceTax = 0, IvaSubtotal = 0, UnitPriceWithTax = item.UnitPrice, BaseIva = 0;
                                    decimal impuestoEstatal = 0;
                                    
                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                    {
                                        ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                        {
                                            TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                            Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                        };

                                        impuestoTrasladado.Base = oConcepto.Cantidad;
                                        impuestoTrasladado.TasaOCuota = tax.Value;


                                        impuestoTrasladado.Importe = decimal.Round((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 6);

                                        tax.Total = impuestoTrasladado.Importe;

                                        _CFDI_InvoiceItemTaxesRepository.Edit(tax);

                                        if (tax.Iva)
                                        {
                                            BaseIva += (tax.Value * oConcepto.Cantidad);
                                            UnitPriceTax += decimal.Round(tax.Value, 6);
                                            IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                        }
                                        else
                                        {
                                            UnitPriceWithTax -= decimal.Round(tax.Value, 6);
                                            impuestoEstatal+= decimal.Round(tax.Value, 6);
                                        }



                                        lstImpuestosTrasladados.Add(impuestoTrasladado);
                                    }


                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                    {


                                        oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                        oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();
                                        oImpuestoTrasladado.TasaOCuota = tax.Value;


                                        oConcepto.ValorUnitario = decimal.Round(item.UnitPrice, 6);
                                        oConcepto.Importe = decimal.Round(item.UnitPrice * oConcepto.Cantidad, 6);


                                        decimal UnitPrice =  (decimal.Round((item.UnitPrice-impuestoEstatal) / (1 + (tax.Value / 100)) - UnitPriceTax, 6));


                                        //BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                        oImpuestoTrasladado.Base = decimal.Round( (oConcepto.Importe - (impuestoEstatal * oConcepto.Cantidad)),6);///BaseIva;


                                        IvaSubtotal += (tax.Value * UnitPrice) / 100;

                                        oImpuestoTrasladado.TasaOCuota = TasaIva;
                                        oImpuestoTrasladado.Importe = decimal.Round( (oImpuestoTrasladado.Base * tax.Value) / 100,6);
                                            //Tofixed._Tofixed(IvaSubtotal * oConcepto.Cantidad, 6); //((item.UnitPrice * tax.Value) / 100) * oImpuestoTrasladado.Base;

                                        tax.Total = oImpuestoTrasladado.Importe;


                                        lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>
                                        {
                                            oImpuestoTrasladado
                                        };

                                        _CFDI_InvoiceItemTaxesRepository.Edit(tax);
                                    }

                                }
                            }
                            else//impuestos no incluidos
                            {

                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.Percentage))
                                {
                                    ///if (tax.ValueTaxes.TaxClassId_FK == 1)//1=Traslado

                                    ComprobanteConceptoImpuestosTraslado impuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                                    {
                                        TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota",
                                        Impuesto = tax.ValueTaxes.Taxes.Code.ToString(),

                                    };

                                    impuestoTrasladado.Base = oConcepto.Cantidad;
                                    impuestoTrasladado.TasaOCuota = tax.Value;


                                    impuestoTrasladado.Importe = decimal.Round((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 6);

                                    tax.Total = impuestoTrasladado.Importe;

                                    _CFDI_InvoiceItemTaxesRepository.Edit(tax);

                                    if (tax.Iva)
                                        oImpuestoTrasladado.Base += impuestoTrasladado.Importe;



                                    lstImpuestosTrasladados.Add(impuestoTrasladado);
                                }

                                foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                {

                                    oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                    oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();




                                    oImpuestoTrasladado.TasaOCuota = TasaIva;
                                    oImpuestoTrasladado.Importe = decimal.Round((oImpuestoTrasladado.Base * TasaIva), 6);
                                    tax.Total = oImpuestoTrasladado.Importe;


                                    lstImpuestosTrasladados.Add(oImpuestoTrasladado);

                                    _CFDI_InvoiceItemTaxesRepository.Edit(tax);
                                }
                            }
                        }
                        else
                        {
                            oImpuestoTrasladado.TasaOCuota = TasaIva;//!item.PickingListItem.SaleItem.ZeroRate?0.160000m:0.0m;
                            oImpuestoTrasladado.TipoFactor = "Tasa";
                            oImpuestoTrasladado.Impuesto = "002";
                            //oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * .16m), 2);
                            oImpuestoTrasladado.Importe = decimal.Round((oImpuestoTrasladado.Base * TasaIva), 6);


                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                        }

                       //if(dataInvoiceLocal.DiscountRate==null || dataInvoiceLocal.DiscountRate < 100)
                        //{
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray()
                            };

                          
                            if (item.Invoice.Retention)
                            {

                                ComprobanteConceptoImpuestosRetencion impuestosRetencion = new ComprobanteConceptoImpuestosRetencion
                                {
                                    Base = BaseOperaciones, //Tofixed._Tofixed(item.Amount, 2),
                                    TasaOCuota = item.Invoice.RetentionRate.Value / 100,
                                    TipoFactor = "Tasa",
                                    Impuesto = "002",
                                    Importe = decimal.Round((BaseOperaciones * item.Invoice.RetentionRate.Value) / 100, 6)// item.RetentionAmount.Value, 2)
                                };
                                lstImpuestosRetenidos.Add(impuestosRetencion);

                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                {
                                    Traslados = lstImpuestosTrasladados.ToArray(),
                                    Retenciones = lstImpuestosRetenidos.ToArray()
                                };
                            }
                            else
                            {
                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                {
                                    Traslados = lstImpuestosTrasladados.ToArray(),
                                };
                            }
                        //}
                           
                        //}
                    
                        
                        /*=======================================================================================================================================================
                         * Nodo mercnacia para comercio exterior
                         ========================================================================================================================================================*/
                        if (item.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId == 2)
                        {
                            if ((item.PickingListItem.SaleItem.Article.StandardMeasurement == null || item.PickingListItem.SaleItem.Article.StandardMeasurement <= 0) &&
                               item.PickingListItem.SaleItem.Article.TariffFraction == null || item.PickingListItem.SaleItem.Article.TariffFraction == "" &&
                               item.PickingListItem.SaleItem.Article.SAT_CustomsUnitOfMeasureId_FK == null &&
                               item.PickingListItem.SaleItem.Article.Cat_BrandId_FK == null 
                                )
                            {
                                return new ResponseStamped(Resource.ErrorDataForeignTrade, true);
                            }


                            try
                            {

                                //bool AddNewItemcommodity = false;
                                bool NewItemCE = true;
                                oConcepto.NoIdentificacion = item.Article.Code;//string.Format("{0}{1}", item.Article.Code, item.Article.Name);

                                if(comercioExteriorMercancias!=null && comercioExteriorMercancias.Count > 0)
                                {
                                    if (comercioExteriorMercancias.Any(a => a.NoIdentificacion == oConcepto.NoIdentificacion && a.FraccionArancelaria == item.Article.TariffFraction))
                                    {

                                        var mercancia = comercioExteriorMercancias.Where(a => a.NoIdentificacion == oConcepto.NoIdentificacion && a.FraccionArancelaria == item.Article.TariffFraction).FirstOrDefault();
                                        if (mercancia != null)
                                        {
                                            if (dataInvoiceLocal.Cat_CurrencyId_FK == 2)
                                                mercancia.ValorDolares += oConcepto.Importe;
                                            else
                                                mercancia.ValorDolares += (oConcepto.Importe * item.Invoice.ExchangeRate) / Exchangerate_US;

                                            mercancia.ValorDolares = decimal.Round(mercancia.ValorDolares, 2);

                                            mercancia.CantidadAduana += decimal.Round(oConcepto.Cantidad * item.PickingListItem.SaleItem.Article.StandardMeasurement.Value, 3);

                                            NewItemCE = false;
                                        }
                                    }
                                }

                                if (NewItemCE)
                                {
                                    ComercioExterior20.ComercioExteriorMercancia Mercancia = new ComercioExterior20.ComercioExteriorMercancia()
                                    {

                                        CantidadAduana = decimal.Round(oConcepto.Cantidad * item.PickingListItem.SaleItem.Article.StandardMeasurement.Value, 3),
                                        CantidadAduanaSpecified = true,
                                        FraccionArancelaria = item.Article.TariffFraction,
                                        FraccionArancelariaSpecified = !string.IsNullOrEmpty(item.Article.TariffFraction),
                                        NoIdentificacion = oConcepto.NoIdentificacion,
                                        UnidadAduana = item.PickingListItem.SaleItem.Article.SAT_CustomsUnitMeasurement.Code,
                                        
                                        UnidadAduanaSpecified = !string.IsNullOrEmpty(item.PickingListItem.SaleItem.Article.SAT_CustomsUnitMeasurement.Code),
                                       
                                        

                                    };
                                    Mercancia.ValorDolares = decimal.Round((dataInvoiceLocal.Cat_CurrencyId_FK == 2 ? oConcepto.Importe : (oConcepto.Importe * item.Invoice.ExchangeRate) / Exchangerate_US), 6);
                                    Mercancia.ValorUnitarioAduana = decimal.Round(Mercancia.ValorDolares / Mercancia.CantidadAduana, 6);
                                    Mercancia.ValorUnitarioAduanaSpecified = true;

                                    comercioExteriorMercancias.Add(Mercancia);
                                }
                            }
                            catch 
                            {

                                return new ResponseStamped(Resource.ErrorDataForeignTrade, true);
                            }
                          

                        }

                        lstConceptos.Add(oConcepto);

                        

                    }
                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                   

                    
                }

                /*=======================================================================================================================================================
                 * Nodo Leyendas
                ========================================================================================================================================================*/


                if (dataInvoiceLocal.LegendInvoice != null)
                {

                    LeyendasFiscales leyenda = new LeyendasFiscales();
                    List<LeyendasFiscalesLeyenda> Lst_leyendas = new List<LeyendasFiscalesLeyenda>();

                    LeyendasFiscalesLeyenda LeyendaFiscal = new LeyendasFiscalesLeyenda
                    {
                        textoLeyenda = dataInvoiceLocal.LegendInvoice.Description
                    };


                    if (dataInvoiceLocal.LegendInvoice.TaxProvision != "" && dataInvoiceLocal.LegendInvoice.TaxProvision != null)
                    {
                        if(dataInvoiceLocal.LegendInvoice.TaxProvision.Length>=1)
                            LeyendaFiscal.disposicionFiscal = dataInvoiceLocal.LegendInvoice.TaxProvision;
                    }

                    if (dataInvoiceLocal.LegendInvoice.Rule != "" && dataInvoiceLocal.LegendInvoice.Rule != null)
                    {
                        if(dataInvoiceLocal.LegendInvoice.Rule.Length>=1)
                            LeyendaFiscal.norma = dataInvoiceLocal.LegendInvoice.Rule;
                    }

                   
                    Lst_leyendas.Add(LeyendaFiscal);
                    leyenda.Leyenda = Lst_leyendas.ToArray();

                    DataLeyendasFiscales dataLeyendas = new DataLeyendasFiscales
                    {
                        leyendasFisc = leyenda
                    };

                    data.DataLeyendasFiscales = new DataLeyendasFiscales();
                    data.DataLeyendasFiscales = dataLeyendas;
                }




               
                if (dataInvoiceLocal.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataInvoiceLocal.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataInvoiceLocal.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Company.Prefix, "SO", dataInvoiceLocal.Folio);
                data.DataComprobante.FormaPago = dataInvoiceLocal.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.0Folio;
                data.DataComprobante.CondicionesDePago = dataInvoiceLocal?.PaymentTerms?.Name;


                if (_Company.RFC.Trim() == "IRG0706078Q1" && dataInvoiceLocal.Customer.RFC.Trim() == "NAM080908U60")
                {
                    data.DataComprobante.CondicionesDePago = dataInvoiceLocal.PurchaseOrder;
                }

                var _Subtotal = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe);
                data.DataComprobante.SubTotal = Math.Round(_Subtotal, 2, MidpointRounding.AwayFromZero);//dataInvoiceLocal.Total;
                data.DataComprobante.Moneda = dataInvoiceLocal.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataInvoiceLocal.PurchaseOrder;

                data.DataComprobante.Total = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2, MidpointRounding.AwayFromZero);//dataInvoiceLocal.Total;
                data.DataComprobante.Descuento = (dataInvoiceLocal.DiscountAmount == null ? 00 : dataInvoiceLocal.DiscountAmount.Value);

            

                if (dataInvoiceLocal.Customer.Foreign)
                    data.DataComprobante.Total = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2, MidpointRounding.AwayFromZero);//dataInvoiceLocal.Total;
                else
                {
                    if (data.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                        decimal descuento = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Descuento); //dataInvoiceLocal.Total; 

                        decimal impuesto =Math.Round( data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe)),2,MidpointRounding.AwayFromZero);

                        data.DataComprobante.Total = Math.Round((impuesto + (sub-descuento)), 2, MidpointRounding.AwayFromZero); ////el IVA se busacara por cliente

                        if (dataInvoiceLocal.Retention)
                        {
                            retention = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe)),2, MidpointRounding.AwayFromZero);
                            data.DataComprobante.Total -= retention;
                        }
                    }
                }

                if (dataInvoiceLocal.Retention_Local)
                { 
                    data.DataComprobante.Total -= dataInvoiceLocal.RetentionAmount_Local.Value;
                }
                data.DataComprobante.Total -= data.DataComprobante.Descuento;

                dataInvoiceLocal.Total = data.DataComprobante.Total;
                dataInvoiceLocal.ToPay = data.DataComprobante.Total;
                dataInvoiceLocal.SubTotal = data.DataComprobante.SubTotal;
                dataInvoiceLocal.RetentionAmount = retention;
                
                _InvoiceRepository.Edit(dataInvoiceLocal);
                _unitOfWork.Commit();


                /*=======================================================================================================================================================
                *Nodo comercio exterior
                 ======================================================================================================================================================== */


                if (dataInvoiceLocal.CustomerShipTo.TypeOperationId == 2)///para comercio exterior
                {
                    try
                    {
                        ComercioExterior20.ComercioExterior comercioExterior20 = new ComercioExterior20.ComercioExterior
                        {
                            MotivoTraslado = "",


                            CertificadoOrigen = 0,//0 = No Funge como certificado de origen 1 = Funge como certificado de origen.
                            TipoCambioUSD = decimal.Parse(string.Format("{0:0.0000}", _CurrencyRepository.GetExchangeRateOfCurrency(2))),//2=dolar USD
                            Incoterm = dataInvoiceLocal.Customer.Incoterm.Code,
                            TotalUSD =decimal.Round( comercioExteriorMercancias.Sum(a => a.ValorDolares),2),
                            IncotermSpecified = true,
                            ClaveDePedimento = "A1",
                        };
                    

                        if (comercioExterior20.CertificadoOrigen == 1)
                            comercioExterior20.NumCertificadoOrigen = string.Format("{0}-{1}", dataInvoiceLocal.Company.CompanyStartFolio.PrefixInvoice, dataInvoiceLocal.Folio);
                       


                        int city = int.Parse(dataInvoiceLocal.Company.City.Code);

                        comercioExterior20.Emisor = new ComercioExterior20.ComercioExteriorEmisor()
                        {
                            Domicilio = new ComercioExterior20.ComercioExteriorEmisorDomicilio()
                            {
                                CodigoPostal = dataInvoiceLocal.Company.PostalCode.ToString(),
                                Pais = dataInvoiceLocal.Company.City.State.Country.Code,
                                Estado = dataInvoiceLocal.Company.City.State.CustomCode,
                                Municipio = city < 100 ? string.Format("0{0}", dataInvoiceLocal.Company.City.Code) : dataInvoiceLocal.Company.City.Code,
                                MunicipioSpecified=true,
                                //Locality = dataInvoiceLocal.Company.City.Code,
                                Colonia = dataInvoiceLocal.Company.Colony,
                                Calle = dataInvoiceLocal.Company.Street,
                                NumeroExterior = dataInvoiceLocal.Company.OutdoorNumber,
                                

                            },
                            //Curp="",
                            
                        };
                        
                        comercioExterior20.Receptor = new ComercioExterior20.ComercioExteriorReceptor()
                        {
                            NumRegIdTrib = dataInvoiceLocal.Customer.RFC,
                            
                            Domicilio = new ComercioExterior20.ComercioExteriorReceptorDomicilio()
                            {
                                CodigoPostal = dataInvoiceLocal.Customer.PostalCode,
                                Pais = dataInvoiceLocal.Customer.City.State.Country.Code,
                                Estado = dataInvoiceLocal.Customer.City.State.CustomCode,
                                Calle = dataInvoiceLocal.Customer.Street,
                                Municipio = dataInvoiceLocal.Customer.City.Code,
                                
                                Referencia = dataInvoiceLocal.Customer.ReferenceStreet,
                                Colonia = dataInvoiceLocal.Customer.Colony,
                                NumeroExterior = dataInvoiceLocal.Customer.OutdoorNumber,

                            },
                   
                        };
                        List<ComercioExterior20.ComercioExteriorDestinatario> Lst_CEDestinatario = new List<ComercioExterior20.ComercioExteriorDestinatario>();
                        List<ComercioExterior20.ComercioExteriorDestinatarioDomicilio> comercioExteriorDestinatarioDomicilios = new List<ComercioExterior20.ComercioExteriorDestinatarioDomicilio>
                        {
                            new ComercioExterior20.ComercioExteriorDestinatarioDomicilio
                            {

                                CodigoPostal = dataInvoiceLocal.CustomerShipTo.PostalCode,
                                Pais = dataInvoiceLocal.CustomerShipTo.City.State.Country.Code,
                                Estado = dataInvoiceLocal.CustomerShipTo.City.State.CustomCode,
                                Municipio = dataInvoiceLocal.CustomerShipTo.City.Code,
                                Colonia = dataInvoiceLocal.CustomerShipTo.Colony,
                                NumeroExterior = dataInvoiceLocal.CustomerShipTo.OutdoorNumber,
                                Referencia = dataInvoiceLocal.CustomerShipTo.ReferenceStreet,
                                 Calle = dataInvoiceLocal.CustomerShipTo.Street,
                                 

                            }
                          
                        };
                        
                        Lst_CEDestinatario.Add(new ComercioExterior20.ComercioExteriorDestinatario() {
                            NumRegIdTrib = dataInvoiceLocal.CustomerShipTo.TAxId,
                            Nombre= dataInvoiceLocal.CustomerShipTo.Name,
                            Domicilio= comercioExteriorDestinatarioDomicilios.ToArray()
                            
                        });


                        comercioExterior20.Mercancias = comercioExteriorMercancias.ToArray();
                        comercioExterior20.Destinatario = Lst_CEDestinatario.ToArray();
                        data.ComercioExterior20 = comercioExterior20;

                   
                    }
                    catch 
                    {

                        return new ResponseStamped(Resource.ErrorDataForeignTrade, true);
                    }
                   
                    
                }

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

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

                return stamped.NewStamped(data,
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

            catch(Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
                //return false;
            }
        }


        private ResponseStamped SendInvoicePackNC(int Id, CFDI_Invoice origin)
        {
            try
            {
                bool Immex = false;

                Immex = origin.CFDI_InvoiceItem.Any(a => a.SaleItem.Sale.CustomerShipTo.TypeOperationId == 1);

                int Company = 0;
                //string FolioInvoice = "";
                RingingData data = new RingingData();
                var dataCreditNote = _InvoiceRepository.GetSingle(a => a.Id == Id, 
                                                                  a => a.SAT_PaymentMethod, 
                                                                  a => a.SAT_WayToPay, 
                                                                  a => a.SAT_UseCFDI, 
                                                                  a => a.Company, 
                                                                  a=>a.Company.SAT_TaxRegime,
                                                                  a => a.Customer, 
                                                                  a => a.CFDI_InvoiceItem.Select(s => s.Article), 
                                                                  a => a.Currency);

                if (dataCreditNote == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataCreditNote.Cat_CompanyId_FK;

                ///Facturas relacionadas
                ///
                data.CFDIRelacionados = new CFDIRelacionados();
                List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string ParameterInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);


                Stamped timbre = new Stamped();


                ComprobanteCfdiRelacionadosCfdiRelacionado cfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado
                {
                    UUID = origin.UUID
                };
                list.Add(cfdiRelacionado);


                data.CFDIRelacionados.ListCFDIRelacionado = list;
                data.CFDIRelacionados.TipoRelacion = "03";

                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataCreditNote.Company.RFC,
                    RegimenFiscal = "601",
                    RazonSocial = dataCreditNote.Company.LegalName
                };

                if (dataCreditNote.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataCreditNote.Company.SAT_TaxRegime.Name;


                //receptor


                data.DataReceptor = new DataReceptor
                {
                    RFC = dataCreditNote.Customer.RFC,
                    UsoCFDI = dataCreditNote.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataCreditNote.Customer.SAT_TaxRegime?.Code,


                };

                //XEXX010101000
                if (dataCreditNote.Customer.Foreign)
                {
                    data.DataReceptor.RFC = "XEXX010101000";
                }
                else
                    data.DataReceptor.RFC = dataCreditNote.Customer.RFC;


           


                if (dataCreditNote.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                data.DataReceptor.RazonSocial = dataCreditNote.Customer.CustomerBillTo.LegalName;
                data.DataReceptor.UsoCFDI = dataCreditNote.SAT_UseCFDI.Code;// "P01";
                data.DataReceptor.DomicioFIscal = dataCreditNote.Customer.CustomerBillTo.PostalCode;


                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataCreditNote.Company.PostalCode;

                //concepto

                if (dataCreditNote.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataCreditNote.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            ValorUnitario = item.UnitPrice,
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = item.Quantity,
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat
                        };
                        oConcepto.Importe = Tofixed._Tofixed(oConcepto.Cantidad * oConcepto.ValorUnitario, 2);
                        oConcepto.Descripcion = item.Article.SAT_ProdServ_Key + "/" + item.Article.SAT_ProdServ_KeyDescription + "/" + item.Article.Name;
                        oConcepto.ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 4);
                        

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _InvoiceItemRepository.Edit(item);

                        //(if (!dataCreditNote.Customer.Foreign && !Immex)
                        //{
                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();

                            decimal TasaIva = 0.160000m;
                            if (item.Invoice.ZeroRate || dataCreditNote.Customer.Foreign || Immex)
                                TasaIva = 0.000000m;

                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {

                                Base = Tofixed._Tofixed(item.Amount, 2),//oImpuestoTrasladado.Base = 9;
                                TasaOCuota =TasaIva,// 0.160000m,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * TasaIva), 2)//oImpuestoTrasladado.Importe = 1.44m;
                            };

                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);//lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray()
                            };
                        ///}
                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataCreditNote.Company.PostalCode.ToString(),
                    TipoDeComprobante = "E",
                    MetodoPago = dataCreditNote.SAT_PaymentMethod.Code//// "PUE";
                };
                if (dataCreditNote.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataCreditNote.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataCreditNote.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataCreditNote.Company.Prefix, "SO", dataCreditNote.Folio);
                data.DataComprobante.FormaPago = dataCreditNote.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                //data.DataComprobante.Descuento = 0.0m;
                data.DataComprobante.Moneda = dataCreditNote.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataCreditNote.PurchaseOrder;

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;

               
                    if (data.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                        decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                        data.DataComprobante.Total = Tofixed._Tofixed((impuesto + sub), 2); ////el IVA se busacara por cliente
                    }
              //  }

                dataCreditNote.Total = data.DataComprobante.Total;
                dataCreditNote.ToPay = data.DataComprobante.Total;
                dataCreditNote.SubTotal = data.DataComprobante.SubTotal;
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
                    data, 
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

        //Timbrado traslado
        private ResponseStamped SendInvoiceTransferPack(int Id, CFDI_Invoice origin)
        {
            try
            {

                int Company = 0;
                //string FolioInvoice = "";
                RingingData data = new RingingData();
                var dataTranslate = _InvoiceRepository.GetSingle(
                                                                    a => a.Id == Id, 
                                                                    a => a.SAT_UseCFDI,
                                                                    a => a.Company, 
                                                                    a=>a.Company.SAT_TaxRegime,
                                                                    a => a.Customer, 
                                                                    a => a.SAT_TypeRelation, 
                                                                    a => a.SAT_TypeDocument, 
                                                                    a => a.Currency,
                                                                    a => a.CFDI_InvoiceItem.Select(s => s.Article), 
                                                                    a => a.Currency,
                                                                    a=>a.CFDI_InvoiceTransferInformation.Seguros,
                                                                    a => a.CFDI_InvoiceTransferInformation.TiposFigura,
                                                                    a => a.CFDI_InvoiceTransferInformation.Remolques,
                                                                    a => a.CFDI_InvoiceTransferInformation.Remolques.SAT_CPorte_SubTipoRemolque,
                                                                    a => a.CFDI_InvoiceTransferInformation.AutoTransporte,
                                                                    a => a.CFDI_InvoiceTransferInformation.IdentificacionVehicular,
                                                                    a => a.CFDI_InvoiceTransferInformation.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular
                                                                    );

                if (dataTranslate == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataTranslate.Cat_CompanyId_FK;

                ///Facturas relacionadas
                ///
                data.CFDIRelacionados = new CFDIRelacionados();
                List<ComprobanteCfdiRelacionadosCfdiRelacionado> list = new List<ComprobanteCfdiRelacionadosCfdiRelacionado>();
                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string ParameterInvoice = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);


                Stamped timbre = new Stamped();


                ComprobanteCfdiRelacionadosCfdiRelacionado cfdiRelacionado = new ComprobanteCfdiRelacionadosCfdiRelacionado
                {
                    UUID = origin.UUID
                };
                list.Add(cfdiRelacionado);


                data.CFDIRelacionados.ListCFDIRelacionado = list;
                data.CFDIRelacionados.TipoRelacion = dataTranslate.SAT_TypeRelation.Code; ;// "03";

                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataTranslate.Company.RFC,
                    RegimenFiscal =  "601",
                    RazonSocial = dataTranslate.Company.LegalName
                };

                if (dataTranslate.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataTranslate.Company.SAT_TaxRegime.Name;

                //receptor
                data.DataReceptor = new DataReceptor
                {
                    //RFC = dataTranslate.Company.RFC,//dataTranslate.Customer.RFC,
                    RFC=dataTranslate.Customer.RFC,
                    RazonSocial = dataTranslate.Customer.Name,//dataTranslate.Company.LegalName,
                    UsoCFDI = CurrentCfdiVersion == Model.System.enums.CfdiVersion.cfdi_33 ? "P01" : "S01",//dataTranslate.Customer.SAT_UseCFDI.Code,
                    DomicioFIscal=dataTranslate.Customer.PostalCode,//dataTranslate.Company.PostalCode,
                    RegimenFiscalReceptor = dataTranslate.Customer.SAT_TaxRegime?.Code,
                };

                //XEXX010101000

                if (dataTranslate.Customer.Foreign) 
                    data.DataReceptor.RFC = "XEXX010101000";
                //else
                //    data.DataReceptor.RFC = "XAXX010101000";


                

                

                if (dataTranslate.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                ////////// data.DataReceptor.RazonSocial = dataTranslate.Customer.CustomerBillTo.LegalName;
                ////////////data.DataReceptor.UsoCFDI = "P01";//dataTranslate.SAT_UseCFDI.Code;// 

                ////////// data.DataReceptor.DomicioFIscal = dataTranslate.Customer.PostalCode;
                ////////// ///data.DataReceptor.RecidenciaFIscal = dataTranslate.Customer?.SAT_TaxRegime?.Code;

                if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                    data.DataReceptor.DomicioFIscal = dataTranslate.Company.PostalCode;
                //concepto

                if (dataTranslate.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataTranslate.CFDI_InvoiceItem)
                    {
                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {

                            ValorUnitario = 0m,
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad =decimal.Parse( item.Quantity.ToString("0.00")),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Importe = 0m,

                            Descripcion = item.Article.SAT_ProdServ_Key + "/" + item.Article.SAT_ProdServ_KeyDescription + "/" + item.Article.Name, 
                            
                        };
                        // oConcepto.Descuento = 0.00m;

                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }

                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    //datos de comprobamte

                    CodigoPostal = dataTranslate.Company.PostalCode.ToString(),
                    TipoDeComprobante = dataTranslate.SAT_TypeDocument.Code,
                    Moneda = "XXX",
                };

                //if (dataTranslate.Currency.Code != "MXN")
                //    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataTranslate.Currency.ExchangeRate));

                data.DataComprobante.CodigoPostal = dataTranslate.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataTranslate.Company.Prefix, "T", dataTranslate.Folio);
                //data.DataComprobante.FormaPago = dataTranslate.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.Folio;
                data.DataComprobante.SubTotal = 0m;
                // data.DataComprobante.Descuento = 0.00m;
                data.DataComprobante.Moneda = dataTranslate.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataTranslate.PurchaseOrder;

                data.DataComprobante.Total = 0m;

             
                #region Carta Porte
                if (dataTranslate.CFDI_InvoiceTransferInformation != null) {

                    data.DataReceptor.RFC = dataTranslate.Company.RFC;
                    data.DataReceptor.RegimenFiscalReceptor = "601";
                    data.DataReceptor.RazonSocial = dataTranslate.Company.LegalName;
                    data.DataReceptor.UsoCFDI = CurrentCfdiVersion == Model.System.enums.CfdiVersion.cfdi_33 ? "P01" : "S01";
                    data.DataReceptor.DomicioFIscal = dataTranslate.Company.PostalCode;//dataTranslate.Company.PostalCode,
                    




                data.CartaPorte31 = new CartaPorte31.CartaPorte
                {
                    //data.CartaPorte.Ubicaciones;
                    TotalDistRec = 500.00m,
                    TotalDistRecSpecified = false,
                    TranspInternac = "No"//Sí || NO validar,
                    
                    //RegimenAduaneroSpecified = false
                      ,
                    IdCCP = Utilities.GetIdCCP()
                };

                #region Ubicacion

                var Lst_OrigenDestino = new List<CartaPorte31.CartaPorteUbicacion>
                {
                    new CartaPorte31.CartaPorteUbicacion()//Origen
                    {

                        FechaHoraSalidaLlegada = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        Domicilio = new CartaPorte31.CartaPorteUbicacionDomicilio()
                        {
                            Calle=dataTranslate.Company.Street,
                            NumeroExterior=dataTranslate.Company.OutdoorNumber,
                            CodigoPostal = dataTranslate.Company.PostalCode.ToString(),
                            Municipio=dataTranslate.Company.City.SAT_Code,
                            
                            Pais = dataTranslate.Company.City?.State?.Country?.Code,
                            Estado = dataTranslate.Company.City?.State.CustomCode,

                        },
                        TipoUbicacion = "Origen",
                        IDUbicacion = "OR000001",
                        RFCRemitenteDestinatario = dataTranslate.Company.RFC,
                        NombreRemitenteDestinatario = dataTranslate.Company.LegalName,
                        
                        //DistanciaRecorrida=500m,


                    }
                };

                    var Destino = new CartaPorte31.CartaPorteUbicacion()//Destino
                    {
                        FechaHoraSalidaLlegada = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),//origin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.RequiredDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                        Domicilio = new CartaPorte31.CartaPorteUbicacionDomicilio()
                        {
                            Calle = origin.CustomerShipTo.Street,
                            NumeroExterior = origin.CustomerShipTo.OutdoorNumber,
                            CodigoPostal = origin.CustomerShipTo.PostalCode.ToString(),
                            Municipio = origin.CustomerShipTo.City.SAT_Code,
                            Pais = origin.CustomerShipTo.City?.State?.Country?.Code,
                            Estado = origin.CustomerShipTo.City?.State.CustomCode,

                        },
                        TipoUbicacion ="Destino",
                        IDUbicacion = "DE000001",
                        RFCRemitenteDestinatario = (dataTranslate.Customer.Foreign ? "XEXX010101000" : dataTranslate.Customer.RFC),
                        NombreRemitenteDestinatario = dataTranslate.Customer.Name,
                        DistanciaRecorrida =dataTranslate.CFDI_InvoiceTransferInformation.DistanciaRecorrida ??0,
                        DistanciaRecorridaSpecified = true,
                    };
                if (Destino.RFCRemitenteDestinatario == "XEXX010101000")
                {

                        Destino.NumRegIdTrib = dataTranslate?.Customer.RFC; //origin?.CustomerShipTo?.TAxId;
                        Destino.NumEstacionSpecified = !string.IsNullOrEmpty(Destino.NumRegIdTrib);
                        if (Destino.NumEstacionSpecified)
                        {
                            Destino.ResidenciaFiscal = dataTranslate.Customer.CustomerBillTo.City?.State?.Country.Code;//origin.CustomerShipTo.City?.State?.Country?.Code;
                            Destino.ResidenciaFiscalSpecified = true;
                        }
                }

                Lst_OrigenDestino.Add(Destino);

                data.CartaPorte31.Ubicaciones = Lst_OrigenDestino.ToArray();

                #endregion

                #region Mercancias
                var  Lst_mercancias = new List<CartaPorte31.CartaPorteMercanciasMercancia>();

                foreach (var item in origin.CFDI_InvoiceItem)
                {
                    var cartaPorteMercancias = new CartaPorte31.CartaPorteMercanciasMercancia()
                    {
                        BienesTransp = item.Article.SAT_ProdServ_Key,
                        Descripcion = string.Format("{0}", item.Article.SAT_ProdServ_KeyDescription),
                        Cantidad = item.Amount,
                        ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                        PesoEnKg = item.Amount, ///Revisar como se usuara para irg
                        //MaterialPeligroso = 0,//CartaPorteMercanciasMercanciaMaterialPeligroso.No,
                        //MaterialPeligrosoSpecified=true,
                        
                        //Embalaje = "",   
                    };



                    var  _CartaPorteMercanciasMercanciaCantidadTransporta
                           = new List<CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta>
                           {
                               new CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta()
                               {

                                   Cantidad = item.Amount,
                                   IDOrigen = "OR000001",
                                   IDDestino = "DE000001"
                               }
                           };

                    cartaPorteMercancias.CantidadTransporta = _CartaPorteMercanciasMercanciaCantidadTransporta.ToArray();

                    Lst_mercancias.Add(cartaPorteMercancias);
                }
                    decimal peso = Lst_mercancias.Sum(a => a.PesoEnKg);
                data.CartaPorte31.Mercancias = new CartaPorte31.CartaPorteMercancias
                {
                    PesoBrutoTotal =peso,
                    UnidadPeso = "KGM",
                    NumTotalMercancias = Lst_mercancias.Count(),
                    Mercancia = Lst_mercancias.ToArray()
                };


                #endregion

                var CartaPorteData = dataTranslate.CFDI_InvoiceTransferInformation;

                    #region AutoTransporte

                    string NumPermisoSCT = CartaPorteData.AutoTransporte.NumPermiso;

                    if(string.IsNullOrEmpty(CartaPorteData.AutoTransporte.NumPermiso))
                        NumPermisoSCT =  "Permiso no contemplado en el catálogo";
                    var  AutoTransporte = new CartaPorte31.CartaPorteMercanciasAutotransporte
                    {
                    PermSCT = CartaPorteData.AutoTransporte.SAT_CPorte_TipoPermiso.Code,//"TPAF01",
                    NumPermisoSCT = NumPermisoSCT//"0X2XTXZ0X5X0X3X2X1X0"
                    ,
                };

                ///-------------------------------------------------------------
                ///##############Datos del vehiculo############################
                ///-------------------------------------------------------------

                if (CartaPorteData.IdentificacionVehicular != null)
                {
                    var identificacionvehicular = new CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular
                    {
                        ConfigVehicular = CartaPorteData.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular.Code,
                        PlacaVM = CartaPorteData.IdentificacionVehicular.Placa,// "501&&",///En este campo se deberá registrar la 
                                                                               //placa del vehículo en el que se realiza el traslado de bienes y / o
                                                                               //mercancías, se deben registrar solo los caracteres alfanuméricos, sin guiones y espacios
                                                                               //data.CartaPorte.Mercancias.Autotransporte
                        AnioModeloVM = CartaPorteData.IdentificacionVehicular.AnioModelo,
                        PesoBrutoVehicular = string.Format("{0:0.00}", (CartaPorteData.IdentificacionVehicular.Max_Load ?? 0))
                    };

                    AutoTransporte.IdentificacionVehicular = identificacionvehicular;
                }

                ///-------------------------------------------------------------
                ///##############Datos del seguro############################
                ///-------------------------------------------------------------

                if (CartaPorteData.Seguros != null)
                {

                    var seguro = new CartaPorte31.CartaPorteMercanciasAutotransporteSeguros
                    {
                        AseguraCarga = CartaPorteData.Seguros.AseguraCarga,// "SW Seguros",
                        AseguraRespCivil = CartaPorteData.Seguros.AseguraRespCivil,// "SW Seguros",
                        PolizaRespCivil = CartaPorteData.Seguros.PolizaRespCivil,// "123456789",
                        //AseguraMedAmbiente = CartaPorteData.Seguros,
                        //PolizaMedAmbiente = "",
                        PolizaCarga = CartaPorteData.Seguros.PolizaCarga,
                        PrimaSeguroSpecified = (CartaPorteData.Seguros.PrimaSeguro!=null && CartaPorteData.Seguros.PrimaSeguro  > 0),
                        


                    };
                        seguro.PrimaSeguro = (seguro.PrimaSeguroSpecified ? CartaPorteData.Seguros.PrimaSeguro.Value:0);

                    AutoTransporte.Seguros = seguro;
                }






                data.CartaPorte31.Mercancias.Autotransporte = AutoTransporte;
                #endregion

                #region Figura Transporte


                var  Lst_CartaPorteTiposFiguraPartesTransporte = new List<CartaPorte31.CartaPorteTiposFigura>
                {
                    new CartaPorte31.CartaPorteTiposFigura()
                    {
                        TipoFigura = CartaPorteData.TiposFigura.SAT_CPorte_TiposFigura.Code,//"01",
                        RFCFigura = CartaPorteData.TiposFigura.RFCFigura,//"CUMP391215F4A",
                        NumLicencia = CartaPorteData.TiposFigura.NumeroLiciencia,//"000004",
                        NombreFigura=CartaPorteData.TiposFigura.NombreFigura,//"juanito Perez", 
                        
                        Domicilio=new CartaPorte31.CartaPorteTiposFiguraDomicilio()
                        {
                            Calle=CartaPorteData.TiposFigura.Street,//"5 de mayo",
                             NumeroExterior=CartaPorteData.TiposFigura.OutdoorNumber,//"22",
                             Municipio=CartaPorteData.TiposFigura.City.SAT_Code,//"001",
                             Estado=CartaPorteData.TiposFigura.City.State.CustomCode,//"AGU",
                             Pais=CartaPorteData.TiposFigura.City.State.Country.Code,//"MEX",
                             CodigoPostal=CartaPorteData.TiposFigura.PostalCode,//"20174", 
                        }

                    }
                };

                data.CartaPorte31.FiguraTransporte = Lst_CartaPorteTiposFiguraPartesTransporte.ToArray();
                    data.CartaPorte31.TotalDistRec = data.CartaPorte31.Ubicaciones.Where(a => a.DistanciaRecorridaSpecified == true).Sum(a => a.DistanciaRecorrida);
                    data.CartaPorte31.TotalDistRecSpecified = true;
                #endregion
            }
                #endregion
                

                string Patxml1 = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                Stamped timbre1 = new Stamped();


                //string UserPAQ = dataTranslate.Company.UserNamePac;
                //string PassPaq = dataTranslate.Company.UserPasswordPac;
                string PassSAT = dataTranslate.Company.PasswordSAT;
                string PathCER = dataTranslate.Cat_CompanyId_FK + @"\" + dataTranslate.Company.FileName_Cer;
                string PathKEY = dataTranslate.Cat_CompanyId_FK + @"\" + dataTranslate.Company.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                Model.System.enums.PacTimbrado _PacTimbrado= Model.System.enums.PacTimbrado.SolucionFactible;


                //if (dataTranslate.Company.RFC == "LAG170918AR9")
                //{
                //    var dataCurrentPac = dataTranslate.Company.ConfigPACS.Where(a => a.PACId == Model.System.enums.PacTimbrado.SolucionFactible).FirstOrDefault();

                //    //_PacTimbrado = Model.System.enums.PacTimbrado.SolucionFactible;
                //    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                //    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                //}
                //else
                //{
                    if (dataTranslate.Company.ConfigPACS.Any(a => a.PACId == dataTranslate.Company.CompanySystemAlteration.CurrentPAC))
                    {
                        var dataCurrentPac = dataTranslate.Company.ConfigPACS.Where(a => a.PACId == dataTranslate.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();
                        _PacTimbrado = dataTranslate.Company.CompanySystemAlteration.CurrentPAC;

                        UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                        PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                    }
                    else
                    {
                        _PacTimbrado = Model.System.enums.PacTimbrado.FacturaCenter;
                       UserPAQ = dataTranslate.Company.UserNamePac;
                        PassPaq = dataTranslate.Company.UserPasswordPac;

                    }
                //}
                

                
                Stamped stamped = new Stamped();

          

                return stamped.NewStamped(
                    data, 
                    Patxml, 
                    Company, 
                    dataTranslate.Folio.ToString(), 
                    UserPAQ, 
                    PassPaq, 
                    PassSAT, 
                    PathCER, 
                    PathKEY, 
                    CurrentAppPruduction, 
                    dataTranslate.Company.CompanySystemAlteration.CurrentCfdiVersion,
                   _PacTimbrado
                    );


            }

            catch(Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

        private ResponseStamped SendInvoiceCancel(int Id)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();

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
                    UserPAQ, PassPaq, data.Total, Patxml, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);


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
    
        public bool SendMailInvoice(int InvoiceId)
        {
            InvoicePDF InvoiceVMPDF = new InvoicePDF();
            InvoicePDF TraslateVMPDF = new InvoicePDF();
            Stamped timbre = new Stamped();

            string GralPath="", InvoicePathImg = "",InvoicePathxml="", TraslatePathImg="",TraslatePathxml="";
            CFDI_Invoice data = new CFDI_Invoice();
            List<Attachment> lstAttachment = new List<Attachment>();
            try
            {
                data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId).Include(i => i.TypeInvoice).Include(i => i.SAT_TypeDocument).Include(i=>i.SAT_WayToPay).FirstOrDefault();

                if (data == null)
                    return false;

                GralPath = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                InvoicePathxml = GralPath;
                InvoicePathImg = GralPath;

                TraslatePathxml = GralPath;
                TraslatePathImg = GralPath;

                string CompanyPrefix = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Prefix;

                #region Invoice
                InvoicePathxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";
                InvoicePathImg += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + data.Folio + "/" + data.Folio + ".png";

                InvoicePathImg = Server.MapPath(InvoicePathImg);

                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, InvoicePathxml);
                        InvoiceVMPDF = new InvoicePDF(data, _XMlToClassCFDI.GetDataCfdi_33())
                        {
                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, InvoicePathxml);
                        InvoiceVMPDF = new InvoicePDF(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                }
                ViewBag.IVA = data.IVA;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(InvoiceVMPDF.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(InvoiceVMPDF.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(InvoiceVMPDF.Total, false, data.Currency.Code == "MN" ? "pesos" : "", data.Currency.Code);

                } 


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(InvoicePathxml));

                Image img = Base64ToImage(InvoiceVMPDF.QR_Base64);
                img.Save(InvoicePathImg);
                ViewBag.IMG = InvoicePathImg;

                PDFResult builder;
                int TypeSaleF = 0;
                if (data.CFDI_InvoiceItem.Any(a => a.SaleItem != null))
                    TypeSaleF = data.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.Sys_TypeSaleId_FK).FirstOrDefault();

                switch (data.Company.InvoicePDF)
                {
                    case 1:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice" : "GetPdfInvoiceProject", InvoiceVMPDF, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice" : "GetPdfInvoiceProject", InvoiceVMPDF);
                        break;
                    case 2:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice2" : "GetPdfInvoiceProject", InvoiceVMPDF, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice2" : "GetPdfInvoiceProject", InvoiceVMPDF);
                        break;
                    default:
                        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice" : "GetPdfInvoiceProject", InvoiceVMPDF, false, Resource.Cancelled);
                        else
                            builder = new PDFResult(this, TypeSaleF == 1 || TypeSaleF == 0 ? "GetPdfInvoice" : "GetPdfInvoiceProject", InvoiceVMPDF);
                        break;
                } 

                lstAttachment.Add(new Attachment(builder.GetPdfStream(), string.Format("{0}{1}", CompanyPrefix, InvoiceVMPDF.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));


                var Atch = new Attachment(Server.MapPath(InvoicePathxml), System.Net.Mime.MediaTypeNames.Application.Octet)
                {
                    Name = string.Format("{0}{1}", CompanyPrefix, InvoiceVMPDF.Folio) + ".xml"
                };
                lstAttachment.Add(Atch);


                #endregion

                #region Traslado
                try
                {
                    if (data.CFDI_InvoiceChildren.Any())
                    {

                        if (data.CFDI_InvoiceChildren.Any(a => a.Cat_SAT_TypeDocumentId_FK == 3))
                        {
                            var Data_Cfdi_Traslado = data.CFDI_InvoiceChildren.Where(a => a.Cat_SAT_TypeDocumentId_FK == 3).FirstOrDefault();

                            if (Data_Cfdi_Traslado != null)
                            {


                                TraslatePathxml += "/" + Data_Cfdi_Traslado.Cat_CompanyId_FK + "/Traslado/" + Data_Cfdi_Traslado.Folio + "/" + Data_Cfdi_Traslado.Folio + "_Timbrado.xml";
                                TraslatePathImg += "/" + Data_Cfdi_Traslado.Cat_CompanyId_FK + "/Traslado/" + Data_Cfdi_Traslado.Folio + "/" + Data_Cfdi_Traslado.Folio + ".png";

                                TraslatePathImg = Server.MapPath(TraslatePathImg);

                                switch (Data_Cfdi_Traslado.CurrentCfdiVersion)
                                {
                                    case Model.System.enums.CfdiVersion.cfdi_33:
                                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(Data_Cfdi_Traslado.CurrentCfdiVersion, TraslatePathxml);
                                        TraslateVMPDF = new InvoicePDF(Data_Cfdi_Traslado, _XMlToClassCFDI.GetDataCfdi_33())
                                        {
                                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(Data_Cfdi_Traslado.CurrentCfdiVersion)
                                        };
                                        break;
                                    case Model.System.enums.CfdiVersion.cfdi_40:
                                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(Data_Cfdi_Traslado.CurrentCfdiVersion, TraslatePathxml);
                                        TraslateVMPDF = new InvoicePDF(Data_Cfdi_Traslado, _XMlToClassCFDI40.GetDataCfdi_40())
                                        {
                                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(Data_Cfdi_Traslado.CurrentCfdiVersion)
                                        };
                                        break;
                                }
                                ViewBag.IVA = Data_Cfdi_Traslado.IVA;


                                if (!Data_Cfdi_Traslado.Customer.ReportES_IN)
                                    ViewBag.Numbertxt = NumberToText_IN.Convert(TraslateVMPDF.Total, false, "", Data_Cfdi_Traslado.Currency.Code);
                                else
                                {
                                    if (ViewBag.Language == 2)
                                        ViewBag.Numbertxt = NumberToText_IN.Convert(TraslateVMPDF.Total, false, "", Data_Cfdi_Traslado.Currency.Code);
                                    else
                                        ViewBag.Numbertxt = NumberToText_ES.Convert(TraslateVMPDF.Total, false, "", Data_Cfdi_Traslado.Currency.Code);
                                }


                                Image imgTraslate = Base64ToImage(TraslateVMPDF.QR_Base64);
                                imgTraslate.Save(TraslatePathImg);
                                ViewBag.IMG = TraslatePathImg;

                                PDFResult builderTraslate;

                                builderTraslate = new PDFResult(this, "GetPdfInvoiceTraslate", TraslateVMPDF);

                                lstAttachment.Add(new Attachment(builderTraslate.GetPdfStream(), string.Format("{0}{1}", CompanyPrefix, InvoiceVMPDF.Folio) + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));
                                lstAttachment.Add(new Attachment(Server.MapPath(InvoicePathxml), System.Net.Mime.MediaTypeNames.Application.Octet) { Name = string.Format("{0}{1}", CompanyPrefix, InvoiceVMPDF.Folio) + ".xml" });





                            }
                        }
                    }
                }
                catch 
                {

                   
                }
             
                #endregion

                

                if (System.IO.File.Exists(InvoicePathImg))
                    System.IO.File.Delete(InvoicePathImg);

                if (System.IO.File.Exists(TraslatePathImg))
                    System.IO.File.Delete(TraslatePathImg);


                return _NotificationServices.SendInvoice(InvoiceId, lstAttachment);
                
            
            }
            catch (Exception e)
            {

                return false;
            }

           

            
        }

        public IEnumerable<SelectListItem> GetCurrency(bool? Active)
        {
            foreach (var item in _CurrencyRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == 2 ? true : false
                };
            }
        }

        public IEnumerable<SelectListItem> GetSellers(IEnumerable<CFDI_Invoice> data)
        {
            var users = data.Where(w=> w.CFDI_InvoiceItem.FirstOrDefault().PickingListItem!=null).Select(a => a.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.Sale.User_Seller).Distinct();

            foreach (var item in users)//data.Select(a => new { a .Created_User, a.User.FullName }).Distinct())
            {
                if (item != null)
                {
                    yield return new SelectListItem
                    {
                        Text = item.FullName
                        ,
                        Value = item.Id.ToString()
                    };
                }
            }
        }

        public IEnumerable<SelectListItem> GetUsers(IEnumerable<CFDI_Invoice> data)
        {
            



            foreach (var item in data.Select(a => new { a .Created_User, a.User.FullName }).Distinct())
            {
                yield return new SelectListItem
                {
                    Text = item.FullName
                    ,
                    Value = item.Created_User.ToString()
                };
            }
        }



        public IEnumerable<SelectListItem> GetTypeInvoice()
        {
            yield return new SelectListItem { Text = Resource.Articles, Value = 1.ToString() };
            yield return new SelectListItem { Text = Resource.Advance, Value = 4.ToString() };
            yield return new SelectListItem { Text = Resource.Service, Value = 5.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNote, Value = 3.ToString() };
            yield return new SelectListItem { Text = Resource.CreditNoteFinancial, Value = 2.ToString() };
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

        [HttpPost]
        public ActionResult CancelInvoice(int InvoiceId, string Comments)
        {

            try
            {



                if (string.IsNullOrWhiteSpace(Comments))
                    return Json(new ResponseStamped(string.Format("{0} {1}", Resource.Observations, Resource.Required2), true));



                var data = _InvoiceRepository.FindBy(
                                                    a => a.Id == InvoiceId &&
                                                    a.InvoiceStatusId_FK != 8 &&
                                                    a.InvoiceStatusId_FK != 9 &&
                                                    a.InvoiceStatusId_FK != 10 &&
                                                    a.InvoiceStatusId_FK != 15 &&
                                                    !a.InvoiceRelationAP.Any(b => b.Invoice_NC.InvoiceStatusId_FK != 9 && b.Invoice_NC.InvoiceStatusId_FK != 10) &&
                                                    !a.TransactionInvoice.Any()
                                                    ).FirstOrDefault();

                if (data == null)
                    return Json(new ResponseStamped(Resource.NoDataFound, true));





                int Days = int.Parse(_ParameterRepository.GetParameter("Invoice", "MaximumDaysOfCancellation"));


                var mes1 = data.Created_Date; //data.Created_Date.AddMonths(1);
                //mes1 = mes1.AddDays(-data.Created_Date.Day);
                mes1 = mes1.AddDays(Days);

                bool CancelInvoice = false;

                if (data.Company.CompanySystemAlteration.StampInvoice == false)
                    CancelInvoice = true;
                else
                {
                    if (data.Created_Date.Year == DateTime.Now.Year)
                    {
                        if (data.Created_Date.Month == DateTime.Now.Month)
                            CancelInvoice = true;
                        else if (DateTime.Now.Date <= mes1.Date)
                            CancelInvoice = true;
                    }
                }

               

                

                if (CancelInvoice)
                {

                    var Response = InvoiceCancel(InvoiceId, Comments);
                    return Json(Response);
                }
                else
                {
                    ///Nota de credito Total
                    var response = InvoiceNCTotal(InvoiceId, Comments);

                    return Json(response);
                }

            }
            catch
            {

                return Json(0);
            }


        }


        [HttpPost]
        public ActionResult GetDataInvoice(int Id)
        {
            try
            {
                var data = _InvoiceRepository.GetSingle(a => a.Id == Id &&
                                                    a.InvoiceStatusId_FK != 8 &&
                                                    a.InvoiceStatusId_FK != 9 &&
                                                    a.InvoiceStatusId_FK != 10 &&
                                                    !a.InvoiceRelationAP.Any(b => b.Invoice_NC.InvoiceStatusId_FK != 9 && b.Invoice_NC.InvoiceStatusId_FK != 10) &&
                                                    !a.TransactionInvoice.Any());
                int Days = int.Parse(_ParameterRepository.GetParameter("Invoice", "MaximumDaysOfCancellation"));

                if (data == null)
                    return Json(0);

                var mes1 = data.Created_Date; //data.Created_Date.AddMonths(1);
                //mes1 = mes1.AddDays(-data.Created_Date.Day);
                mes1 = mes1.AddDays(Days);

                bool CancelInvoice = false;

                //if (data.Created_Date.Year == DateTime.Now.Year)
                //{
                //    if (data.Created_Date.Month == DateTime.Now.Month)
                //        CancelInvoice = true;
                //    else if (DateTime.Now.Date <= mes1.Date)
                //        CancelInvoice = true;
                //}

                if (data.Company.CompanySystemAlteration.StampInvoice == false)
                    CancelInvoice = true;
                else
                {
                    if (data.Created_Date.Year == DateTime.Now.Year)
                    {
                        if (data.Created_Date.Month == DateTime.Now.Month)
                            CancelInvoice = true;
                        else if (DateTime.Now.Date <= mes1.Date)
                            CancelInvoice = true;
                    }
                }

                string PrefixInvoice =data.Company.CompanyStartFolio.PrefixInvoice;
                return Json(new{Folio = string.Format("{0}{1}", PrefixInvoice, data.Folio),CancelInvoice});

            }
            catch
            {

                return Json(0);
            }
        }


  
        private string GetInvoiceStatus(int StatusId)
        {
            switch (StatusId)
            {
                case 1:
                    return Resource.Pending2;
                case 2:
                    return Resource.Received;
                case 3:
                    return Resource.InvoiceWithCN;
                case 4:
                    return Resource.Programmed;
                case 5:
                    return Resource.Paidout;
                case 6:
                    return Resource.Partial;
                case 7:
                    return Resource.Applied;
                case 8:
                    return Resource.PreCancel;
                case 9:
                    return Resource.Cancelled;
                case 10:
                    return Resource.CanceledWithErrors;
                case 15:
                    return Resource.UnauthorizedCancellation;
                default:
                    return "N/A";
            }
        }

        private decimal DefineValueValorDolares(decimal LimitInfValorUSD, decimal LimitSupValorUSD, decimal ValorDolares)
        {
            
            if (ValorDolares >= LimitInfValorUSD && ValorDolares <= LimitSupValorUSD)
                return ValorDolares;
            else
            {
                if (ValorDolares < LimitInfValorUSD)
                   return DefineValueValorDolares( LimitInfValorUSD,  LimitSupValorUSD,  ValorDolares+.01m);
                else
                  return  DefineValueValorDolares(LimitInfValorUSD, LimitSupValorUSD, ValorDolares-.01m);
            }
            
        }

        public IEnumerable<SelectListItem> GetTypeSale(CompanySystemAlteration systemAlteration)
        {
            


            if (systemAlteration.SaleProject)
                yield return new SelectListItem { Text = Resource.Project, Value = 2.ToString(),Selected=true };

            if (systemAlteration.ExitNote)
                yield return new SelectListItem { Text = Resource.ExitNote, Value = 4.ToString(),Selected=true };

            if (systemAlteration.Company.CompanySystemAlteration.Branch)
            {
                yield return new SelectListItem { Text = "POS", Value = 5.ToString(), Selected = true };
            }

            yield return new SelectListItem { Text = Resource.SaleOrder, Value = 1.ToString(), Selected=(!systemAlteration.ExitNote&& !systemAlteration.SaleProject ) };///&& systemAlteration.Company.CompanyConfigPOS == null


        }


        #endregion

        #region AddendaSoriana
        public ActionResult AddendaSoriana()
        {
            return View();
        }

        public ActionResult CapturaAddendaSoriana(int? ID)
        {
            Services.AddendaSoriana.DatosAddendaSoriana vm = null;
            try
            {
                if (ID!=null)
                {
                    int intID = Convert.ToInt32(ID);
                    var Invoice = _InvoiceRepository.GetSingle(a => a.Id == intID && a.Company.Id == CurrentCompanyId && a.InvoiceStatusId_FK!=9);
                    vm = new Services.AddendaSoriana.DatosAddendaSoriana(Invoice);
                }
            }
            catch { vm = null; }
            ViewBag.IsCedis = vm.IsCedis;
            return View(vm);
        }

        public ActionResult GenerarAddendaSoriana(Services.AddendaSoriana.DatosAddendaSoriana DatosAddenda)
        {
            int Id = 0;
            var Invoice = _InvoiceRepository.FindBy(a => a.Id == DatosAddenda.Id && a.Company.Id == CurrentCompanyId).FirstOrDefault();

           decimal totalAd =  DatosAddenda.Items.Sum(s => s.Precio * s.Cantidad);

            if (Invoice != null)
            {  
                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePathInvoice = DefaulFolder + "/" + Invoice.Cat_CompanyId_FK + "/Ingreso/" + Invoice.Folio + "/" + Invoice.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePathInvoice);

                string copyPath = Server.MapPath(DefaulFolder + "/" + Invoice.Cat_CompanyId_FK + "/Ingreso/" + Invoice.Folio + "/" + Invoice.Folio + "_Timbrado_Original.xml");

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Copy(fullPath, copyPath, true);

                if (_AddendaSoriana.Crear(DatosAddenda, fullPath))
                {
                    Id = DatosAddenda.Id;
                    foreach (var codigo in DatosAddenda.Items)
                    {
                        var item = _ArticleRepository.FindBy(a => a.Code == codigo.Codigo && a.Company.Id == CurrentCompanyId).FirstOrDefault();
                        if (item != null)
                        {
                            item.UPC = codigo.CodigoSoriana;
                            _ArticleRepository.Edit(item);
                        }
                    }

                    var CustomerShipTo = _CustomerShipToRepository.FindBy(a => a.Id == Invoice.CustomerShipTo.Id && a.Customer.Id == Invoice.Customer.Id).FirstOrDefault();
                    if (CustomerShipTo != null)
                    {
                        CustomerShipTo.TAxId = DatosAddenda.Tienda;
                        _CustomerShipToRepository.Edit(CustomerShipTo);
                    }

                    _unitOfWork.Commit();
                }
            }

            if (Id != 0)
            {
                // Redirigir para descargar el archivo XML y luego redirigir al Index
                return RedirectToAction("Index", new { xmlId = DatosAddenda.Id });
            }

            return View();
        }


        public ActionResult DowloadXMLAddenda(int Id, bool InvoiceTranslate = false)
        {
            try
            {
                var _Invoice = _InvoiceRepository.GetSingle((a => a.Id == Id));
                if (_Invoice == null)
                    return null;


                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePathInvoice = DefaulFolder + "/" + _Invoice.Cat_CompanyId_FK + (InvoiceTranslate == false ? "/Ingreso/" : "/Traslado/") + _Invoice.Folio + "/" + _Invoice.Folio + "_Timbrado.xml";
                string fullPath = Server.MapPath(FilePathInvoice);
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, _Invoice.Folio + "_Timbrado.xml");
            }
            catch
            {
                return Content("No file name provided");
            }
        }


        #endregion

        #region Factura POS
        public ActionResult GetPdfInvoicePOS(int InvoiceId)
        {
            InvoicePDFPOSVM vm = new InvoicePDFPOSVM();
            Stamped timbre = new Stamped();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;
            string PathTemp = "";
            CFDI_Invoice data = new CFDI_Invoice();

            try
            {



                //Comprobante comprobante = new Comprobante();

                data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");




                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;


                Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + data.Folio + "/" + data.Folio + ".png";

                PathTemp = Server.MapPath(PathTemp);

          
              
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDFPOSVM(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion),
                            InvoiceDecimals = CompanySystemAlteration.InvoiceDecimales
                        };
                   
                
                ViewBag.IVA = data.IVA;

                string _CurrencyCode = data.Currency.Code == "MXN" ? "MN" : data.Currency.Code;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", _CurrencyCode);
                } 


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;
            }
            catch (Exception e)
            {

                return RedirectToAction("Index");
            }

            PDFResult builder;

          
            
        if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
            builder = new PDFResult(this, "GetPdfInvoicePOS", vm, false, Resource.Cancelled);
        else
            builder = new PDFResult(this, "GetPdfInvoicePOS", vm);
                     
             


            FileContentResult pdf = builder.GetPdf();

            System.IO.File.Delete(PathTemp);
            return pdf;
        }
        #endregion



        private ActionResult GetPdfInvoicePOSOnlie(int InvoiceId,int CompanyId)
        {
            InvoicePDFPOSVM vm = new InvoicePDFPOSVM();
            Stamped timbre = new Stamped();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(x => x.Id == CompanyId).CompanySystemAlteration;
            string PathTemp = "";
            CFDI_Invoice data = new CFDI_Invoice();

            try
            {



                //Comprobante comprobante = new Comprobante();

                data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");




                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;


                Patxml += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + data.Folio + "/" + data.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Ingreso/" + data.Folio + "/" + data.Folio + ".png";

                PathTemp = Server.MapPath(PathTemp);



                XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                vm = new InvoicePDFPOSVM(data, _XMlToClassCFDI40.GetDataCfdi_40())
                {
                    CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion),
                    InvoiceDecimals = CompanySystemAlteration.InvoiceDecimales
                };


                ViewBag.IVA = data.IVA;

                string _CurrencyCode = data.Currency.Code == "MXN" ? "MN" : data.Currency.Code;

                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", _CurrencyCode);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", _CurrencyCode);
                }


                ViewBag.Test = timbre.GeneradorCadenas(Server.MapPath(Patxml));

                Image img = Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;

                string logoPath = null;

                // Si hay logo configurado
                if (!string.IsNullOrWhiteSpace(data.Company.LogoUrl))
                {
                    var possiblePath = Server.MapPath(data.Company.LogoUrl);

                    // Validar que EXISTA físicamente
                    if (System.IO.File.Exists(possiblePath))
                    {
                        logoPath = possiblePath;
                    }
                }

                // Si no existe o no hay logo → usar default
                if (string.IsNullOrEmpty(logoPath))
                {
                    logoPath = Server.MapPath("~/Content/img/logo.png");
                }

                // PARA PDF (OBLIGATORIO)
                ViewBag.CompanyLogoPath =
                    logoPath.Replace("\\", "/");



                ViewBag.QRPath = PathTemp.Replace("\\", "/");

                ViewBag.CompanyColorPDF = _CompanyRepository.GetSingle(x => x.Id == CompanyId).OptionsBackGroundColor;
            }
            catch (Exception e)
            {

                return RedirectToAction("Index");
            }

            PDFResult builder;



            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "GetPdfInvoicePOSOnline", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "GetPdfInvoicePOSOnline", vm);




            FileContentResult pdf = builder.GetPdf();

            System.IO.File.Delete(PathTemp);
            return pdf;
        }

        [AllowAnonymous]
        public ActionResult GetfilesInvoiceInternal(int invoiceId,bool donwloadPdf)
        {

            string clientKey = HttpContext.Request.Headers["X-API-Key"];
            if (string.IsNullOrEmpty(clientKey))
                return  new HttpStatusCodeResult(401, "Acceso denegado");
            


           bool ValidKey= _API_KeyRepository.Any(a => a.Key == clientKey && a.Active);
                
            if(!ValidKey)
                return new HttpStatusCodeResult(401, "Acceso denegado: API Key inválida.");


            var data = _InvoiceRepository
            .FindBy(x => x.Id == invoiceId && x.SA_POSInvoice.Any())
            .FirstOrDefault();

            if (data == null)
                return HttpNotFound();

            if (donwloadPdf == false)
            {

                string DefaulFolder = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string FilePathInvoice =Path.Combine( DefaulFolder, data.Cat_CompanyId_FK.ToString()
                    ,"Ingreso",data.Folio.ToString(),data.Folio + "_Timbrado.xml");
                string fullPath = Server.MapPath(FilePathInvoice);
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, data.Folio + "_Timbrado.xml");


            }

        

            int companyId = data.Cat_CompanyId_FK;


            return GetPdfInvoicePOSOnlie(invoiceId, companyId);
        }

    }
}