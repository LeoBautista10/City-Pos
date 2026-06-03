using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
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
using ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSPayJoyBalanceController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.SA_POSPayJoyBalance> _SA_POSPayJoyBalanceRepository;
        private readonly IEntityBaseRepository<Model.SA_POSPayJoyBalanceItems> _SA_POSPayJoyBalanceItemsRepository;
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Model.WarehouseFinancial> _WarehouseFinancialRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Model.Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;

        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.ValueTaxes> _ValueTaxesParameter;
        private readonly IStampedServices _IStampedServices;
        protected readonly IComboBox _IComboBox;
        private readonly PolicyService _IPolicyService;
        #endregion

        #region Constructor
        public POSPayJoyBalanceController(IEntityBaseRepository<SA_POSPayJoyBalance> SA_POSPayJoyBalanceRepository,
                                          IEntityBaseRepository<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItemsRepository,
                                          IEntityBaseRepository<Model.SA_POS> SA_POSRepository,
                                          IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository,
                                          IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository,
                                          IEntityBaseRepository<Warehouse> WarehouseRepository,
                                          IEntityBaseRepository<WarehouseItem> WarehouseItemRepository,
                                          IEntityBaseRepository<Model.WarehouseFinancial> WarehouseFinancialRepository,
                                          IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository,
                                          IEntityBaseRepository<Model.Warehouse_LotItem> Warehouse_LotItemRepository,
                                          IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository,
                                          IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository,
                                          IEntityBaseRepository<Customer> CustomerRepository,
                                          IEntityBaseRepository<Article> ArticleRepository,
                                          IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository,
                                          IEntityBaseRepository<Model.Type> TypeRepository,
                                          IEntityBaseRepository<Class> ClassRepository,
                                          IEntityBaseRepository<SubGroup> SubGroupRepository,
                                          IEntityBaseRepository<CFDI_Invoice> InvoiceRepository,
                                          IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository,
                                          IEntityBaseRepository<Parameter> ParameterRepository,
                                          IEntityBaseRepository<Company> CompanyRepository,
                                          IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
                                          IEntityBaseRepository<Model.ValueTaxes> ValueTaxesParameter,
                                          IStampedServices IStampedServices,
                                          IComboBox IComboBox,
                                          PolicyService IPolicyService,
                                          IUnitOfWork unitOfWork
                                          ) : base(unitOfWork)
        {
            _SA_POSPayJoyBalanceRepository = SA_POSPayJoyBalanceRepository;
            _SA_POSPayJoyBalanceItemsRepository = SA_POSPayJoyBalanceItemsRepository;
            _SA_POSRepository = SA_POSRepository;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _WarehouseFinancialRepository = WarehouseFinancialRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;

            _CustomerRepository = CustomerRepository;
            _ArticleRepository = ArticleRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _SubGroupRepository = SubGroupRepository;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _ParameterRepository = ParameterRepository;
            _IStampedServices = IStampedServices;
            _IComboBox = IComboBox;
            _IPolicyService = IPolicyService;
            _ValueTaxesParameter = ValueTaxesParameter;
        }


        #endregion

        #region Actions
        // GET: Sales/POSPayJoyBalancem
        public ActionResult Index()
        {
            DateTime DateStart = DateTime.Now.AddDays(-5);
            DateTime DateEnd = DateTime.Now;
            List<PayJoyBalanceVM> LstBalances = new List<PayJoyBalanceVM>();
            _SA_POSPayJoyBalanceRepository.GetPayJoyBalances(CurrentCompanyId, DateStart, DateEnd, new List<PayJoyBalanceStatus>())
                                          .ToList()
                                          .ForEach(balance => LstBalances.Add(new PayJoyBalanceBuilder(balance).Build()));
            //(new PayJoyBalanceVM(balance)));


            ViewBag.UserDelete = (User.IsInRole("MesaControlPJDelete") || User.IsInRole("Admin"));
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(LstBalances);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, List<PayJoyBalanceStatus> Status)
        {
            List<PayJoyBalanceVM> LstBalances = new List<PayJoyBalanceVM>();
            _SA_POSPayJoyBalanceRepository.GetPayJoyBalances(CurrentCompanyId, DateStart, DateEnd, Status)
                                          .ToList()
                                          .ForEach(balance => LstBalances.Add(new PayJoyBalanceBuilder(balance).Build()));
            //.ForEach(balance => LstBalances.Add(new PayJoyBalanceVM(balance)));

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.UserDelete = (User.IsInRole("MesaControlPJDelete") || User.IsInRole("Admin"));
            return View(LstBalances);
        }
        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} (PayJoy)", Resource.NewOperationsFile);
            PayJoyBalanceVM vm = new PayJoyBalanceVM
            {
                Action = "Create",
                TrasanccionDate = DateTime.Now.AddDays(-1),
            };
            GetViewbags();
            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(PayJoyBalanceVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;

            string FileExtension = "";

            if (vm.FileUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(vm.FileUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }

            if (_SA_POSPayJoyBalanceRepository.FindBy(a => a.TrasanccionDate == vm.TrasanccionDate).Any())
                ModelState.AddModelError("TrasanccionDate", Resource.TheFileIsAlreadyUploaded);

            if (!ModelState.IsValid)
                goto _return;

            try
            {

                ISheet sheet_Trasaccions = (FileExtension == ".xls" ?
                                          new HSSFWorkbook(vm.FileUpload.InputStream).GetSheet("Transacciones") :
                                          new XSSFWorkbook(vm.FileUpload.InputStream).GetSheet("Transacciones"));



                List<string> TransactionToReconcilie = new List<string>
                    {
                        "purchaseCommission",
                        "paymentCommission",
                        "purchaseAmountRefund",
                        "purchaseOutOfPocketRefund",
                        "purchaseCommissionRefund",
                        "paymentAmountRefund",
                        "paymentCommissionRefund"

                    };


                int LastRowNum = 1;
                LastRowNum += sheet_Trasaccions.LastRowNum;
                for (int i = 0; i < LastRowNum; i++)
                {

                    string DateT = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(0));

                    if (string.IsNullOrEmpty(DateT))
                        continue;
                    else
                    {
                        if (DateT.Equals("transaction time"))
                            continue;
                    }

                    DateTime.TryParse(Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(0)), out DateTime dateValue);



                    string PayJoy = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(11));
                    string CityCell = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(12));


                    string Month = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(9));


                    vm.Items.Add(new PayJoyBalanceItemsVM()
                    {
                        TransactionTime = dateValue,
                        MerchantName = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(1)).Trim(),
                        Device = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(2)).Trim(),
                        TransactionType = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(3)).Trim(),
                        DeviceFamily = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(4)),
                        DeviceModel = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(5)),
                        Imei = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(6)).Trim(),
                        SalesClerkId = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(7)).Trim(),
                        SalesClerkName = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(8)).Trim(),
                        Months = (string.IsNullOrEmpty(Month) || string.IsNullOrWhiteSpace(Month)) ? 0 : int.Parse(Month), ///int.Parse(Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(9))),
                        FinanceProduct = Utilities.ValidateTextCellNPOI(sheet_Trasaccions.GetRow(i).GetCell(10)),
                        OwedByPayJoy = decimal.Parse(string.IsNullOrEmpty(PayJoy) ? "0" : PayJoy),
                        OwedByCitycellMX = decimal.Parse(string.IsNullOrEmpty(CityCell) ? "0" : CityCell),

                    });


                }
                int? NewbalanceId = null;
                using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {

                    SA_POSPayJoyBalance Newbalance = new SA_POSPayJoyBalance
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Folio = _SA_POSPayJoyBalanceRepository.NextFolio(CurrentCompanyId),
                        TrasanccionDate = vm.TrasanccionDate.Value,
                        Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Creado,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,


                    };

                    _SA_POSPayJoyBalanceRepository.Add(Newbalance);
                    _unitOfWork.Commit();
                    NewbalanceId = Newbalance.Id;

                    ICollection<SA_POSPayJoyBalanceItems> BalanceItems = new List<SA_POSPayJoyBalanceItems>();

                    foreach (var item in vm.Items)
                    {
                        BalanceItems.Add(new SA_POSPayJoyBalanceItems()
                        {
                            SA_POSPayJoyBalanceId_FK = Newbalance.Id,
                            TransactionTime = item.TransactionTime,
                            MerchantName = item.MerchantName,
                            Device = item.Device,
                            TransactionType = item.TransactionType,
                            DeviceFamily = item.DeviceFamily,
                            DeviceModel = item.DeviceModel,
                            Imei = item.Imei,
                            SalesClerkId = item.SalesClerkId,
                            SalesClerkName = item.SalesClerkName,
                            Months = item.Months,
                            FinanceProduct = item.FinanceProduct,
                            OwedByPayJoy = item.OwedByPayJoy,
                            OwedByCitycellMX = item.OwedByCitycellMX,
                            Status = TransactionToReconcilie.Contains(item.TransactionType) ? PayJoyBalanceItemStatus.Reconciled : PayJoyBalanceItemStatus.Created,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        });
                    }


                    decimal PurchaseAmount = BalanceItems.Where(a => a.TransactionType.Equals("purchaseAmount")).Sum(a => a.OwedByPayJoy);
                    decimal PurchaseOutOfPocket = BalanceItems.Where(a => a.TransactionType.Equals("purchaseOutOfPocket")).Sum(a => a.OwedByCitycellMX);
                    decimal PurchaseCommission = BalanceItems.Where(a => a.TransactionType.Equals("purchaseCommission")).Sum(a => a.OwedByPayJoy);
                    decimal PaymentAmount = BalanceItems.Where(a => a.TransactionType.Equals("paymentAmount")).Sum(a => a.OwedByCitycellMX);
                    decimal PaymentCommission = BalanceItems.Where(a => a.TransactionType.Equals("paymentCommission")).Sum(a => a.OwedByPayJoy);


                    decimal PurchaseAmountRefund = BalanceItems.Where(a => a.TransactionType.Equals("purchaseAmountRefund")).Sum(a => a.OwedByCitycellMX); ;
                    decimal PurchaseOutOfPocketRefund = BalanceItems.Where(a => a.TransactionType.Equals("purchaseOutOfPocketRefund")).Sum(a => a.OwedByPayJoy); ;
                    decimal PurchaseCommissionRefund = BalanceItems.Where(a => a.TransactionType.Equals("purchaseCommissionRefund")).Sum(a => a.OwedByCitycellMX); ;
                    decimal PaymentAmountRefund = BalanceItems.Where(a => a.TransactionType.Equals("paymentAmountRefund")).Sum(a => a.OwedByPayJoy);
                    decimal PaymentCommissionRefund = BalanceItems.Where(a => a.TransactionType.Equals("paymentCommissionRefund")).Sum(a => a.OwedByCitycellMX);

                    int QuantityDevices = BalanceItems.Where(a => a.TransactionType.Equals("purchaseAmount")).Count();


                    _SA_POSPayJoyBalanceItemsRepository.AddRange(BalanceItems);
                    _unitOfWork.Commit();

                    var BalancePJ = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == NewbalanceId);

                    BalancePJ.PurchaseAmount = PurchaseAmount;
                    BalancePJ.PurchaseOutOfPocket = PurchaseOutOfPocket;
                    BalancePJ.PurchaseCommission = PurchaseCommission;
                    BalancePJ.PaymentAmount = PaymentAmount;
                    BalancePJ.PaymentCommission = PaymentCommission;
                    BalancePJ.QuantityDevices = QuantityDevices;

                    BalancePJ.PurchaseAmountRefund = PurchaseAmountRefund;
                    BalancePJ.PurchaseOutOfPocketRefund = PurchaseOutOfPocketRefund;
                    BalancePJ.PurchaseCommissionRefund = PurchaseCommissionRefund;
                    BalancePJ.PaymentAmountRefund = PaymentAmountRefund;
                    BalancePJ.PaymentCommissionRefund = PaymentCommissionRefund;



                    _SA_POSPayJoyBalanceRepository.Edit(BalancePJ);
                    _unitOfWork.Commit();


                    Scope.Complete();
                }
                //SyncReconcilie(NewbalanceId.Value);
                return RedirectToAction("Index", new { Id = NewbalanceId });
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} (PayJoy)", Resource.NewOperationsFile);
            vm.FileUploadName = "";
            GetViewbags();
            return View(vm);
        }

        public ActionResult ConciliationBitByBit(int Id)
        {
            var PayjoyBalamceData = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (PayjoyBalamceData == null)
                return RedirectToAction("Index");

            var vm = new PayJoyBalanceVM();

            vm = new PayJoyBalanceVM()
            {
                Id = PayjoyBalamceData.Id,
                Folio = PayjoyBalamceData.Folio,
                TrasanccionDate = PayjoyBalamceData.TrasanccionDate,
                Status = PayjoyBalamceData.Status,
                StatusName = vm.GetStatusName(PayjoyBalamceData.Status),
                Action = "ConciliationBitByBit"
            };
            vm.Items = new List<PayJoyBalanceItemsVM>();

            PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.SA_POSPayJoyBalanceId_FK == vm.Id &&
                                                                                  a.SA_POSPayJoyBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                  a.TransactionType == "purchaseAmount"
                                                                                  ).ToList()
                                                                                  .ForEach(item => vm.Items.Add(new PayJoyBalanceItemsVM(item)));


            vm.Filters.TransactionType = new List<string>() { "purchaseAmount" };


            ViewBag.Action = "ConciliationBitByBit";
            ViewBag.Title = string.Format("{0}", Resource.ConciliationBitByBit);
            GetViewbags();

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConciliationBitByBit(PayJoyBalanceVM vm)
        {
            //var PayjoyBalamceDate = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            //if (PayjoyBalamceDate == null)
            //    return RedirectToAction("Index");


            var ItemsToProcess = vm.Items.Where(a => a.ToProcess).ToList();

            List<SA_POS> LstNewPos = new List<SA_POS>();

            var retailPayjoyData = _RetailTypeSaleRepository.GetSingle(a => a.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.PayJoy);
            int RetailPaymentMethodId = retailPayjoyData.RetailTypeSalePaymentMethods.FirstOrDefault().RetailPaymentMethodId_FK;


            string ItemDefaultPJCode = "PJ_Item_Default";
            var PJ_DefaultItemId = _ArticleRepository.GetSingle(a => a.Code == ItemDefaultPJCode && a.Cat_CompanyId_FK == CurrentCompanyId)?.Id;

            try
            {

                if (PJ_DefaultItemId == null)
                {
                    ArticleVM ItemVM = new ArticleVM
                    {
                        Code = ItemDefaultPJCode,
                        Name = "Equipo Default PAYJOY",
                        Description = "Equipo default para generar tickets no existentes o no localizados en la mesa de contral de PayJoy",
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
                        string MerchantName = BranchDataLocal.MerchantName.Replace(" ", "");
                        string CustomerEmail = string.Format("{0}@erpazul.com", MerchantName);
                        CustomerData = _CustomerRepository.GetSingle(a=>a.Email==CustomerEmail);


                        int? Cat_ProspectId = null;
                        if (CustomerData == null)
                        {
                            ProspectVM prospectVM = new ProspectVM
                            {
                                Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString(),
                                Name = BranchDataLocal.MerchantName,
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
                            NewProspect.UpdateProspect(prospectVM, CurrentUserId, true, CurrentCompanyId,true);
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


                            var PJItem = _SA_POSPayJoyBalanceItemsRepository.GetSingle(a => a.Id == item.Id &&
                                                                                                a.SA_POSPayJoyBalanceId_FK == vm.Id &&
                                                                                                a.WHS_BranchOfficeId_FK == item.BranchOfficeId &&
                                                                                               (a.Status == PayJoyBalanceItemStatus.WithoutTicket ||
                                                                                                a.Status == PayJoyBalanceItemStatus.NoFound ||
                                                                                                a.Status == PayJoyBalanceItemStatus.ToAdjust));

                            //var PJItem = PayjoyBalamceDate.SA_POSPayJoyBalanceItems.Where(a => a.Id == item.Id &&
                            //                                                                   (a.Status == PayJoyBalanceItemStatus.WithoutTicket ||
                            //                                                                    a.Status == PayJoyBalanceItemStatus.NoFound || 
                            //                                                                    a.Status == PayJoyBalanceItemStatus.ToAdjust)
                            //                                                                   ).FirstOrDefault();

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
                                Comments = "Este ticket se genero de manera automatica desde la mesa de control Payjoy",
                                TypeSaleItsAPayment = false,
                                TypeSaleItsALayaway = false
                            };


                            int WHS_LotItemId = 0;
                            decimal Price = 0, SpecificCost=0, NewAverageCost=0;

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
                                        Price = PJItem.OwedByPayJoy;
                                        WHS_LotItemId = ItemByIMEI.Id;
                                    }
                                    else
                                    {
                                        PJItem.Status = PayJoyBalanceItemStatus.ErrorLot;
                                        PJItem.Modified_Date = DateTime.Now;
                                        PJItem.Modified_User = CurrentUserId;
                                        _SA_POSPayJoyBalanceItemsRepository.Edit(PJItem);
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
                                        UnitCost = (PJItem.Status == PayJoyBalanceItemStatus.NoFound ? item.OwedByPayJoy - 100 : item.OwedByPayJoy),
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

                                Price=PJItem.OwedByPayJoy,
                                Subtotal=PJItem.OwedByPayJoy,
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
                                Amount=PJItem.OwedByPayJoy,
                                AmountMXN=PJItem.OwedByPayJoy,
                            }
                        };

                            var purchaseOutOfPocket = _SA_POSPayJoyBalanceItemsRepository.GetSingle(a => a.SA_POSPayJoyBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                                        a.TransactionType == "purchaseOutOfPocket" &&
                                                                                                        a.MerchantName == PJItem.MerchantName &&
                                                                                                        a.TransactionTime == PJItem.TransactionTime &&
                                                                                                        a.Imei == PJItem.Imei &&
                                                                                                        a.Device == PJItem.Device
                                                                                                      );


                            NewPosVM.POSCreditPayJoyVM = new POSCreditPayJoyVM
                            {
                                Folio = "N/A",
                                DownPaymentAmount = 1,
                                WeeklyAmount = 0,
                                TotalAmount = PJItem.OwedByPayJoy,
                                WeeksToSettlePayment = 0,
                                TAG = PJItem.Device,
                                IMEI = PJItem.Imei,

                            };

                            if (purchaseOutOfPocket != null)
                            {
                                NewPosVM.POSCreditPayJoyVM.DownPaymentAmount = purchaseOutOfPocket.OwedByCitycellMX;

                            }
                            else
                            {
                                NewPosVM.POSCreditPayJoyVM.DownPaymentAmount = 1;
                            }


                            NewPosVM.FinancialCompany = retailPayjoyData.FinancialCompanyData;
                            //NewPosVM.POSCreditPayJoyVM = new POSCreditPayJoyVM();
                            //NewPosVM.POSCreditPayJoyVM.Folio = "N/A";

                            SA_POS NewPOs = new SA_POS();
                            var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                            NewPOs.NewPOs(NewPosVM, CurrentUserId, true, CurrentCompanyId, "", POSType, false);
                            NewPOs.RetailCustomerTags = null;

                            NewPOs.Status = Model.System.enums.Retail.POSStatus.VentaCerrada;
                            LstNewPos.Add(NewPOs);





                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WHS_LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);

                            //if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= PosItemLot.Quantity)
                            //{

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
                    SyncReconcilie(vm.Id);
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Action = "ConciliationBitByBit";
            ViewBag.Title = string.Format("{0}", Resource.ConciliationBitByBit);
            GetViewbags();

            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var PayjoyBalamceData = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == Id &&
                                                                                  a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                  a.SA_POSPayJoyBalanceItems.Any(b => b.TransactionType == "paymentAmount" || b.TransactionType == "purchaseAmount")
                                                                                  );

            if (PayjoyBalamceData == null)
                return RedirectToAction("Index");

            var vm = new PayJoyBalanceVM(PayjoyBalamceData)
            {
                Action = "Detail",
                Filters = new PayJoyBalanceFiltersVM()
            };

            vm.Filters.TransactionType = new List<string>() { "purchaseAmount", "paymentAmount" };

            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0}", Resource.Detail);

            GetViewbags();
            return View("Create", vm);
        }

        public ActionResult ToInvoicePayJoyBalance(int Id)
        {


            var BalanceData = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == Id &&
            (a.Status == PayJoyBalanceStatus.Conciliado || a.Status == PayJoyBalanceStatus.FacturadoParcial) &&
                                                                       a.Cat_CompanyId_FK == CurrentCompanyId);

            if (BalanceData == null)
                return RedirectToAction("Index");

            var balancePj = new PayJoyBalanceBuilder(BalanceData)
                                .WithItemsPurchaseAmount(BalanceData.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType == "purchaseAmount" && a.Status == PayJoyBalanceItemStatus.Reconciled).ToList())
                                .WithItemsPurchaseCommision(BalanceData.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "purchaseCommission" || a.TransactionType == "purchaseCommissionRefund") && a.Status == PayJoyBalanceItemStatus.Reconciled).ToList())
                                .WithItemsPaymentComission(BalanceData.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "paymentCommission" || a.TransactionType == "paymentCommissionRefund") && a.Status == PayJoyBalanceItemStatus.Reconciled).ToList())
                                .Build();

            //1.-Cedis
            //2	SUCURSAL
            ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "1", "2" });
            ViewBag.Action = "ToInvoicePayJoyBalance";
            balancePj.Action = "ToInvoicePayJoyBalance";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Invoices);
            return View(balancePj);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ToInvoicePayJoyBalance(PayJoyBalanceVM pjVM)
        {
            var balancePj = new PayJoyBalanceVM();
            try
            {

                var BalanceData = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == pjVM.Id &&
                                                                      (a.Status == PayJoyBalanceStatus.Conciliado || a.Status == PayJoyBalanceStatus.FacturadoParcial) &&
                                                                      a.Cat_CompanyId_FK == CurrentCompanyId);


                if (BalanceData == null)
                    return RedirectToAction("Index");


                balancePj = new PayJoyBalanceBuilder(BalanceData)
                               .WithItemsPurchaseAmount(BalanceData.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "purchaseAmount" || a.TransactionType== "purchaseAmountRefund") && a.Status == PayJoyBalanceItemStatus.Reconciled).ToList())
                               .WithItemsPurchaseCommision(BalanceData.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "purchaseCommission" || a.TransactionType == "purchaseCommissionRefund") && a.Status == PayJoyBalanceItemStatus.Reconciled).ToList())
                               .WithItemsPaymentComission(BalanceData.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "paymentCommission" || a.TransactionType == "paymentCommissionRefund") && a.Status == PayJoyBalanceItemStatus.Reconciled).ToList())
                               .Build();


                if (!ModelState.IsValid)
                    goto _return;





        

                var BranchOffice = _WarehouseRepository.GetSingle(a => a.Id == pjVM.BranchOfficeId && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (BranchOffice.ValueTaxesId_Fk == null)
                    ModelState.AddModelError("BranchOfficeId", "Esta sucursal no cuenta con una configuracion de impuesto");




                var retailPayjoyData = _RetailTypeSaleRepository.GetSingle(a => a.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.PayJoy &&
                                                                                a.Cat_CompanyId_FK==CurrentCompanyId);

                if (retailPayjoyData == null)
                    ModelState.AddModelError("", "NO hay un tipo de venta configurada con payjoy");

                if (!ModelState.IsValid)
                    goto _return;




                if (BalanceData.CFDI_InvoiceId_FK == null)//Factura de prodcutos
                {
                    int? ResponseInvoiceId = null;

                    var SaleItems = balancePj.ItemsPurchaseAmount;  //pjVM.Items.Where(a => a.TransactionType == "purchaseAmount" && a.Status==PayJoyBalanceItemStatus.Reconciled).ToList();

                    if (SaleItems.Count() > 0)
                    {
                        ResponseInvoiceId = InvoicePurchases(SaleItems, retailPayjoyData, BranchOffice);
                        if (ResponseInvoiceId != null)
                        {
                            var PayjoyItemsIds = SaleItems.Select(a => a.Id).ToList();
                            //var POSPayJoyBalanceItems = _SA_POSPayJoyBalanceItemsRepository.FindBy(a => a.SA_POSPayJoyBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                            //                                                                PayjoyItemsIds.Contains(a.Id))
                            //                                                                .ToList();




                            BalanceData.CFDI_InvoiceId_FK = ResponseInvoiceId;
                            
                            
                           
                            //var _Ids = string.Join(",", PayjoyItemsIds);

                            Dictionary<string, object> Pa = new Dictionary<string, object>
                            {
                                {"Status",  PayJoyBalanceItemStatus.Invoiced },
                                { "UserId", CurrentUserId },
                                //{ "Id",_Ids},
                            };

                            //string Query = "update Tb_SA_POSPayJoyBalanceItems set Status=@Status, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id=@Id";
                            string Query = string.Format("update Tb_SA_POSPayJoyBalanceItems set Status=@Status, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id IN ({0})", string.Join(", ", PayjoyItemsIds));
                            //List<SPMachineEfficiency> R = _SPMachineEfficiencyRepository.ExecuteStoreProcedure("SP_Machine_Efficiency", Pa).ToList();
                            int RowAfect = _SA_POSRepository.ExecuteSqlCommand(Query, Pa);



                            //foreach (var item in POSPayJoyBalanceItems)
                            //{
                            //    item.Status = PayJoyBalanceItemStatus.Invoiced;
                            //    item.Modified_Date = DateTime.Now;
                            //    item.Modified_User = CurrentUserId;
                            //    _SA_POSPayJoyBalanceItemsRepository.Edit(item);
                            //}


                        }
                    }

                }

                if (BalanceData.CFDI_InvoicePOCommisionId_FK == null)
                {
                    var PurchaseComission = balancePj.ItemsPurchaseCommsion; ///pjVM.Items.Where(a =>a.Status==PayJoyBalanceItemStatus.Reconciled &&(  a.TransactionType == "purchaseCommission" || a.TransactionType == "purchaseCommissionRefund")).ToList();
                    if (PurchaseComission.Count() > 0)
                    {
                        int? ResponseInvoicePCId = null;

                        decimal TotalFactura = (balancePj.PurchaseCommission - balancePj.PurchaseCommissionRefund) ?? 0;
                        ResponseInvoicePCId = InvoicePurchaseComision(TotalFactura, retailPayjoyData, BranchOffice);

                        if (ResponseInvoicePCId != null)
                        {
                            var PayjoyItemsIds = PurchaseComission.Select(a => a.Id).ToList();
                            //var POSPayJoyBalanceItems = _SA_POSPayJoyBalanceItemsRepository.FindBy(a => a.SA_POSPayJoyBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                            //                                                  SaleItemsId.Contains(a.Id))
                            //                                   .ToList();

                            BalanceData.CFDI_InvoicePOCommisionId_FK = ResponseInvoicePCId;

                            //foreach (var item in POSPayJoyBalanceItems)
                            //{
                            //    item.Status = PayJoyBalanceItemStatus.Invoiced;
                            //    item.Modified_Date = DateTime.Now;
                            //    item.Modified_User = CurrentUserId;
                            //    _SA_POSPayJoyBalanceItemsRepository.Edit(item);
                            //}


                            _SA_POSPayJoyBalanceRepository.Edit(BalanceData);
                            

                           // var _Ids = string.Join(",", PayjoyItemsIds);

                            Dictionary<string, object> Pa = new Dictionary<string, object>
                            {
                                {"Status",  PayJoyBalanceItemStatus.Invoiced },
                                { "UserId", CurrentUserId },
                                //{ "Id",_Ids},
                            };

                            
                            string Query =string.Format( "update Tb_SA_POSPayJoyBalanceItems set Status=@Status, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id IN ({0})", string.Join(", ", PayjoyItemsIds));
                            //List<SPMachineEfficiency> R = _SPMachineEfficiencyRepository.ExecuteStoreProcedure("SP_Machine_Efficiency", Pa).ToList();
                            int RowAfect = _SA_POSRepository.ExecuteSqlCommand(Query, Pa);


                        }
                    }
                }

                if (BalanceData.CFDI_InvoicePACComissionId_FK == null)
                {
                    //
                    var _InvoicePaymentsComission = balancePj.ItemsPaymentComission;//pjVM.Items.Where(a => a.Status==PayJoyBalanceItemStatus.Reconciled &&( a.TransactionType == "paymentCommission"|| a.TransactionType== "paymentCommissionRefund")).ToList();
                    if (_InvoicePaymentsComission.Count() > 0)
                    {
                        int? CFDI_InvoicePACComissionId = null;

                        decimal TotalFactura = (balancePj.PaymentCommission - balancePj.PaymentCommissionRefund) ?? 0;
                        CFDI_InvoicePACComissionId = InvoicePaymentsComission(TotalFactura, retailPayjoyData, BranchOffice);
                        ///InvoicePaymentsComission(balancePj.PaymentCommission ?? 0 - balancePj.PaymentCommissionRefund ?? 0, retailPayjoyData, BranchOffice);


                        if (CFDI_InvoicePACComissionId != null)
                        {
                            var PayjoyItemsIds = _InvoicePaymentsComission.Select(a => a.Id).ToList();
                            //var POSPayJoyBalanceItems = _SA_POSPayJoyBalanceItemsRepository.FindBy(a => a.SA_POSPayJoyBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                            //                                                  SaleItemsId.Contains(a.Id))
                            //                                   .ToList();

                            BalanceData.CFDI_InvoicePACComissionId_FK = CFDI_InvoicePACComissionId;

                            //foreach (var item in POSPayJoyBalanceItems)
                            //{
                            //    item.Status = PayJoyBalanceItemStatus.Invoiced;
                            //    item.Modified_Date = DateTime.Now;
                            //    item.Modified_User = CurrentUserId;
                            //    _SA_POSPayJoyBalanceItemsRepository.Edit(item);
                            //}
                            
                           

                            var _Ids = string.Join(",", PayjoyItemsIds);

                            Dictionary<string, object> Pa = new Dictionary<string, object>
                            {
                                {"Status",  PayJoyBalanceItemStatus.Invoiced },
                                { "UserId", CurrentUserId },
                                { "Id",_Ids},
                            };

                            //string Query = "update Tb_SA_POSPayJoyBalanceItems set Status=@Status, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id=@Id";
                            string Query = string.Format("update Tb_SA_POSPayJoyBalanceItems set Status=@Status, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id IN ({0})", string.Join(", ", PayjoyItemsIds));
                            //List<SPMachineEfficiency> R = _SPMachineEfficiencyRepository.ExecuteStoreProcedure("SP_Machine_Efficiency", Pa).ToList();
                            int RowAfect = _SA_POSRepository.ExecuteSqlCommand(Query, Pa);

                        }
                    }
                }

                //var BalanceData2 = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == pjVM.Id);


                if (BalanceData.CFDI_InvoiceId_FK != null && BalanceData.CFDI_InvoicePACComissionId_FK != null && BalanceData.CFDI_InvoicePOCommisionId_FK != null)
                    BalanceData.Status = PayJoyBalanceStatus.Facturado;
                else
                    BalanceData.Status = PayJoyBalanceStatus.FacturadoParcial;

                BalanceData.Modified_Date = DateTime.Now;
                BalanceData.Modified_User = CurrentUserId;

                _SA_POSPayJoyBalanceRepository.Edit(BalanceData);
                _unitOfWork.Commit();

                if (BalanceData.Status != PayJoyBalanceStatus.Facturado)
                    goto _return;

                return RedirectToAction("Index");

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
        _return:

            //1.-Cedis
            //2	SUCURSAL
            ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "1", "2" });
            ViewBag.Action = "ToInvoicePayJoyBalance";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Invoices);
            return View(balancePj);
        }

        public ActionResult GetExcelPayJoy(DateTime DateStart, DateTime DateEnd, List<PayJoyBalanceStatus> Status)
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.Devices), typeof(decimal));
                DT.Columns.Add("PurchaseAmount", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "PurchaseAmount", "Refund "), typeof(decimal));
                DT.Columns.Add("PurchaseCommission", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "PurchaseCommission", "Refund "), typeof(decimal));
                DT.Columns.Add("PurchaseOutOfPocket", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "PurchaseOutOfPocket", "Refund "), typeof(decimal));
                DT.Columns.Add("PaymentAmount", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "PaymentAmount", "Refund "), typeof(decimal));
                DT.Columns.Add("PaymentCommission", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "PaymentCommission", "Refund "), typeof(decimal));
                DT.Columns.Add(Resource.DischargeDate, typeof(DateTime));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Invoice, Resource.Product), typeof(string));
                DT.Columns.Add(string.Format("{0} {1} {2}", Resource.Invoice, Resource.Commissions, Resource.Sale), typeof(string));
                DT.Columns.Add(string.Format("{0} {1} {2}", Resource.Invoice, Resource.Commissions, Resource.Payment), typeof(string));




                List<PayJoyBalanceVM> LstBalances = new List<PayJoyBalanceVM>();
                _SA_POSPayJoyBalanceRepository.GetPayJoyBalances(CurrentCompanyId, DateStart, DateEnd, Status)
                                              .ToList()
                                              .ForEach(balance => LstBalances.Add(new PayJoyBalanceBuilder(balance).Build()));

                foreach (var item in LstBalances)
                {
                    DT.Rows.Add(
                        item.Folio,
                        item.StatusName,
                        item.QuantityDevices,
                        item.PurchaseAmount,
                        item.PurchaseAmountRefund,
                        item.PurchaseCommission,
                        item.PurchaseCommissionRefund,
                        item.PurchaseOutOfPocket,
                        item.PurchaseOutOfPocketRefund,
                        item.PaymentAmount,
                        item.PaymentAmountRefund,
                        item.PaymentCommission,
                        item.PaymentCommissionRefund,
                        item.TrasanccionDate,
                        item.CreatedDate,
                        item.FolioInvoice,
                        item.FolioCFDI_ComisionesVenta,
                        item.FolioPagosInvoice
                        );
                }



                string FileName = string.Format("{0} PayJoy", Resource.ControlDesk);
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch (Exception e)
            {
                return Content(e.Message);
            }

        }

        #endregion

        #region Ajax

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reconcile(int Id)
        {

            SyncReconcilie(Id);
            return Json(1);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(int PayjoyBalanceId, PayJoyBalanceFiltersVM Filters)
        {
            PayJoyBalanceVM NewVM = new PayJoyBalanceVM();
            try
            {

                if (Filters.Status == null)
                    Filters.Status = new List<PayJoyBalanceItemStatus>();

                if (Filters.TransactionType == null)
                    Filters.TransactionType = new List<string>();

                //vm.Action!= "ConciliationBitByBit" ||
                var PayjoyBalamces = _SA_POSPayJoyBalanceItemsRepository.FindBy(a => a.SA_POSPayJoyBalanceId_FK == PayjoyBalanceId &&
                                                                                  a.SA_POSPayJoyBalance.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                  (Filters.TransactionType.Count == 0 || Filters.TransactionType.Contains(a.TransactionType)) &&
                                                                                  (Filters.BranchTypeId == null || a.Warehouse.Cat_BranchTypeId_FK == Filters.BranchTypeId) &&
                                                                                  (Filters.Status.Count == 0 || Filters.Status.Contains(a.Status)) &&
                                                                                  (Filters.BranchId == null || a.WHS_BranchOfficeId_FK == Filters.BranchId)
                                                                                  ).ToList();
                if (PayjoyBalamces == null || PayjoyBalamces.Count == 0)
                    goto _return;

                var POS = PayjoyBalamces.FirstOrDefault().SA_POSPayJoyBalance;
                POS.SA_POSPayJoyBalanceItems = null;


                NewVM.Items = new List<PayJoyBalanceItemsVM>();

                var LstBalances = new List<PayJoyBalanceItemsVM>();

                foreach (var item in PayjoyBalamces)
                {
                    LstBalances.Add(new PayJoyBalanceItemsVM(item));

                }

                NewVM.Items = LstBalances.OrderBy(a => a.Imei).ToList();

            }
            catch (Exception e)
            {


            }
        _return:
            if (NewVM.Items.Count > 0)
                return PartialView("pvPJBalanceTbody", NewVM);
            else
                return Json(3);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int PayjoyBalanceId)
        {
            try
            {
                if (!User.IsInRole("MesaControlPJDelete") && !User.IsInRole("Admin"))
                    return Json(0);

                var data = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == PayjoyBalanceId && 
                                                                         a.Cat_CompanyId_FK == CurrentCompanyId );

                if (data == null) 
                    return Json(0);

                if (data.Status == PayJoyBalanceStatus.FacturadoParcial || data.Status == PayJoyBalanceStatus.Facturado)
                    return Json(1);

                _SA_POSPayJoyBalanceItemsRepository.RemoveRange(data.SA_POSPayJoyBalanceItems);
                _SA_POSPayJoyBalanceRepository.Delete(data);
                _unitOfWork.Commit();

                return Json(2);
            }
            catch
            {
                return Json(0);
            }
        }
        #endregion

        #region Private

        private void GetViewbags()
        {
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.Status = GetStatus;
            ViewBag.TransactionType = GetTransactionType;
            ViewBag.WarehousesCredencial = _IComboBox.GetWarehousCredencials(CurrentCompanyId);
            //2	SUCURSAL
            //5   ASOCIADO
            //6   ASOCIADO FACTURADO

            ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "2", "5", "6" });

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

        private void SyncReconcilie(int? POSPayJoyBalanId)
        {

            if (POSPayJoyBalanId == null)
                return;

            DateTime MaxDateFindInHsitoticLots = DateTime.Now.AddMonths(-6);
            #region V1


            //var PayjoyBalamceData = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == POSPayJoyBalanId && a.Cat_CompanyId_FK == CurrentCompanyId);

            //if (PayjoyBalamceData == null)
            //    return;

            //try
            //{


            //    var MerchantNames = PayjoyBalamceData.SA_POSPayJoyBalanceItems.GroupBy(a => a.MerchantName)
            //                                                                  .ToList()
            //                                                                  .Select(a => a.Key).ToList();


            //    PayjoyBalamceData.Status = PayJoyBalanceStatus.Conciliando;
            //    _SA_POSPayJoyBalanceRepository.Edit(PayjoyBalamceData);
            //    //_unitOfWork.Commit();

            //    foreach (var BranchOffice in MerchantNames)
            //    {


            //        var BranchCredencials = _WarehouseFinancialRepository.GetSingle(a => a.Credential == BranchOffice);



            //        if (BranchCredencials == null)
            //        {
            //            //item.Status = PayJoyBalanceItemStatus.BranchWithoutCredentials;


            //            PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.MerchantName == BranchOffice).ToList();

            //            var ItemsWithOutBranchOffice = PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.MerchantName == BranchOffice).ToList();

            //            foreach (var item in ItemsWithOutBranchOffice)
            //            {
            //                item.Status = PayJoyBalanceItemStatus.BranchWithoutCredentials;
            //                item.Modified_Date = DateTime.Now;
            //                item.Modified_User = CurrentUserId;

            //                _SA_POSPayJoyBalanceItemsRepository.Edit(item);

            //            }
            //            _unitOfWork.Commit();

            //            continue;
            //        }



            //        try
            //        {

            //            #region purchaseAmount/ PurchaseOutofPocket
            //            foreach (var item in PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType == "purchaseAmount" &&
            //                                                                                       a.Status != PayJoyBalanceItemStatus.Reconciled &&
            //                                                                                       a.MerchantName == BranchOffice).ToList())
            //            {



            //                item.WHS_BranchOfficeId_FK = BranchCredencials.WHS_WarehouseId_FK;


            //                var PayJoyDataFromPOS = _SA_POSRepository.GetSingle(a => a.Created_Date > DbFunctions.AddDays(item.TransactionTime, -1) && a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
            //                                                                    a.Status != Model.System.enums.Retail.POSStatus.Cancelado && a.Invoiced != true &&
            //                                                                    a.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.PayJoy &&
            //                                                                    a.Cat_BranchOfficeId_FK == BranchCredencials.WHS_WarehouseId_FK &&
            //                                                                    (a.SA_POSCreditPayJoy.IMEI == item.Imei || a.SA_POSCreditPayJoy.IMEI2 == item.Imei)
            //                                                               );





            //                if (PayJoyDataFromPOS == null)
            //                {
            //                    switch (BranchCredencials.Warehouse.BranchType.Code)
            //                    {
            //                        case "2":
            //                            item.Status = PayJoyBalanceItemStatus.WithoutTicket;
            //                            break;
            //                        case "5"://AS Consignado
            //                            item.Status = PayJoyBalanceItemStatus.WithoutTicket;
            //                            break;
            //                        case "6":// As FACTURADO
            //                            item.Status = PayJoyBalanceItemStatus.NoFound;
            //                            break;
            //                    }


            //                    //continue;
            //                }
            //                else
            //                {
            //                    item.SA_POSId_FK = PayJoyDataFromPOS.Id;
            //                    var SaPosItem = PayJoyDataFromPOS.SA_POSItems.Where(a => a.Cancelled == false && a.ItIsAGift == false && a.Article.Serialized).FirstOrDefault();


            //                    item.SA_POSItemId_FK = SaPosItem.Id;
            //                    item.Cat_ItemId_FK = SaPosItem.Cat_ItemId_FK;


            //                    if (item.OwedByPayJoy == PayJoyDataFromPOS.SA_POSCreditPayJoy.TotalAmount)
            //                    {
            //                        item.Status = PayJoyBalanceItemStatus.Reconciled;
            //                    }
            //                    else
            //                    {
            //                        item.Status = PayJoyBalanceItemStatus.PriceDifference;
            //                    }
            //                }



            //                _SA_POSPayJoyBalanceItemsRepository.Edit(item);


            //                #region Enganches y comiciones 
            //                //var pagoEnganche = PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a =>
            //                //                                                        a.TransactionType.Equals("purchaseOutOfPocket") &&
            //                //                                                        a.Device == item.Device// &&
            //                //                                                                               //a.OwedByCitycellMX == PayJoyDataPOS.Total
            //                //                                                        ).FirstOrDefault();
            //                //if (pagoEnganche != null && PayJoyDataFromPOS != null)
            //                //{
            //                //    pagoEnganche.SA_POSId_FK = PayJoyDataFromPOS.Id;

            //                //    if (pagoEnganche.OwedByCitycellMX == PayJoyDataFromPOS.SA_POSCreditPayJoy.DownPaymentAmount)
            //                //    {
            //                //        pagoEnganche.Status = PayJoyBalanceItemStatus.Reconciled;
            //                //    }
            //                //    else
            //                //    {
            //                //        pagoEnganche.Status = PayJoyBalanceItemStatus.PriceDifference;
            //                //    }


            //                //}
            //                //else
            //                //{
            //                //    pagoEnganche.Status = PayJoyBalanceItemStatus.NoFound;
            //                //}
            //                //pagoEnganche.WHS_BranchOfficeId_FK = BranchCredencials.WHS_WarehouseId_FK;
            //                //_SA_POSPayJoyBalanceItemsRepository.Edit(pagoEnganche);



            //                //Pago Comision 


            //                ////var PagoComision = PayjoyBalamceDate.SA_POSPayJoyBalanceItems.Where(a =>
            //                ////                                                         a.TransactionType.Equals("purchaseCommission") &&
            //                ////                                                         a.Device == item.Device
            //                ////                                                        ).FirstOrDefault();
            //                //////.Status = PayJoyBalanceItemStatus.Reconciled;

            //                ////if (PagoComision != null && PayJoyDataPOS != null)
            //                ////{
            //                ////    PagoComision.Status = PayJoyBalanceItemStatus.Reconciled; ;
            //                ////    PagoComision.SA_POSCreditPayJoyId_FK = PayJoyDataPOS.Id;

            //                ////}
            //                ////else
            //                ////{
            //                ////    PagoComision.Status = PayJoyBalanceItemStatus.NoFound;
            //                ////}
            //                ////PagoComision.WHS_BranchOfficeId_FK = BranchCredencials.WHS_WarehouseId_FK;
            //                ////_SA_POSPayJoyBalanceItemsRepository.Edit(PagoComision);

            //                #endregion


            //            }

            //            #endregion

            //            #region paymentAmount/paymentCommission  

            //            switch (BranchCredencials.Warehouse.BranchType.Code)
            //            {
            //                case "2"://SUCURSAL
            //                    var PagosFromPOS = _SA_POSRepository.FindBy(a => a.Created_Date > DbFunctions.AddDays(PayjoyBalamceData.TrasanccionDate, -1) && a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&

            //                                                     a.Status != Model.System.enums.Retail.POSStatus.Cancelado &&
            //                                                     a.Invoiced != true &&
            //                                                     a.Cat_BranchOfficeId_FK == BranchCredencials.WHS_WarehouseId_FK &&
            //                                              a.RetailTypeSale.ItsAPayment && a.SA_POSMonthlyPayment != null
            //                                         ).ToList();//.AsNoTracking().ToList();

            //                    foreach (var item in PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType.Equals("paymentAmount") &&
            //                                                                                               a.Status != PayJoyBalanceItemStatus.Reconciled &&
            //                                                                                               a.MerchantName == BranchOffice).ToList())
            //                    {

            //                        item.WHS_BranchOfficeId_FK = BranchCredencials.WHS_WarehouseId_FK;

            //                        var PagosDataPOS = PagosFromPOS.Where(a => a.Cat_BranchOfficeId_FK == BranchCredencials.WHS_WarehouseId_FK &&
            //                                                            a.SA_POSMonthlyPayment.Tag == item.Device)

            //                                                .FirstOrDefault();


            //                        if (PagosDataPOS == null)
            //                        {
            //                            item.Status = PayJoyBalanceItemStatus.NoFound;
            //                            // continue;
            //                        }

            //                        _SA_POSPayJoyBalanceItemsRepository.Edit(item);
            //                        #region Conciliacion COmicion de pago
            //                        ///conciliacion de comission de pagos
            //                        //var ABonoCOmission = PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType.Equals("paymentCommission") &&
            //                        //                                                        a.MerchantName == BranchOffice &&
            //                        //                                                        a.Device == item.Device)
            //                        //                                             .FirstOrDefault();//.Status=PayJoyBalanceItemStatus.Reconciled;

            //                        //if (ABonoCOmission != null && PagosDataPOS != null)
            //                        //{



            //                        //    if (item.OwedByCitycellMX == PagosDataPOS.Total)
            //                        //    {
            //                        //        ABonoCOmission.Status = PayJoyBalanceItemStatus.Reconciled;
            //                        //    }
            //                        //    else
            //                        //    {
            //                        //        ABonoCOmission.Status = PayJoyBalanceItemStatus.PriceDifference;
            //                        //    }



            //                        //    ABonoCOmission.SA_POSId_FK = PagosDataPOS.Id;
            //                        //    _SA_POSPayJoyBalanceItemsRepository.Edit(ABonoCOmission);
            //                        //}
            //                        //else
            //                        //{
            //                        //    ABonoCOmission.Status = PayJoyBalanceItemStatus.NoFound;
            //                        //}


            //                        //_SA_POSPayJoyBalanceItemsRepository.Edit(ABonoCOmission);
            //                        #endregion


            //                    }

            //                    break;
            //                case "5"://ASOCIADO
            //                case "6"://ASOCIADO FACTURADO
            //                    foreach (var item in PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType == "paymentAmount" && a.MerchantName == BranchOffice).ToList())
            //                    {
            //                        item.Status = PayJoyBalanceItemStatus.Reconciled;
            //                        item.WHS_BranchOfficeId_FK = BranchCredencials.WHS_WarehouseId_FK;

            //                        ///conciliacion de comission de pagos
            //                        ////var ABonoCOmission = PayjoyBalamceDate.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType.Equals("paymentCommission") &&
            //                        ////                                                        a.MerchantName == BranchOffice &&
            //                        ////                                                        a.Device == item.Device)
            //                        ////                                             .FirstOrDefault();//.Status=PayJoyBalanceItemStatus.Reconciled;

            //                        ////if (ABonoCOmission != null)
            //                        ////{
            //                        ////    ABonoCOmission.Status = PayJoyBalanceItemStatus.Reconciled;
            //                        ////    _SA_POSPayJoyBalanceItemsRepository.Edit(ABonoCOmission);
            //                        ////}

            //                        _SA_POSPayJoyBalanceItemsRepository.Edit(item);
            //                    }

            //                    break;


            //            }


            //            _unitOfWork.Commit();
            //        }
            //        catch (Exception e)
            //        {


            //        }


            //        #endregion


            //    }






            //}
            //catch
            //{

            //}


            #endregion

            #region V2
            var PayjoyBalanceDataItem = _SA_POSPayJoyBalanceItemsRepository.FindBy(a => a.SA_POSPayJoyBalanceId_FK == POSPayJoyBalanId &&
                                                                                    a.Status != PayJoyBalanceItemStatus.Reconciled &&
                                                                                    a.TransactionType == "purchaseAmount"
                                                                              ).ToList();

            if (PayjoyBalanceDataItem == null)
                return;

            var MerchantNameGroups = PayjoyBalanceDataItem.GroupBy(a => a.MerchantName).ToList();


            foreach (var BranchOffice in MerchantNameGroups)
            {
                var BranchCredencials = _WarehouseFinancialRepository.GetSingle(a => a.Credential == BranchOffice.Key || a.Retail_FinancialKeys.Credential==BranchOffice.Key);

                //sucursales sin credencial
                if (BranchCredencials == null)
                {
                    foreach (var item in PayjoyBalanceDataItem.Where(a => a.MerchantName == BranchOffice.Key).ToList())
                    {
                        item.Status = PayJoyBalanceItemStatus.BranchWithoutCredentials;
                        item.Modified_Date = DateTime.Now;
                        item.Modified_User = CurrentUserId;

                        _SA_POSPayJoyBalanceItemsRepository.Edit(item);

                    }
                    _unitOfWork.Commit();

                    continue;
                }


                foreach (var item in PayjoyBalanceDataItem.Where(a => a.MerchantName == BranchOffice.Key).ToList())
                {
                    #region purchaseAmount/ PurchaseOutofPocket




                    item.WHS_BranchOfficeId_FK = BranchCredencials.WHS_WarehouseId_FK;


                    var PayJoyDataFromPOS = _SA_POSRepository.GetSingle(a => a.Created_Date > DbFunctions.AddDays(item.TransactionTime, -1) && a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                                                                        a.Status != Model.System.enums.Retail.POSStatus.Cancelado&&
                                                                        a.Status != Model.System.enums.Retail.POSStatus.CanceladoParcial
                                                                        && a.Invoiced != true &&
                                                                        a.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.PayJoy &&
                                                                        a.Cat_BranchOfficeId_FK == BranchCredencials.WHS_WarehouseId_FK &&
                                                                        (a.SA_POSCreditPayJoy.IMEI == item.Imei || a.SA_POSCreditPayJoy.IMEI2 == item.Imei)
                                                                   );





                    if (PayJoyDataFromPOS == null)
                    {
                        switch (BranchCredencials.Warehouse.BranchType.Code)

                        {
                            case "2":
                                item.Status = PayJoyBalanceItemStatus.WithoutTicket;
                                break;
                            case "5"://AS Consignado
                                item.Status = PayJoyBalanceItemStatus.WithoutTicket;

                                var SerieExist = _Warehouse_LotItemRepository.GetSingle(a => a.NoSerie.Contains(item.Imei) && 
                                                                                            !a.Finished && 
                                                                                            a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK==CurrentCompanyId);
                            
                                
                                if (SerieExist == null)
                                {

                                      bool InTransit=    _Warehouse_ReservedRepository.FindBy(a => a.Warehouse_LotItem.NoSerie.Contains(item.Imei) &&
                                                                                                  a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                                  a.Quantity > 0
                                                                                             ).AsNoTracking()
                                                                                              .Any();

                                    item.Status = InTransit ? PayJoyBalanceItemStatus.InTransit : PayJoyBalanceItemStatus.NoFound;
                                    //item.Status = PayJoyBalanceItemStatus.NoFound;
                                }
                                else
                                {
                                    if (SerieExist.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchCredencials.WHS_WarehouseId_FK)
                                    {
                                        item.Status = PayJoyBalanceItemStatus.WithoutTicket;
                                    }
                                    else
                                    {
                                        item.Status = PayJoyBalanceItemStatus.InOtherWarehouse;
                                        item.DeviceFoundIn_WHS_BranchId_FK = SerieExist.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
                                    }
                                }


                                //sin ticket si encontre imei
                                // no ecnontrado
                                // serie encontrado en otro almacen 

                                break;
                            case "6":// As FACTURADO



                                var SerieExist_AF = _Warehouse_LotItemRepository.FindBy(a =>
                                                                                           (a.Created_Date > MaxDateFindInHsitoticLots || a.Modified_Date > MaxDateFindInHsitoticLots) &&
                                                                                           a.NoSerie.Contains(item.Imei)
                                                                                        ).Select(a => new { a.Finished, a.Serial, a.WHS_WarehouseLotId_FK, a.Created_Date, a.Modified_Date }).ToList();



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


                        //continue;
                    }
                    else
                    {

                        item.DeviceFoundIn_WHS_BranchId_FK = null;

                        item.SA_POSId_FK = PayJoyDataFromPOS.Id;
                        var SaPosItem = PayJoyDataFromPOS.SA_POSItems.Where(a => a.Cancelled == false && a.ItIsAGift == false && a.Article.Serialized).FirstOrDefault();


                        item.SA_POSItemId_FK = SaPosItem.Id;
                        item.Cat_ItemId_FK = SaPosItem.Cat_ItemId_FK;



                        if (item.OwedByPayJoy == PayJoyDataFromPOS.SA_POSCreditPayJoy.TotalAmount)
                        {
                            item.Status = PayJoyBalanceItemStatus.Reconciled;
                        }
                        else
                        {
                            item.Status = PayJoyBalanceItemStatus.PriceDifference;
                        }
                    }



                    _SA_POSPayJoyBalanceItemsRepository.Edit(item);

                    #endregion
                }

            }

            #endregion

            var PayjoyBalamceData = _SA_POSPayJoyBalanceRepository.GetSingle(a => a.Id == POSPayJoyBalanId && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (PayjoyBalamceData.SA_POSPayJoyBalanceItems.Where(a => a.TransactionType == "purchaseAmount").All(a => a.Status == PayJoyBalanceItemStatus.Reconciled))
                PayjoyBalamceData.Status = PayJoyBalanceStatus.Conciliado;
            else
                PayjoyBalamceData.Status = PayJoyBalanceStatus.Conciliando;

            PayjoyBalamceData.LastSync = DateTime.Now;

            _SA_POSPayJoyBalanceRepository.Edit(PayjoyBalamceData);
            _unitOfWork.Commit();
        }

        private int? InvoicePurchases(List<PayJoyBalanceItemsVM> PJItemsToProcessing, RetailTypeSale retailPayjoyData, Warehouse BranchOffice)
        {

            int? newInvoiceId = null;
            try
            {
                //este tiene que ser 16%
                var ValueTaxes = _ValueTaxesParameter.GetSingle(a => a.Value == 8 && a.TaxClassId_FK == 1 && a.TaxesId_FK == 2);
                
                ResponseStamped stamped = new ResponseStamped();

                InvoiceVM vm = new InvoiceVM();
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 10, 0)))
                {



                    int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    vm.Foreign = retailPayjoyData.Customer.Foreign;

                    decimal ImpuestoIva = 0;

                    CFDI_Invoice NewInvoice = new CFDI_Invoice
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Cat_PaymentTermsId_FK = retailPayjoyData.Customer.Cat_PaymentTermsId_FK.Value,
                        //Cat_SAT_UseCFDIId_FK =retailPayjoyData.Customer.Cat_SAT_UseCFDIId_FK.Value,
                        CurrentCfdiVersion = CurrentCfdiVersion
                    };




                    ImpuestoIva = BranchOffice.ValueTaxes.Value;
                    vm.CustomerId = retailPayjoyData.Cat_CustomerId_Fk;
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
                    var Cancelaciones = PJItemsToProcessing.Where(a => a.TransactionType == "purchaseAmountRefund").ToList();
                    if (Cancelaciones.Count > 0)
                    {
                        vm.Discount = true;
                        foreach (var item in Cancelaciones)
                        {
                            decimal Discount = decimal.Round(item.OwedByCitycellMX / 1.08m, 2);
                            decimal Excedente = 20;
                            decimal ItemsAbuscarTotal =( Discount * (1.08m))+Excedente;


                            if (PJItemsToProcessing.Any(a => a.OwedByPayJoy > ItemsAbuscarTotal && (a.Discount == null || a.Discount == 0)))
                            {
                                var DtatToDiscount = PJItemsToProcessing.Where(a => a.OwedByPayJoy > ItemsAbuscarTotal && (a.Discount == null || a.Discount == 0)).First();

                                if (DtatToDiscount == null)
                                {
                                    ModelState.AddModelError("", "Descuento excedido");
                                    return null;
                                }

                                DtatToDiscount.Discount = Discount;
                                //DtatToDiscount.OwedByPayJoy ;
                            }
                            else
                            {
                                decimal DiscountPart = Discount / 5;

                               /// decimal DiscountPartFind = (DiscountPart * (1.08m)) + Excedente;


                                var DtatToDiscount = PJItemsToProcessing.Where(a => a.OwedByPayJoy > DiscountPart && (a.Discount == null || a.Discount == 0)).Take(5);
                                if (DtatToDiscount == null || DtatToDiscount.Count() == 0)
                                {
                                    ModelState.AddModelError("", "Descuento excedido");
                                    return null;
                                }
                                foreach (var item2 in DtatToDiscount)
                                {

                                    item2.Discount = decimal.Round( DiscountPart,2);
                                    //item2.OwedByPayJoy -= DiscountPart;

                                }
                            }
                        }
                    }



                    foreach (var item in PJItemsToProcessing.Where(a => a.TransactionType == "purchaseAmount").AsParallel())
                    {
                        decimal SubTotal = 0, Impuesto = 0, Importe = 0;
                        if (item.ItemTypeTaxesId == 2)//Incluido
                        {
                            SubTotal = (item.OwedByPayJoy / (((vm.IVA ?? 0) / 100) + 1));
                            Impuesto = item.OwedByPayJoy - SubTotal;
                            Importe = item.OwedByPayJoy;
                        }
                        else
                        {

                            Impuesto = item.OwedByPayJoy * ((vm.IVA ?? 0) / 100);
                            SubTotal = item.OwedByPayJoy - Impuesto;
                            Importe = item.OwedByPayJoy + Impuesto;
                        }

                        vm.Lst_PosItems.Add(new InvoicePOSVM()
                        {
                            OperationToInvoiceId = item.PosId,
                            Items = new List<InvoiceItemVM>()
                            {
                                new InvoiceItemVM()
                                {
                                    QuantityToBeSupplied=1,
                                    PosItemId=item.SA_POSItemId,
                                    UnitPrice = item.OwedByPayJoy,
                                    ArticleId=item.Cat_ItemId,
                                    Importe=Importe,
                                    Impuesto=Impuesto,
                                    Discount=(item.Discount>0),
                                    DiscountValue=item.Discount
                                }
                            }
                        });

                    }




                    NewInvoice.NewInvoice(vm, CurrentUserId, CurrentCompanyId, true);

                    #region AddTax



                    //BranchOffice.ValueTaxes;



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

        private int? InvoicePurchaseComision(decimal TotalToInvoice, RetailTypeSale retailPayjoyData, Warehouse BranchOffice)
        {

            int? newInvoiceId = null;
            try
            {
                ResponseStamped stamped = new ResponseStamped();
                var ValueTaxes = _ValueTaxesParameter.GetSingle(a => a.Value == 16 && a.TaxClassId_FK == 1 && a.TaxesId_FK == 2); ;//BranchOffice.ValueTaxes;

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    InvoiceVM vm = new InvoiceVM();


                    int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    vm.Foreign = retailPayjoyData.Customer.Foreign;

                    decimal ImpuestoIva = 0;

                    CFDI_Invoice NewInvoice = new CFDI_Invoice
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Cat_PaymentTermsId_FK = retailPayjoyData.Customer.Cat_PaymentTermsId_FK.Value,
                        //Cat_SAT_UseCFDIId_FK =retailPayjoyData.Customer.Cat_SAT_UseCFDIId_FK.Value,
                        CurrentCfdiVersion = CurrentCfdiVersion
                    };




                    ImpuestoIva = ValueTaxes.Value;// 16;//BranchOffice.ValueTaxes.Value;
                    vm.CustomerId = retailPayjoyData.Cat_CustomerId_Fk;
                    vm.Cat_CurrencyId = 1;//MXN

                    vm.Cat_SAT_WayToPayId = 1;//003 trasnfeencia electronica default /retailPayjoyData.Customer.Cat_SAT_WayToPayId_FK;
                    vm.Cat_SAT_PaymentMethodId = 1;//PUE default//retailPayjoyData.Customer.Cat_SAT_PaymentMethodId_FK;

                    vm.CfdiVersion = CurrentCfdiVersion;
                    vm.Folio = Folio;
                    vm.ShipTo = null;
                    vm.Cat_SAT_UseCFDIId = 3;//G03 gastos en gral default //retailPayjoyData.Customer.Cat_SAT_UseCFDIId_FK.Value;
                    vm.IVA = ImpuestoIva;//BranchOffice.ValueTaxes.Value;
                    vm.WithIVA = true;
                    vm.ZeroRate = false;
                    vm.WarehouseId = BranchOffice.Id;
                    vm.Lst_PosItems = new List<InvoicePOSVM>();




                    var ItemToInvoice = _ArticleRepository.GetSingle(a => a.SAT_ProdServ_Key == "80141601" && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (ItemToInvoice == null)
                    {
                        ModelState.AddModelError("", "80141601, este codigo SAT no existe, es requerido para emitir las facturas de comisiones");
                        return null;
                    }

                    if (ItemToInvoice.ArticleTaxes == null || ItemToInvoice.ArticleTaxes.Count == 0)
                    {
                        ModelState.AddModelError("", string.Format("Favor de configurar los impuestos al sig articulo {0}|{1}", ItemToInvoice.Code, ItemToInvoice.Name));
                        return null;
                    }
                    //var ComissionToInvoice = PJItemsToProcessing.Where(a => a.TransactionType == "purchaseCommission").Sum(a => a.OwedByPayJoy);
                    //var purchaseCommissionRefund = PJItemsToProcessing.Where(a => a.TransactionType == "purchaseCommissionRefund").Sum(a => a.OwedByCitycellMX);


                    //decimal TotalToInvoice = ComissionToInvoice - purchaseCommissionRefund;


                    decimal SubTotal = 0, Impuesto = 0, Importe = 0;
                    if (ItemToInvoice.Sys_TypeTaxeId_FK == 2)//Incluido
                    {
                        SubTotal = (TotalToInvoice / (((vm.IVA ?? 0) / 100) + 1));
                        Impuesto = TotalToInvoice - SubTotal;
                        Importe = TotalToInvoice;
                    }
                    else
                    {
                        Impuesto = TotalToInvoice * ((vm.IVA ?? 0) / 100);
                        SubTotal = TotalToInvoice - Impuesto;
                        Importe = TotalToInvoice + Impuesto;
                    }


                    vm.Lst_items.Add(new InvoiceItemVM()
                    {
                        ArticleId = ItemToInvoice.Id,
                        QuantityToBeSupplied = 1,
                        UnitPrice = Importe,
                        AverageCost = 0,
                        Importe = Importe,
                        Impuesto = Impuesto,

                    });
                    ;




                    NewInvoice.NewInvoice(vm, CurrentUserId, CurrentCompanyId, false);

                    #region AddTax



                    //var ValueTaxes = BranchOffice.ValueTaxes;

                    //var ValueTaxes = ItemToInvoice.ArticleTaxes.First().ValueTaxes;
                    
                    foreach (var Itema in NewInvoice.CFDI_InvoiceItem)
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

                    NewInvoice.Cat_TypeInvoiceId_FK = 5;//servicio
                    _InvoiceRepository.Add(NewInvoice);
                    _unitOfWork.Commit();
                    newInvoiceId = NewInvoice.Id;

                    stamped = _IStampedServices.StampedInvoice(NewInvoice.Id, CurrentAppPruduction);

                    if (!stamped.Error)
                    {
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




                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                        string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                        if (uuid != "")
                        {
                            Invoice.UUID = uuid;
                            _InvoiceRepository.Edit(Invoice);
                            _unitOfWork.Commit();
                        }
                        _IPolicyService.CreatePolicy(105, newInvoiceId.Value, CurrentCompanyId);
                    }

                }
            }
            catch (Exception e)
            {
                //ModelState.AddModelError("", Resource.AnUnexpected);
                ModelState.AddModelError("", e.InnerException?.Message);
            }

            return newInvoiceId;
        }

        private int? InvoicePaymentsComission(decimal TotalToInvoice, RetailTypeSale retailPayjoyData, Warehouse BranchOffice)
        {
            int? newInvoiceId = null;
            try
            {
                ResponseStamped stamped = new ResponseStamped();
                var ValueTaxes = _ValueTaxesParameter.GetSingle(a => a.Value == 16 && a.TaxClassId_FK == 1 && a.TaxesId_FK == 2); ;//BranchOffice.ValueTaxes;

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    InvoiceVM vm = new InvoiceVM();


                    int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    vm.Foreign = retailPayjoyData.Customer.Foreign;

                    decimal ImpuestoIva = ValueTaxes.Value;//default

                    CFDI_Invoice NewInvoice = new CFDI_Invoice
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Cat_PaymentTermsId_FK = retailPayjoyData.Customer.Cat_PaymentTermsId_FK.Value,
                        //Cat_SAT_UseCFDIId_FK =retailPayjoyData.Customer.Cat_SAT_UseCFDIId_FK.Value,
                        CurrentCfdiVersion = CurrentCfdiVersion
                    };




                    //ImpuestoIva = 16;//default comision//BranchOffice.ValueTaxes.Value;
                    vm.CustomerId = retailPayjoyData.Cat_CustomerId_Fk;
                    vm.Cat_CurrencyId = 1;//MXN

                    vm.Cat_SAT_WayToPayId = 1;//03 trasnferencia electronica //retailPayjoyData.Customer.Cat_SAT_WayToPayId_FK;
                    //vm.Cat_SAT_PaymentMethodId = retailPayjoyData.Customer.Cat_SAT_PaymentMethodId_FK;
                    vm.Cat_SAT_PaymentMethodId = 1;//PUE default

                    vm.CfdiVersion = CurrentCfdiVersion;
                    vm.Folio = Folio;
                    vm.ShipTo = null;
                    vm.Cat_SAT_UseCFDIId = 3;//G03 gastos en gral //retailPayjoyData.Customer.Cat_SAT_UseCFDIId_FK.Value;
                    vm.IVA = ImpuestoIva;//BranchOffice.ValueTaxes.Value;
                    vm.WithIVA = true;
                    vm.ZeroRate = false;
                    vm.WarehouseId = BranchOffice.Id;
                    vm.Lst_PosItems = new List<InvoicePOSVM>();




                    var ItemToInvoice = _ArticleRepository.GetSingle(a => a.SAT_ProdServ_Key == "80141613" && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (ItemToInvoice == null)
                    {
                        ModelState.AddModelError("", "80141613, este codigo SAT no existe, es requerido para emitir las facturas de comisiones");
                        return null;
                    }

                    if (ItemToInvoice.ArticleTaxes == null || ItemToInvoice.ArticleTaxes.Count == 0)
                    {
                        ModelState.AddModelError("", string.Format("Favor de configurar los impuestos al sig articulo {0}|{1}", ItemToInvoice.Code, ItemToInvoice.Name));
                        return null;
                    }

                    //var ComissionToInvoice = PJItemsToProcessing.Where(a => a.TransactionType == "paymentCommission").Sum(a => a.OwedByPayJoy);
                    //var purchaseCommissionRefund = PJItemsToProcessing.Where(a => a.TransactionType == "paymentCommissionRefund").Sum(a => a.OwedByCitycellMX);


                    //decimal TotalToInvoice = ComissionToInvoice - purchaseCommissionRefund;


                    decimal SubTotal = 0, Impuesto = 0, Importe = 0;
                    if (ItemToInvoice.Sys_TypeTaxeId_FK == 2)//Incluido
                    {
                        SubTotal = (TotalToInvoice / (((vm.IVA ?? 0) / 100) + 1));
                        Impuesto = TotalToInvoice - SubTotal;
                        Importe = TotalToInvoice;
                    }
                    else
                    {
                        Impuesto = TotalToInvoice * ((vm.IVA ?? 0) / 100);
                        SubTotal = TotalToInvoice - Impuesto;
                        Importe = TotalToInvoice + Impuesto;
                    }


                    vm.Lst_items.Add(new InvoiceItemVM()
                    {
                        ArticleId = ItemToInvoice.Id,
                        QuantityToBeSupplied = 1,
                        UnitPrice = Importe,
                        AverageCost = 0,
                        Importe = Importe,
                        Impuesto = Impuesto,

                    });
                    ;




                    NewInvoice.NewInvoice(vm, CurrentUserId, CurrentCompanyId, false);

                    #region AddTax



                    //var ValueTaxes = BranchOffice.ValueTaxes;
                    //var ValueTaxes = ItemToInvoice.ArticleTaxes.First().ValueTaxes;
                    
                    foreach (var Itema in NewInvoice.CFDI_InvoiceItem)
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

                    NewInvoice.Cat_TypeInvoiceId_FK = 5;//servicio
                    _InvoiceRepository.Add(NewInvoice);
                    _unitOfWork.Commit();
                    newInvoiceId = NewInvoice.Id;

                    stamped = _IStampedServices.StampedInvoice(NewInvoice.Id, CurrentAppPruduction);

                    if (!stamped.Error)
                    {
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




                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));

                        string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                        if (uuid != "")
                        {
                            Invoice.UUID = uuid;
                            _InvoiceRepository.Edit(Invoice);
                            _unitOfWork.Commit();
                        }
                        _IPolicyService.CreatePolicy(105, newInvoiceId.Value, CurrentCompanyId);
                    }

                }
            }
            catch (Exception e)
            {
                //ModelState.AddModelError("", Resource.AnUnexpectedError);
                ModelState.AddModelError("", e.InnerException?.Message);

            }

            return newInvoiceId;
        }




        #endregion

    }

}

