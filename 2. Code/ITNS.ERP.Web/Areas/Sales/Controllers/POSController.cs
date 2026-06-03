using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales.Coupons;
using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Model.System.enums.TaxesConfig;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.POSServices;
using ITNS.ERP.Services.POSServices.ClubPagoServices;
using ITNS.ERP.Services.POSServices.Dtos.TiempoAire;
using ITNS.ERP.Services.POSServices.PayJoyServices;
using ITNS.ERP.Services.POSServices.TiempoAire;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Customer;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Sales.Coupons;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSController : BaseController
    {
        readonly Sqids.SqidsEncoder _sqidsEncoderUpperCase = new Sqids.SqidsEncoder(new Sqids.SqidsOptions
        {
            MinLength = 10,
            Alphabet = "123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        });///solo usar para los cupones....
        #region Properties
        private readonly IEntityBaseRepository<PreInventoryPorgram_Inventory> _PreInventoryPorgram_InventoryRepository;
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSItemsLot> _SA_POSItemsLotRepository;
        private readonly IEntityBaseRepository<SA_POSPaymentsMethod> _SA_POSPaymentsMethodRepository;
        private readonly IEntityBaseRepository<SA_POSAuditFiles> _SA_POSAuditFilesRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<RetailTypeSalePaymentMethods> _RetailTypeSalePaymentMethods;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Article> _ItemsRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<POSItems_Denied> _POSItems_DeniedRepository;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<RetailTypeFiles> _RetailTypeFilesRepository;
        private readonly IEntityBaseRepository<SpecialOffer> _SpecialOfferRepository;
        private readonly IEntityBaseRepository<SpecialOfferSpecificCustomers> _SpecialOfferSpecificCustomersRepository;
        private readonly IEntityBaseRepository<SpecialOfferSpecificWarehouses> _SpecialOfferSpecificWarehousesRepository;
        private readonly IEntityBaseRepository<RetailPayWeekly> _RetailPayWeeklyRepository;
        private readonly IEntityBaseRepository<RetailDownPaymentPercentages> _RetailDownPaymentPercentagesRepository;
        private readonly IEntityBaseRepository<RetailCustomerTags> _RetailCustomerTagsRespository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoice;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRelation;
        private readonly IEntityBaseRepository<Insaurce> _InsaurceRespository;
        private readonly IEntityBaseRepository<FileExtensions> _FileExtensionsRetail;
        private readonly IEntityBaseRepository<SA_POSCreditPayJoy> _SA_POSCreditPayJoyRetail;
        private readonly IEntityBaseRepository<SA_POSMonthlyPayment> _SA_POSMonthlyPayment;
        private readonly IComboBox _IComboBox;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IEntityBaseRepository<Model.PayJoy_Discount_Tab> _PayJoyDiscountTabRepository;
        private readonly IEntityBaseRepository<Model.Coupons> _CouponsRepository;
        private readonly IEntityBaseRepository<Model.CellPhoneMinutes> _CellPhoneMinutesRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _ConexionesAPIRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<Model.Retail_DownPRangeFinancial> _RDownPRangeFinancialRepository;
        private readonly IEntityBaseRepository<CreSA_POS_Credito> _CreSA_POS_CreditoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IClubPagoService _ClubPagoService;
        private readonly IEntityBaseRepository<User> _userRepository;
        private readonly IStampedServices _IStampedServices;
        private readonly ITiempoAireAPISService _TiempoAireServices;
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IPagoServices _PagoService;
        private readonly IPayJoyService _PayJoyService;
        private readonly IPagoServiciosService _PagoServiciosService;
        private readonly IHitServices _HitServices;
        private readonly IBirdService _IBirdService;
        private readonly IEntityBaseRepository<Model.Retail_DownPRangeFinancial> _Retail_DownPRangeFinancialRepository;
        private readonly IEntityBaseRepository<RetailCustomerTag_PaymentRenference> _RetailCustomerTag_PaymentRenference;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly ICreditPOSService _CreditPOSService;
        private readonly INotificationSMSService _INotificationSMSService;
        private readonly IEntityBaseRepository<BranchTypeSales> _BranchTypeSalesRepository;
        private readonly IEntityBaseRepository<SA_POS_Log> _SA_POS_LogRepository;
        private readonly ICreditInvoiceService _CreditInvoiceService;
        private readonly ITruoraService _TruoraService;
        private readonly IOXXOPayService _OXXOPayService;


        #endregion
        public POSController(
              IEntityBaseRepository<Model.SA_POS> SA_POSRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<SA_POSItemsLot> SA_POSItemsLotRepository
            , IEntityBaseRepository<SA_POSPaymentsMethod> SA_POSPaymentsMethodRepository
            , IEntityBaseRepository<SA_POSAuditFiles> SA_POSAuditFilesRepository
            , IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository
            , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
            , IEntityBaseRepository<RetailTypeSalePaymentMethods> RetailTypeSalePaymentMethods
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Article> ItemsRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<POSItems_Denied> POSItems_DeniedRepository
            , IEntityBaseRepository<Model.Parameter> ParameterRepository
            , IEntityBaseRepository<RetailTypeFiles> RetailTypeFilesRepository
            , IEntityBaseRepository<SpecialOffer> SpecialOfferRepository
            , IEntityBaseRepository<SpecialOfferSpecificCustomers> SpecialOfferSpecificCustomersRepository
            , IEntityBaseRepository<SpecialOfferSpecificWarehouses> SpecialOfferSpecificWarehousesRepository
            , IEntityBaseRepository<RetailPayWeekly> RetailPayWeeklyRepository
            , IEntityBaseRepository<RetailDownPaymentPercentages> RetailDownPaymentPercentagesRepository
            , IEntityBaseRepository<RetailCustomerTags> RetailCustomerTagsRespository
            , IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<SA_POSInvoice> SA_POSInvoice
            , IEntityBaseRepository<ArticleTaxes> ArticleTaxesRelation
            , IEntityBaseRepository<Insaurce> InsaurceRespository
            , IEntityBaseRepository<FileExtensions> FileExtensionsRetail
            , IEntityBaseRepository<SA_POSCreditPayJoy> SA_POSCreditPayJoyRetail
            , IEntityBaseRepository<SA_POSMonthlyPayment> SA_POSMonthlyPayment
            , IEntityBaseRepository<Model.PayJoy_Discount_Tab> PayJoyDiscountTabRepository
            , IEntityBaseRepository<Model.Coupons> CouponsRepository
            , IEntityBaseRepository<Model.CellPhoneMinutes> CellPhoneMinutesRepository
            , IEntityBaseRepository<ExternalConnection> ConexionesAPIRepository
            , IEntityBaseRepository<PreInventoryPorgram_Inventory> PreInventoryPorgram_InventoryRepository
            , IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            , IComboBox IComboBox
            , Sqids.SqidsEncoder sqids
            , IEntityBaseRepository<CreSA_POS_Credito> CreSA_POS_CreditoRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<Model.Retail_DownPRangeFinancial> RDownPRangeFinancialRepository
            , PolicyService IPolicyService
            , IClubPagoService ClubPagoService
            , IEntityBaseRepository<Model.Retail_DownPRangeFinancial> Retail_DownPRangeFinancialRepository
            , IEntityBaseRepository<User> userRepository
            , IEntityBaseRepository<RetailCustomerTag_PaymentRenference> RetailCustomerTag_PaymentRenference
            , IEntityBaseRepository<Roles> RolesRepository
            , IPagoServices PagoService
            , IStampedServices IStampedServices
            , ITiempoAireAPISService TiempoAireServices
            , IPayJoyService PayJoyService
            , IHitServices HitServices
            , IPagoServiciosService PagoServiciosService
            , IBirdService IBirdService
            , ICreditInfoService CreditInfoService
            , ICreditPOSService CreditPOSService
            , INotificationSMSService INotificationSMSService
            , IEntityBaseRepository<BranchTypeSales> BranchTypeSalesRepository
            , IEntityBaseRepository<SA_POS_Log> SA_POS_LogRepository
            , ICreditInvoiceService CreditInvoiceService
            , ITruoraService TruoraService
            , IOXXOPayService OXXOPayService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _SA_POSItemsLotRepository = SA_POSItemsLotRepository;
            _SA_POSPaymentsMethodRepository = SA_POSPaymentsMethodRepository;
            _SA_POSAuditFilesRepository = SA_POSAuditFilesRepository;
            _CustomerRepository = CustomerRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _RetailTypeSalePaymentMethods = RetailTypeSalePaymentMethods;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _ItemsRepository = ItemsRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _POSItems_DeniedRepository = POSItems_DeniedRepository;
            _ParameterRepository = ParameterRepository;
            _RetailTypeFilesRepository = RetailTypeFilesRepository;
            _SpecialOfferRepository = SpecialOfferRepository;
            _IComboBox = IComboBox;
            _sqids = sqids;
            _SpecialOfferSpecificCustomersRepository = SpecialOfferSpecificCustomersRepository;
            _SpecialOfferSpecificWarehousesRepository = SpecialOfferSpecificWarehousesRepository;
            _RetailPayWeeklyRepository = RetailPayWeeklyRepository;
            _RetailDownPaymentPercentagesRepository = RetailDownPaymentPercentagesRepository;
            _RetailCustomerTagsRespository = RetailCustomerTagsRespository;

            _InvoiceRepository = InvoiceRepository;
            _SA_POSInvoice = SA_POSInvoice;
            _ArticleTaxesRelation = ArticleTaxesRelation;
            _IStampedServices = IStampedServices;
            _InsaurceRespository = InsaurceRespository;
            _FileExtensionsRetail = FileExtensionsRetail;
            _SA_POSCreditPayJoyRetail = SA_POSCreditPayJoyRetail;
            _PayJoyDiscountTabRepository = PayJoyDiscountTabRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _CouponsRepository = CouponsRepository;
            _TiempoAireServices = TiempoAireServices;
            _CellPhoneMinutesRepository = CellPhoneMinutesRepository;
            _ConexionesAPIRepository = ConexionesAPIRepository;
            _IPolicyService = IPolicyService;

            _PreInventoryPorgram_InventoryRepository = PreInventoryPorgram_InventoryRepository;
            _RDownPRangeFinancialRepository = RDownPRangeFinancialRepository;
            _ClubPagoService = ClubPagoService;
            _PayJoyService = PayJoyService;
            _CreSA_POS_CreditoRepository = CreSA_POS_CreditoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreProductoRepository = CreProductoRepository;
            _userRepository = userRepository;
            _PagoService = PagoService;
            _Retail_DownPRangeFinancialRepository = Retail_DownPRangeFinancialRepository;
            _RetailCustomerTag_PaymentRenference = RetailCustomerTag_PaymentRenference;
            _PagoServiciosService = PagoServiciosService;
            _RolesRepository = RolesRepository;
            _HitServices = HitServices;
            _IBirdService = IBirdService;
            _CreditInfoService = CreditInfoService;
            _SA_POSMonthlyPayment = SA_POSMonthlyPayment;
            _CreditPOSService = CreditPOSService;
            _INotificationSMSService = INotificationSMSService;
            _BranchTypeSalesRepository = BranchTypeSalesRepository;
            _SA_POS_LogRepository = SA_POS_LogRepository;
            _CreditInvoiceService = CreditInvoiceService;
            _TruoraService = TruoraService;
            _OXXOPayService = OXXOPayService;
        }

        // GET: Sales/POS
        #region Actions
        public ActionResult Index(string GenerateTicketId)
        {


           

            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Detail";

            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now.Date;
            List<POSVM> Lst_POS = new List<POSVM>();
            bool UserAdmin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro") || User.IsInRole("POS_Admin"); 


            int? PlazaId = null, ZonaId = null, BranchOfficeId = null, UserId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

            if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;
            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            bool DaysAgo = User.IsInRole("Rol_DiasAtras");
            if (DaysAgo)
            {
                var Days = int.Parse(_ParameterRepository.GetParameter("Admin", "DefaultRol_DiasAtras"));
                DateStart = DateTime.Today.AddDays(-Days);
            }


            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            if (User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Coordinador"))
            {

                var MaximumDaysSwapPayJoy = CompanyData.CompanyConfigPOS.MaximumDaysSwapPayJoy;

                var PosData = _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, null, null, BranchOfficeId, PlazaId, ZonaId, "", null, null, null, null);

                foreach (var POS in PosData)
                    Lst_POS.Add(new POSVM(POS, MaximumDaysSwapPayJoy,null) { Id_C = _sqids.Encode(POS.Id) });
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, true, true);

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, CompanyData.CompanySystemAlteration.Branch);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.PosReturn = (User.IsInRole("POS_Dev") || User.IsInRole("Admin"));
            ViewBag.PosCancel = (User.IsInRole("POS_Cancelar") || User.IsInRole("Admin"));
            ViewBag.PosCancelPayjoy = (User.IsInRole("POS_CancelarPayJoy") || User.IsInRole("Admin"));
            ViewBag.PoscCancelApartado = (User.IsInRole("POS_CancelarApartado") || User.IsInRole("Admin"));
            ViewBag.PosSwap = (User.IsInRole("POS_Swap") || User.IsInRole("Admin"));
            ViewBag.TicketId = GenerateTicketId;

            ViewBag.MaximunDaysToCancel = CompanyData?.CompanyConfigPOS.MaximumDaysCancel;
            ViewBag.MaximumDaysCancelPayjoy = CompanyData?.CompanyConfigPOS.MaximumDaysCancelPayjoy;
            ViewBag.MaximunDaysToReturn = CompanyData?.CompanyConfigPOS.MaximumDaysReturn;
            ViewBag.CmbStatus = CbmSatus;
            ViewBag.POS_ActualizarImei = (User.IsInRole("POS_ActualizarImei") || User.IsInRole("Admin"));
            ViewBag.POS_CancelarLessPago = (User.IsInRole("POS_CancelarLessPago") || User.IsInRole("Admin"));
            ViewBag.RFC = CompanyData.RFC;

            return View(Lst_POS);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, List<POSStatus> StatusId)
        {

            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Detail";

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            ViewBag.RFC = CompanyData.RFC;
            //IEnumerable<POSVM> Lst_POS = new List<POSVM>();

            bool UserAdmin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro") || User.IsInRole("POS_Admin");
            int? PlazaId = null, ZonaId = null, UserId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));


            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;


            bool DaysAgo = User.IsInRole("Rol_DiasAtras");

            if (DaysAgo)
            {
                var Days = int.Parse(_ParameterRepository.GetParameter("Admin", "DefaultRol_DiasAtras"));
                DateStart = DateTime.Today.AddDays(-Days);
            }


            var MaximumDaysSwapPayJoy = CompanyData.CompanyConfigPOS.MaximumDaysSwapPayJoy;


       var   Lst_POS = _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, CustomerId, RetailTypeSale, BranchOfficeId, PlazaId, ZonaId, Folio, null, null, null, StatusId)
                .Select(POS=> new POSVM(POS, MaximumDaysSwapPayJoy,null) { Id_C = _sqids.Encode(POS.Id) });

            //foreach (var POS in PosDatas)
            //    Lst_POS.Add(new POSVM(POS, MaximumDaysSwapPayJoy) { Id_C = _sqids.Encode(POS.Id) });

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, true, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, CompanyData.CompanySystemAlteration.Branch);

            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.PosReturn = (User.IsInRole("POS_Dev") || User.IsInRole("Admin"));
            ViewBag.PosCancel = (User.IsInRole("POS_Cancelar") || User.IsInRole("Admin"));
            ViewBag.PosCancelPayjoy = (User.IsInRole("POS_CancelarPayJoy") || User.IsInRole("Admin"));
            ViewBag.PoscCancelApartado = (User.IsInRole("POS_CancelarApartado") || User.IsInRole("Admin"));

            ViewBag.UserAdmin = UserAdmin;
            ViewBag.TicketId = null;
            ViewBag.PosSwap = (User.IsInRole("POS_Swap") || User.IsInRole("Admin"));
            ViewBag.POS_ActualizarImei = (User.IsInRole("POS_ActualizarImei") || User.IsInRole("Admin"));


            ViewBag.MaximunDaysToCancel = CompanyData?.CompanyConfigPOS.MaximumDaysCancel;
            ViewBag.MaximumDaysCancelPayjoy = CompanyData?.CompanyConfigPOS.MaximumDaysCancelPayjoy;
            ViewBag.MaximunDaysToReturn = CompanyData?.CompanyConfigPOS.MaximumDaysReturn;
            ViewBag.CmbStatus = CbmSatus;
            ViewBag.POS_CancelarLessPago = (User.IsInRole("POS_CancelarLessPago") || User.IsInRole("Admin"));

            return View(Lst_POS);
        }

        public ActionResult Create(int? FromReturnId, int? CustomerReturnId, decimal? AmountReturnMXN, string cre = "", int? RetailTypeSaleId = 0)
        {

            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";

            var comapany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);

            POSVM vm = new POSVM
            {
                RequireInvoice = false,
                BranchOfficeId = CurrentUserWarehouseId,
                CanYouChangeBranch = User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin") || User.IsInRole("POS_Coordinador") || User.IsInRole("POS_Admin_Retiro")
                ,
                POSInvoiceDataVM = new POSInvoiceDataVM()
                {
                    SAT_PaymentMethodId = 1,//PUE

                },
                Cat_CustomerId = CustomerReturnId,
                FromReturnId = FromReturnId,
                CustomerReturnId = CustomerReturnId,
                AmountReturnMXN = AmountReturnMXN,
                SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana,
                companyRFC = comapany.RFC

            };




            ViewBag.Action = "Create";

            vm.POS_CreditoTotalVM = CheckCT(cre);

            if (vm.POS_CreditoTotalVM != null) {
                if (RetailTypeSaleId != 0)
                {
                    vm.RetailTypeSaleId = RetailTypeSaleId.Value;
                } else
                {
                    vm.RetailTypeSaleId = Helpers.Credit.CreditPOSHelper.TipoDeVenta((int)vm.POS_CreditoTotalVM.CreditoId);
                }
                vm.POS_CreditoTotalVM.RetailTypeSaleId = vm.RetailTypeSaleId.Value;
                ViewBag.CreditStep = 3;
            }

            ViewBag.loock = Utilities.POSLoock(CurrentUserWarehouseId, comapany.CompanyConfigPOS.IsBranchBlocked, comapany.CompanyConfigPOS.DayBlocked);
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.Sale);




            GetViewBags();

            // Módulo de Crédito
            ViewBag.TemplateCreditoId_FK = 0;
            ViewBag.UsarTemplateCredito = _CreditInfoService.ParamValueBoolean("Operacion", "UsarTemplateCredito").Value.ToString().ToLower();

            var Warehouse = _WarehouseRepository.All.AsNoTracking().Where(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
            if (Warehouse != null)
            {
                if (Warehouse.Cre_TemplateCredito_FK != null)
                {
                    ViewBag.TemplateCreditoId_FK = Warehouse.Cre_TemplateCredito_FK.Value;
                }
            }
            if (vm.POS_CreditoTotalVM != null)
            {
                bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;
                if (SalesWithin_Soriana)
                {
                    SetRetailTypeSaleForCreditoTotal(vm.POS_CreditoTotalVM.RetailTypeSaleId);
                }

            }

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(POSVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";

            var companyData = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            try
            {
               


                    if (!ModelState.IsValid)
                { Helpers.Credit.CreditPOSHelper.LogError(Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId); goto _return; }


                if (vm.FinancialCompany != null) {
                    if (vm.FinancialCompany == FinancialCompanies.CreditoTotal)
                    {
                        if (vm.POS_CreditoTotalVM != null)
                        {
                            int OperacionCreditoTotal = Convert.ToInt32(vm.POS_CreditoTotalVM.OperationType);
                            switch (OperacionCreditoTotal)
                            {
                                case 0: // Pago
                                    if (!CT_AllowPayment(vm.POS_CreditoTotalVM, CurrentUserId))
                                    {
                                        ModelState.AddModelError("", ViewBag.CT_PaymentError);
                                        goto _return;
                                    }
                                    break;
                                case 1: // Venta
                                    if (!CT_ValidateCreditSale(Convert.ToInt32(vm.PosItems[0].ItemId.Value))) {
                                        ModelState.AddModelError("", ViewBag.CT_CreditStatusError);
                                        goto _return;
                                    }
                                    if (!CT_ValidateCreditStatus(vm.POS_CreditoTotalVM, CurrentUserId))
                                    {
                                        ModelState.AddModelError("", ViewBag.CT_CreditStatusError);
                                        goto _return;
                                    }
                                    break;
                            }
                        }
                    }

                }

                // Validación del campo TAG si el tipo de venta es PayJoy
                if (vm.FinancialCompany == FinancialCompanies.PayJoy)
                {
                    if (vm.POSCreditPayJoyVM != null &&
                        !string.IsNullOrEmpty(vm.POSCreditPayJoyVM.TAG) &&
                        !System.Text.RegularExpressions.Regex.IsMatch(vm.POSCreditPayJoyVM.TAG, "^[a-zA-Z]+$"))
                    {
                        ModelState.AddModelError("", "El TAG solo puede contener letras (A-Z, a-z) cuando la venta es PayJoy.");
                        goto _return;
                    }
                }


                if (((vm.FinancialCompany == FinancialCompanies.PayJoy ||
                    vm.FinancialCompany==FinancialCompanies.Otros ||
                    vm.FinancialCompany==FinancialCompanies.LessPago
                    ) && 
                    vm.POSCreditPayJoyVM != null))
                {
                    var PayWeekly = _RetailPayWeeklyRepository.GetSingle(a => a.Id == vm.POSCreditPayJoyVM.WeeksToSettlePaymentId && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (PayWeekly == null)
                    {
                        ModelState.AddModelError("", string.Format("{0}", Resource.AnUnexpectedError));
                        goto _return;
                    }

                    vm.POSCreditPayJoyVM.WeeksToSettlePayment = Convert.ToInt32(PayWeekly.Code);


                }

                for (int i = 0; i < vm.PosItems.Count(); i++)
                {
                    int ItemId = vm.PosItems[i].ItemId.Value;
                    var ItemData = _ItemsRepository.GetSingle(a => a.Id == ItemId && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (ItemData == null)
                    {
                        ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                        continue;
                    }

                    if (ItemData.Serialized)
                    {
                        int WHS_WarehouseLotItemId = vm.PosItems[i].WHS_WarehouseLotItemId.Value;
                        var SerieData = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WHS_WarehouseLotItemId &&
                                                                      a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK==vm.BranchOfficeId &&
                                                                      a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                        if (SerieData == null)
                        {
                            ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                            continue;
                        }

                        if (SerieData.Finished || SerieData.CurrentQuantity <= 0)
                        {
                            ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.Overstock);
                            continue;
                        }



                        List<POSItemsLotVM> ItemLotSerial = new List<POSItemsLotVM>
                            {
                                new POSItemsLotVM()
                                {
                                    WHS_LotItemId=SerieData.Id,
                                    Quantity=1,
                                    SpecificCost=SerieData.Warehouse_Lot.UnitCost
                                }
                            };

                        vm.PosItems[i].Lst_SA_POSItemsLot = ItemLotSerial;
                    }
                    else
                    {
                        //lote o servicio
                        if (ItemData.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 2))//2=PT 4=servicio
                        {
                            int WHS_WarehouseItemId = vm.PosItems[i].WHS_WarehouseItemId.Value;
                            var lotData = _WarehouseItemRepository.GetSingle(a => a.Id == WHS_WarehouseItemId && a.WHS_WarehouseId_FK==vm.BranchOfficeId);

                            if (lotData == null)
                            {
                                ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                                continue;
                            }


                            if (lotData.Quantity <= 0)
                            {
                                ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.Overstock);
                                continue;
                            }
                            List<POSItemsLotVM> Lst_ItemLot = new List<POSItemsLotVM>();




                            var Lots = lotData.Warehouse_Lot.Where(a => a.Warehouse_LotItem.Any(b => b.CurrentQuantity > 0))
                                                            .OrderBy(a => a.Created_Date)
                                                            .ToList();
                            decimal QuantityToDeliver = vm.PosItems[i].Quantity ?? 0;

                            foreach (var Lot in Lots)
                            {
                                if (QuantityToDeliver == 0)
                                    break;

                                foreach (var lotItem in Lot.Warehouse_LotItem)
                                {
                                    if (QuantityToDeliver == 0)
                                        break;

                                    decimal ItemLotQuantity = 0;
                                    if (lotItem.CurrentQuantity <= QuantityToDeliver)
                                    {
                                        ItemLotQuantity = lotItem.CurrentQuantity;
                                        QuantityToDeliver -= ItemLotQuantity;
                                    }
                                    else
                                    {
                                        ItemLotQuantity = QuantityToDeliver;
                                        QuantityToDeliver -= QuantityToDeliver;
                                    }

                                    Lst_ItemLot.Add(new POSItemsLotVM()
                                    {
                                        Quantity = ItemLotQuantity,//QuantityToDeliver,
                                        WHS_LotItemId = lotItem.Id,
                                        SpecificCost = lotItem.Warehouse_Lot.UnitCost

                                    });
                                }
                            }

                            vm.PosItems[i].Lst_SA_POSItemsLot = Lst_ItemLot;
                        }
                        else
                        {
                            //servicio
                            vm.PosItems[i].Service = true;
                        }


                    }
                    vm.PosItems[i].AverageCost = ItemData.AverageCost;
                }


                decimal ToPay = vm.PosItems.Sum(a => a.Subtotal) ?? 0;
                int DaysToPay = 0;
                decimal DownPaymentPercentage = 0;
                switch (vm.FinancialCompany)
                {
                    case FinancialCompanies.CreditoTotal:
                        ToPay = vm.POS_CreditoTotalVM.PagoInicial ?? 0;
                        break;
                    default:
                        break;
                }
                decimal Paid = vm.Lst_PaymentMethods.Where(a => a.Pay).Sum(a => a.Amount.Value * a.ExchangeRate.Value);
                var RetailTypeSaleData = _RetailTypeSaleRepository.FindBy(a => a.Id == vm.RetailTypeSaleId)
                                                                  .AsNoTracking()
                                                                  .FirstOrDefault();

                if (RetailTypeSaleData == null)
                {
                    ModelState.AddModelError("", "No es posible hacer la operacion, favor de empezar desde el inicio");
                    goto _return;
                }

                if (RetailTypeSaleData.Invoice == false)
                    vm.RequireInvoice = false;
                

                if (RetailTypeSaleData.ItsALayaway == false)
                {
                    if ((ToPay - Paid) >= 1)
                        ModelState.AddModelError("", "EL monto a pagar con el monto pagado no son iguales");
                }
                else
                {
                    var ItemIds = vm.PosItems.Select(b => b.ItemId).ToList();
                    var Items = _ItemsRepository.FindBy(a => ItemIds.Contains(a.Id) && a.Cat_CompanyId_FK == CurrentCompanyId);

                    if (Items.Any() && Items.Any(a => a.SubGroup.Group.RetailDownPaymentPercentages != null))
                    {
                        var config = Items.Where(a => a.SubGroup.Group.RetailDownPaymentPercentages != null).FirstOrDefault();
                        DownPaymentPercentage = config.SubGroup.Group.RetailDownPaymentPercentages.Percentage;
                        DaysToPay = config.SubGroup.Group.RetailDownPaymentPercentages.Days;
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se econtraron porcentajes de enganche, favor de contactar a Administración");
                        goto _return;

                    }


                    var TopayTemp = ToPay;

                    var SuggestedPayment = (ToPay * DownPaymentPercentage);// _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyConfigPOS.DownPaymentPercentage;
                    SuggestedPayment /= 100;

                    if (SuggestedPayment > Paid)
                        ModelState.AddModelError("", string.Format("El enganche debe ser de almenos {0}% que equivalen: {1}", DownPaymentPercentage, ToPay));

                    if ((ToPay - Paid) <= 0)
                        ModelState.AddModelError("", string.Format("Si el pago es del 100%, favor de cambiar a una venta de contado"));

                }

             

                   
                        if (RetailTypeSaleData.MaximumAmountPerPayment != null && RetailTypeSaleData.MaximumAmountPerPayment > 0)
                        {
                            if (RetailTypeSaleData.MaximumAmountPerPayment < ToPay)
                                ModelState.AddModelError("", string.Format("El total rebasa el monto maximo por operacion ({0})", RetailTypeSaleData.MaximumAmountPerPayment));
                        }


                if (RetailTypeSaleData.Withdrawal)
                {
                    vm.Withdrawal = RetailTypeSaleData.Withdrawal;
                    var DateStart =new DateTime(DateTime.Now.Year,DateTime.Now.Month,DateTime.Now.Day,5,0,0);
                    var DateEnd = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 3, 0, 0).AddDays(1);

                    var RetailPaymentMethodIds = RetailTypeSaleData.RetailTypeSalePaymentMethods.Select(a => a.RetailPaymentMethodId_FK);


                    var currentAmountCash = _SA_POSPaymentsMethodRepository.FindBy(a =>
                                            a.SA_POS.Created_Date >= DateStart &&
                                            a.SA_POS.Created_Date < DateEnd &&
                                            (a.SA_POS.Status == POSStatus.VentaCerrada || 
                                            a.SA_POS.Status == POSStatus.VentaTerminada ) &&
                                            a.SA_POS.RetailTypeSale.ItsACancel==false &&
                                            RetailPaymentMethodIds.Contains(a.Cat_RetailPaymentMethodId_FK) &&
                                            a.SA_POS.Cat_BranchOfficeId_FK == vm.BranchOfficeId
                                            ).Sum(a => (decimal?)a.AmountMXN) ?? 0;



                    if ( currentAmountCash < ToPay)
                    {
                        ModelState.AddModelError("PosItems[0].Price", "No hay suficiente efectivo en caja");
                      goto  _return;
                    }

                }

             
                
                    if ((RetailTypeSaleData.FinancialCompanyData == FinancialCompanies.PayJoy ||
                    RetailTypeSaleData.FinancialCompanyData == FinancialCompanies.Otros  ||
                    RetailTypeSaleData.FinancialCompanyData == FinancialCompanies.LessPago
                    ) && 
                    vm.POSCreditPayJoyVM != null)
                    {
                        if ( !string.IsNullOrEmpty(vm.POSCreditPayJoyVM.TAG))
                        {
                            bool TagExist = _RetailCustomerTagsRespository.CodeExists(vm.POSCreditPayJoyVM.TAG, null, CurrentCompanyId, false);

                            if (TagExist)
                                ModelState.AddModelError("", "El tag Ingresado ya existe en la base de datos");
                        }
                    }

                    if (RetailTypeSaleData.FinancialCompanyData == FinancialCompanies.AmigoPaguito && RetailTypeSaleData.Code == "CREDITOTEL")
                    {///aqui nos interesa el folio del contrato
                        if (vm.POSCreditPayJoyVM != null && !string.IsNullOrEmpty(vm.POS_TelcelVM.Folio))
                        {
                            bool TagExist = _RetailCustomerTagsRespository.CodeExists(vm.POS_TelcelVM.Folio, null, CurrentCompanyId, true);

                            if (TagExist)
                                ModelState.AddModelError("", "El Contrato Ingresado ya existe en la base de datos");
                        }
                    }

                if (RetailTypeSaleData.IsItSellingTelephoneRecharges &&  
                    RetailTypeSaleData.ExternalConnection!=null&&
                    RetailTypeSaleData.ExternalConnection.Code== "ARCADIAL")
                {
                    var PosItemExternal = vm.PosItems.FirstOrDefault(a => !string.IsNullOrEmpty(a.External_SKU));

                    var ExternalSKU = _CellPhoneMinutesRepository.ExternalSKU(null, PosItemExternal.External_SKU, false, CurrentCompanyId); ;

                    if (ExternalSKU == null)
                    {
                        ModelState.AddModelError("", "Error registro SKU Externo, favor de contactar a soporte!");
                        goto _return;
                    }
                    else
                    {
                        vm.PosItems.FirstOrDefault(a => !string.IsNullOrEmpty(a.External_SKU)).Cat_CellPhoneMinutesId = ExternalSKU.Id;
                    }
                }

                


                var FoliosRegreso = vm.Lst_PaymentMethods.Where(a => a.ReturnPOSId != null && a.Pay).FirstOrDefault();
                if (FoliosRegreso != null)
                {
                    var dataPos = _SA_POSRepository.GetSingle(a => a.Id == FoliosRegreso.ReturnPOSId &&
                                                             a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             a.Cat_BranchOfficeId_FK == vm.BranchOfficeId &&
                                                             a.RetailTypeSale.ItsAReturn &&
                                                             !a.Return_SA_POSPaymentsMethod.Any()
                                                             );

                    if (dataPos == null)
                        ModelState.AddModelError("", "El folio de la devolución que uso para pagar, ya fue usada en otra venta");
                }


                var BranchData = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (BranchData == null)
                    ModelState.AddModelError("", "Error al obtener la sucursal");
                else
                {
                    if (BranchData.SalesWithin_Soriana)
                    {
                        if (vm.Lst_PaymentMethods.Any(a => a.GenerateCoupon == true || a.ItsCounpon == true))
                            ModelState.AddModelError("", "En este tipo de venta NO se permiten descuentos/Cupones !");

                        if (!vm.Lst_PaymentMethods.Any(a => a.ItsClubPago))
                            ModelState.AddModelError("", "En este tipo de venta es obligatorio pagar con clubpago!");
                        if(string.IsNullOrEmpty(BranchData.SorianaID))
                            ModelState.AddModelError("", "El almacen no cuenta con un identificador valido de Soriana, favor de contactar a soporte");
                    }
                    else
                    {
                        if (vm.Lst_PaymentMethods.Any(a => a.ItsClubPago))
                            ModelState.AddModelError("", "No es posible hacer este tipo de venta en esta sucursal!");
                    }
                }

                ///Validar cupones
                if(vm.Lst_PaymentMethods.Any(a => a.ItsCounpon == true && a.GenerateCoupon!=true && !string.IsNullOrEmpty(a.Reference)) && vm.GenerateCoupon==false)
                {
                   var cuopons= vm.Lst_PaymentMethods.Where(a => a.ItsCounpon == true && a.GenerateCoupon != true);
                    foreach(var coupon in cuopons)
                    {
                        if (coupon.SA_CouponId == null)
                        {
                            ModelState.AddModelError("", "No se pudo validar el cupon usado, favor de intentar de nuevo");
                            goto _return;
                        }

                       var CouponData= _CouponsRepository.FindBy(a => a.Id == coupon.SA_CouponId)
                                          .AsNoTracking()
                                          .FirstOrDefault();

                        if (CouponData == null)
                        {
                            ModelState.AddModelError("", "No se pudo validar el cupon usado, favor de intentar de nuevo");
                            goto _return;
                        }
                        if (CouponData.Used)
                        {
                            ModelState.AddModelError("", "El cupon ya fue usado");
                            goto _return;
                        }

                        if (CouponData.Amount<coupon.Amount)
                        {
                            ModelState.AddModelError("", "Monto de cupon no valido");
                            goto _return;
                        }
                    }

                }
                //// Validar el numero de pagos por dia/ cuando son abonos
                
                if (vm.TypeSaleItsAPayment==true && RetailTypeSaleData.IsMaxPaymentPerDay)
                {
                    var hoy = DateTime.Today;
                    var pagos_realizados = _SA_POSMonthlyPayment.FindBy(x =>
                                                x.Tag == vm.POSMonthlyPaymentVM.Tag &&
                                                x.Created_Date >= hoy &&
                                                x.Created_Date < DbFunctions.AddDays(hoy, 1)
                                                ).ToList();
                   
                    int pagosHechos = pagos_realizados.Count();
                    int? limite = RetailTypeSaleData.MaxPaymentPerDay;

                    if (pagosHechos >= limite)
                    {
                        ModelState.AddModelError("", "EL PAGO AL TAG SUPERA EL LIMITE POR DÍA, FAVOR DE CONTACTAR A ADMINISTRACIÓN.");
                        goto _return;
                    }
                }


                if (!ModelState.IsValid)
                { Helpers.Credit.CreditPOSHelper.LogError(Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId); goto _return; }


                int? NewPosId = null, _CouponId = null;
                decimal NewPosTotal = 0;
                string PhoneNumber_Customer = "";

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    SA_POS NewPOs = new SA_POS();


                    vm.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "Vouchers");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);

                    #region Prospect
                    /*
                     * -- Pregunta --
                     * ¿Se agregarán los datos de los clientes de créditos a la tabla de clientes del ERP?
                     */
                    if (vm.FinancialCompany != null && 
                        (vm.FinancialCompany == FinancialCompanies.PayJoy || 
                        vm.FinancialCompany == FinancialCompanies.AmigoPaguito ||
                        vm.FinancialCompany==FinancialCompanies.LessPago ||
                        vm.FinancialCompany==FinancialCompanies.Otros
                        ))
                        
                    {
                        if (vm.Cat_ProspectId == null)
                        {
                            var Prospect = _CustomerRepository.GetSingle(a => a.Id == vm.Cat_ProspectId);

                            if (Prospect == null)
                            {
                                string prospectName = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.ProspectName : vm.POSCreditPayJoyVM.ProspectName;
                                string phoneNumber = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.PhoneNumber : vm.POSCreditPayJoyVM.PhoneNumber;
                                string email = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Email : vm.POSCreditPayJoyVM.Email;
                                string lastName = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.LastName : vm.POSCreditPayJoyVM.LastName;
                                string motherLastName = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.MothersLastName : vm.POSCreditPayJoyVM.MothersLastName;
                                string street = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Street : vm.POSCreditPayJoyVM.Street;
                                string outnumber = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Outdoor : vm.POSCreditPayJoyVM.Outdoor;
                                string postalCode = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.PostalCode : vm.POSCreditPayJoyVM.PostalCode;
                                string colony = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Colony : vm.POSCreditPayJoyVM.Colony;
                                int? City = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Cat_CityId : vm.POSCreditPayJoyVM.Cat_CityId;
                                vm.Cat_ProspectId = NewProspect(vm, prospectName, phoneNumber, email, lastName, motherLastName, street, outnumber, postalCode, colony, City, null, null, null, null, null);
                                PhoneNumber_Customer = phoneNumber;
                            }

                        }
                        else
                        {
                            var Prospect = _CustomerRepository.GetSingle(a => a.Id == vm.Cat_ProspectId);
                            string phoneNumber = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM?.PhoneNumber : vm.POSCreditPayJoyVM?.PhoneNumber;
                            string street = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Street : vm.POSCreditPayJoyVM.Street;
                            string outnumber = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Outdoor : vm.POSCreditPayJoyVM.Outdoor;
                            string postalCode = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.PostalCode : vm.POSCreditPayJoyVM.PostalCode;
                            string colony = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Colony : vm.POSCreditPayJoyVM.Colony;
                            int? City = (vm.FinancialCompany == FinancialCompanies.AmigoPaguito) ? vm.POS_TelcelVM.Cat_CityId : vm.POSCreditPayJoyVM.Cat_CityId;

                            var ProspectVM = new ProspectVM(Prospect)
                            {

                                PhoneNumber = phoneNumber,
                                OutdoorNumber = outnumber,
                                PostalCode = postalCode,
                                Colony = colony,
                                Street = street,
                                Cat_CityId = City


                            };

                            Prospect.UpdateProspect(ProspectVM, CurrentUserId, false, CurrentCompanyId, false);
                            _CustomerRepository.Edit(Prospect);
                            _unitOfWork.Commit();
                            PhoneNumber_Customer = phoneNumber;
                        }

                    }
                    else
                    {
                        if (vm.Cat_ProspectId == null)
                        {
                            string prospectName = vm.ProspectName;
                            string phoneNumber = vm.ProspectPhone;
                            string email = vm.ProspectEmail;
                            if (prospectName != null && phoneNumber != null && email != null)
                            {
                                vm.Cat_ProspectId = NewProspect(vm, prospectName, phoneNumber, email, "", "", "", "", "", "", null, null, null, null, null, null);
                            }
                            //_CustomerRepository.Edit(Prospect);
                            //_unitOfWork.Commit();
                            PhoneNumber_Customer = phoneNumber;

                        }


                    }



                    #endregion


                    #region Mnejo de coupones pay Payjoy
                    Model.Coupons CouponData = null;
                    if (!BranchData.SalesWithin_Soriana)
                    {


                        if (vm.Lst_PaymentMethods.Any(a => a.ItsCounpon == true))
                        {
                            if (vm.FinancialCompany != null && vm.Lst_PaymentMethods.Any(a => a.GenerateCoupon == true))
                            {
                                decimal _DownPaymentAmount = 0;
                                switch (vm.FinancialCompany)
                                {
                                    case FinancialCompanies.PayJoy:
                                    case FinancialCompanies.Otros:
                                        _DownPaymentAmount = vm.POSCreditPayJoyVM.DownPaymentAmount.Value;
                                        break;
                                    case FinancialCompanies.CreditoTotal:
                                        _DownPaymentAmount = vm.POS_CreditoTotalVM.DownPaymentAmount.Value;

                                        break;
                                    case FinancialCompanies.AmigoPaguito:
                                        _DownPaymentAmount = vm.POS_TelcelVM.DownPaymentAmount.Value;

                                        break;

                                }

                                var CouponId = GenerateCoupon(vm.FinancialCompany.Value, vm.BranchOfficeId.Value, vm.Cat_CustomerId.Value, true, _DownPaymentAmount, vm.PosItems);
                                if (CouponId < 0)
                                {
                                    ModelState.AddModelError("", "Ocurrio un error al intentar aplicar el descuento, intente mas tarde");
                                    goto _return;
                                }

                                CouponData = _CouponsRepository.GetSingle(a => a.Id == CouponId);
                                vm.Lst_PaymentMethods.Where(a => a.ItsCounpon == true && a.GenerateCoupon == true).FirstOrDefault().SA_CouponId = CouponId;

                            }
                            else
                            {

                                if (vm.Lst_PaymentMethods.Any(a => a.SA_CouponId != null))
                                {
                                    int _couponId = vm.Lst_PaymentMethods.Where(a => a.SA_CouponId != null).FirstOrDefault().SA_CouponId.Value;
                                    CouponData = _CouponsRepository.GetSingle(a => a.Id == _couponId);

                                }
                            }


                        }

                        if (vm.Lst_PaymentMethods.Any(a => a.GenerateCoupon == true || a.SA_CouponId != null))
                        {
                            if (CouponData == null)
                            {
                                ModelState.AddModelError("", "Ocurrio un error al intentar aplicar el descuento, intente mas tarde");
                                goto _return;
                            }

                            _CouponId = CouponData.Id;
                            //if (vm.Lst_PaymentMethods.Any(a => a.GenerateCoupon == true))
                            //    CouponData.SA_POS_OririginId_FK = NewPOs.Id;
                        }

                    }




                    #endregion
                    var POSType = companyData.CompanySystemAlteration.POSType;
                    NewPOs.NewPOs(vm, CurrentUserId, true, CurrentCompanyId, pathString, POSType);
                    NewPOs.SwapOriginPOSId_FK = vm.SA_POS_OriginId;



                    if (RetailTypeSaleData.ItsALayaway == true)
                    {
                        NewPOs.PayBefore = DateTime.Now.AddDays(DaysToPay);
                        NewPOs.PendingPayment = NewPOs.Total - NewPOs.SA_POSPaymentsMethod.Sum(a => a.AmountMXN);
                    }



                    _SA_POSRepository.Add(NewPOs);
                    _unitOfWork.Commit();

                    if (CouponData != null)
                    {
                        //_CouponId = CouponData.Id;
                        CouponData.Used = true;
                        CouponData.Modified_Date = DateTime.Now;
                        CouponData.Modified_User = CurrentUserId;
                        _CouponsRepository.Edit(CouponData);
                    }
                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);
                    _unitOfWork.Commit();

                    #region Descuento de lotes y manejo de historico
                    var PoItemsWithLotSerie = vm.PosItems.Where(a => a.Service != true);
              
                    foreach (var PosItem in PoItemsWithLotSerie)
                    {
                        foreach (var PosItemLot in PosItem.Lst_SA_POSItemsLot)
                        {
                            int _WHS_LotItemId = PosItemLot.WHS_LotItemId;
                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == _WHS_LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);

                            //if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= PosItemLot.Quantity)
                            //{
                            Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - PosItemLot.Quantity, CurrentUserId);
                            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - PosItemLot.Quantity, CurrentUserId);
                            _Warehouse_LotItemRepository.Edit(Lots);

                            #region Historico

                            decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                            Warehouse_Historical historical = new Warehouse_Historical();
                            int TypeMovementId = 20;//POS
                            historical.AddWarehouseHistorical(Lots, TypeMovementId, NewPOs.Id, (Lots.CurrentQuantity + PosItemLot.Quantity), PosItemLot.Quantity, false, CurrentUserId, NewPOs.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity + PosItemLot.Quantity, AverageCost, AverageCost, NewPOs.Folio);
                            _Warehouse_HistoricalRepository.Add(historical);

                            #endregion

                            #region Reservados
                            if (RetailTypeSaleData.ItsALayaway == true || BranchData.SalesWithin_Soriana)
                            {
                                var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                                if (reserva == null)
                                {
                                    Warehouse_Reserved reserved = new Warehouse_Reserved();
                                    reserved.UpdateWarehouseReserved(_WHS_LotItemId, PosItemLot.Quantity, 0, 20, NewPOs.Id, CurrentUserId, true, true, NewPOs.Folio);
                                    _Warehouse_ReservedRepository.Add(reserved);
                                }
                                else
                                {
                                    reserva.UpdateWarehouseReserved(_WHS_LotItemId, PosItemLot.Quantity, reserva.Quantity, 20, NewPOs.Id, CurrentUserId, false, true, NewPOs.Folio);
                                    _Warehouse_ReservedRepository.Edit(reserva);
                                }
                            }
                            #endregion


                        }
                    }

                    #region Historico  servicios
                    foreach (var item in vm.PosItems.Where(a => a.Service == true))
                    {
                        decimal AverageCost = item.Price ?? 0;
                        var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                        Warehouse_Historical historical = new Warehouse_Historical();
                        int TypeMovementId = 20;//POS
                        historical.AddWarehouseHistorical(WHI, TypeMovementId, NewPOs.Id, 1, 1, false, CurrentUserId, NewPOs.Id, 1, AverageCost, AverageCost, NewPOs.Folio);
                        _Warehouse_HistoricalRepository.Add(historical);


                    }
                    #endregion


                    _unitOfWork.Commit();


                    #endregion

                    if (vm.SA_POS_OriginId != null && RetailTypeSaleData.ItsAPayment == true)
                    {
                        var POSOrigen = _SA_POSRepository.FindBy(a => a.Id == vm.SA_POS_OriginId).FirstOrDefault();
                        if (POSOrigen != null)
                        {
                            if (POSOrigen.RetailTypeSale.ItsALayaway)
                            {
                                POSOrigen.PendingPayment -= NewPOs.Total;
                                if (POSOrigen.PendingPayment.Value <= 0)
                                {
                                    foreach (var item in POSOrigen.SA_POSItems)
                                    {
                                        foreach (var lot in item.SA_POSItemsLot)
                                        {
                                            var reservado = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == lot.WHS_LotItemId_FK);

                                            if (reservado != null)
                                            {
                                                reservado.UpdateWarehouseReserved(lot.WHS_LotItemId_FK, lot.Quantity, reservado.Quantity, 2, POSOrigen.Id, CurrentUserId, false, false, POSOrigen.Folio);
                                                _Warehouse_ReservedRepository.Edit(reservado);
                                            }
                                        }
                                    }
                                    POSOrigen.Status = POSStatus.VentaCerrada;
                                    POSOrigen.Modified_Date = DateTime.Now;
                                    POSOrigen.Modified_User = CurrentUserId;
                                }
                                _SA_POSRepository.Edit(POSOrigen);
                                _unitOfWork.Commit();
                            }
                        }
                    }

                    NewPosId = NewPOs.Id;
                    NewPosTotal = NewPOs.Total;
                    if (vm.Lst_PaymentMethods.Any(a => a.GenerateCoupon == true) && _CouponId != null && vm.SalesWithin_Soriana == false)
                    {
                        var _couponData = _CouponsRepository.GetSingle(a => a.Id == _CouponId);
                        if (_couponData != null && _couponData.SA_POS_OririginId_FK == null)
                        {
                            _couponData.SA_POS_OririginId_FK = NewPosId;
                            _CouponsRepository.Edit(_couponData);
                            _unitOfWork.Commit();
                        }
                    }


                    if (BranchData.SalesWithin_Soriana)//proceso para club pago
                    {
                        if (ProcessClubPagoPO(NewPosId.Value))
                        {
                            scope.Complete();
                        }
                        else
                        {
                            ModelState.AddModelError("", "Ocurrio un error al generar la referencia de pago en ClubPago");
                            goto _return;
                        }
                    }
                    else
                    {
                        if (vm.TypeSaleItsAPayment == true && vm.IsTag == true && vm.POSMonthlyPaymentVM?.Cat_TagPayReferenceId != null && vm.BranchPayJoyPaymentgV2)
                        {
                            var PayJoy_PaymentRenference = _RetailCustomerTag_PaymentRenference.GetSingle(a => a.Id == vm.POSMonthlyPaymentVM.Cat_TagPayReferenceId);
                            
                            var Succes_SavePay = PayJoy_SavePay(NewPosId.Value, PayJoy_PaymentRenference.PaymentReference, NewPosTotal, NewPOs.Created_User);
                            if (Succes_SavePay)
                            {
                                scope.Complete();
                            }
                            else
                            {
                                ModelState.AddModelError("", "Ocurrio un error al tratar de guardar el pago en PayJoy, favor de contactar a soporte");
                                goto _return;
                            }
                        }else
                        scope.Complete();
                    }


                }

                if (NewPosId != null)
                {
                    if (vm.GenerateCoupon == true && vm.SalesWithin_Soriana == false)
                    {

                        decimal _DownPaymentAmount = 0;
                        switch (vm.FinancialCompany)
                        {
                            case FinancialCompanies.PayJoy:
                            case FinancialCompanies.Otros:
                            case FinancialCompanies.LessPago:
                                _DownPaymentAmount = vm.POSCreditPayJoyVM.DownPaymentAmount.Value;
                                break;
                            case FinancialCompanies.CreditoTotal:
                                _DownPaymentAmount = vm.POS_CreditoTotalVM.DownPaymentAmount.Value;

                                break;
                            case FinancialCompanies.AmigoPaguito:
                                _DownPaymentAmount = vm.POS_TelcelVM.DownPaymentAmount.Value;

                                break;

                        }

                       var newCouponId= GenerateCoupon(vm.FinancialCompany.Value, vm.BranchOfficeId.Value, vm.Cat_CustomerId.Value, false, _DownPaymentAmount,vm.PosItems, NewPosId);

                       

                    }



                    if (RetailTypeSaleData.ItsALayaway== true)
                        return RedirectToAction("LayawayAddProspectData", new { Id = NewPosId });

                    if (vm.RequireInvoice)
                        return RedirectToAction("AddInvoiceData", new { Id = NewPosId });

                    if (RetailTypeSaleData.IsItSellingTelephoneRecharges == true)
                        return RedirectToAction("RecargasTiempoAire", new { Id = NewPosId });

                    if (vm.SalesWithin_Soriana)
                    {
                        if (vm.FinancialCompany != null)
                        {
                            if (vm.FinancialCompany == FinancialCompanies.CreditoTotal && vm.POS_CreditoTotalVM != null)
                            {
                                vm.POS_CreditoTotalVM.SalesWithin_Soriana = vm.SalesWithin_Soriana;
                                vm.POS_CreditoTotalVM.SA_POSId = NewPosId; vm.POS_CreditoTotalVM.PosItems = vm.PosItems; vm.POS_CreditoTotalVM.CurrentCompanyId = CurrentCompanyId;
                                int OperacionCreditoTotal = Convert.ToInt32(vm.POS_CreditoTotalVM.OperationType);
                                if (OperacionCreditoTotal == 1) // Venta
                                {
                                    // En las operaciones dentro de Sucursales Soriana solo se procesan ventas.
                                    Helpers.Credit.CreditPOSHelper.ProcessCreditAsync(vm.POS_CreditoTotalVM, CurrentUserId);
                                }
                                return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewPosId.Value) });
                            }
                        }
                        else
                            return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewPosId.Value) });

                    }


                    if (vm.FinancialCompany != null || vm.PosItems.Any(a => a.Gift)) {
                        if (vm.FinancialCompany == FinancialCompanies.CreditoTotal && vm.POS_CreditoTotalVM != null)
                        {
                            vm.POS_CreditoTotalVM.SalesWithin_Soriana = vm.SalesWithin_Soriana;
                            vm.POS_CreditoTotalVM.SA_POSId = NewPosId; vm.POS_CreditoTotalVM.PosItems = vm.PosItems; vm.POS_CreditoTotalVM.CurrentCompanyId = CurrentCompanyId;

                            int OperacionCreditoTotal = Convert.ToInt32(vm.POS_CreditoTotalVM.OperationType);
                            if (OperacionCreditoTotal == 0)
                            {   // Pago
                                CT_RegisterPayment(vm.POS_CreditoTotalVM, CurrentUserId);
                            }
                            else
                            {   // Venta
                                Helpers.Credit.CreditPOSHelper.ProcessCreditAsync(vm.POS_CreditoTotalVM, CurrentUserId);
                            }
                            if (OperacionCreditoTotal == 1)
                            {
                                return RedirectToAction("AddAuditData", new { Id = NewPosId });
                            }
                            else
                            {
                                return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewPosId.Value) });
                            }


                        }
                        else
                        {
                            return RedirectToAction("AddAuditData", new { Id = NewPosId });
                        }
                    }
                    else
                        return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewPosId.Value) });
                }


                //return RedirectToAction("TicketPDF", new { NewPOs.Id });




            }
            catch (Exception e)
            {
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.Create");
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:
            GetViewBags();
            ViewBag.Action = "Create";
            ViewBag.loock = Utilities.POSLoock(CurrentUserWarehouseId, companyData.CompanyConfigPOS.IsBranchBlocked, companyData.CompanyConfigPOS.DayBlocked);
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.Sale);

            return View(vm);

        }

        public ActionResult AddInvoiceData(int Id, bool FromAdmin = false)
        {
            POSVM vm = new POSVM();
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                //int _Id = _sqids.Decode(Id).Single();
                SA_POS POS_Data = null;

                List<POSStatus> StatusInvalidToDataInvoice = new List<POSStatus>
                {
                    POSStatus.Facturado,
                    POSStatus.Cancelado,
                    POSStatus.CanceladoParcial
                };

                //if (FromAdmin && (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin")))
                //{
                POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                   a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                   (FromAdmin || !StatusInvalidToDataInvoice.Contains(a.Status))
                                                   );
                //}
                //else
                //{
                //    POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                //                                                          a.Cat_CompanyId_FK == CurrentCompanyId &&
                //                                                           a.Status == POSStatus.CapturandoDatosFactura &&
                //                                                           a.RequireInvoice
                //                                                           );
                //}


                if (POS_Data == null)
                    return RedirectToAction("Index");
                vm = new POSVM(POS_Data);

                if (FromAdmin)
                    vm.RequireInvoice = true;

                if (vm.POSInvoiceDataVM == null)
                {
                    vm.POSInvoiceDataVM = new POSInvoiceDataVM()
                    {
                        SAT_PaymentMethodId = 1//Pue,
                    };
                }
                else
                {
                    if (!string.IsNullOrEmpty(vm.POSInvoiceDataVM.Email))
                        vm.POSInvoiceDataVM.DisabledEmail = true;
                    if (!string.IsNullOrEmpty(vm.POSInvoiceDataVM.PhoneNumber))
                        vm.POSInvoiceDataVM.DisabledPhone = true;

                    if (vm.POSInvoiceDataVM.SAT_PaymentMethodId == null)
                        vm.POSInvoiceDataVM.SAT_PaymentMethodId = 1;//Pue
                }

            }
            catch (Exception)
            {
                return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(Id) });
            }
            ViewBag.Action = "AddInvoiceData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.InvoiceData);

            GetViewBags();

            return View("Create", vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AddInvoiceData(POSVM vm)
        {

            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";
            try
            {


                if (ModelState.IsValid)
                {
                    var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId
                                                               );

                    if (POS_Data == null)
                        return RedirectToAction("Index");

                    int? Cat_ProspectId = null;
                    string ProspectName = (string.IsNullOrEmpty(vm.POSInvoiceDataVM.ProspectName) ? vm.POSInvoiceDataVM.CustomerBillToVM.LegalName : vm.POSInvoiceDataVM.ProspectName);
                    if (vm.Cat_ProspectId != null)
                    {
                        var Prospect = _CustomerRepository.GetSingle(a => a.Id == vm.Cat_ProspectId);

                        if (Prospect == null)
                            Cat_ProspectId = NewProspect(vm, ProspectName, vm.POSInvoiceDataVM.PhoneNumber, vm.POSInvoiceDataVM.Email, "", "", "", "", "", "", null, null, null, null, null, null);
                        else
                        {
                            Cat_ProspectId = vm.Cat_ProspectId;

                            var _ProspectVM = new ProspectVM(Prospect);

                            if (vm.POSInvoiceDataVM.CustomerBillToVM != null)
                            {
                                if (_ProspectVM.CustomerBillTo == null)
                                    _ProspectVM.CustomerBillTo = new ViewModels.Catalog.CustomerBillToVM();

                                _ProspectVM.RFC = vm.POSInvoiceDataVM.CustomerBillToVM.RFC;
                                _ProspectVM.CustomerBillTo = vm.POSInvoiceDataVM.CustomerBillToVM;
                                _ProspectVM.Cat_SAT_UseCFDIId = vm.POSInvoiceDataVM.SAT_UseOfCfdiId;
                                _ProspectVM.SAT_TaxRegimeId = vm.POSInvoiceDataVM.SAT_TaxRegimeId;
                                _ProspectVM.Cat_SAT_PaymentMethodId = vm.POSInvoiceDataVM.SAT_PaymentMethodId;
                                _ProspectVM.Cat_SAT_WayToPayId = vm.POSInvoiceDataVM.SAT_WayToPayId;
                                _ProspectVM.PostalCode = vm.POSInvoiceDataVM.PostalCode;
                                _ProspectVM.CustomerBillTo.PostalCode = vm.POSInvoiceDataVM.PostalCode;
                                _ProspectVM.CustomerBillTo.PostalCode = _ProspectVM.CustomerBillTo.PostalCode.Trim();


                            }


                            Prospect.UpdateProspect(_ProspectVM, CurrentUserId, false, CurrentCompanyId, false);
                            _CustomerRepository.Edit(Prospect);
                            _unitOfWork.Commit();
                        }



                    }
                    else
                    {

                        Cat_ProspectId = NewProspect(vm, ProspectName, vm.POSInvoiceDataVM.PhoneNumber,
                            vm.POSInvoiceDataVM.Email, "", "", "", "", vm.POSInvoiceDataVM.PostalCode, "", null, vm.POSInvoiceDataVM.CustomerBillToVM,
                            vm.POSInvoiceDataVM.SAT_UseOfCfdiId, vm.POSInvoiceDataVM.SAT_TaxRegimeId, vm.POSInvoiceDataVM.SAT_PaymentMethodId, vm.POSInvoiceDataVM.SAT_WayToPayId);
                        _unitOfWork.Commit();
                    }

                    //_NewPorospect:
                    //ProspectVM prospectVM = new ProspectVM(vm)
                    //{
                    //    Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString()
                    //};


                    //Customer NewProspect = new Customer();
                    //NewProspect.UpdateProspect(prospectVM, CurrentUserId, true, CurrentCompanyId);
                    //_CustomerRepository.Add(NewProspect);
                    //_unitOfWork.Commit();
                    //Cat_ProspectId =  NewProspect(vm);//NewProspect.Id;



                    POS_Data.Cat_ProspectId_FK = Cat_ProspectId;

                    if (POS_Data.RetailTypeSale.FinancialCompanyData == null)
                        POS_Data.Status = POSStatus.VentaCerrada;
                    else
                        POS_Data.Status = POSStatus.CapturandoDatosAuditoria;

                    POS_Data.RequireInvoice = true;
                    POS_Data.Modified_Date = DateTime.Now;
                    POS_Data.Modified_User = CurrentUserId;

                    _SA_POSRepository.Edit(POS_Data);
                    _unitOfWork.Commit();



                    if (POS_Data.Status == POSStatus.VentaCerrada)
                        return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(vm.Id.Value) });


                    if (POS_Data.Status == POSStatus.CapturandoDatosAuditoria)
                        return RedirectToAction("AddAuditData", new { vm.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "AddInvoiceData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.InvoiceData);
            ViewBag.State = _IComboBox.GetState(1, true);
            GetViewBags();

            return View("Create", vm);
        }

        public ActionResult AddAuditData(int Id)
        {
            POSVM vm = new POSVM();
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";
          

                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Status == POSStatus.CapturandoDatosAuditoria);
                if (POS_Data == null)
                    return RedirectToAction("Index");

                vm = new POSVM(POS_Data)
                {
                    Lst_POSAuditVM = new List<POSAuditVM>(),
                    POSInvoiceDataVM = new POSInvoiceDataVM(),
                };

             vm.Lst_POSAuditVM = POS_Data.RetailTypeSale.RetailTypeSaleFiles.Select(typeFile => new POSAuditVM()
             {
                 Cat_RetailTypeFileId = typeFile.RetailTypeFilesId_Fk,
                 Cat_RetailTypeFileName = typeFile.RetailTypeFiles.Name,
                 ExtensionFile = typeFile.RetailTypeFiles.RetailTypeFilesExtensions.Select(a => a.FileExtensions.Code).ToList()
             }).ToList();
                if (POS_Data.ReturnStatus != null)
                {

                    RetailTypeFiles TypeFile = _RetailTypeFilesRepository.GetSingle(a => a.Code == "DEV" && a.Cat_CompanyId_FK == CurrentCompanyId);

                    if (TypeFile == null)
                    {
                        RetailTypeFiles NewRetailTypeFiles = new RetailTypeFiles();
                        RetailTypeFilesVM RTypeFilesVM = new RetailTypeFilesVM
                        {

                            Code = "DEV",
                            Name = Resource.Return1,
                            Active = true,
                            Description = "Agregado de manera automatica por azul, favor de no cambiar el codigo"
                            , ListExtnsions = _FileExtensionsRetail.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)?.Select(a => a.Id).ToList()
                        };

                        NewRetailTypeFiles.UpdateRetailTypeFiles(NewRetailTypeFiles, RTypeFilesVM, CurrentUserId, CurrentCompanyId, true);
                        _RetailTypeFilesRepository.Add(NewRetailTypeFiles);
                        _unitOfWork.Commit();

                        TypeFile = NewRetailTypeFiles;
                    }

                    if (vm.Lst_POSAuditVM == null)
                        vm.Lst_POSAuditVM = new List<POSAuditVM>();

                    vm.Lst_POSAuditVM.Add(new POSAuditVM()
                    {
                        Cat_RetailTypeFileId = TypeFile.Id,
                        Cat_RetailTypeFileName = TypeFile.Name,
                        ExtensionFile = TypeFile.RetailTypeFilesExtensions.Select(a => a.FileExtensions.Code).ToList()


                    });
                }

                if (vm.PosItems.Any(a => a.Gift))
                {
                    var GiftDataFile = _RetailTypeFilesRepository.GetSingle(a => a.Code == "REGALO" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                    if (GiftDataFile == null)
                    {

                        RetailTypeFiles NewRetailTypeFiles = new RetailTypeFiles();
                        RetailTypeFilesVM RTypeFilesVM = new RetailTypeFilesVM
                        {

                            Code = "REGALO",
                            Name = Resource.Gift,
                            Active = true,
                            Description = "Agregado de manera automatica por azul, favor de no cambiar el codigo",
                            ListExtnsions = _FileExtensionsRetail.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)?.Select(a => a.Id).ToList()
                        };

                        NewRetailTypeFiles.UpdateRetailTypeFiles(NewRetailTypeFiles, RTypeFilesVM, CurrentUserId, CurrentCompanyId, true);
                        _RetailTypeFilesRepository.Add(NewRetailTypeFiles);
                        _unitOfWork.Commit();

                        GiftDataFile = NewRetailTypeFiles;

                    }
                    if (vm.PosItems.Any(a => a.Gift)) {
                        vm.Lst_POSAuditVM.Add(new POSAuditVM()
                        {
                            Cat_RetailTypeFileId = GiftDataFile.Id,
                            Cat_RetailTypeFileName = string.Format("{0}", Resource.Gift),
                            ExtensionFile = _FileExtensionsRetail.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)?.Select(a => a.Code).ToList()
                        });


                    }

                  
                }
           
            ViewBag.Action = "AddAuditData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Audit);

            GetViewBags();

            vm.POS_CreditoTotalVM = SalesConfirmationProcess((int)vm.Id, (int)vm.RetailTypeSaleId, (decimal)vm.Total, CurrentUserWarehouseId);
            if (vm.POS_CreditoTotalVM != null)
            {
                ViewBag.CreClienteId = vm.POS_CreditoTotalVM.ClienteId.Value;
                int SA_POSId_FK = Convert.ToInt32(vm.Id);
                if (vm.SA_POS_OriginId != null)
                {
                    SA_POSId_FK = Convert.ToInt32(vm.SA_POS_OriginId.Value);
                    if (CT_UseAudit(SA_POSId_FK))
                    {
                        vm.Lst_POSAuditVM.Clear();

                        var RetailTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == 5 || a.Id == 20);
                        RetailTypeSale.RetailTypeSaleFiles.ToList().ForEach(typeFile => vm.Lst_POSAuditVM.Add(new POSAuditVM()
                        {
                            Cat_RetailTypeFileId = typeFile.RetailTypeFilesId_Fk,
                            Cat_RetailTypeFileName = typeFile.RetailTypeFiles.Name,
                            ExtensionFile = typeFile.RetailTypeFiles.RetailTypeFilesExtensions.Select(a => a.FileExtensions.Code).ToList()
                        }));

                        ViewBag.MetaMapReferencia = vm.POS_CreditoTotalVM.MetaMapReferencia;
                        ViewBag.MetaMapReferenciaId = vm.POS_CreditoTotalVM.MetaMapReferenciaId;
                        ViewBag.MetaMapInterval = vm.POS_CreditoTotalVM.MetaMapInterval;

                        ViewBag.CreditStep = vm.POS_CreditoTotalVM.CreditStep;

                        ViewBag.SalesConfirmationProcessId = vm.POS_CreditoTotalVM.SalesConfirmationProcessId;
                        ViewBag.SalesConfirmationInterval = vm.POS_CreditoTotalVM.SalesConfirmationInterval;
                        ViewBag.IdentityVerificationProvider = vm.POS_CreditoTotalVM.IdentityVerificationProvider;

                    }
                }



            }

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddAuditData(POSVM vm)
        {

            try
            {
                ViewBag.ActionMenuUrl = "/Sales/POS/Index";
                ViewBag.ActionMenuOperation = "Write";

                if (ModelState.IsValid)
                {
                    var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status == POSStatus.CapturandoDatosAuditoria);

                    if (POS_Data == null)
                        return RedirectToAction("Index");


                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "Audit");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);

                    ICollection<Model.SA_POSAuditFiles> auditFiles = new List<SA_POSAuditFiles>();
                    foreach (var file in vm.Lst_POSAuditVM.Where(a => a.FileUpload != null))
                    {

                        string FileName = "";


                        FileName = Path.GetFileName(file.FileUpload.FileName);
                        var physicalPath = Path.Combine(pathString, FileName);
                        file.FileUpload.SaveAs(physicalPath);

                        auditFiles.Add(new SA_POSAuditFiles
                        {
                            FileName = FileName,
                            SA_POSId_FK = POS_Data.Id,
                            Cat_RetailTypeFileId_FK = file.Cat_RetailTypeFileId.Value,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        });




                    }

                    if (POS_Data.ReturnStatus != null && POS_Data.Invoiced)
                        POS_Data.Status = POSStatus.Facturado;
                    else
                        POS_Data.Status = POSStatus.VentaCerrada;


                    POS_Data.SA_POSAuditFiles = auditFiles;
                    POS_Data.Modified_Date = DateTime.Now;
                    POS_Data.Modified_User = CurrentUserId;


                    if (POS_Data.SA_POSPaymentsMethod.Any(a => a.ItsClubPago))//club pago liquidado, quitar de reservado
                    {

                        foreach (var item in POS_Data.SA_POSItems)
                        {
                            foreach (var lot in item.SA_POSItemsLot)
                            {
                                var reservado = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == lot.WHS_LotItemId_FK);

                                if (reservado == null)
                                    continue;


                                reservado.UpdateWarehouseReserved(lot.WHS_LotItemId_FK, lot.Quantity, reservado.Quantity, 2, POS_Data.Id, CurrentUserId, false, false, POS_Data.Folio);
                                _Warehouse_ReservedRepository.Edit(reservado);

                            }
                        }




                    }

                    _SA_POSRepository.Edit(POS_Data);
                    _unitOfWork.Commit();

                    //if (POS_Data.RetailTypeSale.Code.Equals("DEVOLUCION"))
                    //    return RedirectToAction("Create", new { FromReturnId = POS_Data.Id, CustomerReturnId = POS_Data.Cat_CustomerId_FK, AmountReturnMXN = POS_Data.Total });
                    //else

                    /*
                     * ----------------------------------------------------
                     *                      Crédito Total
                     * ----------------------------------------------------
                     * 
                     * Si es una transacción relacionada con venta de equipo a crédito:
                     *    1) - Desbloquear el equipo entregado.
                     *    2) - Mostrar pantalla con instrucciones de instalación de aplicaciones.
                     * 
                     */
                    if (POS_Data.RetailTypeSaleId_FK == Helpers.Credit.CreditParams.ParamValueInteger("TipoVenta", TipoAdquisicion.EquipoPropio.ToString()))
                    {
                        var rel = POS_Data.CreSA_POS_Credito.Where(a => a.SA_POSId == POS_Data.Id).FirstOrDefault();
                        if (rel != null)
                        {
                            var result = Helpers.Credit.CreditPOSHelper.DesbloquearEquipo(POS_Data.Id, CurrentUserId, CurrentCompanyId);
                        }
                    }
              
                    return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(POS_Data.Id) });
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "AddAuditData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Audit);
            if (vm.Lst_POSAuditVM != null)
                for (int i = 0; i < vm.Lst_POSAuditVM.Count; i++)
                    vm.Lst_POSAuditVM[i].FileName = "";

            GetViewBags();

            try
            {
                vm.POS_CreditoTotalVM = SalesConfirmationProcess((int)vm.Id, (int)vm.RetailTypeSaleId, (decimal)vm.Total, CurrentUserWarehouseId);
                if (vm.POS_CreditoTotalVM != null)
                {

                    ViewBag.MetaMapReferencia = vm.POS_CreditoTotalVM.MetaMapReferencia;
                    ViewBag.MetaMapReferenciaId = vm.POS_CreditoTotalVM.MetaMapReferenciaId;
                    ViewBag.MetaMapInterval = vm.POS_CreditoTotalVM.MetaMapInterval;

                    ViewBag.CreditStep = vm.POS_CreditoTotalVM.CreditStep;

                    ViewBag.SalesConfirmationProcessId = vm.POS_CreditoTotalVM.SalesConfirmationProcessId;
                    ViewBag.SalesConfirmationInterval = vm.POS_CreditoTotalVM.SalesConfirmationInterval;
                    ViewBag.IdentityVerificationProvider = vm.POS_CreditoTotalVM.IdentityVerificationProvider;

                }
            }
            catch { }


            return View("Create", vm);
        }
        
        public ActionResult AddCustomerData(int Id)
        {
            POSVM vm = new POSVM();
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";
            try
            {

                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (POS_Data == null)
                    return RedirectToAction("Index");

                vm = new POSVM(POS_Data);


            }
            catch (Exception)
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "AddAuditData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Audit);

            GetViewBags();

            return View("Create", vm);
        }


        public ActionResult Swap(int Id)
        {
            if (!User.IsInRole("Admin") && !User.IsInRole("POS_Swap"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";

            POSVM vm = new POSVM();


            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status != POSStatus.Cancelado &&
                                                            a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy
                                                            );
            var SwapPayJoyId = _RetailTypeSaleRepository.GetSingle(a => a.Code == "SWAP" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

            if (POS_Data == null || SwapPayJoyId == null)
                return RedirectToAction("Index");



            vm = new POSVM(POS_Data, true)
            {
                Status = POSStatus.Ticket,
                RetailTypeSaleId = SwapPayJoyId.Id,
            };

            //foreach (var pay in vm.Lst_PaymentMethods.Where(a => a.Pay))
            //    pay.Pay = false;

            if (!vm.EnableBtnSwapPayJoy)
                return RedirectToAction("Index");

            ViewBag.Action = "Swap";
            ViewBag.Title = string.Format("{0} ", "Swap");
            GetViewBags();

            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Swap, true);

            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Swap(POSVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";
            
            if (!User.IsInRole("Admin") && !User.IsInRole("POS_Swap"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            // Validación del campo TAG si el tipo de venta es PayJoy
            if (vm.FC == FinancialCompanies.PayJoy)
            {

                if (vm.POSCreditPayJoyVM != null &&
                    !string.IsNullOrEmpty(vm.POSSwapVM.TAG) &&
                    !System.Text.RegularExpressions.Regex.IsMatch(vm.POSSwapVM.TAG, "^[a-zA-Z]+$"))
                {
                    ModelState.AddModelError("POSSwapVM.TAG", "El TAG solo puede contener letras (A-Z, a-z) cuando la venta es PayJoy.");
                    goto _Return;

                }
            }

            if (!ModelState.IsValid)
            { Helpers.Credit.CreditPOSHelper.LogError("POS.Swap.HttpPost :" + Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId); goto _Return; }

            for (int i = 0; i < vm.PosItems.Count(); i++)
            {
                if (vm.PosItems[i].Swap == true)
                    continue;

                int ItemId = vm.PosItems[i].ItemId.Value;
                var ItemData = _ItemsRepository.GetSingle(a => a.Id == ItemId && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (ItemData == null)
                {
                    ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                    continue;
                }

                if (ItemData.Serialized)
                {
                    int WHS_WarehouseLotItemId = vm.PosItems[i].WHS_WarehouseLotItemId.Value;
                    var SerieData = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WHS_WarehouseLotItemId &&
                                                                  a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                    if (SerieData == null)
                    {
                        ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                        continue;
                    }

                    if (SerieData.Finished || SerieData.CurrentQuantity <= 0)
                    {
                        ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.QuantityExceedsInventory);
                        continue;
                    }



                    List<POSItemsLotVM> ItemLotSerial = new List<POSItemsLotVM>
                            {
                                new POSItemsLotVM()
                                {
                                    WHS_LotItemId=SerieData.Id,
                                    Quantity=1,
                                    SpecificCost = SerieData.Warehouse_Lot.UnitCost,
                                }
                            };

                    vm.PosItems[i].Lst_SA_POSItemsLot = ItemLotSerial;
                }
                else
                {
                    //lote o servicio
                    if (ItemData.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 2))//2=PT 4=servicio
                    {
                        int WHS_WarehouseItemId = vm.PosItems[i].WHS_WarehouseItemId.Value;
                        var lotData = _WarehouseItemRepository.GetSingle(a => a.Id == WHS_WarehouseItemId);

                        if (lotData == null)
                        {
                            ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                            continue;
                        }


                        if (lotData.Quantity <= 0)
                        {
                            ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.Overstock);
                            continue;
                        }
                        List<POSItemsLotVM> Lst_ItemLot = new List<POSItemsLotVM>();




                        var Lots = lotData.Warehouse_Lot.Where(a => a.Warehouse_LotItem.Any(b => b.CurrentQuantity > 0))
                                                        .OrderBy(a => a.Created_Date)
                                                        .ToList();
                        decimal QuantityToDeliver = vm.PosItems[i].Quantity ?? 0;

                        foreach (var Lot in Lots)
                        {
                            if (QuantityToDeliver == 0)
                                break;

                            foreach (var lotItem in Lot.Warehouse_LotItem)
                            {
                                if (QuantityToDeliver == 0)
                                    break;

                                decimal ItemLotQuantity = 0;
                                if (lotItem.CurrentQuantity <= QuantityToDeliver)
                                {
                                    ItemLotQuantity = lotItem.CurrentQuantity;
                                    QuantityToDeliver -= ItemLotQuantity;
                                }
                                else
                                {
                                    ItemLotQuantity = QuantityToDeliver;
                                    QuantityToDeliver -= QuantityToDeliver;
                                }

                                Lst_ItemLot.Add(new POSItemsLotVM()
                                {
                                    Quantity = ItemLotQuantity,//QuantityToDeliver,
                                    WHS_LotItemId = lotItem.Id,
                                    SpecificCost = lotItem.Warehouse_Lot.UnitCost

                                });
                            }
                        }

                        vm.PosItems[i].Lst_SA_POSItemsLot = Lst_ItemLot;
                    }
                    else
                    {
                        //servicio
                        vm.PosItems[i].Service = true;
                    }

                }

            }


            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status != POSStatus.Cancelado &&
                                                            a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy
                                                            );

            if (POS_Data == null)
                return RedirectToAction("Index");

            if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy || POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.AmigoPaguito)
            {
                if (vm.POSSwapVM != null && !string.IsNullOrEmpty(vm.POSSwapVM.TAG))
                {
                    bool TagExist = _RetailCustomerTagsRespository.CodeExists(vm.POSSwapVM.TAG, null, CurrentCompanyId, (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.AmigoPaguito));

                    if (TagExist)
                    {
                        ModelState.AddModelError("POSSwapVM.TAG", "El tag Ingresado ya existe en la base de datos");
                    }
                }
            }


            if (!ModelState.IsValid)
                goto _Return;


            if(POS_Data.Company.CompanySystemAlteration.POSType==2)//CKT
            {
                vm.SellerId = POS_Data.Created_User;
                vm.ProspectadorId = POS_Data.CKT_ProspectadorId_Fk;
            }

            try
            {
                int? NewSwapPosId = null;
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    #region Replace Tag
                    string OldTag = POS_Data.SA_POSCreditPayJoy.TAG;

                    var OldTagData = _RetailCustomerTagsRespository.GetSingle(a => a.Cat_CustomerId_FK == POS_Data.Cat_ProspectId_FK && a.Tag == OldTag);

                    if (OldTagData != null)
                    {
                        OldTagData.Tag = vm.POSSwapVM.TAG;
                        _RetailCustomerTagsRespository.Edit(OldTagData);
                        //POS_Data.SA_POSCreditPayJoy.TAG = vm.POSSwapVM.TAG;
                    }

                    #endregion




                    #region Regreso 

                    POS_Data.Modified_Date = DateTime.Now;
                    POS_Data.Modified_User = CurrentUserId;

                    vm.PosItems.ForEach(item =>
                    {
                        var ItemData = POS_Data.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                        if (ItemData != null)
                        {
                            ItemData.SA_POSItemsLot.ToList()
                                                   .ForEach(lot =>
                                                   {

                                                       //int _WHS_LotItemId = PosItemLot.WHS_LotItemId;
                                                       var Lots = lot.Warehouse_LotItem;


                                                       Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                                       Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);

                                                       _Warehouse_LotItemRepository.Edit(Lots);

                                                       #region Historico

                                                       decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                       Warehouse_Historical historical = new Warehouse_Historical();
                                                       int TypeMovementId = 20;//POS
                                                       historical.AddWarehouseHistorical(Lots, TypeMovementId, POS_Data.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, POS_Data.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, POS_Data.Folio);
                                                       _Warehouse_HistoricalRepository.Add(historical);

                                                       #endregion


                                                   });
                        }

                    });

                    _SA_POSRepository.Edit(POS_Data);
                    #endregion


                    #region Swap

                    SA_POS NewPOs = new SA_POS();

                    vm.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();

                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "Vouchers");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);
                    var POSType = _CompanyRepository.GetSingle(x=>x.Id==CurrentCompanyId).CompanySystemAlteration.POSType;
                    NewPOs.NewPOs(vm, CurrentUserId, true, CurrentCompanyId, pathString, POSType);
                 

                    NewPOs.SwapOriginPOSId_FK = vm.Id;
                    NewPOs.Status = POSStatus.CapturandoDatosAuditoria;

                    _SA_POSRepository.Add(NewPOs);
                    _unitOfWork.Commit();
                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);
                    _unitOfWork.Commit();

                    var Items = vm.PosItems.Where(a => a.Service != true && a.Swap == false).ToList();

                    for (int PosItem = 0; PosItem < Items.Count(); PosItem++)
                    {
                        foreach (var PosItemLot in Items[PosItem].Lst_SA_POSItemsLot)
                        {
                            int _WHS_LotItemId = PosItemLot.WHS_LotItemId;
                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == _WHS_LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);

                            //if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= PosItemLot.Quantity)
                            //{
                            Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - PosItemLot.Quantity, CurrentUserId);
                            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - PosItemLot.Quantity, CurrentUserId);
                            _Warehouse_LotItemRepository.Edit(Lots);

                            #region Historico

                            decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                            Warehouse_Historical historical = new Warehouse_Historical();
                            int TypeMovementId = 20;//POS
                            historical.AddWarehouseHistorical(Lots, TypeMovementId, NewPOs.Id, (Lots.CurrentQuantity + PosItemLot.Quantity), PosItemLot.Quantity, false, CurrentUserId, NewPOs.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity + PosItemLot.Quantity, AverageCost, AverageCost, NewPOs.Folio);
                            _Warehouse_HistoricalRepository.Add(historical);

                            #endregion
                            //}
                            //else
                            //{
                            //    ModelState.AddModelError("PosItems[" + PosItem + "].ItemDescription", Resource.ErrorPicking);
                            //    goto _Return;
                            //}

                        }
                    }

                    #region Historico  servicios
                    //foreach (var item in vm.PosItems.Where(a => a.Service == true))
                    //{


                    //    decimal AverageCost = item.Price ?? 0;
                    //    var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                    //    Warehouse_Historical historical = new Warehouse_Historical();
                    //    int TypeMovementId = 20;//POS
                    //    historical.AddWarehouseHistorical(WHI, TypeMovementId, NewPOs.Id, 1, 1, false, CurrentUserId, NewPOs.Id, 1, AverageCost, AverageCost, NewPOs.Folio);
                    //    _Warehouse_HistoricalRepository.Add(historical);


                    //}
                    #endregion


                    _unitOfWork.Commit();
                    #endregion

                    NewSwapPosId = NewPOs.Id;
                    scope.Complete();
                }


                if (NewSwapPosId != null)
                {
                    if (vm.FinancialCompany == FinancialCompanies.CreditoTotal)
                    {
                        // Registrar Swap en módulo de créditos

                        vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(Convert.ToInt32(vm.POSSwapVM.TAG)));
                        if (vm.POS_CreditoTotalVM != null)
                        {
                            vm.POS_CreditoTotalVM.Folio = vm.POS_CreditoTotalVM.CreditoId.ToString();
                            vm.POS_CreditoTotalVM.SA_POSId = NewSwapPosId; vm.POS_CreditoTotalVM.PosItems = vm.PosItems; vm.POS_CreditoTotalVM.CurrentCompanyId = CurrentCompanyId;
                            Helpers.Credit.CreditPOSHelper.RegistrarCambioEquipo(vm.POS_CreditoTotalVM, CurrentUserId);
                        }


                    }
                    return RedirectToAction("AddAuditData", new { Id = NewSwapPosId });
                }

            }
            catch (Exception ex)
            {

                Helpers.Credit.CreditPOSHelper.LogError("POS.Swap.HttpPost :" + ex.Message, CurrentUserId, CurrentCompanyId);
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _Return:
            ViewBag.Action = "Swap";
            ViewBag.Title = string.Format("{0} ", "Swap");

            GetViewBags();

            //AGREGUE VALIDACION PARA QUE NO MNDE ERROR NO SE SI SE ESTE UTILIZANDO
            if (vm.POS_CreditoTotalVM != null)
            {
                vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(Convert.ToInt32(vm.Folio))); if (vm.POS_CreditoTotalVM != null) { vm.RetailTypeSaleId = Helpers.Credit.CreditPOSHelper.TipoDeVenta((int)vm.POS_CreditoTotalVM.CreditoId); ViewBag.CreditStep = 3; }

            }


            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Swap, true);
            return View("Create", vm);
        }

        public ActionResult CTSwap(int Id)
        {


            if (!User.IsInRole("Admin") && !User.IsInRole("POS_Swap") && !User.IsInRole("CRE_POSVenta") && !User.IsInRole("Cre_Admin"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            POSVM vm = new POSVM();

            try
            {


                var POS_Data = _SA_POSRepository.All.Where(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Status != POSStatus.Cancelado &&
                                                                a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal
                                                                ).Include(a => a.RetailTypeSale).FirstOrDefault();


                if (POS_Data == null)
                    RedirectToAction("Index");

                var rel = POS_Data.CreSA_POS_Credito.Where(a => a.SA_POSId == POS_Data.Id).FirstOrDefault();

                if (rel == null)
                    RedirectToAction("Index");

                var SwapPayJoyId = _RetailTypeSaleRepository.All.Where(a => a.Id == rel.Credito.RetailTypeSaleId_FK).FirstOrDefault();

                if (SwapPayJoyId == null)
                    RedirectToAction("Index");

                ICreditInfoService CreditInfo = new CreditInfoService();
                var folio = CreditInfo.FolioAutorizacion(rel.CreditoId);

                if (folio == null)
                    RedirectToAction("Index");

                if (folio.Tipo != TipoFolioAutorizacion.Swap)
                    RedirectToAction("Index");

                if (folio.EstatusAprobacion != EstatusFolioAutorizacion.Aprobado)
                    RedirectToAction("Index");

                var RetailTypeSale_SwapPayJoy = _RetailTypeSaleRepository.GetSingle(a => a.Code == "SWAP_CT" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                vm = new POSVM(POS_Data, true)
                {
                    Status = POSStatus.Ticket,
                    RetailTypeSaleId = RetailTypeSale_SwapPayJoy.Id,
                    EnableBtnSwapPayJoy = true
                };

                //foreach (var pay in vm.Lst_PaymentMethods.Where(a => a.Pay))
                //    pay.Pay = false;

                if (!vm.EnableBtnSwapPayJoy)
                    RedirectToAction("Index");

                ViewBag.Action = "Swap";
                ViewBag.Title = string.Format("{0} ", "Swap");
                GetViewBags();


                vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(rel.CreditoId)); if (vm.POS_CreditoTotalVM != null) { vm.POS_CreditoTotalVM.RetailTypeSaleId = SwapPayJoyId.Id;  /*vm.RetailTypeSaleId = Helpers.Credit.CreditPOSHelper.TipoDeVenta((int)vm.POS_CreditoTotalVM.CreditoId);*/ ViewBag.CreditStep = 3; }

                ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Swap, true);


            }
            catch (Exception e)
            {
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CTSwap");
            }



            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CTSwap(POSVM vm)
        {


            if (!User.IsInRole("Admin") && !User.IsInRole("POS_Swap"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            if (!ModelState.IsValid)
                goto _Return;

            for (int i = 0; i < vm.PosItems.Count(); i++)
            {
                if (vm.PosItems[i].Swap == true)
                    continue;

                int ItemId = vm.PosItems[i].ItemId.Value;
                var ItemData = _ItemsRepository.GetSingle(a => a.Id == ItemId && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (ItemData == null)
                {
                    ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                    continue;
                }

                if (ItemData.Serialized)
                {
                    int WHS_WarehouseLotItemId = vm.PosItems[i].WHS_WarehouseLotItemId.Value;
                    var SerieData = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WHS_WarehouseLotItemId &&
                                                                  a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                    if (SerieData == null)
                    {
                        ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                        continue;
                    }

                    if (SerieData.Finished || SerieData.CurrentQuantity <= 0)
                    {
                        ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.QuantityExceedsInventory);
                        continue;
                    }



                    List<POSItemsLotVM> ItemLotSerial = new List<POSItemsLotVM>
                            {
                                new POSItemsLotVM()
                                {
                                    WHS_LotItemId=SerieData.Id,
                                    Quantity=1,
                                    SpecificCost=SerieData.Warehouse_Lot.UnitCost
                                }
                            };

                    vm.PosItems[i].Lst_SA_POSItemsLot = ItemLotSerial;
                }
                else
                {
                    //lote o servicio
                    if (ItemData.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 2))//2=PT 4=servicio
                    {
                        int WHS_WarehouseItemId = vm.PosItems[i].WHS_WarehouseItemId.Value;
                        var lotData = _WarehouseItemRepository.GetSingle(a => a.Id == WHS_WarehouseItemId);

                        if (lotData == null)
                        {
                            ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.NoDataFound);
                            continue;
                        }


                        if (lotData.Quantity <= 0)
                        {
                            ModelState.AddModelError("PosItems[" + i + "].ItemDescription", Resource.Overstock);
                            continue;
                        }
                        List<POSItemsLotVM> Lst_ItemLot = new List<POSItemsLotVM>();




                        var Lots = lotData.Warehouse_Lot.Where(a => a.Warehouse_LotItem.Any(b => b.CurrentQuantity > 0))
                                                        .OrderBy(a => a.Created_Date)
                                                        .ToList();
                        decimal QuantityToDeliver = vm.PosItems[i].Quantity ?? 0;

                        foreach (var Lot in Lots)
                        {
                            if (QuantityToDeliver == 0)
                                break;

                            foreach (var lotItem in Lot.Warehouse_LotItem)
                            {
                                if (QuantityToDeliver == 0)
                                    break;

                                decimal ItemLotQuantity = 0;
                                if (lotItem.CurrentQuantity <= QuantityToDeliver)
                                {
                                    ItemLotQuantity = lotItem.CurrentQuantity;
                                    QuantityToDeliver -= ItemLotQuantity;
                                }
                                else
                                {
                                    ItemLotQuantity = QuantityToDeliver;
                                    QuantityToDeliver -= QuantityToDeliver;
                                }

                                Lst_ItemLot.Add(new POSItemsLotVM()
                                {
                                    Quantity = ItemLotQuantity,//QuantityToDeliver,
                                    WHS_LotItemId = lotItem.Id,
                                    SpecificCost = lotItem.Warehouse_Lot.UnitCost

                                });
                            }
                        }

                        vm.PosItems[i].Lst_SA_POSItemsLot = Lst_ItemLot;
                    }
                    else
                    {
                        //servicio
                        vm.PosItems[i].Service = true;
                    }

                }

            }


            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status != POSStatus.Cancelado &&
                                                            (a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy
                                                            || a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal)
                                                            );

            if (POS_Data == null)
                return RedirectToAction("Index");

            if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy || POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.AmigoPaguito)
            {
                if (vm.POSSwapVM != null && !string.IsNullOrEmpty(vm.POSSwapVM.TAG))
                {
                    bool TagExist = _RetailCustomerTagsRespository.CodeExists(vm.POSSwapVM.TAG, null, CurrentCompanyId, (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.AmigoPaguito));

                    if (TagExist)
                    {
                        ModelState.AddModelError("POSSwapVM.TAG", "El tag Ingresado ya existe en la base de datos");
                    }
                }
            }


            if (!ModelState.IsValid)
                goto _Return;

            try
            {
                int? NewSwapPosId = null;
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    #region Replace Tag
                    string OldTag = POS_Data.SA_POSCreditPayJoy.TAG;

                    var OldTagData = _RetailCustomerTagsRespository.GetSingle(a => a.Cat_CustomerId_FK == POS_Data.Cat_ProspectId_FK && a.Tag == OldTag);

                    if (OldTagData != null)
                    {
                        OldTagData.Tag = vm.POSSwapVM.TAG;
                        _RetailCustomerTagsRespository.Edit(OldTagData);
                        //POS_Data.SA_POSCreditPayJoy.TAG = vm.POSSwapVM.TAG;
                    }

                    #endregion




                    #region Regreso 

                    POS_Data.Modified_Date = DateTime.Now;
                    POS_Data.Modified_User = CurrentUserId;

                    vm.PosItems.ForEach(item =>
                    {
                        // No tomar en cuenta los items que son un regalo
                        var ItemData = POS_Data.SA_POSItems.Where(a => a.Id == item.Id && a.ItIsAGift == false).FirstOrDefault();

                        if (ItemData != null)
                        {
                            ItemData.SA_POSItemsLot.ToList()
                                                   .ForEach(lot =>
                                                   {

                                                       //int _WHS_LotItemId = PosItemLot.WHS_LotItemId;
                                                       var Lots = lot.Warehouse_LotItem;


                                                       Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                                       Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);

                                                       _Warehouse_LotItemRepository.Edit(Lots);

                                                       #region Historico

                                                       decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                       Warehouse_Historical historical = new Warehouse_Historical();
                                                       int TypeMovementId = 20;//POS
                                                       historical.AddWarehouseHistorical(Lots, TypeMovementId, POS_Data.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, POS_Data.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, POS_Data.Folio);
                                                       _Warehouse_HistoricalRepository.Add(historical);

                                                       #endregion


                                                   });
                        }

                    });

                    _SA_POSRepository.Edit(POS_Data);
                    #endregion


                    #region Swap

                    SA_POS NewPOs = new SA_POS();

                    vm.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();

                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "Vouchers");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);
                    var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                    NewPOs.NewPOs(vm, CurrentUserId, true, CurrentCompanyId, pathString, POSType);
                    //NewPOs.Total = 0;
                    //NewPOs.Subtotal = 0;
                    //foreach (var POsItem in NewPOs.SA_POSItems)
                    //{
                    //    POsItem.SubTotal = 0;
                    //    POsItem.Total = 0;
                    //}

                    NewPOs.SwapOriginPOSId_FK = vm.Id;
                    NewPOs.Status = POSStatus.CapturandoDatosAuditoria;

                    _SA_POSRepository.Add(NewPOs);
                    _unitOfWork.Commit();
                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);
                    _unitOfWork.Commit();

                    var Items = vm.PosItems.Where(a => a.Service != true && a.Swap == false).ToList();

                    for (int PosItem = 0; PosItem < Items.Count(); PosItem++)
                    {
                        foreach (var PosItemLot in Items[PosItem].Lst_SA_POSItemsLot)
                        {
                            int _WHS_LotItemId = PosItemLot.WHS_LotItemId;
                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == _WHS_LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);

                            //if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= PosItemLot.Quantity)
                            //{
                            Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - PosItemLot.Quantity, CurrentUserId);
                            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - PosItemLot.Quantity, CurrentUserId);
                            _Warehouse_LotItemRepository.Edit(Lots);

                            #region Historico

                            decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                            Warehouse_Historical historical = new Warehouse_Historical();
                            int TypeMovementId = 20;//POS
                            historical.AddWarehouseHistorical(Lots, TypeMovementId, NewPOs.Id, (Lots.CurrentQuantity + PosItemLot.Quantity), PosItemLot.Quantity, false, CurrentUserId, NewPOs.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity + PosItemLot.Quantity, AverageCost, AverageCost, NewPOs.Folio);
                            _Warehouse_HistoricalRepository.Add(historical);

                            #endregion
                            //}
                            //else
                            //{
                            //    ModelState.AddModelError("PosItems[" + PosItem + "].ItemDescription", Resource.ErrorPicking);
                            //    goto _Return;
                            //}

                        }
                    }

                    #region Historico  servicios
                    //foreach (var item in vm.PosItems.Where(a => a.Service == true))
                    //{


                    //    decimal AverageCost = item.Price ?? 0;
                    //    var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                    //    Warehouse_Historical historical = new Warehouse_Historical();
                    //    int TypeMovementId = 20;//POS
                    //    historical.AddWarehouseHistorical(WHI, TypeMovementId, NewPOs.Id, 1, 1, false, CurrentUserId, NewPOs.Id, 1, AverageCost, AverageCost, NewPOs.Folio);
                    //    _Warehouse_HistoricalRepository.Add(historical);


                    //}
                    #endregion


                    _unitOfWork.Commit();
                    #endregion

                    NewSwapPosId = NewPOs.Id;
                    scope.Complete();
                }


                if (NewSwapPosId != null)
                {

                    //if (vm.FinancialCompany == FinancialCompanies.CreditoTotal)
                    //{
                    //    // Registrar Swap en módulo de créditos

                    //}
                    vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(Convert.ToInt32(vm.POSSwapVM.TAG)));
                    if (vm.POS_CreditoTotalVM != null)
                    {
                        vm.POS_CreditoTotalVM.Folio = vm.POS_CreditoTotalVM.CreditoId.ToString();
                        vm.POS_CreditoTotalVM.SA_POSId = NewSwapPosId; vm.POS_CreditoTotalVM.PosItems = vm.PosItems; vm.POS_CreditoTotalVM.CurrentCompanyId = CurrentCompanyId;
                        if (Helpers.Credit.CreditPOSHelper.RegistrarCambioEquipo(vm.POS_CreditoTotalVM, CurrentUserId))
                        {
                            CT_RegisterSwapTransaction(Convert.ToInt32(vm.POS_CreditoTotalVM.Folio), NewSwapPosId.Value);
                        }
                        
                    }
                    return RedirectToAction("AddAuditData", new { Id = NewSwapPosId });
                }

            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _Return:
            ViewBag.Action = "Swap";
            ViewBag.Title = string.Format("{0} ", "Swap");

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Swap, true);
            return View("Create", vm);
        }

        public ActionResult Cancel(int Id)
        {

            POSVM vm = new POSVM();

            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("POS_Cancelar") && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("POS_CancelarPayJoy") && !User.IsInRole("POS_CancelarLessPago"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });





                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Status != POSStatus.Cancelado
                                                                //&&
                                                                //a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.PayJoy
                                                                );

                if (POS_Data == null)
                    return RedirectToAction("Index");

                if (POS_Data.RetailTypeSale.ItsALayaway && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("Admin"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (POS_Data.RetailTypeSale.FinancialCompanyData != null && DateTime.Now.Date > POS_Data.Created_Date.Date)
                {
                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy && !User.IsInRole("POS_CancelarPayJoy") && !User.IsInRole("Admin"))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.Otros && !User.IsInRole("POS_CancelarLessPago") && !User.IsInRole("Admin"))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });
                }

                DateTime MaximumDayToCancel = DateTime.Now;
                if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy || POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.Otros)
                {
                    MaximumDayToCancel = POS_Data.Created_Date.AddDays(POS_Data.Company.CompanyConfigPOS.MaximumDaysCancelPayjoy);
                }
                else
                {
                    if (POS_Data.Invoiced)
                    {
                        // 2026-01-13
                        // Verificar si la operación POS NO es de crédito total
                        if (POS_Data.RetailTypeSale?.FinancialCompanyData != FinancialCompanies.CreditoTotal)
                            return RedirectToAction("Index");

                        // Verificar que se permite la cancelación para Crédito Total
                        if (_CreditInfoService.ParamValueBoolean("Operacion", "PermitirCancelacionCT").Value == false)
                            return RedirectToAction("Index");

                    }
                    MaximumDayToCancel = POS_Data.Created_Date.AddDays(POS_Data.Company.CompanyConfigPOS.MaximumDaysCancel);
                }


                // Verificar si la operación POS es de crédito total
                if (POS_Data.RetailTypeSale?.FinancialCompanyData == FinancialCompanies.CreditoTotal)
                {
                    var rel = POS_Data.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == POS_Data.Id);
                    if (rel != null)
                    {
                        var credito = rel.Credito;
                        if (credito != null)
                        {
                            if (credito.Producto.DiasCancelacion != null)
                            {
                                var dias = Convert.ToDouble(credito.Producto.DiasCancelacion);
                                MaximumDayToCancel = POS_Data.Created_Date.AddDays(dias);
                            }
                        }
                    }
                }
                // Verificar si la operación POS es un swap de crédito total
                if (POS_Data.RetailTypeSale?.Code == "SWAP_CT")
                {
                    var rel = POS_Data.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == POS_Data.Id);
                    if (rel != null)
                    {
                        var credito = rel.Credito;
                        if (credito != null)
                        {
                            if (credito.Producto.DiasCancelacion != null)
                            {
                                var dias = Convert.ToDouble(credito.Producto.DiasCancelacion);
                                MaximumDayToCancel = POS_Data.Created_Date.AddDays(dias);
                            }
                        }
                    }
                }


                if (DateTime.Now.Date > MaximumDayToCancel.Date)
                    return RedirectToAction("Index");

                vm = new POSVM(POS_Data)
                {
                    Comments = ""
                };
            }
            catch (Exception e)
            {
                Services._Utils._Utilities.AddLog2("catch en cancelacion");
                Services._Utils._Utilities.AddLog2(e.Message);
                Services._Utils._Utilities.AddLog2(e.InnerException?.Message);
                Services._Utils._Utilities.AddLog2(e.StackTrace);

                return RedirectToAction("Index");
            }

            ViewBag.Action = "Cancel";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);

            return View("Create", vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Cancel(POSVM vm)
        {

            //return RedirectToAction("Working", "Error", new { Area = "" });

            if (!User.IsInRole("Admin") && !User.IsInRole("POS_Cancelar") && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("POS_CancelarPayJoy"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            if (!ModelState.IsValid)
                goto _return;

            try
            {

                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != POSStatus.Cancelado
                                                               //&&a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.PayJoy
                                                               );

                if (POS_Data == null)
                    return RedirectToAction("Index");

                if (POS_Data.RetailTypeSale.ItsALayaway && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("Admin"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (POS_Data.RetailTypeSale.FinancialCompanyData != null && DateTime.Now.Date > POS_Data.Created_Date.Date)
                {
                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy && !User.IsInRole("POS_CancelarPayJoy") && !User.IsInRole("Admin"))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.Otros && !User.IsInRole("POS_CancelarLessPago") && !User.IsInRole("Admin"))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


                }


                if ((POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy || POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.Otros)
                    && POS_Data.Invoiced)
                {

                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        POS_Data.Status = POSStatus.Cancelado;
                        POS_Data.Modified_Date = DateTime.Now;
                        POS_Data.Modified_User = CurrentUserId;
                        POS_Data.Comments += " " + vm.Comments;

                        var TagANyPayReference = _RetailCustomerTagsRespository.FindBy(a => a.Tag.ToUpper() == POS_Data.SA_POSCreditPayJoy.TAG.ToUpper())
                                                                                  .Any(a => a.RetailCustomerTag_PaymentRenference.Any());
                        if (!TagANyPayReference)
                            _RetailCustomerTagsRespository.DeleteWhere(a => a.Tag == POS_Data.SA_POSCreditPayJoy.TAG);


                        foreach (var item in vm.PosItems)
                        {
                            var ItemData = POS_Data.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                            if (ItemData != null)
                            {

                                ItemData.Cancelled = true;
                                _SA_POSItemsRepository.Edit(ItemData);

                                if (ItemData.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))//Sys_TypeProductId_FK=4 =>Servicio
                                {
                                    decimal AverageCost = item.Price ?? 0;
                                    var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                                    Warehouse_Historical historical = new Warehouse_Historical();
                                    int TypeMovementId = 20;//POS
                                    historical.AddWarehouseHistorical(WHI, TypeMovementId, POS_Data.Id, 0, 1, false, CurrentUserId, POS_Data.Id, 1, AverageCost, AverageCost, POS_Data.Folio);
                                    _Warehouse_HistoricalRepository.Add(historical);
                                }
                                else
                                {




                                    ItemData.SA_POSItemsLot.ToList()
                                                       .ForEach(lot =>
                                                       {
                                                           var Lots = lot.Warehouse_LotItem;
                                                           int _WHS_LotItemId = lot.WHS_LotItemId_FK;
                                                           decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                                           Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                                           Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);
                                                           _Warehouse_LotItemRepository.Edit(Lots);

                                                           if (POS_Data.RetailTypeSale.ItsALayaway || POS_Data.RetailTypeSale.IsTheSaleInSoriana)///Reservados
                                                           {
                                                               var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                                                               if (reserva != null)
                                                               {
                                                                   reserva.UpdateWarehouseReserved(_WHS_LotItemId, lot.Quantity, reserva.Quantity, 20, POS_Data.Id, CurrentUserId, false, false, POS_Data.Folio);
                                                                   _Warehouse_ReservedRepository.Edit(reserva);
                                                               }
                                                           }

                                                           #region Historico

                                                           //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                           Warehouse_Historical historical = new Warehouse_Historical();
                                                           int TypeMovementId = 20;//POS
                                                           historical.AddWarehouseHistorical(Lots, TypeMovementId, POS_Data.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, POS_Data.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, POS_Data.Folio);
                                                           _Warehouse_HistoricalRepository.Add(historical);

                                                           #endregion



                                                       });
                                }

                            }
                        }

                        _SA_POSRepository.Edit(POS_Data);
                        _unitOfWork.Commit();

                        scope.Complete();

                    }

                    return RedirectToAction("Index");

                }
                else
                {
                    vm.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();

                    POS_Data.SA_POSPaymentsMethod.ToList()
                                                 .ForEach(pay => vm.Lst_PaymentMethods.Add(new POSPaymentsMethodVM(pay)));

                    var TypeSale_Cancel = _RetailTypeSaleRepository.GetSingle(a => a.ItsACancel);

                    if (TypeSale_Cancel == null)
                    {
                        ModelState.AddModelError("", "Favor de agregar el tipo de venta CANCELACION con Codigo CAN");
                        goto _return;
                    }

                    var MetodoPago = _RetailPaymentMethodRepository.GetSingle(a => a.Code == "EFVO");

                    if (MetodoPago == null)
                    {
                        ModelState.AddModelError("", "Favor de agregar el metodo de pago Efectivo con codigo EFVO ");
                        goto _return;
                    }

                    int? NewCancelPosId = null;
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {

                        if (POS_Data.RetailTypeSale?.FinancialCompanyData == FinancialCompanies.PayJoy || POS_Data.RetailTypeSale?.FinancialCompanyData == FinancialCompanies.AmigoPaguito)
                        {
                            var TagANyPayReference = _RetailCustomerTagsRespository.FindBy(a => a.Tag.ToUpper() == POS_Data.SA_POSCreditPayJoy.TAG.ToUpper())
                                                                                   .Any(a => a.RetailCustomerTag_PaymentRenference.Any());
                            if (!TagANyPayReference)
                                _RetailCustomerTagsRespository.DeleteWhere(a => a.Tag == POS_Data.SA_POSCreditPayJoy.TAG);
                        }



                        SA_POS NewCancelPos = new SA_POS();

                        var CancelVM = vm;

                        CancelVM.TypeSaleItsALayaway = false;
                        CancelVM.RequireInvoice = false;

                        CancelVM.RetailTypeSaleId = TypeSale_Cancel.Id;
                        CancelVM.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                        CancelVM.RequireInvoice = false;


                        if (vm.PosItems.All(a => a.Cancel))
                        {
                            CancelVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
                            POS_Data.SA_POSPaymentsMethod.ToList().ForEach(pay =>
                            {
                                var Payment = new POSPaymentsMethodVM(pay);
                                if (POS_Data.RetailTypeSale.ItsALayaway)
                                {
                                    Payment.Amount = 0;
                                    Payment.AmountMXN = 0;
                                }
                                else
                                {
                                    Payment.Amount *= -1;
                                    Payment.AmountMXN *= -1;
                                }
                                //Payment.Amount *= -1;
                                //Payment.AmountMXN *= -1;
                                CancelVM.Lst_PaymentMethods.Add(Payment);
                            });



                        }
                        else
                        {

                            var Payment = new POSPaymentsMethodVM(POS_Data.SA_POSPaymentsMethod.First())
                            {
                                Amount = (CancelVM.PosItems.Where(a => a.Cancel).Sum(a => a.Subtotal) * -1),

                            };
                            Payment.AmountMXN = Payment.Amount * Payment.ExchangeRate;

                            CancelVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>() { Payment };


                        }


                        if (POS_Data.RetailTypeSale?.Code == "SWAP_CT")
                        {
                            var _device = vm.PosItems.LastOrDefault();
                            if (_device != null)
                            {
                                _device.Cancel = false;
                            }
                        }


                        CancelVM.PosItems = vm.PosItems.Where(a => a.Cancel).ToList();

                        foreach (var item in CancelVM.PosItems)
                        {
                            if (POS_Data.RetailTypeSale.ItsALayaway)
                            {
                                item.Subtotal = 0;
                                item.Quantity *= -1;
                                item.Price = 0;
                                item.Total = 0;

                            }
                            else
                            {
                                item.Subtotal *= -1;
                                item.Quantity *= -1;
                            }


                        }


                        CancelVM.FinancialCompany = null;
                        var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                        NewCancelPos.NewPOs(CancelVM, CurrentUserId, true, CurrentCompanyId, "", POSType, true);
                        NewCancelPos.SwapOriginPOSId_FK = vm.Id;
                        NewCancelPos.Status = POSStatus.VentaTerminada;
                        //NewCancelPos.CommentsCancelation = CancelVM.CommentsCancelation;


                        if (POS_Data.Invoiced)
                        {
                            NewCancelPos.RequireInvoice = true;
                            NewCancelPos.Invoiced = false;
                        }

                        _SA_POSRepository.Add(NewCancelPos);
                        _unitOfWork.Commit();
                        var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                        Branch.POS_NextFolio += 1;
                        _WarehouseRepository.Edit(Branch);
                        _unitOfWork.Commit();




                        foreach (var item in vm.PosItems.Where(a => a.Cancel).ToList())
                        {
                            var ItemData = POS_Data.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                            if (ItemData != null)
                            {

                                ItemData.Cancelled = true;
                                _SA_POSItemsRepository.Edit(ItemData);

                                if (ItemData.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))//Sys_TypeProductId_FK=4 =>Servicio
                                {
                                    decimal AverageCost = item.Price ?? 0;
                                    var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                                    Warehouse_Historical historical = new Warehouse_Historical();
                                    int TypeMovementId = 20;//POS
                                    historical.AddWarehouseHistorical(WHI, TypeMovementId, NewCancelPos.Id, 0, 1, false, CurrentUserId, NewCancelPos.Id, 1, AverageCost, AverageCost, NewCancelPos.Folio);
                                    _Warehouse_HistoricalRepository.Add(historical);
                                }
                                else
                                {




                                    foreach (var lot in ItemData.SA_POSItemsLot)
                                    {
                                        var Lots = lot.Warehouse_LotItem;
                                        int _WHS_LotItemId = lot.WHS_LotItemId_FK;
                                        decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                        Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                        Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);
                                        _Warehouse_LotItemRepository.Edit(Lots);

                                        if (POS_Data.RetailTypeSale.ItsALayaway || POS_Data.RetailTypeSale.IsTheSaleInSoriana)///Reservados
                                        {
                                            var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                                            if (reserva != null)
                                            {
                                                reserva.UpdateWarehouseReserved(_WHS_LotItemId, lot.Quantity, reserva.Quantity, 20, NewCancelPos.Id, CurrentUserId, false, false, NewCancelPos.Folio);
                                                _Warehouse_ReservedRepository.Edit(reserva);
                                            }
                                        }

                                        #region Historico

                                        //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                        Warehouse_Historical historical = new Warehouse_Historical();
                                        int TypeMovementId = 20;//POS
                                        historical.AddWarehouseHistorical(Lots, TypeMovementId, NewCancelPos.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, NewCancelPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, NewCancelPos.Folio);
                                        _Warehouse_HistoricalRepository.Add(historical);

                                        #endregion



                                    }
                                }

                            }
                        }

                        //if (vm.CancelStatus == POSStatus.CanceladoParcial && vm.PosItems.All(a => a.Cancel))
                        //(vm.PosItems.All(a => a.Cancel) ? POSStatus.Cancelado : POSStatus.CanceladoParcial);

                        POS_Data.Modified_Date = DateTime.Now;
                        POS_Data.Modified_User = CurrentUserId;
                        POS_Data.Status = POS_Data.SA_POSItems.All(a => a.Cancelled) ? POSStatus.Cancelado : POSStatus.CanceladoParcial;
                        _SA_POSRepository.Edit(POS_Data);
                        _unitOfWork.Commit();
                        NewCancelPosId = NewCancelPos.Id;
                        scope.Complete();



                    }





                    if (NewCancelPosId != null)
                    {
                        var rel = POS_Data.CreSA_POS_Credito.Where(a => a.SA_POSId == POS_Data.Id).FirstOrDefault();
                        if (rel != null)
                        {
                            var credito = rel.Credito;
                            if (credito != null)
                            {
                                if (Helpers.Credit.CreditPOSHelper.CancelarCredito(credito.Id, NewCancelPosId))
                                {
                                    CT_RegisterCancelTransaction(credito.Id, POS_Data.Id);
                                }
                            }
                        }

                        return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewCancelPosId.Value) });

                    }

                }




            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }




        _return:
            ViewBag.Action = "Cancel";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);
            return View("Create", vm);
        }

        public ActionResult CT_Cancel_WithSwap(int Id)
        {

            POSVM vm = new POSVM();

            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("POS_Cancelar") && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("POS_CancelarPayJoy") && !User.IsInRole("POS_CancelarLessPago"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });





                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Status != POSStatus.Cancelado
                                                                //&&
                                                                //a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.PayJoy
                                                                );

                if (POS_Data == null)
                    return RedirectToAction("Index");

                if (POS_Data.RetailTypeSale.ItsALayaway && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("Admin"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                if (POS_Data.RetailTypeSale.FinancialCompanyData != null && DateTime.Now.Date > POS_Data.Created_Date.Date)
                {
                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy && !User.IsInRole("POS_CancelarPayJoy") && !User.IsInRole("Admin"))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.Otros && !User.IsInRole("POS_CancelarLessPago") && !User.IsInRole("Admin"))
                        return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });
                }

                DateTime MaximumDayToCancel = DateTime.Now;
                if (POS_Data.RetailTypeSale?.FinancialCompanyData == FinancialCompanies.CreditoTotal)
                {
                    var rel = POS_Data.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == POS_Data.Id);
                    if (rel != null)
                    {
                        var credito = rel.Credito;
                        if (credito != null)
                        {
                            if (credito.Producto.DiasCancelacion != null)
                            {
                                var dias = Convert.ToDouble(credito.Producto.DiasCancelacion);
                                MaximumDayToCancel = POS_Data.Created_Date.AddDays(dias);
                            }
                        }
                    }
                }
                else
                {
                    if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy || POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.Otros)
                    {
                        MaximumDayToCancel = POS_Data.Created_Date.AddDays(POS_Data.Company.CompanyConfigPOS.MaximumDaysCancelPayjoy);
                    }
                    else
                    {
                        if (POS_Data.Invoiced)
                            return RedirectToAction("Index");
                        MaximumDayToCancel = POS_Data.Created_Date.AddDays(POS_Data.Company.CompanyConfigPOS.MaximumDaysCancel);
                    }
                }


                if (DateTime.Now.Date > MaximumDayToCancel.Date)
                    return RedirectToAction("Index");

                vm = new POSVM(POS_Data)
                {
                    Comments = ""
                };
            }
            catch (Exception e)
            {
                Services._Utils._Utilities.AddLog2("catch en cancelacion");
                Services._Utils._Utilities.AddLog2(e.Message);
                Services._Utils._Utilities.AddLog2(e.InnerException?.Message);
                Services._Utils._Utilities.AddLog2(e.StackTrace);

                return RedirectToAction("Index");
            }

            // Crédito Total
            // La operación es de Crédito Total?
            // Hay un swap asociado?
            // Utilizar el dispositivo entregado en el swap
            vm.PosItems = CT_Check_PosItems(vm.PosItems, vm.Id.Value);


            ViewBag.Action = "CT_Cancel_WithSwap";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);
            return View("Create", vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CT_Cancel_WithSwap(POSVM vm)
        {

            //return RedirectToAction("Working", "Error", new { Area = "" });

            if (!User.IsInRole("Admin") && !User.IsInRole("POS_Cancelar") && !User.IsInRole("POS_CancelarApartado") && !User.IsInRole("POS_CancelarPayJoy"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            if (!ModelState.IsValid)
                goto _return;

            try
            {

                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != POSStatus.Cancelado
                                                               //&&a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.PayJoy
                                                               );

                if (POS_Data == null)
                    return RedirectToAction("Index");

                if (POS_Data.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal)
                {
                    POS_Data.Status = POSStatus.Cancelado;

                    POS_Data.SA_POSItems.Clear();

                    vm.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();

                    POS_Data.SA_POSPaymentsMethod.ToList()
                                                 .ForEach(pay => vm.Lst_PaymentMethods.Add(new POSPaymentsMethodVM(pay)));

                    var TypeSale_Cancel = _RetailTypeSaleRepository.GetSingle(a => a.ItsACancel);

                    if (TypeSale_Cancel == null)
                    {
                        ModelState.AddModelError("", "Favor de agregar el tipo de venta CANCELACION con Codigo CAN");
                        goto _return;
                    }


                    int? NewCancelPosId = null;
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {

                        SA_POS NewCancelPos = new SA_POS();

                        var CancelVM = vm;

                        CancelVM.TypeSaleItsALayaway = false;
                        CancelVM.RequireInvoice = false;

                        CancelVM.RetailTypeSaleId = TypeSale_Cancel.Id;
                        CancelVM.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                        CancelVM.RequireInvoice = false;

                        CancelVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
                        POS_Data.SA_POSPaymentsMethod.ToList().ForEach(pay =>
                        {
                            var Payment = new POSPaymentsMethodVM(pay);
                            Payment.Amount *= -1;
                            Payment.AmountMXN *= -1;
                            CancelVM.Lst_PaymentMethods.Add(Payment);
                        });




                        CancelVM.PosItems = CT_Check_PosItems(vm.PosItems, vm.Id.Value); //vm.PosItems.Where(a => a.Cancel).ToList();


                        foreach (var item in CancelVM.PosItems)
                        {
                                item.Subtotal *= -1;
                                item.Quantity *= -1;
                        }

                        CancelVM.FinancialCompany = null;
                        var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                        NewCancelPos.NewPOs(CancelVM, CurrentUserId, true, CurrentCompanyId, "", POSType, true);
                        NewCancelPos.SwapOriginPOSId_FK = vm.Id;
                        NewCancelPos.Status = POSStatus.VentaTerminada;

                        var POSItemOne = NewCancelPos.SA_POSItems.FirstOrDefault();
                        POSItemOne.SA_POSId_FK = vm.Id.Value;

                        //NewCancelPos.CommentsCancelation = CancelVM.CommentsCancelation;


                        if (POS_Data.Invoiced)
                        {
                            NewCancelPos.RequireInvoice = true;
                            NewCancelPos.Invoiced = false;
                        }

                        _SA_POSRepository.Add(NewCancelPos);
                        _unitOfWork.Commit();
                        var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                        Branch.POS_NextFolio += 1;
                        _WarehouseRepository.Edit(Branch);
                        _unitOfWork.Commit();


                        var ItemDataB = CT_Check_SA_POSItems(vm.Id.Value);
                        if (ItemDataB != null)
                        {
                            ItemDataB.Cancelled = true;
                            _SA_POSItemsRepository.Edit(ItemDataB);

                            foreach (var lot in ItemDataB.SA_POSItemsLot)
                            {
                                var Lots = lot.Warehouse_LotItem;
                                int _WHS_LotItemId = lot.WHS_LotItemId_FK;
                                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);
                                _Warehouse_LotItemRepository.Edit(Lots);

                                if (POS_Data.RetailTypeSale.ItsALayaway || POS_Data.RetailTypeSale.IsTheSaleInSoriana)///Reservados
                                {
                                    var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                                    if (reserva != null)
                                    {
                                        reserva.UpdateWarehouseReserved(_WHS_LotItemId, lot.Quantity, reserva.Quantity, 20, NewCancelPos.Id, CurrentUserId, false, false, NewCancelPos.Folio);
                                        _Warehouse_ReservedRepository.Edit(reserva);
                                    }
                                }

                                #region Historico

                                //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                int TypeMovementId = 20;//POS
                                historical.AddWarehouseHistorical(Lots, TypeMovementId, NewCancelPos.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, NewCancelPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, NewCancelPos.Folio);
                                _Warehouse_HistoricalRepository.Add(historical);

                                #endregion



                            }

                        }

                        //foreach (var item in vm.PosItems.Where(a => a.Cancel).ToList())
                        //{
                        //    var ItemData = POS_Data.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                        //    if (ItemData != null)
                        //    {

                        //        ItemData.Cancelled = true;
                        //        _SA_POSItemsRepository.Edit(ItemData);

                        //        if (ItemData.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))//Sys_TypeProductId_FK=4 =>Servicio
                        //        {
                        //            decimal AverageCost = item.Price ?? 0;
                        //            var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                        //            Warehouse_Historical historical = new Warehouse_Historical();
                        //            int TypeMovementId = 20;//POS
                        //            historical.AddWarehouseHistorical(WHI, TypeMovementId, NewCancelPos.Id, 0, 1, false, CurrentUserId, NewCancelPos.Id, 1, AverageCost, AverageCost, NewCancelPos.Folio);
                        //            _Warehouse_HistoricalRepository.Add(historical);
                        //        }
                        //        else
                        //        {




                        //            foreach (var lot in ItemData.SA_POSItemsLot)
                        //            {
                        //                var Lots = lot.Warehouse_LotItem;
                        //                int _WHS_LotItemId = lot.WHS_LotItemId_FK;
                        //                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                        //                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                        //                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);
                        //                _Warehouse_LotItemRepository.Edit(Lots);

                        //                if (POS_Data.RetailTypeSale.ItsALayaway || POS_Data.RetailTypeSale.IsTheSaleInSoriana)///Reservados
                        //                {
                        //                    var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                        //                    if (reserva != null)
                        //                    {
                        //                        reserva.UpdateWarehouseReserved(_WHS_LotItemId, lot.Quantity, reserva.Quantity, 20, NewCancelPos.Id, CurrentUserId, false, false, NewCancelPos.Folio);
                        //                        _Warehouse_ReservedRepository.Edit(reserva);
                        //                    }
                        //                }

                        //                #region Historico

                        //                //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        //                Warehouse_Historical historical = new Warehouse_Historical();
                        //                int TypeMovementId = 20;//POS
                        //                historical.AddWarehouseHistorical(Lots, TypeMovementId, NewCancelPos.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, NewCancelPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, NewCancelPos.Folio);
                        //                _Warehouse_HistoricalRepository.Add(historical);

                        //                #endregion



                        //            }
                        //        }

                        //    }
                        //}


                        POS_Data.Modified_Date = DateTime.Now;
                        POS_Data.Modified_User = CurrentUserId;
                        POS_Data.Status = POS_Data.SA_POSItems.All(a => a.Cancelled) ? POSStatus.Cancelado : POSStatus.CanceladoParcial;
                        _SA_POSRepository.Edit(POS_Data);
                        _unitOfWork.Commit();
                        NewCancelPosId = NewCancelPos.Id;
                        scope.Complete();



                    }





                    if (NewCancelPosId != null)
                    {
                        var rel = POS_Data.CreSA_POS_Credito.Where(a => a.SA_POSId == POS_Data.Id).FirstOrDefault();
                        if (rel != null)
                        {
                            var credito = rel.Credito;
                            if (credito != null)
                            {
                                Helpers.Credit.CreditPOSHelper.CancelarCredito(credito.Id);
                            }
                        }

                        return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewCancelPosId.Value) });

                    }

                }




            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }




        _return:
            ViewBag.Action = "Cancel";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);
            return View("Create", vm);
        }

        public ActionResult Return(int Id)
        {

            POSVM vm = new POSVM();

            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("POS_Dev"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


                var DevData = _RetailTypeSaleRepository.GetSingle(a => a.ItsAReturn && a.Active && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DevData == null || DevData == null)
                    return RedirectToAction("Index");



                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Status != POSStatus.Cancelado &&
                                                                a.Status != POSStatus.CanceladoParcial &&
                                                                a.ReturnStatus != POSReturn.ReturnComplete &&
                                                                a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.PayJoy
                                                                );

                if (POS_Data == null)
                    return RedirectToAction("Index");


                var MaximumDayToReturn = POS_Data.Created_Date.AddDays(POS_Data.Company.CompanyConfigPOS.MaximumDaysReturn);


                // Verificar si la operación POS es de crédito total
                if (POS_Data.RetailTypeSale?.FinancialCompanyData == FinancialCompanies.CreditoTotal)
                {
                    var rel = POS_Data.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == POS_Data.Id);
                    if (rel != null)
                    {
                        var credito = rel.Credito;
                        if (credito != null)
                        {
                            if (credito.Producto.DiasDevolucion != null)
                            {
                                var dias = Convert.ToDouble(credito.Producto.DiasDevolucion);
                                MaximumDayToReturn = POS_Data.Created_Date.AddDays(dias);
                            }
                        }
                    }
                }


                if (DateTime.Now.Date > MaximumDayToReturn.Date)
                    return RedirectToAction("Index");


                vm = new POSVM(POS_Data)
                {
                    RequireInvoice = false,
                    RequireInsurance = false,
                    RetailTypeSaleId = DevData.Id,
                    RetailTypeSale = DevData.Name,

                };



                foreach (var item in vm.PosItems)
                {
                    item.Quantity -= (item.QuantityReturn ?? 0);
                }



            }
            catch (Exception e)
            {
                Services._Utils._Utilities.AddLog2("catch en devolucion");
                Services._Utils._Utilities.AddLog2(e.Message);
                Services._Utils._Utilities.AddLog2(e.InnerException?.Message);
                Services._Utils._Utilities.AddLog2(e.StackTrace);

                return RedirectToAction("Index");
            }
            ViewBag.Action = "Return";
            ViewBag.Title = string.Format("{0}", Resource.Return1);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Devolucion, true);
            return View("Create", vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Return(POSVM vm)
        {
            try
            {

                if (!User.IsInRole("Admin") && !User.IsInRole("POS_Dev"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


                if (!ModelState.IsValid)
                { Helpers.Credit.CreditPOSHelper.LogError("POS.Return !ModelState.IsValid " + Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId); goto _return; }



                var DataPos = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               ///a.RetailTypeSale.ItsAReturn &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != POSStatus.CanceladoParcial &&
                                                               a.Status != POSStatus.Cancelado &&
                                                               a.ReturnStatus != POSReturn.ReturnComplete &&
                                                               a.ReasonCancelationId_FK == null &&
                                                               a.RetailTypeSale.FinancialCompanyData == null &&
                                                               a.RetailTypeSale.ItsAPayment == false
                                                               );

                ICreditInfoService CreditInfo = new CreditInfoService();
                int CreditId = CreditInfo.CreditoIdPorVentaId(Convert.ToInt32(vm.Id));
                if (CreditId != 0)
                {
                    DataPos = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Status != POSStatus.CanceladoParcial &&
                                                                   a.Status != POSStatus.Cancelado &&
                                                                   a.ReturnStatus != POSReturn.ReturnComplete &&
                                                                   a.ReasonCancelationId_FK == null &&
                                                                   a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal &&
                                                                   a.RetailTypeSale.ItsAPayment == false
                                                                   );

                }

                if (DataPos == null)
                {
                    Helpers.Credit.CreditPOSHelper.LogError("POS.Return - DataPOS null", CurrentUserId, CurrentCompanyId);
                    return RedirectToAction("Index");

                }

                if (DataPos.SA_POSPaymentsMethod.All(a => a.RetailPaymentMethod.PaymentIsElectronic))
                {
                    if (!vm.PosItems.All(a => a.QuantityReturn == a.Quantity))
                        ModelState.AddModelError("PosItems", "Favor de hacer la devolución completa, no se permiten hacer devoluciones parciales cuando hay mas de un metodo de pago o el metodo de pago es diferente a efectivo");
                }


                if (!ModelState.IsValid)
                { Helpers.Credit.CreditPOSHelper.LogError("POS.Return DataPos.SA_POSPaymentsMethod " + Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId); goto _return; }


                var DevData = _RetailTypeSaleRepository.GetSingle(a => a.ItsAReturn);
                var PaymentMethodData = _RetailPaymentMethodRepository.GetSingle(a => a.Code == "DEVOLUCION" && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DevData == null || PaymentMethodData == null)
                {
                    Helpers.Credit.CreditPOSHelper.LogError("POS.Return DataPos.SA_POSPaymentsMethod " + Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId);
                    return RedirectToAction("Index");
                }


                int? NewReturnPosId = null;
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    //SA_POS NewReturnPos = new SA_POS();

                    var returnVM = vm;
                    returnVM.TypeSaleItsALayaway = false;
                    returnVM.RequireInvoice = false;

                    returnVM.RetailTypeSaleId = DevData.Id;
                    returnVM.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                    returnVM.RequireInvoice = false;

                    List<POSItemsVM> returnItems = new List<POSItemsVM>();


                    ///////////////
                    ///
                    foreach (var item in vm.PosItems.Where(a => a.QuantityReturn > 0).ToList())
                    {
                        var PoItem = DataPos.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                        if (PoItem == null)
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                            Helpers.Credit.CreditPOSHelper.LogError("POS.Return PoItem == null || PaymentMethodData == null " + Helpers.Credit.CreditModelStateError.ModelErrors(ModelState), CurrentUserId, CurrentCompanyId);
                            goto _return;

                        }

                        var NewReturnItem = new POSItemsVM()
                        {
                            ItemId = PoItem.Cat_ItemId_FK,
                            Quantity = item.QuantityReturn,
                            Price = PoItem.UnitPrice,//(*-1),
                            Subtotal = (item.QuantityReturn * PoItem.UnitPrice),
                            Gift = PoItem.ItIsAGift,

                            //Lst_SA_POSItemsLot=

                        };

                        //NewReturnItem.Subtotal = (item.QuantityReturn * PoItem.UnitPrice);
                        NewReturnItem.Total = NewReturnItem.Subtotal;



                        PoItem.QuantityReturn = ((PoItem.QuantityReturn ?? 0) + item.QuantityReturn);
                        PoItem.TotalReturn = (PoItem.TotalReturn ?? 0) + (item.QuantityReturn * PoItem.UnitPrice);
                        PoItem.Modified_Date = DateTime.Now;
                        PoItem.Modified_User = CurrentUserId;
                        _SA_POSItemsRepository.Edit(PoItem);



                        List<POSItemsLotVM> ReturnItemsLot = new List<POSItemsLotVM>();
                        if (PoItem != null)
                        {
                            decimal tempReturnGral = item.QuantityReturn.Value;

                            foreach (var lot in PoItem.SA_POSItemsLot.ToList())
                            {
                                decimal TempReturnItem = 0;
                                if (tempReturnGral <= 0)
                                    break;

                                if (lot.Quantity <= tempReturnGral)
                                {
                                    TempReturnItem = lot.Quantity;
                                    tempReturnGral -= lot.Quantity;
                                }
                                else
                                {
                                    TempReturnItem = tempReturnGral;
                                    tempReturnGral = 0;

                                }
                                //int _WHS_LotItemId = PosItemLot.WHS_LotItemId;
                                var Lots = lot.Warehouse_LotItem;

                                ReturnItemsLot.Add(new POSItemsLotVM()
                                {
                                    WHS_LotItemId = lot.WHS_LotItemId_FK,
                                    Quantity = TempReturnItem,
                                    SpecificCost = Lots.Warehouse_Lot.UnitCost
                                });


                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + TempReturnItem, CurrentUserId);
                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + TempReturnItem, CurrentUserId);

                                _Warehouse_LotItemRepository.Edit(Lots);

                                #region Historico

                                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                int TypeMovementId = 20;//POS
                                historical.AddWarehouseHistorical(Lots, TypeMovementId, DataPos.Id, (Lots.CurrentQuantity - TempReturnItem), TempReturnItem, true, CurrentUserId, DataPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - TempReturnItem, AverageCost, AverageCost, DataPos.Folio);
                                _Warehouse_HistoricalRepository.Add(historical);

                                #endregion
                            }


                        }
                        NewReturnItem.Lst_SA_POSItemsLot = ReturnItemsLot;
                        returnItems.Add(NewReturnItem);
                    }
                    returnVM.PosItems = returnItems;


                    //DataPos.ReturnStatus = vm.PosItems.All(a => a.QuantityReturn > 0) ? POSReturn.ReturnComplete : POSReturn.PartialRetun;
                    //DataPos.Status = POSStatus.CapturandoDatosAuditoria;
                    DataPos.TotalReturned = DataPos.SA_POSItems.Sum(a => a.TotalReturn);
                    DataPos.Modified_Date = DateTime.Now;
                    DataPos.Modified_User = CurrentUserId;

                    returnVM.Comments = vm.Comments;
                    returnVM.ReasonCancelationId = vm.ReasonCancelationId;

                    returnVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>
                    {
                        new POSPaymentsMethodVM()
                        {
                            Cat_RetailPaymentMethodId = PaymentMethodData.Id,
                            Cat_CurrencyId=PaymentMethodData.Cat_CurrencyId_FK,
                            Amount=(returnVM.PosItems.Sum(a=>a.Total)),
                            AmountMXN=(returnVM.PosItems.Sum(a=>a.Total)),
                            Pay=true,

                        }
                    };

                    //DataPos.CommentsReturned = vm.CommentsReturned;
                    //DataPos.ReasonCancelationId_FK = vm.ReasonCancelationId;

                    SA_POS NewPosReturn = new SA_POS();
                    var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                    NewPosReturn.NewPOs(returnVM, CurrentUserId, true, CurrentCompanyId, "", POSType, false);
                    NewPosReturn.SwapOriginPOSId_FK = DataPos.Id;
                    NewPosReturn.Status = POSStatus.CapturandoDatosAuditoria;

                    if (DataPos.Invoiced)
                    {
                        NewPosReturn.RequireInvoice = true;
                        NewPosReturn.Invoiced = false;

                    }

                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId && a.Cat_CompanyId_FK == CurrentCompanyId);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);


                    _SA_POSRepository.Add(NewPosReturn);
                    _SA_POSRepository.Edit(DataPos);
                    _unitOfWork.Commit();


                    var rel = DataPos.CreSA_POS_Credito.Where(a => a.SA_POSId == DataPos.Id).FirstOrDefault();
                    if (rel != null)
                    {
                        var credito = rel.Credito;
                        if (credito != null)
                        {
                            if (Helpers.Credit.CreditPOSHelper.DevolverCredito(credito.Id, NewPosReturn.Id))
                            {
                                CT_RegisterReturnTransaction(credito.Id, DataPos.Id);
                            }
                        }
                    }


                    var PosChangeStatus = _SA_POSRepository.GetSingle(a => a.Id == vm.Id);

                    PosChangeStatus.ReturnStatus = PosChangeStatus.SA_POSItems.All(a => a.Quantity == a.QuantityReturn) ? POSReturn.ReturnComplete : POSReturn.PartialRetun;
                    _SA_POSRepository.Edit(PosChangeStatus);

                    NewReturnPosId = NewPosReturn.Id;
                    _unitOfWork.Commit();
                    scope.Complete();
                }



                return RedirectToAction("AddAuditData", new { Id = NewReturnPosId });
            }
            catch (Exception e)
            {

                if (User.IsInRole("Admin"))
                    ModelState.AddModelError("", string.Format("{0} {1}", Resource.AnUnexpectedError, e.Message, e.StackTrace));
                else
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Action = "Return";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Devolucion, true);
            return View("Create", vm);
        }

        public ActionResult LayawayAddProspectData(int Id)
        {


            POSVM vm = new POSVM();


            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status == POSStatus.CapturandoProspecto
                                                            );


            if (POS_Data == null)
                return RedirectToAction("Index");

            vm = new POSVM(POS_Data);

            ViewBag.Action = "LayawayAddProspectData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Layaway, Resource.Prospect);

            GetViewBags();

            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult LayawayAddProspectData(POSVM vm)
        {

            if (!ModelState.IsValid)
                goto _return;


            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status == POSStatus.CapturandoProspecto
                                                            );

            if (POS_Data == null)
                return RedirectToAction("Index");
            try
            {

                var customer = _CustomerRepository.GetSingle(a => a.Email == vm.ProspectEmail && a.PhoneNumber == a.PhoneNumber && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (customer != null)
                    vm.Cat_CustomerId = customer.Id;

                if (vm.Cat_ProspectId != null)
                    POS_Data.Cat_ProspectId_FK = vm.Cat_ProspectId;
                else
                {
                    POS_Data.Cat_ProspectId_FK = NewProspect(vm, vm.ProspectName, vm.ProspectPhone, vm.ProspectEmail, "", "", "", "", "", "", null, null, null, null, null, null);
                }

                POS_Data.Modified_Date = DateTime.Now;
                POS_Data.Modified_User = CurrentUserId;
                POS_Data.Status = POSStatus.Apartado;

                _SA_POSRepository.Edit(POS_Data);
                _unitOfWork.Commit();
                //return RedirectToAction("TicketPDF",new { Id=_sqids.Encode(POS_Data.Id)});
                return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(POS_Data.Id) });
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Action = "LayawayAddProspectData";
            ViewBag.Title = string.Format("{0} {1}", Resource.Layaway, Resource.Prospect);
            GetViewBags();
            return View("Create", vm);
        }

        public ActionResult NewPaymentLayaway(int Id)
        {



            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status == POSStatus.Apartado
                                                            );

            if (POS_Data == null)
                return RedirectToAction("Index");

            ViewBag.AbonoAparatado = true;

            var AbonoId = _RetailTypeSaleRepository.GetSingle(a => a.Code == "ABONO" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)?.Id;

            if (AbonoId == null)
            {
                var RTypeSale = new RetailTypeSaleVM
                {
                    Code = "ABONO",
                    Name = "ABONO APARTADO",
                    Description = "Agregado  automativo por el erp, se usa para los abonos de apartado",
                    Active = true,
                    SpecificCustomer = true,
                    Cat_CustomerId = 1,//deberia ser PUblico Gral, caso contrario se debera cambiar
                    ItsAPayment = true,
                    ItsACancel = false,
                    ItsALayaway = false,
                    ShowPOS = false
                };

                RetailTypeSale retailTypeSale = new RetailTypeSale();
                retailTypeSale.UpdateRetailTypeSale(RTypeSale, CurrentUserId, CurrentCompanyId, true);
                _RetailTypeSaleRepository.Add(retailTypeSale);
                _unitOfWork.Commit();
                AbonoId = retailTypeSale.Id;

            }


            if (POS_Data == null || AbonoId == null)
                RedirectToAction("Index");



            vm = new POSVM(POS_Data)
            {
                PosItems = new List<POSItemsVM>(),
                RetailTypeSaleId = AbonoId,

                RetailTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == AbonoId).Name,
                SA_POS_OriginId = Id,
                Id = null
            };
            vm.Comments = "";
            //decimal TotalAbonos = vm.POS_Children?.Sum(a => a.Total) ?? 0;
            //vm.AmountPendingPayment = (vm.Total - TotalAbonos) ?? 0;






            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Payment1, Resource.Layaway, vm.FolioPrefix);

            GetViewBags();

            return View("Create", vm);
        }

        public ActionResult RecargasTiempoAire(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Write";

            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                            a.Status == POSStatus.RecargaProceso &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId);
            if (POS_Data == null)
                return RedirectToAction("Index");

            vm = new POSVM(POS_Data, false, false);
            vm.Id_C = _sqids.Encode(vm.Id.Value);
            ViewBag.Action = "RecargasTiempoAire";
            ViewBag.Title = "Recargas tiempo aire";

            GetViewBags();
            return View("Create", vm);
        }


        public ActionResult Detail(int Id)
        {

            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Detail";

            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (POS_Data == null)
                return RedirectToAction("Index");

            vm = new POSVM(POS_Data, false, false);

            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1}", Resource.Detail, Resource.Sale);

            GetViewBags();

            return View("Create", vm);
        }

        public ActionResult DetailSoriana(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Detail";

            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (POS_Data == null)
                return RedirectToAction("Index");

            vm = new POSVM(POS_Data, false, false);

            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1}", Resource.Detail, Resource.Sale);

            GetViewBags();

            if (POS_Data.CreSA_POS_Credito != null)
            {
                var rel = POS_Data.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == Id);
                if (rel != null)
                {
                    vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(rel.Credito.Id));
                    if (vm.POS_CreditoTotalVM != null)
                    {
                        if (vm.POS_CreditoTotalVM.SalesWithin_Soriana)
                        {
                            vm.SalesWithin_Soriana = true;
                            ViewBag.CreditStep = 4;
                        }
                    }
                }
            }


            return View("Create", vm);
        }


        public ActionResult TicketPDF(string Id)
        {

            try
            {
                if (string.IsNullOrEmpty(Id))
                    return RedirectToAction("Index");

                int _Id = _sqids.Decode(Id).Single();

                TicketVM vm = new TicketVM();

                var Ticket = _SA_POSRepository.GetSingle(x => x.Id == _Id && x.Cat_CompanyId_FK == CurrentCompanyId);
                if (Ticket == null)
                    return RedirectToAction("Index");

                if (Ticket.Status == POSStatus.EsperandoPago && Ticket.SA_POSPaymentsMethod.Any(a => a.ItsClubPago))
                    return RedirectToAction("GetTicketPayFormatClubPago", new { PoId = Id });



                if (Ticket.RequireInvoice && !Ticket.Invoiced)
                {
                    if (Ticket.RetailTypeSale.ItsAReturn || Ticket.RetailTypeSale.ItsACancel)
                        NewCreditNote(_Id);
                    else
                        NewInvoice(Ticket.Id);///Nueva factura 



                }

                vm = new TicketVM(Ticket);

                try
                {
                    if (vm.FinancialCompany == FinancialCompanies.CreditoTotal)
                    {
                        if (vm.POSSwapVM == null)
                        {
                            var CreditoId = Ticket.CreSA_POS_Credito.Where(a => a.SA_POSId == Ticket.Id).FirstOrDefault().CreditoId;

                            vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(CreditoId));
                            if (vm.POS_CreditoTotalVM != null)
                            {
                                if (vm.POS_CreditoTotalVM.CreditoId != null)
                                {
                                    vm.CLABE_STP = Helpers.Credit.CreditPOSHelper.CLABE_STP(CreditoId);
                                    var oxxo = _OXXOPayService.GetReferenceOXXO(CreditoId, CurrentUserId);
                                    if (oxxo.Success)
                                    {
                                        vm.Ref_Oxxo = oxxo.Value.Referencia;
                                    }
                                    vm.CreditoTotalId = Convert.ToInt32(vm.POS_CreditoTotalVM.CreditoId);
                                    vm.POS_CreditoTotalVM.Folio = vm.POS_CreditoTotalVM.CreditoId.ToString();
                                    var DescripcionEquipoCredito = Helpers.Credit.CreditPOSHelper.DescripcionEquipoCredito(vm.CreditoTotalId);
                                    if (DescripcionEquipoCredito != null)
                                    {
                                        vm.POS_CreditoTotalVM.EquipoAdquirido_Descripcion = DescripcionEquipoCredito;
                                    }
                                    if (vm.Swap)
                                    {
                                        DescripcionEquipoCredito = Helpers.Credit.CreditPOSHelper.DescripcionEquipoCredito(vm.CreditoTotalId, true);
                                        if (DescripcionEquipoCredito != null)
                                        {
                                            vm.POS_CreditoTotalVM.EquipoSwap_Descripcion = DescripcionEquipoCredito;
                                        }
                                    }
                                }
                            }

                        }

                        if (vm.POSSwapVM != null)
                        {
                            vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(Convert.ToInt32(vm.POSSwapVM.TAG)));
                            if (vm.POS_CreditoTotalVM != null)
                            {
                                if (vm.POS_CreditoTotalVM.CreditoId != null)
                                {
                                    vm.CreditoTotalId = Convert.ToInt32(vm.POS_CreditoTotalVM.CreditoId);
                                    vm.POS_CreditoTotalVM.Folio = vm.POS_CreditoTotalVM.CreditoId.ToString();
                                    var DescripcionEquipoCredito = Helpers.Credit.CreditPOSHelper.DescripcionEquipoCredito(vm.CreditoTotalId);
                                    if (DescripcionEquipoCredito != null)
                                    {
                                        vm.POS_CreditoTotalVM.EquipoAdquirido_Descripcion = DescripcionEquipoCredito;
                                    }
                                    if (vm.Swap)
                                    {
                                        DescripcionEquipoCredito = Helpers.Credit.CreditPOSHelper.DescripcionEquipoCredito(vm.CreditoTotalId, true);
                                        if (DescripcionEquipoCredito != null)
                                        {
                                            vm.POS_CreditoTotalVM.EquipoSwap_Descripcion = DescripcionEquipoCredito;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { Helpers.Credit.CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); }


                string pathString = "";

                if (vm.Coupon != null)
                {
                    vm.Coupon.CodeEncode = _sqidsEncoderUpperCase.Encode(vm.Coupon.Code);

                    pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "Coupon");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);
                    string TempFIle = Path.Combine(pathString, "cuponxxx.png");

                    Image img = ITNSPDF.BarCode.BarCodeQRToBitmap(vm.Coupon.CodeEncode.ToString());
                    img.Save(TempFIle);
                    ViewBag.Coupon = TempFIle;
                }

                ViewBag.Thanks = Resource.Thanks.ToUpper();
                PDFResult Builder = null;
                if (Ticket.Company.RFC == "RIGR880531N59")//CKT 
                {
                    Builder = new PDFResult(this, "TicketPDF", vm, true, 400, 200, 0, 0, 3, 3);
                }
                else
                {
                    Builder = new PDFResult(this, "TicketPDF", vm, true, 200, 120, 0, 0, 3, 3);
                }
                
                FileContentResult pdf = Builder.GetTicket();

                if (!string.IsNullOrEmpty(pathString))
                {
                    try
                    {
                        System.IO.File.Delete(pathString);
                    }
                    catch
                    {


                    }
                }

                return pdf;//Builder.GetPdfLabels();
            }
            catch (Exception e)
            {
                return RedirectToAction("Index");

            }

        }

        public ActionResult GetTicketPayFormatClubPago(string PoId)
        {

            try
            {
                int _Id = _sqids.Decode(PoId).Single();

                TicketVM vm = new TicketVM();

                var Ticket = _SA_POSRepository.GetSingle(x => x.Id == _Id && x.Cat_CompanyId_FK == CurrentCompanyId);
                if (Ticket == null)
                    return RedirectToAction("Index");
                vm = new TicketVM(Ticket);




                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "codigos");
                if (!Directory.Exists(pathString))
                    Directory.CreateDirectory(pathString);
                string TempFIle = Path.Combine(pathString, "codigo_barras.png");

                Image img = ITNSPDF.BarCode.BarCode128(vm.Lst_PaymentMethods.Where(a => a.ItsClubPago).FirstOrDefault().ExtraInfoVM.Referencia, 50);
                img.Save(TempFIle);
                ViewBag.cbarras = TempFIle;




                var Builder = new PDFResult(this, "TicketFormatoPagoPDF", vm, true, 200, 120, 0, 0, 1, 1);
                var _Ticket = Builder.GetTicket();
                if (!string.IsNullOrEmpty(pathString))
                {
                    try
                    {
                        System.IO.File.Delete(pathString);
                    }
                    catch
                    {


                    }
                }

                return _Ticket;


            }
            catch
            {

                return RedirectToAction("Index");
            }


        }
        public ActionResult DownloadFiles(int Id, bool FromPay)
        {
            try
            {
                string pathString = "", FileName = "";
                ///int _Id = _sqids.Decode(Id).Single();
                if (FromPay)
                {
                    var POSPaymentDataFile = _SA_POSPaymentsMethodRepository.GetSingle(a => a.Id == Id && a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId);
                    if (POSPaymentDataFile == null)
                        return Content(Resource.NoDataFound);

                    FileName = POSPaymentDataFile.Voucher;
                    pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", POSPaymentDataFile.SA_POS.Cat_BranchOfficeId_FK.ToString(), POSPaymentDataFile.SA_POS.Folio, "Vouchers", FileName);
                }
                else
                {
                    var POSPaymentDataFile = _SA_POSAuditFilesRepository.GetSingle(a => a.Id == Id && a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId);
                    if (POSPaymentDataFile == null)
                        return Content(Resource.NoDataFound);

                    FileName = POSPaymentDataFile.FileName;

                    pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", POSPaymentDataFile.SA_POS.Cat_BranchOfficeId_FK.ToString(), POSPaymentDataFile.SA_POS.Folio, "Audit", FileName);
                }



                if (!System.IO.File.Exists(pathString))
                    return Content(Resource.NoDataFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileName);
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult CT_Cancel(int Id)
        {

            //  Cancelación venta Crédito Total

            if (!User.IsInRole("Admin") && !User.IsInRole("CRE_Admin") && !User.IsInRole("CRE_POSVenta"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });



            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status != POSStatus.Cancelado
                                                            &&
                                                            a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal
                                                            );

            if (POS_Data == null)
                return RedirectToAction("Index");

            if (POS_Data.RetailTypeSale.ItsALayaway && !User.IsInRole("CRE_Admin") && !User.IsInRole("Admin") && !User.IsInRole("CRE_POSVenta"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            //  Relación crédito / POS
            var rel = POS_Data.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == POS_Data.Id);
            if (rel == null)
                return RedirectToAction("Index");

            var SolicitudCancelacion = rel.Credito.CancelacionesCredito.FirstOrDefault(a => a.CreditoId_FK == rel.CreditoId);
            if (SolicitudCancelacion == null)
                return RedirectToAction("Index");

            var FolioAutorizacion = SolicitudCancelacion.FoliosAutorizacion.FirstOrDefault(a => a.CancelacionCredito.Id == SolicitudCancelacion.Id);
            if (FolioAutorizacion == null)
                return RedirectToAction("Index");

            if (FolioAutorizacion.EstatusAprobacion != EstatusFolioAutorizacion.Aprobado && rel.Credito.Estatus != EstatusCredito.TerminadoCancelado)
                return RedirectToAction("Index");

            var MaximumDayToCancel = POS_Data.Created_Date.AddDays((double)rel.Credito.Producto.DiasCancelacion);

            if (DateTime.Now.Date > MaximumDayToCancel.Date)
                return RedirectToAction("Index");


            vm = new POSVM(POS_Data)
            {
                Comments = ""
            };

            ViewBag.Action = "CT_Cancel";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);
            return View("Create", vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CT_Cancel(POSVM vm)
        {

            //  Cancelación venta Crédito Total

            if (!User.IsInRole("Admin") && !User.IsInRole("CRE_Admin") && !User.IsInRole("CRE_POSVenta"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });

            if (!ModelState.IsValid)
                goto _return;

            try
            {

                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != POSStatus.Cancelado
                                                               && a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.CreditoTotal
                                                               );

                if (POS_Data == null)
                    return RedirectToAction("Index");

                if (POS_Data.RetailTypeSale.ItsALayaway && !User.IsInRole("CRE_Admin") && !User.IsInRole("Admin") && !User.IsInRole("CRE_POSVenta"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


                vm.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();

                POS_Data.SA_POSPaymentsMethod.ToList()
                                             .ForEach(pay => vm.Lst_PaymentMethods.Add(new POSPaymentsMethodVM(pay)));

                var TypeSale_Cancel = _RetailTypeSaleRepository.GetSingle(a => a.ItsACancel);

                if (TypeSale_Cancel == null)
                {
                    ModelState.AddModelError("", "Favor de agregar el tipo de venta CANCELACION con Codigo CAN");
                    goto _return;
                }

                var MetodoPago = _RetailPaymentMethodRepository.GetSingle(a => a.Code == "EFVO");

                if (MetodoPago == null)
                {
                    ModelState.AddModelError("", "Favor de agregar el metodo de pago Efectivo con codigo EFVO ");
                    goto _return;
                }

                int? NewCancelPosId = null;
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {

                    SA_POS NewCancelPos = new SA_POS();

                    var CancelVM = vm;

                    CancelVM.TypeSaleItsALayaway = false;
                    CancelVM.RequireInvoice = false;

                    CancelVM.RetailTypeSaleId = TypeSale_Cancel.Id;
                    CancelVM.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                    CancelVM.RequireInvoice = false;


                    if (vm.PosItems.All(a => a.Cancel))
                    {
                        CancelVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
                        POS_Data.SA_POSPaymentsMethod.ToList().ForEach(pay =>
                        {
                            var Payment = new POSPaymentsMethodVM(pay);
                            if (POS_Data.RetailTypeSale.ItsALayaway)
                            {
                                Payment.Amount = 0;
                                Payment.AmountMXN = 0;
                            }
                            else
                            {
                                Payment.Amount *= -1;
                                Payment.AmountMXN *= -1;
                            }
                            //Payment.Amount *= -1;
                            //Payment.AmountMXN *= -1;
                            CancelVM.Lst_PaymentMethods.Add(Payment);
                        });



                    }
                    else
                    {

                        var Payment = new POSPaymentsMethodVM(POS_Data.SA_POSPaymentsMethod.First())
                        {
                            Amount = (CancelVM.PosItems.Where(a => a.Cancel).Sum(a => a.Subtotal) * -1),

                        };
                        Payment.AmountMXN = Payment.Amount * Payment.ExchangeRate;

                        CancelVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>() { Payment };


                    }

                    CancelVM.PosItems = vm.PosItems.Where(a => a.Cancel).ToList();

                    foreach (var item in CancelVM.PosItems)
                    {
                        if (POS_Data.RetailTypeSale.ItsALayaway)
                        {
                            item.Subtotal = 0;
                            item.Quantity *= -1;
                            item.Price = 0;
                            item.Total = 0;

                        }
                        else
                        {
                            item.Subtotal *= -1;
                            item.Quantity *= -1;
                        }


                    }


                    CancelVM.FinancialCompany = null;
                    var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                    NewCancelPos.NewPOs(CancelVM, CurrentUserId, true, CurrentCompanyId, "", POSType, true);
                    NewCancelPos.SwapOriginPOSId_FK = vm.Id;
                    NewCancelPos.Status = POSStatus.VentaTerminada;


                    if (POS_Data.Invoiced)
                    {
                        NewCancelPos.RequireInvoice = true;
                        NewCancelPos.Invoiced = false;
                    }

                    _SA_POSRepository.Add(NewCancelPos);
                    _unitOfWork.Commit();
                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);
                    _unitOfWork.Commit();




                    foreach (var item in vm.PosItems.Where(a => a.Cancel).ToList())
                    {
                        var ItemData = POS_Data.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                        if (ItemData != null)
                        {

                            ItemData.Cancelled = true;
                            _SA_POSItemsRepository.Edit(ItemData);

                            if (ItemData.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))//Sys_TypeProductId_FK=4 =>Servicio
                            {
                                decimal AverageCost = item.Price ?? 0;
                                var WHI = _WarehouseItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseItemId);
                                Warehouse_Historical historical = new Warehouse_Historical();
                                int TypeMovementId = 20;//POS
                                historical.AddWarehouseHistorical(WHI, TypeMovementId, NewCancelPos.Id, 0, 1, false, CurrentUserId, NewCancelPos.Id, 1, AverageCost, AverageCost, NewCancelPos.Folio);
                                _Warehouse_HistoricalRepository.Add(historical);
                            }
                            else
                            {




                                ItemData.SA_POSItemsLot.ToList()
                                                   .ForEach(lot =>
                                                   {
                                                       var Lots = lot.Warehouse_LotItem;
                                                       int _WHS_LotItemId = lot.WHS_LotItemId_FK;
                                                       decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                                       Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                                       Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);
                                                       _Warehouse_LotItemRepository.Edit(Lots);

                                                       if (POS_Data.RetailTypeSale.ItsALayaway)///Reservados
                                                       {
                                                           var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                                                           if (reserva != null)
                                                           {
                                                               reserva.UpdateWarehouseReserved(_WHS_LotItemId, lot.Quantity, reserva.Quantity, 20, NewCancelPos.Id, CurrentUserId, false, false, NewCancelPos.Folio);
                                                               _Warehouse_ReservedRepository.Edit(reserva);
                                                           }
                                                       }

                                                       #region Historico

                                                       //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                       Warehouse_Historical historical = new Warehouse_Historical();
                                                       int TypeMovementId = 20;//POS
                                                       historical.AddWarehouseHistorical(Lots, TypeMovementId, NewCancelPos.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, NewCancelPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, NewCancelPos.Folio);
                                                       _Warehouse_HistoricalRepository.Add(historical);

                                                       #endregion



                                                   });
                            }

                        }
                    }

                    //if (vm.CancelStatus == POSStatus.CanceladoParcial && vm.PosItems.All(a => a.Cancel))
                    //(vm.PosItems.All(a => a.Cancel) ? POSStatus.Cancelado : POSStatus.CanceladoParcial);

                    POS_Data.Modified_Date = DateTime.Now;
                    POS_Data.Modified_User = CurrentUserId;
                    POS_Data.Status = POS_Data.SA_POSItems.All(a => a.Cancelled) ? POSStatus.Cancelado : POSStatus.CanceladoParcial;
                    _SA_POSRepository.Edit(POS_Data);
                    _unitOfWork.Commit();
                    NewCancelPosId = NewCancelPos.Id;
                    scope.Complete();
                }


                if (NewCancelPosId != null)
                    return RedirectToAction("Index", new { GenerateTicketId = _sqids.Encode(NewCancelPosId.Value) });



            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }




        _return:
            ViewBag.Action = "CT_Cancel";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);
            return View("Create", vm);
        }

        [Authorize(Roles = "CRE_POSVenta, POS_Dev")]
        public ActionResult CT_Return(string Id)
        {

            //if (!User.IsInRole("Admin") && !User.IsInRole("CRE_Admin"))
            //    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }

            int SA_POS_Id = _sqids.Decode(Id)[0];

            if (!Helpers.Credit.CreditPOSHelper.PuedeDevolverse(SA_POS_Id))
            {
                return RedirectToAction("Index");
            }

            var DevData = _RetailTypeSaleRepository.GetSingle(a => a.ItsAReturn && a.Active && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (DevData == null || DevData == null)
                return RedirectToAction("Index");


            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == SA_POS_Id &&
                                                            a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Status != POSStatus.Cancelado &&
                                                            a.Status != POSStatus.CanceladoParcial &&
                                                            a.ReturnStatus != POSReturn.ReturnComplete &&
                                                            a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal
                                                            );

            if (POS_Data == null)
                return RedirectToAction("Index");


            var rel = POS_Data.CreSA_POS_Credito.Where(a => a.SA_POSId == SA_POS_Id).FirstOrDefault();
            if (rel == null)
                return RedirectToAction("Index");


            var MaximumDayToReturn = POS_Data.Created_Date.AddDays(Convert.ToDouble(rel.Credito.Producto.DiasCancelacion));// POS_Data.Created_Date.AddDays(POS_Data.Company.CompanyConfigPOS.MaximumDaysReturn);

            if (DateTime.Now.Date > MaximumDayToReturn.Date)
                return RedirectToAction("Index");


            vm = new POSVM(POS_Data)
            {
                RequireInvoice = false,
                RequireInsurance = false,
                RetailTypeSaleId = DevData.Id,
                RetailTypeSale = DevData.Name,

            };

            vm.POSCreditPayJoyVM.PhoneNumber = rel.Credito.Cliente.Telefono;
            vm.POSCreditPayJoyVM.Email = rel.Credito.Cliente.Email;
            vm.POSCreditPayJoyVM.ProspectName = rel.Credito.Cliente.NombreCompleto;

            foreach (var item in vm.PosItems)
            {
                item.Quantity -= (item.QuantityReturn ?? 0);
            }


            ViewBag.Action = "CT_Return";
            ViewBag.Title = string.Format("{0}", Resource.Return1);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Devolucion, true);
            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CT_Return(POSVM vm)
        {
            try
            {

                if (!User.IsInRole("Admin") && !User.IsInRole("CRE_Admin"))
                    return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });


                if (!ModelState.IsValid)
                    goto _return;

                var DataPos = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != POSStatus.CanceladoParcial &&
                                                               a.Status != POSStatus.Cancelado &&
                                                               a.ReturnStatus != POSReturn.ReturnComplete &&
                                                               a.ReasonCancelationId_FK == null &&
                                                               a.RetailTypeSale.FinancialCompanyData == FinancialCompanies.CreditoTotal &&
                                                               a.RetailTypeSale.ItsAPayment == false
                                                               );
                if (DataPos == null)
                    return RedirectToAction("Index");

                if (DataPos.SA_POSPaymentsMethod.All(a => a.RetailPaymentMethod.PaymentIsElectronic))
                {
                    if (!vm.PosItems.All(a => a.QuantityReturn == a.Quantity))
                        ModelState.AddModelError("PosItems", "Favor de hacer la devolución completa, no se permiten hacer devoluciones parciales cuando hay mas de un metodo de pago o el metodo de pago es diferente a efectivo");
                }


                if (!ModelState.IsValid)
                    goto _return;

                var DevData = _RetailTypeSaleRepository.GetSingle(a => a.ItsAReturn);
                var PaymentMethodData = _RetailPaymentMethodRepository.GetSingle(a => a.Code == "DEVOLUCION" && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DevData == null || PaymentMethodData == null)
                    return RedirectToAction("Index");


                int? NewReturnPosId = null;
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {

                    var returnVM = vm;
                    returnVM.TypeSaleItsALayaway = false;
                    returnVM.RequireInvoice = false;

                    returnVM.RetailTypeSaleId = DevData.Id;
                    returnVM.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                    returnVM.RequireInvoice = false;

                    List<POSItemsVM> returnItems = new List<POSItemsVM>();


                    ///////////////
                    ///
                    foreach (var item in vm.PosItems.Where(a => a.QuantityReturn > 0).ToList())
                    {
                        var PoItem = DataPos.SA_POSItems.Where(a => a.Id == item.Id).FirstOrDefault();

                        if (PoItem == null)
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                            goto _return;

                        }

                        var NewReturnItem = new POSItemsVM()
                        {
                            ItemId = PoItem.Cat_ItemId_FK,
                            Quantity = item.QuantityReturn,
                            Price = PoItem.UnitPrice,//(*-1),
                            Subtotal = (item.QuantityReturn * PoItem.UnitPrice),
                            Gift = PoItem.ItIsAGift,

                        };

                        NewReturnItem.Total = NewReturnItem.Subtotal;

                        PoItem.QuantityReturn = ((PoItem.QuantityReturn ?? 0) + item.QuantityReturn);
                        PoItem.TotalReturn = (PoItem.TotalReturn ?? 0) + (item.QuantityReturn * PoItem.UnitPrice);
                        PoItem.Modified_Date = DateTime.Now;
                        PoItem.Modified_User = CurrentUserId;
                        _SA_POSItemsRepository.Edit(PoItem);



                        List<POSItemsLotVM> ReturnItemsLot = new List<POSItemsLotVM>();
                        if (PoItem != null)
                        {
                            decimal tempReturnGral = item.QuantityReturn.Value;

                            foreach (var lot in PoItem.SA_POSItemsLot.ToList())
                            {
                                decimal TempReturnItem = 0;
                                if (tempReturnGral <= 0)
                                    break;

                                if (lot.Quantity <= tempReturnGral)
                                {
                                    TempReturnItem = lot.Quantity;
                                    tempReturnGral -= lot.Quantity;
                                }
                                else
                                {
                                    TempReturnItem = tempReturnGral;
                                    tempReturnGral = 0;

                                }
                                var Lots = lot.Warehouse_LotItem;

                                ReturnItemsLot.Add(new POSItemsLotVM()
                                {
                                    WHS_LotItemId = lot.WHS_LotItemId_FK,
                                    Quantity = TempReturnItem,
                                    SpecificCost = Lots.Warehouse_Lot.UnitCost
                                });


                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + TempReturnItem, CurrentUserId);
                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + TempReturnItem, CurrentUserId);

                                _Warehouse_LotItemRepository.Edit(Lots);

                                #region Historico

                                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                int TypeMovementId = 20;//POS
                                historical.AddWarehouseHistorical(Lots, TypeMovementId, DataPos.Id, (Lots.CurrentQuantity - TempReturnItem), TempReturnItem, true, CurrentUserId, DataPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - TempReturnItem, AverageCost, AverageCost, DataPos.Folio);
                                _Warehouse_HistoricalRepository.Add(historical);

                                #endregion
                            }


                        }
                        NewReturnItem.Lst_SA_POSItemsLot = ReturnItemsLot;
                        returnItems.Add(NewReturnItem);
                    }
                    returnVM.PosItems = returnItems;


                    DataPos.TotalReturned = DataPos.SA_POSItems.Sum(a => a.TotalReturn);
                    DataPos.Modified_Date = DateTime.Now;
                    DataPos.Modified_User = CurrentUserId;

                    returnVM.Comments = vm.Comments;
                    returnVM.ReasonCancelationId = vm.ReasonCancelationId;

                    returnVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>
                    {
                        new POSPaymentsMethodVM()
                        {
                            Cat_RetailPaymentMethodId = PaymentMethodData.Id,
                            Cat_CurrencyId=PaymentMethodData.Cat_CurrencyId_FK,
                            Amount=(returnVM.PosItems.Sum(a=>a.Total)),
                            AmountMXN=(returnVM.PosItems.Sum(a=>a.Total)),
                            Pay=true,

                        }
                    };


                    SA_POS NewPosReturn = new SA_POS();
                    var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                    NewPosReturn.NewPOs(returnVM, CurrentUserId, true, CurrentCompanyId, "", POSType, false);
                    NewPosReturn.SwapOriginPOSId_FK = DataPos.Id;
                    NewPosReturn.Status = POSStatus.CapturandoDatosAuditoria;

                    if (DataPos.Invoiced)
                    {
                        NewPosReturn.RequireInvoice = true;
                        NewPosReturn.Invoiced = false;

                    }

                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId && a.Cat_CompanyId_FK == CurrentCompanyId);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);



                    _SA_POSRepository.Add(NewPosReturn);
                    _SA_POSRepository.Edit(DataPos);
                    _unitOfWork.Commit();



                    var PosChangeStatus = _SA_POSRepository.GetSingle(a => a.Id == vm.Id);

                    PosChangeStatus.ReturnStatus = PosChangeStatus.SA_POSItems.All(a => a.Quantity == a.QuantityReturn) ? POSReturn.ReturnComplete : POSReturn.PartialRetun;
                    _SA_POSRepository.Edit(PosChangeStatus);

                    NewReturnPosId = NewPosReturn.Id;
                    _unitOfWork.Commit();
                    scope.Complete();
                }



                return RedirectToAction("AddAuditData", new { Id = NewReturnPosId });
            }
            catch (Exception e)
            {


                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Action = "CT_Return";
            ViewBag.Title = string.Format("{0} {1}", Resource.Cancel, Resource.Sale);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Devolucion, true);
            return View("Create", vm);
        }

        [HttpPost]
        public JsonResult CKT_Vendedor(int BranchId)
        {
            try
            {
                var vendedorId = _RolesRepository
                    .FindBy(x => x.Name == "CKT_Vendedor")
                    .Select(r => r.Id)
                    .FirstOrDefault();

                var supervisorId = _RolesRepository
                    .FindBy(x => x.Name == "POS_Supervisor")
                    .Select(r => r.Id)
                    .FirstOrDefault();

               
                var plazaId = _WarehouseRepository
                    .GetSingle(b => b.Id == BranchId).Cat_PlazaId_FK;

            
                var lista = _userRepository
                    .FindBy(x =>
                        !x.Locked &&
                        (
                            (x.WHS_WarehouseId_FK == BranchId && x.UserRole.Any(a => a.Admin_RoleId_FK == vendedorId)) ||
                            (x.Cat_PlazaId_FK == plazaId && x.UserRole.Any(a => a.Admin_RoleId_FK == supervisorId))
                        )
                    )
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name + " " + x.LastName
                    })
                    .ToList();

                return Json(lista);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }



        [HttpPost]
        public JsonResult CKT_Prospectador(int BranchId)
        {
            try
            {
                var rol = _RolesRepository.GetSingle(x => x.Name == "CKT_Prospectador");

                if (rol == null)
                    return Json(new List<SelectListItem>());

                var IdRol = rol.Id;

                var lista = _userRepository
                    .FindBy(x => x.WHS_WarehouseId_FK == BranchId && !x.Locked && x.UserRole.Any(a => a.Admin_RoleId_FK == IdRol))
                    .ToList()
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.FullName
                    })
                    .ToList();

                return Json(lista);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }


        [AllowAnonymous]
        public ActionResult GetTicket(string Id)
        {

            try
            {
                if (string.IsNullOrEmpty(Id))
                    return RedirectToAction("Index");

                int _Id = _sqids.Decode(Id).Single();

                TicketVM vm = new TicketVM();

                var Ticket = _SA_POSRepository.GetSingle(x => x.Id == _Id && x.Cat_CompanyId_FK == CurrentCompanyId);
                if (Ticket == null)
                    return RedirectToAction("Index");

                if (Ticket.Status == POSStatus.EsperandoPago && Ticket.SA_POSPaymentsMethod.Any(a => a.ItsClubPago))
                    return RedirectToAction("GetTicketPayFormatClubPago", new { PoId = Id });



                if (Ticket.RequireInvoice && !Ticket.Invoiced)
                {
                    if (Ticket.RetailTypeSale.ItsAReturn || Ticket.RetailTypeSale.ItsACancel)
                        NewCreditNote(_Id);
                    else
                        NewInvoice(Ticket.Id);///Nueva factura 



                }

                vm = new TicketVM(Ticket);

                try
                {
                    if (vm.FinancialCompany == FinancialCompanies.CreditoTotal)
                    {
                        if (vm.POSSwapVM != null)
                        {
                            vm.POS_CreditoTotalVM = CheckCT(_sqids.Encode(Convert.ToInt32(vm.POSSwapVM.TAG)));
                            if (vm.POS_CreditoTotalVM != null)
                            {
                                if (vm.POS_CreditoTotalVM.CreditoId != null)
                                {
                                    vm.CreditoTotalId = Convert.ToInt32(vm.POS_CreditoTotalVM.CreditoId);
                                    vm.POS_CreditoTotalVM.Folio = vm.POS_CreditoTotalVM.CreditoId.ToString();
                                    var DescripcionEquipoCredito = Helpers.Credit.CreditPOSHelper.DescripcionEquipoCredito(vm.CreditoTotalId);
                                    if (DescripcionEquipoCredito != null)
                                    {
                                        vm.POS_CreditoTotalVM.EquipoAdquirido_Descripcion = DescripcionEquipoCredito;
                                    }
                                    if (vm.Swap)
                                    {
                                        DescripcionEquipoCredito = Helpers.Credit.CreditPOSHelper.DescripcionEquipoCredito(vm.CreditoTotalId, true);
                                        if (DescripcionEquipoCredito != null)
                                        {
                                            vm.POS_CreditoTotalVM.EquipoSwap_Descripcion = DescripcionEquipoCredito;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { Helpers.Credit.CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); }


                string pathString = "";

                if (vm.Coupon != null)
                {


                    pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", vm.BranchOfficeId.ToString(), vm.Folio.ToString(), "Coupon");
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);
                    string TempFIle = Path.Combine(pathString, "cuponxxx.png");

                    Image img = ITNSPDF.BarCode.BarCodeQRToBitmap(vm.Coupon.Code.ToString());
                    img.Save(TempFIle);
                    ViewBag.Coupon = TempFIle;
                }

                ViewBag.Thanks = Resource.Thanks.ToUpper();
                PDFResult Builder = null;
                if (Ticket.Company.RFC == "RIGR880531N59")//CKT 
                {
                    Builder = new PDFResult(this, "TicketPDF", vm, true, 400, 200, 0, 0, 3, 3);
                }
                else
                {
                    Builder = new PDFResult(this, "TicketPDF", vm, true, 200, 120, 0, 0, 3, 3);
                }

                FileContentResult pdf = Builder.GetTicket();

                if (!string.IsNullOrEmpty(pathString))
                {
                    try
                    {
                        System.IO.File.Delete(pathString);
                    }
                    catch
                    {


                    }
                }

                return pdf;//Builder.GetPdfLabels();
            }
            catch (Exception e)
            {
                return RedirectToAction("Index");

            }
        }

        #endregion


        #region Ajax

        [OutputCache(Duration = 360, VaryByParam = "RetailTypeSaleId", Location = OutputCacheLocation.Server)]
        public ActionResult GetDataTypeSale(int RetailTypeSaleId)
        {
            try
            {
                var DataTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == RetailTypeSaleId &&
                                                           a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                           a.Active);
                if (DataTypeSale == null)
                    return Json(0);

                int? RetailPaymentMethod = null;

                if (DataTypeSale.FinancialCompanyData != null)
                    RetailPaymentMethod = DataTypeSale.RetailTypeSalePaymentMethods.Where(a => a.RetailPaymentMethod.Code == "CREDITO" && a.RetailPaymentMethod.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.RetailPaymentMethodId_FK).FirstOrDefault();


                List<int> DefaultItems = DataTypeSale.RetailTypeSaleSpecificItems?.Select(a => a.Cat_ItemId_FK).ToList();
                bool ChipsGift = DataTypeSale.RetailTypeSaleGroupOneDown.Count() > 0;



                return Json(new
                {
                    DataTypeSale.SpecificCustomer,
                    Cat_CustomerId = DataTypeSale.Cat_CustomerId_Fk,
                    DataTypeSale.FinancialCompanyData,
                    DefaultItems,
                    DataTypeSale.ItsAPayment,
                    DataTypeSale.ItsALayaway,
                    DataTypeSale.ItsACancel,
                    RequiredFinancialPaymethodId = RetailPaymentMethod,
                    MaximumAmountPerTransaction=DataTypeSale.MaximumAmountPerPayment,
                    DataTypeSale.IsChips,
                    DataTypeSale.IsTag,
                    DataTypeSale.Invoice,
                    DataTypeSale.Insurance,
                    DataTypeSale.Cat_ArticleId_Insurance,
                    DataTypeSale.IsItSellingTelephoneRecharges,
                    ArticleNameInsurance = DataTypeSale.Article?.GetFullName_POS,
                    NameDataTypeSale = DataTypeSale.Name,
                    DataTypeSale.Code,
                    DataTypeSale.Withdrawal,
                    DataTypeSale.TransaccionFee,
                    DataTypeSale.AmountTransaccionFee,
                    chipsGift= ChipsGift,
                    DataTypeSale.ChipGiftOptional,
                   ItemFeeId = DataTypeSale.Cat_ArticleFeeId_FK
                });


            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        //[OutputCache(Duration = 600, VaryByParam = "RetailTypeSaleId", Location = OutputCacheLocation.Server)]
        public ActionResult GetPaymentMethodByTypeSale(int RetailTypeSaleId, int BranchId, int? CustomerId, int? ReturnPosId, bool IsSwap)
        {
            try
            {


                List<POSPaymentsMethodVM> Methods = new List<POSPaymentsMethodVM>();

                _RetailTypeSalePaymentMethods.FindBy(a => a.RetailTypeSaleId_FK == RetailTypeSaleId &&
                                                        a.RetailTypeSale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        a.RetailPaymentMethod.Active == true &&
                                                        a.RetailTypeSale.Active == true
                                                        )
                                             .AsNoTracking()
                                             .ToList()
                                             .ForEach(PayMethod => Methods.Add(new POSPaymentsMethodVM(PayMethod, Methods.Count == 0)));



                ViewBag.TPVs = _IComboBox.GetTPvsByBranchId(CurrentCompanyId, BranchId);
                List<SelectListItem> FoliosReturned = new List<SelectListItem>();
                if (CustomerId != null)
                {
                    decimal Amount = 0;
                    var DatetimeTOfind = DateTime.Now.AddDays(-7);


                    try
                    {



                        _SA_POSRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                      a.Cat_BranchOfficeId_FK == BranchId &&
                                                                      a.RetailTypeSale.ItsAReturn &&
                                                                      a.Status != POSStatus.Cancelado &&
                                                                      a.Created_Date >= DatetimeTOfind &&
                                                                      a.SwapOriginPOSId_FK != null &&
                                                                      !a.Return_SA_POSPaymentsMethod.Any()
                                                                      )

                                                 .ToList()
                                                 .ForEach(folio =>
                                                 {
                                                     FoliosReturned.Add(new SelectListItem()
                                                     {
                                                         Value = folio.Id.ToString(),
                                                         Text = folio.Folio,
                                                         Selected = (folio.Id == ReturnPosId)
                                                     });
                                                     if (folio.Id == ReturnPosId)
                                                     {
                                                         Amount = folio.TotalReturned ?? 0;
                                                     }

                                                 });
                    }
                    catch (Exception e)
                    {


                    }


                    if (ReturnPosId != null)
                    {
                        if (Methods.Where(a => a.Cat_RetailPaymentMethod_Code == "DEVOLUCION").Any())
                        {
                            Methods.Where(a => a.Pay).All(a => a.Pay = false);
                            Methods.Where(a => a.Cat_RetailPaymentMethod_Code == "DEVOLUCION").FirstOrDefault().Amount = Amount;
                            Methods.Where(a => a.Cat_RetailPaymentMethod_Code == "DEVOLUCION").FirstOrDefault().Pay = true;
                        }


                    }

                }
                ViewBag.PosReturned = FoliosReturned;



                POSVM vm = new POSVM
                {
                    Lst_PaymentMethods = Methods
                };




                return PartialView("pvBodyModalFullPayment", vm);


            }
            catch
            {

                return Json(0);
            }
        }


        [ValidateAntiForgeryToken]
        public ActionResult FindDataItems(int BranchId, bool IsSerial, int LotItemIdOrLotId, decimal? PriceLimit)
        {


            try
            {
                decimal? PriceList = null;
                var Lst_Images = new List<string>();

                if (IsSerial)
                {

                    var DataItemLot = _Warehouse_LotItemRepository.FindBy(a => a.Id == LotItemIdOrLotId &&
                                                                            a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                            a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId &&
                                                                            a.Warehouse_Lot.WarehouseItem.Article.Serialized)
                                                                    .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.PriceList)
                                                                    .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer)
                                                                    .FirstOrDefault();


                    // &&a.NoSerie != null);

                    if (DataItemLot == null)
                    {
                        var DataSerieItem = _WarehouseItemRepository.GetSingle(a => a.Id == LotItemIdOrLotId &&
                                                                     a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                                   );
                        if (DataSerieItem == null)
                            return Json(0);

                        if (DataSerieItem.Quantity == 0)
                            return Json(1);
                    }

                    if (DataItemLot.Finished)
                        return Json(1);

                    if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.PriceList == null)
                        return Json(2);

                    if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.PriceList.Active == false ||
                        DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.PriceList.DateEnd.Date < DateTime.Now.Date)
                        return Json(2);


                    var LastPriceChild2 = Utilities.GetPriceListLastChild(DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.PriceList);

                    if (LastPriceChild2 == null)
                        return Json(0);



                    var PriceListItemExist2 = LastPriceChild2.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItemLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault();
                    if (PriceListItemExist2 == null)
                        return Json(3);
                    //else
                    //{
                    //    if (PriceLimit != null && PriceLimit > 0)
                    //    {
                    //        if (PriceListItemExist2.Price > PriceLimit)
                    //            return Json(4);
                    //    }
                    //}





                    if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer != null)
                    {
                        if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer.Active)
                        {
                            var OfferList = DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItemLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault();
                            if (OfferList != null)
                            {
                                PriceList = OfferList.Price;
                            }
                        }
                    }

                    if (PriceList == null)
                    {
                        PriceList = PriceListItemExist2.Price;
                    }


                    int ItemId = DataItemLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                    var ImagesItem = DataItemLot.Warehouse_Lot.WarehouseItem.Article.ArticleImage.Where(a => a.Active).ToList();
                    string PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", ItemId.ToString());
                    ImagesItem.ForEach(img => Lst_Images.Add(Path.Combine(PathFiles, img.NameFile)));


                    return Json(new
                    {
                        Existence = DataItemLot.CurrentQuantity,
                        UnitPrice = PriceList,//DataItemLot.Warehouse_Lot.WarehouseItem.Article.AverageCost,
                        ItemId,
                        Images = Lst_Images,
                        DownPaymentPercentage = DataItemLot.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                    });


                }
                else
                {
                    var DataItem = _WarehouseItemRepository.GetSingle(a => a.Id == LotItemIdOrLotId &&
                                                                 a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                               );
                    if (DataItem == null)
                        return Json(0);

                    if (DataItem.Warehouse.PriceList == null)
                        return Json(2);

                    if(DataItem.Warehouse.PriceList.Active==false || DataItem.Warehouse.PriceList.DateEnd.Date<DateTime.Now.Date)
                        return Json(2);

                    var LastPriceChild = Utilities.GetPriceListLastChild(DataItem.Warehouse.PriceList);

                    if (LastPriceChild == null)
                        return Json(0);

                    

                    var PriceListItemExist = LastPriceChild.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItem.Cat_ArticleId_FK).FirstOrDefault();
                    if (PriceListItemExist == null)
                        return Json(3);
                    //else
                    //{
                    //    if (PriceLimit != null && PriceLimit > 0)
                    //    {
                    //        if (PriceListItemExist.Price > PriceLimit)
                    //            return Json(4);
                    //    }
                    //}


                    if (DataItem.Warehouse.SpeecialOffer != null)
                    {
                        var LastSpeccialOffer = Utilities.GetPriceListLastChild(DataItem.Warehouse.SpeecialOffer);


                        if (LastSpeccialOffer.Active)
                        {
                            var OfferList = LastSpeccialOffer.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItem.Cat_ArticleId_FK).FirstOrDefault();
                            if (OfferList != null)
                            {
                                PriceList = OfferList.Price;
                            }
                        }
                    }

                    if (PriceList == null)
                    {
                        PriceList = PriceListItemExist.Price;
                    }

                    if (DataItem.Quantity <= 0)
                        return Json(1);
                    int ItemId = DataItem.Cat_ArticleId_FK;
                    var ImagesItem = DataItem.Article.ArticleImage.Where(a => a.Active).ToList();

                    string PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", ItemId.ToString());
                    ImagesItem.ForEach(img => Lst_Images.Add(Path.Combine(PathFiles, img.NameFile)));



                    return Json(new
                    {
                        Existence = DataItem.Quantity,
                        UnitPrice = PriceList,// DataItem.Article.AverageCost,
                        ItemId,
                        Images = Lst_Images,
                        DownPaymentPercentage = DataItem.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                    });
                }


            }
            catch (Exception e)
            {

                return Json(0);
            }




        }

        [OutputCache(Duration = 30, VaryByParam = "BranchId;RetailTypeSaleId", Location = OutputCacheLocation.Server)]
        public ActionResult GetItemsByTypesaleBranch(int BranchId, int? RetailTypeSaleId)
        {

            try
            {
                var GetTypeSale = _RetailTypeSaleRepository.GetSingle(a => (RetailTypeSaleId == null || a.Id == RetailTypeSaleId) && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
                var Lst_Items = new List<object>();

                if (GetTypeSale == null || BranchData == null)
                    return Json(Lst_Items);

                if (BranchData.Cat_PriceListId_FK == null)
                    return Json(1);

                if (BranchData.PriceList.Active == false || BranchData.PriceList.DateEnd.Date<DateTime.Now.Date)
                    return Json(2);




                List<int> TypeProductIds = new List<int>();
                bool? Serial = null, SpecificItems = null;

                if (GetTypeSale.RetailTypeSaleTypeItems != null)
                {
                    foreach (var TypeItem in GetTypeSale.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList())
                    {
                        switch (TypeItem)
                        {
                            case TypeItems.AllProducts:
                                TypeProductIds.Add(2);
                                TypeProductIds.Add(4);
                                break;
                            case TypeItems.ProductLot:
                                TypeProductIds.Add(2);
                                Serial = false;
                                break;
                            case TypeItems.ProductSerial:
                                TypeProductIds.Add(2);
                                Serial = true;
                                break;
                            case TypeItems.Services:
                                TypeProductIds.Add(4);
                                Serial = false;
                                break;
                        }
                    }
                    TypeProductIds = TypeProductIds.Distinct().ToList();
                }


                List<WarehouseItem> WarehouseItems = new List<WarehouseItem>();
                List<int> SpecificItemsId = new List<int>();

                SpecificItems = GetTypeSale.RetailTypeSaleSpecificItems.Any();

                if (SpecificItems == true)
                    SpecificItemsId = GetTypeSale.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();

                if (GetTypeSale.TransaccionFee && GetTypeSale.Cat_ArticleFeeId_FK!=null)
                    SpecificItemsId.Add(GetTypeSale.Cat_ArticleFeeId_FK.Value);


               var DefaultItems= _WarehouseItemRepository.FindBy(a =>a.WHS_WarehouseId_FK==BranchId && SpecificItemsId.Contains(a.Cat_ArticleId_FK))
                                                         .Select(a=>a.Cat_ArticleId_FK)
                                                         .ToList();

                if (DefaultItems.Count != SpecificItemsId.Count)
                {
                    var LstAdd = SpecificItemsId.Except(DefaultItems);

                    var warehouseItem = LstAdd.Select(a => new WarehouseItem() {
                        Active = true,
                        Cat_ArticleId_FK = a,
                        WHS_WarehouseId_FK = BranchId,
                        Quantity = 0,
                        Created_Date=DateTime.Now,
                        Created_User=CurrentUserId
                       
                        
                    });

                    //var warehouseItem =new List<Model.WarehouseItem>();

                    //foreach (var item in LstAdd)
                    //{
                    //    warehouseItem.Add(new WarehouseItem()
                    //    {
                    //        Active = true,
                    //        Cat_ArticleId_FK = item,
                    //        WHS_WarehouseId_FK = BranchId,
                    //        Quantity=0
                    //    });
                    //}

                    _WarehouseItemRepository.AddRange(warehouseItem);
                    _unitOfWork.Commit();
                }


                List<int> Group1 = new List<int>(), Group2 = new List<int>(), Group3 = new List<int>();

                if (GetTypeSale.RetailTypeSaleSubGroupTwo != null && GetTypeSale.RetailTypeSaleSubGroupTwo.Count > 0)
                    Group3 = GetTypeSale.RetailTypeSaleSubGroupTwo.Select(a => a.Cat_ThirdGroupId_FK).ToList();
                else
                {
                    if (GetTypeSale.RetailTypeSaleSubGroup != null && GetTypeSale.RetailTypeSaleSubGroup.Count > 0)
                        Group2 = GetTypeSale.RetailTypeSaleSubGroup.Select(a => a.Cat_SubGroupId_FK).ToList();
                    else
                        Group1 = GetTypeSale.RetailTypeSaleGroupOne?.Select(a => a.Cat_GroupId_FK).ToList();
                }


                if (GetTypeSale.RetailTypeSaleTypeItems.Count() == 1 && GetTypeSale.RetailTypeSaleTypeItems.Any(a => a.RetailTypeItems == TypeItems.ProductSerial))
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.Active &&
                                                                       a.WHS_WarehouseId_FK == BranchId &&
                                                                       a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                       (Serial == null || a.Article.Serialized == Serial) &&
                                                                       (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                        (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                          (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                          (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))

                                                                       ).AsNoTracking().ToList();
                }
                else
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Active && 
                                                                        a.WHS_WarehouseId_FK == BranchId &&
                                                                        a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                        //(Serial == null || a.Article.Serialized == Serial) &&
                                                                        (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                          (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                          (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                          (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))


                                                                        ).AsNoTracking().ToList();
                }






                //servicio


                WarehouseItems.Where(a => !a.Article.Serialized && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 4))
                              .ToList()
                              .ForEach(item => Lst_Items.Add(new
                              {
                                  Name = item.Article.GetFullName_POS,
                                  Existence = 1,
                                  item.Id,
                                  ItemId = item.Cat_ArticleId_FK,
                                  Price = item.Article.AverageCost,
                                  Group = "Servicios",
                                  Series = new List<string>(),
                                  DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                              })
                              );

                //seriales 
                if (Serial == true)
                {
                    WarehouseItems.Where(a => a.Article.Serialized)
                        .ToList()
                        .ForEach(item =>
                        {
                            if (item.Quantity <= 0)
                            {



                                Lst_Items.Add(new
                                {
                                    Name = item.Article.GetFullName_POS,
                                    Existence = 0,
                                    item.Id,
                                    ItemId = item.Cat_ArticleId_FK,
                                    Price = item.Article.AverageCost,
                                    Group = "Series",
                                    Series = new List<string>(),
                                    DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                                });




                            }
                            else
                            {
                                item.Warehouse_Lot.
                            Where(a => a.Warehouse_LotItem.Any(b => b.Quantity > 0 && b.Finished == false))
                            .ToList()
                            .ForEach(serieLot =>
                            {

                                serieLot.Warehouse_LotItem.Where(a => a.Quantity > 0 && !a.Finished)
                                        .ToList()
                                        .ForEach(serie => Lst_Items.Add(new
                                        {
                                            Name = serie.ArticleFullName,
                                            Existence = serie.CurrentQuantity,
                                            serie.Id,
                                            ItemId = item.Cat_ArticleId_FK,
                                            Price = item.Article.AverageCost,
                                            Group = "Series",
                                            Series = serie.NoSerie.Trim(),
                                            DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                                        }));



                            });
                            }

                        });

                }

                //compra venta no seriales 
                WarehouseItems.Where(a => a.Article.Serialized == false && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 4))
                              .ToList()
                              .ForEach(item => Lst_Items.Add(new
                              {
                                  Name = item.Article.GetFullName_POS,
                                  Existence = item.Quantity,
                                  item.Id,
                                  ItemId = item.Cat_ArticleId_FK,
                                  Price = item.Article.AverageCost,
                                  Group = "Productos",
                                  Series = new List<string>(),
                                  DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                              }));

                // Si el tipo de venta es Crédito Total
                // Filtrar solo los artículos asociados en la financiera
                if (RetailTypeSaleId == Helpers.Credit.CreditParams.ParamValueInteger("TipoVenta", "EquipoPropio"))
                {
                    if (Helpers.Credit.CreditParams.ParamValueBoolean("Operacion", "FiltroPOS")==true)
                    {
                        List<int> ArticulosEnFinanciera = _CreditPOSService.CT_ArticulosParaVenta(BranchData.Cre_TemplateCredito_FK.Value);
                        if (ArticulosEnFinanciera.Count != 0)
                        {
                            Lst_Items = Lst_Items.Where(x => ArticulosEnFinanciera.Contains((int)x.GetType().GetProperty("ItemId").GetValue(x))).ToList();
                        }
                    }
                }

                return Json(Lst_Items);
            }
            catch
            {

                return Json(0);
            }
        }

        /// <summary>
        /// Funciona solamente para aquellas ventas que tengan configurado un grupo 2 de baja productos
        /// </summary>
        /// <param name="BranchId"></param>
        /// <param name="RetailTypeSaleId"></param>
        /// <returns></returns>
        public ActionResult GetItemsByTypesaleBranchDown(int BranchId, int RetailTypeSaleId)
        {

            try
            {
                var GetTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == RetailTypeSaleId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
                var GrougIdDown = GetTypeSale.RetailTypeSaleSubGroupTwoDown.Select(a => a.Cat_ThirdGroupId_FK).ToList();

                List<object> Lst_Items = new List<object>();
                if (GetTypeSale == null || BranchData == null)
                    return Json(Lst_Items);

                if (BranchData.Cat_PriceListId_FK == null)
                    return Json(1);



                List<int> TypeProductIds = new List<int>();
                bool? Serial = null, SpecificItems = null;

                if (GetTypeSale.RetailTypeSaleTypeItems != null)
                {
                    foreach (var TypeItem in GetTypeSale.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList())
                    {
                        switch (TypeItem)
                        {
                            case TypeItems.AllProducts:
                                TypeProductIds.Add(2);
                                TypeProductIds.Add(4);
                                break;
                            case TypeItems.ProductLot:
                                TypeProductIds.Add(2);
                                Serial = false;
                                break;
                            case TypeItems.ProductSerial:
                                TypeProductIds.Add(2);
                                Serial = true;
                                break;
                            case TypeItems.Services:
                                TypeProductIds.Add(4);
                                Serial = false;
                                break;
                        }
                    }
                    TypeProductIds = TypeProductIds.Distinct().ToList();
                }


                List<WarehouseItem> WarehouseItems = new List<WarehouseItem>();
                IEnumerable<int> SpecificItemsId = new List<int>();

                SpecificItems = GetTypeSale.RetailTypeSaleSpecificItems.Any();

                if (SpecificItems == true)
                    SpecificItemsId = GetTypeSale.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();


                List<int> Group1 = new List<int>(), Group2 = new List<int>(), Group3 = new List<int>();

                if (GetTypeSale.RetailTypeSaleSubGroupTwoDown != null && GetTypeSale.RetailTypeSaleSubGroupTwoDown.Count > 0)
                    Group3 = GetTypeSale.RetailTypeSaleSubGroupTwoDown.Select(a => a.Cat_ThirdGroupId_FK).ToList();
                else
                {
                    if (GetTypeSale.RetailTypeSaleSubGroupDown != null && GetTypeSale.RetailTypeSaleSubGroupDown.Count > 0)
                        Group2 = GetTypeSale.RetailTypeSaleSubGroupDown.Select(a => a.Cat_SubGroupId_FK).ToList();
                    else
                        Group1 = GetTypeSale.RetailTypeSaleGroupOneDown?.Select(a => a.Cat_GroupId_FK).ToList();
                }


                if (GetTypeSale.RetailTypeSaleTypeItems.Count() == 1 && GetTypeSale.RetailTypeSaleTypeItems.Any(a => a.RetailTypeItems == TypeItems.ProductSerial))
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.Active &&
                                                                       a.WHS_WarehouseId_FK == BranchId &&
                                                                       a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                       (Serial == null || a.Article.Serialized == Serial) &&
                                                                       (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                       (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                       (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                       (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))
                                                                       ).ToList();
                }
                else
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Active &&
                                                                        a.WHS_WarehouseId_FK == BranchId &&
                                                                        a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                        //(Serial == null || a.Article.Serialized == Serial) &&
                                                                        (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                        (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                        (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                        (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))
                                                                        ).ToList();
                }






                
                    WarehouseItems.Where(a => a.Article.Serialized)
                        .ToList()
                        .ForEach(item =>
                        {
                            //if (item.Quantity <= 0)
                            //{



                            //    Lst_Items.Add(new
                            //    {
                            //        Name = item.Article.GetFullName_POS,
                            //        Existence = 0,
                            //        item.Id,
                            //        ItemId = item.Cat_ArticleId_FK,
                            //        Price = item.Article.AverageCost,
                            //        Group = "Series",
                            //        Series = new List<string>(),
                            //        warehouselotitemid = item.Warehouse_Lot.Select(x => x.WHS_WarehouseItemId_FK),
                            //        warehouseitemid = item.Id,
                            //        DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage

                            //    });




                            //}
                            //else
                            //{
                            item.Warehouse_Lot.
                        Where(a => a.Warehouse_LotItem.Any(b => b.Quantity > 0 && b.Finished == false))
                        .ToList()
                        .ForEach(serieLot =>
                        {

                            serieLot.Warehouse_LotItem.Where(a => a.Quantity > 0 && !a.Finished)
                                    .ToList()
                                    .ForEach(serie => Lst_Items.Add(new
                                    {
                                        Name = serie.ArticleFullName,
                                        Existence = serie.CurrentQuantity,
                                        serie.Id,
                                        ItemId = item.Cat_ArticleId_FK,
                                        Price = item.Article.AverageCost,
                                        Group = "Series",
                                        Series = serie.NoSerie.Trim(),
                                        IsSerie = true,
                                        warehouselotitemid = serie.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                        warehouseitemid = serie.Id,
                                        DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                                    }));

                        });
                            //}

                        });

                




                return Json(Lst_Items);
            }
            catch (Exception e)
            {

                return Json(0);
            }





        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AddDataToDenyList(POSItems_DeniedVM ItemsDeined)
        {
            try
            {
                int? WarehouseItem = null;

                if (ItemsDeined.LotItemIdOrLotId != null)
                {
                    WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.Cat_ArticleId_FK == ItemsDeined.LotItemIdOrLotId &&
                                                                     a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                                  ).Cat_ArticleId_FK;
                }



                //var Customer = _CustomerRepository.GetSingle(x => x.Id == CustomerId && x.Cat_CompanyId_FK == CurrentCompanyId);

                //if (WarehouseItem == null)
                //    return Json(0);

                //if (Customer == null)
                //    return Json(0);

                if (ItemsDeined.Cat_ProspectId == null)
                {
                    ItemsDeined.vm.Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString();

                    if (!string.IsNullOrEmpty(ItemsDeined?.vm?.Name) && !string.IsNullOrEmpty(ItemsDeined?.vm?.Email))
                    {
                        Customer NewProspect = new Customer();



                        NewProspect.UpdateProspect(ItemsDeined.vm, CurrentUserId, true, CurrentCompanyId, false);
                        _CustomerRepository.Add(NewProspect);
                        _unitOfWork.Commit();
                        ItemsDeined.Cat_CustomerId = NewProspect.Id;
                    }
                }
                else
                {
                    var dataCustomer = _CustomerRepository.GetSingle(x => x.Id == ItemsDeined.Cat_ProspectId);

                    string phoneNumber = ItemsDeined.vm.PhoneNumber;

                    var ProspectVM = new ProspectVM(dataCustomer)
                    {

                        PhoneNumber = phoneNumber,

                    };

                    dataCustomer.UpdateProspect(ProspectVM, CurrentUserId, false, CurrentCompanyId, false);
                    _CustomerRepository.Edit(dataCustomer);
                    _unitOfWork.Commit();
                }

                POSItems_Denied Denied = new POSItems_Denied()
                {
                    Cat_ItemId_FK = ItemsDeined.LotItemIdOrLotId,
                    Cat_CustomerId_FK = ItemsDeined.Cat_CustomerId,
                    Created_User = CurrentUserId,
                    Created_Date = DateTime.Now,
                    Cat_CompanyId_FK = CurrentCompanyId,
                    Quantity = ItemsDeined.Quantity,
                    Price = ItemsDeined.Price,
                    Observation = ItemsDeined.Observation,
                    Code = ItemsDeined.Code,
                    Name = ItemsDeined.Name,
                    Description = ItemsDeined.Description,
                    ProductLine = ItemsDeined.ProductLine,
                    Category = ItemsDeined.Category,
                    Cat_BrandId_Fk = ItemsDeined.Cat_BrandId,
                    Cat_WarehouseId_FK = ItemsDeined.Cat_WarehouseId,
                    Atributo_Cat_Classification1Id_FK = ItemsDeined.Atributo_CatC1_Id,
                    Cat_SubGroupId_FK = ItemsDeined.Cat_SubGrupoId,
                    Cat_ThirdGroupId_FK = ItemsDeined.Cat_ThirdgrupoId,
                    Model_Cat_Classification4Id_FK = ItemsDeined.Model_CatC4_Id
                };
                _POSItems_DeniedRepository.Add(Denied);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch (Exception E)
            {

                Console.WriteLine(E);
            }
            return Json(0);


        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult SearchCustomer(string RFC, string Email, string PhoneNumber = "")
        {


            var CustomerData = _CustomerRepository.GetSearchCustomer(RFC, Email, PhoneNumber);

            if (CustomerData == null)
                return Json(1);

            return Json(new
            {
                CustomerData.Id,
                CustomerData.Email,
                CustomerData.CustomerBillTo?.LegalName,
                Cat_SAT_UseCFDIId = CustomerData.Cat_SAT_UseCFDIId_FK,
                SAT_TaxRegimeId = CustomerData.SAT_TaxRegime_FK,
                SAT_PaymentMethodId = CustomerData.Cat_SAT_PaymentMethodId_FK,
                CustomerData.PostalCode,
                CustomerData.Name,
                CustomerData.PhoneNumber,
                CustomerData.RFC,
                CustomerData.Colony,
                CustomerData.OutdoorNumber,
                CustomerData.Street,
                cityId = CustomerData.Cat_CityId_FK,
                stateId = CustomerData.City?.Cat_StateId_FK
            });



        }

        public ActionResult SearchArticle(int LotItemIdOrLotId)
        {
            try
            {
                var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.Id == LotItemIdOrLotId &&
                                                                   a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                                );

                if (WarehouseItem == null)
                    return Json(0);

                var data = new Dictionary<string, object>
                {
                    { "ArticleId", WarehouseItem.Id },
                };


                return Json(data);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult GetAmounFolioReturn(int ReturnedPosId, int BranchOfficeId)
        {
            try
            {
                var dataPos = _SA_POSRepository.GetSingle(a => a.Id == ReturnedPosId &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Cat_BranchOfficeId_FK == BranchOfficeId &&
                                                               a.RetailTypeSale.ItsAReturn &&
                                                                !a.Return_SA_POSPaymentsMethod.Any()
                                                               );

                if (dataPos == null)
                    return Json(0);

                return Json(String.Format("{0:0.00}", dataPos.Total));
            }
            catch
            {

                return Json(0);
            }

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CloseLayawayExpired(int Id, string Comments)
        {
            try
            {
                if (Id == 0 || string.IsNullOrEmpty(Comments))
                    return Json(0);


                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Status == POSStatus.Apartado);

                if (POS_Data == null)
                    return Json(0);

                POS_Data.Status = POSStatus.VentaTerminada;
                POS_Data.CommentsCancelation = Comments;
                POS_Data.Modified_Date = DateTime.Now;
                POS_Data.Modified_User = CurrentUserId;

                ReleaseInventoryReserve(Id, POS_Data.Folio,true);


                _SA_POSRepository.Edit(POS_Data);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }


        }

        public ActionResult GetSpecialOffers(int BranchOfficeId, int CustomerId, List<POSItemsVM> ItemsTOSale)
        {

            var LstSpecialOffers = _GetSpecialOffers(BranchOfficeId, CustomerId, ItemsTOSale);



            if (LstSpecialOffers.Count() > 0)
                return PartialView("pvSpecialOfferTBody", LstSpecialOffers);

            return Json(2);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ExistTag(string tag, bool Istelcel)
        {
            var ExistTag = _RetailCustomerTagsRespository.GetSingle(a => a.IsTelcel == Istelcel && a.Tag == tag && a.Customer.Cat_CompanyId_FK == CurrentCompanyId);

            return Json(ExistTag != null);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ExistNumber(string PhoneNumber)
        {
            var ExistPhoneNumber = _RetailCustomerTagsRespository.GetSingle(a => a.IsTelcel && a.Customer.PhoneNumber == PhoneNumber && a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId);

            return Json(ExistPhoneNumber != null);
        }

        [OutputCache(Duration = 3600, VaryByParam = "GroupId", Location = OutputCacheLocation.Server)]
        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }
        [OutputCache(Duration = 3600, VaryByParam = "SubGroupId", Location = OutputCacheLocation.Server)]
        public ActionResult GetThirdGroupBySubGroup(int SubGroupId)
        {
            try
            {
                return Json(_IComboBox.GetThirdGroup(CurrentCompanyId, SubGroupId, true));
            }
            catch { return Json(0); }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetTiempoAireItems()
        {
            List<POSTiempoAireVM> TiempoAireOperadores = new List<POSTiempoAireVM>();

            var TiempoAIreItems = _CellPhoneMinutesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                                        .ToList();

            foreach (var operador in TiempoAIreItems.GroupBy(a => a.Operator))
            {
                var OperadorVM = new POSTiempoAireVM()
                {
                    Operador = operador.Key,
                    SupplierTAE=operador.FirstOrDefault()?.SupplierTAE
                };
                List<POSTiempoAireCategoria> Categorias = new List<POSTiempoAireCategoria>();

                var ItemsOp = TiempoAIreItems.Where(a => a.Operator == operador.Key);
                foreach (var categoria in ItemsOp.GroupBy(a => a.Category))
                {
                    var _Categoria = new POSTiempoAireCategoria()
                    {
                        Categoria = categoria.Key,

                    };

                    List<POSTiempoAireItemsVM> ItemsTA = new List<POSTiempoAireItemsVM>();
                    foreach (var ta in TiempoAIreItems.Where(a => a.Category == categoria.Key))
                    {

                        ItemsTA.Add(new POSTiempoAireItemsVM()
                        {
                            Id = ta.Id,
                            Categoria = ta.Category,
                            Descripcion = ta.Description,
                            Giro = "",
                            Grupo = ta.TRXTYPE,
                            InformacionAdicional = "",
                            MontoMaximo = 0,
                            MontoMinimo = 0,
                            Operador = ta.Operator,
                            Precio = ta.Amount,
                            Sku = ta.TRXSUBTYPE,
                            TipoProducto = ta.Category,
                            Vigencia = ta.ValidityInDays.ToString()
                        });
                    }
                    _Categoria.Items = ItemsTA;
                    Categorias.Add(_Categoria);

                }
                OperadorVM.Categorias = Categorias;
                TiempoAireOperadores.Add(OperadorVM);
            }



            return Json(TiempoAireOperadores);
        }

        
        [OutputCache(Duration = 60, VaryByParam = "Retail_TypeSaleId", Location = OutputCacheLocation.Server)]
        public ActionResult GetExternalCatalog(int Retail_TypeSaleId)
        {
            var RetailTSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == Retail_TypeSaleId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

            if (RetailTSale == null)
                return Json(0);

            List<POSTiempoAireVM> TiempoAireOperadores = new List<POSTiempoAireVM>();

            if (RetailTSale.ExternalConnection != null && RetailTSale.ExternalConnection.Code == "ARCADIAL")
            {
                var ConexionDataVM = new SellerCenterVM(RetailTSale.ExternalConnection);
                var Data= _PagoServiciosService.Get_Services(ConexionDataVM.PublicKey, ConexionDataVM.PrivateKey, ConexionDataVM.Url);

                if (Data == null || Data.Success==false)
                    return Json(0);

                var DataByOperator = Data.Data.RespuestaCatalogo.Productos.GroupBy(a => a.Operador);

                foreach (var item in DataByOperator) {

                    var TiempoAireItem = new POSTiempoAireVM
                    {
                        Operador = item.Key,
                        SupplierTAE= SupplierTAE.Arcadial
                    };

                    var ServicioPorOperador= Data.Data.RespuestaCatalogo.Productos.Where(a => a.Operador == item.Key);


                    var _Categorias = new List<POSTiempoAireCategoria>();
                    foreach(var OperadorGrupo in ServicioPorOperador.GroupBy(a => a.Grupo))
                    {
                        var _OperadorGrupos = new POSTiempoAireCategoria
                        {
                            Categoria = OperadorGrupo.Key,
                            SupplierTAE = SupplierTAE.Arcadial,
                            Operador = item.Key,
                            Items = Data.Data.RespuestaCatalogo.Productos.Where(a => a.Operador == item.Key &&
                                                                                                     a.Grupo == OperadorGrupo.Key)

                            

                            .Select(a => new POSTiempoAireItemsVM()
                            {
                                Categoria = OperadorGrupo.Key,
                                Operador = a.Operador,
                                Descripcion = a.Descripcion,
                                Grupo = a.Grupo,
                                Sku = a.SkuCode,
                                MontoMaximo = a.MontoMaximo,
                                MontoMinimo = a.MontoMinimo,
                                Vigencia = a.Vigencia,
                                Precio = a.Precio,
                                SupplierTAE= SupplierTAE.Arcadial
                            }).ToList()
                        };

                        _Categorias.Add(_OperadorGrupos);

                    }
                    
                    TiempoAireItem.Categorias = _Categorias;
                    TiempoAireOperadores.Add(TiempoAireItem);

                   
                }

                try
                {
                    var SKus = Data.Data.RespuestaCatalogo.Productos.Select(a => a.SkuCode);

                    var SKus_DB = _CellPhoneMinutesRepository.FindBy(a => SKus.Contains(a.Sku))
                                                             .Select(a => a.Sku)
                                                             .AsNoTracking()
                                                             .ToList();

                    var SkusToSave = SKus.Except(SKus_DB);


                    if (SkusToSave.Count() > 0)
                    {
                        var DataSkuToSave = Data.Data.RespuestaCatalogo.Productos.Where(a => SkusToSave.Contains(a.SkuCode));

                        var ItemsToSave =new List<CellPhoneMinutes>();

                        foreach (var sku in DataSkuToSave)
                        {
                            var _CellPhoneMinutesVM = new CellPhoneMinutesVM()
                            {
                                Operator=sku.Operador,
                                Category=sku.Categoria,
                                Description=sku.Descripcion,
                                Value=sku.Precio,
                                Amount=sku.Precio,
                                ValidityInDays=0,
                                Active=false,
                                Sku=sku.SkuCode,
                                TAE= !sku.Operador.ToUpper().Equals("SERVICIOS"),
                                TRXSUBTYPE="N/A",
                                TRXTYPE="N/A",
                                SupplierTAE= SupplierTAE.Arcadial
                            };

                            var CellPhoneMinutesExternal = new CellPhoneMinutes();
                            CellPhoneMinutesExternal.UpdateRetailExternalSKU(_CellPhoneMinutesVM, CurrentUserId, CurrentCompanyId, true);
                            ItemsToSave.Add(CellPhoneMinutesExternal);
                        }

                        if(ItemsToSave.Count>0)
                        {
                            _CellPhoneMinutesRepository.AddRange(ItemsToSave);
                            _unitOfWork.Commit();
                        }


                    }

                    

                }
                catch (Exception e)
                {

                    Console.Write("xd");
                }
            }
            else
            {
                var TiempoAIreItems = _CellPhoneMinutesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.SupplierTAE.ToString() == RetailTSale.ExternalConnection.Code)
                                                       .ToList();

                foreach (var operador in TiempoAIreItems.GroupBy(a => a.Operator))
                {
                    var OperadorVM = new POSTiempoAireVM()
                    {
                        Operador = operador.Key,
                    };
                    List<POSTiempoAireCategoria> Categorias = new List<POSTiempoAireCategoria>();

                    var ItemsOp = TiempoAIreItems.Where(a => a.Operator == operador.Key);
                    foreach (var categoria in ItemsOp.GroupBy(a => a.Category))
                    {
                        var _Categoria = new POSTiempoAireCategoria()
                        {
                            Categoria = categoria.Key,
                            Sku = categoria.FirstOrDefault()?.Sku,
                            SupplierTAE= categoria.FirstOrDefault()?.SupplierTAE,
                        };

                        List<POSTiempoAireItemsVM> ItemsTA = new List<POSTiempoAireItemsVM>();
                        foreach (var ta in TiempoAIreItems.Where(a => a.Category == categoria.Key))
                        {

                            ItemsTA.Add(new POSTiempoAireItemsVM()
                            {
                                Id = ta.Id,
                                Categoria = ta.Category,
                                Descripcion = ta.Description,
                                Giro = "",
                                Grupo = ta.TRXTYPE,
                                InformacionAdicional = "",
                                MontoMaximo = 0,
                                MontoMinimo = 0,
                                Operador = ta.Operator,
                                Precio = ta.Amount,
                                Sku = ta.TRXSUBTYPE,
                                TipoProducto = ta.Category,
                                SkuHit = ta.Sku, //lo necesito para HIT
                                SupplierTAE=ta.SupplierTAE,
                                Vigencia = ta.ValidityInDays.ToString()
                            });
                        }
                        _Categoria.Items = ItemsTA;
                        Categorias.Add(_Categoria);

                    }
                    OperadorVM.Categorias = Categorias;
                    TiempoAireOperadores.Add(OperadorVM);
                }

            }

            var vm = new POSVM
            {
                POSTiempoAireItems = new List<POSTiempoAireVM>()
            };
            vm.POSTiempoAireItems = TiempoAireOperadores;
            ViewBag.Url = Url.Content("~/Files/" + CurrentCompanyId + "/TAE_Images/");
            ViewBag.CompanyId = CurrentCompanyId;
            return PartialView("pvBodyModalTiempoAire", vm);

            //return Json(TiempoAireOperadores);



        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetDiscountTabulator(int BranchOfficeId, int CustomerId, List<POSItemsVM> ItemsTOSale, decimal DownPaymentAmount = 0)
        {
            var DiscountTab = _PayJoyDiscountTabRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                          a.Active &&
                                                          DownPaymentAmount >= a.Min &&
                                                          DownPaymentAmount <= a.Max);
            //if (DiscountTab == null)
            //    return Json(1);


            var LstSpecialOffers = _GetSpecialOffers(BranchOfficeId, CustomerId, ItemsTOSale);
            var DiscountTabVM = new PayJoy_Discount_TabVM();
            if (DiscountTab != null)
            {
                DiscountTabVM = new PayJoy_Discount_TabVM(DiscountTab);
            }


            DiscountTabVM.AnyOfferActive = (LstSpecialOffers.Count() > 0);

            if (DiscountTab == null && !DiscountTabVM.AnyOfferActive)
                return Json(1);



            return Json(DiscountTabVM);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ValidateCoupon(string Coupon,int? BranchOfficeId, decimal TotalSale, int Retail_TypeSaleId )
        {

            if (string.IsNullOrEmpty(Coupon))
                return Json(-1);

            if (Coupon.Length<10)
                return Json(-1);

            Coupon = Coupon.ToUpper();

            DateTime StarDate = DateTime.Now.Date;//.AddDays(-1);
            DateTime EndDate = DateTime.Now.Date.AddDays(1);


       
            

            int _Coupon= _sqidsEncoderUpperCase.Decode(Coupon).Single();


            var CouponData = _CouponsRepository.GetSingle(a => a.Code == _Coupon &&
                                                               a.DateStart >= StarDate && 
                                                               a.DateEnd <= EndDate && 
                                                               a.Used == false);
            if (CouponData == null)
                return Json(0);



            if (CouponData.WHS_WarehouseId_FK != null)
            {
                if (CouponData.WHS_WarehouseId_FK != BranchOfficeId)
                    return Json(0);   
            }

          
                var RetailTypeSale_Data = _RetailTypeSaleRepository.FindBy(a => a.Id == Retail_TypeSaleId && a.Active && a.Cat_CompanyId_FK == CurrentCompanyId)
                                 .AsNoTracking()
                                 .FirstOrDefault();

                if (!RetailTypeSale_Data.FinancialCompanyData.Equals(CouponData.OnlyValidForSaleWithFinancial))
                {
                    return Json(1);//no es posible usarlo en diferente financiera
                }
            

           




            decimal Amount = CouponData.Amount;

            if (CouponData.Percentage)
            {
                Amount = TotalSale * (CouponData.AmountPercentage / 100);
                CouponData.Amount = Amount;

                _CouponsRepository.Edit(CouponData);
                _unitOfWork.Commit();
            }
            
            

            return Json(new { Amount, CouponData.Id });

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GenerarRecarga(int PosId, string PhoneNumber, DateTime timeLocal, string email="")
        {
            try
            {
                var PosItemData = _SA_POSItemsRepository.GetSingle(a => a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.SA_POSId_FK == PosId &&
                                                                       a.SA_POS.Status == POSStatus.RecargaProceso);
                //&& a.PhoneNumber!="");

                if (PosItemData == null)
                    return Json(0);


                int? StatusCodeResponse = null;
                string result = "", Response = "", CodigoAutorizacion = "", InformacionAdicional = "";
                bool IsSuccess = false;
                bool Reintento = false;
                int PosCancelId = 0;
                var ConexionDataVM = new SellerCenterVM();




                switch (PosItemData.CellPhoneMinutes.SupplierTAE)
                {
                    case ITNS.ERP.Model.System.enums.Catalogs.SupplierTAE.Arcadial:
                        ConexionDataVM = new SellerCenterVM(PosItemData.SA_POS.RetailTypeSale.ExternalConnection);
                        var RequestSaleOrdeVM = new Services.POSServices.Dtos.Arcadial.RequestSaleOrdeDTO
                        {
                            idCadena = ConexionDataVM.Operator.Trim(),
                            idTienda = "1", //PosItemData.SA_POS.Warehouse.Code;
                            idTerminal = ConexionDataVM.Description.Trim(), //"101",// caja 
                            folio = PosItemData.SA_POSId_FK.ToString(),
                            fechaLocal = timeLocal.ToString("yyyyMMdd HH:mm:ss"),
                            referencia = PhoneNumber,
                            monto = PosItemData.UnitPrice,
                            skuCode = PosItemData.CellPhoneMinutes.Sku,
                           
                        };
                        Stopwatch timeMeasure = new Stopwatch();
                        timeMeasure.Start();
                        DateTime FechaHoraInicio = DateTime.Now;
                        var CreateOrderResponse = _PagoServiciosService.Create_SalesOrder(RequestSaleOrdeVM, ConexionDataVM.PublicKey, ConexionDataVM.PrivateKey, ConexionDataVM.Url);

                        if (CreateOrderResponse != null)
                        {
                            if (CreateOrderResponse.Success && CreateOrderResponse.Data.VentaResponse.Respuesta.codigoRespuesta == 0)
                            {
                                IsSuccess = true;
                                CodigoAutorizacion = CreateOrderResponse.Data.VentaResponse.TransactionInfo.Autorizacion;
                                InformacionAdicional = CreateOrderResponse.Data.VentaResponse.TransactionInfo.InformacionAdicional;
                                goto _return;

                            }
                            else
                            {
                                Response = CreateOrderResponse.Message;
                                TiempoAireCodes.ArcadialCodes.TryGetValue(CreateOrderResponse.Data.VentaResponse.Respuesta.codigoRespuesta, out string resultText);
                                result = string.Format("Proveedor externo, {0}", resultText);
                            }
                        }
                        break;
                    case ITNS.ERP.Model.System.enums.Catalogs.SupplierTAE.Hit:
                        var response = new ITNS.ERP.Services.POSServices.Dtos.Respuesta();
                        var ApiData = _ConexionesAPIRepository.GetSingle(a => a.Code == "HIT" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                        var Operators = PosItemData.CellPhoneMinutes.Operator.ToUpper();
                        _HitServices.SetCredentials(ApiData.PublicKey, ApiData.PrivateKey, CurrentAppPruduction);
                        switch (Operators)
                        {
                            case "RECARGAS":
                                // RECAGRAS
                                response = _HitServices.Recarga(PosItemData.CellPhoneMinutes.Sku, PhoneNumber, (int)(PosItemData.Total), timeLocal, "", PosItemData.SA_POS.Folio);
                                
                                break;

                            case "SERVICIOS":
                                //PAGOS
                                response = _HitServices.Servicio(PosItemData.CellPhoneMinutes.Sku, PhoneNumber, PosItemData.Total, timeLocal, PhoneNumber, "", "", PosItemData.SA_POS.Folio);
                                break;

                            case "PIN":
                                response = _HitServices.Pin(PosItemData.CellPhoneMinutes.Sku, PhoneNumber, Math.Round(PosItemData.Total, 2), timeLocal, email,"", PosItemData.SA_POS.Folio);//);
                                break;
                            case "PAQUETES":
                                response = _HitServices.Paquete(PosItemData.CellPhoneMinutes.Sku, PhoneNumber, (int)PosItemData.Total, timeLocal, "", PosItemData.SA_POS.Folio);
                                break;
                            default:

                                break;
                        }
                        if (response != null)
                        {
                            if (response.Codigo == "00")
                            {
                                IsSuccess = true;
                                CodigoAutorizacion = response.Datos.FirstOrDefault(x => x.Nombre == "Folio")?.Valor;
                                InformacionAdicional = response.Descripcion;
                                goto _return;
                            }
                            else
                            {
                                CodigoAutorizacion = response.Codigo;
                                InformacionAdicional = response.Descripcion;
                                Response = response.Descripcion;
                            }


                        }
                        break;

                    case SupplierTAE.MasCelular:

                        string Operator = "1680", Code = "MASCELULAR";
                        if (Utilities.GetRegionPhoneNumber(PhoneNumber) == 9)
                        {
                            Operator = "1681";
                            Code = "MASCEL_R9";//region 9
                        }

                        var ConexionData = _ConexionesAPIRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                   a.Code == Code &&
                                                                                   a.Operator == Operator &&
                                                                                   a.Active);

                        if (ConexionData == null)
                            return Json(0);

                        ConexionDataVM = new SellerCenterVM(ConexionData);

                        //string User = "battycell", Password = "Re4qrbYWGAJt", CompanyCode = "1680";
                        string User = ConexionDataVM.PublicKey, Password = ConexionDataVM.PrivateKey, CompanyCode = ConexionDataVM.Operator;
                        int _BranchOfficeId = 1;//defult1...
                        var RecargaData = PosItemData.CellPhoneMinutes;


                        Stopwatch timeMeasures = new Stopwatch();
                        timeMeasures.Start();
                        DateTime FechaHoraInicios = DateTime.Now;

                    LamadaRecarga:
                        if (CurrentAppPruduction)
                        {
                            try
                            {
                                Response = _TiempoAireServices.RealizarRecarga2(User, Password, CompanyCode, _BranchOfficeId, RecargaData.TRXTYPE, RecargaData.TRXSUBTYPE, PhoneNumber, RecargaData.Value, PosId, PosItemData.SA_POS.Created_Date, Reintento);
                            }
                            catch (TimeoutException t)
                            {
                                if (timeMeasures.Elapsed.TotalSeconds < 70)
                                {
                                    Thread.Sleep(4000);

                                    Reintento = true;
                                    goto LamadaRecarga;
                                }
                                else
                                {
                                    timeMeasures.Stop();
                                    return Json(new { IsSuccess, result });
                                }
                            }
                            catch
                            {

                                if (timeMeasures.Elapsed.TotalSeconds < 70)
                                {
                                    Thread.Sleep(4000);

                                    Reintento = true;
                                    goto LamadaRecarga;
                                }
                                else
                                {
                                    timeMeasures.Stop();
                                    return Json(new { IsSuccess, result });
                                }
                            }
                        }
                        else
                            Response = "{1:1;2:0;3:20240628115218;7:96;13:1;14:8;16:For input string;8:;29:;50:HolaMundo;433:}";



                        string[] ResponseArray = Response.Split(';');

                        List<int> StatusReintent = new List<int>() { 8, 23, 26, 73, 153 };
                        if (ResponseArray.Count() > 0)
                        {

                            foreach (var item in ResponseArray)
                            {
                                var FindResponseCode = item.Split(':');

                                if (FindResponseCode.Count() > 0)
                                {
                                    if (FindResponseCode[0] == "14")
                                    {
                                        StatusCodeResponse = int.Parse(FindResponseCode[1]);

                                        TiempoAireCodes.ResponseCode.TryGetValue(StatusCodeResponse.Value, out string resultText);


                                        if (StatusCodeResponse == 0)
                                        {
                                            IsSuccess = true;
                                            foreach (var codigoAuto in ResponseArray)
                                            {
                                                var FindResponseCode2 = codigoAuto.Split(':');

                                                if (FindResponseCode2.Count() > 0)
                                                {
                                                    if (FindResponseCode2[0] == "50")
                                                    {
                                                        CodigoAutorizacion = FindResponseCode2[1];
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            result = string.Format("Proveedor externo, {0}", resultText);
                                            IsSuccess = false;
                                        }

                                        break;


                                    }
                                }
                            }

                            if (!IsSuccess)
                            {
                                if (StatusCodeResponse != null)
                                {
                                    if (StatusReintent.Contains(StatusCodeResponse.Value))
                                    {
                                        // reintento

                                        if (timeMeasures.Elapsed.TotalSeconds < 70)
                                        {
                                            Thread.Sleep(4000);

                                            Reintento = true;
                                            goto LamadaRecarga;
                                        }
                                        else
                                        {
                                            timeMeasures.Stop();
                                            goto _return;
                                            //return Json(new { IsSuccess, result });
                                        }
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(result))
                                        {
                                            TiempoAireCodes.ResponseCode.TryGetValue(-1111, out string resultText);
                                            result = string.Format("Proveedor externo, {0}", resultText);
                                        }
                                    }
                                }
                                else
                                {
                                    if (timeMeasures.Elapsed.TotalSeconds < 46)
                                    {
                                        Thread.Sleep(4000);

                                        Reintento = true;
                                        goto LamadaRecarga;
                                    }
                                    else
                                    {
                                        timeMeasures.Stop();
                                        goto _return;
                                        //return Json(new { IsSuccess, result });
                                    }
                                }
                            }

                        }
                        else
                        {
                            IsSuccess = false;
                            TiempoAireCodes.ResponseCode.TryGetValue(-1111, out string resultText);
                            result = string.Format("Proveedor externo, {0}", resultText);
                        }
                        break;
                        
                    default:
                        break;
                }
            

              
               
               


            _return:
                if (IsSuccess)
                {
                    PosItemData.PhoneNumber = PhoneNumber;
                    PosItemData.AuthorizationCode = CodigoAutorizacion;

                    PosItemData.SA_POS.Status = POSStatus.VentaCerrada;
                    PosItemData.Modified_Date = DateTime.Now;
                    PosItemData.Modified_User = CurrentUserId;

                    PosItemData.SA_POS.Modified_Date = DateTime.Now;
                    PosItemData.SA_POS.Modified_User = CurrentUserId;
                    PosItemData.SA_POS.Comments += InformacionAdicional;

                    _SA_POSItemsRepository.Edit(PosItemData);
                    _SA_POSRepository.Edit(PosItemData.SA_POS);
                    _unitOfWork.Commit();
                }
                else
                {
                    PosItemData.PhoneNumber = PhoneNumber;
                    PosItemData.SA_POS.Modified_Date = DateTime.Now;
                    PosItemData.SA_POS.Modified_User = CurrentUserId;
                    PosItemData.SA_POS.Comments += Response;

                    _SA_POSItemsRepository.Edit(PosItemData);
                    _SA_POSRepository.Edit(PosItemData.SA_POS);
                    _unitOfWork.Commit();

                    PosCancelId= CancelPOSBySystem(PosId);
                }

                string PosCancelIdEncode = "";
                if (PosCancelId > 0)
                    PosCancelIdEncode = _sqids.Encode(PosCancelId);

                return Json(new { IsSuccess, result, PosCancelId= PosCancelIdEncode });
                //return Json(1);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetPayJoyData(int PosId)
        {
            if (!User.IsInRole("Admin") && !User.IsInRole("POS_ActualizarImei"))
                return Json(0);


            var PosPJData = _SA_POSCreditPayJoyRetail.GetSingle(a => a.SA_POSId_FK == PosId);

            if (PosPJData == null)
                return Json(0);

            return Json(new { PosPJData.IMEI, PosPJData.IMEI2 });
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult UpdatePayJoyImei(int PosId, string Imei1, string Imei2)
        {
            if (!User.IsInRole("Admin") && !User.IsInRole("POS_ActualizarImei"))
                return Json(0);

            if (string.IsNullOrEmpty(Imei1) && string.IsNullOrEmpty(Imei2))
                return Json(0);

            var PosPJData = _SA_POSCreditPayJoyRetail.GetSingle(a => a.SA_POSId_FK == PosId);

            if (PosPJData == null)
                return Json(0);


            PosPJData.IMEI = Imei1;
            PosPJData.IMEI2 = Imei2;
            PosPJData.Modified_Date = DateTime.Now;
            PosPJData.Modified_User = CurrentUserId;

            _SA_POSCreditPayJoyRetail.Edit(PosPJData);
            _unitOfWork.Commit();

            return Json(1);



        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetBranchDataById(int BranchId)
        {
            var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (BranchData == null)
                return Json(0);

            bool BranchPayJoyPaymentgV2 = false;
            if (BranchData.WarehouseFinancial != null && BranchData.WarehouseFinancial.Any(a=>a.Retail_FinancialKeys!=null))
                BranchPayJoyPaymentgV2 = BranchData.WarehouseFinancial.Any(a => a.Retail_FinancialKeys.Financial == FinancialCompanies.PayJoy);

            return Json(new { BranchData.SalesWithin_Soriana, BranchData.Code, BranchPayJoyPaymentgV2 });
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetDiscountsAndPromotions(FinancialCompanies Financial, decimal DownPaymentAmount, int BranchOfficeId, int CustomerId, List<POSItemsVM> ItemsTOSale)
        {

            var Discounts = DiscountAndPromotionByFinancial(Financial, DownPaymentAmount, BranchOfficeId, CustomerId, ItemsTOSale);

            return Json(Discounts);
     

        }

        [HttpPost]
        public ActionResult ValidarVentaProducto(int ItemId, int TipoProductoCredito)
        {
            var result = new { result = CT_ValidateCreditSale(ItemId, TipoProductoCredito), reason = ViewBag.CT_CreditStatusError };
            return Json(result);
        }




        public ActionResult GetExcelPOS(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, List<POSStatus> StatusId)
        {
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Ticket, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.TypeSale, typeof(string));
                dt.Columns.Add(Resource.Reference, typeof(string));
                dt.Columns.Add(Resource.Customer, typeof(string));
                dt.Columns.Add(Resource.Date, typeof(DateTime));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.Quantity, typeof(decimal));
                dt.Columns.Add(Resource.Total, typeof(decimal));
                dt.Columns.Add(Resource.Invoice, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Folio, Resource.Invoice), typeof(string));
                dt.Columns.Add("Errores en Facturación", typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Name, Resource.Reference), typeof(string));
                if (CompanyData.RFC== "RIGR880531N59")
                {
                    dt.Columns.Add(Resource.Reason2, typeof(string));
                    dt.Columns.Add(Resource.Beneficiary, typeof(string));
                }
                


               

                List<POSVM> Lst_POS = new List<POSVM>();

                bool UserAdmin = false;
                int? PlazaId = null, ZonaId = null, UserId = null;

                UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));


                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;

                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;



                var MaximumDaysSwapPayJoy = CompanyData.CompanyConfigPOS.MaximumDaysSwapPayJoy;

                List<POSStatus> validStatusId = null;

                if (StatusId?.Any() == true)
                {
                    validStatusId = StatusId.Where(s => (int)s > 0).ToList();
                    validStatusId = validStatusId.Any() ? validStatusId : null;
                }

                var PosDatas = _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, CustomerId, RetailTypeSale, BranchOfficeId, PlazaId, ZonaId, Folio, null, null, null, validStatusId);

                decimal totalQuantity = 0;
                decimal totalNeto = 0;

                foreach (var POS in PosDatas)
                {
                    Lst_POS.Add(new POSVM(POS, MaximumDaysSwapPayJoy,null) { Id_C = _sqids.Encode(POS.Id) });

                    var DataVM = new POSVM(POS);
                    totalQuantity += DataVM.QuantityItems ?? 0;
                    totalNeto += (DataVM.TypeSaleItsAReturn ?? false ? -1 : 1) * (DataVM.Total ?? 0);

                    var rowValues = new List<object>
                    {
                        DataVM.Folio,
                        DataVM.StatusName,
                        DataVM.RetailTypeSale,
                        DataVM.SA_POS_OriginFolio,
                        DataVM.Cat_Customer,
                        DataVM.CreatedDate,
                        DataVM.CreatedUserName,
                        DataVM.BranchOffice,
                        DataVM.TypeSaleItsAReturn == true ? DataVM.QuantityItems * -1 : DataVM.QuantityItems,
                        DataVM.Total,
                        DataVM.RequireInvoice ? "Si" : "No",
                        DataVM.FolioInvoice,
                        DataVM.ErrorInvoiced,
                        DataVM.ProspectName
                    };

                    if (CompanyData.RFC == "RIGR880531N59")
                    {
                        rowValues.Add(DataVM.ReasonCancelation);
                        rowValues.Add(DataVM.Prospectador);
                    }

                    dt.Rows.Add(rowValues.ToArray());


                }

                DataRow totalRow = dt.NewRow();
                totalRow[Resource.Quantity] = totalQuantity;
                totalRow[Resource.Total] =  totalNeto;
                dt.Rows.Add(totalRow);

                string FileName = string.Format("{0}", Resource.DailySale);
                var FileBytes = Utilities.DataTableToExcel(dt, FileName, true);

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

        [HttpPost]
        public ActionResult GetUsersBranch(int BranchId)
        {
            try
            {
                bool isAdmin = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

                var usersQuery = _userRepository.FindBy(u =>
                    !u.Locked &&
                    (
                       
                        (isAdmin && u.UserRole.Any(r =>
                            r.Role.Name == "CKT_Vendedor" ||
                            r.Role.Name == "CKT_Prospectador" ||
                            r.Role.Name == "POS_Supervisor"))
                        ||
                        
                        (!isAdmin && u.UserRole.Any(r =>
                            r.Role.Name == "CKT_Vendedor" ||
                            r.Role.Name == "CKT_Prospectador"))
                    ) &&
                    u.UserCompanyStructure.Any(s =>
                        s.CompanyStructure != null &&
                        s.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId)
                );

                if (!isAdmin)
                {
                    usersQuery = usersQuery.Where(u => u.WHS_WarehouseId_FK == BranchId);
                }

                var users = usersQuery
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id.ToString(),
                        Text = u.Name + " " + u.LastName
                    })
                    .ToList();

                return Json(users);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al obtener usuarios." });
            }
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CloseSaleEcommerce(int Id, string Comments, List<HttpPostedFileBase> FilesClose)
        {
            try
            {
                if (Id == 0 || FilesClose.Count==0)
                    return Json(0);


                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                                a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Status == POSStatus.RecoleccionPendiente);

                if (POS_Data == null)
                    return Json(0);
                int RetailTypeFilesId = POS_Data.RetailTypeSale.RetailTypeSaleFiles.First().RetailTypeFilesId_Fk;

                POS_Data.Status = POSStatus.VentaTerminada;
                POS_Data.CommentsCancelation = Comments;
                POS_Data.Modified_Date = DateTime.Now;
                POS_Data.Modified_User = CurrentUserId;

                ReleaseInventoryReserve(Id, POS_Data.Folio,false);

               
                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Sales", "POS", POS_Data.Cat_BranchOfficeId_FK.ToString(), POS_Data.Folio.ToString(), "Audit");
                if (!Directory.Exists(pathString))
                    Directory.CreateDirectory(pathString);

                ICollection<Model.SA_POSAuditFiles> auditFiles = new List<SA_POSAuditFiles>();
                foreach (var file in FilesClose)
                {

                    string FileName = "";


                    FileName = Path.GetFileName(file.FileName);
                    var physicalPath = Path.Combine(pathString, FileName);
                    file.SaveAs(physicalPath);

                    auditFiles.Add(new SA_POSAuditFiles
                    {
                        FileName = FileName,
                        SA_POSId_FK = POS_Data.Id,
                        Cat_RetailTypeFileId_FK = RetailTypeFilesId,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    });




                }
                POS_Data.SA_POSAuditFiles = auditFiles;

                _SA_POSRepository.Edit(POS_Data);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }


        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetItemsByPOsEcommerce(int Id)
        {
            var ItemsData = _SA_POSItemsRepository.FindBy(a => a.SA_POSId_FK == Id && 
                                                              a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId &&
                                                              a.SA_POS.Status==POSStatus.RecoleccionPendiente
                                                              ).ToList();

            var Items = new List<POSItemsVM>();
            foreach (var item in ItemsData)
            {
                var _item = new POSItemsVM
                {
                    Code = item.Article.Code,
                    ItemDescription = item.Article.GetFullName_POS,
                    ItemSerie = item.Article.Serialized,
                    Series = item.Article.Serialized ? item.SA_POSItemsLot.Select(a => a.Warehouse_LotItem.NoSerie).ToList() : null,
                    Quantity=item.Quantity
                };
                Items.Add(_item);
            }

            return Json(Items);

        }

        public ActionResult GenerateCouponByFinancial_Sale(FinancialCompanies Financial, decimal DownPaymentAmount, int BranchOfficeId, int CustomerId, List<POSItemsVM> ItemsTOSale, string PhoneNumber_Customer, ChannelToSendNontifications channelToSendNontifications=ChannelToSendNontifications.WhatsApp)
        {

           var PhoneHasAnyActiveCupon= _CouponsRepository.PhoneHasAnyActiveCupon(CurrentCompanyId, Financial, PhoneNumber_Customer, DateTime.Now);

            if (PhoneHasAnyActiveCupon)
                return Json(1);

            var Discounts = DiscountAndPromotionByFinancial(Financial, DownPaymentAmount, BranchOfficeId, CustomerId, ItemsTOSale);

            if (Discounts == null)
                return Json(0);
            if(Discounts.PercentageDiscount==0)
                return Json(0);
            decimal DiscountValue = 0;
            if (Discounts.DiscountPercentage_Amount)
                DiscountValue = (Discounts.PercentageDiscount / 100) * DownPaymentAmount;
            else
                DiscountValue = Discounts.PercentageDiscount;


            Coupons NewCoupon = new Coupons();
            var NextCode = _CouponsRepository.NextCoupon(CurrentCompanyId);
            CouponVM vm = new CouponVM
            {
                Code = NextCode,
                Discount = true,//esto para que no pueda editar en los cupones
                BranchOfficeId = BranchOfficeId,
                Amount = DiscountValue,
                Percentage = false,
                DateStart = DateTime.Now,
                DateEnd = DateTime.Now.AddHours(1),
                OnlyValidForSaleWithFinancial=Financial,
                CustomerPhoneNumber=PhoneNumber_Customer
            };

            NewCoupon.NewCoupon(vm, CurrentCompanyId, CurrentUserId, true);
            _CouponsRepository.Add(NewCoupon);
            _unitOfWork.Commit();


            var Code = _sqidsEncoderUpperCase.Encode(NextCode);
            string Msj = BuilderMsjWhatsApp(Code, DiscountValue, vm.DateEnd, channelToSendNontifications==ChannelToSendNontifications.SMS, DownPaymentAmount);

            bool MessageSent = false;
            switch (channelToSendNontifications)
            {
                case ChannelToSendNontifications.Email:
                    break;
                case ChannelToSendNontifications.WhatsApp:
                    MessageSent = _IBirdService.SendMessageCustomInform(PhoneNumber_Customer, Msj, 1);
                    break;
                case ChannelToSendNontifications.SMS:
                    MessageSent= _INotificationSMSService.SendNotificationSMS(PhoneNumber_Customer, Msj,52, CurrentCompanyId, false, "SMS_CTYPOS");
                    break;
            }
            
            return Json(new { MessageSent, Code });
           
        }

        public ActionResult GetTypeSalesByBranchOffice(int BranchOfficeId)
        {
            var TypeSaleData = _BranchTypeSalesRepository.FindBy(a => a.Whs_BranchId_FK == BranchOfficeId &&
                                                                      a.RetailTypeSale.Active &&  
                                                                      a.RetailTypeSale.Active && 
                                                                      a.RetailTypeSale.ShowPOS)
                                                        .Select(a=>a.Cat_Retail_TypeSaleId_FK)
                                                        .ToList();

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro") || User.IsInRole("POS_Admin");

            bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;

            IEnumerable<SelectListItem> RetailTypeSale = null;
            
                 RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, SalesWithin_Soriana,TypeSaleData);

            return Json(RetailTypeSale);



        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult UpdatePricePJ(int PosId, decimal NewPrice)
        {
            var PosData=_SA_POSRepository.FindBy(a => a.Id == PosId && a.Invoiced == false && (a.Status == POSStatus.VentaCerrada || a.Status == POSStatus.VentaTerminada))
                             .FirstOrDefault();

            if (PosData == null)
                return Json(0);

            _SA_POS_LogRepository.Add(new SA_POS_Log()
            {
                SA_POSId_FK=PosId,
                OldValue = PosData.SA_POSCreditPayJoy.TotalAmount.ToString(),
                NewValue=NewPrice.ToString(),
                Created_Date=DateTime.Now,
                Created_User=CurrentUserId,
                TypeChageLog=Model.System.enums.Sales.POS.TypeChageLog.ChangePricePJ
            });

            PosData.SA_POSCreditPayJoy.TotalAmount = NewPrice;

            PosData.Total = NewPrice;
            var ToTalPayments= PosData.SA_POSPaymentsMethod.Where(a => a.RetailPaymentMethod.Code != "CREDITO").Sum(a => a.AmountMXN);

            var PaymentCredit = PosData.SA_POSPaymentsMethod.Where(a => a.RetailPaymentMethod.Code == "CREDITO")
                 .FirstOrDefault();

            PaymentCredit.Amount= PosData.Total - ToTalPayments;
            PaymentCredit.AmountMXN = PaymentCredit.Amount;

            var POSItems = PosData.SA_POSItems.First();
            POSItems.UnitPrice = NewPrice;
            POSItems.SubTotal = POSItems.UnitPrice*POSItems.Quantity;
            POSItems.Total = POSItems.UnitPrice;

            _SA_POSItemsRepository.Edit(POSItems);
            _SA_POSRepository.Edit(PosData);
            _SA_POSPaymentsMethodRepository.Edit(PaymentCredit);

            _unitOfWork.Commit();


            return Json(1);
        }
        #endregion

        #region Private

        private List<POS_SpecialOffersVM> GetSpecialOffersBy(SpecialOfferItems ofertaItem, List<POSItemsVM> ItemsTOSaleO, int BranchOfficeId)
        {
            var ItemsTOSale = ItemsTOSaleO;

            var series = ItemsTOSale.Where(a => a.ItemSerie == true).ToList();

            var NoSeries = ItemsTOSale.Where(a => a.ItemSerie != true).ToList();
            var ItemsTOSaleProcessed = new List<POSItemsVM>();

            if (series.Any())
            {
                foreach (var item in series.GroupBy(a => a.ItemId))
                {
                    //ItemsTOSale.Add(new POSItemsVM()
                    ItemsTOSaleProcessed.Add(new POSItemsVM()
                    {
                        ItemId = item.Key,
                        Quantity = series.Where(a => a.ItemId == item.Key).Count(),
                    });
                }
            }

            if (NoSeries.Any())
                ItemsTOSaleProcessed.AddRange(NoSeries);

            List<int> ItemsId = ItemsTOSale.Where(a => a.ItemId != null).Select(a => a.ItemId.Value).Distinct().ToList();




            var Lst_ItemsGift = new List<POS_SpecialOffersVM>();
            var ItemsData = ofertaItem.Group_SpecialOffer.Group_SpecialOfferItems.Where(a => ItemsId.Contains(a.Cat_ItemId_FK)).ToList();

            if (ItemsData.Count > 0)
            {
                var ItemsBuscar = ItemsData.Select(a => a.Cat_ItemId_FK).ToList();
                var ItemsEncontrados = ItemsTOSaleProcessed.Where(a => ItemsBuscar.Contains(a.ItemId.Value));
                var QItemsToSale = ItemsEncontrados.Sum(a => a.Quantity);

                var itemsSerieLotIds = ItemsTOSaleO.Where(a => a.ItemSerie == true).Select(a => a.WHS_WarehouseLotItemId).ToList();

                if (ofertaItem.SpecialOffer_Quantity <= QItemsToSale)
                {
                    try
                    {
                        foreach (var gifts in ofertaItem.SpecialOfferItemsGift)
                        {
                            List<POSItemsVM> OfertaItem = new List<POSItemsVM>();

                            foreach (var giftItem in gifts.Group_SpecialOffer_Gift.Group_SpecialOfferItems)
                            {
                                var Existencia = giftItem.Article.WarehouseItem.Where(a => a.WHS_WarehouseId_FK == BranchOfficeId &&
                                                                                                                      a.Quantity > 0 && a.Active).ToList();
                                if (Existencia.Count > 0)
                                {
                                    int ItemId = giftItem.Cat_ItemId_FK;

                                    if (giftItem.Article.Serialized)
                                    {
                                        var WhsSeries = giftItem.Article.WarehouseItem.Where(a => a.WHS_WarehouseId_FK == BranchOfficeId).ToList();

                                        if (WhsSeries != null)
                                        {
                                            foreach (var serieW in WhsSeries)
                                            {
                                                var serieLots = serieW.Warehouse_Lot.Where(a => a.Warehouse_LotItem.Any(b => b.Quantity > 0 && b.Finished == false)).ToList();
                                                foreach (var serieLot in serieLots)
                                                {

                                                    foreach (var serie in serieLot.Warehouse_LotItem.Where(a => a.Quantity > 0 && !a.Finished).ToList())
                                                    {

                                                        if (itemsSerieLotIds.Contains(serie.Id))
                                                            continue;

                                                        OfertaItem.Add(new POSItemsVM()
                                                        {
                                                            ItemId = ItemId,
                                                            ItemDescription = serie.ArticleFullName,
                                                            WHS_WarehouseItemId = serie.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                                            WHS_WarehouseLotItemId = serie.Id,
                                                            Avalaible = 1,
                                                            ItemSerie = giftItem.Article.Serialized,
                                                        });

                                                    }
                                                }
                                            }
                                        }

                                    }
                                    else
                                    {



                                        int WHS_WarehouseItemId = Existencia.FirstOrDefault().Id;
                                        OfertaItem.Add(new POSItemsVM()
                                        {
                                            ItemId = ItemId,
                                            ItemDescription = giftItem.Article.GetFullName_POS,
                                            WHS_WarehouseItemId = WHS_WarehouseItemId,
                                            Avalaible = (int)Existencia.Sum(a => a.Quantity),
                                            ItemSerie = giftItem.Article.Serialized,
                                        });

                                    }
                                }


                            }

                            var Quantity = Convert.ToInt32(Math.Floor(((QItemsToSale / ofertaItem.SpecialOffer_Quantity) * gifts.Gift_Quantity) ?? 0m));
                            Lst_ItemsGift.Add(new POS_SpecialOffersVM()
                            {
                                SpecialGiftOferrId = gifts.Cat_GroupGiftId_Fk,
                                SpecialOfferId = gifts.SpecialOfferItems.Cat_GroupSpecialOfferId_FK,
                                NameSpecialOffer = gifts.SpecialOfferItems.Group_SpecialOffer.Name,
                                Quantity = Quantity,
                                Items = OfertaItem
                            });
                        }


                    }
                    catch (Exception e)
                    {

                        throw;
                    }
                }


            }

            return Lst_ItemsGift;
        }

        private void GetViewBags()
        {
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
      
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro") || User.IsInRole("POS_Admin");


            if (User.IsInRole("POS_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;


            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;

            if (SalesWithin_Soriana)
                ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro,IsRol_Pos_Admin_Retiro, true);
            else
            {
                if (BranchOfficeId != null)
                    ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, false);
                else
                    ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, null);
                
            }


            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, CompanyData.CompanySystemAlteration.Branch);

            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            ViewBag.Countries = _IComboBox.GetCountry(true);
            ViewBag.TPVs = _IComboBox.GetTPvsByBranchId(CurrentCompanyId, CurrentUserWarehouseId);
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Sales", "POS");
            ViewBag.PercentPayLayaway = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId)?.CompanyConfigPOS.DownPaymentPercentage;


            ////para controlar en modal de negados
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Clasification = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Clasification4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);

            ViewBag.MontoMaximoSemanalPayJoy = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId)?.CompanyConfigPOS.MaximumPaymentAmount_PayJoy;
            ViewBag.RetailPayWeekly = _IComboBox.GetRetailPayWeekly(CurrentCompanyId, true);
            ViewBag.ReasonForCancellation = Enumerable.Empty<SelectListItem>();


            ViewBag.TimeFinanciamieto = CbmTimeFinanciamieto;

            ViewBag.DiasSemana = Utilities.WeekDays((int)DateTime.Now.DayOfWeek);  // Créditos

            ViewBag.Label_String = CompanyData.CompanyConfigPOS.Label_Sale;
            ViewBag.IsPrice_Fijo = CompanyData.CompanyConfigPOS.IsPrice_Fijo;

            ViewBag.ReasonForRetiros = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Retiro, true);
            ViewBag.TypePOS = CompanyData.CompanySystemAlteration.POSType;

            ViewBag.SendCupon_WhatsApp = CompanyData.CompanyConfigPOS.SendCupon_WhatsApp;
            ViewBag.CompanyId = CurrentCompanyId;
            

            if (User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.IsPrice_Fijo = false;
            }
           


        }

        private int NewProspect(POSVM vm, string ProspectName,
            string PhoneNumber, string Email, string LastName, string MothersLastName, string Street, string Outdoor, string PostalCode, string Colony, int? Cat_CityId,
            CustomerBillToVM CustomerBillToVM, int? SAT_UseOfCfdiId, int? SAT_TaxRegimeId, int? SAT_PaymentMethodId, int? SAT_WayToPayId)
        {

            //if (CustomerBillToVM == null)
            //    _ProspectVM.CustomerBillTo = new ViewModels.Catalog.CustomerBillToVM();

            ProspectVM prospectVM = new ProspectVM(vm, vm.POSInvoiceDataVM?.CustomerBillToVM?.RFC)
            {
                Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString(),
                Name = ProspectName + " " + LastName + " " + MothersLastName,
                Contact_Name = ProspectName + " " + LastName + " " + MothersLastName,
                PhoneNumber = PhoneNumber,
                Email = Email,
                Street = Street,
                OutdoorNumber = Outdoor,
                PostalCode = PostalCode,
                Colony = Colony,
                Cat_CityId = Cat_CityId,
                CustomerBillTo = CustomerBillToVM,
                Cat_SAT_UseCFDIId = SAT_UseOfCfdiId,
                SAT_TaxRegimeId = SAT_TaxRegimeId,
                Cat_SAT_WayToPayId = SAT_WayToPayId,
                Cat_SAT_PaymentMethodId = SAT_PaymentMethodId,





            };


            Customer NewProspect = new Customer();
            NewProspect.UpdateProspect(prospectVM, CurrentUserId, true, CurrentCompanyId, false);
            _CustomerRepository.Add(NewProspect);
            _unitOfWork.Commit();

            return NewProspect.Id;
        }

        private void NewInvoice(int PosId)
        {
            try
            {
                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == PosId && a.RequireInvoice && !a.Invoiced);

                if (POS_Data == null)
                    return;

                if (POS_Data.Warehouse.ValueTaxes == null)
                {
                    POS_Data.ErrorInvoiced = true;
                    POS_Data.ErrorInvoiceDescription = "Almacen no tiene asignado tasa de IVA, favor de contactar a administracion";
                    _SA_POSRepository.Edit(POS_Data);
                    _unitOfWork.Commit();
                    return;
                }

                ResponseStamped _ResponseStamp = new ResponseStamped();
                int? NewInvoiceId = null;


                decimal ImpuestoIva = POS_Data.Warehouse.ValueTaxes.Value;
                InvoiceVM cfdiVM = new InvoiceVM
                {

                    CustomerId = POS_Data.Cat_ProspectId_FK,
                    Cat_CurrencyId = 1,//MXN
                    ExchangeRate = 1,
                    Retention = false,
                    Discount = false,
                    ZeroRate = false,
                    //Cat_PaymentTermsId = POS_Data.Prospect.Cat_PaymentTermsId_FK,
                    Cat_SAT_UseCFDIId = POS_Data.Prospect.Cat_SAT_UseCFDIId_FK,
                    Cat_SAT_WayToPayId = POS_Data.Prospect.Cat_SAT_WayToPayId_FK,
                    Cat_SAT_PaymentMethodId = POS_Data.Prospect.Cat_SAT_PaymentMethodId_FK,
                    IVA = ImpuestoIva,
                    WithIVA = true,
                    CfdiVersion = CurrentCfdiVersion,


                };
                int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                cfdiVM.Folio = Folio;
                List<InvoiceItemVM> items = new List<InvoiceItemVM>();


                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    foreach (var item in POS_Data.SA_POSItems)
                    {
                        decimal Impuesto = (ImpuestoIva * item.SubTotal) / 100;

                        var InvoiceItem = new InvoiceItemVM()
                        {

                            PosItemId = item.Id,
                            QuantityToBeSupplied = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            AverageCost = item.UnitPrice,
                            ArticleId = item.Cat_ItemId_FK,
                            Importe = item.Total,/// (item.SubTotal - Impuesto),
                            Impuesto = 0,
                            IVA = ImpuestoIva,
                        };

                        items.Add(InvoiceItem);
                    }

                    cfdiVM.Lst_items = items;

                    CFDI_Invoice NewInvoice = new CFDI_Invoice();
                    NewInvoice.NewInvoice(cfdiVM, CurrentUserId, CurrentCompanyId);
                    NewInvoice.InvoiceStatusId_FK = 5;//Pagada
                    #region AddTax
                    var ValueTaxes = POS_Data.Warehouse.ValueTaxes;
                    foreach (var Itema in NewInvoice.CFDI_InvoiceItem)
                    {
                        Itema.CFDI_InvoiceItemTaxes.Add(
                                new CFDI_InvoiceItemTaxes
                                {
                                    ValueTaxesId_FK = POS_Data.Warehouse.ValueTaxesId_Fk.Value,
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
                    //POS_Data.Invoiced = true;
                    //_SA_POSRepository.Edit(POS_Data);

                    _unitOfWork.Commit();


                    _ResponseStamp = _IStampedServices.StampedInvoice(NewInvoice.Id, CurrentAppPruduction);

                    if (!_ResponseStamp.Error)
                    {
                        NewInvoiceId = NewInvoice.Id;
                        scope.Complete();
                    }
                }

                if (NewInvoiceId != null)
                {
                    SA_POSInvoice NewPosInvoice = new SA_POSInvoice()
                    {
                        SA_POSId_FK = PosId,
                        InvoiceId_FK = NewInvoiceId.Value,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                    };

                    var Pos = _SA_POSRepository.GetSingle(a => a.Id == PosId);
                    Pos.ErrorInvoiced = false;
                    Pos.ErrorInvoiceDescription = "";
                    Pos.Invoiced = true;
                    _SA_POSRepository.Edit(Pos);

                    _SA_POSInvoice.Add(NewPosInvoice);
                    _unitOfWork.Commit();



                    var Invoice = _InvoiceRepository.GetSingle(a => a.Id == NewInvoiceId);

                    if (Invoice != null)
                    {




                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));


                        string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                        if (uuid != "")
                        {
                            Invoice.UUID = uuid;
                            _unitOfWork.Commit();
                        }
                    }

                    _IPolicyService.CreatePolicy(100, NewInvoiceId.Value,CurrentCompanyId);
                }
                else
                {
                    var POSData = _SA_POSRepository.GetSingle(a => a.Id == PosId);
                    if (POSData != null)
                    {
                        POSData.ErrorInvoiced = true;
                        POSData.ErrorInvoiceDescription = _ResponseStamp.Msj;
                        _SA_POSRepository.Edit(POSData);
                        _unitOfWork.Commit();
                    }
                }

            }
            catch (Exception e)
            {
                var POSData = _SA_POSRepository.GetSingle(a => a.Id == PosId);
                if (POSData != null)
                {
                    POSData.ErrorInvoiced = true;
                    POSData.ErrorInvoiceDescription = string.Format("{0}, {1}", Resource.AnUnexpectedError, e.Message);
                    _SA_POSRepository.Edit(POSData);
                    _unitOfWork.Commit();
                }

            }

        }

        private void NewCreditNote(int ReturnorCancelPosId, decimal? Ammount = null)
        {
            var PosData = _SA_POSRepository.GetSingle(a => a.Id == ReturnorCancelPosId && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (PosData == null)
                return;

            if (PosData.POS_Origin == null || !PosData.POS_Origin.Invoiced)
                return;

            int? NewCalcelId = null;


            // 2026-02-25
            // Si ReturnorCancelPosId existe en CreSA_POS_Credito
            // la nota de crédito debe ser manejada por Crédito Total
            var rel = _CreSA_POS_CreditoRepository.GetSingle(a => a.SA_POSId == ReturnorCancelPosId);
            if (rel != null)
                return;

            var ZeroRate = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.ZeroRate;
            CFDI_Invoice NewCreditNoteReturn = new CFDI_Invoice();
            CreditNoteReturnVM vmCN = new CreditNoteReturnVM
            {
                Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId),
                CustomerId = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.Cat_CustomerId_FK,//PosData.Cat_ProspectId_FK,
                CurrencyId = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.Cat_CurrencyId_FK ?? 0,//MXN
                ExchangeRate = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.ExchangeRate,
                IVA = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.IVA,//PosData.Warehouse.ValueTaxes.Value,
                WayToPayId = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.Cat_SAT_WayToPayId_FK,
                PaymentMethodId = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.Cat_SAT_PaymentMethodId_FK,
                ZeroRate = ZeroRate,
            };

            vmCN.ListItems = new List<CreditNoteReturnItemsVM>();

            PosData.SA_POSItems.ToList()
                               .ForEach(item => vmCN.ListItems.Add(new CreditNoteReturnItemsVM()
                               {
                                   Amount = item.Quantity,
                                   UnitPrice = item.UnitPrice,
                                   AverageCost = item.UnitPrice,
                                   ArticleId = item.Cat_ItemId_FK,
                                   ZeroRate = ZeroRate
                               }));



            var response = new ResponseStamped();

            using (TransactionScope scope = new TransactionScope())
            {

                NewCreditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;

                NewCreditNoteReturn.NewCreditNoteReturn(vmCN, CurrentUserId);


                #region AddTax
                Model.ValueTaxes ValueTaxes = null;

                if (PosData.POS_Origin.RequireInvoice)
                    ValueTaxes = PosData.Warehouse.ValueTaxes;
                else
                {
                    ValueTaxes = _ValueTaxesRepository.GetSingle(a => a.TaxClassId_FK == (int)eClassTaxes.Trasladado &&
                                                                 a.TaxesId_FK == (int)eTaxes.IVA &&
                                                                 a.Active &&
                                                                 a.Value == vmCN.IVA.Value);
                    //PosData.POS_Origin?.SA_POSInvoice.CFDI_Invoice.CFDI_InvoiceItem.First().CFDI_InvoiceItemTaxes.First();

                }


                //var ValueTaxes = PosData.Warehouse.ValueTaxes;


                foreach (var Itema in NewCreditNoteReturn.CFDI_InvoiceItem)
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


                decimal Total = Ammount == null ? PosData.Total : Ammount.Value;

                NewCreditNoteReturn.ToPay = Total; //data.ToPay;
                NewCreditNoteReturn.Total = Total;
                NewCreditNoteReturn.SubTotal = Total;
                NewCreditNoteReturn.Cat_CompanyId_FK = CurrentCompanyId;
                //NewCreditNoteReturn.Cat_PaymentTermsId_FK = 1002; ///vm.Cat_PaymentTermsId.Value; hay que quitar 
                //creditNoteReturn.Observations = Observations;
                //creditNoteReturn.Cat_CustomerShipToId_FK = data.CFDI_InvoiceItem.Select(a => a.PickingListItem.SaleItem.Sale.CustomerShipTo.TypeOperationId).FirstOrDefault();
                NewCreditNoteReturn.CurrentCfdiVersion = CurrentCfdiVersion;


                CFDI_InvoiceRelation InvoiceRelation = new CFDI_InvoiceRelation
                {
                    InvoiceId_OR = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.Id,
                    InvoiceId_AP = PosData.POS_Origin?.SA_POSInvoice?.CFDI_Invoice.Id,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Amount = NewCreditNoteReturn.Total
                };

                NewCreditNoteReturn.InvoiceRelationNC.Add(InvoiceRelation);
                NewCreditNoteReturn.ToPay = 0;
                NewCreditNoteReturn.InvoiceStatusId_FK = 7;//Aplicado

                if (NewCreditNoteReturn.SA_POSInvoice == null)
                    NewCreditNoteReturn.SA_POSInvoice = new List<SA_POSInvoice>();

                NewCreditNoteReturn.SA_POSInvoice.Add(new SA_POSInvoice {
                    SA_POSId_FK = ReturnorCancelPosId,
                    ///InvoiceId_FK = NewCalcelId.Value,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                });
                _InvoiceRepository.Add(NewCreditNoteReturn);


                _unitOfWork.Commit();




                response = _IStampedServices.StampedCreditNote(NewCreditNoteReturn.Id, CurrentAppPruduction);

                if (!response.Error)
                {
                    NewCalcelId = NewCreditNoteReturn.Id;
                    scope.Complete();
                }

                //ModelState.AddModelError("", response.Msj);
            }

            if (response.Error)
            {
                var _PosData = _SA_POSRepository.GetSingle(a => a.Id == ReturnorCancelPosId && a.Cat_CompanyId_FK == CurrentCompanyId);
                _PosData.ErrorInvoiced = true;
                _PosData.ErrorInvoiceDescription = response.Msj;
                _SA_POSRepository.Edit(_PosData);
                _unitOfWork.Commit();
            }
            else
            {
                //SA_POSInvoice NewPosInvoice = new SA_POSInvoice()
                //{
                //    SA_POSId_FK = ReturnorCancelPosId,
                //    InvoiceId_FK = NewCalcelId.Value,
                //    Created_Date = DateTime.Now,
                //    Created_User = CurrentUserId,
                //};

                var Pos = _SA_POSRepository.GetSingle(a => a.Id == ReturnorCancelPosId);
                Pos.ErrorInvoiced = false;
                Pos.ErrorInvoiceDescription = "";
                Pos.Invoiced = true;
                _SA_POSRepository.Edit(Pos);

                //_SA_POSInvoice.Add(NewPosInvoice);
                _unitOfWork.Commit();


                ////********************************
                /////poliza aqui
                ///////********************************

                var CreditNote = _InvoiceRepository.GetSingle(a => a.Id == NewCalcelId);
                if (CreditNote != null)
                    _IPolicyService.CreatePolicy(110, CreditNote.Id, CurrentCompanyId);


            }






        }

        private void GetInsaurce(decimal Price)
        {
            var data = _InsaurceRespository.FindBy(x => x.RangePrice1 <= Price && Price <= x.RangePrice2).FirstOrDefault();
        }

        public ActionResult GetSeguro(decimal price, int TimeFinaciamiento)
        {
            var options = GetSegurosOptions(price, TimeFinaciamiento);

            return Json(options, JsonRequestBehavior.AllowGet);
        }

        private IEnumerable<SelectListItem> GetSegurosOptions(decimal price, int TimeFinaciamiento)
        {
            // Buscar los datos de seguro según el rango de precios
            var data = _InsaurceRespository.FindBy(x => x.RangePrice1 <= price && price <= x.RangePrice2)
                                            .FirstOrDefault();

            if (data == null)
            {
                return Enumerable.Empty<SelectListItem>();
            }

            var options = new List<SelectListItem>();


            decimal month = 0;
            decimal week = 0;
            int weekQuantity = 0;
            int monthQuantity = 0;

            if (TimeFinaciamiento == 1)
            {
                monthQuantity = 12;
                month = data.PayYear / 12;
                weekQuantity = 52;
                week = data.PayWeek;
            }
            else if (TimeFinaciamiento == 9)
            {
                monthQuantity = 9;
                month = data.PayYear / 9;
                weekQuantity = 36;
                week = data.PayYear / weekQuantity;
            }
            else if (TimeFinaciamiento == 6)
            {
                monthQuantity = 6;
                month = data.PayYear / 6;
                weekQuantity = 24;
                week = data.PayYear / weekQuantity;
            }
            else
            {
                return Enumerable.Empty<SelectListItem>();
            }


            options.Add(new SelectListItem { Text = "PAGO DE CONTADO " + data.PayYear.ToString("N2"), Value = data.PayYear.ToString("N2") });
            options.Add(new SelectListItem { Text = $"{monthQuantity} PAGOS MENSUALES " + month.ToString("N2"), Value = week.ToString("N2") });
            options.Add(new SelectListItem { Text = $"{weekQuantity} PAGOS SEMANALES " + week.ToString("N2"), Value = week.ToString("N2") });

            return options;
        }

        private IEnumerable<SelectListItem> CbmTimeFinanciamieto
        {
            get
            {
                yield return new SelectListItem { Text = "1 año", Value = "1" };
                yield return new SelectListItem { Text = "9 Meses", Value = "9" };
                yield return new SelectListItem { Text = "6 meses", Value = "6" };
            }
        }

        [OutputCache(Duration = 600, VaryByParam = "BranchOfficeId;CustomerId;ItemsTOSale;", Location = OutputCacheLocation.Client)]
        private List<POS_SpecialOffersVM> _GetSpecialOffers(int BranchOfficeId, int CustomerId, List<POSItemsVM> ItemsTOSale)
        {
            var Lst_ItemsGift = new List<POS_SpecialOffersVM>();

            try
            {
                DateTime EndDate = DateTime.Now;

                var CurrentSpecialOffers = _SpecialOfferRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Active &&
                                                                       //a.DateStart>=EndDate && a.DateEnd< DbFunctions.AddDays(EndDate, 1) &&
                                                                       a.DateStart < EndDate &&
                                                                       a.DateEnd > EndDate &&
                                                                       a.SpecialOfferDays.Any(b => b.Day == EndDate.DayOfWeek)
                                                                       ).ToList();

                var Branch = _WarehouseRepository.GetSingle(a => a.Id == BranchOfficeId & a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Branch == null)
                    goto retunrItems;

                var CustomerOffers = CurrentSpecialOffers.Where(a => a.SpecialOfferSpecificCustomers.Any(b => b.Cat_CustomerId_FK == CustomerId &&
                                                                                                              b.Customer.Active &&
                                                                                                              //b.Customer.IsProspect == false
                                                                                                              b.Customer.TypeCustomer == TypeCustomer.Customer
                                                                                                              )).ToList();



                if (CustomerOffers == null || CustomerOffers.Count() == 0)
                    goto OfferByWarehouse;


                if (CustomerOffers.Any(a => a.SpecialOfferSpecificWarehouses.Any()))
                    CustomerOffers = CustomerOffers.Where(a => a.SpecialOfferSpecificWarehouses.Any(b => b.WHS_WarehouseId_FK == BranchOfficeId)).ToList();




                foreach (var offer in CustomerOffers)
                {
                    var OfertaUsuario = offer.SpecialOfferItems.Where(a => a.Group_SpecialOffer.IsItAGiftGroup == false).ToList();
                    if (OfertaUsuario.Any())
                    {

                        var OfertaItems = OfertaUsuario.Where(a => a.SpecialOffer.SpecialOfferDays.Any(b => b.Day == EndDate.DayOfWeek)).ToList();
                        foreach (var ofertaItem in OfertaItems)
                        {
                            //var ItemsData = ofertaItem.Group_SpecialOffer.Group_SpecialOfferItems.Where(a => ItemsId.Contains(a.Cat_ItemId_FK)).ToList();

                            var AnyOffer = GetSpecialOffersBy(ofertaItem, ItemsTOSale, BranchOfficeId);
                            if (AnyOffer.Count > 0)
                                Lst_ItemsGift.AddRange(AnyOffer);
                        }
                    }
                }
                if (Lst_ItemsGift.Count() > 0 && Lst_ItemsGift.Any(a => a.Items.Count() > 0))
                    goto retunrItems;

                OfferByWarehouse:
                var specialOffersWarehouse = CurrentSpecialOffers.Where(a => a.SpecialOfferSpecificWarehouses.Any(b => b.WHS_WarehouseId_FK == BranchOfficeId) && a.SpecialOfferSpecificCustomers.Count == 0).ToList();


                if (specialOffersWarehouse == null || !specialOffersWarehouse.Any())
                    goto GeneralOffers;




                foreach (var offer in specialOffersWarehouse.Where(a => a.SpecialOfferDays.Any(b => b.Day == EndDate.DayOfWeek)))
                {
                    var OfertaPorAlmacen = offer.SpecialOfferItems.Where(a => a.Group_SpecialOffer.IsItAGiftGroup == false);

                    if (OfertaPorAlmacen.Any())
                    {
                        foreach (var ofertaItem in OfertaPorAlmacen)
                        {
                            var AnyOffer = GetSpecialOffersBy(ofertaItem, ItemsTOSale, BranchOfficeId);
                            if (AnyOffer.Count > 0)
                            {
                                Lst_ItemsGift.AddRange(AnyOffer);
                            }


                        }
                    }


                }


                if (Lst_ItemsGift.Count() > 0 && Lst_ItemsGift.Any(a => a.Items.Count() > 0))
                    goto retunrItems;
                // return PartialView("pvSpecialOfferTBody", Lst_ItemsGift);



                GeneralOffers:
                var OfferGral = CurrentSpecialOffers.Where(a => !a.SpecialOfferSpecificWarehouses.Any() && !a.SpecialOfferSpecificCustomers.Any());
                //_SpecialOfferRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active &&
                //                                                                        a.DateStart < EndDate &&
                //                                                                        a.DateEnd > EndDate).ToList();
                if (OfferGral == null || !OfferGral.Any())
                    goto retunrItems;


                //return Json(1);

                foreach (var offer in OfferGral.Where(a => a.SpecialOfferDays.Any(b => b.Day == EndDate.DayOfWeek)))
                {
                    var OfertaGral = offer.SpecialOfferItems.Where(a => a.Group_SpecialOffer.IsItAGiftGroup == false);

                    if (OfertaGral.Any())
                    {
                        foreach (var ofertaItem in OfertaGral)
                        {
                            var AnyOffer = GetSpecialOffersBy(ofertaItem, ItemsTOSale, BranchOfficeId);
                            if (AnyOffer.Count > 0)
                            {
                                Lst_ItemsGift.AddRange(AnyOffer);
                            }
                        }
                    }


                }

                if (!Lst_ItemsGift.Any())
                    goto retunrItems;

                //    return Lst_ItemsGift;
                //    //return Json(1);


                if (!Lst_ItemsGift.Any(a => a.Items.Count() > 0))
                    goto retunrItems;



            }
            catch
            {


            }
        retunrItems:
            return Lst_ItemsGift;



        }
        private IEnumerable<SelectListItem> CbmSatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Ticket, Value = "1" };
                yield return new SelectListItem { Text = Resource.CapturingInvoiceData, Value = "2" };
                yield return new SelectListItem { Text = Resource.CapturingEvidence, Value = "3" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Sale, Resource.Finished), Value = "4" };
                yield return new SelectListItem { Text = Resource.Invoiced, Value = "5" };
                yield return new SelectListItem { Text = Resource.PartialCanceled, Value = "6" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "7" };
                yield return new SelectListItem { Text = Resource.Working, Value = "8" };
                yield return new SelectListItem { Text = Resource.Layaway, Value = "9" };
                yield return new SelectListItem { Text = Resource.WaitingForPayment, Value = "12" };
                yield return new SelectListItem { Text = "Venta no procesada", Value = "14" };
                yield return new SelectListItem { Text = "Recolección pendiente", Value = "15" };

            }
        }

        private int GenerateCoupon(FinancialCompanies financialCompanies, int BranchOfficeId, int CustomerId, bool DiscountOrCoupon, decimal DownPaymentAmount,List<POSItemsVM> posItems, int? PosOriginCoupon = null)//Discount=true
        {
            int Reintento = 0;
            int NextC;
            decimal ValueCoupon = 0;


            var discounts = DiscountAndPromotionByFinancial(financialCompanies, DownPaymentAmount, BranchOfficeId, CustomerId, posItems);

            if (discounts == null)
                return -1;


            
           


            if (DiscountOrCoupon)
                ValueCoupon = (discounts.PercentageDiscount / 100) * DownPaymentAmount;
            else
                ValueCoupon = discounts.Coupon;





            reintento:
            try
            {
                Reintento++;
                Coupons NewCoupon = new Coupons();
                NextC= _CouponsRepository.NextCoupon(CurrentCompanyId);
                //NextC = CouponsExtensions.NextCoupon();
                NewCoupon.NewCoupon(NextC, ValueCoupon, DateTime.Now, DateTime.Now, CurrentCompanyId, CurrentUserId, PosOriginCoupon);
                NewCoupon.Discount = DiscountOrCoupon;

                _CouponsRepository.Add(NewCoupon);
                _unitOfWork.Commit();

                return NewCoupon.Id;
            }
            catch
            {
                if (Reintento < 4)
                    goto reintento;
                else
                    return -1;
            }
        }

        private POS_CreditoTotalVM CheckCT(string CT)
        {
            POS_CreditoTotalVM result = null;
            if (!string.IsNullOrEmpty(CT))
            {
                var CreditoId = _sqids.Decode(CT)[0];
                var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null) {
                    if (credito.RetailTypeSaleId_FK != null)
                    {
                        result = Helpers.Credit.CreditPOSHelper.GetCreditoTotal(CreditoId);
                        if (result != null)
                        {
                            int RetailTypeSaleId_FK = Helpers.Credit.CreditParams.ParamValueInteger("ParametrosGenerales", "TipoVentaSoriana");
                            result.SalesWithin_Soriana = Convert.ToInt32(credito.RetailTypeSaleId_FK) == RetailTypeSaleId_FK;
                        }
                    }
                }
            }
            return result;
        }

        private bool ProcessClubPagoPO(int PoId)
        {


            var PoData = _SA_POSRepository.FindBy(a => a.Id == PoId &&
                                                          a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                          a.Status == POSStatus.EsperandoPago)
                                            .Include(a=>a.Warehouse)
                                            .Include(a => a.Customer)
                                            .Include(a => a.SA_POSItems)
                                            .Include(a => a.SA_POSPaymentsMethod)
                                            .Include(a => a.Prospect)
                                            .Include(a=>a.SA_POSCreditPayJoy)
                                            .Include(a=>a.RetailTypeSale)
                                            .FirstOrDefault();



            if (PoData == null)
                return false;




            DateTime CurrentDate = PoData.Created_Date;

            var Items = PoData.SA_POSItems.Select(a => a.Article.GetFullName_POS).ToList();

            var ClubPagoData = PoData.SA_POSPaymentsMethod.Where(a => a.ItsClubPago).FirstOrDefault();


            string CustomerName = "", CustromerEmail = "";

            if (PoData.Prospect == null)
            {
                CustomerName = PoData.Customer.Name;
                CustromerEmail = "";
            }
            else
            {
                CustomerName = PoData.Prospect.Name;
                CustromerEmail = PoData.Prospect.Email;
            }

            ///soriana nueva estrcura de datos
            string sorianaId = PoData.Warehouse.SorianaID;
            decimal total = (int)PoData.SA_POSItems.Sum(a => a.Total);
            string Imei = "";
            if (PoData.RetailTypeSale.FinancialCompanyData != null && PoData.SA_POSCreditPayJoy != null && !string.IsNullOrEmpty(PoData.SA_POSCreditPayJoy.IMEI))
                    Imei = PoData.SA_POSCreditPayJoy.IMEI.Substring(0, 6);
            else
            {
                Imei = PoData.Folio;
                if (Imei.Length > 7)
                    Imei = Imei.Substring(0, 6);
                else
                    Imei = Imei.PadLeft(6, '0');
            }

            StringBuilder sbAccount = new StringBuilder();
            sbAccount.Append(DateTime.Now.ToString("ddMMyy"));
            sbAccount.Append(sorianaId.PadLeft(4, '0'));
            sbAccount.Append(total.ToString().PadLeft(5,'0'));
            sbAccount.Append(Imei.PadLeft(7,'0'));


           string Account = sbAccount.ToString();

            var GenerateReferenceData = new Services.POSServices.Dtos.ClubPago.GenerateReferenceVM()
            {
               // Account = string.Format("{0}{1}", (PoData.SA_POSItems.Sum(a => a.Total) * 100).ToString().PadRight(10, '0'), PoData.Folio), //max 22 digitos
                Account= Account,
                Description = string.Join(",", Items),
                Amount = (int)(decimal.Round(ClubPagoData.AmountMXN, 2) * 100),
                CustomerName = CustomerName,
                CustomerEmail = CustromerEmail,
                ExpirationDate = new DateTime(CurrentDate.Year, CurrentDate.Month, CurrentDate.Day, 23, 30, 0)
            };

            Services.POSServices.Dtos.ClubPago.ReferenceDto _referencia = GetReferenciaClubPagoAsync(GenerateReferenceData);

            if (_referencia != null)
            {
                //PoData.Status = POSStatus.VentaNoProcesada;



                if (ClubPagoData.SA_POSPaymentsMethodExtraInfo == null)
                    ClubPagoData.SA_POSPaymentsMethodExtraInfo = new SA_POSPaymentsMethodExtraInfo();

                ClubPagoData.SA_POSPaymentsMethodExtraInfo.SA_POSPaymentsMethodId_FK = ClubPagoData.Id;
                ClubPagoData.SA_POSPaymentsMethodExtraInfo.Referencia = _referencia.Reference;
                ClubPagoData.SA_POSPaymentsMethodExtraInfo.Folio = (_referencia.Folio == null ? "" : _referencia.Folio.ToString());
                ClubPagoData.SA_POSPaymentsMethodExtraInfo.UrlBarcode = _referencia.BarCode;
                ClubPagoData.SA_POSPaymentsMethodExtraInfo.UrlPdf = _referencia.PayFormat;
                ClubPagoData.SA_POSPaymentsMethodExtraInfo.Created_Date = DateTime.Now;
                ClubPagoData.SA_POSPaymentsMethodExtraInfo.Created_User = CurrentUserId;

                _SA_POSPaymentsMethodRepository.Edit(ClubPagoData);
                _unitOfWork.Commit();
                return true;
            }
            else
                return false;



        }

        private Services.POSServices.Dtos.ClubPago.ReferenceDto GetReferenciaClubPagoAsync(Services.POSServices.Dtos.ClubPago.GenerateReferenceVM referenceVM)
        {
            var ApiData = _ConexionesAPIRepository.GetSingle(a => a.Code == "CLUB_PAGO" && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

            if (ApiData == null)
                return null;

            string token = _ClubPagoService.GetToken(ApiData.PublicKey, ApiData.PrivateKey, ApiData.Url, CurrentAppPruduction);

            if (string.IsNullOrEmpty(token))
                return null;

            return _ClubPagoService.GetPaymentReference(token, ApiData.Url, referenceVM, CurrentAppPruduction);

        }

        private void SetRetailTypeSaleForCreditoTotal(int RetailTypeSale)
        {
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSaleForSoriana(CurrentCompanyId, true, RetailTypeSale);
        }

        private PayJoy_Discount_TabVM DiscountAndPromotionByFinancial(FinancialCompanies Financial, decimal DownPaymentAmount, int BranchOfficeId, int CustomerId, List<POSItemsVM> ItemsTOSale)
        {
            var DiscountTabVM = new PayJoy_Discount_TabVM();
            IEnumerable<int> ItemsToSaleIds = null;

            if(ItemsTOSale!=null && ItemsTOSale.Any())
                ItemsToSaleIds= ItemsTOSale.Select(a => a.ItemId.Value).Distinct();

            List< Model.Article> ItemsData = null;
            List<int> ModelIds = new List<int>();
            if(ItemsToSaleIds!=null && ItemsToSaleIds.Any())
            {
               ItemsData = _ItemsRepository.FindBy(a => ItemsToSaleIds.Contains(a.Id))
                    .AsNoTracking()
                    .ToList();

               ModelIds= ItemsData.Where(a=>a.Cat_Classification_2Id_FK!=null)
                                  .Select(a => a.Cat_Classification_2Id_FK.Value)
                                  .Distinct()
                                  .ToList();
            }
           

         
            List<POS_SpecialOffersVM> LstSpecialOffers = new List<POS_SpecialOffersVM>();

            if (ItemsTOSale.Count > 0)
                LstSpecialOffers = _GetSpecialOffers(BranchOfficeId, CustomerId, ItemsTOSale);

            DiscountTabVM.AnyOfferActive = (LstSpecialOffers.Count() > 0 && LstSpecialOffers.Any(a => a.Items.Any(b => b.Avalaible > 0)));


            var _DiscountsByBranchOffice = _RDownPRangeFinancialRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                      a.Financial == Financial &&
                                                      a.Active &&
                                                      DownPaymentAmount >= a.Retail_DownPaymentRanges.Min &&
                                                      DownPaymentAmount <= a.Retail_DownPaymentRanges.Max &&
                                                      a.Retail_DownPRangeFinancialWhs.Any(b => b.WHS_WarehouseId_FK == BranchOfficeId)
                                                     ).ToList();
            if (_DiscountsByBranchOffice == null)
                goto _DiscountGral;

            ///validacion por sucursal
            if (_DiscountsByBranchOffice != null)
            {
                if (_DiscountsByBranchOffice.Any(a => a.Retail_DownPRangeFinancialModels.Any()) && ModelIds!=null  && ModelIds.Any())
                {
                   var _DiscountByBranchOfficeModels = _DiscountsByBranchOffice.Where(a => a.Retail_DownPRangeFinancialModels
                                                                        .Any(b => ModelIds.Contains(b.Cat_ModelId_FK)));

                    foreach(var _DiscountByBranchOfficeModel in _DiscountByBranchOfficeModels)
                    {
                        if (_DiscountByBranchOfficeModel.DateStart != null)
                        {

                            if (_DiscountByBranchOfficeModel.DateStart.Value.Date > DateTime.Now.Date)
                                continue;

                        }

                        if (_DiscountByBranchOfficeModel.DateEnd != null)
                        {
                            if (_DiscountByBranchOfficeModel.DateEnd.Value.Date < DateTime.Now.Date)
                                continue;
                        }



                        DiscountTabVM.DiscountPercentage_Amount = _DiscountByBranchOfficeModel.DiscountPercentage_Amount;
                        DiscountTabVM.PercentageDiscount = _DiscountByBranchOfficeModel.PercentageDiscount ?? 0;
                        DiscountTabVM.Coupon = _DiscountByBranchOfficeModel.Coupon ?? 0;

                        goto _return;
                    }

                }


              
                    var _DiscountByBranchOffice = _DiscountsByBranchOffice.Where(a => !a.Retail_DownPRangeFinancialModels.Any()).FirstOrDefault();
                if (_DiscountByBranchOffice != null)
                {
                    if (_DiscountByBranchOffice.DateStart != null)
                    {
                        if (_DiscountByBranchOffice.DateStart.Value.Date > DateTime.Now.Date)
                            return DiscountTabVM;
                    }

                    if (_DiscountByBranchOffice.DateEnd != null)
                    {//01/04/2025<01/04/2025
                        if (_DiscountByBranchOffice.DateEnd.Value.Date < DateTime.Now.Date)
                            return DiscountTabVM;
                    }


                    DiscountTabVM.PercentageDiscount = _DiscountByBranchOffice.PercentageDiscount ?? 0;
                    DiscountTabVM.Coupon = _DiscountByBranchOffice.Coupon ?? 0;
                    DiscountTabVM.DiscountPercentage_Amount = _DiscountByBranchOffice.DiscountPercentage_Amount;
                    goto _return;

                }

                

              
            }


        _DiscountGral:

            var _Discounts = _RDownPRangeFinancialRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Financial == Financial &&
                                                                a.Active &&
                                                                DownPaymentAmount >= a.Retail_DownPaymentRanges.Min &&
                                                                DownPaymentAmount <= a.Retail_DownPaymentRanges.Max &&
                                                                !a.Retail_DownPRangeFinancialWhs.Any()
                                                                ).AsNoTracking()
                                                               .ToList();

            if (_Discounts.Any(a => a.Retail_DownPRangeFinancialModels.Any()))
            {
                var _DiscountByBranchOfficeModels = _Discounts.Where(a => a.Retail_DownPRangeFinancialModels
                                                                      .Any(b => ModelIds.Contains(b.Cat_ModelId_FK)));

                foreach (var _DiscountByBranchOfficeModel in _DiscountByBranchOfficeModels)
                {
                    if (_DiscountByBranchOfficeModel.DateStart != null)
                    {
                        if (_DiscountByBranchOfficeModel.DateStart.Value.Date > DateTime.Now.Date)
                            continue;
                    }


                    if (_DiscountByBranchOfficeModel.DateEnd != null)
                    {
                        if (_DiscountByBranchOfficeModel.DateEnd.Value.Date < DateTime.Now.Date)
                            continue;
                    }



                    DiscountTabVM.PercentageDiscount = _DiscountByBranchOfficeModel.PercentageDiscount ?? 0;
                    DiscountTabVM.Coupon = _DiscountByBranchOfficeModel.Coupon ?? 0;
                    DiscountTabVM.DiscountPercentage_Amount = _DiscountByBranchOfficeModel.DiscountPercentage_Amount;
                    goto _return;
                }


            }

            var Discounts = _Discounts.Where(a=>!a.Retail_DownPRangeFinancialModels.Any())
                                      .FirstOrDefault();

            if (Discounts == null)
                return DiscountTabVM;

            if (Discounts.DateStart != null)
            {
                if (Discounts.DateStart.Value.Date > DateTime.Now.Date)
                    return DiscountTabVM;
            }

            if (Discounts.DateEnd != null)
            {//01/04/2025<01/04/2025
                if (Discounts.DateEnd.Value.Date < DateTime.Now.Date)
                    return DiscountTabVM;
            }
            DiscountTabVM.DiscountPercentage_Amount = Discounts.DiscountPercentage_Amount;
            DiscountTabVM.PercentageDiscount = Discounts.PercentageDiscount ?? 0;
            DiscountTabVM.Coupon = Discounts.Coupon ?? 0;
            DiscountTabVM.DiscountId = Discounts.Id;

        _return:
            return DiscountTabVM;
        }
        #region PayJoy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Payjoy_FindCustomer(string Tag, string PhoneNumber, string Imei)
        {
            if (string.IsNullOrEmpty(Tag)  && string.IsNullOrEmpty(PhoneNumber) && string.IsNullOrEmpty(Imei))
                return Json(1);

            var DataConexion = _ConexionesAPIRepository.GetSingle(a => a.Code == "PAYJOY" && a.Active);

            if (DataConexion == null)
                return Json(0);


            var ConexionDataVM = new SellerCenterVM(DataConexion);
            var PlanPago = _PayJoyService.FindCustomer(ConexionDataVM.Url, ConexionDataVM.PrivateKey, Tag, PhoneNumber, Imei,CurrentUserWarehouseId,CurrentUserId);

            if (PlanPago == null || PlanPago.data==null)
                return Json(1);

            if (PlanPago.data.minimumPaymentAmount <= 0 && PlanPago.data.fullPayoffAmount > 0)
                PlanPago.data.minimumPaymentAmount = PlanPago.data.fullPayoffAmount;

            bool ExistTag = _RetailCustomerTagsRespository.CodeExists(PlanPago.data.deviceTag, null, CurrentCompanyId, false);



            if (!ExistTag)
            {
                RetailCustomerTags CustomerTag = new RetailCustomerTags();
                var customerId = _RetailTypeSaleRepository.GetSingle(a => a.Code == "MENUDEO" && 
                                                                          a.Cat_CompanyId_FK == CurrentCompanyId
                                                                    ).Cat_CustomerId_Fk;//para cargar siempre publico gral
                CustomerTag.NewTag(Tag, customerId.Value, false, CurrentUserId);
                _RetailCustomerTagsRespository.Add(CustomerTag);
                _unitOfWork.Commit();
            }

            return Json(PlanPago.data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Payjoy_GetPaymentRefenre(int WarehouseId,string Tag, decimal Amount, int? UserId=null)
        {
            var DataConexion = _ConexionesAPIRepository.GetConexionData("PAYJOY", CurrentCompanyId);
            var BranchData = _WarehouseRepository.FindBy(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
            if (DataConexion == null || BranchData==null)
                return Json(0);

            
            if (BranchData.WarehouseFinancial == null || !BranchData.WarehouseFinancial.Any(a=>a.Retail_FinancialKeys.Financial==FinancialCompanies.PayJoy))
                return Json(1);

            var CredentialData = BranchData.WarehouseFinancial.Where(a => a.Retail_FinancialKeys.Financial == FinancialCompanies.PayJoy).FirstOrDefault();
            int.TryParse(CredentialData.Retail_FinancialKeys.CredentialId, out int Credential);

            if (Credential == 0)
                return Json(2);
            
            var ConexionDataVM = new SellerCenterVM(DataConexion);

            int MerchantId = Credential;
            int SalesClerkId = -1;
            int UserIdToFind = UserId ?? CurrentUserId;

            var userData = _userRepository.GetSingle(a => a.Id == UserIdToFind);
            if(userData!=null && !string.IsNullOrEmpty(userData.SalesClerkId))
                   SalesClerkId= Convert.ToInt32(userData.SalesClerkId.Trim());
            else
                return Json(3);
            
            var PayReference = _PayJoyService.GenerateReference(ConexionDataVM.Url, ConexionDataVM.PrivateKey, MerchantId, SalesClerkId,Tag, Amount, CurrentUserWarehouseId, CurrentUserId);
            if (PayReference == null || PayReference.data==null)
                return Json(0);

            DateTimeOffset PaymentExpiration_Crudo = DateTimeOffset.FromUnixTimeSeconds(PayReference.data.paymentReferenceExpiration);
            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time"); // Example: Central Time
            DateTime PaymentExpiration = TimeZoneInfo.ConvertTime(PaymentExpiration_Crudo.DateTime, timeZone);

           var TagData= _RetailCustomerTagsRespository.FindBy(a => a.Tag == Tag && 
                                                                   a.IsTelcel == false && 
                                                                   a.Customer.Cat_CompanyId_FK == CurrentCompanyId
                                                                )
                                                      .AsNoTracking()
                                                      .FirstOrDefault();




            RetailCustomerTag_PaymentRenference NewPaymentR = new RetailCustomerTag_PaymentRenference
            {
                RetailCustomerTagsId_FK=TagData.Id,
                Amount = PayReference.data.amount,
                PaymentReference = PayReference.data.paymentReference,
                PaymentExpiration = PaymentExpiration,
                Created_Date = DateTime.Now,
                Created_User = CurrentUserId
            };

            _RetailCustomerTag_PaymentRenference.Add(NewPaymentR);
            _unitOfWork.Commit();


            return Json(new { PayJoy_PaymentReferenceId=NewPaymentR.Id });
        }
        private bool PayJoy_SavePay(int PosId, string PaymentReference, decimal Amount, int UserId)
        {
            try
            {
                var DataConexion = _ConexionesAPIRepository.GetConexionData("PAYJOY", CurrentCompanyId);

                if (DataConexion == null)
                    return false;
                var ConexionDataVM = new SellerCenterVM(DataConexion);

                var POSData = _SA_POSRepository.FindBy(a => a.Id == PosId).FirstOrDefault();

                var BranchData = POSData.Warehouse;



                if (BranchData.WarehouseFinancial == null || !BranchData.WarehouseFinancial.Any(a => a.Retail_FinancialKeys.Financial == FinancialCompanies.PayJoy))
                    return false;

                var CredentialData = BranchData.WarehouseFinancial.Where(a => a.Retail_FinancialKeys.Financial == FinancialCompanies.PayJoy).FirstOrDefault();
                int.TryParse(CredentialData.Retail_FinancialKeys.CredentialId, out int Credential);

                if (Credential == 0)
                    return false;

                int MerchantId = Credential;
                int SalesClerkId = -1;
                int UserIdToFind = UserId;

                var userData = _userRepository.GetSingle(a => a.Id == UserIdToFind);
                if (userData != null && !string.IsNullOrEmpty(userData.SalesClerkId))
                    SalesClerkId = Convert.ToInt32(userData.SalesClerkId.Trim());
                else
                    return false;


                var RecordData = _PayJoyService.PayReference(ConexionDataVM.Url, ConexionDataVM.PrivateKey, MerchantId, SalesClerkId, PaymentReference, Amount, CurrentUserWarehouseId, CurrentUserId);
                if (RecordData == null || RecordData.data == null)
                    return false;

                var POs_DataItem = _SA_POSItemsRepository.FindBy(a => a.SA_POSId_FK == PosId &&
                                                                  a.SA_POS.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                POs_DataItem.AuthorizationCode = RecordData.data.transactionId;
                POs_DataItem.Modified_Date = DateTime.Now;
                POs_DataItem.Modified_User = CurrentUserId;
                _SA_POSItemsRepository.Edit(POs_DataItem);
                _unitOfWork.Commit();
            }
            catch (Exception)
            {

                return false;
            }

            return true;
        }
        #endregion

        #region Credito Total
        private bool CT_RegisterPayment(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;

            try
            {
                var SA_POS = _SA_POSRepository.All.FirstOrDefault(a => a.Id == vm.SA_POSId);
                if (SA_POS != null)
                {
                    int CreditoId = Convert.ToInt32(vm.Folio);
                    var Credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                    var PagoId = _PagoService.RegistrarPago(CreditoId, SA_POS.Total, CanalPago.POS, UserId);
                    result = PagoId != 0;
                    if (result)
                    {
                        var CreSAPOSCredito = new Model.CreSA_POS_Credito
                        {
                            SA_POSId = SA_POS.Id,
                            CreditoId = CreditoId
                        };
                        _CreSA_POS_CreditoRepository.Add(CreSAPOSCredito);
                        if (Credito != null)
                        {
                            SA_POS.PendingPayment = Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado);
                            _SA_POSRepository.Edit(SA_POS);

                            // Verificar pago anticipado
                            if (Credito.VigenciaMontoPagoAutorizado != null)
                            {
                                // Eliminar vigencia de pago anticipado
                                Credito.VigenciaMontoPagoAutorizado = null;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId;
                                _CreCreditoRepository.Edit(Credito);
                                _unitOfWork.Commit();
                            }
                        }
                        _unitOfWork.Commit();

                        CT_RegisterPayTransaction(CreditoId, SA_POS.Id, PagoId);

                    }
                }
            }
            catch (Exception e)
            {
                result = false;
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterPayment");
            }

            return result;

        }

        private bool CT_RegisterCancelTransaction(int CreditId_FK, int SA_POSId_FK)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionCancelacionCTConVentaAsociada(CreditId_FK, SA_POSId_FK, CurrentUserId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterCancelTransaction");
                    }
                    if (!CurrentAppPruduction)
                    {
                        if (PrivateGetSaleInvoiceForCredit(CreditId_FK) > 0)
                        {
                            // Generar nota de crédito por cancelación
                            _CreditInvoiceService.GenerarTransaccionNotaCreditoCT(CreditId_FK, CurrentUserWarehouseId, TipoOperacionConvenioComisiones.NotaCreditoCancelacion, CurrentUserId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterCancelTransaction");
                }
            }

            return result;
        }

        private bool CT_RegisterReturnTransaction(int CreditId_FK, int SA_POSId_FK)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionDevolucionCTConVentaAsociada(CreditId_FK, SA_POSId_FK, CurrentUserId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterReturnTransaction");
                    }
                    if (!CurrentAppPruduction)
                    {
                        if (PrivateGetSaleInvoiceForCredit(CreditId_FK) > 0)
                        {
                            // Generar nota de crédito por devolución
                            _CreditInvoiceService.GenerarTransaccionNotaCreditoCT(CreditId_FK, CurrentUserWarehouseId, TipoOperacionConvenioComisiones.NotaCreditoDevolucion, CurrentUserId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterCancelTransaction");
                }
            }

            return result;
        }

        private bool CT_RegisterSwapTransaction(int CreditId_FK, int SA_POSId_FK)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionSwapCT(CreditId_FK, SA_POSId_FK, CurrentUserId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterPayTransaction");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterCancelTransaction");
                }
            }

            return result;
        }

        private bool CT_RegisterPayTransaction(int CreditId_FK, int SA_POSId_FK)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoRecibidoEnSucursal(CreditId_FK, SA_POSId_FK, CurrentUserId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterPayTransaction");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterPayTransaction");
                }
            }

            return result;
        }

        private bool CT_RegisterPayTransaction(int CreditId_FK, int SA_POSId_FK, int PagoId)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoRecibidoEnSucursal(CreditId_FK, SA_POSId_FK, CurrentUserId, PagoId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterPayTransaction");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterPayTransaction");
                }
            }

            return result;
        }

        private bool CT_RegisterSaleTransaction(int CreditId_FK, int SA_POSId_FK)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionVentaCT(CreditId_FK, CurrentUserId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.GenerarTransaccionVentaCT");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterSaleTransaction");
                }
            }

            return result;
        }

        private bool CT_RequestSaleInvoice(int CreditId_FK, int SA_POSId_FK)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionVentaCT(CreditId_FK, CurrentUserId);
                    if (ServiceResponse.Success)
                    {
                        ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoInicialCT(CreditId_FK, SA_POSId_FK, CurrentUserId);
                        if (!ServiceResponse.Success)
                        {
                            Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.GenerarTransaccionPagoInicialCT");
                        }
                    } else
                    {
                        result = false;
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterSaleTransaction");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_RegisterSaleTransaction");
                }
            }

            return result;
        }

        private bool CT_AllowPayment(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = false; // variable que indica si se permite aceptar el pago

            ViewBag.CT_PaymentError = string.Empty;

            try
            {
                int CreditoId = Convert.ToInt32(vm.Folio);
                var Credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (Credito == null)
                {
                    // result sigue siendo false
                    ViewBag.CT_PaymentError = "Crédito " + CreditoId.ToString() + " no existe.";
                }
                else
                {
                    var SA_POS = _SA_POSRepository.All.FirstOrDefault(a => a.Id == Credito.SA_POSId_FK);
                    if (SA_POS == null)
                    {
                        // result sigue siendo false
                        ViewBag.CT_PaymentError = "No hay una venta asociada al crédito " + CreditoId.ToString();
                    }
                    else
                    {
                        //if (CT_PaymentAlreadyDoneToday(CreditoId))
                        //{
                        //    // result sigue siendo false
                        //    ViewBag.CT_PaymentError = "Este crédito ha llegado al máximo de pagos permitidos en un día. Si desea hacer otro pago, debe ser autorizado por el supervisor. Crédito " + CreditoId.ToString();
                        //} else
                        //{
                        //    if (Credito.VigenciaMontoPagoAutorizado == null)
                        //    {
                        //        // Verificar máxima cantidad permitida
                        //        result = CT_ValidateAmmount(Convert.ToDecimal(vm.DownPaymentAmount), CreditoId);
                        //    }
                        //    else
                        //    {
                        //        DateTime dt = DateTime.Now;
                        //        if (dt > Credito.VigenciaMontoPagoAutorizado)
                        //        {
                        //            ViewBag.CT_PaymentError = "Expiró la vigencia del pago anticipado para el crédito " + CreditoId.ToString();
                        //            Credito.VigenciaMontoPagoAutorizado = null;
                        //            Credito.Modified_Date = DateTime.Now;
                        //            Credito.Modified_User = UserId;
                        //            _CreCreditoRepository.Edit(Credito);
                        //            _unitOfWork.Commit();
                        //        }
                        //        else
                        //        {
                        //            if (vm.DownPaymentAmount > Credito.MontoPagoAutorizado)
                        //            {
                        //                ViewBag.CT_PaymentError = "La cantidad a pagar excede el monto autorizado para pago anticipado asociada al crédito " + CreditoId.ToString();
                        //            }
                        //            else
                        //            {
                        //                // Recepción de pago aprobada
                        //                result = true;
                        //            }
                        //        }
                        //    }

                        //}
                        if (Credito.VigenciaMontoPagoAutorizado == null)
                        {
                            // Verificar máxima cantidad permitida
                            result = CT_ValidateAmmount(Convert.ToDecimal(vm.DownPaymentAmount), CreditoId);
                        }
                        else
                        {
                            DateTime dt = DateTime.Now;
                            if (dt > Credito.VigenciaMontoPagoAutorizado)
                            {
                                ViewBag.CT_PaymentError = "Expiró la vigencia del pago anticipado para el crédito " + CreditoId.ToString();
                                Credito.VigenciaMontoPagoAutorizado = null;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId;
                                _CreCreditoRepository.Edit(Credito);
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                if (vm.DownPaymentAmount > Credito.MontoPagoAutorizado)
                                {
                                    ViewBag.CT_PaymentError = "La cantidad a pagar excede el monto autorizado para pago anticipado asociada al crédito " + CreditoId.ToString();
                                }
                                else
                                {
                                    // Recepción de pago aprobada
                                    result = true;
                                }
                            }
                        }


                    }

                }
            }
            catch (Exception e)
            {
                result = false;
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, UserId, CurrentCompanyId, "POS.CT_AllowPayment");
            }


            return result;
        }

        private bool CT_ValidateAmmount(decimal MontoPago, int CreditoId)
        {
            bool result = true;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var MaxMontoPago = CreditInfo.MaxMontoPago(CreditoId);
                var PagosHoy = CreditInfo.MontoPagadoDiaActual(CreditoId);
                if (MontoPago > MaxMontoPago)
                {
                    result = false;
                }
                else
                {
                    if ((PagosHoy + MontoPago) > +MaxMontoPago)
                    {
                        result = false;
                    }
                }
            }
            catch (Exception e) { result = false; Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_ValidateAmmount"); }
            return result;

        }

        private bool CT_ValidateCreditStatus(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = false;
            ViewBag.CT_CreditStatusError = string.Empty;
            try
            {
                int CreditoId = Convert.ToInt32(vm.Folio);
                int OperationType = Convert.ToInt32(vm.OperationType);
                if (OperationType == 1)
                {
                    var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        if (credito.Estatus == EstatusCredito.PreAutorizado)
                        {
                            result = true;
                        }
                        else
                        {
                            ViewBag.CT_CreditStatusError = "El crédito " + vm.Folio + " tiene un estatus " + credito.Estatus.ToString() + ".";
                        }
                    }
                    else
                    {
                        ViewBag.CT_CreditStatusError = "El crédito " + vm.Folio + " no existe.";
                    }
                }
                else
                {
                    ViewBag.CT_CreditStatusError = "La operación para el crédito  " + vm.Folio + " no es de tipo venta.";
                }

            }
            catch (Exception e)
            {
                result = false;
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, UserId, CurrentCompanyId, "POS.CT_ValidateCreditStatus");
            }
            return result;
        }

        private bool CT_ValidateCreditSale(int ItemId)
        {
            bool result = false;
            ViewBag.CT_CreditStatusError = string.Empty;
            try
            {
                bool ArticuloActivo = false;
                bool MarcaActiva = false;
                bool CandadoActivo = false;
                bool CreProductoId_FK = false;
                var article = _ItemsRepository.All.AsNoTracking().Where(a => a.Id == ItemId).FirstOrDefault();
                if (article != null)
                {
                    if (article.Cat_CreArticuloId_Fk != null)
                    {
                        ArticuloActivo = article.CreArticulo.Activo;
                        MarcaActiva = article.CreArticulo.Marca.Activo;
                        if (article.CreArticulo.CandadoId_FK != null)
                        {
                            CandadoActivo = article.CreArticulo.CandadoAsignado.Activo;
                        }
                        CreProductoId_FK = article.CreArticulo.CreProductoId_FK != null;
                    }
                }
                result = ArticuloActivo && MarcaActiva && CandadoActivo && CreProductoId_FK;
                if (!ArticuloActivo)
                {
                    ViewBag.CT_CreditStatusError = "El artículo no está activo para la venta en el módulo de crédito.";
                }
                if (!MarcaActiva)
                {
                    ViewBag.CT_CreditStatusError = "La marca del artículo no está activa.";
                }
                if (!CandadoActivo)
                {
                    ViewBag.CT_CreditStatusError = "Artículo sin candado activo.";
                }
                if (!CreProductoId_FK)
                {
                    ViewBag.CT_CreditStatusError = "El artículo no tiene definido un tipo de crédito asignado.";
                }
            }
            catch (Exception e)
            {
                result = false;
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_ValidateCreditSale");
            }
            return result;
        }

        private bool CT_ValidateCreditSale(int ItemId, int TipoProductoCredito)
        {
            bool result = false;
            ViewBag.CT_CreditStatusError = string.Empty;
            try
            {
                bool ArticuloActivo = false;
                bool MarcaActiva = false;
                bool CandadoActivo = false;
                int? CreProductoId_FK = null;
                var article = _ItemsRepository.All.AsNoTracking().Where(a => a.Id == ItemId).FirstOrDefault();
                if (article != null)
                {
                    if (article.Cat_CreArticuloId_Fk != null)
                    {
                        ArticuloActivo = article.CreArticulo.Activo;
                        MarcaActiva = article.CreArticulo.Marca.Activo;
                        if (article.CreArticulo.CandadoId_FK != null)
                        {
                            CandadoActivo = article.CreArticulo.CandadoAsignado.Activo;
                        }
                        CreProductoId_FK = article.CreArticulo.CreProductoId_FK;
                    }
                }
                result = ArticuloActivo && MarcaActiva && CandadoActivo && CreProductoId_FK != null;
                if (!ArticuloActivo)
                {
                    ViewBag.CT_CreditStatusError = "El artículo no está activo para la venta en el módulo de crédito.";
                }
                if (!MarcaActiva)
                {
                    ViewBag.CT_CreditStatusError = "La marca del artículo no está activa.";
                }
                if (!CandadoActivo)
                {
                    ViewBag.CT_CreditStatusError = "Artículo sin candado activo.";
                }
                if (CreProductoId_FK == null)
                {
                    ViewBag.CT_CreditStatusError = "El artículo no tiene asignado un tipo de crédito.";
                }
                else 
                {
                    if (CreProductoId_FK.Value != TipoProductoCredito)
                    {
                        result = false;
                        var creProducto = _CreProductoRepository.All.AsNoTracking().Where(a => a.Id == TipoProductoCredito).FirstOrDefault();
                        if (creProducto != null)
                        {
                            ViewBag.CT_CreditStatusError = "El artículo no puede venderse con el tipo de crédito " +  creProducto.DescripcionProducto;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                result = false;
                Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_ValidateCreditSale");
            }
            return result;
        }

        private bool CT_UseAudit(int SA_POSId_FK)
        {
            bool result = false;
            var credito = _CreCreditoRepository.GetSingle(a => a.SA_POSId_FK == SA_POSId_FK);
            if (credito != null)
            {
                if (credito.RetailTypeSaleId_FK != null)
                {
                    int RetailTypeSaleId_FK = Convert.ToInt32(credito.RetailTypeSaleId_FK.Value);
                    switch (RetailTypeSaleId_FK)
                    {
                        case 5:
                        case 25:
                            result = true;
                            break;
                        default:
                            result = false;
                            break;
                    }
                }
            }
            return result;
        }

        private bool CT_PaymentAlreadyDoneToday(int CreditoId)
        {
            bool result;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                result = CreditInfo.CreditoPagoHoy(CreditoId);
            }
            catch (Exception e) { result = true; Helpers.Credit.CreditPOSHelper.LogError(e.Message + ", " + e.StackTrace, CurrentUserId, CurrentCompanyId, "POS.CT_PaymentalreadyDoneToday"); }
            return result;
        }

        private List<POSItemsVM> CT_Check_PosItems(List<POSItemsVM> PosItems, int SA_POSId_FK)
        {
            // Crédito Total
            // La operación es de Crédito Total?
            // Hay un swap asociado?
            // Utilizar el dispositivo entregado en el swap
            var SwapItem = _CreditPOSService.CT_POSItemSwap(SA_POSId_FK);
            if (SwapItem != null)
            {
                PosItems.Clear();
                PosItems.Add(new POSItemsVM(SwapItem));
            }
            return PosItems;
        }

        private SA_POSItems CT_Check_SA_POSItems(int SA_POSId_FK)
        {
            // Crédito Total
            // La operación es de Crédito Total?
            // Hay un swap asociado?
            // Utilizar el dispositivo entregado en el swap
            return _CreditPOSService.CT_POSItemSwap(SA_POSId_FK);
        }

        private POS_CreditoTotalVM SalesConfirmationProcess(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        {

            POS_CreditoTotalVM result = null;

            switch (Helpers.Credit.CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider"))
            {
                case 0: // MetaMap

                    result = SalesConfirmationMetaMap(SA_POS_Id, RetailTypeSaleId, Monto, CurrentUserWarehouseId);
                    break;

                case 1: // Truora

                    result = SalesConfirmationTruora(SA_POS_Id, RetailTypeSaleId, Monto, CurrentUserWarehouseId);
                    break;

                default:
                    break;
            }

            return result;

        }

        private POS_CreditoTotalVM SalesConfirmationMetaMap(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        {
            POS_CreditoTotalVM result = null;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);

            var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
            if (credito != null)
            {
                result = Helpers.Credit.CreditPOSHelper.GetCreditoTotal(CreditoId, CurrentUserWarehouseId);
                if (result != null)
                {

                    result.MetaMapVerificationId = string.Empty;
                    result.VideoAgreementConfigurationId = string.Empty;

                    IMetaMapService MetaMap = new MetaMapService();

                    var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, 1, null);
                    result.MetaMapReferenciaId = referencia.Id;
                    result.MetaMapReferencia = referencia.Referencia;
                    var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
                    {
                        Monto = Monto,
                        Nombre = result.ClienteNombreCompleto,
                        NumeroCredito = result.CreditoId.ToString()
                    };
                    result.CreditStep = 4;
                    result.IdentityVerificationProvider = (int)ProveedorIdentidad.MetaMap;

                    result.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
                    result.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");

                }
            }

            return result;
        }

        private POS_CreditoTotalVM SalesConfirmationTruora(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        {
            POS_CreditoTotalVM result = null;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);

            var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
            if (credito != null)
            {
                result = Helpers.Credit.CreditPOSHelper.GetCreditoTotal(CreditoId, CurrentUserWarehouseId);
                if (result != null)
                {

                    result.MetaMapVerificationId = string.Empty;
                    result.VideoAgreementConfigurationId = string.Empty;

                    var ServiceResponse = _TruoraService.GenerateProcessValidationQR(new Services.Credit.ViewModels.Truora.TruoraGenerateProcessParamsVM { 
                        CreatedUser = CurrentUserId,
                        TruoraGenerateProcessType = Services.Credit.Enums.TruoraGenerateProcessType.SalesConfirmation,
                        WareHouseId = CurrentUserWarehouseId
                    });

                    if (ServiceResponse != null)
                    {
                        result.SalesConfirmationProcessId = ServiceResponse.ProcessId;
                        result.IdentityVerificationProvider = (int)ProveedorIdentidad.Truora;

                        ViewBag.TruoraQR = ServiceResponse.Base64QrProcess;
                        ViewBag.TruoraURL = ServiceResponse.UrlProcess;
                        ViewBag.TruoraProcessId = ServiceResponse.ProcessId;

                    }

                    result.CreditStep = 4;
                    result.SalesConfirmationInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");

                }
            }

            return result;

        }

        private List<int> CT_Articulos_Financiera(List<object> Lst_Items)
        {
            List<int> result = new List<int>();


            return result;
        }

        public int PrivateGetSaleInvoiceForCredit(int Id = 0)
        {
            if (Id == 0) return 0;
            return PrivateGetInvoiceForSale(PrivateGetSaleIdForCredit(Id));
        }

        private int PrivateGetInvoiceForSale(int Id = 0)
        {
            int SA_POSId_FK = Id;
            int CFDI_InvoiceId = 0;
            if (Id > 0)
            {
                var SA_POS = _SA_POSRepository.All.AsNoTracking().Where(a => a.Id == SA_POSId_FK).FirstOrDefault();
                if (SA_POS != null)
                {
                    var SA_POSInvoice = _SA_POSInvoice.All.AsNoTracking().Where(a => a.SA_POSId_FK == SA_POSId_FK).FirstOrDefault();
                    if (SA_POSInvoice != null)
                    {
                        if (SA_POSInvoice.CFDI_Invoice != null)
                        {
                            CFDI_InvoiceId = SA_POSInvoice.CFDI_Invoice.Id;
                        }
                    }
                }
            }
            return CFDI_InvoiceId;
        }

        public ActionResult GetInvoiceForSale(int Id = 0)
        {
            return Json(PrivateGetInvoiceForSale(Id));
        }

        public ActionResult GetSaleInvoiceForCredit(int Id = 0)
        {
            return Json(PrivateGetSaleInvoiceForCredit(Id));
        }

        public int PrivateGetSaleIdForCredit(int Id = 0)
        {
            if (Id == 0) return 0;
            var Credit = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault();
            if (Credit != null)
            {
                if (Credit.SA_POSId_FK != null)
                {
                    return Credit.SA_POSId_FK.Value;
                }
            }
            return 0;
        }
        #endregion


        private int CancelPOSBySystem(int Id)
        {


            int NewCancelPosId = -1; ;
            try
            {

                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Status != POSStatus.Cancelado &&
                                                               a.Invoiced==false && a.RetailTypeSale.FinancialCompanyData==null
                                                               );

                if (POS_Data == null)
                    return -1;

               
                var vm = new POSVM(POS_Data)
                {
                    Comments = ""
                };

                

                vm.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();

                vm.Lst_PaymentMethods= POS_Data.SA_POSPaymentsMethod.ToList()
                                                                    .Select(pay => new POSPaymentsMethodVM(pay))
                                                                    .ToList();


                var TypeSale_Cancel = _RetailTypeSaleRepository.GetSingle(a => a.ItsACancel);

               

            
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                    {
                        SA_POS NewCancelPos = new SA_POS();

                        var CancelVM = vm;

                        CancelVM.TypeSaleItsALayaway = false;
                        CancelVM.RequireInvoice = false;

                        CancelVM.RetailTypeSaleId = TypeSale_Cancel.Id;
                        CancelVM.Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, vm.BranchOfficeId.Value).ToString();
                        CancelVM.RequireInvoice = false;


                       
                            CancelVM.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
                    foreach (var pay in POS_Data.SA_POSPaymentsMethod)
                    {
                        var Payment = new POSPaymentsMethodVM(pay);
                        if (POS_Data.RetailTypeSale.ItsALayaway)
                        {
                            Payment.Amount = 0;
                            Payment.AmountMXN = 0;
                        }
                        else
                        {
                            Payment.Amount *= -1;
                            Payment.AmountMXN *= -1;
                        }
                        CancelVM.Lst_PaymentMethods.Add(Payment);
                    }





                    CancelVM.PosItems = vm.PosItems;

                    foreach (var item in CancelVM.PosItems)
                    {
                        if (POS_Data.RetailTypeSale.ItsALayaway)
                        {
                            item.Subtotal = 0;
                            item.Quantity *= -1;
                            item.Price = 0;
                            item.Total = 0;

                        }
                        else
                        {
                            item.Subtotal *= -1;
                            item.Quantity *= -1;
                        }
                    }


                        CancelVM.FinancialCompany = null;
                        var POSType = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
                        NewCancelPos.NewPOs(CancelVM, CurrentUserId, true, CurrentCompanyId, "", POSType, true);
                        NewCancelPos.SwapOriginPOSId_FK = vm.Id;
                        NewCancelPos.Status = POSStatus.VentaTerminada;
                        //NewCancelPos.CommentsCancelation = CancelVM.CommentsCancelation;
                            NewCancelPos.RequireInvoice = false;
                            NewCancelPos.Invoiced = false;
                        
                        _SA_POSRepository.Add(NewCancelPos);
                        _unitOfWork.Commit();
                        var Branch = _WarehouseRepository.GetSingle(a => a.Id == vm.BranchOfficeId);
                        Branch.POS_NextFolio += 1;
                        _WarehouseRepository.Edit(Branch);
                        _unitOfWork.Commit();


                    foreach(var ItemData in POS_Data.SA_POSItems)
                    {
                        ItemData.Cancelled = true;
                        _SA_POSItemsRepository.Edit(ItemData);

                        if (ItemData.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))//Sys_TypeProductId_FK=4 =>Servicio
                        {
                            decimal AverageCost = ItemData.Article.AverageCost;
                            var WHI = _WarehouseItemRepository.GetSingle(a => a.Cat_ArticleId_FK == ItemData.Cat_ItemId_FK && a.WHS_WarehouseId_FK==vm.BranchOfficeId);
                            Warehouse_Historical historical = new Warehouse_Historical();
                            int TypeMovementId = 20;//POS
                            historical.AddWarehouseHistorical(WHI, TypeMovementId, NewCancelPos.Id, 0, 1, false, CurrentUserId, NewCancelPos.Id, 1, AverageCost, AverageCost, NewCancelPos.Folio);
                            _Warehouse_HistoricalRepository.Add(historical);
                        }
                        else
                        {
                            foreach (var lot in ItemData.SA_POSItemsLot)
                            {
                                var Lots = lot.Warehouse_LotItem;
                                int _WHS_LotItemId = lot.WHS_LotItemId_FK;
                                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lot.Quantity, CurrentUserId);
                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lot.Quantity, CurrentUserId);
                                _Warehouse_LotItemRepository.Edit(Lots);

                                if (POS_Data.RetailTypeSale.ItsALayaway || POS_Data.RetailTypeSale.IsTheSaleInSoriana)///Reservados
                                {
                                    var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == _WHS_LotItemId);
                                    if (reserva != null)
                                    {
                                        reserva.UpdateWarehouseReserved(_WHS_LotItemId, lot.Quantity, reserva.Quantity, 20, NewCancelPos.Id, CurrentUserId, false, false, NewCancelPos.Folio);
                                        _Warehouse_ReservedRepository.Edit(reserva);
                                    }
                                }

                                #region Historico

                                //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                int TypeMovementId = 20;//POS
                                historical.AddWarehouseHistorical(Lots, TypeMovementId, NewCancelPos.Id, (Lots.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, NewCancelPos.Id, Lots.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, NewCancelPos.Folio);
                                _Warehouse_HistoricalRepository.Add(historical);

                                #endregion



                            }
                        }
                    }

                    

                    

                        POS_Data.Modified_Date = DateTime.Now;
                        POS_Data.Modified_User = CurrentUserId;
                        POS_Data.Status = POSStatus.Cancelado;

                        _SA_POSRepository.Edit(POS_Data);
                        _unitOfWork.Commit();
                        NewCancelPosId = NewCancelPos.Id;
                        scope.Complete();



                    }





                    
            }
            catch 
            {

                
            }

            return NewCancelPosId;


        }


        private void ReleaseInventoryReserve(int PosId, string Folio, bool IsCancel)
        {
            var LotsToRelease = _SA_POSItemsLotRepository.FindBy(a => a.SA_POSItems.SA_POSId_FK == PosId).ToList();

            foreach (var lot in LotsToRelease)
            {
                #region Inventario Fisico

                if (IsCancel)
                {
                    var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == lot.WHS_LotItemId_FK).FirstOrDefault();
                    if (LotFisico != null)
                    {
                        LotFisico.CurrentQuantity += lot.Quantity;
                        LotFisico.Warehouse_Lot.WarehouseItem.Quantity += lot.Quantity;
                        LotFisico.Finished = false;

                        _Warehouse_LotItemRepository.Edit(LotFisico);

                        #region Historico

                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        Warehouse_Historical historical = new Warehouse_Historical();
                        historical.AddWarehouseHistorical(LotFisico, 20, PosId, (LotFisico.CurrentQuantity - lot.Quantity), lot.Quantity, true, CurrentUserId, PosId, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - lot.Quantity, AverageCost, AverageCost, Folio);
                        _Warehouse_HistoricalRepository.Add(historical);

                        #endregion
                    }
                }

                #endregion

                #region Inventario Reservados

                var reservado = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == lot.WHS_LotItemId_FK);

                if (reservado != null)
                {
                    reservado.UpdateWarehouseReserved(lot.WHS_LotItemId_FK, lot.Quantity, reservado.Quantity, 2, PosId, CurrentUserId, false, false, Folio);
                    _Warehouse_ReservedRepository.Edit(reservado);
                }

                #endregion
            }
        }


        public ActionResult ValidationTAE(int WarehouseId, decimal TotalTAE)
        {
            var Warehouse = _WarehouseRepository.GetSingle(x =>
                x.Cat_CompanyId_FK == CurrentCompanyId &&
                x.Active &&
                x.Id == WarehouseId);

            if (Warehouse == null)
                return Json(3); /// Almacén no existe 

            try
            {
                var hoy = DateTime.Today;
                var manana = hoy.AddDays(1);
                

                if (Warehouse.Limit_TAE != null) // validamos que el almacen tenga limitacion
                {
                    
                    var TotalSaleTae = _SA_POSRepository.FindBy(x =>
                    x.Status == Model.System.enums.Retail.POSStatus.VentaCerrada &&
                    x.Cat_BranchOfficeId_FK == WarehouseId &&
                    x.Created_Date >= hoy &&
                    x.Created_Date < manana &&
                    x.SA_POSItems.Any(c => c.CellPhoneMinutes.TAE == true)
                    )
                    .Sum(x => (decimal?)x.Total) ?? 0;

                    if ((TotalSaleTae + TotalTAE) > Warehouse.Limit_TAE)
                        return Json(1); /// excede el límite

                    return Json(2); /// dentro del límite
                }

                return Json(4); /// no hay límite configurado (no debe hacer nada)
            }
            catch (Exception)
            {
                return Json(0); /// error inesperado
            }
        }

        private string BuilderMsjWhatsApp(string CouponDataCode,decimal CouponDataAmount, DateTime CouponDataDateEnd, bool Shortmsj, decimal DownPayment )
        {
            string MSJ = $"Gracias por comprar en CityCell, ha sido acreedor a un descuento," +
                                               $" cupon {CouponDataCode}," +
                                               $" enganche {DownPayment:C2}," +
                                               $" descuento {CouponDataAmount:C2}," +
                                               $" TU PAGO {DownPayment-CouponDataAmount:C2}, ";
            if (Shortmsj == false)
            {
                MSJ+= $", vigencia {CouponDataDateEnd:MM/dd/yyyy}" +
                     $" Favor de proporcionar este Código al Asesor de Ventas para su Descuento.";
            }
            else
            {
                MSJ += $"vigencia {CouponDataDateEnd:MM/dd/yyyy}";
            }

            return MSJ;
        }


        #endregion




        #region CKT

        public ActionResult ChaneSellerProspect(int Id)
        {
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Detail";

            POSVM vm = new POSVM();

            var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (POS_Data == null)
                return RedirectToAction("Index");

            vm = new POSVM(POS_Data, false, false);

            ViewBag.Action = "ChaneSellerProspect";
            ViewBag.Title = string.Format("{0} {1} / {2}", Resource.Edit, Resource.Seller,Resource.Prospect);

            GetViewBags();

            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ChaneSellerProspect(POSVM vm)
        {
            ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            ViewBag.ActionMenuOperation = "Detail";

            if (!User.IsInRole("Admin") && !User.IsInRole("CKT_EditSellerProspectador"))
                return RedirectToAction("UnauthorizedAccess", "Error", new { Area = "" });
         
            
                var POS_Data = _SA_POSRepository.GetSingle(a => a.Id == vm.Id &&
                                                           a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                           a.Status != POSStatus.Cancelado
                                                           // && a.RetailTypeSale.FinancialCompanyData != FinancialCompanies.CreditoTotal
                                                           );
                if (POS_Data == null)
                    return RedirectToAction("Index");


                if (vm.SellerId == null)
                {
                    ModelState.AddModelError("SellerId", "Favor de Seleccionar un Vendedor");
                    goto _return;
                }

                POS_Data.Created_User = vm.SellerId.Value;
             
                POS_Data.CKT_ProspectadorId_Fk = vm.ProspectadorId;

                POS_Data.Modified_User = CurrentUserId;
                POS_Data.Modified_Date = DateTime.Now;

                _SA_POSRepository.Edit(POS_Data);
                _unitOfWork.Commit();
                return RedirectToAction("Index");


        _return:
            ViewBag.Action = "ChaneSellerProspect";
            ViewBag.Title = string.Format("{0} {1} / {2}", Resource.Edit, Resource.Seller, Resource.Prospect);

            GetViewBags();
            ViewBag.ReasonForCancellation = _IComboBox.GetRetailReasonForCancellation(CurrentCompanyId, TypeOperation_CancelReason.Cancelacion, true);
            return View("Create", vm);
        }



        #endregion

    }

}