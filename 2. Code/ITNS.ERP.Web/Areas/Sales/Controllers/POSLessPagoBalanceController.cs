using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Admin.CI;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Customer;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sales.POS.LessPagoBalance;
using ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSLessPagoBalanceController : BaseController
    {
        private readonly IEntityBaseRepository<SA_POSLessPagoBalance> _SA_POSLessPagoBalanceRepository;
        private readonly IEntityBaseRepository<SA_POSLessPagoBalanceItems> _SA_POSLessPagoBalanceItemsRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<Model.SA_POSCreditPayJoy> _SA_POSCreditPayJoyRepository;
        private readonly IEntityBaseRepository<Model.WarehouseFinancial> _WarehouseFinancialRepository;
        private readonly IEntityBaseRepository<Model.ValueTaxes> _ValueTaxesParameter;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        protected readonly IComboBox _IComboBox;
        private readonly IStampedServices _IStampedServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;

        public POSLessPagoBalanceController(
            IEntityBaseRepository<SA_POSLessPagoBalance> SA_POSLessPagoBalanceRepository,
            IEntityBaseRepository<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItemsRepository,
            IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository,
            IEntityBaseRepository<CFDI_Invoice> InvoiceRepository,
            IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository,
            IEntityBaseRepository<Model.SA_POS> SA_POSRepository,
            IEntityBaseRepository<Model.SA_POSCreditPayJoy> SA_POSCreditPayJoyRepository,
            IEntityBaseRepository<Model.WarehouseFinancial> WarehouseFinancialRepository,
            IEntityBaseRepository<Model.ValueTaxes> ValueTaxesParameter,
            IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<Parameter> ParameterRepository,
            IStampedServices IStampedServices,
            PolicyService IPolicyService,
            IEntityBaseRepository<WarehouseItem> WarehouseItemRepository,
            IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository,
            IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository,
            IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository,
            IEntityBaseRepository<Article> ArticleRepository,
            IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository,
            IEntityBaseRepository<Model.Type> TypeRepository,
            IEntityBaseRepository<Class> ClassRepository,
            IEntityBaseRepository<SubGroup> SubGroupRepository,
            IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository,
            IEntityBaseRepository<Customer> CustomerRepository,
            IEntityBaseRepository<Company> CompanyRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SA_POSLessPagoBalanceRepository = SA_POSLessPagoBalanceRepository;
            _SA_POSLessPagoBalanceItemsRepository = SA_POSLessPagoBalanceItemsRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _SA_POSRepository = SA_POSRepository;
            _SA_POSCreditPayJoyRepository = SA_POSCreditPayJoyRepository;
            _IComboBox = IComboBox;
            _WarehouseFinancialRepository = WarehouseFinancialRepository;
            _ValueTaxesParameter = ValueTaxesParameter;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _WarehouseRepository = WarehouseRepository;
            _ParameterRepository = ParameterRepository;
            _IStampedServices = IStampedServices;
            _IPolicyService = IPolicyService;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _ArticleRepository = ArticleRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _SubGroupRepository = SubGroupRepository;

            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;

            _CustomerRepository = CustomerRepository;
            _CompanyRepository = CompanyRepository;
        }

        // GET: Sales/POSLessPagoBalance
        public ActionResult Index()
        {
            DateTime DateStart = DateTime.Now.AddDays(-5);
            DateTime DateEnd = DateTime.Now;

            var ItemData = _SA_POSLessPagoBalanceRepository.GetLessPagoBalances(CurrentCompanyId, DateStart, DateEnd, null);



            List<LessPagoBalanceVM> Lst_LessPago = new List<LessPagoBalanceVM>();
            foreach (var item in ItemData)
                Lst_LessPago.Add(new LessPagoBalanceBuilder(item).Build());

            ViewBag.UserDelete = (User.IsInRole("MesaControlPJDelete") || User.IsInRole("Admin"));
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Lst_LessPago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd)
        {


            var ItemData = _SA_POSLessPagoBalanceRepository.GetLessPagoBalances(CurrentCompanyId, DateStart, DateEnd, null);



            List<LessPagoBalanceVM> Lst_LessPago = new List<LessPagoBalanceVM>();
            foreach (var item in ItemData)
                Lst_LessPago.Add(new LessPagoBalanceBuilder(item).Build());

            ViewBag.UserDelete = (User.IsInRole("MesaControlPJDelete") || User.IsInRole("Admin"));
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Lst_LessPago);
        }
        public ActionResult Create()
        {

            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} (LessPago)", Resource.NewOperationsFile);
            var vm = new LessPagoBalanceVM
            {
                Action = "Create",
                TrasanccionDate = DateTime.Now.AddDays(-1),
            };
            GetViewbags();

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LessPagoBalanceVM vm)
        {

            string FileExtension = "";

            if (vm.FileUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(vm.FileUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }


            if (vm.TrasanccionDate == null)
                ModelState.AddModelError("TrasanccionDate", Resource.Required);

            if (!ModelState.IsValid)
            {
                vm.FileUploadName = "";
                goto _return;
            }
            ISheet sheet_Trasaccions = (FileExtension == ".xls" ?
                                         new HSSFWorkbook(vm.FileUpload.InputStream).GetSheetAt(0) :
                                         new XSSFWorkbook(vm.FileUpload.InputStream).GetSheetAt(0));


            List<LessPagoBalanceItemsVM> LessPagoItems = new List<LessPagoBalanceItemsVM>();
            // Fila 0 = encabezados
            for (int i = 1; i <= sheet_Trasaccions.LastRowNum; i++)
            {
                IRow row = sheet_Trasaccions.GetRow(i);

                if (row == null) continue;

                bool filaVacia = true;
                foreach (var c in row.Cells)
                {
                    if (c != null && c.CellType != CellType.Blank && !string.IsNullOrWhiteSpace(c.ToString()))
                    {
                        filaVacia = false;
                        break;
                    }
                }
                if (filaVacia) continue;

                string IMEI = Utilities.ValidateTextCellNPOI(row.GetCell(19)).Trim();
                if (string.IsNullOrWhiteSpace(IMEI))
                    continue;

                string DeviceId = Utilities.ValidateTextCellNPOI(row.GetCell(5));




                var item = new LessPagoBalanceItemsVM
                {
                    IdMiembro = Utilities.ValidateTextCellNPOI(row.GetCell(0)),
                    NombreDelCliente = Utilities.ValidateTextCellNPOI(row.GetCell(1)),
                    NumeroDePedido = Utilities.ValidateTextCellNPOI(row.GetCell(2)),
                    NumeroDeTelefonoAntiguo = Utilities.ValidateTextCellNPOI(row.GetCell(3)),
                    NumeroDeTelefonoActual = Utilities.ValidateTextCellNPOI(row.GetCell(4)),
                    IdDispositivo = DeviceId,
                    ModeloDeCelular = Utilities.ValidateTextCellNPOI(row.GetCell(6)),
                    PrecioConIva = Utilities.GetDecimalCellNPOI(row.GetCell(7)),
                    PagoInicial = Utilities.GetDecimalCellNPOI(row.GetCell(8)),
                    MontoFinanciado = Utilities.GetDecimalCellNPOI(row.GetCell(9)),
                    PlazosPagados = Utilities.GetIntCellNPOI(row.GetCell(10)),
                    MontoPagado = Utilities.GetDecimalCellNPOI(row.GetCell(11)),
                    Remanente = Utilities.GetDecimalCellNPOI(row.GetCell(12)),
                    MontoTotalDeLaDeuda = Utilities.GetDecimalCellNPOI(row.GetCell(13)),
                    PlanDePagos = Utilities.GetIntCellNPOI(row.GetCell(14)),
                    EstaVencido = Utilities.GetBoolCellNPOI(row.GetCell(15)),
                    MetodoDeFinanciamiento = Utilities.ValidateTextCellNPOI(row.GetCell(16)),
                    FechaPagoMasReciente = Utilities.ValidateTextCellNPOI(row.GetCell(17)),

                    FechaDeCompra = Utilities.GetDateTimeCellNPOI(row.GetCell(18)),
                    Imei = IMEI,//Utilities.ValidateTextCellNPOI(row.GetCell(18)),
                    Tienda = Utilities.ValidateTextCellNPOI(row.GetCell(20)),
                    Vendedor = Utilities.ValidateTextCellNPOI(row.GetCell(21)),
                    Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.Created,
                };

                LessPagoItems.Add(item);
            }

            if (!LessPagoItems.Any())
                goto _return;

            using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
            {



                Model.SA_POSLessPagoBalance newBalance = new SA_POSLessPagoBalance
                {
                    Cat_CompanyId_FK = CurrentCompanyId,
                    Folio = _SA_POSLessPagoBalanceRepository.NextFolio(CurrentCompanyId),
                    TrasanccionDate = vm.TrasanccionDate.Value,
                    MetodoFinanciamiento = LessPagoItems.FirstOrDefault().MetodoDeFinanciamiento == "Financiado por Lespago" ? LessPagoMetodoFinanciamiento.FinanciadoPorLessPago : LessPagoMetodoFinanciamiento.FinanciadoPorMiTienda,
                    Status = PayJoyBalanceStatus.Creado,
                    QuantityDevices = LessPagoItems.Where(a => !string.IsNullOrWhiteSpace(a.Imei)).Count(),
                    TotalTickets = LessPagoItems.Where(a => !string.IsNullOrWhiteSpace(a.Imei)).Sum(a => a.PrecioConIva),
                    //TotalFactura = 
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                };

                decimal TotalFactura = 0;
                switch (newBalance.MetodoFinanciamiento)
                {
                    case LessPagoMetodoFinanciamiento.FinanciadoPorMiTienda:
                        TotalFactura = LessPagoItems.Where(a => !string.IsNullOrWhiteSpace(a.Imei))
                                                    .Sum(a => a.MontoFinanciado);
                        break;
                    case LessPagoMetodoFinanciamiento.FinanciadoPorLessPago:
                        TotalFactura = LessPagoItems.Where(a => !string.IsNullOrWhiteSpace(a.Imei))
                            .Sum(a => a.PrecioConIva);
                        break;
                }
                newBalance.TotalFactura = TotalFactura;

                _SA_POSLessPagoBalanceRepository.Add(newBalance);
                _unitOfWork.Commit();

                ICollection<SA_POSLessPagoBalanceItems> items = new List<SA_POSLessPagoBalanceItems>();

                var ItemsWithStatus = SyncCreate(LessPagoItems);

                items = ItemsWithStatus.Select(a => new Model.SA_POSLessPagoBalanceItems()
                {
                    SA_POSLessPagoBalanceId_FK = newBalance.Id,
                    IdMiembro = a.IdMiembro,
                    NombreDelCliente = a.NombreDelCliente,
                    NumeroDePedido = a.NumeroDePedido,
                    NumeroDeTelefonoAntiguo = a.NumeroDeTelefonoAntiguo,
                    NumeroDeTelefonoActual = a.NumeroDeTelefonoActual,
                    IdDispositivo = a.IdDispositivo,
                    ModeloDeCelular = a.ModeloDeCelular,
                    PrecioConIva = a.PrecioConIva,
                    PagoInicial = a.PagoInicial,
                    MontoFinanciado = a.MontoFinanciado,
                    PlazosPagados = a.PlazosPagados,
                    MontoPagado = a.MontoPagado,
                    Remanente = a.Remanente,
                    MontoTotalDeLaDeuda = a.MontoTotalDeLaDeuda,
                    PlanDePagos = a.PlanDePagos,
                    EstaVencido = a.EstaVencido,
                    MetodoDeFinanciamiento = a.MetodoDeFinanciamiento,
                    FechaDeCompra = a.FechaDeCompra,
                    Imei = a.Imei,
                    Tienda = a.Tienda,
                    Vendedor = a.Vendedor,
                    Status = a.Status,
                    Created_User = CurrentUserId,
                    Created_Date = DateTime.Now,
                    SA_POSId_FK = a.TicketId,
                    SA_POSItemId_FK = a.SA_POSItemId,
                    Cat_ItemId_FK = a.Cat_ItemId,
                    WHS_BranchOfficeId_FK = a.BranchOfficeId,
                    DeviceFoundIn_WHS_BranchId_FK = a.DeviceFoundIn_WHS_BranchId,
                }).ToList();

                var Balance = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == newBalance.Id)
                                                              .FirstOrDefault();
                Balance.Status = items.All(a => a.Status == PayJoyBalanceItemStatus.Reconciled) ?
                                        PayJoyBalanceStatus.Conciliado : PayJoyBalanceStatus.Conciliando;


                _SA_POSLessPagoBalanceItemsRepository.AddRange(items);
                _SA_POSLessPagoBalanceRepository.Edit(Balance);
                _unitOfWork.Commit();

                Scope.Complete();
            }
            return RedirectToAction("Index");

        _return:
            ViewBag.Action = "Create";
            GetViewbags();
            ViewBag.Title = string.Format("{0} (LessPago)", Resource.NewOperationsFile);
            return View();
        }

        public ActionResult Detail(int Id)
        {
            var LessPagoData = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                              .AsNoTracking()
                              .FirstOrDefault();


            if (LessPagoData == null)
                return RedirectToAction("Index");


            var _LessPagoBalanceItems = _SA_POSLessPagoBalanceItemsRepository.FindBy(a => a.SA_POSLessPagoBalanceId_FK == Id)
                 .Include(a => a.SA_POS)
                 .Include(a => a.Article)
                 .Include(a => a.Warehouse)
                 .Include(a => a.DeviceFound_Warehouse)
                 .AsNoTracking()
                 .ToList();


            var vm = new LessPagoBalanceBuilder(LessPagoData)
                                            .AddItems(_LessPagoBalanceItems)
                                            .Build();

            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} (LessPago)", Resource.Detail);
            GetViewbags();
            return View("Create", vm);
        }

        public ActionResult ConciliationBitByBit(int Id)
        {

            var LessPagoData = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                              .AsNoTracking()
                              .FirstOrDefault();


            if (LessPagoData == null)
                return RedirectToAction("Index");


            var _LessPagoBalanceItems = _SA_POSLessPagoBalanceItemsRepository.FindBy(a => a.SA_POSLessPagoBalanceId_FK == Id)
                 .Include(a => a.SA_POS)
                 .Include(a => a.Article)
                 .Include(a => a.Warehouse)
                 .Include(a => a.DeviceFound_Warehouse)
                 .AsNoTracking()
                 .ToList();


            var vm = new LessPagoBalanceBuilder(LessPagoData)
                                            .AddItems(_LessPagoBalanceItems)
                                            .Build();




            ViewBag.Action = "ConciliationBitByBit";
            ViewBag.Title = string.Format("{0}", Resource.ConciliationBitByBit);
            GetViewbags();

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConciliationBitByBit(LessPagoBalanceVM vm)
        {
      
            var ItemsToProcess = vm.Items.Where(a => a.ToProcess).ToList();

            if (ItemsToProcess == null || ItemsToProcess.Count == 0)
                goto _return;

            List<SA_POS> LstNewPos = new List<SA_POS>();

            var retailPayjoyData = _RetailTypeSaleRepository.GetSingle(a => a.FinancialCompanyData ==
                                                                            Model.System.enums.Retail.FinancialCompanies.LessPago ||
                                                                            a.FinancialCompanyData==Model.System.enums.Retail.FinancialCompanies.Otros);
            int RetailPaymentMethodId = retailPayjoyData.RetailTypeSalePaymentMethods.FirstOrDefault().RetailPaymentMethodId_FK;


            string ItemDefaultPJCode = "LP_Item_Default";
            var PJ_DefaultItemId = _ArticleRepository.GetSingle(a => a.Code == ItemDefaultPJCode && a.Cat_CompanyId_FK == CurrentCompanyId)?.Id;
            var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;


            try
            {

                if (PJ_DefaultItemId == null)
                {
                    ArticleVM ItemVM = new ArticleVM
                    {
                        Code = ItemDefaultPJCode,
                        Name = "Equipo Default LessPago",
                        Description = "Equipo default para generar tickets no existentes o no localizados en la mesa de contral de LessPago",
                        UnitOfMeasureId = _UnitOfMeasureRepository.GetSingle(a => a.CodeSat == "H87").Id,
                        AverageCost = 1,
                        Active = true,
                        Expire = false,
                        Serialized = true,
                        Lot = true,
                        Inventory = true,
                        IsAsset = false,
                        Gift = false,
                        LotProvider = false,
                        Packaging = false,
                        SAT_ProdServ_Key = "43191600",
                        SAT_ProdServ_KeyDescription = "Partes o accesorios de dispositivos de comunicación personal",
                        SafetyStock = false,
                        TypeProduct = 2,//producto terminado
                        Sys_TypeTaxeId = 2,//ImpuestoIncluido
                        TypeId = _TypeRepository.FindBy(a => a.Active && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id,
                        ClassId = _ClassRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active).Id,
                        SubgroupId = _SubGroupRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active).Id,


                    };

                    Article NewItem = new Article();
                    NewItem.UpdateArticle(ItemVM, CurrentCompanyId, CurrentUserId, true);
                    _ArticleRepository.Add(NewItem);
                    _unitOfWork.Commit();
                    PJ_DefaultItemId = NewItem.Id;

                }

                bool AnyError = false;
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    foreach (var ItemGroupByBranch in ItemsToProcess.GroupBy(a => a.BranchOfficeId).ToList())
                    {
                        double NextFolioByItem = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, ItemGroupByBranch.Key.Value);


                        var CustomerBybranch = _WarehouseRepository.GetSingle(a => a.Id == ItemGroupByBranch.Key);
                        var BranchDataLocal = ItemsToProcess.Where(a => a.BranchOfficeId == ItemGroupByBranch.Key).FirstOrDefault();

                        Customer CustomerData = new Customer();
                        string MerchantName = BranchDataLocal.Tienda.Replace(" ", "");
                        string CustomerEmail = string.Format("{0}@erpazul.com", MerchantName);
                        CustomerData = _CustomerRepository.GetSingle(a => a.Email == CustomerEmail);


                        int? Cat_ProspectId = null;
                        if (CustomerData == null)
                        {
                            ProspectVM prospectVM = new ProspectVM
                            {
                                Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString(),
                                Name = BranchDataLocal.Tienda,
                                Street = CustomerBybranch.Street,
                                OutdoorNumber = CustomerBybranch.OutdoorNumber,
                                ReferenceStreet = CustomerBybranch.ReferenceStreet,
                                Colony = CustomerBybranch.Colony,
                                PostalCode = CustomerBybranch.PostalCode.ToString(),
                                PhoneNumber = CustomerBybranch.PhoneNumber,
                                Active = true,
                                Contact_Name = "N/A",
                                Email = CustomerEmail,
                                Foreign = false,
                                AutomaticInvoice = false,
                                HideInPOS = true,
                                BranchId = CustomerBybranch.Id,
                            };

                            Customer NewProspect = new Customer();
                            NewProspect.UpdateProspect(prospectVM, CurrentUserId, true, CurrentCompanyId, true);
                            _CustomerRepository.Add(NewProspect);
                            _unitOfWork.Commit();
                            Cat_ProspectId = NewProspect.Id;

                        }
                        else
                        {
                            Cat_ProspectId = CustomerData.Id;
                        }




                        foreach (var item in ItemsToProcess.Where(a => a.BranchOfficeId == ItemGroupByBranch.Key))
                        {


                            var PJItem = _SA_POSLessPagoBalanceItemsRepository.GetSingle(a => a.Id == item.Id &&
                                                                                                a.SA_POSLessPagoBalanceId_FK == vm.Id &&
                                                                                                a.WHS_BranchOfficeId_FK == item.BranchOfficeId &&
                                                                                               (a.Status == PayJoyBalanceItemStatus.WithoutTicket ||
                                                                                                a.Status == PayJoyBalanceItemStatus.NoFound ||
                                                                                                a.Status == PayJoyBalanceItemStatus.ToAdjust));



                            if (PJItem == null)
                                continue;


                            POSVM NewPosVM = new POSVM
                            {
                                Folio = NextFolioByItem.ToString(),
                                BranchOfficeId = item.BranchOfficeId,
                                Cat_ProspectId = Cat_ProspectId,
                                RetailTypeSaleId = retailPayjoyData.Id,
                                Cat_CustomerId = retailPayjoyData.Cat_CustomerId_Fk,
                                RequireInvoice = false,
                                RequireInsurance = false,
                                Comments = "Este ticket se genero de manera automatica desde la mesa de control LessPago",
                                TypeSaleItsAPayment = false,
                                TypeSaleItsALayaway = false
                            };


                            int WHS_LotItemId = 0;
                            decimal Price = 0, SpecificCost = 0, NewAverageCost = 0;

                            switch (PJItem.Status)
                            {
                                case PayJoyBalanceItemStatus.WithoutTicket:
                                    //solo generar ticket Imei ya existe en el inventario
                                    var ItemByIMEI = _Warehouse_LotItemRepository.GetSingle(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == item.BranchOfficeId &&
                                                                       a.Warehouse_Lot.WarehouseItem.Article.Serialized &&
                                                                       a.NoSerie.Contains(PJItem.Imei) && a.Finished == false && a.CurrentQuantity > 0
                                                                       );

                                    if (ItemByIMEI != null)
                                    {
                                        Price = PJItem.PrecioConIva;
                                        WHS_LotItemId = ItemByIMEI.Id;
                                    }
                                    else
                                    {
                                        PJItem.Status = PayJoyBalanceItemStatus.ErrorLot;
                                        PJItem.Modified_Date = DateTime.Now;
                                        PJItem.Modified_User = CurrentUserId;
                                        _SA_POSLessPagoBalanceItemsRepository.Edit(PJItem);
                                        
                                        continue;

                                    }


                                    break;
                                case PayJoyBalanceItemStatus.NoFound:
                                case PayJoyBalanceItemStatus.ToAdjust:

                                    int NewLotItemId = 0;
                                    List<CI_InventoryVM> lst_dataCI = new List<CI_InventoryVM>();
                                    Model.Article Article = _ArticleRepository.GetSingle(a => a.Id == PJ_DefaultItemId);
                                    int Folio = _Warehouse_LotItemRepository.NextFolio();
                                    int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);
                                    var item_CI = new CI_InventoryVM()
                                    {
                                        Index = 1,
                                        Article = Article,
                                        Lot = NextLot,
                                        Quantity = 1,
                                        UnitCost = (PJItem.Status == PayJoyBalanceItemStatus.NoFound ? item.PrecioConIva - 100 : item.PrecioConIva),
                                        Shelf = "H",
                                        // ExpirationDate = ExpirationDate,
                                        NoSerie = PJItem.Imei,

                                    };

                                    SpecificCost = item_CI.UnitCost;
                                    #region WarehouseItem

                                    var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == item.BranchOfficeId && a.Cat_ArticleId_FK == item_CI.Article.Id);
                                    if (WarehouseItem == null)
                                    {
                                        WarehouseItem = new WarehouseItem()
                                        {
                                            WHS_WarehouseId_FK = item.BranchOfficeId.Value,
                                            Cat_ArticleId_FK = item_CI.Article.Id,
                                            Quantity = item_CI.Quantity,
                                            Active = true,
                                            Created_User = CurrentUserId,
                                            Created_Date = DateTime.Now,
                                        };

                                        _WarehouseItemRepository.Add(WarehouseItem);

                                        _unitOfWork.Commit();
                                    }
                                    else
                                    {
                                        var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
                                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                    }
                                    #endregion

                                    #region Lot an LotItem

                                    Warehouse_Lot NewLot = new Warehouse_Lot()
                                    {
                                        WHS_WarehouseItemId_FK = WarehouseItem.Id,
                                        Lot = item_CI.Lot,
                                        TemporaryImport = false,
                                        UnitCost = item_CI.UnitCost,
                                        IntegratedCost = true,
                                        Created_User = CurrentUserId,
                                        Created_Date = DateTime.Now,
                                    };

                                    Warehouse_LotItem NewLotItem = new Warehouse_LotItem()
                                    {
                                        WHS_WarehouseLotId_FK = NewLot.Id,
                                        Folio = Folio,
                                        Quantity = item_CI.Quantity,
                                        CurrentQuantity = item_CI.Quantity,
                                        ExpireDate = item_CI.ExpirationDate,
                                        Shelf = item_CI.Shelf,
                                        Finished = false,
                                        Created_User = CurrentUserId,
                                        Created_Date = DateTime.Now,
                                        NoSerie = item_CI.NoSerie,
                                    };

                                    NewLot.Warehouse_LotItem.Add(NewLotItem);
                                    _Warehouse_LotRepository.Add(NewLot);

                                    _unitOfWork.Commit();
                                    NewLotItemId = NewLotItem.Id;
                                    #endregion

                                    #region AverageCosts

                                    decimal CurrentAverageCost = item_CI.Article.AverageCost;

                                    decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                        .FindBy(a =>
                                            a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item_CI.Article.Id
                                            && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                            && a.Warehouse_Lot.IntegratedCost == true
                                        )
                                        .Select(a => a.CurrentQuantity)
                                        .DefaultIfEmpty(0)
                                        .Sum();

                                    decimal Reserved = _Warehouse_ReservedRepository
                                        .FindBy(a =>
                                            a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item_CI.Article.Id
                                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                            && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                        )
                                        .Select(a => a.Quantity)
                                        .DefaultIfEmpty(0)
                                        .Sum();

                                    decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - item_CI.Quantity;
                                    decimal CurrentCallAverageCost = item_CI.Article.AverageCost * RealAllCurrentQuantity;

                                    decimal AverageCost1 = item_CI.UnitCost * item_CI.Quantity;

                                    NewAverageCost = (AverageCost1 + CurrentCallAverageCost) / (RealAllCurrentQuantity + item_CI.Quantity);

                                    item_CI.Article.AverageCost = NewAverageCost;
                                    item_CI.Article.Modified_User = CurrentUserId;
                                    item_CI.Article.Modified_Date = DateTime.Now;

                                    _ArticleRepository.Edit(item_CI.Article);

                                    #endregion

                                    #region Historical

                                    var GeneralQuantity = WarehouseItem.Quantity - item_CI.Quantity;
                                    Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                    NewHistorical.AddWarehouseHistorical(NewLotItem, 12, 0, 0, item_CI.Quantity, true, CurrentUserId, 0, GeneralQuantity, CurrentAverageCost, item_CI.Article.AverageCost);
                                    NewHistorical.Created_Date = DateTime.Now;

                                    _Warehouse_HistoricalRepository.Add(NewHistorical);

                                    _unitOfWork.Commit();

                                    #endregion

                                    WHS_LotItemId = NewLotItemId;


                                    //Price = PJItem.OwedByPayJoy - 100;


                                    break;
                            }


                            NewPosVM.PosItems = new List<POSItemsVM>
                        {
                            new POSItemsVM()
                            {
                                ItemId=PJ_DefaultItemId,//ItemByIMEI.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK,
                                Quantity=1,

                                Price=PJItem.PrecioConIva,
                                Subtotal=PJItem.PrecioConIva,
                                Gift=false,
                                AverageCost= NewAverageCost,
                                Lst_SA_POSItemsLot=new List<POSItemsLotVM>(){
                                    new POSItemsLotVM(){
                                        WHS_LotItemId=WHS_LotItemId,
                                        Quantity=1,
                                        SpecificCost=SpecificCost
                                    }
                                }
                            }
                        };


                            NewPosVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>
                            {
                                new POSPaymentsMethodVM {
                                    Cat_RetailPaymentMethodId=RetailPaymentMethodId,
                                    Cat_CurrencyId=1,//MXN
                                    Amount=PJItem.PrecioConIva,
                                    AmountMXN=PJItem.PrecioConIva,
                                }
                            };
                            NewPosVM.POSCreditPayJoyVM = new POSCreditPayJoyVM
                            {
                                Folio = "N/A",
                                DownPaymentAmount = PJItem.PagoInicial,
                                WeeklyAmount = 0,
                                TotalAmount = PJItem.PrecioConIva,
                                WeeksToSettlePayment = 0,
                                TAG = PJItem.IdDispositivo,
                                IMEI = PJItem.Imei,
                            };

                            NewPosVM.FinancialCompany = retailPayjoyData.FinancialCompanyData;
                            //NewPosVM.POSCreditPayJoyVM = new POSCreditPayJoyVM();
                            //NewPosVM.POSCreditPayJoyVM.Folio = "N/A";

                            SA_POS NewPOs = new SA_POS();
                                                      NewPOs.NewPOs(NewPosVM, CurrentUserId, true, CurrentCompanyId, "", POSType, false);
                            NewPOs.RetailCustomerTags = null;

                            NewPOs.Status = Model.System.enums.Retail.POSStatus.VentaCerrada;
                            LstNewPos.Add(NewPOs);

                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WHS_LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);

                          
                            Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - 1, CurrentUserId);
                            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - 1, CurrentUserId);
                            _Warehouse_LotItemRepository.Edit(Lots);

                            #region Historico

                            decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                            Warehouse_Historical historical = new Warehouse_Historical();
                            int TypeMovementId = 20;//POS
                            historical.AddWarehouseHistorical(Lots, TypeMovementId, NewPOs.Id, (Lots.CurrentQuantity + 1), 1, false, CurrentUserId, NewPOs.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity + 1, AverageCost, AverageCost, NewPOs.Folio);
                            _Warehouse_HistoricalRepository.Add(historical);

                            #endregion

                            NextFolioByItem++;

                        }

                        var Warehouse = _WarehouseRepository.GetSingle(a => a.Id == ItemGroupByBranch.Key.Value);
                        Warehouse.POS_NextFolio = NextFolioByItem;
                        _WarehouseRepository.Edit(Warehouse);

                    }


                    if (LstNewPos.Count > 0)
                    {
                        _SA_POSRepository.AddRange(LstNewPos);
                        _unitOfWork.Commit();
                        scope.Complete();

                    }
                    else
                    {
                        AnyError = true;
                    }


                }

                if (!AnyError)
                {
                    SyncReconcilie(vm.Id.Value);
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            _return:

            ViewBag.Action = "ConciliationBitByBit";
            ViewBag.Title = string.Format("{0}", Resource.ConciliationBitByBit);
            GetViewbags();

            return View("Create", vm);
        }
        public ActionResult ToInvoiceLessPagoBalance(int Id)
        {
            var LessPagoData = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == Id &&
                                                                       a.Cat_CompanyId_FK == CurrentCompanyId
                                                                       //&&
                                                                       //(a.Status== PayJoyBalanceStatus.Conciliando || a.Status==PayJoyBalanceStatus.FacturadoParcial)
                                                                       )

                             .AsNoTracking()
                             .FirstOrDefault();


            if (LessPagoData == null)
                return RedirectToAction("Index");


            var _LessPagoBalanceItems = _SA_POSLessPagoBalanceItemsRepository.FindBy(a => a.SA_POSLessPagoBalanceId_FK == Id)
                                                                             .Include(a => a.SA_POS)
                                                                             .Include(a => a.Article)
                                                                             .Include(a => a.Warehouse)
                                                                             .Include(a => a.DeviceFound_Warehouse)
                                                                             .AsNoTracking()
                                                                             .ToList();


            var vm = new LessPagoBalanceBuilder(LessPagoData)
                                            .AddItems(_LessPagoBalanceItems)
                                            .Build();


            ViewBag.Action = "ToInvoiceLessPagoBalance";
            ViewBag.Title = string.Format("{0} {1} (LessPago)", Resource.New2, Resource.Invoice);
            GetViewbags();
            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ToInvoiceLessPagoBalance(LessPagoBalanceVM vm)
        {

            if (vm.BranchOfficeId == null)
                ModelState.AddModelError("BranchOfficeId", Resource.Required);
            var BranchOffice = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId && 
            a.Cat_CompanyId_FK == CurrentCompanyId);

            if (BranchOffice.ValueTaxesId_Fk == null)
                ModelState.AddModelError("BranchOfficeId", "Esta sucursal no cuenta con una configuracion de impuesto");




            var retailPayjoyData = _RetailTypeSaleRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId && 
                                                                            a.IsTheSaleInSoriana == false &&
                                                                            (a.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.LessPago ||
                                                                            a.FinancialCompanyData==Model.System.enums.Retail.FinancialCompanies.Otros));

            if (retailPayjoyData == null)
                ModelState.AddModelError("", "NO hay un tipo de venta configurada con LessPago");

            var LessPagoData = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == vm.Id &&
                                                                    a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    a.CFDI_InvoiceId_FK==null &&
                                                                    (a.Status == PayJoyBalanceStatus.Conciliado || a.Status == PayJoyBalanceStatus.FacturadoParcial)
                                                                   )
                                                            .Include(a=>a.SA_POSLessPagoBalanceItems)
                                                            .Include(a=>a.SA_POSLessPagoBalanceItems.Select(b=>b.Article))
                                                            .Include(a=>a.SA_POSLessPagoBalanceItems.Select(b=>b.SA_POS))
                                                            .Include(a => a.SA_POSLessPagoBalanceItems.Select(c => c.SA_POS.SA_POSInvoice))
                                                            .Include(a => a.SA_POSLessPagoBalanceItems.Select(c => c.SA_POS.SA_POSInvoice.CFDI_Invoice))
                                                            .FirstOrDefault();

            if (LessPagoData == null)
                ModelState.AddModelError("", "error al Buscar los datos a facturar");

            if(LessPagoData.SA_POSLessPagoBalanceItems.Any(a=>a.SA_POS.Invoiced && a.SA_POS.SA_POSInvoice != null))
            {
                var posInvoiced = LessPagoData.SA_POSLessPagoBalanceItems.Where(a => a.SA_POS.Invoiced && a.SA_POS.SA_POSInvoice != null)
                                                                         .Select(a=>new { Ticket=a.SA_POS.Folio, InvoiceFolio= a.SA_POS.SA_POSInvoice.CFDI_Invoice.Folio});
                if (posInvoiced != null)
                {
                    foreach(var item in posInvoiced) {
                        ModelState.AddModelError("", $"Ticket: {item.Ticket} ya cuenta con una factura, factura: ${item.InvoiceFolio}");
                    }
                }
            }

            if (!ModelState.IsValid)
                goto _return;

            var BranchOfficeData = _WarehouseRepository.FindBy(a => a.Id == vm.BranchOfficeId).FirstOrDefault();

            if (LessPagoData.CFDI_InvoiceId_FK == null)
            {
            

                int? ResponseInvoiceId = NewInoice(LessPagoData, retailPayjoyData, BranchOfficeData);

                if (ResponseInvoiceId != null)
                {
                    var PayjoyItemsIds = LessPagoData.SA_POSLessPagoBalanceItems.Select(a => a.Id).ToList();
                    LessPagoData.CFDI_InvoiceId_FK = ResponseInvoiceId;

                    Dictionary<string, object> Pa = new Dictionary<string, object>
                            {
                                {"Status",  PayJoyBalanceItemStatus.Invoiced },
                                { "UserId", CurrentUserId },
                            };

                    string Query = string.Format("update Tb_SA_POSPayJoyBalanceItems set Status=@Status, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id IN ({0})", string.Join(", ", PayjoyItemsIds));
                    int RowAfect = _SA_POSRepository.ExecuteSqlCommand(Query, Pa);



                }

                LessPagoData.Status = PayJoyBalanceStatus.Facturado;
            }
            LessPagoData.Modified_Date = DateTime.Now;
            LessPagoData.Modified_User = CurrentUserId;

            _SA_POSLessPagoBalanceRepository.Edit(LessPagoData);
            _unitOfWork.Commit();

            if (LessPagoData.Status != PayJoyBalanceStatus.Facturado)
                goto _return;

            return RedirectToAction("Index");


        _return:
            ViewBag.Action = "ToInvoiceLessPagoBalance";
            ViewBag.Title = string.Format("{0} {1} (LessPago)", Resource.New2, Resource.Invoice);
            GetViewbags();
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int LessPagoBalanceId)
        {
            try
            {
                if (!User.IsInRole("MesaControlPJDelete") && !User.IsInRole("Admin"))
                    return Json(0);

                var data = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == LessPagoBalanceId &&
                                                                         a.Cat_CompanyId_FK == CurrentCompanyId)
                                                            .Include(a => a.SA_POSLessPagoBalanceItems)
                                                            .FirstOrDefault();

                if (data == null)
                    return Json(0);

                if (data.Status == PayJoyBalanceStatus.FacturadoParcial || data.Status == PayJoyBalanceStatus.Facturado)
                    return Json(1);

                _SA_POSLessPagoBalanceItemsRepository.RemoveRange(data.SA_POSLessPagoBalanceItems);
                _SA_POSLessPagoBalanceRepository.Delete(data);
                _unitOfWork.Commit();

                return Json(2);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        #region Ajax

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SyncConciliation(int LessPagoId, bool ReturnTBody = false)
        {

            try
            {
                SyncReconcilie(LessPagoId);
                if (ReturnTBody)
                {

                    var _LessPagoBalanceItems = _SA_POSLessPagoBalanceItemsRepository.FindBy(a => a.SA_POSLessPagoBalanceId_FK == LessPagoId)
                         .Include(a => a.SA_POS)
                         .Include(a => a.Article)
                         .Include(a => a.Warehouse)
                         .Include(a => a.DeviceFound_Warehouse)
                         .AsNoTracking()
                         .ToList();

                    var vm = new LessPagoBalanceBuilder()
                                           .AddItems(_LessPagoBalanceItems)
                                           .Build();
                    return PartialView("pvLPBalanceTbody", vm);
                }
                else
                    return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(int LessPagoBalanceId, PayJoyBalanceFiltersVM Filters)
        {

            LessPagoBalanceVM vm = new LessPagoBalanceVM();
            try
            {

                if (Filters.Status == null)
                    Filters.Status = new List<PayJoyBalanceItemStatus>();

                if (Filters.TransactionType == null)
                    Filters.TransactionType = new List<string>();

  


                var _LessPagoBalanceItems = _SA_POSLessPagoBalanceItemsRepository
                                    .FindBy(a => a.SA_POSLessPagoBalanceId_FK == LessPagoBalanceId &&
                                                a.SA_POSLessPagoBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                                                (Filters.BranchTypeId == null || a.Warehouse.Cat_BranchTypeId_FK == Filters.BranchTypeId) &&
                                                (Filters.Status.Count == 0 || Filters.Status.Contains(a.Status)) &&
                                                (Filters.BranchId == null || a.WHS_BranchOfficeId_FK == Filters.BranchId)
                                                )
                                     .Include(a => a.SA_POS)
                                     .Include(a => a.Article)
                                     .Include(a => a.Warehouse)
                                     .Include(a => a.DeviceFound_Warehouse)
                                     .AsNoTracking()
                                     .ToList();


               

                if (_LessPagoBalanceItems == null || _LessPagoBalanceItems.Count == 0)
                    goto _return;

                 vm = new LessPagoBalanceBuilder()
                                                         .AddItems(_LessPagoBalanceItems)
                                                         .Build();


            }
            catch (Exception e)
            {


            }
        _return:
            if (vm.Items.Count > 0)
                return PartialView("pvLPBalanceTbody", vm);
            else
                return Json(3);
        }

        #endregion
        #region Private
        private void GetViewbags()
        {
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.Status = GetStatus;
            ViewBag.TransactionType = GetTransactionType;
            //ViewBag.WarehousesCredencial = _IComboBox.GetWarehousCredencials(CurrentCompanyId);
            //2	SUCURSAL
            //5   ASOCIADO
            //6   ASOCIADO FACTURADO

            ///ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "2", });
            ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "1", "2" });

        }
        private IEnumerable<SelectListItem> GetStatus
        {
            get
            {
                yield return new SelectListItem { Text = string.Format("1 {0}", Resource.Created), Value = "1" };
                yield return new SelectListItem { Text = string.Format("2 {0}", Resource.Reconciled), Value = "2" };
                yield return new SelectListItem { Text = string.Format("3  {0} {1}", Resource.Difference, Resource.Price), Value = "3" };
                yield return new SelectListItem { Text = string.Format("4 {0} {1}", Resource.Without, Resource.Ticket), Value = "4" };
                yield return new SelectListItem { Text = "5 Por ajustar", Value = "5" };
                yield return new SelectListItem { Text = "6 No localizado", Value = "6" };
                yield return new SelectListItem { Text = "7 IMEI Otro almacen", Value = "7" };
                yield return new SelectListItem { Text = "8 Equipo sin factura", Value = "8" };
                yield return new SelectListItem { Text = "9 Suc sin credenciales", Value = "9" };
                yield return new SelectListItem { Text = "10 Facturado", Value = "10" };
            }
        }

        private IEnumerable<SelectListItem> GetTransactionType
        {
            get
            {
                yield return new SelectListItem { Text = "purchaseAmount", Value = "purchaseAmount" };
                yield return new SelectListItem { Text = "purchaseCommission", Value = "purchaseCommission" };
                yield return new SelectListItem { Text = "purchaseOutOfPocket", Value = "purchaseOutOfPocket" };
                yield return new SelectListItem { Text = "paymentAmount", Value = "paymentAmount" };
                yield return new SelectListItem { Text = "paymentCommission", Value = "paymentCommission" };
                yield return new SelectListItem { Text = "paymentCommissionRefund", Value = "paymentCommissionRefund" };
                yield return new SelectListItem { Text = "purchaseCommissionRefund", Value = "purchaseCommissionRefund" };
                yield return new SelectListItem { Text = "purchaseCommissionRefund", Value = "purchaseCommissionRefund" };


            }
        }
        private List<LessPagoBalanceItemsVM> SyncCreate(List<LessPagoBalanceItemsVM> LessPagoItems)
        {


            DateTime MaxDateFindInHsitoticLots = DateTime.Now.AddMonths(-6);

            DateTime DateStart = LessPagoItems.Min(a => a.FechaDeCompra);
            DateStart = DateStart.AddDays(-1);
            DateTime DateEnd = LessPagoItems.Max(a => a.FechaDeCompra);
            DateTime nextDay = DateEnd.AddDays(1);

            var Pos_LessPagoData = _SA_POSCreditPayJoyRepository.FindBy(a => a.SA_POS.Created_Date > DateStart &&
                                                a.SA_POS.Created_Date < nextDay &&
                                                (a.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.LessPago ||
                                                a.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.Otros
                                                ) &&
                                                a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId &&
                                                a.SA_POS.Invoiced != true &&
                                                a.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado &&
                                                a.SA_POS.Status != Model.System.enums.Retail.POSStatus.CanceladoParcial &&
                                                a.IMEI != ""
                                                ).Select(a => new
                                                {
                                                    a.SA_POSId_FK,
                                                    a.IMEI,
                                                    a.IMEI2,
                                                    ToTalSale = a.SA_POS.Total,
                                                    a.CreaditAmount,
                                                    a.DownPaymentAmount,
                                                    SA_POSItemId = a.SA_POS.SA_POSItems.Where(b => b.Article.Serialized)
                                                                                      .Select(c => c.Id).FirstOrDefault(),
                                                    ItemId = a.SA_POS.SA_POSItems.Where(b => b.Article.Serialized)
                                                                                .Select(c => c.Cat_ItemId_FK).FirstOrDefault(),

                                                    FinancialKeys = a.SA_POS.Warehouse.WarehouseFinancial.Where(b => b.Retail_FinancialKeys.Financial == Model.System.enums.Retail.FinancialCompanies.LessPago &&
                                                                                                b.Retail_FinancialKeys.Active)
                                                    .Select(c => new
                                                    {
                                                        c.Retail_FinancialKeys.Credential,
                                                        c.Retail_FinancialKeys.CredentialId,
                                                        c.Retail_FinancialKeys.Financial
                                                    })

                                                }).ToList();


            var Keys = _WarehouseFinancialRepository.FindBy(a => a.Retail_FinancialKeys.Financial == Model.System.enums.Retail.FinancialCompanies.LessPago &&
                                                                 a.Retail_FinancialKeys.Cat_CompanyId_FK == CurrentCompanyId)
                                                    .AsNoTracking()
                                                    .ToList();




            var lesspagoByKeys = LessPagoItems.GroupBy(a => a.Tienda);

            foreach (var lessPagokey in lesspagoByKeys)
            {
                foreach (var item in LessPagoItems.Where(a => a.Tienda == lessPagokey.Key))
                {
                    var WhsKey = Keys.FirstOrDefault(a => a.Retail_FinancialKeys.Credential == item.Tienda);

                    if (WhsKey == null)
                    {
                        item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.BranchWithoutCredentials;
                        continue;
                    }



                    var LessPagoData = Pos_LessPagoData.Where(a => a.IMEI == item.Imei || a.IMEI2 == item.Imei)
                                                        .FirstOrDefault();

                    if (LessPagoData == null)
                    {
                        switch (WhsKey.Warehouse.BranchType.Code)
                        {
                            case "2":
                                item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.WithoutTicket;
                                break;
                            case "5":// AS Consignado
                                item.Status = PayJoyBalanceItemStatus.WithoutTicket;
                                var SerieExist = _Warehouse_LotItemRepository.GetSingle(a => a.NoSerie.Contains(item.Imei) &&
                                                                                          !a.Finished &&
                                                                                          a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);


                                if (SerieExist == null)
                                {

                                    bool InTransit = _Warehouse_ReservedRepository.FindBy(a => a.Warehouse_LotItem.NoSerie.Contains(item.Imei) &&
                                                                                              a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                              a.Quantity > 0
                                                                                           ).AsNoTracking()
                                                                                            .Any();

                                    item.Status = InTransit ? PayJoyBalanceItemStatus.InTransit : PayJoyBalanceItemStatus.NoFound;
                                    //item.Status = PayJoyBalanceItemStatus.NoFound;
                                }
                                else
                                {
                                    if (SerieExist.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WhsKey.WHS_WarehouseId_FK)
                                    {
                                        item.Status = PayJoyBalanceItemStatus.WithoutTicket;
                                    }
                                    else
                                    {
                                        item.Status = PayJoyBalanceItemStatus.InOtherWarehouse;
                                        item.DeviceFoundIn_WHS_BranchId = SerieExist.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
                                    }
                                }
                                break;
                            case "6":
                                var SerieExist_AF = _Warehouse_LotItemRepository.FindBy(a =>
                                                                                            (a.Created_Date > MaxDateFindInHsitoticLots || a.Modified_Date > MaxDateFindInHsitoticLots) &&
                                                                                            a.NoSerie.Contains(item.Imei)
                                                                                         ).ToList();


                                if (SerieExist_AF.Count() > 0)
                                {
                                    if (SerieExist_AF.Where(a => a.Finished == false).ToList().Count() > 0)//
                                    {
                                        item.Status = PayJoyBalanceItemStatus.DeviceWithOutInvoice;
                                    }
                                    else
                                    {
                                        //item.Status = PayJoyBalanceItemStatus.Reconciled;
                                        item.Status = PayJoyBalanceItemStatus.ToAdjust;

                                    }
                                }
                                else
                                {
                                    item.Status = PayJoyBalanceItemStatus.NoFound;
                                }

                                break;
                        }


                        continue;
                    }

                    item.DeviceFoundIn_WHS_BranchId = null;
                    item.BranchOfficeId = WhsKey.WHS_WarehouseId_FK;

                    if (!LessPagoData.FinancialKeys.Any())
                    {
                        item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.BranchWithoutCredentials;
                        continue;
                    }

                    item.TicketId = LessPagoData.SA_POSId_FK;
                    item.SA_POSItemId = LessPagoData.SA_POSItemId;
                    item.Cat_ItemId = LessPagoData.ItemId;

                    if (item.PrecioConIva != LessPagoData.ToTalSale)
                        item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.PriceDifference;
                    else
                    {

                        //if (item.PagoInicial != LessPagoData.DownPaymentAmount)
                        //{
                        //    item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.DownPaymentDifference;
                        //}
                        //else
                            item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.Reconciled;
                    }
                }
            }
            return LessPagoItems;

        }
        private void SyncReconcilie(int LessPagoId)
        {
            var LessPagoDataConciliation = _SA_POSLessPagoBalanceRepository.Any(a => a.Id == LessPagoId &&
                                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                            (a.Status == PayJoyBalanceStatus.Conciliando ||
                                                                            a.Status == PayJoyBalanceStatus.Creado));
                                                                

            if (LessPagoDataConciliation == false)
                return;


            var LessPagoItemsData = _SA_POSLessPagoBalanceItemsRepository.FindBy(a => a.SA_POSLessPagoBalanceId_FK == LessPagoId &&
                                                                                    a.Status != PayJoyBalanceItemStatus.Reconciled)
                                                                        .ToList();

            if (LessPagoItemsData == null || !LessPagoItemsData.Any())
                goto _return;



            DateTime MaxDateFindInHsitoticLots = DateTime.Now.AddMonths(-6);

            DateTime DateStart = LessPagoItemsData.Min(a => a.FechaDeCompra);
            DateStart = DateStart.AddDays(-1);
            DateTime DateEnd = DateTime.Now;//LessPagoItemsData.Max(a => a.FechaDeCompra);
            DateTime nextDay = DateEnd.AddDays(1);

            var Pos_LessPagoDatas = _SA_POSCreditPayJoyRepository.FindBy(a => a.SA_POS.Created_Date > DateStart &&
                                                a.SA_POS.Created_Date < nextDay &&
                                                (a.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.LessPago ||
                                                a.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.Otros
                                                ) &&
                                                a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId &&
                                                a.SA_POS.Invoiced != true &&
                                                a.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado &&
                                                a.SA_POS.Status != Model.System.enums.Retail.POSStatus.CanceladoParcial
                                                ).Select(a => new
                                                {
                                                    a.SA_POSId_FK,
                                                    a.IMEI,
                                                    a.IMEI2,
                                                    ToTalSale = a.SA_POS.Total,
                                                    a.CreaditAmount,
                                                    a.DownPaymentAmount,
                                                    SA_POSItemId = a.SA_POS.SA_POSItems.Where(b => b.Article.Serialized)
                                                                                      .Select(c => c.Id).FirstOrDefault(),
                                                    ItemId = a.SA_POS.SA_POSItems.Where(b => b.Article.Serialized)
                                                                                .Select(c => c.Cat_ItemId_FK).FirstOrDefault(),
                                                    FinancialKeys = a.SA_POS.Warehouse.WarehouseFinancial.Where(b => b.Retail_FinancialKeys.Financial == Model.System.enums.Retail.FinancialCompanies.LessPago &&
                                                                                                b.Retail_FinancialKeys.Active)
                                                    .Select(c => new
                                                    {
                                                        c.Retail_FinancialKeys.Credential,
                                                        c.Retail_FinancialKeys.CredentialId,
                                                        c.Retail_FinancialKeys.Financial
                                                    })

                                                }).ToList();


            var Keys = _WarehouseFinancialRepository.FindBy(a => a.Retail_FinancialKeys.Financial == Model.System.enums.Retail.FinancialCompanies.LessPago &&
                                                                 a.Retail_FinancialKeys.Cat_CompanyId_FK == CurrentCompanyId)
                                                    .AsNoTracking()
                                                    .ToList();




            var lesspagoByKeys = LessPagoItemsData.GroupBy(a => a.Tienda);

            foreach (var lessPagokey in lesspagoByKeys)
            {
                foreach (var item in LessPagoItemsData.Where(a => a.Tienda == lessPagokey.Key))
                {
                    item.Modified_Date = DateTime.Now;
                    item.Modified_User = CurrentUserId;


                   
                    var WhsKey = Keys.FirstOrDefault(a => a.Retail_FinancialKeys.Credential == item.Tienda);

                    if (WhsKey == null)
                    {
                        item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.BranchWithoutCredentials;

                        continue;
                    }

                    var Pos_LessPagoData = Pos_LessPagoDatas.FirstOrDefault(a => a.IMEI == item.Imei ||
                                                                            a.IMEI2 == item.Imei);
                    item.DeviceFoundIn_WHS_BranchId_FK = null;
                    item.WHS_BranchOfficeId_FK = WhsKey.WHS_WarehouseId_FK;

                    if (Pos_LessPagoData == null)
                    {
                        switch (WhsKey.Warehouse.BranchType.Code)
                        {
                            case "2":
                                item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.WithoutTicket;
                                break;
                            case "5":// AS Consignado
                                item.Status = PayJoyBalanceItemStatus.WithoutTicket;
                                var SerieExist = _Warehouse_LotItemRepository.GetSingle(a => a.NoSerie.Contains(item.Imei) &&
                                                                                          !a.Finished &&
                                                                                          a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);


                                if (SerieExist == null)
                                {

                                    bool InTransit = _Warehouse_ReservedRepository.Any(a => a.Warehouse_LotItem.NoSerie.Contains(item.Imei) &&
                                                                                              a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                              a.Quantity > 0
                                                                                           );

                                    item.Status = InTransit ? PayJoyBalanceItemStatus.InTransit : PayJoyBalanceItemStatus.NoFound;
                                    //item.Status = PayJoyBalanceItemStatus.NoFound;
                                }
                                else
                                {
                                    if (SerieExist.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WhsKey.WHS_WarehouseId_FK)
                                    {
                                        item.Status = PayJoyBalanceItemStatus.WithoutTicket;
                                    }
                                    else
                                    {
                                        item.Status = PayJoyBalanceItemStatus.InOtherWarehouse;
                                        item.DeviceFoundIn_WHS_BranchId_FK = SerieExist.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
                                    }
                                }
                                break;
                            case "6":
                                var SerieExist_AF = _Warehouse_LotItemRepository.FindBy(a =>
                                                                                            (a.Created_Date > MaxDateFindInHsitoticLots || a.Modified_Date > MaxDateFindInHsitoticLots) &&
                                                                                            a.NoSerie.Contains(item.Imei)
                                                                                         ).Select(a=> new { a.Finished, a.Serial, a.WHS_WarehouseLotId_FK, a.Created_Date, a.Modified_Date}) .ToList();


                                if (SerieExist_AF.Count() > 0)
                                {
                                    if (SerieExist_AF.Where(a => a.Finished == false).Count() > 0)//
                                    {
                                        item.Status = PayJoyBalanceItemStatus.DeviceWithOutInvoice;
                                    }
                                    else
                                    {
                                        item.Status = PayJoyBalanceItemStatus.ToAdjust;

                                    }
                                }
                                else
                                {
                                    item.Status = PayJoyBalanceItemStatus.NoFound;
                                }

                                break;
                        }


                        continue;
                    }

                    item.SA_POSId_FK = Pos_LessPagoData.SA_POSId_FK;
                    item.SA_POSItemId_FK = Pos_LessPagoData.SA_POSItemId;
                    item.Cat_ItemId_FK = Pos_LessPagoData.ItemId;
                    //if (!Pos_LessPagoData.FinancialKeys.Any())
                    //{
                    //    item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.BranchWithoutCredentials;
                    //    continue;
                    //}


                    if (item.PrecioConIva != Pos_LessPagoData.ToTalSale)
                        item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.PriceDifference;
                    else
                    {
                        //if (item.PagoInicial != Pos_LessPagoData.DownPaymentAmount)
                        //{
                        //    item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.DownPaymentDifference;
                        //}
                        //else
                            item.Status = Model.System.enums.Sales.POS.PayJoyBalanceItemStatus.Reconciled;

                    }


                }

            }



            _unitOfWork.Commit();


            _return:
            var _LessPagoDataConciliation = _SA_POSLessPagoBalanceRepository.FindBy(a => a.Id == LessPagoId &&
                                                                           a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                           (a.Status == PayJoyBalanceStatus.Conciliando ||
                                                                           a.Status == PayJoyBalanceStatus.Creado))
                                                               .Include(a=>a.SA_POSLessPagoBalanceItems)
                                                               .FirstOrDefault();

            if (_LessPagoDataConciliation != null)
            {
                if(_LessPagoDataConciliation.SA_POSLessPagoBalanceItems.All(a=>a.Status==PayJoyBalanceItemStatus.Reconciled || 
                    a.Status==PayJoyBalanceItemStatus.DownPaymentDifference))
                _LessPagoDataConciliation.Status = PayJoyBalanceStatus.Conciliado;
                _LessPagoDataConciliation.Modified_Date = DateTime.Now;
                _LessPagoDataConciliation.Modified_User = CurrentUserId;

                _SA_POSLessPagoBalanceRepository.Edit(_LessPagoDataConciliation);
                _unitOfWork.Commit();
            }


        }
        private int? NewInoice(SA_POSLessPagoBalance LessPagoBalance, RetailTypeSale retailLessPagoData, Warehouse BranchOffice)
        {



            int? newInvoiceId = null;
            try
            {

                //este tiene que ser 16%
                var ValueTaxes = _ValueTaxesParameter.GetSingle(a => a.Value == 16 && a.TaxClassId_FK == 1 && a.TaxesId_FK == 2);

                ResponseStamped stamped = new ResponseStamped();

                InvoiceVM vm = new InvoiceVM();
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 10, 0)))
                {
                    int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    vm.Foreign = retailLessPagoData.Customer.Foreign;

                    //decimal ImpuestoIva = 0;

                    CFDI_Invoice NewInvoice = new CFDI_Invoice
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Cat_PaymentTermsId_FK = retailLessPagoData.Customer.Cat_PaymentTermsId_FK.Value,
                        CurrentCfdiVersion = CurrentCfdiVersion
                    };
                    //ImpuestoIva = BranchOffice.ValueTaxes.Value;
                    vm.CustomerId = retailLessPagoData.Cat_CustomerId_Fk;
                    vm.Cat_CurrencyId = 1;//MXN

                    vm.Cat_SAT_WayToPayId = 20;//Por definir default //retailPayjoyData.Customer.Cat_SAT_WayToPayId_FK;
                    vm.Cat_SAT_PaymentMethodId = 2;//PPD deault//retailPayjoyData.Customer.Cat_SAT_PaymentMethodId_FK;

                    vm.CfdiVersion = CurrentCfdiVersion;
                    vm.Folio = Folio;
                    vm.ShipTo = null;
                    vm.Cat_SAT_UseCFDIId = 1;//Adquisicion de mercancias default //retailPayjoyData.Customer.Cat_SAT_UseCFDIId_FK.Value;
                    //este hay q tomarlo del parametro
                    vm.IVA = ValueTaxes.Value;   //8;//BranchOffice.ValueTaxes.Value;
                    vm.WithIVA = true;
                    vm.ZeroRate = false;
                    vm.WarehouseId = BranchOffice.Id;
                    vm.Lst_PosItems = new List<InvoicePOSVM>();


                    foreach (var item in LessPagoBalance.SA_POSLessPagoBalanceItems)
                    {
                        decimal SubTotal = 0, Impuesto = 0, Importe = 0;

                        decimal UnitPrice = 0;
                        switch (LessPagoBalance.MetodoFinanciamiento)
                        {
                            case LessPagoMetodoFinanciamiento.FinanciadoPorMiTienda:
                                UnitPrice = item.MontoFinanciado;
                                break;
                            case LessPagoMetodoFinanciamiento.FinanciadoPorLessPago:
                                UnitPrice = item.PrecioConIva;
                                break;
                        }

                        if (item.Article.Sys_TypeTaxeId_FK == 2)//Incluido
                        {
                            SubTotal = (UnitPrice / (((vm.IVA ?? 0) / 100) + 1));
                            Impuesto = UnitPrice - SubTotal;
                            Importe = UnitPrice;
                        }
                        else
                        {

                            Impuesto = UnitPrice * ((vm.IVA ?? 0) / 100);
                            SubTotal = UnitPrice - Impuesto;
                            Importe = UnitPrice + Impuesto;
                        }

                        vm.Lst_PosItems.Add(new InvoicePOSVM()
                        {
                            OperationToInvoiceId = item.SA_POSId_FK,
                            Items = new List<InvoiceItemVM>()
                            {
                                new InvoiceItemVM()
                                {
                                    QuantityToBeSupplied=1,
                                    PosItemId=item.SA_POSItemId_FK,
                                    UnitPrice = UnitPrice,
                                    ArticleId=item.Cat_ItemId_FK,
                                    Importe=Importe,
                                    Impuesto=Impuesto,
                                    //Discount=(item.Discount>0),
                                    //DiscountValue=item.Discount
                                }
                            }
                        });
                    }
                    NewInvoice.NewInvoice(vm, CurrentUserId, CurrentCompanyId, true);

                    #region AddTax

                    foreach (var Itema in NewInvoice.CFDI_InvoiceItem.AsParallel())
                    {
                        Itema.CFDI_InvoiceItemTaxes.Add(
                                new CFDI_InvoiceItemTaxes
                                {

                                    ValueTaxesId_FK = ValueTaxes.Id,
                                    Value = ValueTaxes.Value,
                                    Percentage = ValueTaxes.Percentage,
                                    Iva = ValueTaxes.Iva,
                                    IvaValue = ValueTaxes.IvaValue,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                    Total = 0,
                                    IvaTotal = 0,
                                });
                    }

                    #endregion
                    _InvoiceRepository.Add(NewInvoice);
                    _unitOfWork.Commit();
                    newInvoiceId = NewInvoice.Id;

                    stamped = _IStampedServices.StampedInvoice(NewInvoice.Id, CurrentAppPruduction);

                    if (!stamped.Error)
                    {

                        _unitOfWork.Commit();
                        scope.Complete();
                    }
                    else
                    {

                        ModelState.AddModelError("", stamped.Msj);
                        newInvoiceId = null;
                    }
                }

                if (newInvoiceId != null)
                {
                    var Invoice = _InvoiceRepository.GetSingle(a => a.Id == newInvoiceId);

                    if (Invoice != null)
                    {



                        List<int> PosInvoicedId = vm.Lst_PosItems.Where(a => a.OperationToInvoiceId != null).Select(a => a.OperationToInvoiceId.Value).ToList();
                        var PosInvoiced = _SA_POSRepository.FindBy(a => PosInvoicedId.Contains(a.Id)).ToList();


                        //var _Ids = string.Join(",", PosInvoicedId);

                        Dictionary<string, object> Pa = new Dictionary<string, object>
                        {
                            { "UserId", CurrentUserId },
                            //{ "Id",_Ids},
                        };

                        string Query = string.Format("update Tb_SA_POS set Invoiced=1, Modified_Date=(select GETDATE()), Modified_User=@UserId where id IN ({0})", string.Join(", ", PosInvoicedId));
                        int RowAfect = _SA_POSRepository.ExecuteSqlCommand(Query, Pa);



                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));
                        string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                        if (uuid != "")
                        {
                            Invoice.UUID = uuid;
                            _InvoiceRepository.Edit(Invoice);
                            _unitOfWork.Commit();
                        }

                        _IPolicyService.CreatePolicy(100, newInvoiceId.Value, CurrentCompanyId);
                    }

                }
            }

            catch (Exception e)
            {
                ModelState.AddModelError("", e.InnerException?.Message);
            }

            return newInvoiceId;
        }

        #endregion

    }
}