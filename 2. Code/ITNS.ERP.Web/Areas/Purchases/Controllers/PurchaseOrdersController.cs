using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Financial;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Quotations;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using ITNSPDF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class PurchaseOrdersController : BaseController
    {
        #region Properties  
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository;
        private readonly IEntityBaseRepository<PurchaseOrderFile> _PurchaseOrderFileRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyAuthorizationRange> _CompanyAuthorizationRangeRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<ArticleTypeProduct> _ArticleTypeProductRepository;
        private readonly IEntityBaseRepository<Requisition> _RequisitionRepository;
        private readonly IEntityBaseRepository<RequisitionItem> _RequisitionItemRepository;
        private readonly IEntityBaseRepository<Quotation> _QuotationRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<ValueTaxes> _ValuesTaxesRepository;
        protected readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<PurchaseOrderExternal> _PurchaseOrderExternalRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionReporsitory;
        private readonly IEntityBaseRepository<PPInvoiceOC> _PPInvoiceOCRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IEntityBaseRepository<Brand> _BrandRepository;
        private readonly IEntityBaseRepository<Logistic> _LogisticRepository;
        private readonly IEntityBaseRepository<NextAction> _NextActionRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<Tariff> _TariffRepository;
        private readonly IEntityBaseRepository<Import> _ImportRepository;
        private readonly IEntityBaseRepository<Freight> _FreightRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<ProviderReciveFrom> _ProviderReciveFromRepository;
        private readonly IEntityBaseRepository<Incoterm> _IncotermRepository;
        protected readonly PolicyService _IPolicyService;
        private readonly IManifiestoFinancialServices _ManifiestoFinancialServices;
        #endregion

        #region Constructor 
        public PurchaseOrdersController(
            IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<PurchaseOrderItem> PurchaseOrderItemRepository
            , IEntityBaseRepository<PurchaseOrderFile> PurchaseOrderFileRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CompanyAuthorizationRange> CompanyAuthorizationRangeRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<ArticleTypeProduct> ArticleTypeProductRepository
            , IEntityBaseRepository<Requisition> RequisitionRepository
            , IEntityBaseRepository<RequisitionItem> RequisitionItemRepository
            , IEntityBaseRepository<Quotation> QuotationRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Group> GroupRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , INotificationServices NotificationServices
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            , PolicyService IPolicyService
            , IEntityBaseRepository<ValueTaxes> ValuesTaxesRepository
            , IEntityBaseRepository<PurchaseOrderExternal> PurchaseOrderExternalRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionReporsitory
            , IEntityBaseRepository<PPInvoiceOC> PPInvoiceOCRepository
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , IEntityBaseRepository<Brand> BrandRepository
            , IEntityBaseRepository<Logistic> LogisticRepository
            , IEntityBaseRepository<NextAction> NextActionRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository  
            ,IEntityBaseRepository<Tariff> TariffRepository
            , IEntityBaseRepository<Import> ImportRepository
            , IEntityBaseRepository<Freight> FreightRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<ProviderReciveFrom> ProviderReciveFromRepository
            , IEntityBaseRepository<Incoterm> IncotermRepository
            , IManifiestoFinancialServices IManifiestoFinancialServices
            )
            : base(unitOfWork)
        {
            _IPolicyService = IPolicyService;
            _BankTransactionRepository = BankTransactionRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PurchaseOrderItemRepository = PurchaseOrderItemRepository;
            _PurchaseOrderFileRepository = PurchaseOrderFileRepository;
            _IncotermRepository = IncotermRepository;
            _UserRepository = UserRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyAuthorizationRangeRepository = CompanyAuthorizationRangeRepository;

            _WarehouseRepository = WarehouseRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _ArticleRepository = ArticleRepository;
            _ArticleTypeProductRepository = ArticleTypeProductRepository;

            _RequisitionRepository = RequisitionRepository;
            _RequisitionItemRepository = RequisitionItemRepository;
            _QuotationRepository = QuotationRepository;
            _SaleRepository = SaleRepository;

            _ProviderRepository = ProviderRepository;
            _NotificationServices = NotificationServices;
            _CurrencyRepository = CurrencyRepository;
            _GroupRepository = GroupRepository;

            _ParameterRepository = ParameterRepository;
            _IComboBox = IComboBox;
            _ValuesTaxesRepository = ValuesTaxesRepository;
            _PurchaseOrderExternalRepository = PurchaseOrderExternalRepository;
            _UnitOfMeasureConversionReporsitory = UnitOfMeasureConversionReporsitory;
            _PPInvoiceOCRepository = PPInvoiceOCRepository;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _BrandRepository = BrandRepository;
            _LogisticRepository = LogisticRepository;
            _NextActionRepository = NextActionRepository;
            _UserGroupRepository = UserGroupRepository;

            _TariffRepository = TariffRepository;
            _ImportRepository = ImportRepository;
            _FreightRepository = FreightRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _ProviderReciveFromRepository = ProviderReciveFromRepository;
            _ManifiestoFinancialServices = IManifiestoFinancialServices;
        }
        #endregion

        #region Actions

        public ActionResult GetData(DateTime DateStart, DateTime DateEnd,  int? Provider, int? Currency, int? Group, int? Status, int? Sale, int? Invoice, int Delay, int Advance, int? Reception)
        {


            var companySystemAlteration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;
            bool ocPropias = false;
            if (User.IsInRole("Compras_Propias"))
                ocPropias = true;

            try
            {
                DataTable dT = new DataTable();

                dT.Columns.Add(Resource.Status, typeof(string));
                dT.Columns.Add(Resource.Folio, typeof(string));
                dT.Columns.Add(Resource.Date, typeof(DateTime));
                dT.Columns.Add(Resource.Provider, typeof(string));
                dT.Columns.Add(Resource.RecivedFrom, typeof(string));
                dT.Columns.Add(Resource.CreatedBy, typeof(string));
                dT.Columns.Add(Resource.Code + " "+ Resource.Warehouse, typeof(string));
                dT.Columns.Add(Resource.Warehouse, typeof(string));
                if (companySystemAlteration.Branch)
                {
                    dT.Columns.Add(Resource.Division, typeof(string));
                    dT.Columns.Add(Resource.Zone, typeof(string));
                    dT.Columns.Add(Resource.Plaza, typeof(string));
                    dT.Columns.Add(Resource.State, typeof(string));
                    dT.Columns.Add(Resource.City, typeof(string));
                }
               
                dT.Columns.Add(Resource.Group, typeof(string));
                dT.Columns.Add(Resource.Currency, typeof(string));
                dT.Columns.Add(Resource.Subtotal, typeof(decimal));
                dT.Columns.Add(Resource.Tax, typeof(decimal));
                dT.Columns.Add(Resource.Total, typeof(decimal));
                dT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                dT.Columns.Add(Resource.Subtotal + " MXN", typeof(decimal));
                dT.Columns.Add(Resource.RequiredDate, typeof(DateTime));
                dT.Columns.Add(Resource.Observations, typeof(string));
                dT.Columns.Add(Resource.OrderReference, typeof(string));
                dT.Columns.Add(Resource.Requisitions, typeof(string));
                dT.Columns.Add(Resource.Quotation, typeof(string));
                dT.Columns.Add(Resource.Receptions, typeof(string));
                dT.Columns.Add(Resource.InvoiceFolio, typeof(string));
                dT.Columns.Add(Resource.Invoice + " " + Resource.Status, typeof(string));
                dT.Columns.Add(Resource.Date + " " + Resource.Invoice, typeof(string));
                dT.Columns.Add(Resource.Date + " " + Resource.Payment, typeof(string));
                dT.Columns.Add(Resource.Advance + " " + Resource.Bank, typeof(string));
                if (User.IsInRole("Admin"))
                {
                    dT.Columns.Add(Resource.Advance, typeof(string));
                }
                dT.Columns.Add(Resource.CreatedDate, typeof(DateTime));
               
               

                for (int i = 0; i < dT.Columns.Count; i++)
                    dT.Columns[i].AllowDBNull = true;
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var PO = _PurchaseOrderRepository.GetPurchaseOrders(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Group, Status, users, ocPropias, CurrentUserId).ToList();
                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);


                ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>(); 

                foreach (var item in PO.Where(x => x.PurchaseOrderItem.Any(b => !b.Hidden)))
                    Result.Add(new PurchaseOrderVM(item, AuthorizationRange, CurrentUserId));

                if (Sale == 0)
                    Result = Result.Where(w => w.OrderReferenceId == null).ToList();
                if (Sale == 1)
                    Result = Result.Where(w => w.OrderReferenceId != null).ToList();
                if (Reception == 0)
                    Result = Result.Where(w => w.Receptions == null || !w.Receptions.Any()).ToList();

                if (Reception == 1)
                    Result = Result.Where(w => w.Receptions != null && w.Receptions.Any()).ToList();

                if (Invoice == 0)
                    Result = Result.Where(w => w.InvoiceFolio == null || w.InvoiceFolio == "").ToList();
                if (Invoice == 1)
                    Result = Result.Where(w => w.InvoiceFolio != null && w.InvoiceFolio != "").ToList();



                switch (Delay)
                {
                    case 1:
                        break;
                    case 2:
                        Result = Result.Where(w => !w.Warning).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.Warning).ToList();
                        break;
                }

                switch (Advance)
                {
                    case 1:
                        break;
                    case 2:
                        Result = Result.Where(w => w.Lst_BKAdvance.Count() == 0).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.Lst_BKAdvance.Count() != 0).ToList();
                        break;
                }


                foreach (var DataVM in Result)
                {
                    /// requisicion
                    string requisitions = "";

                    if (DataVM.lst_RequisitionItemVM != null && DataVM.lst_RequisitionItemVM.Count > 0)
                    {
                        requisitions = string.Join(",",
                            DataVM.lst_RequisitionItemVM
                                .GroupBy(x => new { x.RequisitionId, x.Code })
                                .Where(g => g.Key.RequisitionId != 0)
                                .Select(g => g.Key.Code)
                        );
                    }

                    /// Folios de recepción 
                    string foliosRecepcion = "";
                    if (DataVM.Receptions != null && DataVM.Receptions.Count > 0)
                    {
                        foliosRecepcion = string.Join(",", DataVM.Receptions.Values);
                    }

                    /// Avances bancarios 
                    string bkAdvances = "";
                    if (DataVM.Lst_BKAdvance != null && DataVM.Lst_BKAdvance.Count > 0)
                    {
                        bkAdvances = string.Join(",", DataVM.Lst_BKAdvance.Select(x => x.Text));
                    }

                    /// InvoicesAdvance 
                    string invoicesAdvance = "";
                    if (User.IsInRole("Admin"))
                    {
                        if (DataVM.Lst_InvoicesAdvance != null && DataVM.Lst_InvoicesAdvance.Count > 0)
                        {
                            invoicesAdvance = string.Join(",", DataVM.Lst_InvoicesAdvance);
                        }
                    }

                    var rowValues = new List<object>
                    {
                        GetStatus(DataVM.StatusId),
                        DataVM.PrefixFolio,
                        DataVM.Date,
                        DataVM.Provider,
                        DataVM.ProviderReciveFromFullAddress,
                        DataVM.CreatedBy,
                        DataVM.CodeWarehouse,
                        DataVM.Warehouse
                    };

                    // solo sucursales
                    if (companySystemAlteration.Branch)
                    {
                        rowValues.Add(DataVM.Division);
                        rowValues.Add(DataVM.Zona);
                        rowValues.Add(DataVM.Plaza);
                        rowValues.Add(DataVM.State);
                        rowValues.Add(DataVM.City);
                    }

                    rowValues.Add(DataVM.Group);
                    rowValues.Add(DataVM.Currency);
                    rowValues.Add(DataVM.Subtotal);
                    rowValues.Add(DataVM.TotalIVA);
                    rowValues.Add(DataVM.Total);
                    rowValues.Add(DataVM.Exchangerate);
                    rowValues.Add(DataVM.SubtotalMXN);
                    rowValues.Add(DataVM.RequiredDate);
                    rowValues.Add(DataVM.Observation);
                    rowValues.Add(DataVM.OrderReference);
                    rowValues.Add(requisitions);
                    rowValues.Add(DataVM.FolioQuotation);
                    rowValues.Add(foliosRecepcion);       
                    rowValues.Add(DataVM.InvoiceFolio);
                    rowValues.Add(DataVM.InvoiceStatus);
                    rowValues.Add(DataVM.DateInvoice);
                    rowValues.Add(DataVM.DatePaid);
                    rowValues.Add(bkAdvances);           

                    if (User.IsInRole("Admin"))
                        rowValues.Add(invoicesAdvance);  

                    rowValues.Add(DataVM.Date);

                    dT.Rows.Add(rowValues.ToArray());
                }


                string FileName = string.Format("{0}_{1}_{2}", Resource.PurchaseOrder, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(dT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

                
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult Index()
        {
            
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";

            bool ocPropias = false;

            if (User.IsInRole("Compras_Propias"))
                ocPropias = true;

            ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                var Config = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, I => I.CompanySystemAlteration);
                ViewBag.DateM = 1;
                if (Config.CompanySystemAlteration.IndexPO_M != null && Config.CompanySystemAlteration.IndexPO_M != 0)
                {
                    ViewBag.DateM = Config.CompanySystemAlteration.IndexPO_M.Value;
                    var data = _PurchaseOrderRepository.GetPurchaseOrders(DateTime.Now.AddMonths(-Config.CompanySystemAlteration.IndexPO_M.Value), DateTime.Now, CurrentCompanyId, null, null, null, null, users, ocPropias, CurrentUserId)
                                                .AsNoTracking()
                                                .ToList();
                    var ListIndexPO_StatusId = new List<int>();
                    if (Config.CompanySystemAlteration.IndexPO_StatusId != null && Config.CompanySystemAlteration.IndexPO_StatusId != "")
                        ListIndexPO_StatusId = JsonConvert.DeserializeObject<List<int>>(Config.CompanySystemAlteration.IndexPO_StatusId);

                    var DataToProcess = data.Where(x => ListIndexPO_StatusId.Contains(x.Sys_PurchaseStatusId_FK) && x.PurchaseOrderItem.Any(b => !b.Hidden));
                    foreach (var item in DataToProcess)
                        Result.Add(new PurchaseOrderVM(item, AuthorizationRange, CurrentUserId));
                }
                else
                { 
                    var data = _PurchaseOrderRepository.GetPurchaseOrders(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null, users, ocPropias, CurrentUserId)
                                                .AsNoTracking()
                                                .ToList();

                    var DataToProcess = data.Where(x => x.Sys_PurchaseStatusId_FK != 4 && x.Sys_PurchaseStatusId_FK != 26 && x.PurchaseOrderItem.Any(b => !b.Hidden));
                    foreach (var item in DataToProcess)
                        Result.Add(new PurchaseOrderVM(item, AuthorizationRange, CurrentUserId));

                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo PurchaseOrders;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception e) { }

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;

            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixQuotation);
            ViewBag.PrefixDirectQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDirectQuotation);

            ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");
            ViewBag.PO_External = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PICK_automatico = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Group, int? Status, int? Sale, int? Invoice, int Delay, int Advance, int? PurchaseOrderId, int? Reception)
        {
            ViewBag.PICK_automatico = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.DateM = 1;
            bool ocPropias = false;

            if (User.IsInRole("Compras_Propias"))
                ocPropias = true;


            ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>();
            try
            {

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                var ListItem = _PurchaseOrderRepository.GetPurchaseOrders(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Group, Status, users, ocPropias, CurrentUserId, PurchaseOrderId).ToList();

                foreach (var item in ListItem.Where(x=>x.PurchaseOrderItem.Any(b=>!b.Hidden)))
                    Result.Add(new PurchaseOrderVM(item, AuthorizationRange, CurrentUserId));


                if (Sale == 0)
                    Result = Result.Where(w => w.OrderReferenceId == null).ToList();
                if (Sale == 1)
                    Result = Result.Where(w => w.OrderReferenceId != null).ToList();

                if (Reception == 0) 
                    Result = Result.Where(w => w.Receptions == null || !w.Receptions.Any()).ToList();

                if (Reception == 1) 
                    Result = Result.Where(w => w.Receptions != null && w.Receptions.Any()).ToList();

                if (Invoice == 0)
                    Result = Result.Where(w => w.InvoiceFolio == null || w.InvoiceFolio == "").ToList();
                if (Invoice == 1)
                    Result = Result.Where(w => w.InvoiceFolio != null && w.InvoiceFolio != "").ToList();

               


                switch (Delay)
                {
                    case 1:
                        break;
                    case 2:
                        Result = Result.Where(w => !w.Warning).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.Warning).ToList();
                        break;
                }

                switch (Advance)
                {
                    case 1:
                        break;
                    case 2:
                        Result = Result.Where(w =>  w.Lst_BKAdvance.Count()==0).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.Lst_BKAdvance.Count() != 0).ToList();
                        break;
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;

            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixQuotation);
            ViewBag.PrefixDirectQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDirectQuotation);
            ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");
            ViewBag.PO_External = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;
            return View(Result);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ICollection<int> TypeProducts = new List<int>();
            PurchaseOrderVM vm = new PurchaseOrderVM();

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId).FirstOrDefault();
                if (PO == null || (PO.Sys_PurchaseStatusId_FK != 20 && PO.Sys_PurchaseStatusId_FK != 27))
                    return RedirectToAction("Index");

                var WarehouseId = _UserRepository.GetDefaultWarehouseForUser(CurrentUserId);

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId)
                {
                    WarehouseId = WarehouseId
                };

               
                var Articles = PO.PurchaseOrderItem.Select(a => a.Cat_ArticleId_FK);

                TypeProducts = _ArticleTypeProductRepository
                    .FindBy(a =>
                        Articles.Contains(a.Cat_ArticleId_FK)
                    )
                    .GroupBy(a => a.Sys_TypeProductId_FK)
                    .Select(a => a.Key).ToList();
            }
            catch { }

            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProducts, true);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            vm.ZeroRate = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PurchaseOrderVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Edit";
            var AverageOfTenCheck = Convert.ToDecimal(_ParameterRepository.GetParameter("PurchaseOrder", "AverageOfTenPercent"));

            try
            {
                decimal ValueTaXR = 0;

                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK==CurrentCompanyId).FirstOrDefault();
                if (PO == null || PO.Sys_PurchaseStatusId_FK != 20 )
                    return RedirectToAction("Index");

                if (vm.Retention)
                {
                    ValueTaXR = _ValuesTaxesRepository.GetSingle(a => a.Id == vm.TaxeId).Value;
                    if (ValueTaXR == 0 || ValueTaXR < 0)
                        ModelState.AddModelError("", Resource.SelectedTaxNotValid);
                }


                if (ModelState.IsValid)
                {
                    PO.EditPurchaseOrder(vm, CurrentUserId, ValueTaXR);

                    if (fileUpload != null && fileUpload.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "PO", PO.Folio.ToString());
                        Directory.CreateDirectory(pathString);
                        string Department = "PO_";

                        int i = 0;
                        foreach (var File in fileUpload)
                        {
                            if (File != null)
                            {
                                string FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                File.SaveAs(physicalPath);

                                PurchaseOrderFile PO_FIles = new PurchaseOrderFile();
                                PO_FIles.AddPurchaseOrder(PO.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                _PurchaseOrderFileRepository.Add(PO_FIles);
                            }
                            i++;
                        }
                    }

                    _unitOfWork.Commit();

                    if (PO.Sys_PurchaseStatusId_FK == 21)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);

                    if (PO.Sys_PurchaseStatusId_FK == 22)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);

                    if (PO.Sys_PurchaseStatusId_FK == 23)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);

                    return RedirectToAction("Index");
                }
            }
            catch { }

            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ICollection<int> TypeProducts = new List<int>
            {
                1
                ,3
            };

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProducts, true);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);

            return View("PurchaseOrder", vm);
        }

        public ActionResult Authorization(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";

            PurchaseOrderVM vm = new PurchaseOrderVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null
                    || PO.Sys_PurchaseStatusId_FK == 20
                    || PO.Sys_PurchaseStatusId_FK == 24
                    || PO.Sys_PurchaseStatusId_FK == 25
                    || PO.Sys_PurchaseStatusId_FK == 26
                    || PO.Cat_CompanyId_FK != CurrentCompanyId
                    )
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId);

                if (!vm.CanAuthorize)
                    return RedirectToAction("Index");
            }
            catch { }

            ViewBag.Action = "Authorization";
            ViewBag.Title = Resource.Authorization + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            vm.ZeroRate = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorization(PurchaseOrderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (PO == null || PO.Sys_PurchaseStatusId_FK == 20
                    || PO.Sys_PurchaseStatusId_FK == 24
                    || PO.Sys_PurchaseStatusId_FK == 25
                    || PO.Sys_PurchaseStatusId_FK == 26
                    || PO.Cat_CompanyId_FK != CurrentCompanyId
                    )
                    return RedirectToAction("Index");

                if (vm.Authorize == null)
                    ModelState.AddModelError("Authorize", Resource.Required);
                else if (!vm.Authorize.Value)
                {
                    if (vm.Authorized_Comments == null || vm.Authorized_Comments == "")
                        ModelState.AddModelError("Authorized_Comments", Resource.AuthorizationRejectedComments);
                }

                if (ModelState.IsValid)
                {
                    var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                    int Level = 21;
                    switch (PO.Sys_PurchaseStatusId_FK)
                    {
                        case 21:
                            Level = 1;
                            if (AuthorizationRange.Admin_UserId1_FK != CurrentUserId)
                                return RedirectToAction("Index");
                            break;
                        case 22:
                            Level = 2;
                            if (AuthorizationRange.Admin_UserId2_FK != CurrentUserId)
                                return RedirectToAction("Index");
                            break;
                        case 23:
                            Level = 3;
                            if (AuthorizationRange.Admin_UserId3_FK != CurrentUserId)
                                return RedirectToAction("Index");
                            break;
                    }

                    var Total = PO.Total * PO.Quotation.Currency.ExchangeRate;
                    PO.AuthorizationPurchaseOrder(AuthorizationRange, Total, Level, vm.Authorize.Value, vm.Authorized_Comments, CurrentUserId);
                    _unitOfWork.Commit();

                    if (PO.Sys_PurchaseStatusId_FK == 24)
                    {
                        if (PO.Provider.ExternalEmailSend)
                            _NotificationServices.ExternalAuthorizedPO(PO.Id, vm.Authorized_Comments, null);
                        else
                            _NotificationServices.AuthorizedPO(PO.Id);
                    }

                    if (PO.Sys_PurchaseStatusId_FK == 22)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);
                    else if (PO.Sys_PurchaseStatusId_FK == 23)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);

                    return RedirectToAction("Index");
                }
            }
            catch { }

            ViewBag.Action = "Authorization";
            ViewBag.Title = Resource.Authorization + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        public ActionResult FromDirectQuotation(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                if (PO.Sys_PurchaseStatusId_FK == 20)
                    return RedirectToAction("Edit", new { PO.Id });
                else
                    return RedirectToAction("Detail", new { PO.Id });

            }
            catch { return RedirectToAction("Index"); }
        }

        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Detail";

            PurchaseOrderVM vm = new PurchaseOrderVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                if (PO.DirectPurchase)
                    return RedirectToAction("DetailPODirect", new { Id });

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId);
            }
            catch { }

            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        public ActionResult DetailExt(int Id)
        {
            ViewBag.ActionMenuOperation = "External";

            string PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixPurchaseOrder = PrefixPurchaseOrder;

            PurchaseOrderVM vm = new PurchaseOrderVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId);
            }
            catch { }

            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        public ActionResult PDFPurchaseOrder(int Id)
        {
            ViewModels.Purchases.Reports.PurchaseOrderVM vm = new ViewModels.Purchases.Reports.PurchaseOrderVM();
            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            bool Foreign = false;
            ViewBag.FormatDate = CurrentFormatDate;
          
            var Data = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();

            if (Data == null)
                return RedirectToAction("Index");

            vm = new ViewModels.Purchases.Reports.PurchaseOrderVM(Data);
            if (Data.IsManifiesto && Data.Received == true)
            {
                vm.Items = vm.Items.Where(a => a.Hidden).ToList();
            
            }

            Foreign = Data.Provider.Foreign;

            if (Foreign)
                vm.Numbertxt = NumberToText_IN.Convert(vm.Total, true, " ", Data.Quotation.Currency.Code);
            else
            {
                if (ViewBag.Language == 2)
                    vm.Numbertxt = NumberToText_IN.Convert(vm.Total, true, " ", Data.Quotation.Currency.Code);
                else
                    vm.Numbertxt = NumberToText_ES.Convert(
                                        vm.Total,
                                        true,
                                        Data.Quotation.Currency.Code == "MXN" ? "pesos " : " ",
                                        " "+Data.Quotation.Currency.Code
                                        );
            } 

  

            string PDF = "";

            if (Foreign)
                PDF = "PDFPurchaseOrder_IN";
            if (InEnglish)
                PDF = "PDFPurchaseOrderEnglish";
            else
                PDF = "PDFPurchaseOrder";

            var builder = new PDFResult(this, PDF, vm);

            var pdf = builder.GetPdf();
           
            return pdf;


        }

        public ActionResult EditAfterAuthorization(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Edit";

            PurchaseOrderVM vm = new PurchaseOrderVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Reception.Any())
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId);
            }
            catch { }

            ViewBag.Action = "EditAfterAuthorization";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAfterAuthorization(PurchaseOrderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Edit";
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Reception.Any())
                    return RedirectToAction("Index");

                var MaxAmountIncrease = decimal.Parse(_ParameterRepository.GetParameter("PurchaseOrder", "MaxAmountIncrease")) / 100;
                var MaxQuantityIncrease = decimal.Parse(_ParameterRepository.GetParameter("PurchaseOrder", "MaxQuantityIncrease")) / 100;

                int Count = 0;
                foreach (var item in vm.Item)
                {
                    var POItem = PO.PurchaseOrderItem.FirstOrDefault(a => a.Id == item.Id);
                    decimal CurrentQuantity = POItem.Quantity;
                    decimal CurrentUnitCost = POItem.UnitCost;

                    decimal MaxUnitCost = CurrentUnitCost + (CurrentUnitCost * MaxAmountIncrease);
                    decimal MaxQuantity = CurrentQuantity + (CurrentQuantity * MaxQuantityIncrease);

                    decimal MinUnitCost = CurrentUnitCost - (CurrentUnitCost * MaxAmountIncrease);
                    decimal MinQuantity = CurrentQuantity - (CurrentQuantity * MaxQuantityIncrease);

                    if (item.UnitCost > MaxUnitCost || item.UnitCost < MinUnitCost)
                        ModelState.AddModelError("Item[" + Count + "].UnitCost", Resource.PurchaseOrderError1 + MaxAmountIncrease.ToString("p2"));

                    if (item.Quantity > MaxQuantity || item.Quantity < MinQuantity)
                        ModelState.AddModelError("Item[" + Count + "].Quantity", Resource.PurchaseOrderError2 + MaxQuantityIncrease.ToString("p2"));

                    Count++;
                }

                if (ModelState.IsValid)
                {
                    PO.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
                    PO.EditPurchaseOrderUnitCost(vm, CurrentUserId);

                    if (PO.DirectPurchase)
                    {
                        if (PO.Quotation != null && PO.Quotation.RequisitionItem.Any())
                            PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations = vm.Observation;
                        _RequisitionItemRepository.Edit(PO.Quotation.RequisitionItem.FirstOrDefault());
                    }

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { }

            ViewBag.Action = "EditAfterAuthorization";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            bool ZeroRate = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("PurchaseOrder", vm);
        }

        public ActionResult PurchaseOrderArticle()
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/PurchaseOrderArticle";

            List<PurchaseOrderArticleVM> Result = new List<PurchaseOrderArticleVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _PurchaseOrderItemRepository.GetPurchaseOrderItems(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null, null, null, null, null, null, null, null, null, users,null,null,null))
                    Result.Add(new PurchaseOrderArticleVM(item));
            }
            catch { }

            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Buyer = GetBuyer(Resource.PO);
            ViewBag.Status = CbmStatus;
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            ViewBag.POs = GetPos(Result);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PurchaseOrderArticle(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Article, int? Status, int? OC, int? Buyer, int? BuyerInitials, int Invoice, int? Cl1,int? Cl2,int? Cl3,int? Cl4,int? Cl5,int? GroupId, int? SubgroupId, int? ClassId)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/PurchaseOrderArticle";

            List<PurchaseOrderArticleVM> Result = new List<PurchaseOrderArticleVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _PurchaseOrderItemRepository.GetPurchaseOrderItems(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Article, Status, OC, Buyer, BuyerInitials, Cl1,Cl2,Cl3,Cl4,Cl5, users, GroupId, SubgroupId, ClassId))
                    Result.Add(new PurchaseOrderArticleVM(item));


                if (Invoice == 0)
                    Result = Result.Where(w => w.InvoiceStatusId != 5).ToList();
                if (Invoice == 1)
                    Result = Result.Where(w => w.InvoiceStatusId ==5 ).ToList();
            }
            catch { }

            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Buyer = GetBuyer(Resource.PO);
            ViewBag.Status = CbmStatus;
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.POs = GetPos(Result);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            return View(Result);
        }

        #region DirectPurchase

        public ActionResult CreatePurchase()
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Write";
            

            if (!User.IsInRole("Compras_Admin") && !User.IsInRole("Admin") && !User.IsInRole("Compra_Directa"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            decimal IVA = Convert.ToDecimal(_ParameterRepository.GetParameter("Admin", "IVA"));
            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            PurchaseDirectVM vm = new PurchaseDirectVM();
            vm.CompanyId = CurrentCompanyId;
            try
            { 
                vm.User = CurrentUserFullName;
                vm.Date = DateTime.Now;
                vm.OrderReference = false;
                vm.BornAuthorized = false;
                vm.OpenPurchaseOrder = false;
                vm.IntegratedCost = false;
                vm.TypePurchase = true;
                vm.InEnglish = InEnglish;

                if (ComoanySystemAlteration.SaleProject)
                {
                    vm.PO_Project = true;
                    vm.PO_ProjectEnabled = true;
                }
                else
                {
                    vm.PO_ProjectEnabled = false;
                    vm.PO_Project = false;
                }

                if (ComoanySystemAlteration.OC_Authorization)
                {
                    vm.BornAuthorized = true; 
                }
                else
                {
                    vm.BornAuthorized = false; 
                }

                vm.IsThisPurchaseOnConsignment = ComoanySystemAlteration.ConsignmentPurchases;


                if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active))
                    vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;

                vm.PO_External = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;

                ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
                ViewBag.Admin = User.IsInRole("Admin");
                ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
           
            ViewBag.Action = "CreatePurchase";
            ViewBag.Title = Resource.DirectPurchase;
            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            //ViewBag.Taxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Retencion, Model.System.enums.TaxesConfig.eTaxes.IVA, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Retencion,null, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true); 
            ViewBag.ExternalFolio = vm.PO_External;
            bool ZeroRate = ComoanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            vm.ZeroRate = ZeroRate;
            bool Logistic = ComoanySystemAlteration.Logistic;
            ViewBag.Logistic = Logistic;
            vm.LogisticCompany = Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            //ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);


            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Trasladado, Model.System.enums.TaxesConfig.eTaxes.IVA, true,IVA);
            ViewBag.IsManifiestoCompany = ComoanySystemAlteration.IsManifiesto;
            vm.IsManifiesto = ComoanySystemAlteration.IsManifiesto;
            ViewBag.EnableConsignmentPurchases = ComoanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = ComoanySystemAlteration.Branch;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId,true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePurchase(PurchaseDirectVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Write";
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            decimal IVA = Convert.ToDecimal(_ParameterRepository.GetParameter("Admin", "IVA"));

            if (!User.IsInRole("Compras_Admin") && !User.IsInRole("Admin") && !User.IsInRole("Compra_Directa"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");


            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;

            try
            {
                
                PurchaseOrderExternal FolioEx = new PurchaseOrderExternal();
                PurchaseOrderExternalVM PO_ExternalVM = new PurchaseOrderExternalVM();
                decimal ValueTaXR = 0;

                Incoterm inc = null;

                if (vm.CompanyId != CurrentCompanyId)
                { 
                    ModelState.AddModelError("", Resource.CompanyError3); 
                }

                if (vm.IncotermId != null)
                    inc = _IncotermRepository.GetSingle(s => s.Id == vm.IncotermId);

                if (vm.Retention && vm.TaxesId!=null && vm.TaxesId.Count>0)
                {
                    //ValueTaXR = _ValuesTaxesRepository.GetSingle(a => a.Id == vm.TaxeId).Value;
                    //if (ValueTaXR == 0 || ValueTaXR < 0)
                    //    ModelState.AddModelError("", Resource.SelectedTaxNotValid);
                    var RetentionTaxes = _ValuesTaxesRepository.FindBy(a => vm.TaxesId.Contains(a.Id))
                                                                 .AsNoTracking()
                                                                 .ToList()
                                                                 .Select(a => new PurchaseOrderTaxesVM(a));

                    vm.Taxes = RetentionTaxes.ToList();
                    
                }

                if (vm.PO_External && vm.PurchaseOrderExternalId != null)
                {
                    if (vm.TypePurchase)
                    {
                        var dataEx = _PurchaseOrderExternalRepository.GetSingle(a => a.Id == vm.PurchaseOrderExternalId);
                        if (dataEx == null)
                            ModelState.AddModelError("", Resource.Folio + " " + Resource.External + " " + Resource.Required3);
                        else
                        {
                            FolioEx = dataEx;
                            PO_ExternalVM = new PurchaseOrderExternalVM(dataEx);
                        }
                    }
                    else
                    {
                        var dataEx = _PurchaseOrderRepository.GetSingle(a => a.Id == vm.PurchaseOrderExternalId && a.Sys_PurchaseStatusId_FK == 24);
                        if (dataEx == null)
                            ModelState.AddModelError("", Resource.Folio + " " + Resource.PO + " " + Resource.Invalid);
                    }



                    //if (vm.PO_PurchaseOrderExternalIncId != null)
                    //{
                    //    if(_PurchaseOrderExternalRepository.FindBy(a=>a.Id==vm.PO_PurchaseOrderExternalIncId && a.Used).Any())
                    //        ModelState.AddModelError("PO_PurchaseOrderExternalIncId", string.Format("INC {0} {1}", Resource.PO, Resource.Invalid));
                    //}
                }

                if (vm.PO_External && vm.FromClone==false)
                {
                    if (!string.IsNullOrEmpty(vm.IncPO))
                    {
                        vm.IncPO = vm.IncPO.Trim();

                        if (_PurchaseOrderRepository.Any(a => a.IncPO == vm.IncPO))
                            ModelState.AddModelError("IncPO", string.Format("INC {0} {1}", Resource.PO, Resource.ItAlreadyExists));
                    }
                }

                if (vm.PO_ProjectEnabled && vm.PO_Project)
                {
                    if (!vm.OrderReference)
                        ModelState.AddModelError("OrderReference", Resource.Required);
                }

                if (CompanySystemAlteration.Logistic)
                {
                    if (InEnglish)
                    {
                        vm.ETD_S = vm.ETD_E;
                        vm.ETA_S = vm.ETA_E;
                        ModelState.Remove("ETD_S");
                        ModelState.Remove("ETA_S");
                        if (inc!=null)
                        {
                            if (inc.Code == "EXW" || inc.Code == "FOB")
                            {
                                ModelState["RequiredDate"]?.Errors.Clear();
                                if (vm.ETD_S == null)
                                    ModelState.AddModelError("ETD_S", Resource.ControlL + " " + Resource.Required);
                                if (vm.ETD_E == null)
                                    ModelState.AddModelError("ETD_E", Resource.ControlL + " " + Resource.Required);
                                if (vm.ETA_S == null)
                                    ModelState.AddModelError("ETA_S", Resource.ControlL + " " + Resource.Required);
                                if (vm.ETA_E == null)
                                    ModelState.AddModelError("ETA_E", Resource.ControlL + " " + Resource.Required);
                            }
                            else
                            {
                                ModelState["RequiredDate"]?.Errors.Clear();
                                if (vm.ETD_S == null && vm.ETD_E == null && vm.ETA_S == null && vm.ETA_E == null)
                                {
                                    ModelState.AddModelError("ErrorControlL", Resource.ControlL + " " + Resource.Required);
                                }
                                else if ((vm.ETD_S != null && vm.ETD_E == null) || (vm.ETD_S == null && vm.ETD_E != null))
                                {
                                    if (vm.ETD_S == null)
                                        ModelState.AddModelError("ETD_S", Resource.ControlL + " " + Resource.Required);
                                    if (vm.ETD_E == null)
                                        ModelState.AddModelError("ETD_E", Resource.ControlL + " " + Resource.Required);
                                }
                                else if ((vm.ETA_S != null && vm.ETA_E == null) || (vm.ETA_S == null && vm.ETA_E != null))
                                {
                                    if (vm.ETA_S == null)
                                        ModelState.AddModelError("ETA_S", Resource.ControlL + " " + Resource.Required);
                                    if (vm.ETA_E == null)
                                        ModelState.AddModelError("ETA_E", Resource.ControlL + " " + Resource.Required);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (vm.ETD_W == false && vm.ETA_W == false)
                            ModelState.AddModelError("ErrorControlL", Resource.ControlL + " " + Resource.Required);
                    }
                }

                if (CompanySystemAlteration.RequiredBoxesAtRecepcion)
                {
                    if(!vm.Items.All(a=>a.TotalCases>0))
                    {
                        for (int i = 0; i < vm.Items.Count; i++) {

                            if (vm.Items[i].TotalCases > 0)
                                continue;

                            if (vm.Items[i].TotalCases == null)
                            {
                                ModelState.AddModelError($"Items[{i}].TotalCases", Resource.Required);
                            }
                            else
                            {
                                ModelState.AddModelError($"Items[{i}].TotalCases", Resource.GreaterThan +" 0");
                            }
                        }
                    }
                }


                if (ModelState.IsValid)
                {
                    int NewPOId = 0;
                    List<int> NewPoisId = new List<int>();
                    vm.RequiredDate = vm.ETD_W == true ? vm.ETD_S : vm.ETA_W == true ? vm.ETA_S : vm.RequiredDate;

                    using (TransactionScope scope = new TransactionScope())
                    { 
                        if (!vm.MultipleLoad)
                        {
                            vm.QuantityLoad = 1;
                        }
                        else
                        {
                            FolioEx.Used = true;
                            FolioEx.Modified_Date = DateTime.Now;
                            FolioEx.Modified_User = CurrentUserId;

                            _PurchaseOrderExternalRepository.Edit(FolioEx);
                            _unitOfWork.Commit();
                        }

                        for (int i_load = 0; i_load < vm.QuantityLoad; i_load++)
                        { 
                            Requisition NewRequisition = new Requisition();
                            Quotation NewQuotation = new Quotation();
                            PurchaseOrder NewPurchaseOrder = new PurchaseOrder();

                            #region Requisicion
                            int FolioRequisicion = _RequisitionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                            RequisitionVM requisitionvm = new RequisitionVM()
                            {
                                RequiredDate = vm.RequiredDate,
                                LocationId = vm.LocationId,
                                DepartmentId = vm.DepartmentId,
                                GroupId = vm.GroupId,
                                OrderReference = vm.OrderReference,
                                Observations = vm.Observations,
                                SaleId = vm.OrderReference == true ? vm.ReferenceId : null, 
                            };

                            List<RequisitionItemVM> Lst_requisitionItemvm = new List<RequisitionItemVM>();

                            foreach (var item in vm.Items)
                            {
                                RequisitionItemVM requisitionItemvm = new RequisitionItemVM
                                {
                                    Quantity = item.Quantity,
                                    UnitCost = item.UnitCost,
                                    Observations = item.Observations,
                                    Manual = false,
                                    ArticleId = item.ArticleId,
                                    UnitOfMeasureId = item.UnitOfMeasureId 
                                };

                                Lst_requisitionItemvm.Add(requisitionItemvm);
                            }
                            requisitionvm.Item = Lst_requisitionItemvm;
                            NewRequisition.UpdateRequisition(requisitionvm, FolioRequisicion, CurrentCompanyId, CurrentUserId, true);
                            _RequisitionRepository.Add(NewRequisition);
                            NewRequisition.Sys_PurchaseStatusId_FK = 2;
                            NewRequisition.Authorized_Admin_UserId_FK = CurrentUserId;
                            NewRequisition.Authorized_Comments = string.Format("{0} {1}", Resource.Authorization, Resource.Automatic);

                            _unitOfWork.Commit();
                            #endregion

                            #region Cotizacion
                            int QuotationFolio = _QuotationRepository.NextFolio(_CompanyRepository, CurrentCompanyId, true);

                            DirectQuotationVM DirectQuotationVM = new DirectQuotationVM()
                            {
                                Folio = QuotationFolio,
                                GroupId = vm.GroupId,
                                CurrencyId = vm.CurrencyId,
                                ProviderId = vm.ProviderId,
                            };

                            NewQuotation.AddDirectQuotation(DirectQuotationVM, QuotationFolio, true, CurrentCompanyId, CurrentUserId);
                            _QuotationRepository.Add(NewQuotation);

                            _unitOfWork.Commit();

                            #endregion

                            #region Compra             
                            int POFolio = 0;
                            int? PO_ParentId = null;
                            if (vm.PO_External && vm.TypePurchase)
                            {
                             

                                if (i_load == 0 && vm.QuantityLoad==1)
                                {
                                    POFolio = FolioEx.Folio;
                                    FolioEx.Used = true;
                                    FolioEx.Modified_Date = DateTime.Now;
                                    FolioEx.Modified_User = CurrentUserId;

                                    _PurchaseOrderExternalRepository.Edit(FolioEx);
                                }
                                else
                                {
                                    PurchaseOrderExternal NewPoExternal = new PurchaseOrderExternal();
                                    PO_ExternalVM.Folio += 1;
                                    PO_ExternalVM.FolioOriginal = FolioEx.FolioOriginal;
                                    PO_ExternalVM.Used = true;
                                    PO_ExternalVM.DateUsed = DateTime.Now;

                                    NewPoExternal.AddPurchaseOrderExternal(PO_ExternalVM, CurrentCompanyId, CurrentUserId);
                                    NewPoExternal.Modified_Date = DateTime.Now;
                                    NewPoExternal.Modified_User = CurrentUserId;
                                    POFolio = NewPoExternal.Folio;

                                    _PurchaseOrderExternalRepository.Add(NewPoExternal);
                                    _unitOfWork.Commit();
                                    vm.PurchaseOrderExternalId = NewPoExternal.Id;
                                }
                            }
                            else
                            {
                                POFolio = _PurchaseOrderRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                if (vm.PO_External)
                                    PO_ParentId = vm.PurchaseOrderExternalId;
                            }

                            var Provider = _ProviderRepository.GetSingle(a => a.Id == vm.ProviderId.Value);
                            
                            if (vm.ValueTaxesId !=null && vm.ValueTaxesId  != 0 )
                            {  
                                IVA = _ValuesTaxesRepository.GetSingle(s => s.Id == vm.ValueTaxesId ).Value;
                            }
                            decimal ExchangeRate = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId.Value).ExchangeRate;
                            decimal TenPercentageTolerance = Convert.ToDecimal(_ParameterRepository.GetParameter("PurchaseOrder", "AverageOfTenPercent"));
                             
                            NewPurchaseOrder.AddPurchaseOrderDirect(vm, CurrentCompanyId, POFolio, NewQuotation.Id, IVA, ExchangeRate, CurrentUserId, ValueTaXR, CompanySystemAlteration.DecimalPrecision);
                             
                            if (vm.SaveAndSend == 1)
                            {
                                NewPurchaseOrder.Sys_PurchaseStatusId_FK = 27;
                            }
                            else
                            {
                                NewPurchaseOrder.Sys_PurchaseStatusId_FK = ((User.IsInRole("Compras_Admin") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin")) && vm.BornAuthorized) ? 24 : 21;
                            }
                            if(NewPurchaseOrder.IsManifiesto==false)
                                NewPurchaseOrder.PO_ParentId_FK = PO_ParentId;

                            _PurchaseOrderRepository.Add(NewPurchaseOrder);
                            _unitOfWork.Commit();
                            NewPOId = NewPurchaseOrder.Id;
                            NewPoisId.Add(NewPOId);
                             
                            #endregion

                            foreach (var item in NewRequisition.RequisitionItem)
                            {
                                item.Qtn_QuotationId_FK = NewQuotation.Id;
                                item.PO_PurchaseOrderItemId_FK = NewPurchaseOrder.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().Id;
                                _RequisitionItemRepository.Edit(item);
                            }

                            #region Files

                            if (fileUpload != null && fileUpload.Count > 0)
                            {
                                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "PO", NewPurchaseOrder.Folio.ToString());
                                Directory.CreateDirectory(pathString);
                                string Department = "PO_";

                                int i = 0;
                                foreach (var File in fileUpload)
                                {
                                    if (File != null)
                                    {
                                        string FileName = Department + Path.GetFileName(File.FileName);
                                        var physicalPath = Path.Combine(pathString, FileName);
                                        File.SaveAs(physicalPath);

                                        PurchaseOrderFile PO_FIles = new PurchaseOrderFile();
                                        PO_FIles.AddPurchaseOrder(NewPurchaseOrder.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                        _PurchaseOrderFileRepository.Add(PO_FIles);
                                    }
                                    i++;
                                }
                            }

                            #endregion

                            #region Logistic
                            if (vm.PO_PurchaseOrderCloneId != null)
                            {
                                Logistic log = _LogisticRepository.GetSingle(s => s.PO_PurchaseOrderId_FK == vm.PO_PurchaseOrderCloneId);
                                if (log != null)
                                {
                                    log.PO_PurchaseOrderId_FK = NewPOId;
                                    _LogisticRepository.Edit(log);
                                }
                                 

                                Sale Sal = _SaleRepository.GetSingle(s => s.PursherOrderId_FK == vm.PO_PurchaseOrderCloneId);
                                if (Sal != null)
                                {
                                    Sal.PursherOrderId_FK = NewPOId;
                                    _SaleRepository.Edit(Sal);
                                }

                                NextAction NA = _NextActionRepository.GetSingle(s => s.PurchaseOrderId == vm.PO_PurchaseOrderCloneId);
                                if (NA != null)
                                {
                                    NA.PurchaseOrderId = NewPOId;
                                    _NextActionRepository.Edit(NA);
                                }

                                foreach (var A in _BankTransactionRepository.GetAll().Where(w => w.PO_PurchaseOrderId_FK == vm.PO_PurchaseOrderCloneId))
                                {
                                    A.PO_PurchaseOrderId_FK = NewPOId;
                                    _BankTransactionRepository.Edit(A);
                                }

                                PurchaseOrder po = _PurchaseOrderRepository.GetSingle(s => s.Id == vm.PO_PurchaseOrderCloneId);
                                if (po.PPInvoiceOC.Any())
                                {
                                    List<PPInvoiceOC> lst_PPInvoiceOC = new List<PPInvoiceOC>();
                                    lst_PPInvoiceOC = po.PPInvoiceOC.ToList();
                                    foreach (var item in lst_PPInvoiceOC)
                                    {
                                        PPInvoiceOC NE = new PPInvoiceOC();
                                        NE.PO_PurchaseOrderId_FK = NewPOId;
                                        NE.PP_CN_InvoiceId_FK = item.PP_CN_InvoiceId_FK;
                                        NE.Amount = item.Amount;
                                        NE.Expense_Amount = item.Expense_Amount;
                                         
                                        _PPInvoiceOCRepository.Add(NE);
                                        _PPInvoiceOCRepository.Delete(item);
                                    }
                                } 
                            }

                            #endregion
                            _unitOfWork.Commit();
                        }

                        #region AddQuotes 
                        
                        if (vm.CityId != null)
                        {
                            var W = _WarehouseRepository.GetSingle(s => s.Id == vm.WarehouseId);
                            if (!_FreightRepository.GetAll().Any(a => a.OCityId_FK == vm.CityId && a.DCityId_FK == W.Cat_CityId_FK))
                            {
                                Freight F = new Freight();
                                F.Created_Date = DateTime.Now;
                                F.Created_User = CurrentUserId;
                                F.OCityId_FK = vm.CityId.Value;
                                F.DCityId_FK = W.Cat_CityId_FK;
                                F.Payment = 0;
                                F.Outbound = false;
                                _FreightRepository.Add(F);
                            }

                            foreach (var A in vm.Items)
                            {
                                var Art = _ArticleRepository.GetSingle(s => s.Id == A.ArticleId);
                                if (!_ImportRepository.GetAll().Any(a => a.CityId_FK == vm.CityId && a.GroupId_FK == Art.SubGroup.Cat_GroupId_FK))
                                {
                                    Import F = new Import();
                                    F.Created_Date = DateTime.Now;
                                    F.Created_User = CurrentUserId;
                                    F.CityId_FK = vm.CityId.Value;
                                    F.GroupId_FK = Art.SubGroup.Cat_GroupId_FK;
                                    F.Payment = 0;
                                    _ImportRepository.Add(F);
                                }
                                if (!_TariffRepository.GetAll().Any(a => a.ClassId_FK == Art.Cat_ClassId_FK && a.GroupId_FK == Art.SubGroup.Cat_GroupId_FK))
                                {
                                    Tariff F = new Tariff();
                                    F.Created_Date = DateTime.Now;
                                    F.Created_User = CurrentUserId;
                                    F.ClassId_FK = Art.Cat_ClassId_FK;
                                    F.GroupId_FK = Art.SubGroup.Cat_GroupId_FK;
                                    F.Payment = 0;
                                    _TariffRepository.Add(F);
                                }

                            }
                        } 
                        _unitOfWork.Commit();
                        #endregion
                        scope.Complete(); 
                    }
                     
                    foreach (var Id_Po in NewPoisId)
                    {
                        var DataPurchaseOrder = _PurchaseOrderRepository.GetSingle(b => b.Id == Id_Po,
                                                                               i => i.Company,
                                                                               iii => iii.Incoterm,
                                                                               c => c.Warehouse,
                                                                               d => d.ValueTaxes,
                                                                               e => e.PaymentTerms,
                                                                               f => f.Provider_CB,
                                                                               g => g.Provider,
                                                                               ii => ii.PurchaseOrderItem.Select(si => si.Article),
                                                                               ii => ii.PurchaseOrderItem.Select(si => si.UnitOfMeasureConversion)
                                                                               );

                        if (DataPurchaseOrder.Sys_PurchaseStatusId_FK == 21)
                            _NotificationServices.EditedPO(DataPurchaseOrder.Id, DataPurchaseOrder.Sys_PurchaseStatusId_FK);

                        if (DataPurchaseOrder.Sys_PurchaseStatusId_FK == 24)
                        {
                            if (DataPurchaseOrder.Provider.ExternalEmailSend)
                            {

                                List<Attachment> List_Attachment = new List<Attachment>();
                                ViewModels.Purchases.Reports.PurchaseOrderVM POvm = new ViewModels.Purchases.Reports.PurchaseOrderVM(DataPurchaseOrder)
                                { 
                                    Observations = vm.Observations
                                };

                                PDFResult Builder;
                                NotificationTemplate NT = GetTemplate("ExternalAuthorizedPO");

                                string PDF = DataPurchaseOrder.Provider.Foreign ? "PDFPurchaseOrder_IN" : "PDFPurchaseOrder";


                                if (DataPurchaseOrder.Provider.Foreign)
                                    POvm.Numbertxt = NumberToText_IN.Convert(DataPurchaseOrder.Total, true, " ", DataPurchaseOrder.Quotation.Currency.Code);
                                else
                                {
                                    if (ViewBag.Language == 2)
                                        POvm.Numbertxt = NumberToText_IN.Convert(DataPurchaseOrder.Total, true, " ", DataPurchaseOrder.Quotation.Currency.Code);
                                    else
                                        POvm.Numbertxt = NumberToText_ES.Convert(
                                            DataPurchaseOrder.Total,
                                            true,
                                            DataPurchaseOrder.Quotation.Currency.Code == "MXN" ? "pesos " : " ",
                                            " " + DataPurchaseOrder.Quotation.Currency.Code
                                            );
                                } 


                                Builder = new PDFResult(this, PDF, POvm);
                                List_Attachment.Add(new Attachment(Builder.GetPdfStream(), POvm.Folio + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));

                                string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                                string FilePath = Path.Combine(DefaultPathFiles, DataPurchaseOrder.Cat_CompanyId_FK.ToString(), "MailLegends", NT.Id.ToString());

                                if (DataPurchaseOrder.Provider.Foreign)
                                {
                                    if (NT.EnglishLegend != null && NT.EnglishLegend != "")
                                        FilePath = Path.Combine(FilePath, NT.EnglishLegend);
                                }
                                else
                                {
                                    if (NT.SpanishLegend != null && NT.SpanishLegend != "")
                                        FilePath = Path.Combine(FilePath, NT.SpanishLegend);
                                }
                                string FullFilePath = System.Web.HttpContext.Current.Server.MapPath(FilePath);
                                if (System.IO.File.Exists(FullFilePath))
                                    List_Attachment.Add(new Attachment(FullFilePath, System.Net.Mime.MediaTypeNames.Application.Pdf));

                                _NotificationServices.ExternalAuthorizedPO(NewPOId, vm.Observations, List_Attachment);
                            }
                            else
                                _NotificationServices.AuthorizedPO(NewPOId);
                        }
                    }

                    return RedirectToAction("DetailPODirect", new { Id = NewPoisId.Min() });
                }
            }
            catch (Exception e )
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
           
            ViewBag.Action = "CreatePurchase";
            ViewBag.Title = Resource.DirectPurchase;
            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null); 
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null); 
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.Taxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Retencion,Model.System.enums.TaxesConfig.eTaxes.IVA, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Retencion, null, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = CompanySystemAlteration.PurchaseOrderExternal;
            bool ZeroRate = CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = ZeroRate;
            bool Logistic = CompanySystemAlteration.Logistic;
            ViewBag.Logistic = Logistic;
            vm.LogisticCompany = Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            //ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Trasladado, Model.System.enums.TaxesConfig.eTaxes.IVA, true, IVA);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }
        #endregion

        public ActionResult DownloadFilesPO(int Id)
        {

            try
            {
                var FileData = _PurchaseOrderFileRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (FileData == null)
                    return null;

                string fullPath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "PO", FileData.PurchaseOrder.Folio.ToString(), FileData.Name); ; //Server.MapPath("~/Files/EntryOrders/" + FileData.DiagnosticPhotos.Diagnosis.Folio + "/Photos/" + FileData.NamePhoto);
                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileData.Name);
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        /// <summary>
        /// Esta pendiente para terminarse, sera de talle para compora directa
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ActionResult DetailPODirect(int Id)
        {

            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Detail";
            
            ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

            PurchaseDirectVM vm = new PurchaseDirectVM();
            
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId)
                    .Include(a=>a.PurchaseOrderTaxes)
                    .Include(a=>a.PurchaseOrderTaxes.Select(b=>b.ValueTaxes))
                    .AsNoTracking()
                    .FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                if (!PO.DirectPurchase)
                    return RedirectToAction("Detail", new { Id });

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseDirectVM(PO)
                {
                    InEnglish = InEnglish
                };

                  ViewBag.ZeroRateCompany = vm.IVA == 0;


                //if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == vm.IVA && s.Taxes.Code == "002" && s.TaxClass.Code == "Tras" && s.Active))
                //    vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == vm.IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;
                vm.ValueTaxesId = _ValuesTaxesRepository.FindBy(a => a.TaxClassId_FK == (int)Model.System.enums.TaxesConfig.eClassTaxes.Trasladado &&
                                a.TaxesId_FK == (int)Model.System.enums.TaxesConfig.eTaxes.IVA && a.Active &&
                                a.Value == vm.IVA).FirstOrDefault()?.Id;
            }
            catch(Exception e) { }

            ViewBag.Action = "DetailPODirect";
            ViewBag.Title = Resource.Detail + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;


            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Retencion, Model.System.enums.TaxesConfig.eTaxes.IVA, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = vm.PO_External;//_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;
            
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            ViewBag.InEnglish = InEnglish;
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        public ActionResult AuthorizationPODirect(int Id)
        {

            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
           
            PurchaseDirectVM vm = new PurchaseDirectVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId)
                       .Include(a => a.PurchaseOrderTaxes)
                    .Include(a => a.PurchaseOrderTaxes.Select(b => b.ValueTaxes))
                    .AsNoTracking()
                    .FirstOrDefault();
                    
                if (PO == null
                    || PO.Sys_PurchaseStatusId_FK == 20
                    || PO.Sys_PurchaseStatusId_FK == 24
                    || PO.Sys_PurchaseStatusId_FK == 25
                    || PO.Sys_PurchaseStatusId_FK == 26
                    || PO.Cat_CompanyId_FK != CurrentCompanyId
                    )
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseDirectVM(PO, AuthorizationRange, CurrentUserId);
                 
                    if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == vm.IVA && s.Taxes.Code == "002" && s.TaxClass.Code == "Tras" && s.Active))
                        vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == vm.IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;

                if (vm.CanAuthorize == false)
                    return RedirectToAction("Index");
            }
            catch { }

            ViewBag.Action = "AuthorizationPODirect";
            ViewBag.Title = Resource.Authorization + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthorizationPODirect(PurchaseDirectVM vm)
        {
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
           
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (PO == null || PO.Sys_PurchaseStatusId_FK == 20
                    || PO.Sys_PurchaseStatusId_FK == 24
                    || PO.Sys_PurchaseStatusId_FK == 25
                    || PO.Sys_PurchaseStatusId_FK == 26
                    || PO.Cat_CompanyId_FK != CurrentCompanyId
                    )
                    return RedirectToAction("Index");

                if (vm.Authorize == null)
                    ModelState.AddModelError("Authorize", Resource.Required);
                else if (!vm.Authorize.Value)
                {
                    if (vm.Authorized_Comments == null || vm.Authorized_Comments == "")
                        ModelState.AddModelError("Authorized_Comments", Resource.AuthorizationRejectedComments);
                }

         
                if (ModelState.IsValid)
                {
                    var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                    int Level = 21;
                    switch (PO.Sys_PurchaseStatusId_FK)
                    {
                        case 21:
                            Level = 1;
                            if (AuthorizationRange.Admin_UserId1_FK != CurrentUserId)
                                return RedirectToAction("Index");
                            break;
                        case 22:
                            Level = 2;
                            if (AuthorizationRange.Admin_UserId2_FK != CurrentUserId)
                                return RedirectToAction("Index");
                            break;
                        case 23:
                            Level = 3;
                            if (AuthorizationRange.Admin_UserId3_FK != CurrentUserId)
                                return RedirectToAction("Index");
                            break;
                    }

                    var Total = PO.Total * PO.Quotation.Currency.ExchangeRate;
                    PO.AuthorizationPurchaseOrder(AuthorizationRange, Total, Level, vm.Authorize.Value, vm.Authorized_Comments, CurrentUserId);
                    _unitOfWork.Commit();

                    if (PO.Sys_PurchaseStatusId_FK == 24)
                    {
                        if (PO.Provider.ExternalEmailSend)
                            _NotificationServices.ExternalAuthorizedPO(PO.Id, vm.Authorized_Comments, null);
                        else
                            _NotificationServices.AuthorizedPO(PO.Id);
                    }

                    if (PO.Sys_PurchaseStatusId_FK == 22)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);
                    else if (PO.Sys_PurchaseStatusId_FK == 23)
                        _NotificationServices.EditedPO(PO.Id, PO.Sys_PurchaseStatusId_FK);

                    return RedirectToAction("Index");
                }
            }
            catch(Exception e) { }


            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;


            ViewBag.Action = "AuthorizationPODirect";
            ViewBag.Title = Resource.Authorization + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
           // ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate; ;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }
        public ActionResult EditPODirectAfterAutorization(int Id)
        {
                      //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");


            PurchaseDirectVM vm = new PurchaseDirectVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Reception.Any())
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                //vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId);
                vm = new PurchaseDirectVM(PO); 
                    if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == vm.IVA && s.Taxes.Code == "002" && s.TaxClass.Code == "Tras" && s.Active))
                        vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == vm.IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;
            }
            catch { }

            ViewBag.Action = "EditPODirectAfterAutorization";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.Folio;

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;



            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = vm.PO_External;//_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;
            
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId,true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPODirectAfterAutorization(PurchaseDirectVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
           
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Edit";
            
           

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;

            if (CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us)
            {
                vm.ETD_S = vm.ETD_E;
                vm.ETA_S = vm.ETA_E;
                ModelState.Remove("ETD_S");
                ModelState.Remove("ETA_S");
            }
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Reception.Any())
                    return RedirectToAction("Index");

                PurchaseOrderExternal IncPo_New = new PurchaseOrderExternal();
                if (vm.PO_PurchaseOrderExternalIncId != null)
                {
                    if (vm.PO_PurchaseOrderExternalIncId != PO.PO_PurchaseOrderExternalINCId_FK)
                    {
                        IncPo_New= _PurchaseOrderExternalRepository.GetSingle(a => a.Id == vm.PO_PurchaseOrderExternalIncId);
                        if (IncPo_New != null)
                        {
                            if (IncPo_New.Used)
                                ModelState.AddModelError("PO_PurchaseOrderExternalIncId", string.Format("INC {0} {1}", Resource.PO, Resource.Invalid));
                        }
                    }

                }
                var MaxAmountIncrease = decimal.Parse(_ParameterRepository.GetParameter("PurchaseOrder", "MaxAmountIncrease")) / 100;
                var MaxQuantityIncrease = decimal.Parse(_ParameterRepository.GetParameter("PurchaseOrder", "MaxQuantityIncrease")) / 100;

                var Buyers = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Buyers;

                int Count = 0;
                foreach (var item in vm.Items)
                {
                    var POItem = PO.PurchaseOrderItem.FirstOrDefault(a => a.Id == item.Id);
                    decimal CurrentQuantity = POItem.Quantity;
                    decimal CurrentUnitCost = POItem.UnitCost;

                    decimal MaxUnitCost = CurrentUnitCost + (CurrentUnitCost * MaxAmountIncrease);
                    decimal MaxQuantity = CurrentQuantity + (CurrentQuantity * MaxQuantityIncrease);

                    if (item.UnitCost > MaxUnitCost)
                        ModelState.AddModelError("Items[" + Count + "].UnitCost", Resource.PurchaseOrderError1 + MaxAmountIncrease.ToString("p2"));

                    if (item.Quantity > MaxQuantity)
                        ModelState.AddModelError("Items[" + Count + "].Quantity", Resource.PurchaseOrderError2 + MaxQuantityIncrease.ToString("p2"));



                    if (item.Buyers == null)
                        item.Buyers = GetBuyers(Buyers, item.BuyerId);
                    

                    Count++;
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        if (vm.PO_PurchaseOrderExternalIncId != null && vm.PO_PurchaseOrderExternalIncId != 0)
                        {
                            if (PO.PO_PurchaseOrderExternalINCId_FK != vm.PO_PurchaseOrderExternalIncId)
                            {
                                if (PO.PurchaseOrderExternal_INC != null)
                                {
                                    PO.PurchaseOrderExternal_INC.Used = false;
                                    PO.PurchaseOrderExternal_INC.Modified_Date = DateTime.Now;
                                    PO.PurchaseOrderExternal_INC.Modified_User = CurrentUserId;
                                    _PurchaseOrderExternalRepository.Edit(PO.PurchaseOrderExternal_INC);
                                }


                                if (IncPo_New != null)
                                {
                                    IncPo_New.Modified_User = CurrentUserId;
                                    IncPo_New.Modified_Date = DateTime.Now;
                                    IncPo_New.Used = true;
                                    _PurchaseOrderExternalRepository.Edit(IncPo_New);
                                }
                            }
                        }
                        else
                        {
                            if (vm.PO_PurchaseOrderExternalIncId == null && PO.PO_PurchaseOrderExternalINCId_FK != null)
                            {
                                PO.PurchaseOrderExternal_INC.Used = false;
                                PO.PurchaseOrderExternal_INC.Modified_Date = DateTime.Now;
                                PO.PurchaseOrderExternal_INC.Modified_User = CurrentUserId;
                                _PurchaseOrderExternalRepository.Edit(PO.PurchaseOrderExternal_INC);
                            }
                        }


                        if (vm.SaveAndSend == 1)
                        {
                            PO.Sys_PurchaseStatusId_FK = 27;
                        }
                        PO.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
                        PO.EditPurchaseOrderUnitCostDirect(vm, CurrentUserId, CompanySystemAlteration.DecimalPrecision);
                        

                        

                        if (PO.DirectPurchase)
                        {
                            if (PO.Quotation != null && PO.Quotation.RequisitionItem.Any())
                            {
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations = vm.Observations;
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.OrderReference = vm.OrderReference;
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.SA_SaleId_FK = vm.ReferenceId;
                                _RequisitionItemRepository.Edit(PO.Quotation.RequisitionItem.FirstOrDefault());
                            }
                                
                        }

                        #region Files

                        if (fileUpload != null && fileUpload.Count > 0)
                        {
                            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "PO", PO.Folio.ToString());
                            Directory.CreateDirectory(pathString);
                            string Department = "PO_";

                            int i = 0;
                            foreach (var File in fileUpload)
                            {
                                if (File != null)
                                {
                                    string FileName = Department + Path.GetFileName(File.FileName);
                                    var physicalPath = Path.Combine(pathString, FileName);
                                    File.SaveAs(physicalPath);

                                    PurchaseOrderFile PO_FIles = new PurchaseOrderFile();
                                    PO_FIles.AddPurchaseOrder(PO.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                    _PurchaseOrderFileRepository.Add(PO_FIles);
                                }
                                i++;
                            }
                        }

                        #endregion
                       

                        _unitOfWork.Commit();
                        scope.Complete();

                    }

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
            
            }
            



            ViewBag.Action = "EditPODirectAfterAutorization";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;
            
            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);

            ViewBag.ExternalFolio = vm.PO_External;//_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;
                                                   //ViewBag.PO_ProjectEnabled = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SaleProject;

            vm.ZeroRate = CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        public ActionResult EditPODraft(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
            ViewBag.Admin = User.IsInRole("Admin");
            ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");


            PurchaseDirectVM vm = new PurchaseDirectVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Reception.Any())
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                //vm = new PurchaseOrderVM(PO, AuthorizationRange, CurrentUserId);
                vm = new PurchaseDirectVM(PO);
                if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == vm.IVA && s.Taxes.Code == "002" && s.TaxClass.Code == "Tras" && s.Active))
                    vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == vm.IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;

                if (PO.Company.CompanySystemAlteration.OC_Authorization)
                {
                    vm.BornAuthorized = true;
                }
                else
                {
                    vm.BornAuthorized = false;
                }
            }
            catch { }

            ViewBag.Action = "EditPODraft";
            ViewBag.Title = Resource.Edit + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.Folio;

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;



            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = vm.PO_External;//_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;

            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPODraft(PurchaseDirectVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {

            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            ViewBag.ActionMenuOperation = "Edit";

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            try
            {
                vm.ETD_S = vm.ETD_E;
                vm.ETA_S = vm.ETA_E;
                ModelState.Remove("ETD_S");
                ModelState.Remove("ETA_S");
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Reception.Any())
                    return RedirectToAction("Index");

                List<int> PODelete = vm.Items.Where(w => w.Id != 0 && w.Id != null).Select(s => s.Id.Value).ToList();
                var poitemdelete = PO.PurchaseOrderItem.Where(w => !PODelete.Contains(w.Id)).ToList();

                foreach (var item in poitemdelete)
                {
                    var reqitem = item.RequisitionItem.Select(s => s.Id).ToList();
                    foreach (var rq in reqitem)
                    {
                        var req = _RequisitionItemRepository.GetSingle(s => s.Id == rq);
                        req.PO_PurchaseOrderItemId_FK = null; 
                        _RequisitionItemRepository.Edit(req);
                    }

                    _unitOfWork.Commit();
                    var itemPO = _PurchaseOrderItemRepository.GetSingle(s => s.Id== item.Id);
                    _PurchaseOrderItemRepository.Delete(itemPO);
                    _unitOfWork.Commit();
                }

                PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();

                PurchaseOrderExternal IncPo_New = new PurchaseOrderExternal();
                if (vm.PO_PurchaseOrderExternalIncId != null)
                {
                    if (vm.PO_PurchaseOrderExternalIncId != PO.PO_PurchaseOrderExternalINCId_FK)
                    {
                        IncPo_New = _PurchaseOrderExternalRepository.GetSingle(a => a.Id == vm.PO_PurchaseOrderExternalIncId);
                        if (IncPo_New != null)
                        {
                            if (IncPo_New.Used)
                                ModelState.AddModelError("PO_PurchaseOrderExternalIncId", string.Format("INC {0} {1}", Resource.PO, Resource.Invalid));
                        }
                    }

                }
              
                var Buyers = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).Buyers;

                int Count = 0;
                foreach (var item in vm.Items)
                { 
                    if (item.Buyers == null)
                        item.Buyers = GetBuyers(Buyers, item.BuyerId); 

                    Count++;
                }
               
                ModelState.Remove("ETD_S");
                ModelState.Remove("ETA_S");
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        if (vm.PO_PurchaseOrderExternalIncId != null && vm.PO_PurchaseOrderExternalIncId != 0)
                        {
                            if (PO.PO_PurchaseOrderExternalINCId_FK != vm.PO_PurchaseOrderExternalIncId)
                            {
                                if (PO.PurchaseOrderExternal_INC != null)
                                {
                                    PO.PurchaseOrderExternal_INC.Used = false;
                                    PO.PurchaseOrderExternal_INC.Modified_Date = DateTime.Now;
                                    PO.PurchaseOrderExternal_INC.Modified_User = CurrentUserId;
                                    _PurchaseOrderExternalRepository.Edit(PO.PurchaseOrderExternal_INC);
                                }


                                if (IncPo_New != null)
                                {
                                    IncPo_New.Modified_User = CurrentUserId;
                                    IncPo_New.Modified_Date = DateTime.Now;
                                    IncPo_New.Used = true;
                                    _PurchaseOrderExternalRepository.Edit(IncPo_New);
                                }
                            }
                        }
                        else
                        {
                            if (vm.PO_PurchaseOrderExternalIncId == null && PO.PO_PurchaseOrderExternalINCId_FK != null)
                            {
                                PO.PurchaseOrderExternal_INC.Used = false;
                                PO.PurchaseOrderExternal_INC.Modified_Date = DateTime.Now;
                                PO.PurchaseOrderExternal_INC.Modified_User = CurrentUserId;
                                _PurchaseOrderExternalRepository.Edit(PO.PurchaseOrderExternal_INC);
                            }
                        }

                        PO.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
                        PO.EditPurchaseOrderxDraft(vm, CurrentUserId, CompanySystemAlteration.DecimalPrecision);
                         
                        if (PO.DirectPurchase)
                        {
                            if (PO.Quotation != null && PO.Quotation.RequisitionItem.Any())
                            {
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_LocationId_FK = vm.LocationId.Value;
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_DepartmentId_FK = vm.DepartmentId.Value;
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations = vm.Observations;
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.OrderReference = vm.OrderReference;
                                PO.Quotation.RequisitionItem.FirstOrDefault().Requisition.SA_SaleId_FK = vm.ReferenceId;
                                _RequisitionItemRepository.Edit(PO.Quotation.RequisitionItem.FirstOrDefault());
                            }

                        }

                        #region Files

                        if (fileUpload != null && fileUpload.Count > 0)
                        {
                            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "PO", PO.Folio.ToString());
                            Directory.CreateDirectory(pathString);
                            string Department = "PO_";

                            int i = 0;
                            foreach (var File in fileUpload)
                            {
                                if (File != null)
                                {
                                    string FileName = Department + Path.GetFileName(File.FileName);
                                    var physicalPath = Path.Combine(pathString, FileName);
                                    File.SaveAs(physicalPath);

                                    PurchaseOrderFile PO_FIles = new PurchaseOrderFile();
                                    PO_FIles.AddPurchaseOrder(PO.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                    _PurchaseOrderFileRepository.Add(PO_FIles);
                                }
                                i++;
                            }
                        }

                        #endregion

                        if (vm.SaveAndSend == 1)
                        {
                            PO.Sys_PurchaseStatusId_FK = 27;
                        }
                        else
                        {
                            PO.Sys_PurchaseStatusId_FK = ((User.IsInRole("Compras_Admin") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin")) && vm.BornAuthorized) ? 24 : 21;
                        }

                        _unitOfWork.Commit();
                        scope.Complete();

                    }
                    
                        var DataPurchaseOrder = _PurchaseOrderRepository.GetSingle(b => b.Id == vm.Id,
                                                                               i => i.Company,
                                                                               iii => iii.Incoterm,
                                                                               c => c.Warehouse,
                                                                               d => d.ValueTaxes,
                                                                               e => e.PaymentTerms,
                                                                               f => f.Provider_CB,
                                                                               g => g.Provider,
                                                                               ii => ii.PurchaseOrderItem.Select(si => si.Article),
                                                                               ii => ii.PurchaseOrderItem.Select(si => si.UnitOfMeasureConversion)
                                                                               );

                        if (DataPurchaseOrder.Sys_PurchaseStatusId_FK == 21)
                            _NotificationServices.EditedPO(DataPurchaseOrder.Id, DataPurchaseOrder.Sys_PurchaseStatusId_FK);

                        if (DataPurchaseOrder.Sys_PurchaseStatusId_FK == 24)
                        {
                            if (DataPurchaseOrder.Provider.ExternalEmailSend)
                            {

                                List<Attachment> List_Attachment = new List<Attachment>();
                                ViewModels.Purchases.Reports.PurchaseOrderVM POvm = new ViewModels.Purchases.Reports.PurchaseOrderVM(DataPurchaseOrder)
                                {
                                    Observations = vm.Observations
                                };

                                PDFResult Builder;
                                NotificationTemplate NT = GetTemplate("ExternalAuthorizedPO");

                                string PDF = DataPurchaseOrder.Provider.Foreign ? "PDFPurchaseOrder_IN" : "PDFPurchaseOrder";


                                if (DataPurchaseOrder.Provider.Foreign)
                                    POvm.Numbertxt = NumberToText_IN.Convert(DataPurchaseOrder.Total, true, " ", DataPurchaseOrder.Quotation.Currency.Code);
                                else
                                {
                                    if (ViewBag.Language == 2)
                                        POvm.Numbertxt = NumberToText_IN.Convert(DataPurchaseOrder.Total, true, " ", DataPurchaseOrder.Quotation.Currency.Code);
                                    else
                                        POvm.Numbertxt = NumberToText_ES.Convert(
                                            DataPurchaseOrder.Total,
                                            true,
                                            DataPurchaseOrder.Quotation.Currency.Code == "MXN" ? "pesos " : " ",
                                            " " + DataPurchaseOrder.Quotation.Currency.Code
                                            );


                            }


                            Builder = new PDFResult(this, PDF, POvm);
                                List_Attachment.Add(new Attachment(Builder.GetPdfStream(), POvm.Folio + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));

                                string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                                string FilePath = Path.Combine(DefaultPathFiles, DataPurchaseOrder.Cat_CompanyId_FK.ToString(), "MailLegends", NT.Id.ToString());

                                if (DataPurchaseOrder.Provider.Foreign)
                                {
                                    if (NT.EnglishLegend != null && NT.EnglishLegend != "")
                                        FilePath = Path.Combine(FilePath, NT.EnglishLegend);
                                }
                                else
                                {
                                    if (NT.SpanishLegend != null && NT.SpanishLegend != "")
                                        FilePath = Path.Combine(FilePath, NT.SpanishLegend);
                                }
                                string FullFilePath = System.Web.HttpContext.Current.Server.MapPath(FilePath);
                                if (System.IO.File.Exists(FullFilePath))
                                    List_Attachment.Add(new Attachment(FullFilePath, System.Net.Mime.MediaTypeNames.Application.Pdf));

                                _NotificationServices.ExternalAuthorizedPO(vm.Id.Value, vm.Observations, List_Attachment);
                            }
                            else
                                _NotificationServices.AuthorizedPO(vm.Id.Value);
                        } 
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

            }
            



            ViewBag.Action = "EditPODraft";
            ViewBag.Title = Resource.Edit + " " + Resource.Draft + " " + Resource.PurchaseOrder + " " + Resource.Folio + ": " + vm.PrefixFolio;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);

            ViewBag.ExternalFolio = vm.PO_External; 

            vm.ZeroRate = CompanySystemAlteration.ZeroRate;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        public ActionResult Clone(int Id)
        {
            PurchaseDirectVM vm = new PurchaseDirectVM();
            
            if (!User.IsInRole("Compras_Admin") && !User.IsInRole("Admin") && !User.IsInRole("Compra_Directa"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (PO == null)
                    return RedirectToAction("Index");

                var ReqItem = _RequisitionItemRepository.FindBy(a => a.PurchaseOrderItem.PO_PurchaseOrderId_FK == PO.Id).FirstOrDefault();
                if (ReqItem == null)
                    return RedirectToAction("Index");

                vm = new PurchaseDirectVM(PO)
                {
                    User = CurrentUserFullName
                ,
                    TypePurchase = true
                ,
                    BornAuthorized = true
                ,
                    CurrencyId = PO.Quotation.Cat_CurrencyId_FK
                ,
                    RequiredDate = PO.RequiredDate
                ,
                    Observations = ReqItem.Requisition.Observations
                ,
                    MultipleLoad = false
                ,
                    QuantityLoad = 2
                   , FromClone = true
                };

                vm.CompanyId = CurrentCompanyId;

                //if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == vm.IVA && s.Taxes.Code == "002" && s.TaxClass.Code == "Tras" && s.Active))
                //    vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == vm.IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;

                if (PO.Sys_PurchaseStatusId_FK != 26)
                    vm.Folio = "";
                else
                    vm.PO_PurchaseOrderCloneId = Id;


                if (PO.PO_External)
                    vm.PO_External = true;

                if (PO.ImportType != null)
                    vm.ImportType = PO.ImportType;
                if (PO.Cat_Prodvider_CBId_FK != null)
                    vm.CustomAgentId = PO.Cat_Prodvider_CBId_FK;


                vm.ValueTaxesId = _ValuesTaxesRepository.FindBy(a => a.TaxClassId_FK == (int)Model.System.enums.TaxesConfig.eClassTaxes.Trasladado &&
                  a.TaxesId_FK == (int)Model.System.enums.TaxesConfig.eTaxes.IVA && a.Active && 
                  a.Value==vm.IVA
                ).FirstOrDefault()?.Id;
                
                    


                ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
                ViewBag.Admin = User.IsInRole("Admin");
                ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");
            }
            catch
            {
                return RedirectToAction("Index");
            }


            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            ViewBag.Title = string.Format("{0} {1}", Resource.Clone, Resource.PurchaseOrder);
            ViewBag.Action = "CreatePurchase";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = vm.PO_External;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            vm.ZeroRate = CompanySystemAlteration.ZeroRate;
            bool Logistic = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Logistic;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Trasladado,Model.System.enums.TaxesConfig.eTaxes.IVA,true);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clone(PurchaseDirectVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            ViewBag.Title = string.Format("{0} {1}", Resource.Clone, Resource.PurchaseOrder);
            ViewBag.Action = "CreatePurchase";
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.InEnglish = InEnglish;
            try
            {
                ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
                ViewBag.ActionMenuOperation = "Write";
                PurchaseOrderExternal FolioEx = new PurchaseOrderExternal();
                decimal ValueTaXR = 0;

                if (!User.IsInRole("Compras_Admin") && !User.IsInRole("Admin") && !User.IsInRole("Compra_Directa"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                ViewBag.Compras_Admin = User.IsInRole("Compras_Admin");
                ViewBag.Admin = User.IsInRole("Admin");
                ViewBag.Compra_Directa = User.IsInRole("Compra_Directa");

                if (vm.CompanyId != CurrentCompanyId)
                {
                    ModelState.AddModelError("", Resource.CompanyError3);
                }

                if (vm.Retention)
                {
                    ValueTaXR = _ValuesTaxesRepository.GetSingle(a => a.Id == vm.TaxeId).Value;
                    if (ValueTaXR == 0 || ValueTaXR < 0)
                        ModelState.AddModelError("", Resource.SelectedTaxNotValid);
                }

                if (vm.PO_External && vm.PurchaseOrderExternalId != null)
                {
                    if (vm.TypePurchase)
                    {
                        var dataEx = _PurchaseOrderExternalRepository.GetSingle(a => a.Id == vm.PurchaseOrderExternalId);
                        if (dataEx == null)
                            ModelState.AddModelError("", Resource.Folio + " " + Resource.External + " " + Resource.Required3);
                        else
                            FolioEx = dataEx;
                    }
                    else
                    {
                        var dataEx = _PurchaseOrderRepository.GetSingle(a => a.Id == vm.PurchaseOrderExternalId && a.Sys_PurchaseStatusId_FK == 24);
                        if (dataEx == null)
                            ModelState.AddModelError("", Resource.Folio + " " + Resource.PO + " " + Resource.Invalid);
                    }
                }

                if (vm.PO_ProjectEnabled && vm.PO_Project)
                {
                    if (!vm.OrderReference)
                        ModelState.AddModelError("OrderReference", Resource.Required);
                }

                if (ModelState.IsValid)
                {
                    int NewPOId = 0;
                    using (TransactionScope scope = new TransactionScope())
                    {
                        Requisition NewRequisition = new Requisition();
                        Quotation NewQuotation = new Quotation();
                        PurchaseOrder NewPurchaseOrder = new PurchaseOrder();

                        #region Requisicion
                        int FolioRequisicion = _RequisitionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        RequisitionVM requisitionvm = new RequisitionVM()
                        {
                            RequiredDate = vm.RequiredDate,
                            LocationId = vm.LocationId,
                            DepartmentId = vm.DepartmentId,
                            GroupId = vm.GroupId,
                            OrderReference = vm.OrderReference,
                            Observations = vm.Observations,
                            SaleId = vm.OrderReference == true ? vm.ReferenceId : null,

                        };

                        List<RequisitionItemVM> Lst_requisitionItemvm = new List<RequisitionItemVM>();

                        foreach (var item in vm.Items)
                        {
                            RequisitionItemVM requisitionItemvm = new RequisitionItemVM
                            {
                                Quantity = item.Quantity,
                                UnitCost = item.UnitCost,
                                Observations = item.Observations,
                                Manual = false,
                                ArticleId = item.ArticleId,
                                UnitOfMeasureId = item.UnitOfMeasureId

                            };

                            Lst_requisitionItemvm.Add(requisitionItemvm);
                        }
                        requisitionvm.Item = Lst_requisitionItemvm;

                        NewRequisition.UpdateRequisition(requisitionvm, FolioRequisicion, CurrentCompanyId, CurrentUserId, true);
                        _RequisitionRepository.Add(NewRequisition);
                        NewRequisition.Sys_PurchaseStatusId_FK = 2;
                        NewRequisition.Authorized_Admin_UserId_FK = CurrentUserId;
                        NewRequisition.Authorized_Comments = string.Format("{0} {1}", Resource.Authorization, Resource.Automatic);

                        _unitOfWork.Commit();
                        #endregion

                        #region Cotizacion
                        int QuotationFolio = _QuotationRepository.NextFolio(_CompanyRepository, CurrentCompanyId, true);

                        DirectQuotationVM DirectQuotationVM = new DirectQuotationVM()
                        {
                            Folio = QuotationFolio,
                            GroupId = vm.GroupId,
                            CurrencyId = vm.CurrencyId,
                            ProviderId = vm.ProviderId,
                        };

                        NewQuotation.AddDirectQuotation(DirectQuotationVM, QuotationFolio, true, CurrentCompanyId, CurrentUserId);
                        _QuotationRepository.Add(NewQuotation);

                        _unitOfWork.Commit();

                        #endregion

                        #region Compra             
                        int POFolio = 0;
                        int? PO_ParentId = null;
                        if (vm.PO_External && vm.TypePurchase)
                        {
                            POFolio = FolioEx.Folio;
                            FolioEx.Used = true;
                            FolioEx.Modified_Date = DateTime.Now;
                            FolioEx.Modified_User = CurrentUserId;

                            _PurchaseOrderExternalRepository.Edit(FolioEx);
                        }
                        else
                        {
                            POFolio = _PurchaseOrderRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                            if (vm.PO_External)
                                PO_ParentId = vm.PurchaseOrderExternalId;
                        }

                        var Provider = _ProviderRepository.GetSingle(a => a.Id == vm.ProviderId.Value);
                        decimal IVA = Convert.ToDecimal(_ParameterRepository.GetParameter("Admin", "IVA"));
                        decimal ExchangeRate = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId.Value).ExchangeRate;
                        decimal TenPercentageTolerance = Convert.ToDecimal(_ParameterRepository.GetParameter("PurchaseOrder", "AverageOfTenPercent"));

                        NewPurchaseOrder.AddPurchaseOrderDirect(vm, CurrentCompanyId, POFolio, NewQuotation.Id, IVA, ExchangeRate, CurrentUserId, ValueTaXR, CompanySystemAlteration.DecimalPrecision);

                        NewPurchaseOrder.Sys_PurchaseStatusId_FK = ((User.IsInRole("Compras_Admin") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin")) && vm.BornAuthorized) ? 24 : 21;
                        NewPurchaseOrder.PO_ParentId_FK = PO_ParentId;

                        _PurchaseOrderRepository.Add(NewPurchaseOrder);
                        _unitOfWork.Commit();
                        NewPOId = NewPurchaseOrder.Id;

                        if (NewPurchaseOrder.Sys_PurchaseStatusId_FK == 21)
                            _NotificationServices.EditedPO(NewPurchaseOrder.Id, NewPurchaseOrder.Sys_PurchaseStatusId_FK);

                        #endregion

                        foreach (var item in NewRequisition.RequisitionItem)
                        {
                            item.Qtn_QuotationId_FK = NewQuotation.Id;
                            item.PO_PurchaseOrderItemId_FK = NewPurchaseOrder.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().Id;
                            _RequisitionItemRepository.Edit(item);
                        }

                        #region Files

                        if (fileUpload != null && fileUpload.Count > 0)
                        {
                            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "PO", NewPurchaseOrder.Folio.ToString());
                            Directory.CreateDirectory(pathString);
                            string Department = "PO_";

                            int i = 0;
                            foreach (var File in fileUpload)
                            {
                                if (File != null)
                                {
                                    string FileName = Department + Path.GetFileName(File.FileName);
                                    var physicalPath = Path.Combine(pathString, FileName);
                                    File.SaveAs(physicalPath);

                                    PurchaseOrderFile PO_FIles = new PurchaseOrderFile();
                                    PO_FIles.AddPurchaseOrder(NewPurchaseOrder.Id, FileName, vm.ObservationsFiles[i], CurrentUserId);
                                    _PurchaseOrderFileRepository.Add(PO_FIles);
                                }
                                i++;
                            }
                        }

                        #endregion


                        #region Logistic
                        if (vm.PO_PurchaseOrderCloneId != null)
                        {
                            Logistic log = _LogisticRepository.GetSingle(s => s.PO_PurchaseOrderId_FK == vm.PO_PurchaseOrderCloneId);
                            if (log != null)
                            {
                                log.PO_PurchaseOrderId_FK = NewPOId;
                                _LogisticRepository.Edit(log);
                            }

                            PurchaseOrder po = _PurchaseOrderRepository.GetSingle(s => s.Id == vm.PO_PurchaseOrderCloneId);
                            if (po.PPInvoiceOC.Any())
                            {
                                List<PPInvoiceOC> lst_PPInvoiceOC = new List<PPInvoiceOC>();
                                lst_PPInvoiceOC = po.PPInvoiceOC.ToList();
                                foreach (var item in lst_PPInvoiceOC)
                                {
                                    item.PO_PurchaseOrderId_FK = NewPOId;
                                    _PPInvoiceOCRepository.Edit(item);
                                }
                            }
                        }
                        #endregion

                        _unitOfWork.Commit();

                        #region AddQuotes 
                        var W = _WarehouseRepository.GetSingle(s => s.Id == vm.WarehouseId);
                        if (!_FreightRepository.GetAll().Any(a => a.OCityId_FK == vm.CityId && a.DCityId_FK == W.Cat_CityId_FK))
                        {
                            Freight F = new Freight();
                            F.Created_Date = DateTime.Now;
                            F.Created_User = CurrentUserId;
                            F.OCityId_FK = vm.CityId.Value;
                            F.DCityId_FK = W.Cat_CityId_FK;
                            F.Payment = 0;
                            F.Outbound = false;
                            _FreightRepository.Add(F);
                        }

                        foreach (var A in vm.Items)
                        {
                            var Art = _ArticleRepository.GetSingle(s => s.Id == A.ArticleId);
                            if (!_ImportRepository.GetAll().Any(a => a.CityId_FK == vm.CityId && a.GroupId_FK == Art.SubGroup.Cat_GroupId_FK))
                            {
                                Import F = new Import();
                                F.Created_Date = DateTime.Now;
                                F.Created_User = CurrentUserId;
                                F.CityId_FK = vm.CityId.Value;
                                F.GroupId_FK = Art.SubGroup.Cat_GroupId_FK;
                                F.Payment = 0;
                                _ImportRepository.Add(F);
                            }
                            if (!_TariffRepository.GetAll().Any(a => a.ClassId_FK == Art.Cat_ClassId_FK && a.GroupId_FK == Art.SubGroup.Cat_GroupId_FK))
                            {
                                Tariff F = new Tariff();
                                F.Created_Date = DateTime.Now;
                                F.Created_User = CurrentUserId;
                                F.ClassId_FK = Art.Cat_ClassId_FK;
                                F.GroupId_FK = Art.SubGroup.Cat_GroupId_FK;
                                F.Payment = 0;
                                _TariffRepository.Add(F);
                            }

                        }
                        _unitOfWork.Commit();
                        #endregion

                        scope.Complete();
                    }

                    return RedirectToAction("Detail", new { Id = NewPOId });
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = vm.PO_External;
            
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            vm.ZeroRate = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;
            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            GetViewbags();
            return View("DirectPurchase", vm);
        }


        public ActionResult ProofOfPurchaseDocuments()
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/ProofOfPurchaseDocuments";
            bool ocPropias = false;
            if (User.IsInRole("Compras_Propias"))
                ocPropias = true;
            ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>();
            try
            {


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _PurchaseOrderRepository.GetPurchaseOrders(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null, users,ocPropias,CurrentUserId))
                    Result.Add(new PurchaseOrderVM(item));

                PurchaseOrderVM LastItem = null;
                foreach (var item in Result.OrderBy(a=>a.Folio))
                {
                  

                    if (LastItem != null)
                    {
                        if (LastItem.Folio == item.Folio - 1)
                        {
                            if (LastItem.FolioParent == null)
                                item.FolioParent = LastItem.Folio;
                            else
                                item.FolioParent = LastItem.FolioParent;

                        }
                    }


                        LastItem = item;

                }




            }
            catch (Exception e) { }

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;

            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixQuotation);
            ViewBag.PrefixDirectQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDirectQuotation);

            

            return View(Result);
        }
        [HttpPost]
        public ActionResult ProofOfPurchaseDocuments(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Group, int? Status, int? Sale, int? Invoice)
        {
            bool ocPropias = false;
            if (User.IsInRole("Compras_Propias"))
                ocPropias = true;

            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/ProofOfPurchaseDocuments";
            ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>();
            try
            {

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _PurchaseOrderRepository.GetPurchaseOrders(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Group, Status, users,ocPropias,CurrentUserId))
                    Result.Add(new PurchaseOrderVM(item));

                PurchaseOrderVM LastItem = null;
                foreach (var item in Result.OrderBy(a => a.Folio))
                {

                    if (LastItem != null)
                    {
                        if (LastItem.Folio == item.Folio - 1)
                        {
                            if (LastItem.FolioParent == null)
                                item.FolioParent = LastItem.Folio;
                            else
                                item.FolioParent = LastItem.FolioParent;

                        }
                    }


                    LastItem = item;


                }




            }
            catch (Exception e) { }

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;

            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixQuotation);
            ViewBag.PrefixDirectQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDirectQuotation);

            

            return View(Result);
        }

        public ActionResult ProofOfPurchaseDoc_PDF(int Po_parent_Id, string child_po_Ids, int Quantity)
        {
            ViewModels.Purchases.Reports.PurchaseOrderVM vm = new ViewModels.Purchases.Reports.PurchaseOrderVM();

            bool Foreign = false;
            try
            {
                if (Quantity == 0)
                    Quantity = 1;

                ViewBag.Quantity = Quantity;
                var Data = _PurchaseOrderRepository.FindBy(a => a.Id == Po_parent_Id).FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

                vm = new ViewModels.Purchases.Reports.PurchaseOrderVM(Data);


                Foreign = Data.Provider.Foreign;

                if (Foreign)
                    vm.Numbertxt = NumberToText_IN.Convert(Data.Total*Quantity, true, " ", Data.Quotation.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        vm.Numbertxt = NumberToText_IN.Convert(Data.Total * Quantity, true, " ", Data.Quotation.Currency.Code);
                    else
                        vm.Numbertxt = NumberToText_ES.Convert(
                                            Data.Total,
                                            true,
                                            Data.Quotation.Currency.Code == "MXN" ? "pesos " : " ",
                                            " " + Data.Quotation.Currency.Code
                                            );
                } 

            }
            catch
            {

            }

            var builder = new PDFResult(this, "ProofOfPurchaseDoc_PDF", vm);

            return builder.GetPdf();
            
            

        }

        public ActionResult UpdatePriceconsigned(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            
            PurchaseDirectVM vm = new PurchaseDirectVM();
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id && 
                                                              a.Cat_CompanyId_FK==CurrentCompanyId && 
                                                              a.Sys_PurchaseStatusId_FK==24 && a.IsThisPurchaseOnConsignment).FirstOrDefault();
                if (PO == null)
                    return RedirectToAction("Index");

                var AuthorizationRange = _CompanyAuthorizationRangeRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                vm = new PurchaseDirectVM(PO, true);

               
               

                if (_ValuesTaxesRepository.GetAll().Any(s => s.Value == vm.IVA && s.Taxes.Code == "002" && s.TaxClass.Code == "Tras" && s.Active))
                    vm.ValueTaxesId = _ValuesTaxesRepository.GetSingle(s => s.Value == vm.IVA && s.TaxClass.Code == "Tras" && s.Taxes.Code == "002" && s.Active).Id;

                if (vm.CanAuthorize == false)
                    return RedirectToAction("Index");
            }
            catch { }

            ViewBag.Action = "UpdatePriceconsigned";
            ViewBag.Title = Resource.Add + " " + Resource.Cost + " " + Resource.Folio + ": " + vm.PrefixFolio;

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;

            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch; 
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("DirectPurchase", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePriceconsigned(PurchaseDirectVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            if (!ModelState.IsValid)
                goto _return;

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.Id && 
                                                              a.Cat_CompanyId_FK == CurrentCompanyId && 
                                                              a.Sys_PurchaseStatusId_FK == 24&&
                                                              a.IsThisPurchaseOnConsignment).FirstOrDefault();

                POConsignacionLog POL = new POConsignacionLog
                {
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Last_Total = PO.Total
                };


                if (PO == null)
                    return RedirectToAction("Index");


                PO.Modified_Date = DateTime.Now;
                PO.Modified_User = CurrentUserId;

                foreach(var poItem in vm.Items)
                {
                    var ItemData= PO.PurchaseOrderItem.Where(a => a.Id == poItem.Id).FirstOrDefault();

                    if (ItemData == null)
                        continue;

                    if (ItemData.UnitCost == poItem.UnitCost.Value && ItemData.ReceptionItem.Count>0)
                        continue;

                    #region Log
                    POConsignacionLogItem POL_Item = new POConsignacionLogItem();
                    POL_Item.Last_UnitCost = ItemData.UnitCost;
                    POL_Item.new_UnitCost = poItem.UnitCost.Value;
                    POL_Item.Created_Date = DateTime.Now;
                    POL_Item.Created_User = CurrentUserId;
                    POL_Item.PurchaseOrderItemId = ItemData.Id;
                    POL.POConsignacionLogItem.Add(POL_Item);
                    #endregion

                    ItemData.UnitCost = poItem.UnitCost.Value;
                    ItemData.SubTotal = (poItem.UnitCost.Value * ItemData.Quantity);
                    ItemData.Modified_Date = DateTime.Now;
                    ItemData.Modified_User = CurrentUserId;

                    decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                  .FindBy(a =>
                                      a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK ==poItem.ArticleId
                                      && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                  //&& a.Warehouse_Lot.IntegratedCost == true
                                  )
                                  .Select(a => a.CurrentQuantity)
                                  .DefaultIfEmpty(0)
                                  .Sum();

                    decimal Reserved = _Warehouse_ReservedRepository
                        .FindBy(a =>
                            a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK ==poItem.ArticleId
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                        //&& a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                        )
                        .Select(a => a.Quantity)
                        .DefaultIfEmpty(0)
                        .Sum();

                    decimal CurrentAverageCost = ItemData.Article.AverageCost;

                    decimal CurrentCalAverageCost = CurrentAverageCost * (AllCurrentQuantity + Reserved);
                    


                    var ReceptionItem = ItemData.ReceptionItem.FirstOrDefault();

                    decimal CurrentUnitCost=ReceptionItem.Warehouse_LotItem.Warehouse_Lot.UnitCost;

                    decimal NewAverageCost = CurrentAverageCost;

                    decimal _UnitCost = CurrentUnitCost;
                    decimal AddQuantity = ReceptionItem.Warehouse_LotItem.Quantity;
                    var AverageCost = _UnitCost * AddQuantity;

                    NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + AddQuantity + Reserved);

                    ItemData.Article.AverageCost = NewAverageCost;
                    ReceptionItem.Warehouse_LotItem.Warehouse_Lot.UnitCost = poItem.UnitCost.Value;
                    ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Modified_Date = DateTime.Now;
                    ReceptionItem.Warehouse_LotItem.Warehouse_Lot.Modified_User = CurrentUserId;
                    _Warehouse_LotRepository.Edit(ReceptionItem.Warehouse_LotItem.Warehouse_Lot);
                    _PurchaseOrderItemRepository.Edit(ItemData);
                    _ArticleRepository.Edit(ItemData.Article);

                    

                }

                PO.Total = PO.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.SubTotal);
                POL.New_Total = PO.Total;
                PO.POConsignacionLog.Add(POL);
                _PurchaseOrderRepository.Edit(PO);
                _unitOfWork.Commit();

                _IPolicyService.CreatePolicy(123, POL.Id, CurrentCompanyId);
                _IPolicyService.CreatePolicy(124, POL.Id, CurrentCompanyId);
                _IPolicyService.CreatePolicy(125, POL.Id, CurrentCompanyId);

                return RedirectToAction("Index");



            }
            catch (Exception)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

                _return:
                ViewBag.Action = "UpdatePriceconsigned";
            ViewBag.Title = Resource.Add + " " + Resource.Cost + " " + Resource.Folio + ": " + vm.PrefixFolio;

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.currendy = _IComboBox.GetCurrency(true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PO_external = _IComboBox.Get_PO_external(CurrentCompanyId, true, false);
            ViewBag.ExternalFolio = CompanySystemAlteration.PurchaseOrderExternal;
            ViewBag.PO_ProjectEnabled = CompanySystemAlteration.SaleProject;
            ViewBag.ZeroRateCompany = CompanySystemAlteration.ZeroRate;
            ViewBag.Logistic = CompanySystemAlteration.Logistic;
            vm.LogisticCompany = CompanySystemAlteration.Logistic;
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.IncPos = _IComboBox.Get_PO_INC(CurrentCompanyId, true, false);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(1, 2, true);
            ViewBag.IsManifiestoCompany = CompanySystemAlteration.IsManifiesto;

            ViewBag.EnableConsignmentPurchases = CompanySystemAlteration.ConsignmentPurchases;
            ViewBag.IsBranch = CompanySystemAlteration.Branch;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.RegionDestination = _IComboBox.GetRegionDestination(CurrentCompanyId, true);
            return View("DirectPurchase", vm);

        }

        public ActionResult RerportPurchasesOrder()
        {
            //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/PurchaseOrderArticle";
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            List<PurchaseOrderReceptionArticleVM> Result = new List<PurchaseOrderReceptionArticleVM>();
            try
            {
                //var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                //foreach (var item in _PurchaseOrderItemRepository.GetPurchaseOrderItemsDetail(DateStart, DateTime.Now, CurrentCompanyId, null, null, null, 24, null, null, null, null, null, null, null, null, users, null, null, null,null))
                //    Result.Add(new PurchaseOrderReceptionArticleVM(item));
            }
            catch { }

            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Buyer = GetBuyer(Resource.PO);
            ViewBag.Status = CbmStatus;
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId,2);///va a precargar telefonia  - voy a validar si hacemos parametro desde cia para elegirlo desde alla 
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            //ViewBag.POs = GetPos2();

            return View(Result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RerportPurchasesOrder(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Article,int? Status, int? OC, int? Buyer, int? BuyerInitials, int Invoice, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? GroupId, int? SubgroupId, int? ClassId, int? Group3Id, int? BrandId)
        {

            if (Status == null)
                Status = 24;
            //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/PurchaseOrderArticle";

            List<PurchaseOrderReceptionArticleVM> Result = new List<PurchaseOrderReceptionArticleVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _PurchaseOrderItemRepository.GetPurchaseOrderItemsDetail(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Article, Status, OC, Buyer, BuyerInitials, Cl1, Cl2, Cl3, Cl4, Cl5, users, GroupId, SubgroupId, ClassId, Group3Id, BrandId))
                    Result.Add(new PurchaseOrderReceptionArticleVM(item));
            }
            catch { }

            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Buyer = GetBuyer(Resource.PO);
            ViewBag.Status = CbmStatus;
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            ViewBag.Group2 = SubgroupId;
            ViewBag.Group3 = Group3Id;
            //ViewBag.POs = GetPos2(Result);

            return View(Result);
        }

        public ActionResult RerportPurchasesOrderExcel(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Article, int? Status, int? OC, int? Buyer, int? BuyerInitials, int Invoice, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? GroupId, int? SubgroupId, int? ClassId,int? Group3Id, int? BrandId)
        {
            if (Status == null)
                Status = 24;
            try
            {
                DataTable DT = new DataTable();



                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.Date + " " + Resource.Required2, typeof(DateTime));
                DT.Columns.Add(Resource.Month, typeof(string));
                DT.Columns.Add(Resource.Provider, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Description + " CITY CELL", typeof(string));
                DT.Columns.Add(Resource.Observations + " OC", typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Model, typeof(string));
                DT.Columns.Add(Resource.Group + " 1", typeof(string));
                DT.Columns.Add(Resource.Group + " 2", typeof(string));
                DT.Columns.Add(Resource.Group + " 3", typeof(string));
                DT.Columns.Add(Resource.Class, typeof(string));
                DT.Columns.Add(Resource.Buyer, typeof(string));
                DT.Columns.Add(Resource.UnitOf + " " + Resource.Measure, typeof(string));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                DT.Columns.Add(Resource.UnitCost, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal, typeof(decimal));
                DT.Columns.Add(Resource.Tax, typeof(decimal));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal + " MXN", typeof(decimal));
                DT.Columns.Add(Resource.Received, typeof(string));
                DT.Columns.Add(Resource.Date + " " + Resource.Received, typeof(DateTime));
                DT.Columns.Add( "Id",typeof(decimal));
                DT.Columns.Add(Resource.Lot , typeof(decimal));
                DT.Columns.Add(Resource.Received + " " + Resource.Quantity, typeof(decimal));
                DT.Columns.Add(Resource.Serie + " IMEI", typeof(string));
                DT.Columns.Add(Resource.Ticket, typeof(string));
                DT.Columns.Add(Resource.Date + " " + Resource.Ticket, typeof(string));
                DT.Columns.Add(Resource.InvoiceFolio, typeof(string));
                DT.Columns.Add(Resource.Invoice + " " + Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Date + " " + Resource.Invoice, typeof(DateTime));
                DT.Columns.Add(Resource.Date + " " + Resource.Payment, typeof(DateTime));
                
                
               

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var Data = _PurchaseOrderItemRepository.GetPurchaseOrderItemsDetail(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Article, Status, OC, Buyer, BuyerInitials, Cl1, Cl2, Cl3, Cl4, Cl5, users, GroupId, SubgroupId, ClassId, Group3Id, BrandId).ToList();


                foreach (var item in Data)
                {
                    PurchaseOrderReceptionArticleVM DataVM = new PurchaseOrderReceptionArticleVM(item);

                    if (DataVM.Recibed && DataVM.ReceptionItemList != null && DataVM.ReceptionItemList.Any())
                    {
                        foreach (var serie in DataVM.ReceptionItemList)
                        {
                            DT.Rows.Add(
                                DataVM.Estatus,
                                DataVM.Folio,
                                DataVM.Date,
                                DataVM.RequiredDate,
                                DataVM.Month,
                                DataVM.Provider,
                                DataVM.Warehouse,
                                DataVM.ArticleCode,
                                DataVM.ArticleName,
                                DataVM.ItemDescription,
                                DataVM.ObvservationOC,
                                DataVM.Brand,
                                DataVM.Model,
                                DataVM.Group,
                                DataVM.SubGroup,
                                DataVM.Group3,
                                DataVM.Class,
                                DataVM.Buyer2,
                                DataVM.UM,
                                DataVM.Currency,
                                DataVM.ExchangeRate,
                                DataVM.Quantity,
                                DataVM.UnitCost,
                                DataVM.UnitCost, 
                                DataVM.UnitCost * DataVM.IVA / DataVM.Subtotal, 
                                DataVM.UnitCost * (1 + DataVM.IVA / DataVM.Subtotal), 
                                DataVM.SubtotalMXN,
                                "SI", 
                                serie.Created,
                                serie.Folio,
                                serie.Lot,
                                serie.ToReceive,
                                serie.NoSerie,
                                serie.Ticket,
                                serie.TicketDate,
                                DataVM.InvoiceFolio,
                                DataVM.InvoiceStatus,
                                DataVM.DateInvoice,
                                DataVM.DatePaid
                            );
                        }
                    }
                    else
                    {
                        DT.Rows.Add(
                            DataVM.Estatus,
                            DataVM.Folio,
                            DataVM.Date,
                            DataVM.RequiredDate,
                            DataVM.Month,
                            DataVM.Provider,
                            DataVM.Warehouse,
                            DataVM.ArticleCode,
                            DataVM.ArticleName,
                            DataVM.ItemDescription,
                            DataVM.ObvservationOC,
                            DataVM.Brand,
                            DataVM.Model,
                            DataVM.Group,
                            DataVM.SubGroup,
                            DataVM.Group3,
                            DataVM.Class,
                            DataVM.Buyer2,
                            DataVM.UM,
                            DataVM.Currency,
                            DataVM.ExchangeRate,
                            DataVM.Quantity,
                            DataVM.UnitCost,
                            DataVM.Subtotal,
                            DataVM.IVA,
                            DataVM.Total,
                            DataVM.SubtotalMXN,
                            "NO", // Received no
                            null,
                            null,
                            null,
                            0,
                            null,
                            DataVM.Tickets,
                            DataVM.TicketDate,
                            DataVM.InvoiceFolio,
                            DataVM.InvoiceStatus,
                            DataVM.DateInvoice,
                            DataVM.DatePaid
                          
                        );
                    }
                }

                string FileName = string.Format("{0}", "Compras Recibidas Detalle");
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion

        #region Ajax

        public ActionResult CancelPurchaseOrder(int PurchaseOrder, bool Clone)
        {
            try
            {
                var _PurchaseOrder = _PurchaseOrderRepository.GetSingle(a => a.Id == PurchaseOrder);
                if (_PurchaseOrder == null
                    || _PurchaseOrder.Sys_PurchaseStatusId_FK == 25
                    || _PurchaseOrder.Sys_PurchaseStatusId_FK == 26
                    || _PurchaseOrder.Received == true
                    || _PurchaseOrder.Cat_CompanyId_FK != CurrentCompanyId
                    )
                    return Json(0);

                if (!Clone)
                {
                    if (_PurchaseOrder.PPInvoiceOC.Any())
                    {
                        List<PPInvoiceOC> lst_PPInvoiceOC = new List<PPInvoiceOC>();
                        lst_PPInvoiceOC = _PurchaseOrder.PPInvoiceOC.ToList();
                        foreach (var item in lst_PPInvoiceOC)
                        {
                            _PPInvoiceOCRepository.Delete(item);
                        }
                    }
                }
                
                _PurchaseOrder.CancelPurchaseOrder(CurrentUserId, string.Format("{0} {1} {2}", Resource.Cancelled, Resource.For, CurrentUserFullName));
                

                _PurchaseOrderRepository.Edit(_PurchaseOrder);

                _unitOfWork.Commit();
                _ManifiestoFinancialServices.ReleaseValeFromPurchaseCancel(PurchaseOrder, CurrentUserId);
                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult NoReceptionsPurchaseOrder(int PurchaseOrder)
        {
            try
            {
                var _PurchaseOrder = _PurchaseOrderRepository.GetSingle(a => a.Id == PurchaseOrder);
                if (_PurchaseOrder == null
                    || _PurchaseOrder.Sys_PurchaseStatusId_FK != 24
                    || _PurchaseOrder.Received == true
                    || _PurchaseOrder.Cat_CompanyId_FK != CurrentCompanyId
                    )
                    return Json(0);

                //if (!_PurchaseOrder.RequisitionItem.Any(a => a.Qtn_QuotationId_FK == null))
                //    return Json(0);

                _PurchaseOrder.NoReceptionsPurchaseOrder(CurrentUserId);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetThirdGroupBySubGroup(int SubGroupId)
        {
            try
            {
                return Json(_IComboBox.GetThirdGroup(CurrentCompanyId, SubGroupId, true));
            }
            catch { return Json(0); }
        }

        public JsonResult GetReciveFrom(int ProviderId)
        {
            try
            {
                var data = _ProviderReciveFromRepository
                            .FindBy(x => x.Cat_ProviderId_FK == ProviderId && x.Active)
                            .ToList() // ← trae los datos primero
                            .Select(x => new SelectListItem
                            {
                                Value = x.Id.ToString(),
                                Text = string.Format("{0} {1} {2}, {3} {4}, {5}",
                                    x.Street,
                                    x.OutdoorNumber,
                                    x.Colony,
                                    x.City?.Name,
                                    x.City?.State?.Abbreviated,
                                    x.PostalCode)
                            })
                            .ToList();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new List<SelectListItem>(), JsonRequestBehavior.AllowGet);
            }
        }

        #region PurchaseDirect

        [HttpPost]
        public ActionResult GetDepartament(int LocationdId)
        {
            try
            {

                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    return Json(_IComboBox.GetDepartmentByLocation(LocationdId, true, CurrentUserId));
                else
                    return Json(_IComboBox.GetDepartmentByLocationForUser(CurrentCompanyId, LocationdId, CurrentUserId, true));
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetProviders(int Group)
        {
            try
            {
                var _Group = _GroupRepository.GetSingle(a => a.Id == Group);
                if (_Group == null)
                    return Json(0);

                var Providers = _ProviderRepository.FindBy(a => a.ProviderGroup.Any(b => b.Cat_GroupId_FK == _Group.Id) && a.Active);

                ICollection<SelectListItem> Result = new List<SelectListItem>();
                foreach (var item in Providers)
                {
                    Result.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString()
                    });
                }

                return Json(Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetDeafultDataProvider(int ProviderId)
        {
            try
            {
                var data = _ProviderRepository.FindBy(a => a.Id == ProviderId).FirstOrDefault();

                if (data == null)
                    return Json(0);

                
                var firstReciveFrom = data.ProviderReciveFrom?.FirstOrDefault(r => r.Active);
                int? providerReciveFromId = firstReciveFrom?.Id;

                return Json(new
                {
                    PaymentTermId = data.Cat_PaymentTermId_FK,
                    CurrencyId = data.Cat_CurrencyId_FK,
                    data.Foreign,
                    data.ReciveFrom,
                    ProviderReciveFromId = providerReciveFromId 
                });
            }
            catch
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult GetProviderForeing(int ProviderId)
        {
            try
            {
                var data = _ProviderRepository.FindBy(a => a.Id == ProviderId).FirstOrDefault();

                if (data == null)
                    return Json(0);

                return Json(data.Foreign);

            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetArticlesByGroupTypePurchase(int Group, bool Service, int? ProviderId, bool Manifiesto=false)//Service=false, true=products
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();
                ICollection<int> TypeProducts = new List<int>();

                var _Group = _GroupRepository.GetSingle(a => a.Id == Group);
                if (_Group == null)
                    return Json(0);

                if (Service)
                {
                    TypeProducts.Add(1);//Materia Prima
                    TypeProducts.Add(3);//Miceleanos
                    TypeProducts.Add(5);//Inderectos
                }
                else
                    TypeProducts.Add(4);//Servicio

                var Article = _ArticleRepository
                    .FindBy(a =>
                        a.SubGroup.Cat_GroupId_FK == _Group.Id
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.ArticleTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                        && a.Active// && (Manifiesto==false || a.Cat_ThirdGroupId_FK==null)
                    ).AsNoTracking();

                if (ProviderId != null)
                {
                    var ProviderData = _ProviderRepository.GetSingle(a => a.Id == ProviderId && a.RelationToSpecificItems && a.Active);
                    if (ProviderData != null && ProviderData.ProviderItems != null && ProviderData.ProviderItems.Count()>0)
                    {
                        List<int> ItemsId = ProviderData.ProviderItems.Select(a => a.Cat_ItemId_FK).ToList();

                        var items = Article.Where(a => ItemsId.Contains(a.Id)).ToList();
                        if (ProviderData.Company.CompanySystemAlteration.Branch)
                        {
                             
                            foreach (var item in items)
                            {
                                Result.Add(new SelectListItem()
                                {
                                    Text = item.GetFullName_POS
                                    ,
                                    Value = item.Id.ToString()
                                });
                            }
                        }
                        else
                        {
                            foreach (var item in items)
                            {
                                Result.Add(new SelectListItem()
                                {
                                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                                    ,
                                    Value = item.Id.ToString()
                                });
                            }
                        }
                        return Json(Result);
                    }
                }

                if (_CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch)
                {

                    foreach (var item in Article)
                    {
                        Result.Add(new SelectListItem()
                        {
                            Text = item.GetFullName_POS
                            ,
                            Value = item.Id.ToString()

                        });
                    }
                }
                else
                {

                    foreach (var item in Article)
                    {
                        Result.Add(new SelectListItem()
                        {
                            Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                            ,
                            Value = item.Id.ToString()

                        });
                    }
                }


                var json = Json(Result);
                json.MaxJsonLength = 1073741824;
                return json;
                //return Json(Result);
            }
            catch { return Json(0); }
        }


        public ActionResult GetArticlesByGroupListTypePurchase(List<int> Group, bool Service, int? ProviderId)
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();
                ICollection<int> TypeProducts = new List<int>();

                // Fetching groups based on the list of group IDs
                var groups = _GroupRepository.FindBy(g => Group.Contains(g.Id)).ToList();
                if (groups == null || !groups.Any())
                    return Json(0);

                // Determine the type of products based on the Service parameter
                if (Service)
                {
                    TypeProducts.Add(1); // Materia Prima
                    TypeProducts.Add(3); // Miscelaneous
                    TypeProducts.Add(5); // Indirectos
                }
                else
                {
                    TypeProducts.Add(4); // Servicio
                }

                // Fetch articles based on the specified groups, current company, and product types
                var articles = _ArticleRepository.FindBy(a =>
                    Group.Contains(a.SubGroup.Cat_GroupId_FK)
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.ArticleTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                    && a.Active
                ).ToList();

                // If a ProviderId is provided, filter articles accordingly
                if (ProviderId != null)
                {
                    var providerData = _ProviderRepository.GetSingle(a => a.Id == ProviderId && a.RelationToSpecificItems && a.Active);
                    if (providerData != null && providerData.ProviderItems != null && providerData.ProviderItems.Any())
                    {
                        var itemsId = providerData.ProviderItems.Select(a => a.Cat_ItemId_FK).ToList();
                        articles = articles.Where(a => itemsId.Contains(a.Id)).ToList();
                    }
                }

                // Populate the result with the filtered articles
                foreach (var item in articles)
                {
                    Result.Add(new SelectListItem
                    {
                        Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code),
                        Value = item.Id.ToString()
                    });
                }

                var json = Json(Result);
                json.MaxJsonLength = 1073741824;
                return json;
            }
            catch
            {
                return Json(0);
            }
        }


        public ActionResult GetWarehouseByTypePurchase(bool Service)
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();
                ICollection<int> TypeProducts = new List<int>();

                if (Service)
                {
                    TypeProducts.Add(1);//Materia Prima
                    TypeProducts.Add(3);//Miceleanos
                    TypeProducts.Add(5);//Inderectos
                }
                else
                    TypeProducts.Add(4);//Servicio

                var Warehouses = _WarehouseRepository
                    .FindBy(a =>
                        a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.WarehouseTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                        && a.Active
                    );
                //int? WarehouseDefault = _UserRepository.GetSingle(a => a.Id == CurrentUserId).WHS_WarehouseId_FK.Value;

                var user = _UserRepository.GetSingle(a => a.Id == CurrentUserId);

 
                int? WarehouseDefault = user?.WHS_WarehouseId_FK;

                foreach (var item in Warehouses)
                {
                    Result.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString()
                        ,
                        Selected = item.Id == WarehouseDefault ? true : false
                    });
                }

                return Json(Result);
            }
            catch { return Json(0); }
        }

        public ActionResult GetInfoArticle(int ArticleId, int CurrencyId)
        {
            try
            {
                decimal Currency = _CurrencyRepository.GetSingle(a => a.Id == CurrencyId).ExchangeRate;

                var Article = _ArticleRepository.GetSingle(a => a.Id == ArticleId, a => a.UnitOfMeasure);
                if (Article == null || Currency == 0)
                    return Json(0);

                decimal? LastPurchaseCost = Article.RequisitionItem.Select(a => a.UnitCost).FirstOrDefault();

               var CaseAvg= _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                                             .Average(a => a.BoxAverangeWeight);

                if (CaseAvg == 0 || CaseAvg == null)
                    CaseAvg = Article.ArtForBox??1;


                return Json(new
                {
                      Article.Code
                    , Article.Name
                    , Article.GetFullName_POSAnalisis
                    , UnitOfMeasure = string.Format("{0} | {1}", Article.UnitOfMeasure.Code, Article.UnitOfMeasure.Name)
                    , AverageCost = (Article.AverageCost / Currency)
                    , ActualAverageCost = (Article.AverageCost / Currency)
                    , LastPurchaseCost = LastPurchaseCost == null ? 0 : (LastPurchaseCost.Value / Currency)
                    , Brand = Article.Cat_BrandId_FK
                    , Article.Inventory
                    , ConversionsUnitMeasurement = _IComboBox.GetConversionsUnitMeasurement(Article.Id, Article.Cat_UnitOfMeasureId_FK, true)
                    ,CaseAverageWeight=CaseAvg
                });
            }
            catch { return Json(0); }
        }

        public ActionResult GetBuyerByBrand(int BrandId)
        {
            try
            {
                var dataBrand = _BrandRepository.GetSingle(a => a.Id == BrandId);

                if (dataBrand == null)
                    return Json(-1);

                return Json((dataBrand.BuyerId_FK == null ? -1 : dataBrand.BuyerId_FK.Value));
                //return Json((dataBrand.Buyers != null  ? dataBrand.Buyers.Code:""));
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult GetSalesForCustomer(int CustomerId, bool Project)
        {
            try
            {
                return Json(CbmSAlesForCustomer(CustomerId, Project));

            }
            catch
            {

                return Json(0);
            }
        }

        public ActionResult ValidateSale(int SaleFolio)
        {
            try
            {
                var _Sale = _SaleRepository.GetSingle(a => a.Folio == SaleFolio && a.SA_StatusId_FK != 1 && a.SA_StatusId_FK != 3, a => a.Customer);
                if (_Sale == null)
                    return Json(2);

                if (_Sale.Cat_CompanyId_FK != CurrentCompanyId)
                    return Json(0);

                string Customer = string.Format("{0} | {1}", _Sale.Customer.Code, _Sale.Customer.Name);

                return Json(new { _Sale.Id, Customer });
            }
            catch { return Json(0); }
        }

        public ActionResult Get_ConversionUnitOfMeasure(int UnitMeasureId)
        {
            try
            {
                return Json(_IComboBox.GetConversionsUnitMeasurement(UnitMeasureId, true));
            }
            catch
            {

                return Json(0);
            }
        }

        public ActionResult GetArticleCost(int ArticleId, int ConversionUM_Id, int Currency)
        {
            try
            {
                var data = _ArticleRepository.GetSingle(a => a.Id == ArticleId);
                var dataUM = _UnitOfMeasureConversionReporsitory.GetSingle(a => a.Id == ConversionUM_Id);
                var DataCurrency = _CurrencyRepository.GetExchangeRateOfCurrency(Currency);

                if (data == null || dataUM == null || DataCurrency <= 0)
                    return Json(0);

                decimal AverageCost = 0;
                if (data.AverageCost > 0)
                    AverageCost = data.AverageCost / dataUM.Equivalent;

                AverageCost /= DataCurrency;


                decimal LastPurchaseCost = 0;
                var DataLastPO = data.RequisitionItem.OrderBy(a => a.Created_Date).FirstOrDefault();// Select(a => a.UnitCost).FirstOrDefault();

                if (DataLastPO != null)
                {
                    if (DataLastPO.UnitOfMeasureConversion != null)
                    {
                        decimal UM_Equivalente = _UnitOfMeasureConversionReporsitory.GetEquivalentUMConversions(DataLastPO.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, DataLastPO.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                        LastPurchaseCost = DataLastPO.UnitCost.Value / UM_Equivalente;
                    }
                    else
                        LastPurchaseCost = DataLastPO.UnitCost.Value;

                }

                LastPurchaseCost /= dataUM.Equivalent;
                LastPurchaseCost /= DataCurrency;


                return Json(new
                {
                    AverageCost = decimal.Round(AverageCost, 4),
                    ActualAverageCost = decimal.Round(AverageCost, 4),
                    LastPurchaseCost = decimal.Round(LastPurchaseCost, 4)
                });

            }
            catch
            {

                return Json(0);
            }

        }

        public ActionResult GetFolioExternalPO(bool Service)
        {
            try
            {
                if (Service)
                {
                    return Json(_IComboBox.Get_PO_external(CurrentCompanyId, true, true, 6));
                }
                else
                    return Json(_IComboBox.Get_PO_external(CurrentCompanyId, true, false));
            }
            catch
            {

                return Json(0);
            }
        }
        public ActionResult GetCodeCurrency(int CurrencyId)
        {
            try
            {
                var DataCurrency = _CurrencyRepository.GetSingle(a => a.Id == CurrencyId);

                if (DataCurrency == null)
                    return Json(0);

                return Json(DataCurrency.Code);
            }
            catch 
            {

                return Json(0);
            }

        }

        public ActionResult GetItemIcludeTaxes(int ItemId)
        {
            try
            {
                var data = _ArticleRepository.GetSingle(a => a.Id == ItemId);

                if (data == null)
                    return Json(0);

                return Json(new { IncludeTaxes = (data.Sys_TypeTaxeId_FK == 2) });
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        
        public ActionResult GetTaxesById(List<int> TaxId)
        {

            if(TaxId==null || !TaxId.Any())
                return Json(0);

            var TaxValues = _ValuesTaxesRepository.FindBy(a => TaxId.Contains(a.Id))
                 .AsNoTracking()
                 .ToList()
                 .Select(a => new
                 {
                     a.Id,
                     a.Value,
                     a.Percentage,
                     Name = string.Format("{0} | {1} | {2}{3}", a.TaxClass.Name, a.Taxes.Name, decimal.Round(a.Value,2), a.Percentage ? "%" : "")
                 });
                 

            return Json(TaxValues);
                
        }
        #endregion

        public ActionResult SendbyEmail_ProofOfPurchaseDoc_PDF(int Po_parent_Id, string child_po_Ids, int Quantity) 
        {
            try
            {
                ViewModels.Purchases.Reports.PurchaseOrderVM vm = new ViewModels.Purchases.Reports.PurchaseOrderVM();
                if (Quantity == 0)
                    Quantity = 1;

                ViewBag.Quantity = Quantity;
                var DataPurchaseOrder = _PurchaseOrderRepository.FindBy(a => a.Id == Po_parent_Id).FirstOrDefault();


                if (DataPurchaseOrder == null)
                    return Json(0);

                    vm = new ViewModels.Purchases.Reports.PurchaseOrderVM(DataPurchaseOrder)
                    {
                        Observations = vm.Observations,
                        Numbertxt = DataPurchaseOrder.Provider.Foreign ?
                        NumberToText_ES.Convert(DataPurchaseOrder.Total * Quantity, true, "", DataPurchaseOrder.Quotation.Currency.Code) :
                        NumberToText_IN.Convert(DataPurchaseOrder.Total * Quantity, true, "", DataPurchaseOrder.Quotation.Currency.Code)
                         
                    };
                    var builder = new PDFResult(this, "ProofOfPurchaseDoc_PDF", vm);

                    List<Attachment> List_Attachment = new List<Attachment>();
                   
                    
                    NotificationTemplate NT = GetTemplate("ExternalAuthorizedPO");

                  
                    List_Attachment.Add(new Attachment(builder.GetPdfStream(), vm.Folio + ".pdf", System.Net.Mime.MediaTypeNames.Application.Pdf));

                    string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                    string FilePath = Path.Combine(DefaultPathFiles, DataPurchaseOrder.Cat_CompanyId_FK.ToString(), "MailLegends", NT.Id.ToString());

                    if (DataPurchaseOrder.Provider.Foreign)
                    {
                        if (NT.EnglishLegend != null && NT.EnglishLegend != "")
                            FilePath = Path.Combine(FilePath, NT.EnglishLegend);
                    }
                    else
                    {
                        if (NT.SpanishLegend != null && NT.SpanishLegend != "")
                            FilePath = Path.Combine(FilePath, NT.SpanishLegend);
                    }

                    string FullFilePath = System.Web.HttpContext.Current.Server.MapPath(FilePath);
                    if (System.IO.File.Exists(FullFilePath))
                        List_Attachment.Add(new Attachment(FullFilePath, System.Net.Mime.MediaTypeNames.Application.Pdf));

                  bool WasTheMailSent= _NotificationServices.ExternalAuthorizedPO(DataPurchaseOrder.Id, List_Attachment);

                return Json(WasTheMailSent);
            }
            catch (Exception e)
            {
                return Json(false);
            }
        
        }

        public ActionResult GetValueTaxes(int? Id)
        {
            ValueTaxes VT = new ValueTaxes();
            try
            {
                VT = _ValuesTaxesRepository.GetSingle(s=> s.Id==Id.Value);
                if(VT!=null)
                return Json(VT.Value);
            }
            catch { }
            return Json(_ParameterRepository.GetParameter("Admin", "IVA"));
        }


        public ActionResult LogSee(int Id)
        {
            try
            {
                var data = _PurchaseOrderRepository.GetSingle(a => a.Id == Id,
                    i => i.PurchaseOrderHistorical.Select(s => s.User) );
                 
                List<PurchaseOrderAuthorizationVM> Authorization = new List<PurchaseOrderAuthorizationVM>();
                foreach (var a in data.PurchaseOrderHistorical)
                {
                    Authorization.Add(new PurchaseOrderAuthorizationVM(a));
                }

                return Json(Authorization);
            }
            catch
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetPOs(string search, bool? allStatus= null)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _PurchaseOrderRepository.FindBy(a => 
                     (a.Folio + "").Contains(search)&&
                     (allStatus!=null || a.Sys_PurchaseStatusId_FK == 24 ) &&
                     a.Cat_CompanyId_FK==CurrentCompanyId 
                    ).AsNoTracking()
                    .Take(50)
                    .ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixPurchaseOrder, s.Folio)
                            ,
                        Value = s.Id.ToString()
                    }).ToList();

                result = Data;
            }
            catch 
            {

            }
            return Json(result);
        }

        [OutputCache(Duration = 60)]
        public ActionResult GetPosToLink()
        {
            DateTime DateStart = DateTime.Now.AddMonths(-3);
            DateTime dateEnd = DateTime.Now.AddDays(1);
           var CompanyData= _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            string PrefixPurchaseOrder= CompanyData.CompanyStartFolio.PrefixPurchaseOrder;

            var Pos_Data = _PurchaseOrderRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                              a.Created_Date < dateEnd &&
                                                              a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                              a.ArticleService == true && //solo productos
                                                              a.Sys_PurchaseStatusId_FK == 24)
                .AsNoTracking()
                .ToList().Select(a => new SelectListItem { Value= a.Id.ToString(), Text= string.Format("{0}{1}", PrefixPurchaseOrder, a.Folio) });
            return Json(Pos_Data);
        }
        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "20" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "1", Value = "21" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "2", Value = "22" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "3", Value = "23" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "24" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "25" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "26" };

            }
        }

        private IEnumerable<SelectListItem> CbmArticlesByGroup(int GroupId, bool Service)
        {
            ICollection<int> TypeProducts = new List<int>();

            if (!Service)
            {
                TypeProducts.Add(1);//Materia Prima
                TypeProducts.Add(3);//Miceleanos
                TypeProducts.Add(5);//Inderectos
            }
            else
                TypeProducts.Add(4);//Servicio

            var Article = _ArticleRepository
                .FindBy(a =>
                    a.SubGroup.Cat_GroupId_FK == GroupId
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.ArticleTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                    && a.Active
                );

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> GetBuyer(string OC)
        {
            var data = _PurchaseOrderRepository.GetAll().OrderBy(a => a.Created_User);

            foreach (var item in data.GroupBy(a => new { a.User.Id, a.User.Name }))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Key.Name)
                    ,
                    Value = item.Key.Id.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> CbmSAlesForCustomer(int CustomerId, bool Project)
        {

            string ParameterMonth = _ParameterRepository.GetParameter("Sales", "MaximumMonthsToBringSales");

            int MaximonMonts = ParameterMonth == "" || ParameterMonth == null ? 2 : int.Parse(ParameterMonth);
            DateTime DateStart = DateTime.Now.AddMonths(-MaximonMonts);

            List<int> TypeSales = new List<int>();

            if (Project)
            {
                TypeSales.Add((int)EnumTypeSales.Proyecto);
            }
            else
            {
                TypeSales.Add((int)EnumTypeSales.PedidoArticulo);
                TypeSales.Add((int)EnumTypeSales.NotaSalida);
                TypeSales.Add((int)EnumTypeSales.ManifiestoSalida);
            }


            var Sales = _SaleRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                    a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                                                    a.Cat_CustomerId_FK == CustomerId &&
                                                    (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4) &&
                                                    TypeSales.Contains(a.Sys_TypeSaleId_FK)&&
                                                    a.Cat_CompanyId_FK==CurrentCompanyId
                                                     //a.Sys_TypeSaleId_FK == (Project ? 2 : 1)
                                                    );



            foreach (var item in Sales)
                yield return new SelectListItem { Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio), Value = item.Id.ToString() };



        }

        private string GetStatus(int StatusId)
        {
            string StatusName = "";

            if (StatusId == 20)
                StatusName = Resource.Created;
            else if (StatusId == 21)
                StatusName = Resource.InAuthorization + " 1";
            else if (StatusId == 22)
                StatusName = Resource.InAuthorization + " 2";
            else if (StatusId == 23)
                StatusName = Resource.InAuthorization + " 3";
            else if (StatusId == 24)
                StatusName = Resource.Authorized;
            else if (StatusId == 25)
                StatusName = Resource.Rejected;
            else if (StatusId == 26)
                StatusName = Resource.Cancelled;

            return StatusName;
        }

        private NotificationTemplate GetTemplate(string TemplaName)
        {
            try
            {
                return _NotificationTemplateRepository.GetSingle(a => a.TemplateName == TemplaName);
            }
            catch { return null; }
        }

        private IEnumerable<SelectListItem> GetPos(List<PurchaseOrderArticleVM> dataPO)
        {

            if (dataPO != null)
            {
                foreach (var item in dataPO.GroupBy(a => new { a.POId, a.Folio }))
                    yield return new SelectListItem { Text = item.Key.Folio, Value = item.Key.POId.ToString() };
            }



        }


        private IEnumerable<SelectListItem> GetPos2(List<PurchaseOrderReceptionArticleVM> dataPO)
        {

            if (dataPO != null)
            {
                foreach (var item in dataPO.GroupBy(a => new { a.POId, a.Folio }))
                    yield return new SelectListItem { Text = item.Key.Folio, Value = item.Key.POId.ToString() };
            }



        }

        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_IComboBox.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_IComboBox.GetCity(state, true));
        }

       private IEnumerable<SelectListItem> GetBuyers(ICollection<Buyers> buyers, int? BuyerId)
        {
            foreach (var item in buyers.Where(a => a.Active))
                yield return new SelectListItem { Text = string.Format("{0}|{1}", item.Code, item.Name), Value = item.Id.ToString(), Selected = (BuyerId == item.Id) };
        }


        private void GetViewbags()
        {
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            ViewBag.DecimalPrecision = CompanySystemAlteration.DecimalPrecision;
            ViewBag.DateConfig = false;

            if (User.IsInRole("DateConfig"))
                ViewBag.DateConfig = true;

            ViewBag.DateEdit = false;

            if (User.IsInRole("DateEdit"))
                ViewBag.DateEdit = true;

            ViewBag.Taxes = _IComboBox.GetValueTaxes(Model.System.enums.TaxesConfig.eClassTaxes.Retencion, null, true);
            ViewBag.ManageCases = CompanySystemAlteration.RequiredBoxesAtRecepcion;

        }

        #endregion

        #region NetSuit 
        [HttpPost]
        public ActionResult SyncDataNetSuit()
        {
            try
            {
                NetsuitSync NS = new NetsuitSync();
                NS.SyncDataOP(CurrentCompanyId, CurrentUserId);
                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }
        #endregion
    }
}