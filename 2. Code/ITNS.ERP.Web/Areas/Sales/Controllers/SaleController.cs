using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.NetSuite;
using ITNS.ERP.Web.ViewModels.Sales;
using ITNSPDF;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic; 
using System.Data;
using System.Data.Entity; 
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Model.System.enums.Sales.Sale;
using ITNS.ERP.Web.ViewModels.Logistic;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class SaleController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Sale_ProjectConcept> _Sale_ProjectConceptRepository;
        private readonly IEntityBaseRepository<Sale_ProjectConceptItem> _Sale_ProjectConceptItemRepository;
        private readonly IEntityBaseRepository<SaleFiles> _SaleFilesRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<ArticlePrice> _ArticlePriceRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<CustomerBillTo> _CustomerBillTo;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipTo;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Company> _Company;
        private readonly IEntityBaseRepository<User> _User;
        private readonly IEntityBaseRepository<Incoterm> _Incoterm;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        private readonly IEntityBaseRepository<PaymentTerms> _PaymentTermsRepository;
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _TemplateRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Sale_InvoiceTo> _Sale_InvoiceToRepository; 

        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Model.Class> _ClassRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGruopRepository;
        private readonly IEntityBaseRepository<CustomerDiscount> _CustomerDiscountRepository;
        private readonly IEntityBaseRepository<CustomerDiscountItems> _CustomerDiscountItemsRepository;
        private readonly IDataToSync _IDataToSync;
        #endregion

        #region Constructor
        public SaleController(
            IEntityBaseRepository<Sale> SaleRepository
            ,IEntityBaseRepository<SaleItem> SaleItemRepository
            ,IEntityBaseRepository<Sale_ProjectConcept> Sale_ProjectConceptRepository
            ,IEntityBaseRepository<Sale_ProjectConceptItem> Sale_ProjectConceptItemRepository
            ,IEntityBaseRepository<SaleFiles> SaleFilesRepository
            ,IEntityBaseRepository<Article> ArticleRepository
            ,IEntityBaseRepository<ArticlePrice> ArticlePriceRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<Customer> CustomerRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            ,IComboBox IComboBox
            ,IEntityBaseRepository<CustomerBillTo> CustomerBillTo
            ,IEntityBaseRepository<CustomerShipTo> CustomerShipTo
            ,INotificationServices NotificationServices
            ,IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            ,IEntityBaseRepository<Incoterm> Incoterm
            ,IEntityBaseRepository<Company> Company
            ,IEntityBaseRepository<User> User
            ,IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            ,IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            ,IEntityBaseRepository<PaymentTerms> PaymentTermsRepository
            ,IEntityBaseRepository<Roles> RolesRepository
            ,IEntityBaseRepository<NotificationTemplate> TemplateRepository
            ,IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            ,IEntityBaseRepository<Sale_InvoiceTo> Sale_InvoiceToRepository
            ,IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository 
            ,IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<Model.Type> TypeRepository
            ,IEntityBaseRepository<Model.Class> ClassRepository
            ,IEntityBaseRepository<SubGroup> SubGruopRepository
            ,IEntityBaseRepository<CustomerDiscount> CustomerDiscountRepository
            ,IEntityBaseRepository<CustomerDiscountItems> CustomerDiscountItemsRepository
            ,IDataToSync iDataToSync
            ,IUnitOfWork _unitOfWork) 
            : base(_unitOfWork)
        {
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _Sale_ProjectConceptRepository = Sale_ProjectConceptRepository;
            _Sale_ProjectConceptItemRepository = Sale_ProjectConceptItemRepository;
            _ArticleRepository = ArticleRepository;
            _CurrencyRepository = CurrencyRepository;
            _CustomerRepository = CustomerRepository;
            _IComboBox = IComboBox;
            _ParameterRepository = ParameterRepository;
            _CustomerBillTo = CustomerBillTo;
            _CustomerShipTo = CustomerShipTo;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _NotificationServices = NotificationServices;
            _Incoterm = Incoterm;
            _Company = Company;
            _User = User;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            
            _ArticlePriceRepository = ArticlePriceRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _PlanningHeadRepository = PlanningHeadRepository;
            _PaymentTermsRepository = PaymentTermsRepository;
            _RolesRepository = RolesRepository;
            _TemplateRepository = TemplateRepository;
            _SaleFilesRepository = SaleFilesRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _Sale_InvoiceToRepository = Sale_InvoiceToRepository;
            _IDataToSync = iDataToSync;
                
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository; 
            _WarehouseRepository = WarehouseRepository;
            _CompanyRepository = CompanyRepository; 
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _SubGruopRepository = SubGruopRepository;
            _CustomerDiscountRepository = CustomerDiscountRepository;
            _CustomerDiscountItemsRepository = CustomerDiscountItemsRepository;
        }
        #endregion

        #region Actions        
        public ActionResult GetFile(DateTime DateStart, DateTime DateEnd, int? cmbApplicant, int? cmbCustomer, int? cmbStatus, int? cmbCurrency, int? cmbTypeSale, int? cmbSeller, int? WarehouseId)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Status,typeof(string));
                dt.Columns.Add(Resource.Folio, typeof(string));
                dt.Columns.Add(Resource.Warehouse, typeof(string));
                dt.Columns.Add(Resource.TypeSale, typeof(string));
                dt.Columns.Add(Resource.Company, typeof(string));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add(Resource.Applicant, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Name, Resource.Customer), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.PO, Resource.Customer), typeof(string));
                dt.Columns.Add(Resource.ShipTo, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.CreditDays, Resource.Agreed), typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Catalog, Resource.CreditDays), typeof(int));
                dt.Columns.Add(string.Format("{0} {1}",Resource.Date,Resource.DOrder), typeof(DateTime));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DCommitment), typeof(DateTime));
                dt.Columns.Add(Resource.Authorized1, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Date,Resource.DAuthorization),typeof(DateTime));
                dt.Columns.Add(Resource.Currency ,typeof(string));
                dt.Columns.Add(Resource.Total, typeof(decimal));
                dt.Columns.Add(Resource.Total + " MXN", typeof(decimal));
                dt.Columns.Add(Resource.Total + " USD", typeof(decimal));
                dt.Columns.Add(Resource.InternalObservation, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Reference, Resource.PO), typeof(string));
                dt.Columns.Add(Resource.Invoice, typeof(string));

                for(int i=0; i<dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                List<int> Status = new List<int>();
                if(cmbStatus!=null)
                Status.Add(cmbStatus.Value);

                if ((User.IsInRole("Ventas") || User.IsInRole("Vendedor")) && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var Sales = _SaleRepository.GetCustomerRequestForUser(DateStart, DateEnd, cmbApplicant, cmbCustomer, Status, CurrentUserId, cmbCurrency, cmbTypeSale, CurrentCompanyId, cmbSeller, WarehouseId,null,null);

                foreach (var item in Sales)
                {
                    var sale = new SaleVM(
                        item,
                        _CurrencyRepository.GetExchangeRateOfCurrency(), ""
                        );
                               
                    dt.Rows.Add(
                        StatusText(sale.StatusId, sale.TypeSaleId),
                        sale.FolioNomenclatura,
                        sale.WarehouseName,
                        sale.TypeSale,
                        sale.Company,
                        sale.Seller,
                        sale.User,
                        sale.Customer,
                        sale.PurchaseOrder,
                        sale.ShipTo,
                        sale.DaysPayment,
                        sale.DaysCredit,
                        sale.DateOrder,
                        sale.CommitmentDate,
                        sale.UserAuthorized,
                        sale.DateAuthorization,
                        sale.Currency,
                        Math.Round(sale.Total == null ? 0 : sale.Total.Value, 2),
                        Math.Round(sale.TotalPesos == null ? 0 : sale.TotalPesos.Value, 2),
                        Math.Round(sale.TotalDolar == null ? 0 : sale.TotalDolar.Value, 2),
                        sale.Observations,
                        sale.PursherOrderFolio,
                        sale.InvoicedFolio != null ? string.Join(", ", sale.InvoicedFolio) : "");
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.Sales, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
              
                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch(Exception e) { return Content("No file name provided"); }
        }

        public ActionResult Index()
        {
            var CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ICollection<SaleVM> Result = new List<SaleVM>();
            try
            {
                //SyncData();
                ViewBag.Status = CmbStatus;
                ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
                ViewBag.TypeSale = CmbTypeSale;

                //ViewBag.Sellers = GetUserByRole(); 
                ViewBag.Sellers = _IComboBox.GetUserByRole(CurrentCompanyId);
                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);

                ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
                ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
                ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

                
                ViewBag.SaleProject = CompanySystemAlteration.SaleProject;
                ViewBag.InternalOrder = CompanySystemAlteration.InternalOrder;
                ViewBag.ExitNote = CompanySystemAlteration.ExitNote;
                ViewBag.UnifiedPickingList = CompanySystemAlteration.UnifiedPickingList;
                ViewBag.WorkWithSellerCenter = CompanySystemAlteration.SellerCenter;
                ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));

                

                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);
                if (InEnglish)
                {
                    currency = _CurrencyRepository.GetSingle(a => a.Id == 1);
                }

                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;

                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                bool Admin = false, UserSales = false, Producction = false, LimitAut = false, PickingList = false, EditSales = false;

                if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin") || User.IsInRole("Admin_Ventas"))
                    Admin = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("Vendedor") || User.IsInRole("Admin_Ventas"))
                    UserSales = true;


                if (User.IsInRole("Produccion_Admin") || User.IsInRole("Produccion_Planeacion") || User.IsInRole("Admin") || User.IsInRole("Admin_Ventas") || User.IsInRole("Vendedor"))
                    Producction = true;

                if (User.IsInRole("Limite_Autorizacion") || User.IsInRole("Admin"))
                    LimitAut = true;

                if (User.IsInRole("Edit_Ventas"))
                    EditSales = true;

                ViewBag.UserAutorization = Admin;
                ViewBag.UserSales = UserSales;
                ViewBag.Producction = Producction;
                ViewBag.LimitAut = LimitAut;
                ViewBag.EditSales = EditSales;


                int? SellerId = null;

                if (User.IsInRole("Vendedor") && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    SellerId = CurrentUserId;

                List<int> Status = new List<int>
                {
                    1
                    ,8
                    ,2
                };

                var Config = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, I => I.CompanySystemAlteration);
                ViewBag.DateM = 1;

                if (Config.CompanySystemAlteration.IndexSA_M != null && Config.CompanySystemAlteration.IndexSA_M != 0)
                {
                    ViewBag.DateM = Config.CompanySystemAlteration.IndexSA_M.Value;
                    DateStart = DateTime.Now.AddMonths(-Config.CompanySystemAlteration.IndexSA_M.Value);
                    if (Config.CompanySystemAlteration.IndexSA_StatusId != null && Config.CompanySystemAlteration.IndexSA_StatusId != "")
                        Status = JsonConvert.DeserializeObject<List<int>>(Config.CompanySystemAlteration.IndexSA_StatusId);
                }

                var Sales = _SaleRepository.GetCustomerRequestForUser(DateStart, DateEnd, null, null, Status, CurrentUserId, null, null, CurrentCompanyId, SellerId, null,null,null).ToList();

                if (Sales.Count() == 0)
                {
                      DateStart = DateTime.Now.AddDays(-1);
                      DateEnd = DateTime.Now;
                        Status = new List<int>{2};
                    Sales = _SaleRepository.GetCustomerRequestForUser(DateStart, DateEnd, null, null, Status, CurrentUserId, null, null, CurrentCompanyId, SellerId, null, null,null).ToList();


                }

                var ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency();
                foreach (var item in Sales.AsParallel())
                    Result.Add(new SaleVM(item, ExchangeRate, ""));
               
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Sale;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch 
            { }
            //ViewBag.CustomerSuspended = User.IsInRole("Cliente_Suspendido");
            

            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.InEnglish = InEnglish;


            return View(Result);
        }
        
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, 
            int? cmbApplicant, int? cmbCustomer, 
            List<int> cmbStatus, int? cmbCurrency, 
            int? cmbTypeSale, int? cmbSeller, 
            int? WarehouseId, int? PurchaseOrder,
            int? Received , int? SaleFolioId
            )
        {
            ICollection<SaleVM> Result = new List<SaleVM>();
            var CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.DateM = 1;
            try
            {
                
                
                var currency = _CurrencyRepository.GetSingle(a => a.Id == 2);
                if (InEnglish)
                    currency = _CurrencyRepository.GetSingle(a => a.Id == 1);
                
                ViewBag.Name = currency.Name;
                ViewBag.ExchangeRate = currency.ExchangeRate;

                if (currency.Modified_Date != null)
                    ViewBag.DateUpdate = currency.Modified_Date;
                else
                    ViewBag.DateUpdate = currency.Created_Date;

                ViewBag.Status = CmbStatus;

                ViewBag.PICK_automatico = CompanySystemAlteration.AutoPick;
                ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
                ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
                ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.Cunrrencys = _IComboBox.GetCurrency(true);
                ViewBag.Sellers = _IComboBox.GetUserByRole(CurrentCompanyId);
                ViewBag.TypeSale = CmbTypeSale;
                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);

                ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));

                ViewBag.SaleProject = CompanySystemAlteration.SaleProject;
                ViewBag.InternalOrder = CompanySystemAlteration.InternalOrder;
                ViewBag.ExitNote = CompanySystemAlteration.ExitNote;
                ViewBag.UnifiedPickingList = CompanySystemAlteration.UnifiedPickingList;
                ViewBag.WorkWithSellerCenter = CompanySystemAlteration.SellerCenter;

                bool Admin = false, UserSales = false, Producction = false, LimitAut = false, EditSales = false;

                if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin") || User.IsInRole("Admin_Ventas"))
                    Admin = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("Vendedor") || User.IsInRole("Admin_Ventas"))
                    UserSales = true;

                if (User.IsInRole("Produccion_Admin") || User.IsInRole("Produccion_Planeacion") || User.IsInRole("Admin") || User.IsInRole("Admin_Ventas") || User.IsInRole("Vendedor"))
                    Producction = true;
                if (User.IsInRole("Limite_Autorizacion") || User.IsInRole("Admin"))
                    LimitAut = true;
                if (User.IsInRole("Edit_Ventas"))
                    EditSales = true;


                ViewBag.UserAutorization = Admin;
                ViewBag.UserSales = UserSales;
                ViewBag.Producction = Producction;
                ViewBag.LimitAut = LimitAut;
                ViewBag.EditSales = EditSales;
                if (CompanySystemAlteration.SellerOnlySeesTheirOperations && User.IsInRole("Vendedor"))
                {
                    
                        var userData = _User.FindBy(a => a.Id == CurrentUserId).FirstOrDefault();

                        if (cmbSeller != null)
                        {
                            if (!userData.UserInCharge_Parent.Any(a => a.UserChildId_Fk == cmbSeller.Value))
                                cmbSeller = CurrentUserId;

                        }
                        else
                            cmbSeller = CurrentUserId;
                    
                        
                }

                bool? OrderReference = null;
                if (PurchaseOrder == 1)
                    OrderReference = true;
                else if(PurchaseOrder == 0)
                    OrderReference = false;

                if (cmbStatus == null)
                    cmbStatus = new List<int>();

                var Sales = _SaleRepository.GetCustomerRequestForUser(DateStart, DateEnd, cmbApplicant, cmbCustomer, cmbStatus,
                    CurrentUserId, cmbCurrency, cmbTypeSale, CurrentCompanyId, cmbSeller, WarehouseId , OrderReference,SaleFolioId
                    ).ToList();
                var CurrencyExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency();
                foreach (var item in Sales)
                    Result.Add(new SaleVM(item, CurrencyExchangeRate, ""));
                

                if (Received == 1)
                    Result = Result.Where(w => w.ValInvoiced == false).ToList();
                if (Received == 2)
                    Result = Result.Where(w => w.ValInvoiced == true).ToList();
                 
            }
            catch(Exception e) { }
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
           // ViewBag.CustomerSuspended = User.IsInRole("Cliente_Suspendido");
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.InEnglish = InEnglish;
            return View(Result);
        }

        public ActionResult DashboardSales()
        {
            try
            {

                DateTime DateStart = DateTime.Now.AddDays(-(DateTime.Now.Day - 1));
                DateTime DateEnd = DateTime.Now;

            }
            catch
            {

                return RedirectToAction("Index");
            }
            return View();
        }

        #region Sale: Relation Customer-Article

        public ActionResult Create(int? poid)
        {
          
            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
           
            var vm = new SaleVM()
            {
                SaleReferenceId = poid,
                SaleReference = false,
                ZeroRate = CompanyData.CompanySystemAlteration.ZeroRate,
                WHS_WarehouseId = CurrentUserWarehouseId,
                CounterSale = CompanyData.CompanySystemAlteration.CounterSale,
                OrderReference = CompanyData.CompanySystemAlteration.OrderReferencePO
                                        ,
                TypeSaleId = EnumTypeSales.PedidoArticulo
                                        ,
                Mayoreo = CompanyData.CompanySystemAlteration.Mayoreo
                                        ,
                Manifiesto = CompanyData.CompanySystemAlteration.IsManifiesto
            };

            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";
            
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.SaleOrder;

            GetViewbags(CompanyData.CompanySystemAlteration);
            if (ViewBag.InEnglish == true)
                vm.OrderReference = false;
            


            return View("Sale",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SaleVM vm, HttpPostedFileBase fileToUpload)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            var BornOV = _Company.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.OV_Authorization;

            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                int DaysCredit = 0;
                if (vm.SaveSent == true && fileToUpload == null)
                    ModelState.AddModelError("PurchaseOrderFileName", Resource.Required);

                Customer DataCustomer = new Customer();

              
                    if (vm.IncotermId != null && vm.IncotermId != 0)
                    {
                        var dat = _Incoterm.FindBy(a => a.Id == vm.IncotermId).FirstOrDefault();
                        if (dat.ShipTo)
                        {
                            if (vm.CustomerShipToId == null || vm.CustomerShipToId == 0)
                                ModelState.AddModelError("CustomerShipToId", Resource.Required);
                        }
                        else
                        {
                            var ship = _CustomerShipTo.FindBy(a => a.Cat_CustomerId_FK == vm.CustomerId).FirstOrDefault().Id;
                            vm.CustomerShipToId = ship;
                        }
                    }
                    else
                        ModelState.AddModelError("CustomerShipToId", Resource.Required);

                    DataCustomer = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId);

                    if (DataCustomer != null && DataCustomer.Suspended)
                    {
                        if (!DataCustomer.SuspendedOVRequerid)
                        {
                            ModelState.AddModelError("CustomerId", string.Format("{0} {1}", Resource.Customer, Resource.Suspended));
                        }
                    }

                    if (vm.PaymentTermId != null)
                        DaysCredit = _PaymentTermsRepository.GetSingle(a => a.Id == vm.PaymentTermId.Value).Days;
                foreach(var item in vm.SaleItemVM)
                {
                    var UM_ConversionData = _UnitOfMeasureConversionRepository.FindBy(a => a.Id == item.UnitOfMeasureId)
                                                                    .AsNoTracking()
                                                                    .FirstOrDefault();
                    item.UnitOfMeasureId = UM_ConversionData.UM_Convert_UnitOfMeasureId_FK;
                }


                if (ModelState.IsValid)
                {
                    Sale NewSale = new Sale();

                    int Folio = _SaleRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    decimal ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency(vm.CurrencyId.Value);
                    bool Foreign = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId).Foreign;
                    var Customer = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId);

                    vm.CompanyId = CurrentCompanyId;
                    vm.Foreign = Foreign;
                    vm.IVA = Foreign == false ? decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")) : 0;

                    if (!DataCustomer.Company.CompanySystemAlteration.CounterSale)
                        vm.SellerId = DataCustomer.Admin_UserManagerId_FK;

                    NewSale.NewSale(vm, Folio, ExchangeRate, CurrentUserId, true, CurrentCompanyId);
                    NewSale.ProfitPercentage = 0;

                    if (Customer.Suspended && Customer.SuspendedOVRequerid)
                        NewSale.SA_StatusId_FK = 8;

                    _SaleRepository.Add(NewSale);

                    if (fileToUpload != null)
                    {
                        string DefaulFolder = Server.MapPath(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"));
                        string pathString = Path.Combine(DefaulFolder, CurrentCompanyId.ToString(), "SalesFiles", NewSale.Folio.ToString());
                        string fileName = Path.GetFileName(fileToUpload.FileName);
                        string physicalPath = Path.Combine(pathString, fileName);

                        Directory.CreateDirectory(pathString);
                        fileToUpload.SaveAs(physicalPath);

                        NewSale.PurchaseOrderFileName = fileName;
                    }

                    _unitOfWork.Commit();
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Sale, NewSale.Id, CurrentUserId, CurrentCompanyId);


                    if (BornOV)
                    {

                        //var CustomerRequest = _SaleRepository.GetSingle(a => a.Id == NewSale.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                        var CustomerRequest = _SaleRepository
                        .FindBy(a => a.Id == NewSale.Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                        .Include(a => a.CustomerShipTo)
                        .Include(a => a.PaymentTerms)
                        .Include("SaleItem.Article")
                        .Include("SaleItem.UnitOfMeasure")
                        .FirstOrDefault();





                        vm.Status = true;
                        if (vm.Status != null)
                        {
                            if (vm.Status == false && string.IsNullOrEmpty(vm.CommentsAuthorization))
                                ModelState.AddModelError("", Resource.ErrorCancel);
                            vm.StatusId = vm.Status.Value ? 2 : 3;
                        }

                        if (DataCustomer.Suspended)
                        {
                            ModelState.AddModelError("CustomerId", Resource.TextAlertCustomerSuspended);
                        }

                        if (ModelState.IsValid)
                        {
                            vm.StatusId = 2;
                            CustomerRequest.AuthorizeCustomerRequest(vm, CurrentUserId);

                            if (DataCustomer.CreditLimit && vm.Status == true)
                            {
                                DataCustomer.CreditUsed += (vm.SaleItemVM.Sum(a => a.SubTotal) * vm.ExchangeRate).Value;
                                _CustomerRepository.Edit(DataCustomer);
                            }

                            _unitOfWork.Commit();

                            if (DataCustomer.ExternalEmailSend && vm.Status == true)
                            {
                                List<Attachment> List_Attachment = new List<Attachment>();
                                var vmSale = new ReportSales(CustomerRequest);
                                var Builder = new PDFResult(this, "PDFSaleOrder", vmSale);
                                List_Attachment.Add(new Attachment(Builder.GetPdfStream(), vmSale.Folio, System.Net.Mime.MediaTypeNames.Application.Pdf));

                                string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                                string FilePath = Path.Combine(DefaultPathFiles, CustomerRequest.Cat_CompanyId_FK.ToString(), "MailLegends", "TemplateId");

                                if (System.IO.File.Exists(FilePath))
                                    List_Attachment.Add(new Attachment(FilePath, System.Net.Mime.MediaTypeNames.Application.Pdf));

                                _NotificationServices.ExternalAuthorizedSale(CustomerRequest.Id, vmSale.Observation, List_Attachment);
                            }
                            else if (vm.Status == true)
                            {
                                _NotificationServices.AuthorizedSale(NewSale.Id);
                            }
                        }
                    }

                    
                    return RedirectToAction("Detail", new { NewSale.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            _return:
            if (vm.IncotermId != null)
            {
                if (!_Incoterm.GetSingle(a => a.Id == vm.IncotermId).ShipTo)
                {
                    vm.CustomerShipToId = null;
                }
            }

            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.SaleOrder;
            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
            GetViewbags(CompanyData.CompanySystemAlteration);



            return View("Sale", vm);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDash(int? PursherOrderId)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";
            //ViewBag.CustomerSuspended = User.IsInRole("Cliente_Suspendido") ;
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.SaleOrder;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");
            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.ZeroRateCompany = CompanyData.CompanySystemAlteration.ZeroRate;
            ViewBag.CounterSale = CompanyData.CompanySystemAlteration.CounterSale;
            //ViewBag.Sellers = GetUserByRole();
            ViewBag.Sellers = _IComboBox.GetUserByRole(CurrentCompanyId);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            var po = _PurchaseOrderRepository.GetSingle(s => s.Id == PursherOrderId);

            return View(
                "Sale", new SaleVM()
                {
                    PursherOrderId = PursherOrderId,
                    ProviderId = po.Cat_ProviderId_FK,
                    SaleReference = true,
                    ZeroRate = CompanyData.CompanySystemAlteration.ZeroRate,
                    WHS_WarehouseId = CurrentUserWarehouseId,
                    CounterSale = CompanyData.CompanySystemAlteration.CounterSale,
                    OrderReference = CompanyData.CompanySystemAlteration.OrderReferencePO
                                        ,
                    TypeSaleId = EnumTypeSales.PedidoArticulo
                }
             );
        }

    
        public ActionResult Authorize(int Id)
        {
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
           
            SaleVM vm = new SaleVM();
            try
            {
                var DataSale = _SaleRepository.GetSingle(a => a.Id == Id   && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataSale == null)
                    return RedirectToAction("Index");

                if (DataSale.SA_StatusId_FK ==8)
                    return RedirectToAction("AuthorizeSuspend", new { id = Id } ); 

                if (DataSale.SA_StatusId_FK!=1)// || DataSale.Customer.Suspended)
                    return RedirectToAction("Index");

                


                vm = new SaleVM(DataSale, _CurrencyRepository.GetExchangeRateOfCurrency(), "");
               

                if (DataSale.Customer.CreditLimit)
                {
                    if ((vm.CreditLimit < (vm.CreditUsed+vm.Total))&&!DataSale.AutCreditLimit)
                    {
                        DataSale.AutCreditLimit = true;
                        _SaleRepository.Edit(DataSale);
                        _unitOfWork.Commit();
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        if ((vm.CreditLimit > (vm.CreditUsed + vm.Total)) && DataSale.AutCreditLimit)
                        {
                            DataSale.AutCreditLimit = false;
                            _SaleRepository.Edit(DataSale);
                            _unitOfWork.Commit();
                            return RedirectToAction("Index");
                        }
                    }
                }

                ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");
                ViewBag.Action = "Authorize";

                if (vm.AutCreditLimit)
                    ViewBag.Title = Resource.Authorize + " " + Resource.SaleOrder +" ("+Resource.CreditLimit+")";
                else
                    ViewBag.Title = Resource.Authorize + " " + Resource.SaleOrder ;

               
            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
            GetViewbags(CompanyData.CompanySystemAlteration);

            return View("Sale", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorize(SaleVM vm)
        {
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";
           

            try
            {
                var CustomerRequest = _SaleRepository.GetSingle(a => a.Id == vm.Id  && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (CustomerRequest == null)
                    return RedirectToAction("Index");

                if (CustomerRequest.SA_StatusId_FK ==8)
                    return RedirectToAction("AuthorizeSuspend");

                if (CustomerRequest.SA_StatusId_FK!=1)// || CustomerRequest.Customer.Suspended)
                    return RedirectToAction("Index");

                if (vm.Status != null)
                {
                    if (vm.Status == false && vm.CommentsAuthorization == "")
                        ModelState.AddModelError("",Resource.ErrorCancel);
                    vm.StatusId = vm.Status.Value ? 2 : 3;
                }
                if (CustomerRequest.Customer.Suspended)
                {
                    ModelState.AddModelError("CustomerId", Resource.TextAlertCustomerSuspended);
                }


                if (ModelState.IsValid )
                {
                    CustomerRequest.AuthorizeCustomerRequest(vm, CurrentUserId);
                    //CustomerRequest.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                   
                        if (CustomerRequest.Customer.CreditLimit && vm.Status == true)
                        {
                        //if (vm.Status == false)
                        //{
                        //    //CustomerRequest.Customer.CreditUsed -= (vm.SaleItemVM.Sum(a => a.SubTotal) * vm.ExchangeRate).Value;

                        //    //if (CustomerRequest.Customer.Suspended)
                        //    //    CustomerRequest.Customer.Suspended = CustomerRequest.Customer.CreditLimitValue <= CustomerRequest.Customer.CreditUsed;

                        //}

                        
                        
                            CustomerRequest.Customer.CreditUsed += (vm.SaleItemVM.Sum(a => a.SubTotal) * vm.ExchangeRate).Value;
                            _CustomerRepository.Edit(CustomerRequest.Customer);
                        
                        
                        }
                      

                    _unitOfWork.Commit();
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Sale, vm.Id.Value, CurrentUserId, CurrentCompanyId);

                    if (CustomerRequest.Customer.ExternalEmailSend)
                    {
                        if (vm.Status == true)
                        {
                            List<Attachment> List_Attachment = new List<Attachment>();
                            ViewModels.Sales.ReportSales vmSale = new ReportSales(CustomerRequest);
                            PDFResult Builder;
                            NotificationTemplate NT = GetTemplate("ExternalAuthorizedPO");

                            Builder = new PDFResult(this, "PDFSaleOrder", vmSale);
                            List_Attachment.Add(new Attachment(Builder.GetPdfStream(), vmSale.Folio, System.Net.Mime.MediaTypeNames.Application.Pdf));

                            string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                            string FilePath = System.IO.Path.Combine(DefaultPathFiles, CustomerRequest.Cat_CompanyId_FK.ToString(), "MailLegends", NT.Id.ToString());

                            if (CustomerRequest.Customer.Foreign)
                            {
                                if (NT.EnglishLegend != "" && NT.EnglishLegend != null)
                                    FilePath = System.IO.Path.Combine(FilePath, NT.EnglishLegend);
                            }
                            else
                            {
                                if (NT.SpanishLegend != "" && NT.SpanishLegend != null)
                                    FilePath = System.IO.Path.Combine(FilePath, NT.SpanishLegend);
                            }

                            string FullFilePath = System.Web.HttpContext.Current.Server.MapPath(FilePath);
                            if (System.IO.File.Exists(FullFilePath))
                                List_Attachment.Add(new Attachment(FullFilePath, System.Net.Mime.MediaTypeNames.Application.Pdf));

                            _NotificationServices.ExternalAuthorizedSale(CustomerRequest.Id, vmSale.Observation, List_Attachment);
                        }
                    }
                    else
                    {
                        if (vm.Status == true)
                            _NotificationServices.AuthorizedSale(CustomerRequest.Id);
                    }
                    
                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
            }
            
            ViewBag.Action = "Authorize";
            if (vm.AutCreditLimit)
                ViewBag.Title = Resource.Authorize + " " + Resource.SaleOrder + " (" + Resource.CreditLimit + ")";
            else
                ViewBag.Title = Resource.Authorize + " " + Resource.SaleOrder;

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);


            return View("Sale", vm);
        }


        public ActionResult AuthorizeSuspend(int Id)
        {
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
     
            SaleVM vm = new SaleVM();
            try
            {
                var DataSale = _SaleRepository.GetSingle(a => a.Id == Id && a.SA_StatusId_FK ==  8 && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataSale == null)
                    return RedirectToAction("Index");

                if (DataSale.SA_StatusId_FK != 8 )
                    return RedirectToAction("Index");
                 
                vm = new SaleVM(DataSale, _CurrencyRepository.GetExchangeRateOfCurrency(), "");
                 

                ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");
                ViewBag.Action = "AuthorizeSuspend";

                ViewBag.Title = Resource.Authorize + " " + Resource.SaleOrder;

      
            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);


            return View("Sale", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthorizeSuspend(SaleVM vm)
        {
            ViewBag.AdminCatalogo = (User.IsInRole("Admin_Catalogos") || User.IsInRole("Admin"));
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";
            

            try
            {
                var CustomerRequest = _SaleRepository.GetSingle(a => a.Id == vm.Id && a.SA_StatusId_FK == 8 && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (CustomerRequest == null)
                    return RedirectToAction("Index");

                if (CustomerRequest.SA_StatusId_FK != 8)
                    return RedirectToAction("Index");
                


                if (vm.Status.Value==true)
                { 
                    CustomerRequest.SA_StatusId_FK = 1;
                    CustomerRequest.Modified_Date = DateTime.Now;
                    CustomerRequest.Modified_User = CurrentUserId;
                    _SaleRepository.Edit(CustomerRequest);
                    _unitOfWork.Commit();  

                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Action = "AuthorizeSuspend"; 
            ViewBag.Title = Resource.Authorize + " " + Resource.SaleOrder;

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);


            return View("Sale", vm);
        }

        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Detail";
            
            SaleVM vm = new SaleVM();
            try
            {
                var CustomerRequest = _SaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (CustomerRequest == null)
                    return RedirectToAction("Index");
                string Get_User = "";
                if (CustomerRequest.Modified_User != null)
                {
                    Get_User = _User.GetSingle(a => a.Id == CustomerRequest.Modified_User.Value).FullName;
                }


                vm = new SaleVM(CustomerRequest, _CurrencyRepository.GetExchangeRateOfCurrency(), Get_User);
                ViewBag.TaxIVA = CustomerRequest.IVA;
                ViewBag.Title = Resource.Detail + " " + Resource.SaleOrder + ": " + vm.FolioNomenclatura;
       

                if (vm.IncotermId != null)
                {
                    if (!_Incoterm.GetSingle(a => a.Id == vm.IncotermId).ShipTo)
                    {
                        vm.CustomerShipToId = null;
                    }
                }
               

            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.SaleOrder+": "+vm.FolioNomenclatura;

            GetViewbags(_Company.GetSingle(a=>a.Id==CurrentCompanyId).CompanySystemAlteration);


       

         

            return View("Sale", vm);
        }

        public ActionResult Download(int Id)
        {
            try
            {
                var Sale = _SaleRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Sale == null)
                    return null;

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", Sale.Folio.ToString());
                string fullPath = Path.Combine(pathString, Sale.PurchaseOrderFileName);

                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, Sale.PurchaseOrderFileName);
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult PDFSaleOrder(int Id)
        {

            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.FormatDate = CurrentFormatDate;
            var Data = _SaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                                          .AsNoTracking()
                                          .FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

              var  sale = new ReportSales(Data);

            var PDF = "";
            if (InEnglish)
                PDF = "PDFSaleOrdereEnglish";
            else
                PDF = "PDFSaleOrder";

            var builder = new PDFResult(this, PDF, sale);

            return builder.GetPdf();
           

        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            
            SaleVM vm=new SaleVM();
            try
            {
                
                var Data = _SaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId)
                    .FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

                bool UserSales = false, Producction = false, Admin=false, EditSales = false;


                
                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("Vendedor"))
                    UserSales = true;

                if (User.IsInRole("Produccion_Admin") || User.IsInRole("Produccion_Planeacion") || User.IsInRole("Admin") || User.IsInRole("Vendedor"))
                    Producction = true;

                if ( User.IsInRole("Admin") || User.IsInRole("Admin_Ventas"))
                    Admin = true;

                if (User.IsInRole("Edit_Ventas"))
                    EditSales = true;


                vm = new SaleVM(Data,_Company.CompanyPrefix(CurrentCompanyId,CompanyExtensions.PrefixCompany.PrefixSale));

                var UMIdsToSearch = vm.SaleItemVM.Select(a => a.UnitOfMeasureId).Distinct();
                var UmConversions = _UnitOfMeasureConversionRepository.FindBy(a => UMIdsToSearch.Contains(a.UM_Convert_UnitOfMeasureId_FK)).ToList();
                for (int i = 0; i < vm.SaleItemVM.Count; i++)
                {
                    int CurrentUOMId = vm.SaleItemVM[i].UnitOfMeasureId.Value;
                    vm.SaleItemVM[i].UnitOfMeasureId = UmConversions.Find(a => a.UM_Base_UnitOfMeasureId_FK == CurrentUOMId && a.UM_Convert_UnitOfMeasureId_FK == CurrentUOMId).Id;

                }


                if ((vm.StatusId == 1 || vm.StatusId == 2 || vm.StatusId == 8) && vm.SaleItemVM.Any(a => a.EnableToDelete))
                {
                    if (!EditSales)
                    {
                        if ((vm.StatusId == 1) && (!UserSales && !Admin))
                            return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                        if (vm.StatusId == 2 && (!Producction && !Admin))
                            return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                    }
                    else
                    if (vm.StatusId == 2 && (!EditSales && !Admin))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });
                }
                else
                    return RedirectToAction("Index");
                


                ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Edit, Resource.SaleOrder, vm.FolioNomenclatura);

            }
            catch 
            {

                return RedirectToAction("Index");
            }
         

            ViewBag.Action = "Edit";

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);


            return View("Sale",vm);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SaleVM vm, HttpPostedFileBase fileToUpload)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            
            try
            {
                int DaysCredit = 0;
                
                decimal? NewSubTotal=0, Residuo=0;
                var DataSale = _SaleRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (DataSale == null)
                    return RedirectToAction("Index");

                if (vm.SaveSent ==true && fileToUpload==null)
                    ModelState.AddModelError("PurchaseOrderFileName", Resource.Required);
                        

                if (vm != null)
                {
                    if (vm.OrderReference && vm.PursherOrderId == null)
                            ModelState.AddModelError("PursherOrderId", Resource.Required);

                    if (vm.IncotermId != null && vm.IncotermId != 0)
                    {
                        var dat = _Incoterm.FindBy(a => a.Id == vm.IncotermId).FirstOrDefault();
                        if (dat.ShipTo)
                        {
                            if (vm.CustomerShipToId == null || vm.CustomerShipToId == 0)
                                ModelState.AddModelError("CustomerShipToId", Resource.Required);
                        }
                        else
                        {
                            var ship = _CustomerShipTo.FindBy(a => a.Cat_CustomerId_FK == vm.CustomerId).FirstOrDefault().Id;
                            vm.CustomerShipToId = ship;
                        }
                    }
                    else
                        ModelState.AddModelError("CustomerShipToId", Resource.Required);

                    SaleVM _VM = new SaleVM()
;
                    var DataSale1 = _SaleRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                    _VM = new SaleVM(DataSale1, _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale));

                    bool UserSales = false, Producction = false, Admin=false, EditSales = false;

                    if (User.IsInRole("Ventas") || User.IsInRole("Admin") ||  User.IsInRole("Vendedor"))
                        UserSales = true;

                    if (User.IsInRole("Produccion_Admin") || User.IsInRole("Produccion_Planeacion") || User.IsInRole("Admin") || User.IsInRole("Vendedor"))
                        Producction = true;

                    if (User.IsInRole("Admin") || User.IsInRole("Admin_Ventas"))
                        Admin = true;
                    if (User.IsInRole("Edit_Ventas"))
                        EditSales = true;

                    //|| _VM.StatusId == 8

                    if ((_VM.StatusId == 1 || _VM.StatusId == 2 || _VM.StatusId == 8) && _VM.SaleItemVM.Any(a => a.EnableToDelete))
                    {
                        if (!EditSales)
                        {
                            if (_VM.StatusId == 1 && (!UserSales && !Admin))
                                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                            if (_VM.StatusId == 2 && (!Producction && !Admin))
                                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });
                        }
                        else
                        {

                            if (_VM.StatusId == 2 && (!EditSales && !Admin))
                                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                        }
                    }
                    else
                        return RedirectToAction("Index");



                    if (vm.CustomerId != null && vm.PaymentTermId != null)
                    {
                        var DataCustomer = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId);
                        DaysCredit = _PaymentTermsRepository.GetSingle(a => a.Id == vm.PaymentTermId.Value).Days;


                        if (DataCustomer != null)
                        {
                            if (DataCustomer.CreditLimit)
                            {
                                NewSubTotal = vm.SaleItemVM.Sum(a => a.SubTotal) * _CurrencyRepository.GetExchangeRateOfCurrency(vm.CurrencyId.Value);
                                var dataShipto = DataCustomer.CustomerShipTo.Where(a => a.Id == vm.CustomerShipToId).FirstOrDefault();
                                 
                                decimal subtotal = DataSale.SaleItem.Sum(a => a.UnitPrice * a.Quantity) * DataSale.ExchangeRate;

                                Residuo = NewSubTotal -subtotal; 
                                
                            }
                            else
                            {
                                if (DaysCredit == 0 && DataSale.PaymentTerms.Days>0)
                                {
                                    var DataSaleVM = new SaleVM(
                                                        DataSale,
                                                        _CurrencyRepository.GetExchangeRateOfCurrency(), ""
                                                       );
                                    Residuo = DataSaleVM.TotalWithIVA_MXN * -1;
                                }
                            }
                        }
                    }
                }

    
                                                                


                foreach (var item in vm.SaleItemVM)
                {
                    var UM_ConversionData = _UnitOfMeasureConversionRepository.FindBy(a => a.Id == item.UnitOfMeasureId)
                                                                    .AsNoTracking()
                                                                    .FirstOrDefault();
                    item.UnitOfMeasureId = UM_ConversionData.UM_Convert_UnitOfMeasureId_FK;
                }

                var SaleItemsId = vm.SaleItemVM.Where(a => a.Id != null).Select(a => a.Id);
               var saleItems= DataSale.SaleItem.Where(a => SaleItemsId.Contains(a.Id));
                if (saleItems.Count() != saleItems.Count())
                {
                    ModelState.AddModelError("", Resource.NoDataFound+": SaleItems");
                }
                

                if (ModelState.IsValid)
                {

                    using (TransactionScope scope = new TransactionScope())
                    {

                        DataSale.PurchaseOrder = vm.PurchaseOrder;
                        DataSale.Observations = vm.Observations;
                        DataSale.ObservationsForCustomer = vm.ObservationsForCustomer;
                        DataSale.SaleReference = vm.SaleReference;
                        DataSale.SaleReferenceId_FK = vm.SaleReference ? vm.SaleReferenceId : null;
                        DataSale.ZeroRate = vm.ZeroRate;
                        DataSale.SellerId_FK =vm.CounterSale? vm.SellerId:null;
                        DataSale.OrderReference = vm.OrderReference;
                        DataSale.Cat_IncotermId_FK = vm.IncotermId.Value;
                        DataSale.CommitmentDate = vm.CommitmentDate.Value;
                        DataSale.Reference = vm.Reference;
                        if (vm.DateOrder != null)
                            DataSale.Created_Date = vm.DateOrder.Value;

                        if (vm.DateAuthorization != null)
                            DataSale.Authorized_Date= vm.DateAuthorization.Value;

                        if (DataSale.CustomerShipTo.SellerCenterId_FK != null)//Siginifica que esta vente viene de un seller center
                        {
                            vm.CustomerShipToVM.Active = true;
                            DataSale.CustomerShipTo.UpdateCustomerShipTo(vm.CustomerShipToVM, CurrentUserId, false);
                            _CustomerShipTo.Edit(DataSale.CustomerShipTo);
                            if (DataSale.Sale_InvoiceTo != null)
                            {
                                if (vm.Sale_InvoiceToVM.RFC.Trim() != "XAXX010101000")
                                {
                                    DataSale.Sale_InvoiceTo.LegalName = vm.Sale_InvoiceToVM.LegalName;
                                    DataSale.Sale_InvoiceTo.RFC = vm.Sale_InvoiceToVM.RFC;
                                    DataSale.Sale_InvoiceTo.Cat_CityId_FK = vm.Sale_InvoiceToVM.Cat_CityId;
                                    
                                    DataSale.Sale_InvoiceTo.SAT_PaymentMethodId_FK = vm.Sale_InvoiceToVM.SAT_PaymentMethodId;
                                    DataSale.Sale_InvoiceTo.SAT_UseCfdiId_FK = vm.Sale_InvoiceToVM.SAT_UseCfdiId;
                                    DataSale.Sale_InvoiceTo.SAT_TaxRegime_FK = vm.Sale_InvoiceToVM.SAT_TaxRegimeId;
                                    DataSale.Sale_InvoiceTo.Street = vm.Sale_InvoiceToVM.Street;
                                    DataSale.Sale_InvoiceTo.OutdoorNumber = vm.Sale_InvoiceToVM.OutdoorNumber;
                                    DataSale.Sale_InvoiceTo.PostalCode = vm.Sale_InvoiceToVM.PostalCode;
                                    DataSale.Sale_InvoiceTo.Colony = vm.Sale_InvoiceToVM.Colony;
                                    DataSale.Sale_InvoiceTo.ReferenceStreet = vm.Sale_InvoiceToVM.ReferenceStreet;
                                    DataSale.Sale_InvoiceTo.Modified_Date = DateTime.Now;
                                    DataSale.Sale_InvoiceTo.Modified_User = CurrentUserId;

                                    
                                }

                                DataSale.Sale_InvoiceTo.SAT_WayToPayId_FK = vm.Sale_InvoiceToVM.SAT_WayToPayId;
                                _Sale_InvoiceToRepository.Edit(DataSale.Sale_InvoiceTo);
                            }
                        }




                        if (DataSale.Cat_IncotermId_FK != 1007)
                        {
                            DataSale.Cat_IdentificacionVehicularId_FK = null;
                            DataSale.ProgramLoadDate = null;
                            DataSale.PLDate = null;
                            DataSale.PLUser = null;
                        }
                        if (vm.OrderReference)
                            DataSale.PursherOrderId_FK = vm.PursherOrderId;
                        else
                            DataSale.PursherOrderId_FK = null;


                        if (Residuo != null && Residuo!=0)
                        {
                            var DataCustomer = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId);
                            if(DataCustomer.CreditLimit)
                            DataCustomer.CreditUsed += Residuo.Value * vm.ExchangeRate.Value;
                            _CustomerRepository.Edit(DataCustomer);

                        }

                        if (vm.SaleItemVM != null)
                        {
                            //_SaleItemRepository.DeleteWhere(a => !a.PickingListItem.Any() && !a.PlanningHead.Any() && a.SA_SaleId_FK == DataSale.Id);
                            //_unitOfWork.Commit();
                           var CurrentItemsId= vm.SaleItemVM.Where(a => a.Id != null)
                                                          .Select(a => a.Id.Value);

                            var SalesIdDB =DataSale.SaleItem.Select(a => a.Id).ToList();
                            var itemsidTODelete = SalesIdDB.Except(CurrentItemsId);

                           var ItemsToDelete= DataSale.SaleItem.Where(a => itemsidTODelete.Contains(a.Id) && 
                           !a.PlanningHead.Any() && 
                           !a.PickingListItem.Any());

                            
                            List<int> itemsIdDeleted = new List<int>();
                            if (ItemsToDelete.Any())
                            {
                                itemsIdDeleted = ItemsToDelete.Select(a => a.Id).ToList();
                                _SaleItemRepository.RemoveRange(ItemsToDelete);
                                _unitOfWork.Commit();
                            }

                            var ItemsToDeleteLogic = DataSale.SaleItem.Where(a => itemsidTODelete.Contains(a.Id) &&
                            (a.PlanningHead.Any() ||a.PickingListItem.Any()));


                            if (ItemsToDeleteLogic != null)
                            {
                                foreach(var item in ItemsToDeleteLogic)
                                {
                                    item.Modified_Date = DateTime.Now;
                                    item.Modified_User = CurrentUserId;
                                    item.Quantity = 0;
                                    item.QuantityCases = 0;
                                    item.UnitPrice = 0.001m;
                                    item.QuantityPickingList = 0;
                                    item.Deleted = true;
                                    

                                    //_SaleItemRepository.Edit(item);
                                }

                            }



                            int Count = 1;


                            ICollection<SaleItem> NewSaleItems = new List<SaleItem>();


                            foreach (var item in vm.SaleItemVM)
                            {
                                

                                if (item.Id==null)
                                {
                                    SaleItem _item = new SaleItem
                                    {
                                        SA_SaleId_FK = DataSale.Id,
                                        Cat_ArticleId_FK = item.ArticleId.Value,
                                        LastPrice = 0,
                                        Index = Count,
                                        Produce = item.Produce,
                                        Quantity = item.Amount.Value,
                                        UnitPrice = item.UnitPrice.Value,
                                        Comments = item.Comments,
                                        Cat_UnitOfMeasureId_FK = item.UnitOfMeasureId.Value,
                                        QuantityInvoiced = 0,
                                        RequiredDate = item.RequiredDate.Value,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId,
                                        FreePrice = item.FreePrice,
                                        ZeroRate = DataSale.ZeroRate,
                                        QuantityCases = item.Cases
                                    };
                                    NewSaleItems.Add(_item);
                                    continue;
                                }

                       

                                var SaleItem = saleItems.Where(a => a.Id == item.Id).FirstOrDefault();

                                if (SaleItem != null)
                                {
                                    SaleItem.Index = Count;
                                    SaleItem.QuantityCases = item.Cases;
                                    SaleItem.Quantity = item.Amount ?? 0;
                                    SaleItem.UnitPrice = item.UnitPrice ?? 0;
                                    SaleItem.Comments = item.Comments;
                                    SaleItem.Produce = item.Produce;
                                    SaleItem.ZeroRate = DataSale.ZeroRate;
                                    SaleItem.RequiredDate = item.RequiredDate.Value;

                                    SaleItem.Modified_Date = DateTime.Now;
                                    SaleItem.Modified_User = CurrentUserId;
                                }
                                Count++;
                            }

                            DataSale.AutCreditLimit = vm.AutCreditLimit;

                            _SaleItemRepository.AddRange(NewSaleItems);
                            _SaleRepository.Edit(DataSale);
                        }




                        #region UploadFile

                        if (fileToUpload != null)
                        {
                            string DefaulFolder = Server.MapPath(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"));
                            string pathString = Path.Combine(DefaulFolder, CurrentCompanyId.ToString(), "SalesFiles", DataSale.Folio.ToString());
                            string fileName = Path.GetFileName(fileToUpload.FileName);
                            string physicalPath = Path.Combine(pathString, fileName);

                            Directory.CreateDirectory(pathString);
                            fileToUpload.SaveAs(physicalPath);

                            DataSale.PurchaseOrderFileName = fileName;
                        }

                        #endregion

                        #region ReferencePO
                        if (vm.OrderReference)
                        {
                            var po = _PurchaseOrderRepository.GetSingle(s => s.Id == vm.PursherOrderId && s.Sys_PurchaseStatusId_FK == 24, i => i.Quotation.RequisitionItem.Select(s2 => s2.Requisition));
                            po.Quotation.RequisitionItem.FirstOrDefault().Requisition.SA_SaleId_FK = DataSale.Id;
                            po.Quotation.RequisitionItem.FirstOrDefault().Requisition.OrderReference = vm.OrderReference;
                            _PurchaseOrderRepository.Edit(po);
                            //_unitOfWork.Commit();
                        }
                        #endregion

                        _unitOfWork.Commit();

                        scope.Complete();
                    }
                    if(vm.Id!=null)
                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Sale, vm.Id.Value, CurrentUserId, CurrentCompanyId);
                 
                    return RedirectToAction("Detail", new { DataSale.Id });
                }
                else
                {
                    ModelState.AddModelError("", Resource.ThereOneOrMoreErrorsMarckPleaseCheck);
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            if (vm.IncotermId != null)
            {
                if (!_Incoterm.GetSingle(a => a.Id == vm.IncotermId).ShipTo)
                {
                    vm.CustomerShipToId = null;
                }
            }

            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Edit, Resource.SaleOrder, vm.FolioNomenclatura);

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);


            return View("Sale", vm);
        }

        public ActionResult EditOnlyInvoiceTo(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            SaleVM vm = new SaleVM();
            try
            {

                var Data = _SaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

                bool UserSales = false, Producction = false, Admin = false;



                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("Vendedor"))
                    UserSales = true;

                if (User.IsInRole("Produccion_Admin") || User.IsInRole("Produccion_Planeacion") || User.IsInRole("Admin") || User.IsInRole("Vendedor"))
                    Producction = true;

                if (User.IsInRole("Admin") || User.IsInRole("Admin_Ventas"))
                    Admin = true;

                vm = new SaleVM(Data, _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale));



                if ((vm.StatusId == 1 || vm.StatusId == 2 || vm.StatusId==4 || vm.StatusId==5)  && (!UserSales && !Admin))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });
               



                ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Edit, Resource.SaleOrder, vm.FolioNomenclatura);

            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Action = "EditOnlyInvoiceTo";

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);


            return View("Sale", vm);

        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult EditOnlyInvoiceTo(SaleVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            
            try
            {

                var DataSale = _SaleRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (DataSale == null)
                    return RedirectToAction("Index");

                bool UserSales = false, Admin = false;



                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("Vendedor"))
                    UserSales = true;

             

                if (User.IsInRole("Admin") || User.IsInRole("Admin_Ventas"))
                    Admin = true;

                



                if ((vm.StatusId == 1 || vm.StatusId == 2 || vm.StatusId == 4 || vm.StatusId == 5) && (!UserSales && !Admin))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Edit, Resource.SaleOrder, vm.FolioNomenclatura);


                if (ModelState.IsValid)
                {
                    if (DataSale.Sale_InvoiceTo != null)
                    {
                        if (vm.Sale_InvoiceToVM.RFC.Trim() != "XAXX010101000" && vm.Sale_InvoiceToVM.RFC.Trim()!= "XEXX010101000")
                        {
                            DataSale.Sale_InvoiceTo.LegalName = vm.Sale_InvoiceToVM.LegalName;
                            DataSale.Sale_InvoiceTo.RFC = vm.Sale_InvoiceToVM.RFC;
                            DataSale.Sale_InvoiceTo.Cat_CityId_FK = vm.Sale_InvoiceToVM.Cat_CityId;

                            DataSale.Sale_InvoiceTo.SAT_PaymentMethodId_FK = vm.Sale_InvoiceToVM.SAT_PaymentMethodId;
                            DataSale.Sale_InvoiceTo.SAT_UseCfdiId_FK = vm.Sale_InvoiceToVM.SAT_UseCfdiId;
                            DataSale.Sale_InvoiceTo.SAT_TaxRegime_FK = vm.Sale_InvoiceToVM.SAT_TaxRegimeId;
                            DataSale.Sale_InvoiceTo.Street = vm.Sale_InvoiceToVM.Street;
                            DataSale.Sale_InvoiceTo.OutdoorNumber = vm.Sale_InvoiceToVM.OutdoorNumber;
                            DataSale.Sale_InvoiceTo.PostalCode = vm.Sale_InvoiceToVM.PostalCode;
                            DataSale.Sale_InvoiceTo.Colony = vm.Sale_InvoiceToVM.Colony;
                            DataSale.Sale_InvoiceTo.ReferenceStreet = vm.Sale_InvoiceToVM.ReferenceStreet;
                            DataSale.Sale_InvoiceTo.Modified_Date = DateTime.Now;
                            DataSale.Sale_InvoiceTo.Modified_User = CurrentUserId;


                        }

                        DataSale.Sale_InvoiceTo.SAT_WayToPayId_FK = vm.Sale_InvoiceToVM.SAT_WayToPayId;
                        _Sale_InvoiceToRepository.Edit(DataSale.Sale_InvoiceTo);
                        _unitOfWork.Commit();
                        return RedirectToAction("Detail" , new { Id=DataSale.Id});
                    }
                    
                }


            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Action = "EditOnlyInvoiceTo";

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);

            return View("Sale", vm);
        }
        public ActionResult Clone(int Id)
        {
            ViewBag.Action = "Create";
          
            SaleVM vm = new SaleVM();
            try
            {
                var data = _SaleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new SaleVM(data, data.Company.CompanyStartFolio.PrefixSale)
                {
                    CommitmentDate = null
                };

               var UMIdsToSearch= vm.SaleItemVM.Select(a => a.UnitOfMeasureId).Distinct();
                var UmConversions = _UnitOfMeasureConversionRepository.FindBy(a => UMIdsToSearch.Contains(a.UM_Convert_UnitOfMeasureId_FK)).ToList();
                for (int i = 0; i < vm.SaleItemVM.Count; i++)
                {
                    vm.SaleItemVM[i].RequiredDate = null;
                    int CurrentUOMId = vm.SaleItemVM[i].UnitOfMeasureId.Value;
                    vm.SaleItemVM[i].UnitOfMeasureId = UmConversions.Find(a => a.UM_Base_UnitOfMeasureId_FK == CurrentUOMId && a.UM_Convert_UnitOfMeasureId_FK == CurrentUOMId).Id;

                }

                var PayTermIdCustomer = _CustomerRepository.GetSingle(x => x.Id == vm.CustomerId).Cat_PaymentTermsId_FK;
                vm.PaymentTermId = PayTermIdCustomer;


            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Clone, Resource.SaleOrder, vm.FolioNomenclatura);

            GetViewbags(_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration);

            return View("Sale", vm);
        }

     

        #endregion

        #region Sale Project

        public ActionResult CreateSaleProject()
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Action = "CreateSaleProject";
            ViewBag.Title = Resource.New + " " + Resource.Project;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Articles = "";

            return View("SaleProject");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSaleProject(SaleProjectVM vm, HttpPostedFileBase fileToUpload, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        Sale NewSale = new Sale();

                        int Folio = _SaleRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        var Currency = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId.Value);
                        bool Foreign = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId).Foreign;

                        if (Foreign)
                            vm.IVA = 0;
                        else
                            vm.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                        vm.ExchangeRate = Currency.ExchangeRate;
                        vm.DateExchangeRate = Currency.Modified_Date != null ? Currency.Modified_Date.Value : Currency.Created_Date;

                        #region Retention
                        decimal RetentionRate = 0;
                        if (vm.Retention == true)
                            RetentionRate = _ValueTaxesRepository.GetSingle(a => a.Id == vm.ValueTaxesId.Value).Value;
                        #endregion

                        NewSale.NewSale(vm, CurrentCompanyId, Folio, RetentionRate, CurrentUserId, true);
                        NewSale.ProfitPercentage = 0;
                        _SaleRepository.Add(NewSale);

                        #region For Clonse

                        if (vm.Clone == true)
                        {
                            _unitOfWork.Commit();

                            foreach (var item in vm.Concept)
                            {
                                var Concept = _Sale_ProjectConceptRepository.GetSingle(a => a.Id == item.Id);
                                if (Concept != null)
                                {
                                    int NewConceptId = NewSale.Sale_ProjectConcept.FirstOrDefault(a => a.Index == item.Index).Id;
                                    foreach (var conceptItem in _Sale_ProjectConceptItemRepository.FindBy(a => a.SA_ProjectConcepId_FK == Concept.Id))
                                    {
                                        Sale_ProjectConceptItem NewconceptItem = new Sale_ProjectConceptItem();
                                        NewconceptItem.AddProjectConceptItem(conceptItem, NewConceptId, CurrentUserId);
                                        _Sale_ProjectConceptItemRepository.Add(NewconceptItem);
                                    }
                                }
                            }
                        }

                        #endregion

                        #region UploadFile

                        if (fileToUpload != null)
                        {
                            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", NewSale.Folio.ToString());
                            string fileName = Path.GetFileName(fileToUpload.FileName);
                            string physicalPath = Path.Combine(pathString, fileName);

                            Directory.CreateDirectory(pathString);
                            fileToUpload.SaveAs(physicalPath);
                            NewSale.PurchaseOrderFileName = fileName;
                        }

                        #endregion

                        #region Files

                        if (fileUpload != null && fileUpload.Count > 0)
                        {
                            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", NewSale.Folio.ToString());
                            Directory.CreateDirectory(pathString);
                            string Department = "SA_";

                            int i = 0;
                            foreach (var File in fileUpload)
                            {
                                if (File != null)
                                {
                                    string FileName = Department + Path.GetFileName(File.FileName);
                                    var physicalPath = Path.Combine(pathString, FileName);
                                    File.SaveAs(physicalPath);

                                    SaleFiles sa_files = new SaleFiles
                                    {
                                        Name = FileName,
                                        Comments = vm.ObservationsFiles[i],
                                        SA_SaleId_FK = NewSale.Id,
                                        Created_User = CurrentUserId,
                                        Created_Date = DateTime.Now
                                    };


                                    _SaleFilesRepository.Add(sa_files);
                                }
                                i++;
                            }
                        }

                        #endregion

                        _unitOfWork.Commit();

                        scope.Complete();

                        return RedirectToAction("EditSaleProject", new { NewSale.Id });
                    }   
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "CreateSaleProject";
            ViewBag.Title = Resource.New + " " + Resource.Project;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            
            if(vm!=null && vm.WarehouseId != null)
                ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
            else
                ViewBag.Articles = "";
            
             


            return View("SaleProject", vm);
        }

        public ActionResult EditSaleProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";

            SaleProjectVM vm = new SaleProjectVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Sale == null || Sale.SA_StatusId_FK != 0 || Sale.Sys_TypeSaleId_FK != 2)
                    return RedirectToAction("Index");

                ViewBag.Admin = false;
                if (Sale.Sale_ProjectConcept.Any(b => b.Sale_ProjectConceptItem.Any()))
                    if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin"))
                        ViewBag.Admin = true;

                vm = new SaleProjectVM(Sale);
            }
            catch { }

            ViewBag.Action = "EditSaleProject";
            ViewBag.Title = Resource.Edit + " " + Resource.Project + " " + Resource.Folio + ": " + vm.Folio;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(true);
            ViewBag.Concept = Concept(vm.Id);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);

            if (vm != null && vm.WarehouseId != null)
                ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
            else
                ViewBag.Articles = "";

            return View("SaleProject", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSaleProject(SaleProjectVM vm, HttpPostedFileBase fileToUpload, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (Sale == null || Sale.SA_StatusId_FK != 0 || Sale.Sys_TypeSaleId_FK != 2)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    var Currency = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId.Value);
                    bool Foreign = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId).Foreign;

                    if (Foreign)
                        vm.IVA = 0;
                    else
                        vm.IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                    vm.ExchangeRate = Currency.ExchangeRate;
                    vm.DateExchangeRate = Currency.Modified_Date != null ? Currency.Modified_Date.Value : Currency.Created_Date;

                    #region Retention
                    decimal RetentionRate = 0;
                    if (vm.Retention == true)
                        RetentionRate = _ValueTaxesRepository.GetSingle(a => a.Id == vm.ValueTaxesId.Value).Value;
                    #endregion

                    _Sale_ProjectConceptItemRepository.DeleteWhere(a => a.Sale_ProjectGroup.Sale.Id == vm.Id);
                    Sale.NewSale(vm, CurrentCompanyId, 0, RetentionRate, CurrentUserId, false);

                    #region Update Concept
                    foreach (var item in vm.Concept)
                    {
                        var Concept = _Sale_ProjectConceptRepository.GetSingle(a => a.Id == item.Id);
                        if (Concept != null)
                            Concept.AddProjectConcept(vm.Id, item.Index, item.Name, item.Description, CurrentUserId, false);
                    }
                    #endregion

                    #region Add Concept Item

                    foreach (var item in vm.Item)
                    {
                        Sale_ProjectConceptItem NewConceptItem = new Sale_ProjectConceptItem();
                        NewConceptItem.AddProjectConceptItem(item, Sale.Id, CurrentUserId);
                        _Sale_ProjectConceptItemRepository.Add(NewConceptItem);
                    }

                    #endregion

                    #region UploadFile

                    if (fileToUpload != null)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", Sale.Folio.ToString());
                        string fileName = Path.GetFileName(fileToUpload.FileName);
                        string physicalPath = Path.Combine(pathString, fileName);

                        if (Sale.PurchaseOrderFileName != null)
                        {
                            if (Directory.Exists(pathString))
                                Directory.Delete(pathString, true);
                        }

                        Directory.CreateDirectory(pathString);
                        fileToUpload.SaveAs(physicalPath);
                        Sale.PurchaseOrderFileName = fileName;
                    }

                    #endregion

                    #region Files

                    if (fileUpload != null && fileUpload.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", Sale.Folio.ToString());
                        Directory.CreateDirectory(pathString);
                        string Department = "SA_";

                        int i = 0;
                        foreach (var File in fileUpload)
                        {
                            if (File != null)
                            {
                                string FileName = Department + Path.GetFileName(File.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                File.SaveAs(physicalPath);

                                SaleFiles sa_files = new SaleFiles
                                {
                                    Name = FileName,
                                    Comments = vm.ObservationsFiles[i],
                                    SA_SaleId_FK =Sale.Id,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };


                                _SaleFilesRepository.Add(sa_files);
                            }
                            i++;
                        }
                    }

                    #endregion

                    _unitOfWork.Commit();

                    return RedirectToAction("DetailSaleProject", new { Sale.Id });
                }
            }
            catch(Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "EditSaleProject";
            ViewBag.Title = Resource.Edit + " " + Resource.Project + " " + Resource.Folio + ": " + vm.Folio;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(true);
            ViewBag.Concept = Concept(vm.Id);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            if (vm != null && vm.WarehouseId != null)
                ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
            else
                ViewBag.Articles = "";

            return View("SaleProject", vm);
        }

        public ActionResult DetailSaleProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Detail";

            SaleProjectVM vm = new SaleProjectVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Sale == null || Sale.Sys_TypeSaleId_FK != 2)
                    return RedirectToAction("Index");

                vm = new SaleProjectVM(Sale);
            }
            catch { }

            ViewBag.Action = "DetailSaleProject";
            ViewBag.Title = Resource.Detail + " " + Resource.Project + " " + Resource.Folio + ": " + vm.Folio;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, null);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
            ViewBag.Currency = _IComboBox.GetCurrency(null);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(null);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(null);
            ViewBag.Concept = Concept(vm.Id);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);

            if (vm != null && vm.WarehouseId != null)
                ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
            else
                ViewBag.Articles = "";


            return View("SaleProject", vm);
        }

        public ActionResult AuthorizeSaleProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";

            if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin"))
            {
                SaleProjectVM vm = new SaleProjectVM();
                try
                {
                    var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                    if (Sale == null || Sale.SA_StatusId_FK != 1 || Sale.Sys_TypeSaleId_FK != 2)
                        return RedirectToAction("Index");

                    vm = new SaleProjectVM(Sale);
                }
                catch { }

                ViewBag.Action = "AuthorizeSaleProject";
                ViewBag.Title = Resource.Authorize + " " + Resource.Project + " " + Resource.Folio + ": " + vm.Folio;

                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, null);
                ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
                ViewBag.Currency = _IComboBox.GetCurrency(null);
                ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
                ViewBag.Incoterm = _IComboBox.GetIncoterm(null);
                ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(null);
                ViewBag.Concept = Concept(vm.Id);
                ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
                if (vm != null && vm.WarehouseId != null)
                    ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
                else
                    ViewBag.Articles = "";

                return View("SaleProject", vm);
            }
            else
                return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthorizeSaleProject(SaleProjectVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin"))
            {
                try
                {
                    var Sale = _SaleRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                    if (Sale == null || Sale.SA_StatusId_FK != 1 || Sale.Sys_TypeSaleId_FK != 2)
                        return RedirectToAction("Index");

                    if (vm.PurchaseOrder != null && vm.PurchaseOrder != "")
                    {
                        if (_ArticleRepository.CodeExists(CurrentCompanyId, vm.PurchaseOrder, null))
                            ModelState.AddModelError("PurchaseOrder", Resource.CodeExists);
                    }

                    if (ModelState.IsValid)
                    {
                        using (TransactionScope scope = new TransactionScope())
                        {
                            #region Add Article

                            ArticleVM vmArticle = new ArticleVM();
                            Article NewArticle = new Article();

                            var Folio = _Warehouse_LotItemRepository.NextFolioProject();
                            //var um = _UnitOfMeasureRepository.FindBy(a => a.Id == 15 && a.CodeSat=="E48").FirstOrDefault();
                            int? um = null;
                            var UM = _UnitOfMeasureRepository.GetSingle(a => a.CodeSat == "E48");
                            um = UM?.Id;

                            if (um == null)
                            {
                                UnitOfMeasure NewMeasuretUnit = new UnitOfMeasure();
                                UnitOfMeasureConversion NewMeasuretUnitCV = new UnitOfMeasureConversion();
                                UnitOfMeasureVM ModelUM = new UnitOfMeasureVM
                                {
                                    Code = "SERVI",
                                    Name = "Servicio",
                                    Active = true,
                                    CodeDesacriptionSAT = "Unidad de Servicio",
                                    CodeSAT = "E48"
                                };

                                NewMeasuretUnit.UpdateMeasureUNit(ModelUM, CurrentUserId, true);
                                _UnitOfMeasureRepository.Add(NewMeasuretUnit);

                                UnitOfMeasureConversionVM UMCVM = new UnitOfMeasureConversionVM()
                                {
                                    UnitOfMeasureIdBase = NewMeasuretUnit.Id,
                                    ConvertaUnitOfMeasureId = NewMeasuretUnit.Id,
                                    Equivalent = 1,
                                    Active = true
                                };

                                NewMeasuretUnitCV.UpdateConversionWeightUnits(UMCVM, CurrentUserId, true);
                                _UnitOfMeasureConversionRepository.Add(NewMeasuretUnitCV);

                                _unitOfWork.Commit();
                                um = NewMeasuretUnit.Id;
                            }

                            vmArticle.UnitOfMeasureId = um.Value; //um==null?um2.Id:um.Id;
                            vmArticle.TypeId = int.Parse(_IComboBox.GetType(CurrentCompanyId, null).FirstOrDefault().Value);
                            vmArticle.ClassId = int.Parse(_IComboBox.GetClass(CurrentCompanyId, null).FirstOrDefault().Value);
                            var GroupId = int.Parse(_IComboBox.GetGroup(CurrentCompanyId, null).FirstOrDefault().Value);
                            vmArticle.SubgroupId = int.Parse(_IComboBox.GetSubGroup(GroupId, null).FirstOrDefault().Value);
                            vmArticle.Code = vm.PurchaseOrder;
                            vmArticle.Name = vm.ProjectName;

                            NewArticle.AddProjectArticle(vmArticle, CurrentCompanyId, vm.WarehouseId.Value, Folio, CurrentUserId);
                            _ArticleRepository.Add(NewArticle);

                            _unitOfWork.Commit();

                            #endregion

                            Sale.AuthorizeProject(vm, NewArticle.Id, NewArticle.Cat_UnitOfMeasureId_FK, CurrentUserId);

                            _unitOfWork.Commit();

                            scope.Complete();

                            return RedirectToAction("DetailSaleProject", new { Sale.Id });
                        }
                    }
                }
                catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

                ViewBag.Action = "AuthorizeSaleProject";
                ViewBag.Title = Resource.Authorize + " " + Resource.Project + " " + Resource.Folio + ": " + vm.Folio;

                ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, null);
                ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, null);
                ViewBag.Currency = _IComboBox.GetCurrency(null);
                ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
                ViewBag.Incoterm = _IComboBox.GetIncoterm(null);
                ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(null);
                ViewBag.Concept = Concept(vm.Id);
                ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
                if (vm != null && vm.WarehouseId != null)
                    ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
                else

                    ViewBag.Articles = "";
                return View("SaleProject", vm);
            }
            else
                return RedirectToAction("Index");
        }

        public ActionResult CloneSaleProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            SaleProjectVM vm = new SaleProjectVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Sale == null)
                    return RedirectToAction("Index");

                vm = new SaleProjectVM(Sale)
                {
                    CommitmentDate = null
                    ,PurchaseOrderFileName = ""
                    ,Clone = true
                };
            }
            catch { }

            ViewBag.Action = "CreateSaleProject";
            ViewBag.Title = Resource.New + " " + Resource.Project;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasureOnlyCode(true);
            ViewBag.Concept = Concept(vm.Id);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            if (vm != null && vm.WarehouseId != null)
                ViewBag.Articles = GetArticles(vm.WarehouseId.Value);
            else
                ViewBag.Articles = "";

            return View("SaleProject", vm);
        }

        public ActionResult PDFQuotationProject(int Id)
        {
            PDFQuotationProjectVM vm = new PDFQuotationProjectVM();
            try
            {
                var data = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");
                

                vm = new PDFQuotationProjectVM(data,_Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale),decimal.Parse( _ParameterRepository.GetParameter("Admin","IVA")));
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.iva = _ParameterRepository.GetParameter("Admin", "IVA");
            //return View("PDFQuotationProject", vm);
            var builder = new PDFResult(this, "PDFQuotationProject", vm, false, "");
            return builder.GetPdf();
        }

        public ActionResult GetPDFResume(int Id)
        {
            ProjectResume vm = new ProjectResume();
            try
            {
                var data = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new ProjectResume(data, decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")))
                {
                    PrefixInvoice = _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice),
                    PrefixSale = _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale)
                };
            }
            catch 
            {

                
            }

               var builder = new PDFResult(this, "PDF_Resumen", vm, true, "");
               return builder.GetPdf();

        }

        #endregion

        #region Internal Order (Stock Order)

        public ActionResult CreateInternalOrder()
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Action = "CreateInternalOrder";
            ViewBag.Title = Resource.New + " " + Resource.StockOrder;

            ICollection<int> TypeProducts = new List<int>()
            {
                2//PT
            };
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProducts, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            

            return View("InternalOrder");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateInternalOrder(InternalOrderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        Customer Customer = new Customer();
                        if (vm.CustomerId == null)
                        {
                            Customer = _CustomerRepository.FindBy(a => a.InternalCustomerCompany == CurrentCompanyId).FirstOrDefault();
                            if (Customer == null)
                            {
                                #region Add Internal Customer
                                var Company = _Company.GetSingle(a => a.Id == CurrentCompanyId);

                                var NewCustomer = new Customer();
                                NewCustomer.AddInternalCustomer(Company, CurrentUserId);

                                NewCustomer.Cat_PaymentTermsId_FK = _IComboBox.GetPaymentTerm(CurrentCompanyId, true).FirstOrDefault().Value.ToInt32();
                                NewCustomer.Cat_CurrencyId_FK = _IComboBox.GetCurrency(true).FirstOrDefault().Value.ToInt32();
                                NewCustomer.Cat_SAT_PaymentMethodId_FK = _IComboBox.GetPaymentMethod(true).FirstOrDefault().Value.ToInt32();
                                NewCustomer.Cat_SAT_WayToPayId_FK = _IComboBox.GetWayToPay(true).FirstOrDefault().Value.ToInt32();
                                NewCustomer.Cat_SAT_UseCFDIId_FK = _IComboBox.GetUsoCFDI(true).FirstOrDefault().Value.ToInt32();
                                NewCustomer.Admin_UserManagerId_FK = _IComboBox.GetUserByCompany(CurrentCompanyId).FirstOrDefault().Value.ToInt32();
                                NewCustomer.Cat_IncotermId_FK = _IComboBox.GetIncoterm(true).FirstOrDefault().Value.ToInt32();

                                _CustomerRepository.Add(NewCustomer);

                                _unitOfWork.Commit();

                                Customer = _CustomerRepository.FindBy(a => a.Id == NewCustomer.Id).FirstOrDefault();

                                #endregion
                            }
                        }
                        else
                            Customer = _CustomerRepository.FindBy(a => a.Id == vm.CustomerId).FirstOrDefault();

                        int Folio = _SaleRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                        Sale NewSale = new Sale();
                        NewSale.NewSale(vm, Customer, Folio, CurrentUserId, true);

                        _SaleRepository.Add(NewSale);

                        _unitOfWork.Commit();

                        scope.Complete();

                        return RedirectToAction("DetailInternalOrder", new { NewSale.Id });
                    }   
                }
            }
            //catch (DbEntityValidationException e)
            //{
            //    foreach (var eve in e.EntityValidationErrors)
            //    {
            //        Console.WriteLine("Entity of type \"{0}\" in the state \"{1}\" has the following validation errors:",
            //            eve.Entry.Entity.GetType().Name, eve.Entry.State);
            //        foreach (var ve in eve.ValidationErrors)
            //        {
            //            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
            //                ve.PropertyName, ve.ErrorMessage);
            //        }

            //        foreach (var ve in eve.ValidationErrors)
            //        {
            //            Console.WriteLine("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"",
            //                ve.PropertyName,
            //                eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName),
            //                ve.ErrorMessage);
            //        }
            //    }
            //}
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Action = "CreateInternalOrder";
            ViewBag.Title = Resource.New + " " + Resource.StockOrder;

            ICollection<int> TypeProducts = new List<int>()
            {
                2//PT
            };
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProducts, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            return View("InternalOrder", vm);
        }

        public ActionResult EditInternalOrder(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";

            InternalOrderVM vm = new InternalOrderVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Sale == null || Sale.SA_StatusId_FK != 1 || Sale.Sys_TypeSaleId_FK != 3)
                    return RedirectToAction("Index");

                vm = new InternalOrderVM(Sale);
            }
            catch { }

            ViewBag.Action = "EditInternalOrder";
            ViewBag.Title = Resource.Edit + " " + Resource.StockOrder + " " + Resource.Folio + ": " + vm.Folio;

            return View("InternalOrder", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditInternalOrder(InternalOrderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (Sale == null || Sale.SA_StatusId_FK != 1 || Sale.Sys_TypeSaleId_FK != 3)
                    return RedirectToAction("Index");

                _SaleItemRepository.DeleteWhere(a => a.SA_SaleId_FK == Sale.Id);

                Sale.NewSale(vm, new Customer(), 0, CurrentUserId, false);

                _unitOfWork.Commit();

                return RedirectToAction("DetailInternalOrder", new { Sale.Id });
            }
            catch { }

            ViewBag.Action = "EditInternalOrder";
            ViewBag.Title = Resource.Edit + " " + Resource.StockOrder + " " + Resource.Folio + ": " + vm.Folio;

            return View("InternalOrder", vm);
        }

        public ActionResult CloneInternalOrder(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            InternalOrderVM vm = new InternalOrderVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Sale == null || Sale.Sys_TypeSaleId_FK != 3)
                    return RedirectToAction("Index");

                vm = new InternalOrderVM(Sale);
            }
            catch { }

            ViewBag.Action = "CreateInternalOrder";
            ViewBag.Title = Resource.New + " " + Resource.StockOrder;

            ICollection<int> TypeProducts = new List<int>()
            {
                2//PT
            };
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProducts, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            return View("InternalOrder", vm);
        }

        public ActionResult DetailInternalOrder(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Detail";

            InternalOrderVM vm = new InternalOrderVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Sale == null || Sale.Sys_TypeSaleId_FK != 3)
                    return RedirectToAction("Index");

                vm = new InternalOrderVM(Sale);
            }
            catch { }

            ViewBag.Action = "DetailInternalOrder";
            ViewBag.Title = Resource.Detail + " " + Resource.StockOrder + " " + Resource.Folio + ": " + vm.Folio;

            return View("InternalOrder", vm);
        }

        public ActionResult AuthorizeInternalOrder(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";

            if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin"))
            {
                InternalOrderVM vm = new InternalOrderVM();
                try
                {
                    var Sale = _SaleRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                    if (Sale == null || Sale.SA_StatusId_FK != 1 || Sale.Sys_TypeSaleId_FK != 3)
                        return RedirectToAction("Index");

                    vm = new InternalOrderVM(Sale);
                    vm.InAuthorization = true;
                }
                catch { }

                ViewBag.Action = "AuthorizeInternalOrder";
                ViewBag.Title = Resource.Authorize + " " + Resource.StockOrder + " " + Resource.Folio + ": " + vm.Folio;

                return View("InternalOrder", vm);
            }
            else
                return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthorizeInternalOrder(InternalOrderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";

            if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin"))
            {
                try
                {
                    var Sale = _SaleRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                    if (Sale == null || Sale.SA_StatusId_FK != 1 || Sale.Sys_TypeSaleId_FK != 3)
                        return RedirectToAction("Index");

                    if (ModelState.IsValid)
                    {
                        Sale.AuthorizeSale(vm, CurrentUserId);

                        _unitOfWork.Commit();

                        return RedirectToAction("DetailInternalOrder", new { Sale.Id });
                    }
                }
                catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

                ViewBag.Action = "AuthorizeInternalOrder";
                ViewBag.Title = Resource.Authorize + " " + Resource.StockOrder + " " + Resource.Folio + ": " + vm.Folio;

                return View("InternalOrder", vm);
            }
            else
                return RedirectToAction("Index");
        }

        #endregion 
        public ActionResult DownloadSaleFilesItem(int Id)
        {
            try
            {
                string pathString = "", FileName="";

                var SaleFile = _SaleFilesRepository.GetSingle(a => a.Id == Id );

                if (SaleFile == null)
                    return Content("No file name provided");
                FileName = SaleFile.Name;

                if (SaleFile.PickingList != null)
                     pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", SaleFile.Sale.Folio.ToString(), "PickingList", SaleFile.PickingList.Folio.ToString());
                
                else
                    pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", SaleFile.Sale.Folio.ToString());
                    
               
                string fullPath = Path.Combine(pathString, FileName);

                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileName);
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetSaleOrder(string FolioToSearch, bool IncludeCancel=false)
        {
            
            try
            {
                var Data = _SaleRepository.FindBy(a =>
                     (a.Folio + "").Contains(FolioToSearch) &&
                     a.Cat_CompanyId_FK == CurrentCompanyId &&
                     (IncludeCancel==true || a.SA_StatusId_FK != 3 && a.SA_StatusId_FK != 7)
                    ).AsNoTracking()
                    .Take(50)
                    .ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale, s.Folio)
                            ,
                        Value = s.Id.ToString()
                    });

                return Json( Data);
            }
            catch
            {
                return Json(0);
            }
            
        }

        #region Sale: Relation Customer-Article

        [HttpPost]
        public ActionResult GetDefaulValuesForCustomer(int CustomerId,int WarehouseId, bool IsManifiesto=false)
        {

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

            try
            {
                var data = _CustomerRepository.FindBy(a => a.Id == CustomerId).FirstOrDefault();
                if (data == null)
                    return Json(0);

                List<SelectListItem> Articles = new List<SelectListItem>();

                bool FreePrice = _Company.GetSingle(a => a.Id == CurrentCompanyId && a.Active).CompanySystemAlteration.FreePrice;
                bool Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId && a.Active).CompanySystemAlteration.Mayoreo;
               
                if (IsManifiesto==false)
                {
                    if (InEnglish)
                    {
                        if (FreePrice && !data.Mayoreo)
                            Articles = GetArticles(WarehouseId).ToList();
                        else if (data.Mayoreo)
                            Articles = _IComboBox.GetArticleForCustomerMay(CustomerId, WarehouseId).ToList();
                    }
                    else
                    {
                        if (FreePrice && !Mayoreo)
                            Articles = GetArticles(WarehouseId).ToList();
                        else if (Mayoreo)
                            Articles = _IComboBox.GetArticleForCustomerMay(CustomerId, WarehouseId).ToList();
                        else
                            Articles = _IComboBox.GetArticleForCustomer(CustomerId, WarehouseId).ToList();

                    }
                }
                else
                {
                    Articles = _ArticleRepository
                    .FindBy(a =>
                         a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 2)
                        && a.Active &&
                        a.Cat_ThirdGroupId_FK == null).Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Code + " | " + a.Name  }).ToList(); 
                }

                if (data.Company.CompanySystemAlteration.OVWhitServices)
                {
                    var services = _ArticleRepository
                        .FindBy(a =>
                             a.Cat_CompanyId_FK == CurrentCompanyId
                            && a.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 4)
                            && a.Active).Select(a => new SelectListItem { Value = a.Id.ToString(), Text =  a.Code + " | "+  a.Name}).ToList();

                    Articles.AddRange(services);
                }

                List<GenericCatalogVM> vmShipto = new List<GenericCatalogVM>();
                foreach (var item in data.CustomerShipTo)
                    vmShipto.Add(new GenericCatalogVM(item));


                return Json(
                                new
                                {
                                    Currency = data.Cat_CurrencyId_FK,
                                    CreditDays = data.Cat_PaymentTermsId_FK,
                                    DaysPayment_Client = data.PaymentTerms.Days,
                                    Incoterm = data.Cat_IncotermId_FK,
                                    data.Foreign,
                                    ShipTo= vmShipto,
                                    Articles,                                    
                                    data.Suspended,
                                    data.SuspendedOVRequerid,
                                    FreePrice,
                                    Sales= GetSalesForCustomer(CustomerId,WarehouseId),
                                    data.CreditLimit,
                                    data.CreditLimitValue,
                                    data.CreditUsed,
                                    SellerManager= data.Admin_UserManagerId_FK,
                                    ManifiestoDiscount=(data.CustomerDiscount.Count>0)
                                }
                            );
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetCustomerPaytermDetail(int FolioPurchase)
        {
            try
            {
                var customer = _SaleRepository.GetSingle(a => a.Folio == FolioPurchase);
                if (customer != null)
                    return Json(customer.Cat_CurrencyId_FK);
                else
                    return Json(0);
            }
            catch
            {
                return Json(0);
            }

        }

        [HttpPost]
        public ActionResult GetCustomerCurrencyValues(int idCurrency)
        {
            try
            {
                var Currency = _CurrencyRepository.GetCurrencyValues(idCurrency);
                return (Currency == null ? Json(0) : Json(Currency));
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetPaymentTerms(int idPaymentTerms)
        {
            try
            {
                var PaymentTerms = _PaymentTermsRepository.GetSingle(a => a.Id == idPaymentTerms);
                return (PaymentTerms == null ? Json(0) : Json(PaymentTerms.Days));
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult IncotermShipto(int IdIncoterm)
        {
            try
            {
                var shipto = _Incoterm.GetSingle(a => a.Id == IdIncoterm).ShipTo;
                return Json(shipto);
            }
            catch
            {
                return Json(0);
            }

        }

        [HttpPost]
        public ActionResult CompanyAddress(int CompanyId)
        {
            try
            {
                String Address = _Company.GetSingle(a => a.Id == CompanyId).FullAddres;
                if (Address != null)
                    return Json(Address);
            }
            catch
            {
                return Json(0);
            }
            return Json(0);

        }


        [OutputCache(Duration = 60, VaryByParam = "ItemId", Location = OutputCacheLocation.Server)]
        public ActionResult GetUnitMeasurementConversions(int ItemId)
        {
            var ItemData = _ArticleRepository.FindBy(a => a.Id == ItemId && a.Active && a.Cat_CompanyId_FK == CurrentCompanyId)
                                             .AsNoTracking()
                                             .FirstOrDefault();

            if (ItemData == null)
                return Json(0);

            return Json(_IComboBox.GetConversionsUnitMeasurement(ItemId,ItemData.Cat_UnitOfMeasureId_FK,true));
        }



        public ActionResult GetUM_Convert_UnitOfMeasureId_FK(int UMConversionId)
        {
            var item = _UnitOfMeasureConversionRepository
                       .GetSingle(a => a.Id == UMConversionId && a.Active);

            if (item == null)
                return Json(0);

            return Json(new
            {
                item.Id,
                item.UM_Convert_UnitOfMeasureId_FK,
                item.UM_Base_UnitOfMeasureId_FK
                
            });
        }

        public ActionResult GetStockWarehouse(int WarehouseId, int ItemId)
        {
            var items = _WarehouseItemRepository
                .FindBy(a => a.Cat_ArticleId_FK == ItemId
                             && a.Active
                             && a.WHS_WarehouseId_FK == WarehouseId && a.Warehouse.Cat_CompanyId_FK==CurrentCompanyId)
                .AsNoTracking()
                .ToList();

            var saleItemsReserved = _SaleItemRepository.FindBy(a => a.Sale.WHS_WarehouseId_FK == WarehouseId &&
                                                                    a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4) &&
                                                                    a.Cat_ArticleId_FK == ItemId
                                                                )
                                                        .Select(a => new { a.Quantity, a.QuantityPickingList })
                                                        .ToList();

            decimal QtyItemReservedSale = 0, boxAveragePromedio=0;

            if (saleItemsReserved != null && saleItemsReserved.Count>0)
            {
                QtyItemReservedSale = saleItemsReserved.Sum(a => a.Quantity - a.QuantityPickingList);
            }

            //.Sum(a => a.Quantity - a.QuantityPickingList);


            decimal totalLibrasGlobal = 0;
            decimal totalCajasEquivalentesGlobal = 0;
            var dataArticel = _ArticleRepository
                .GetSingle(x => x.Id == ItemId && x.Active);

            bool IsService = dataArticel.ArticleTypeProduct.Any(x => x.Sys_TypeProductId_FK == 4);
            

            if (!items.Any())
                return Json(
                    new { 
                        totalLbs = 0, 
                        totalCases = 0 ,
                        _UM = dataArticel.Cat_UnitOfMeasureId_FK,
                        IsSerice = IsService,
                        boxAverageWeight= (dataArticel.ArtForBox??0)
                    }, JsonRequestBehavior.AllowGet);

          
           
            decimal sumaBoxAverageWeight = 0;
            int totalBoxAverageCount = 0;

            foreach (var wi in items)
            {
                var lotItemsValidos = wi.Warehouse_Lot
                    .SelectMany(l => l.Warehouse_LotItem)
                    .Where(li =>
                        li.BoxAverangeWeight.HasValue &&
                        li.BoxAverangeWeight > 0 &&
                        !li.Finished)
                    .ToList();

                if (!lotItemsValidos.Any())
                    continue;

                foreach (var li in lotItemsValidos)
                {
                    totalLibrasGlobal += li.CurrentQuantity;

                    
                    sumaBoxAverageWeight += li.BoxAverangeWeight.Value;
                    totalBoxAverageCount++;
                }
            }

            
             boxAveragePromedio =
                totalBoxAverageCount > 0
                    ? sumaBoxAverageWeight / totalBoxAverageCount
                    : 0;
            //se descuenta de los vendidos
            totalLibrasGlobal -= QtyItemReservedSale;

            if (boxAveragePromedio > 0)
            {
                totalCajasEquivalentesGlobal =
                    decimal.Round(
                        totalLibrasGlobal / boxAveragePromedio,
                        0,
                        MidpointRounding.AwayFromZero
                    );
            }else
                boxAveragePromedio= dataArticel.ArtForBox ?? 0; 

            return Json(new
            {
                totalLbs = totalLibrasGlobal,
                totalCases = (int)totalCajasEquivalentesGlobal,
                boxAverageWeight = boxAveragePromedio, 
                _UM = dataArticel.Cat_UnitOfMeasureId_FK,
                IsSerice= dataArticel.Serialized
            }, JsonRequestBehavior.AllowGet);
        }




        [HttpPost]
        public ActionResult GetLastCustomerRequestCost(int Id_article, int Id_UnitMeasure, int Id_currency, int Id_Customer)
        {
            ICollection<SaleItemVM> articles = new List<SaleItemVM>();

            try
            {
                bool Ultimaenta = false;
                var Articulo =_ArticleRepository.GetSingle(a => a.Id == Id_article);
                // var conversion = _UnitOfMeasureConversion.GetSingle(a => a.Id == Id_UnitMeasure);
                //decimal EquivalenteConvercion = Convert.ToDecimal(conversion.Equivalent);

                decimal Conversion = 0;

                decimal Currency = _CurrencyRepository.GetSingle(a => a.Id == Id_currency).ExchangeRate;
                decimal ValorMOneda = 0;
                decimal UltimoCosto = 0;
                decimal precio = 0;
                decimal CantidadVendida = 0;
                decimal UMVendida = 0;
                ///descomentar para que funcione ultimo costo
                ///
                var UltimoRegistro = _SaleItemRepository.FindBy(a =>
                                                                               a.Cat_ArticleId_FK == Id_article &&
                                                                               a.Sale.Cat_CustomerId_FK == Id_Customer &&
                                                                               a.Sale.SA_StatusId_FK == 2)
                                                                               .OrderByDescending(a => a.Created_Date)
                                                                               .FirstOrDefault();
                if (UltimoRegistro != null)
                {
                    Conversion = _UnitOfMeasureConversionRepository.FindBy(a =>
                                                                        a.UM_Base_UnitOfMeasureId_FK == Id_UnitMeasure &&
                                                                        a.UM_Convert_UnitOfMeasureId_FK == UltimoRegistro.Cat_UnitOfMeasureId_FK
                                                                  ).FirstOrDefault().Equivalent;
                }

                if (UltimoRegistro != null)
                {
                    ValorMOneda = UltimoRegistro.Sale.Currency.ExchangeRate;
                    UltimoCosto = UltimoRegistro.UnitPrice;
                    precio = UltimoRegistro.UnitPrice;
                    Ultimaenta = true;
                    CantidadVendida = UltimoRegistro.Quantity;
                    UMVendida = UltimoRegistro.Cat_UnitOfMeasureId_FK;
                }

                articles.Add(
                    new SaleItemVM(
                          Articulo
                        , Conversion
                        , UltimoCosto
                        , ValorMOneda
                        , Currency
                        , Ultimaenta
                        , CantidadVendida
                        , UMVendida
                        ));


                

                return Json(articles);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetCodeArticle(int Id)
        {
            try
            {
                var Code = _ArticleRepository.GetSingle(a => a.Id == Id).Code;
                if (Code == null)
                    return Json(0);

                return Json(Code);

            }
            catch { return Json(0); }

        }
     
        [HttpPost]
        public ActionResult GetArticlesForCompanyWarehouse(int CustomerId, int WarehouseId)
        {
            try
            {
                var Articles = _IComboBox.GetArticleForCustomer(CustomerId, WarehouseId);// GetArticlesForCompanyWarehouse(true,true,); 
                
                if (Articles != null)
                    return Json(Articles);

            }
            catch { return Json(0); }
            return Json(0);
        }

        [HttpPost]
        public ActionResult GetCustomerImmex(int Id)
        {
            try
            {
                var data = _CustomerShipTo.GetSingle(a => a.Id == Id);

                if (data == null)
                    return Json(0);

                if (data.TypeOperationId == 1 || data.Customer.Foreign)
                    return Json(true);
                else
                    return Json(false);
                
            }
            catch 
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetDiscountByCustomerPlaceShipto(int CustomerShiptoId)
        {
        
            try
            {
                var shiptoData = _CustomerShipTo.GetSingle(a => a.Id == CustomerShiptoId);
                if (shiptoData == null)
                    return Json(0);

                if (shiptoData.PlaceShipto == null)
                    return Json(1);

                List<SaleManifiestoDiscountVM> LstDiscounts = new List<SaleManifiestoDiscountVM>();


                _CustomerDiscountItemsRepository.FindBy(a => a.CustomerDiscount.Cat_CustomerId_FK == shiptoData.Cat_CustomerId_FK &&
                                                        a.CustomerDiscount.ApplyTo == shiptoData.PlaceShipto
                                                        ).ToList()
                                                        .ForEach(discount => LstDiscounts.Add(new SaleManifiestoDiscountVM(discount)));

                var vm = new SaleVM
                {
                    Lst_ManifiestoDiscountsVM = LstDiscounts
                };
                ViewBag.ManifiestoDiscounts = _IComboBox.GetDiscounts(CurrentCompanyId, true);
                ViewBag.Action = "Create";
                return PartialView("pvDiscountListTBody", vm);
            }
            catch 
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult SaleCancel(int Id, string Comments)
        {

           

            try
            {
                var data = _SaleRepository.GetSingle(a =>
                                                 a.Id == Id &&
                                                (a.SA_StatusId_FK == 1 ||
                                                 a.SA_StatusId_FK == 2 ||
                                                 a.SA_StatusId_FK == 3 ||

                                                 a.SA_StatusId_FK == 8 //se cancelan suspendidas
                                                 ) &&
                                                 a.SaleItem.Any(b => b.PlanningHead.Count() == 0)
                                                   );


               
               
               
                


                if (data == null)
                    return Json(0);


           


                SaleVM vm = new SaleVM(data,_CurrencyRepository.GetExchangeRateOfCurrency(), "");

               

                data.Cancelled_Admin_UserId_FK = CurrentUserId;
                data.Cancelled_Comments = Comments;
                data.Cancelled_Date = DateTime.Now;
                data.SA_StatusId_FK = 7;

                if (data.Customer.CreditLimit && vm.StatusId != 3 && vm.StatusId != 1)
                {
                    data.Customer.CreditUsed -= (vm.SaleItemVM.Sum(a => a.SubTotal) * vm.ExchangeRate).Value;

                    if (data.Customer.CreditUsed < 0)
                        data.Customer.CreditUsed = 0;

                    //if (data.Customer.Suspended)
                    //        data.Customer.Suspended = data.Customer.CreditLimitValue <= data.Customer.CreditUsed; 

                    _CustomerRepository.Edit(data.Customer);
                }

                #region ReferencePO
                if (data.OrderReference)
                {
                    var PurchaseOrder_Data = _PurchaseOrderRepository.GetSingle(s => s.Id == data.PursherOrderId_FK && s.Sys_PurchaseStatusId_FK == 24, i => i.Quotation.RequisitionItem.Select(s2 => s2.Requisition));
                    if (PurchaseOrder_Data != null)
                    {
                        PurchaseOrder_Data.Quotation.RequisitionItem.FirstOrDefault().Requisition.SA_SaleId_FK = null;
                        PurchaseOrder_Data.Quotation.RequisitionItem.FirstOrDefault().Requisition.OrderReference = false;
                        data.OrderReference = false;
                        data.PursherOrderId_FK = null;
                        _PurchaseOrderRepository.Edit(PurchaseOrder_Data);
                    }
               
                 
                }
                #endregion

                _SaleRepository.Edit(data);
                _unitOfWork.Commit();

                return Json(1);

            }
            catch
            {

                return Json(0);
            }
        }
        #endregion

        #region Sale Project

        [HttpPost]
        public ActionResult GetCustomerDefaults(int Customer)
        {
            try
            {
                var _Customer = _CustomerRepository.FindBy(a => a.Id == Customer).FirstOrDefault();
                if (_Customer == null)
                    return Json(0);

                ICollection<SelectListItem> ShipTo = new List<SelectListItem>();
                foreach (var item in _Customer.CustomerShipTo)
                    ShipTo.Add(new SelectListItem()
                    {
                        Text = item.Name
                        ,Value = item.Id.ToString()
                    });

                var IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                return Json(new
                {
                    PaymentTerms = _Customer.Cat_PaymentTermsId_FK
                    ,Currency = _Customer.Cat_CurrencyId_FK
                    ,Incoterm = _Customer.Cat_IncotermId_FK
                    ,_Customer.Foreign
                    ,ShipTo
                    ,IVA = _Customer.Foreign ? 0 : IVA
                    ,_Customer.Suspended
                    ,_Customer.SuspendedOVRequerid
                });;
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult SaveConcept(int SaleId ,int Index, string Name, string Description)
        {
            try
            {
                var Sale = _SaleRepository.GetSingle(a => a.Id == SaleId);
                if (Sale == null || Sale.SA_StatusId_FK != 0)
                    return Json(0);

                Sale_ProjectConcept NewConcept = new Sale_ProjectConcept();
                NewConcept.AddProjectConcept(SaleId ,Index, Name, Description, CurrentUserId, true);
                _Sale_ProjectConceptRepository.Add(NewConcept);

                _unitOfWork.Commit();

                var Concepts = Concept(Sale.Id);

                return Json(new { Sale.Id, Concepts });
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult DeleteConcept(int SaleId, int ConceptId)
        {
            try
            {
                var _Concept = _Sale_ProjectConceptRepository.GetSingle(a => a.SA_SaleId_FK == SaleId && a.Id == ConceptId);
                if (_Concept == null || _Concept.Sale.SA_StatusId_FK != 0)
                    return Json(0);

                if (_Sale_ProjectConceptItemRepository.FindBy(a => a.SA_ProjectConcepId_FK == _Concept.Id).Any())
                    return Json(2);

                _Sale_ProjectConceptRepository.Delete(_Concept);

                _unitOfWork.Commit();

                var Concepts = Concept(SaleId);

                return Json(new { Id = 1, Concepts });
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult AuthorizeInternalSaleProject(int SaleId)
        {
            ViewBag.ActionMenuUrl = "/Sales/Sale/Index";
            ViewBag.ActionMenuOperation = "Write";

            SaleProjectVM vm = new SaleProjectVM();
            try
            {
                var Sale = _SaleRepository.FindBy(a => a.Id == SaleId).FirstOrDefault();
                if (Sale == null || Sale.SA_StatusId_FK != 0 || Sale.Sys_TypeSaleId_FK != 2)
                    return Json(0);

                //bool Admin = false;
                //if (User.IsInRole("Ventas_Autorizacion") || User.IsInRole("Admin"))
                //    Admin = true;

                if (!Sale.Sale_ProjectConcept.Any(a => a.Sale_ProjectConceptItem.Any()))
                    return Json(2);

                Sale.SA_StatusId_FK = 1;
                Sale.Modified_User = CurrentUserId;
                Sale.Modified_Date = DateTime.Now;

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult CloseSaleProject(int SaleId)
        {
            try
            {
                var Sale = _SaleRepository.GetSingle(a => a.Id == SaleId);
                if (Sale == null || Sale.SA_StatusId_FK == 3 || Sale.SA_StatusId_FK == 6)
                    return Json(0);

                Sale.Close = true;
                Sale.SA_StatusId_FK = 6;
                Sale.Modified_User = CurrentUserId;
                Sale.Modified_Date = DateTime.Now;

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetItemsPerWarehouse( int WarehouseId)
        {
            try
            {
                return Json(GetArticles(WarehouseId));
            }
            catch 
            {

                return Json(0);
            }

        }
        [HttpPost]
        public ActionResult GetUM_DefaultArticle(int ArticleId)
        {
            try
            {
                var dataArticke = _ArticleRepository.FindBy(a => a.Id == ArticleId);

                if (dataArticke == null)
                    return Json(0);

                return Json(new {UM_Id= dataArticke.FirstOrDefault().Cat_UnitOfMeasureId_FK, dataArticke.FirstOrDefault().AverageCost });
            }
            catch 
            {
                return Json(0);
            }

        }
        #endregion

        #region Internal Order

        [HttpPost]
        public ActionResult GetInternalOrderArticles(int? CustomerId, int WarehouseId)
        {
            try
            {
                List<int> TP = new List<int>();
                TP.Add(2);
                TP.Add(3);
                if (CustomerId == null)
                    return Json(GetArticles(WarehouseId));
                else
                    return Json(_IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TP,true));
            }
            catch { return Json(0); }
        }

        #endregion

        public ActionResult GetPOForProvider(int ProviderId, int Id )
        {
            try
            {
                var Sale = _SaleRepository.GetSingle(s => s.Id==Id);
                return Json(CbmPOForProvider(ProviderId, Sale ==null?null:Sale.PursherOrderId_FK));

            }
            catch
            {

                return Json(0);
            }
        }
        private IEnumerable<SelectListItem> CbmPOForProvider(int ProviderId, int? Id)
        {

            //string ParameterMonth = _ParameterRepository.GetParameter("Sales", "MaximumMonthsToBringSales");

            //int MaximonMonts = ParameterMonth == "" || ParameterMonth == null ? 2 : int.Parse(ParameterMonth);
            //DateTime DateStart = DateTime.Now.AddMonths(-24);


            List<PurchaseOrder> Sales = _PurchaseOrderRepository.GetAll().Where(a =>
                                                    (a.PurchaseOrderItem.Any(s=> s.ReceptionItem.Count!=0) ||
                                                    a.PurchaseOrderItem.Any(s=> s.ReceptionItem.Sum(s2=> s2.Warehouse_LotItem.CurrentQuantity + s2.Warehouse_LotItem.Warehouse_Reserved.Quantity) != 0) ||
                                                    a.PurchaseOrderItem.Any(s => s.ReceptionItem.Sum(s2 => s2.Warehouse_LotItem.Warehouse_LotItem_Children.Sum(s3=> s3.CurrentQuantity + s3.Warehouse_Reserved.Quantity)) != 0)
                                                    )&& 
                                                    a.Cat_ProviderId_FK == ProviderId &&
                                                    a.Sale.Where(w=> w.SA_StatusId_FK != 7).Count() == 0 && 
                                                    (a.Sys_PurchaseStatusId_FK == 24 )).Include(i=>i.Company.CompanyStartFolio).ToList();

            if(Id != null)
             Sales.Add(_PurchaseOrderRepository.GetSingle(a => a.Id == Id));


            foreach (var item in Sales)
                if (item != null)
                {
                    yield return new SelectListItem { Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixPurchaseOrder, item.Folio), Value = item.Id.ToString() };
                }



        }

        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            try
            {
                return Json(_IComboBox.GetState(country, true));
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult GetCityForState(int state)
        {
            try
            {
                return Json(_IComboBox.GetCity(state, true));
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult UpdateCreditLimitAllCustomers()
        {
            try
            {
                var SalesData = _SaleRepository.FindBy(a =>
                                                            a.SA_StatusId_FK == 1 &&
                                                            a.Sys_TypeSaleId_FK == 1 &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Customer.CreditLimit 
                                                        ).ToList(); 

                var ER_USD = _CurrencyRepository.GetSingle(a => a.Id == 2).ExchangeRate;




                foreach (var sale in SalesData)
                {
                    
                    decimal TotalSales = 0, TotalInvoiced = 0, CreditLimit=sale.Customer.CreditLimitValue;
                   
                    if (sale.Customer.Sale != null)
                        TotalSales = sale.Customer.Sale.Where(a => a.SA_StatusId_FK == 2).Sum(b => b.SaleItem.Sum(x => (x.UnitPrice * x.Quantity) * x.Sale.ExchangeRate));
                    
                    if(sale.Customer.CFDI_Invoice!=null)
                        TotalInvoiced = sale.Customer.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 2 || a.InvoiceStatusId_FK == 6)).Sum(a => a.ToPay * a.ExchangeRate);

                    decimal CreditUsed = (TotalSales + TotalInvoiced);
                    decimal Total = (sale.SaleItem.Sum(a => a.Quantity * a.UnitPrice)*sale.Currency.ExchangeRate)/ER_USD;
                    if ((CreditLimit < (CreditUsed + Total)) && !sale.AutCreditLimit)
                    {
                        sale.AutCreditLimit = true;
                        _SaleRepository.Edit(sale);
                        _unitOfWork.Commit();
                    }
                    else
                    {
                        if((CreditLimit>(CreditUsed+Total)) && sale.AutCreditLimit)
                        {
                            sale.AutCreditLimit = false;
                            _SaleRepository.Edit(sale);
                            _unitOfWork.Commit();
                        }
                    }

                }

                return Json(1);
            }
            catch (Exception e)
            {
                return Json(0);
                
            }
        }

        /// <summary>
        /// Get Price and images 
        /// </summary>
        /// <param name="ArticleId"></param>
        /// <param name="CustomerId"></param>
        /// <param name="CurrencyId"></param>
        /// <returns></returns>
        [OutputCache(Duration = 60, VaryByParam = "ArticleId;CustomerId;CurrencyId", Location = OutputCacheLocation.Server)]
        public ActionResult GetPriceArticle(int ArticleId, int CustomerId, int CurrencyId)
        {
            try
            {
                var ArticlePriceRepository =
                    _ArticlePriceRepository.FindBy(
                                                    a => a.Cat_ArticleId_FK == ArticleId &&
                                                    a.ArticleCustomer.Any(b => b.Cat_CustomerId_FK == CustomerId)
                                                    ).FirstOrDefault();

                var ArticleImages = _ArticleRepository.GetSingle(a => a.Id == ArticleId && a.Cat_CompanyId_FK == CurrentCompanyId);
                List<string> Lst_Images = new List<string>();


                if (ArticleImages != null && ArticleImages.ArticleImage != null)
                {
                    string PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", ArticleId.ToString());

                    foreach (var img in ArticleImages.ArticleImage.Where(a => a.Active))
                        Lst_Images.Add(Path.Combine(PathFiles, img.NameFile));
                }


                bool FreePrice = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.FreePrice;

                if (ArticlePriceRepository == null && !FreePrice)
                    return Json(0);


                decimal Price = 0;

                if (ArticlePriceRepository != null)
                {
                    decimal ExchangeRateLast = ArticlePriceRepository.Currency.ExchangeRate;
                    decimal PriceDefault = ArticlePriceRepository.Price.Value;
                    decimal Currency = _CurrencyRepository.FindBy(a => a.Id == CurrencyId && a.Active).FirstOrDefault().ExchangeRate;
                    Price = (PriceDefault * ExchangeRateLast) / Currency;
                }
                int Sys_TypeTaxeInItem = ArticleImages.Sys_TypeTaxeId_FK == null ? -1 : ArticleImages.Sys_TypeTaxeId_FK.Value;

                if (_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo)
                {
                    if (_CustomerRepository.GetSingle(s => s.Id == CustomerId, i => i.PriceList).Mayoreo)
                    Price = _CustomerRepository.GetSingle(s => s.Id == CustomerId, i => i.PriceList).PriceList.PriceListItems.Where(w => w.Cat_ItemId_FK == ArticleId).FirstOrDefault().Price;
                }



                return Json(new { Price, FreePrice, ArticleImages = Lst_Images, Sys_TypeTaxeInItem, Gift = ArticleImages.Gift });
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetSalesOrder(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {   
                List<int> SAlesStatusValid = new List<int>
                {
                    (int)EnumSaleStatus.Autorizado,
                    (int)EnumSaleStatus.PickingParcial,
                    (int)EnumSaleStatus.PickingFinalizado

                };
                var Data = _SaleRepository.FindBy(a =>
                     (a.Folio + "").Contains(search) &&
                     SAlesStatusValid.Contains(a.Sys_TypeSaleId_FK)&&
                     a.Cat_CompanyId_FK==CurrentCompanyId
                    ).AsNoTracking()
                    .Take(50)
                    .ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale, s.Folio)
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

        [HttpPost]
        public JsonResult FinishSalesOrder(int SaleOrderId)
        {
            var saleItem = _SaleRepository.FindBy(a => a.Id == SaleOrderId &&
                                          a.SA_StatusId_FK == 4 &&//4= pircking parcial
                                          a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
            if (saleItem == null)
                return Json(0);

            saleItem.SA_StatusId_FK = 5;
            saleItem.Modified_Date = DateTime.Now;
            saleItem.Modified_User = CurrentUserId;

            _SaleRepository.Edit(saleItem);
            _unitOfWork.Commit();

            return Json(1);
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> GetArticles(int WHS_WarehouseId)
        {


            var Articles = _WarehouseItemRepository
                .FindBy(a =>
                        a.WHS_WarehouseId_FK == WHS_WarehouseId &&
                        a.Article.Active &&
                        a.Article.ArticleTypeProduct
                        .Any(
                                b => b.Sys_TypeProductId_FK == 2 ||
                                b.Sys_TypeProductId_FK == 3 ||
                                b.Sys_TypeProductId_FK == 7)).ToList() ;



            foreach (var item in Articles)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Article.Code, item.Article.Name)
                    ,
                    Value = item.Cat_ArticleId_FK.ToString()
                };
            }

        }
        private IEnumerable<SelectListItem> CmbAuthorize
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Authorize, Value = true.ToString() };
                yield return new SelectListItem { Text = Resource.Reject, Value = false.ToString() };
            }
        }

        private IEnumerable<SelectListItem> CmbStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.Authorized, Value = 2.ToString() };
                yield return new SelectListItem { Text = Resource.Rejected ,Value = 3.ToString()};
                yield return new SelectListItem { Text = Resource.PickingList + " " + Resource.Partial, Value = 4.ToString() };
                yield return new SelectListItem { Text = Resource.PickingList + " " + Resource.End, Value = 5.ToString() };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = 7.ToString() };
                yield return new SelectListItem { Text = Resource.Suspended, Value = 8.ToString() };
            }
        }

        private IEnumerable<SelectListItem> CmbTypeSale
        {
            get
            {
                yield return new SelectListItem { Text = Resource.SaleOrder, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.Project, Value = 2.ToString() };
                yield return new SelectListItem { Text = Resource.StockOrder, Value = 3.ToString() };
                yield return new SelectListItem { Text = Resource.ExitNote, Value = 4.ToString() };
            }
        }

        private IEnumerable<SelectListItem> Concept(int SaleId)
        {
            var Concepts = _Sale_ProjectConceptRepository.FindBy(a => a.SA_SaleId_FK == SaleId);

            foreach (var item in Concepts)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}. {1}", item.Index, item.Name)
                    ,Value = item.Id.ToString()
                };
            }
        }

      
        public string StatusText(int? StatusId, EnumTypeSales TypeSaleId)
        {
            switch (StatusId)
            {
                case 0:
                    return Resource.Created;
                case 1:
                    if (TypeSaleId == EnumTypeSales.PedidoArticulo || TypeSaleId == EnumTypeSales.OrdenStock || TypeSaleId==EnumTypeSales.ManifiestoSalida)
                        return Resource.Created;
                    else
                        return Resource.InternalAuthorization;
                case 2:
                    return Resource.Authorized;
                case 3:
                    return Resource.Rejected;
                case 4:
                    return string.Format("{0} {1}", Resource.PickingList, Resource.Partial);
                case 5:
                    return string.Format("{0} {1}", Resource.PickingList, Resource.End);
                case 6:
                    return Resource.Closed;
                case 7:
                    return Resource.Cancelled;
                default:
                   return "N/A";

            }
        }

        /// <summary>
        /// DataTable to Excel
        /// </summary>
        /// <param name="data" Datos a importar</param>
        /// <param name="isColumnWritten">DataTable se importara nombres de la columna</param>
        /// <param name="sheetName">El nombre de la hoja de Excel que se importará.</param>
        /// <param name="fileName">path with name file</param>
        /// <returns>Número de filas de datos importados (incluida la fila con el nombre de la columna)</returns>
        public FileContentResult DataTableToExcel(DataTable data, string sheetName, bool isColumnWritten, string fileName)
        {
            try
            {

                XSSFWorkbook workbook1 = new XSSFWorkbook();
                ISheet sheet = workbook1.CreateSheet(sheetName);

                ///style
                var titleFont = workbook1.CreateFont();
                titleFont.Boldweight = (short)FontBoldWeight.Bold;
                titleFont.FontHeightInPoints = 12;
                titleFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                var titleStyle = workbook1.CreateCellStyle();
                titleStyle.SetFont(titleFont);


                int count;
                int j;
                if (isColumnWritten == true)
                {
                    IRow row = sheet.CreateRow(0);

                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        row.CreateCell(j).SetCellValue(data.Columns[j].ColumnName);
                        row.Cells[j].CellStyle = titleStyle;
                    }
                    count = 1;
                }
                else
                {
                    count = 0;
                }

                int i;
                for (i = 0; i < data.Rows.Count; ++i)
                {
                    IRow row = sheet.CreateRow(count);
                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        row.CreateCell(j).SetCellValue(data.Rows[i][j].ToString());

                        //var cell=row.CreateCell(j);//.SetCellValue(data.Rows[i][j].ToString());
                        //var o = data.Rows[i];
                        //cell.SetCellValue(o.GetType().GetType())

                        /*
                          var cell = row.CreateCell(j);
                        var o = items[i];
                        cell.SetCellValue(o.GetType().GetProperty(columns[j]).GetValue(o, null).ToString());
                         */
                    }
                    ++count;
                }

                var stream = new MemoryStream();
                workbook1.Write(stream);
                byte[] fileBytes = stream.ToArray();
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception e)
            {
                return null;
            }
        }

        private IEnumerable<SelectListItem> GetSalesForCustomer(int CustomerId, int WarehouseId)
        {
            string ParameterMonth = _ParameterRepository.GetParameter("Sales", "MaximumMonthsToBringSales");

            int MaximonMonts = ParameterMonth == "" || ParameterMonth == null ? 2 : int.Parse(ParameterMonth);
            DateTime DateStart = DateTime.Now.AddMonths(-MaximonMonts);


            var Sales = _SaleRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                    a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                                                    a.Cat_CustomerId_FK == CustomerId &&
                                                    a.WHS_WarehouseId_FK == WarehouseId &&
                                                    (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4 || a.SA_StatusId_FK == 5 || a.SA_StatusId_FK == 6)
                                                    );



            foreach (var item in Sales)
                yield return new SelectListItem { Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio), Value = item.Id.ToString() };

        }

        private IEnumerable<SelectListItem> GetUserByRole()
        {

           
                var data = _User.FindBy(a => 
                                            a.UserRole.Any(b => b.Role.Name == "Ventas" || b.Role.Name == "Vendedor" || b.Role.Name== "Ventas_Autorizacion") && 
                                            a.Locked != true && 
                                            a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId)
                                        ).ToList();

                foreach (var item in data)
                    yield return new SelectListItem { Text = item.FullName, Value = item.Id.ToString() };

            
        }

        private NotificationTemplate GetTemplate(string TemplaName)
        {
            try
            {
                return _TemplateRepository.GetSingle(a => a.TemplateName == TemplaName);
            }
            catch { return null; }
        }

        private void GetViewbags(CompanySystemAlteration companySystem)
        {
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = companySystem.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true);
            
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.PaymentTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.TaxIVA = _ParameterRepository.GetParameter("Admin", "IVA");

            //ViewBag.CustomerSuspended = User.IsInRole("Cliente_Suspendido") ;
            ViewBag.ZeroRateCompany = companySystem.ZeroRate;
            ViewBag.CounterSale = companySystem.CounterSale;
            //ViewBag.Sellers = GetUserByRole();
            ViewBag.Sellers = _IComboBox.GetUserByRole(CurrentCompanyId);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();

            ViewBag.TypeOperation = _IComboBox.GetTypeOperation(true);
            ViewBag.LegendInvoice = _IComboBox.GetLegendForInvoice(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.SAT_WayTopay = _IComboBox.GetWayToPay(true);
            ViewBag.SAt_Paymethod = _IComboBox.GetPaymentMethod(true);
            ViewBag.SAT_UseCfdi = _IComboBox.GetUsoCFDI(true);
            ViewBag.SAT_TAxRegime = _IComboBox.GetSatTaxRegime(true);
            ViewBag.CompanyManifiesto = companySystem.IsManifiesto;
            ViewBag.Customer = InEnglish
                               ? _IComboBox.GetCustomer(CurrentCompanyId, true)
                               : companySystem.Mayoreo
                               ? _IComboBox.GetCustomerMay(CurrentCompanyId, true)
                               : _IComboBox.GetCustomer(CurrentCompanyId, true);

            ViewBag.ManifiestoDiscounts = _IComboBox.GetDiscounts(CurrentCompanyId,true);

           
            ViewBag.InEnglish = InEnglish;
            ViewBag.OverSelling = companySystem.OversellingWarning;

            ViewBag.SOItemDuplicate = companySystem.SOItemDuplicate;


            ViewBag.ManageCases = companySystem.RequiredBoxesAtRecepcion;

            ViewBag.DateConfig = false;

            if (User.IsInRole("DateConfig"))
                ViewBag.DateConfig = true;

        }

        #endregion

        #region NetSuit 
        [HttpPost]
        public ActionResult SyncDataNetSuit()
        {
            try
            {
                NetsuitSync NS = new NetsuitSync(); 
                NS.SyncData(CurrentCompanyId,CurrentUserId);
                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        } 
        #endregion





        #region Calendar

        public ActionResult Calendar()
        {
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeLogistic = _IComboBox.GetTypeLogistic();
            ViewBag.PurchaseOrder = _IComboBox.GetPOLogistic(CurrentCompanyId, false);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Is_Admin =  User.IsInRole("Admin") || User.IsInRole("Ventas");
            ViewBag.User = _IComboBox.GetUserByCompanyAndRol(CurrentCompanyId, 4012).ToList();
            ViewBag.Status = _IComboBox.GetLogisticStatus();
            ViewBag.Logistic = _IComboBox.GetTypeLogistic();
            ViewBag.Country = _IComboBox.GetCountry(true);

            DateTime today = DateTime.Now;

    
            int daysToMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime mondayOfWeek = today.AddDays(-daysToMonday);

            ViewBag.StartDateE = mondayOfWeek;
            try
            {

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            ViewBag.ActionMenuUrl = "/Sales/Sale/Calendar";
            ViewBag.ActionMenuOperation = "Detail";
            return View();
        }


        [HttpPost]
        public ActionResult GetData(DateTime DateWeek
           )
        {


            DateTime StartDate = DateWeek.AddMonths(-12);
            List<CalendarVM> CalendarDate = new List<CalendarVM>();
            try
            {
                


                var Data = _SaleRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                && ( (w.CommitmentDate >= StartDate)

                ) && (w.SA_StatusId_FK != 7)

                ).ToList();
                    foreach (var r in Data)
                    {
                    CalendarDate.Add(new CalendarVM(r,true));
                   
                }
                        


              




            }
            catch
            {

            }
            return Json(CalendarDate);
        }



        #endregion

        


    }
}