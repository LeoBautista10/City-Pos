using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.PickingList;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.PinckingList;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Invoice.Projects;
using ITNS.ERP.Web.ViewModels.PickingList;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Services;
using System.Data.Entity;
using ITNS.ERP.Services.DataToSync;
using Newtonsoft.Json;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Model.System.enums.Warehouse;
using System.Diagnostics;
using ITNS.ERP.Services.Financial;

namespace ITNS.ERP.Web.Areas.PickingList.Controllers
{
    public class PickingListV2Controller : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<PickingListItemLot> _PickingListItemLotRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolio;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversion;
        private readonly IEntityBaseRepository<Company> _Company;
        private readonly IEntityBaseRepository<User> _User;
        private readonly IEntityBaseRepository<Incoterm> _Incoterm;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Sale_ProjectConceptItem> _Sale_ProjectGroupItemRepository;
        private readonly IEntityBaseRepository<PickingListItem_ProjectGroupItem> _PickingListItem_ProjectGroupItemRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<SaleFiles> _SaleFilesRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRelation;
        private readonly IEntityBaseRepository<CFDI_InvoiceItemTaxes> _CFDI_InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<IdentificacionVehicular> _IdentificacionVehicularRepository;
        private readonly IEntityBaseRepository<PackingBox> _PackingBoxRepository;
        private readonly IEntityBaseRepository<PackingBoxStatus> _PackingBoxStatusRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IDataToSync _IDataToSync;
        private readonly IManifiestoFinancialServices _ManifiestoFinancialServices;
        #endregion

        #region Constructor
        public PickingListV2Controller(
              IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IEntityBaseRepository<Parameter> Parameter
            , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<PickingListItem> PickingListItemRepository
            , IEntityBaseRepository<PickingListItemLot> PickingListItemLotRepository
            , IEntityBaseRepository<Currency> CurrrencyRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolio
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversion
            , IEntityBaseRepository<User> User
            , IEntityBaseRepository<Company> Company
            , IEntityBaseRepository<Incoterm> Incoterm
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Sale_ProjectConceptItem> Sale_ProjectGroupItemRepository
            , IEntityBaseRepository<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItemRepository
            , IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            , IComboBox ComboBoxExtensions
            , INotificationServices NotificationServices
            , IEntityBaseRepository<SaleFiles> SaleFilesRepository
            , IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<ArticleTaxes> ArticleTaxesRelation
            , IEntityBaseRepository<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxesRepository
            , IEntityBaseRepository<IdentificacionVehicular> IdentificacionVehicularRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<PackingBox> PackingBoxRepository
            , IEntityBaseRepository<PackingBoxStatus> PackingBoxStatusRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            , PolicyService IPolicyService
            , IDataToSync iDataToSync
            , IManifiestoFinancialServices ManifiestoFinancialServices
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _ArticleRepository = ArticleRepository;
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _ParameterRepository = Parameter;
            _PickingListRepository = PickingListRepository;
            _PickingListItemRepository = PickingListItemRepository;
            _PickingListItemLotRepository = PickingListItemLotRepository;
            _CurrencyRepository = CurrrencyRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _CompanyStartFolio = CompanyStartFolio;
            _UnitOfMeasureConversion = UnitOfMeasureConversion;
            _ComboBoxExtensions = ComboBoxExtensions;
            _Company = Company;
            _User = User;
            _Incoterm = Incoterm;
            _CustomerRepository = CustomerRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _NotificationServices = NotificationServices;
            _Sale_ProjectGroupItemRepository = Sale_ProjectGroupItemRepository;
            _PickingListItem_ProjectGroupItemRepository = PickingListItem_ProjectGroupItemRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _SaleFilesRepository = SaleFilesRepository;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _CFDI_InvoiceItemTaxesRepository = CFDI_InvoiceItemTaxesRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _ArticleTaxesRelation = ArticleTaxesRelation;
            _IdentificacionVehicularRepository = IdentificacionVehicularRepository;
            _IPolicyService = IPolicyService;
            _IDataToSync = iDataToSync;
            _PackingBoxRepository = PackingBoxRepository;
            _PackingBoxStatusRepository = PackingBoxStatusRepository;
            _BankRepository = BankRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _ManifiestoFinancialServices = ManifiestoFinancialServices;
        }
        #endregion

        // GET: PickingList/PickingListV2

        #region Actions
        public ActionResult GetExcelInfo(DateTime DateStart, DateTime DateEnd, int? cmbApplicant, int? cmbStatus, int? cmbSeller)
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.Applicant, typeof(string));
                DT.Columns.Add(Resource.Client, typeof(string));
                DT.Columns.Add(Resource.PickingDate, typeof(DateTime));
                DT.Columns.Add(Resource.RequiredDate, typeof(DateTime));
                DT.Columns.Add(Resource.Observations, typeof(string));
                DT.Columns.Add(Resource.Sale, typeof(string));
                DT.Columns.Add(Resource.Invoice, typeof(string));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;

                if ((User.IsInRole("Ventas") || User.IsInRole("Vendedor")) && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var Picking = _PickingListRepository.GetPickingList(DateStart, DateEnd, cmbApplicant, cmbStatus, CurrentCompanyId, cmbSeller);
                foreach (var item in Picking)
                {
                    PickingListVM DataVm = new PickingListVM(item);
                    DT.Rows.Add(
                        GetPickingStatus(DataVm.StatusId.Value, DataVm.Invoiced, DataVm.Sys_TypeSaleId),
                        DataVm.Pil_Folio,
                        DataVm.Seller,
                        DataVm.User,
                        DataVm.Customer,
                        string.Format("{0:yyyy-MM-dd}", DataVm.DateOrder),
                        string.Format("{0:yyyy-MM-dd}", DataVm.DateRequired),
                        DataVm.PiL_Observations,
                        DataVm.FolioNomenclatura,
                        DataVm.FolioInvoice
                        );
                }

                string FileName = string.Format("{0}_{1}_{2}", Resource.PickingList, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                byte[] FileBytes = Helpers.Utilities.DataTableToExcel(DT, FileName, true);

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

        public ActionResult Index(bool SendMail=false,int? InvoiceId=null)
        {
            ICollection<PickingListVM> lst = new List<PickingListVM>();
            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
            //InventoryExitByManualInvoice
            try
            {
                DateTime DateStart = DateTime.Now.AddDays(-21);
                DateTime DateEnd = DateTime.Now;

             
            
                int? cmbSeller = null;
                if (User.IsInRole("Vendedor") && CompanyData.CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var PickingData = _PickingListRepository.GetPickingList(DateStart, DateEnd, null, null, CurrentCompanyId, cmbSeller)
                                      .ToList();


                foreach (var item in PickingData)
                    lst.Add(new PickingListVM(item));




                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                ViewBag.UserWarehouse = UserWarehouse;
                ViewBag.UserSales = UserSales;

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo PickingList;";
                Helpers.Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

                ViewBag.PICK_automatico = CompanyData.CompanySystemAlteration.AutoPick;
                ViewBag.Mayoreo = CompanyData.CompanySystemAlteration.Mayoreo;
                ViewBag.InventoryExitByManualInvoice = CompanyData.CompanySystemAlteration.InventoryExitByManualInvoice;
            }
            catch
            {
            }

            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Status = CmbStatus;
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.SendMail = SendMail;
            ViewBag.InvoiceId = InvoiceId;
            
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            ViewBag.Isbranch = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.IsSerie = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsSeriesPresentationByList;
            bool InEnglish = CompanyData.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.DateConfig = false;

            if (User.IsInRole("DateConfig"))
                ViewBag.DateConfig = true;

            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? cmbApplicant, int? cmbStatus, int? cmbSeller, int? cmbPaymentTerm, int ? Pay)
        {
            ICollection<PickingListVM> lst = new List<PickingListVM>();
            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
            try
            {

                
                if (User.IsInRole("Vendedor") && CompanyData.CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var data = _PickingListRepository.GetPickingList(DateStart, DateEnd, cmbApplicant, cmbStatus, CurrentCompanyId, cmbSeller, cmbPaymentTerm);

                if (data != null)
                {
                    foreach (var item in data)
                        lst.Add(new PickingListVM(item));
                } 

                if (Pay == 1)
                    lst = lst.Where(w => w.InvoicedCXC == false ).ToList();
                if (Pay == 2)
                    lst = lst.Where(w => w.InvoicedCXC == true).ToList();

                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                ViewBag.UserWarehouse = UserWarehouse;
                ViewBag.UserSales = UserSales;
                ViewBag.PICK_automatico = CompanyData.CompanySystemAlteration.AutoPick;
                ViewBag.Mayoreo = CompanyData.CompanySystemAlteration.Mayoreo;
                ViewBag.InventoryExitByManualInvoice = CompanyData.CompanySystemAlteration.InventoryExitByManualInvoice;
            }
            catch
            {
            }
            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Status = CmbStatus;
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.SendMail = false;
            ViewBag.InvoiceId = null;
            ViewBag.Isbranch = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.IsSerie = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsSeriesPresentationByList;

            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            bool InEnglish = CompanyData.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.DateConfig = false;

            if (User.IsInRole("DateConfig"))
                ViewBag.DateConfig = true;

            return View(lst);
        }

        #region PickingAuto
        public ActionResult NewPinckingListAuto(int Id)
        {
            PickingListVM vm = new PickingListVM()
            {
                Retention = false,

            };
            try
            {

                var CustomerRequest = _SaleRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK < 5).FirstOrDefault();
                if (CustomerRequest == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(CustomerRequest, CustomerRequest.Company.CompanyStartFolio.PrefixSale);


                if (vm.IncotermId != null)
                {
                    if (!_Incoterm.GetSingle(a => a.Id == vm.IncotermId).ShipTo)
                        vm.CustomerShipToId = null;
                }

                vm.Pil_Folio = string.Format("{0} - {1}", CustomerRequest.Company.CompanyStartFolio.PrefixPickingList, "0000");

                foreach (var art in vm.Lst_PickingListItem)
                {
                    var total = art.ToDeliver;
                    art.QuantityPickingList = 0;
                    var r = GetLotSForArticleAuto(art.ArticleId.Value, false);
                    art.Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();
                    foreach (var l in r)
                    {
                        if (total == 0)
                            break;

                        List<string> ListSerie = new List<string>(); 
                        ListSerie = l.Serie.Split(',').ToList();

                        PickingListItemLotVM LI = new PickingListItemLotVM();
                        LI.Warehouse = l.Warehouse;
                        LI.LotId = l.LotId;
                        LI.Lot = l.Lot;
                        LI.Existence = l.Existence;
                        LI.QuantitySupplied = total <= LI.Existence ? total : l.Existence;
                        LI.LotItemFolio = l.LotItemFolio;
                        LI.OrderSale = l.OrderSale;
                        LI.PurchaseOrder = l.PurchaseOrder;
                        LI.Serie = ListSerie.Count == 0 ? l.Serie : ListSerie[0];
                        LI.ThisProductHasSeries = l.ThisProductHasSeries;
                        LI.IsItChecked = l.ThisProductHasSeries;
                        LI.ExpirationDate = l.ExpirationDate;
                        LI.Ubication = l.Ubication; 
                        art.Lst_PickingListItemLotVM.Add(LI);
                        art.QuantityPickingList += LI.QuantitySupplied;
                        total -= LI.QuantitySupplied;
                    }
                    art.JsonLots = JsonConvert.SerializeObject(art.Lst_PickingListItemLotVM);
                }

                ViewBag.WarehoueDoingInventory = CustomerRequest.Warehouse.DoingInventory;
            }
            catch { return RedirectToAction("index"); }

            ViewBag.Action = "NewPinckingListAuto";
            ViewBag.Title = Resource.New + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            //GetViewbags();
            return View("NewPinckingListAuto", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewPinckingListAuto(PickingListVM vm)
        {
            int PickingListId = 0;
            try
            {
                var data = _SaleRepository.FindBy(a => a.Id == vm.SA_SaleId).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                #region Validations



                if (vm != null)
                {
                    if (vm.Lst_PickingListItem != null)
                    {
                        if (!vm.Lst_PickingListItem.Any(a => a.QuantityPickingList > 0))
                            ModelState.AddModelError("Lst_PickingListItem", Resource.ErrorQuantityPickingList);
                    }
                }

                for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
                {
                    var item = vm.Lst_PickingListItem[i];
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;

                        if (item.Lst_PickingListItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_PickingListItemLotVM)
                            {
                                if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0)
                                {
                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);
                                    if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.QuantitySupplied && Lots.CurrentQuantity <= (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                    {
                                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPicking);
                                        vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                    }

                                    if (Lots.Consolidated == true)
                                    {
                                        vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingConsolidated);
                                    }
                                }
                            }
                        }

                    }

                    if (vm.Lst_PickingListItem[i].Kit)
                    {
                        if (vm.Lst_PickingListItem[i].QuantityPickingList == 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                            ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingKit);
                    }
                }

                foreach (var item in vm.Lst_PickingListItem)
                {
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;


                        //Lst_PickingListItem[0].QuantityPickingList

                        if (item.Lst_PickingListItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_PickingListItemLotVM)
                            {
                                if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0)
                                {
                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);
                                    if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.QuantitySupplied && Lots.CurrentQuantity <= (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                        ModelState.AddModelError("", Resource.ErrorPicking);

                                    if (Lots.Consolidated == true)
                                        ModelState.AddModelError("", Resource.ErrorPickingConsolidated);

                                    if (Lots.Finished)
                                        ModelState.AddModelError("", string.Format("{0}:{1} {2}({3})", Resource.Error, Resource.Lot, Resource.Finished, Lots.Warehouse_Lot.Lot));
                                }
                            }
                        }

                    }
                }

                #endregion

                ViewBag.WarehoueDoingInventory = data.Warehouse.DoingInventory;

                if (data.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

                bool PickingListUnified = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.UnifiedPickingList;

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);
                        Model.PickingList pickingList = new Model.PickingList();
                        pickingList.NewPinckingListV2(vm, Folio, CurrentUserId, true);

                        //se finaliza el picking de manera automatica(picking unificado)
                        if (PickingListUnified)//PickingList Unificado
                        {
                            pickingList.SA_StatusId_FK = 110;
                            pickingList.Modified_Date = DateTime.Now;
                            pickingList.Modified_User = CurrentUserId;
                        }

                        _PickingListRepository.Add(pickingList);
                        _unitOfWork.Commit();

                        #region VersionII
                        foreach (var item in vm.Lst_PickingListItem)
                        {
                            item.QuantityToBeSupplied = item.QuantityPickingList;

                            if (item.QuantityToBeSupplied != null && item.QuantityToBeSupplied > 0)
                            {
                                var dataItemSale = data.SaleItem.Where(a => a.Id == item.SA_SaleItemId.Value).FirstOrDefault();


                                if (dataItemSale != null)
                                {
                                    var gift = _ArticleRepository.GetSingle(a => a.Id == item.ArticleId && a.Cat_CompanyId_FK == CurrentCompanyId);

                                    if (gift == null || !gift.Gift)
                                    {
                                        dataItemSale.QuantityPickingList += item.QuantityToBeSupplied.Value;
                                        _SaleItemRepository.Edit(dataItemSale);
                                    }

                                    PickingListItem LstItem = new PickingListItem();
                                    LstItem.NewPickingListItem(item, CurrentUserId, true);
                                    LstItem.Pil_PickingListId_FK = pickingList.Id;

                                    if (PickingListUnified)//PickingList Unificado
                                    {
                                        ///aqui se surte el picking 
                                        LstItem.AssortedQuantity = item.QuantityPickingList;
                                        LstItem.Modified_Date = DateTime.Now;
                                        LstItem.Modified_User = CurrentUserId;
                                    }

                                    _PickingListItemRepository.Add(LstItem);
                                    _unitOfWork.Commit();

                                    foreach (var item2 in item.Lst_PickingListItemLotVM)
                                    {
                                        bool AddItemLot = false;

                                        if (item2.ThisProductHasSeries == true)
                                            AddItemLot = (item2.IsItChecked == true);
                                        else
                                            AddItemLot = true;


                                        if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0 && AddItemLot)
                                        {
                                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value, a => a.Warehouse_Lot.WarehouseItem.Article);
                                            if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= item2.QuantitySupplied)
                                            {
                                                PickingListItemLot _lot = new PickingListItemLot()
                                                {
                                                    Pil_PickingListItemId_FK = LstItem.Id
                                                    ,
                                                    WHS_WarehouseLotItemId_FK = item2.LotId.Value
                                                    ,
                                                    Quantity = item2.QuantitySupplied.Value
                                                    ,
                                                    Created_Date = DateTime.Now
                                                    ,
                                                    Created_User = CurrentUserId
                                                };

                                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - item2.QuantitySupplied.Value, CurrentUserId);
                                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - item2.QuantitySupplied.Value, CurrentUserId);

                                                _Warehouse_LotItemRepository.Edit(Lots);
                                                _PickingListItemLotRepository.Add(_lot);

                                                #region Historico

                                                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                Warehouse_Historical historical = new Warehouse_Historical();
                                                historical.AddWarehouseHistorical(Lots, 1, pickingList.Id, (Lots.CurrentQuantity + item2.QuantitySupplied.Value), item2.QuantitySupplied.Value, false, CurrentUserId, pickingList.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + item2.QuantitySupplied.Value, AverageCost, AverageCost);
                                                _Warehouse_HistoricalRepository.Add(historical);

                                                #endregion

                                                #region Reservados

                                                var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == item2.LotId.Value).FirstOrDefault();
                                                if (reserva == null)
                                                {
                                                    Warehouse_Reserved reserved = new Warehouse_Reserved();
                                                    reserved.UpdateWarehouseReserved(item2.LotId.Value, item2.QuantitySupplied.Value, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                                                    _Warehouse_ReservedRepository.Add(reserved);
                                                }
                                                else
                                                {
                                                    reserva.UpdateWarehouseReserved(item2.LotId.Value, item2.QuantitySupplied.Value, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);
                                                    _Warehouse_ReservedRepository.Edit(reserva);
                                                }

                                                #endregion
                                            }
                                            _unitOfWork.Commit();
                                        }
                                    }
                                }
                            }

                        }
                        #endregion

                        ///Full PickingList
                        if (data.SaleItem.Any(a => a.Quantity > a.QuantityPickingList))
                            data.SA_StatusId_FK = 4;
                        else
                            data.SA_StatusId_FK = 5;

                        _unitOfWork.Commit();
                        PickingListId = pickingList.Id;
                        scope.Complete();
                    }


                    if (PickingListUnified)//PickingList Unificado
                        _NotificationServices.AuthorizedPickingList(PickingListId, Resource.Accepted);
                    else
                        _NotificationServices.NewPickingList(PickingListId);
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PickingListId, CurrentUserId, CurrentCompanyId);

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "NewPinckingListAuto";
            ViewBag.Title = Resource.New + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true, true);
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            return View("NewPinckingListAuto", vm);
        }
        #endregion

        #region PickingN
        public ActionResult NewPinckingListV2(int Id)
        {
            var Company = _Company.GetSingle(x => x.Id == CurrentCompanyId);
            PickingListVM vm = new PickingListVM()
            {
                Retention = false,

            };
            try
            {

                var CustomerRequest = _SaleRepository.GetSingle(a => a.Id == Id && a.SA_StatusId_FK < 5 && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (CustomerRequest == null || CustomerRequest.Customer.Suspended || CustomerRequest.Customer.Active==false)
                    return RedirectToAction("Index");

                vm = new PickingListVM(CustomerRequest, CustomerRequest.Company.CompanyStartFolio.PrefixSale);
             

                if (vm.IncotermId != null)
                {
                    if (!_Incoterm.GetSingle(a => a.Id == vm.IncotermId).ShipTo)
                        vm.CustomerShipToId = null;
                }

                vm.Pil_Folio = string.Format("{0}{1}", CustomerRequest.Company.CompanyStartFolio.PrefixPickingList, "0000");


                ViewBag.WarehoueDoingInventory = CustomerRequest.Warehouse.DoingInventory;
            }
            catch { return RedirectToAction("index"); }

            ViewBag.Action = "NewPinckingListV2";
            
            ViewBag.Title = Resource.New + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            ViewBag.IsSeriesPresentationByList = Company.CompanySystemAlteration.IsSeriesPresentationByList;
            ViewBag.SurplusesPercentage = Company.CompanySystemAlteration.PickingListWithSurplusesPercentage;

            ViewBag.ManageCases = Company.CompanySystemAlteration.RequiredBoxesAtRecepcion;
            bool InEnglish = Company.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            return View("NewPinckingList", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewPinckingListV2(PickingListVM vm)
        {
            if(NewPinckingListV3(vm))
                return RedirectToAction("Index");



            #region Respaldo picking v2
            /*
        int PickingListId = 0;

        try
        {

            if (!ModelState.IsValid)
                goto _return;

            var SaleData = _SaleRepository.GetSingle(a => a.Id == vm.SA_SaleId && a.Customer.Suspended==false);
            if (SaleData == null)
                return RedirectToAction("Index");

            #region Validations

            if (!vm.Lst_PickingListItem.Any(a => a.QuantityPickingList > 0) )
                ModelState.AddModelError("Lst_PickingListItem", Resource.ErrorQuantityPickingList);

            for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
            {
                var item = vm.Lst_PickingListItem[i];

                if (item.ItsSerie && !string.IsNullOrEmpty(item.NoSeries) )
                {
                    item.Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();
                    List<string> Series = item.NoSeries.Split(',').Distinct().ToList();



                    foreach (string serie in Series.Where(a=> !string.IsNullOrEmpty(a)))
                    {
                        if (string.IsNullOrEmpty(serie))
                            continue;

                        string _serie = serie.Trim();
                        _serie = _serie.Replace(" ", "");
                        var LotSerie = _Warehouse_LotItemRepository.GetLotItemBySerie(_serie, item.ArticleId.Value, vm.WHS_WarehouseId.Value,false);
                        if (LotSerie == null)
                            ModelState.AddModelError("Lst_PickingListItem[" + i + "].NoSeries", string.Format("{0}={1} {2}", serie, Resource.NoSerie, Resource.NotFound));
                        else
                        {
                                item.Lst_PickingListItemLotVM.Add(new PickingListItemLotVM()
                                {
                                    LotId = LotSerie.Id,
                                    QuantitySupplied = 1,
                                    Serie = serie,
                                    ThisProductHasSeries = true,
                                    WHS_WarehouseLotItemId = LotSerie.Id
                                });
                        }
                    }

                    if( item.QuantityPickingList< item.Lst_PickingListItemLotVM.Select(a => a.QuantitySupplied).Sum())
                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", "No es posible entregar mas de lo solicitado");
                }
                else//Lotes
                {



                    if (!string.IsNullOrEmpty(item.JsonLots))
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;

                        if (item.Lst_PickingListItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_PickingListItemLotVM.Where(a => a.QuantitySupplied > 0).ToList())
                            {

                                var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);
                                if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.QuantitySupplied && Lots.CurrentQuantity <= (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                {
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPicking);
                                    vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                }

                                if (Lots.Consolidated == true)
                                {
                                    vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingConsolidated);
                                }

                                if(Lots.Finished)
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", string.Format("{0}:{1} {2}({3})", Resource.Error, Resource.Lot, Resource.Finished, Lots.Warehouse_Lot.Lot));
                            }
                        }

                    }
                }



                if (vm.Lst_PickingListItem[i].Kit)
                {
                    if (vm.Lst_PickingListItem[i].QuantityPickingList == 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingKit);
                }
            }



            #endregion

            ViewBag.WarehoueDoingInventory = SaleData.Warehouse.DoingInventory;

            if (SaleData.Warehouse.DoingInventory)
                ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

            bool PickingListUnified = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.UnifiedPickingList;




            if (ModelState.IsValid)
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    Model.PickingList pickingList = new Model.PickingList();
                    List<PickingListItem> LstPickinItems = new List<PickingListItem>();

                    int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);

                    pickingList.NewPinckingListV2(vm, Folio, CurrentUserId, true, PickingListUnified);
                    _PickingListRepository.Add(pickingList);
                    _unitOfWork.Commit();
                    PickingListId = pickingList.Id;

                    #region VersionII
                    var ItemsToProcess = vm.Lst_PickingListItem.Where(a => a.QuantityPickingList > 0).ToList();
                    foreach (var item in ItemsToProcess)
                    {
                        item.QuantityToBeSupplied = item.QuantityPickingList;


                            var dataItemSale = SaleData.SaleItem.Where(a => a.Id == item.SA_SaleItemId.Value).FirstOrDefault();

                        if (dataItemSale == null)
                        {
                            ModelState.AddModelError("", string.Format("{0} ({1}{2})", Resource.AnUnexpectedError, SaleData.Id, item.SA_SaleItemId));
                            goto _return;

                        }


                        if (dataItemSale.Article.Gift == false)
                        {
                            dataItemSale.QuantityPickingList += item.QuantityToBeSupplied.Value;
                            _SaleItemRepository.Edit(dataItemSale);
                        }

                        PickingListItem PickingItem = new PickingListItem
                        {
                            Pil_PickingListId_FK = PickingListId
                        };
                        PickingItem.NewPickingListItem(item, CurrentUserId, true, PickingListUnified);

                        //////////////
                        foreach (var ItemLot in item.Lst_PickingListItemLotVM.Where(a => a.QuantitySupplied > 0))
                        {
                                var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == ItemLot.LotId&& a.CurrentQuantity>=ItemLot.QuantitySupplied && a.CurrentQuantity>0 && a.Finished==false);

                            if (Lots == null)
                            {
                                ModelState.AddModelError("", string.Format("{0}({1}): {2} {3}", ItemLot.Serie, ItemLot.LotId,Resource.Serie, Resource.NotFound));
                                goto _return;
                            }


                                    PickingListItemLot _lot = new PickingListItemLot()
                                    {
                                        WHS_WarehouseLotItemId_FK = ItemLot.LotId.Value
                                        ,
                                        Quantity = ItemLot.QuantitySupplied.Value
                                        ,
                                        Created_Date = DateTime.Now
                                        ,
                                        Created_User = CurrentUserId
                                    };

                                    Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - ItemLot.QuantitySupplied.Value, CurrentUserId);
                                    Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - ItemLot.QuantitySupplied.Value, CurrentUserId);

                                    PickingItem.PickingListItemLot.Add(_lot);

                                    #region Historico

                                    decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    Warehouse_Historical historical = new Warehouse_Historical();
                                    historical.AddWarehouseHistorical(Lots, 1, pickingList.Id, (Lots.CurrentQuantity + ItemLot.QuantitySupplied.Value), ItemLot.QuantitySupplied.Value, false, CurrentUserId, pickingList.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + ItemLot.QuantitySupplied.Value, AverageCost, AverageCost);
                                    _Warehouse_HistoricalRepository.Add(historical);

                                    #endregion

                                    #region Reservados

                                    var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == ItemLot.LotId.Value).FirstOrDefault();
                                    if (reserva == null)
                                    {
                                        Warehouse_Reserved reserved = new Warehouse_Reserved();
                                        reserved.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantitySupplied.Value, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                                        _Warehouse_ReservedRepository.Add(reserved);
                                    }
                                    else
                                    {
                                        reserva.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantitySupplied.Value, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);
                                        //_Warehouse_ReservedRepository.Edit(reserva);
                                    }

                                    #endregion



                        }

                        /////////////


                        #region Respaldfo menjo de lots e historico
                        //foreach (var ItemLot in item.Lst_PickingListItemLotVM.Where(a => a.QuantitySupplied > 0 || a.IsItChecked == true))
                        //{



                        //    bool AddItemLot = false;

                        //    if (ItemLot.ThisProductHasSeries == true)
                        //        AddItemLot = (ItemLot.IsItChecked == true);
                        //    else
                        //        AddItemLot = true;


                        //    if (ItemLot.QuantitySupplied != null && ItemLot.QuantitySupplied > 0 && AddItemLot)
                        //    {
                        //        var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == ItemLot.LotId.Value, a => a.Warehouse_Lot.WarehouseItem.Article);
                        //        if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= ItemLot.QuantitySupplied)
                        //        {
                        //            PickingListItemLot _lot = new PickingListItemLot()
                        //            {
                        //                WHS_WarehouseLotItemId_FK = ItemLot.LotId.Value
                        //                ,
                        //                Quantity = ItemLot.QuantitySupplied.Value
                        //                ,
                        //                Created_Date = DateTime.Now
                        //                ,
                        //                Created_User = CurrentUserId
                        //            };

                        //            Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - ItemLot.QuantitySupplied.Value, CurrentUserId);
                        //            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - ItemLot.QuantitySupplied.Value, CurrentUserId);

                        //            //_Warehouse_LotItemRepository.Edit(Lots);
                        //            PickingItem.PickingListItemLot.Add(_lot);

                        //            #region Historico

                        //            decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        //            Warehouse_Historical historical = new Warehouse_Historical();
                        //            historical.AddWarehouseHistorical(Lots, 1, pickingList.Id, (Lots.CurrentQuantity + ItemLot.QuantitySupplied.Value), ItemLot.QuantitySupplied.Value, false, CurrentUserId, pickingList.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + ItemLot.QuantitySupplied.Value, AverageCost, AverageCost);
                        //            _Warehouse_HistoricalRepository.Add(historical);

                        //            #endregion

                        //            #region Reservados

                        //            var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == ItemLot.LotId.Value).FirstOrDefault();
                        //            if (reserva == null)
                        //            {
                        //                Warehouse_Reserved reserved = new Warehouse_Reserved();
                        //                reserved.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantitySupplied.Value, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                        //                _Warehouse_ReservedRepository.Add(reserved);
                        //            }
                        //            else
                        //            {
                        //                reserva.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantitySupplied.Value, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);
                        //                //_Warehouse_ReservedRepository.Edit(reserva);
                        //            }

                        //            #endregion
                        //        }
                        //        //_unitOfWork.Commit();
                        //    }
                        //}

                        #endregion


                        LstPickinItems.Add(PickingItem);



                    }
                    #endregion

                    if (LstPickinItems.Count == 0)
                    {
                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                        goto _return;
                    }
                    _PickingListItemRepository.AddRange(LstPickinItems);

                    ///Full PickingList
                    if (SaleData.SaleItem.Any(a => a.Quantity > a.QuantityPickingList))
                        SaleData.SA_StatusId_FK = 4;
                    else
                        SaleData.SA_StatusId_FK = 5;

                    _unitOfWork.Commit();
                    scope.Complete();
                }


                if (PickingListUnified)//PickingList Unificado
                    _NotificationServices.AuthorizedPickingList(PickingListId, Resource.Accepted);
                else
                    _NotificationServices.NewPickingList(PickingListId);

                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PickingListId, CurrentUserId, CurrentCompanyId);

                return RedirectToAction("Index");
            }
        }
        catch (Exception e)
        {
            ModelState.AddModelError("", Resource.AnUnexpectedError); 
        }
        */
            #endregion


            var Company = _Company.GetSingle(x => x.Id == CurrentCompanyId);
            //_return:
            ViewBag.Action = "NewPinckingListV2";
            ViewBag.Title = Resource.New + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true, true);
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            ViewBag.IsSeriesPresentationByList = Company.CompanySystemAlteration.IsSeriesPresentationByList;
            ViewBag.SurplusesPercentage = Company.CompanySystemAlteration.PickingListWithSurplusesPercentage;
            ViewBag.ManageCases = Company.CompanySystemAlteration.RequiredBoxesAtRecepcion;
            bool InEnglish = Company.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            return View("NewPinckingList", vm);
        }


        public ActionResult NewPickingListWithScanner()
        {

            ViewBag.Action = "NewPickingListWithScanner";
            ViewBag.SalesReadyForPicking = GetSalesReadyForPicking();
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);


            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.PickingList);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewPickingListWithScanner(PickingListVM vm)
        {

            try
            {
                var data = _SaleRepository.FindBy(a => a.Id == vm.SA_SaleId).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                #region Validations



                if (vm != null)
                {
                    if (vm.Lst_PickingListItem != null)
                    {
                        if (!vm.Lst_PickingListItem.Any(a => a.QuantityPickingList > 0))
                            ModelState.AddModelError("Lst_PickingListItem", Resource.ErrorQuantityPickingList);
                    }
                }

                for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
                {
                    var item = vm.Lst_PickingListItem[i];
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;

                        if (item.Lst_PickingListItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_PickingListItemLotVM.Where(a => a.QuantitySupplied != null && a.QuantitySupplied > 0))
                            {


                                var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);
                                if (Lots.Finished || Lots.CurrentQuantity <= 0)
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPicking);

                                if (Lots.CurrentQuantity < item2.QuantitySupplied || Lots.CurrentQuantity < (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                {
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPicking);
                                    vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                }

                                if (Lots.Consolidated == true)
                                {
                                    vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingConsolidated);
                                }

                            }
                        }

                    }


                }

                foreach (var item in vm.Lst_PickingListItem)
                {
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;


                        //Lst_PickingListItem[0].QuantityPickingList

                        if (item.Lst_PickingListItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_PickingListItemLotVM)
                            {
                                if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0)
                                {
                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);
                                    if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.QuantitySupplied && Lots.CurrentQuantity <= (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                        ModelState.AddModelError("", Resource.ErrorPicking);

                                    if (Lots.Consolidated == true)
                                        ModelState.AddModelError("", Resource.ErrorPickingConsolidated);

                                    if (Lots.Finished)
                                        ModelState.AddModelError("", string.Format("{0}:{1} {2}({3})", Resource.Error, Resource.Lot, Resource.Finished, Lots.Warehouse_Lot.Lot));
                                }
                            }
                        }

                    }
                }

                #endregion

                bool PickingListUnified = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.UnifiedPickingList;
                if (ModelState.IsValid)
                {
                    int PickingListId = 0;
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);
                        Model.PickingList pickingList = new Model.PickingList();
                        pickingList.NewPinckingListV2(vm, Folio, CurrentUserId, true);

                        //se finaliza el picking de manera automatica(picking unificado)
                        if (PickingListUnified)//PickingList Unificado
                        {
                            pickingList.SA_StatusId_FK = 110;
                            pickingList.Modified_Date = DateTime.Now;
                            pickingList.Modified_User = CurrentUserId;
                        }

                        _PickingListRepository.Add(pickingList);
                        _unitOfWork.Commit();

                        #region VersionII
                        foreach (var item in vm.Lst_PickingListItem.Where(a => a.QuantityPickingList != null && a.QuantityPickingList > 0))
                        {
                            item.QuantityToBeSupplied = item.QuantityPickingList;

                            if (item.QuantityToBeSupplied != null && item.QuantityToBeSupplied > 0)
                            {
                                var dataItemSale = data.SaleItem.Where(a => a.Id == item.SA_SaleItemId.Value).FirstOrDefault();


                                if (dataItemSale != null)
                                {
                                    var gift = _ArticleRepository.GetSingle(a => a.Id == item.ArticleId && a.Cat_CompanyId_FK == CurrentCompanyId);

                                    if (gift == null || !gift.Gift)
                                    {
                                        dataItemSale.QuantityPickingList += item.QuantityToBeSupplied.Value;
                                        _SaleItemRepository.Edit(dataItemSale);
                                    }

                                    PickingListItem LstItem = new PickingListItem();
                                    LstItem.NewPickingListItem(item, CurrentUserId, true);
                                    LstItem.Pil_PickingListId_FK = pickingList.Id;

                                    if (PickingListUnified)//PickingList Unificado
                                    {
                                        ///aqui se surte el picking 
                                        LstItem.AssortedQuantity = item.QuantityPickingList;
                                        LstItem.Modified_Date = DateTime.Now;
                                        LstItem.Modified_User = CurrentUserId;
                                    }

                                    _PickingListItemRepository.Add(LstItem);
                                    _unitOfWork.Commit();

                                    foreach (var item2 in item.Lst_PickingListItemLotVM)
                                    {
                                        bool AddItemLot = false;

                                        if (item2.ThisProductHasSeries == true)
                                            AddItemLot = (item2.IsItChecked == true);
                                        else
                                            AddItemLot = true;


                                        if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0 && AddItemLot)
                                        {
                                            var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value, a => a.Warehouse_Lot.WarehouseItem.Article);
                                            if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= item2.QuantitySupplied)
                                            {
                                                PickingListItemLot _lot = new PickingListItemLot()
                                                {
                                                    Pil_PickingListItemId_FK = LstItem.Id
                                                    ,
                                                    WHS_WarehouseLotItemId_FK = item2.LotId.Value
                                                    ,
                                                    Quantity = item2.QuantitySupplied.Value
                                                    ,
                                                    Created_Date = DateTime.Now
                                                    ,
                                                    Created_User = CurrentUserId
                                                };

                                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - item2.QuantitySupplied.Value, CurrentUserId);
                                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - item2.QuantitySupplied.Value, CurrentUserId);

                                                _Warehouse_LotItemRepository.Edit(Lots);
                                                _PickingListItemLotRepository.Add(_lot);

                                                #region Historico

                                                decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                Warehouse_Historical historical = new Warehouse_Historical();
                                                historical.AddWarehouseHistorical(Lots, 1, pickingList.Id, (Lots.CurrentQuantity + item2.QuantitySupplied.Value), item2.QuantitySupplied.Value, false, CurrentUserId, pickingList.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + item2.QuantitySupplied.Value, AverageCost, AverageCost);
                                                _Warehouse_HistoricalRepository.Add(historical);

                                                #endregion

                                                #region Reservados

                                                var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == item2.LotId.Value).FirstOrDefault();
                                                if (reserva == null)
                                                {
                                                    Warehouse_Reserved reserved = new Warehouse_Reserved();
                                                    reserved.UpdateWarehouseReserved(item2.LotId.Value, item2.QuantitySupplied.Value, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                                                    _Warehouse_ReservedRepository.Add(reserved);
                                                }
                                                else
                                                {
                                                    reserva.UpdateWarehouseReserved(item2.LotId.Value, item2.QuantitySupplied.Value, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);
                                                    _Warehouse_ReservedRepository.Edit(reserva);
                                                }

                                                #endregion
                                            }
                                            _unitOfWork.Commit();
                                        }
                                    }
                                }
                            }

                        }
                        #endregion

                        ///Full PickingList
                        if (data.SaleItem.Any(a => a.Quantity > a.QuantityPickingList))
                            data.SA_StatusId_FK = 4;
                        else
                            data.SA_StatusId_FK = 5;

                        _unitOfWork.Commit();
                        PickingListId = pickingList.Id;
                        scope.Complete();
                    }

                    
                    if (PickingListUnified)//PickingList Unificado
                        _NotificationServices.AuthorizedPickingList(PickingListId, Resource.Accepted);
                    else
                        _NotificationServices.NewPickingList(PickingListId);

                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PickingListId, CurrentUserId, CurrentCompanyId);
                    return RedirectToAction("Index");

                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "NewPickingListWithScanner";
            ViewBag.SalesReadyForPicking = GetSalesReadyForPicking();
            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);

            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.PickingList);

            return View("NewPickingListWithScanner", vm);
        }

        /// <summary>
        /// picking with HH and Bar Codes GS1-128
        /// Id=Id to edit(Picking as a Draf)
        /// </summary>
        /// <returns></returns>
        public ActionResult NewPickingListWithScannerV2(int? SaleId)
        {
            var vm = new PickingListVM();
            if (SaleId != null)
            {
               var saleData= _SaleRepository.FindBy(a => a.Id == SaleId && a.Cat_CompanyId_FK == CurrentCompanyId)
                                            .FirstOrDefault();

                if(saleData.PickingList.Any(a=>a.ItsADraft && a.SA_StatusId_FK == 100))
                {
                   var PickingData= saleData.PickingList.FirstOrDefault(a => a.ItsADraft && a.SA_StatusId_FK == 100);
                    if (PickingData != null)
                        return RedirectToAction("EditPickingListWithScannerV2", "PickingListV2", new { Id = PickingData.Id })  ;
                    
                }

                vm = new PickingListVM(saleData, saleData.Company.CompanyStartFolio.PrefixSale)
                {
                    Lst_PickingListItem = GetPickingListItemBySale(SaleId.Value)
                };
            }
                
            ViewBag.Action = "NewPickingListWithScannerV2";
            ViewBag.SalesReadyForPicking = GetSalesReadyForPicking(SaleId);
            ViewBag.Title =string.Format("{0} {1}", Resource.New , Resource.PickingList);
           var _CompanySystemAlteration=  _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            decimal PercentageExcess = ((decimal)_CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;
            ViewBag.PercentageExcessAllowed = PercentageExcess;
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewPickingListWithScannerV2(PickingListVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;
            

            var SaleData = _SaleRepository.FindBy(a => a.Id == vm.SA_SaleId && 
                                                       a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4))
                .Include(a=>a.PickingList)
                                           .FirstOrDefault();

            if (SaleData == null)
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            if (vm.SaveAsDraft)
            {
               var AnyDraft= SaleData.PickingList.Any(a => a.ItsADraft && a.SA_StatusId_FK == 100);
                if (AnyDraft)
                    ModelState.AddModelError("", Resource.ADraftAlreadyExists);
                
            }


            vm.WHS_WarehouseId = SaleData.WHS_WarehouseId_FK;

            var SaleItemsId = vm.Lst_PickingListItem.Where(a => a.QuantityPickingList > 0)
                                                    .Select(a => a.SA_SaleItemId)
                                                    .ToList();


            if(SaleItemsId.Count==0)
            {
                ModelState.AddModelError("", Resource.YouMustAddOneArticle);
                goto _return;
            }


            var SaleItemsData = _SaleItemRepository.FindBy(a => SaleItemsId.Contains(a.Id))
                                                    .ToList();

            decimal PercentageExcess = ((decimal)SaleData.Company.CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;

            for (int i=0; i< vm.Lst_PickingListItem.Count; i++)
            {
                vm.Lst_PickingListItem[i].JsonLots = "";
                if (vm.Lst_PickingListItem[i].QuantityPickingList <= 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                    continue;

                var SaleItemData = SaleItemsData.Where(a => a.Id == vm.Lst_PickingListItem[i].SA_SaleItemId).FirstOrDefault(); ;

                if (SaleItemData == null)
                {
                    ModelState.AddModelError($"Lst_PickingListItem[{i}].Article", Resource.NoDataFound);
                    continue;
                }

                decimal ExcessAllowed = SaleItemData.Quantity * PercentageExcess;

                decimal LimiteSuperior = SaleItemData.Quantity + ExcessAllowed;
                decimal LimiteInferior = SaleItemData.Quantity - ExcessAllowed;

                if(vm.Lst_PickingListItem[i].QuantityPickingList> LimiteSuperior)
                    ModelState.AddModelError($"Lst_PickingListItem[{i}].QuantityPickingList", Resource.ExceedsTheAmountRequested);

                if (vm.Lst_PickingListItem[i].Lst_DataLabelVM != null && vm.Lst_PickingListItem[i].Lst_DataLabelVM.Count > 0)
                {
                    vm.Lst_PickingListItem[i].Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();

                    List<Warehouse_LotItem> LotsData = new List<Warehouse_LotItem>();

                   

                    LotsData = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == SaleItemData.Cat_ArticleId_FK &&
                                                             a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == vm.WHS_WarehouseId &&
                                                             a.Finished == false &&
                                                             a.CurrentQuantity > 0
                                                             ).ToList();

                    if (LotsData.Sum(a => a.CurrentQuantity) < vm.Lst_PickingListItem[i].Lst_DataLabelVM.Sum(a => a.Weight))
                    {
                        ModelState.AddModelError($"Lst_PickingListItem[{i}].QuantityPickingList", Resource.QuantityExceedsInventory);
                        continue;
                    }

                        if (SaleItemData.Article.Expire)
                        LotsData.OrderBy(a => a.ExpireDate);
                    else
                        LotsData.OrderBy(a => a.Warehouse_Lot.Lot);


                    decimal QtyRequest = vm.Lst_PickingListItem[i].QuantityPickingList??0;

                    var LotsToUse= new List<PickingListItemLotVM>(); 
                    foreach (var LotData in LotsData)
                    {
                        if (QtyRequest <=0)
                            break;

                        if (LotData.CurrentQuantity < QtyRequest)
                        {
                            QtyRequest -= LotData.CurrentQuantity;
                            LotsToUse.Add(new PickingListItemLotVM()
                            {
                                QuantitySupplied = LotData.CurrentQuantity,
                                LotId = LotData.WHS_WarehouseLotId_FK,
                                WHS_WarehouseLotItemId = LotData.Id,


                            });
                        }
                        else
                        {
                            
                            LotsToUse.Add(new PickingListItemLotVM()
                            {
                                QuantitySupplied = QtyRequest,
                                LotId = LotData.WHS_WarehouseLotId_FK,
                                WHS_WarehouseLotItemId = LotData.Id,
                            });
                            QtyRequest = 0;
                        }

                        
                    }

                    vm.Lst_PickingListItem[i].Lst_PickingListItemLotVM = LotsToUse;



                }

            }
            if (!ModelState.IsValid)
                goto _return;
            
            if (NewPinckingListV3(vm))
                return RedirectToAction("Index");





            _return:
            ViewBag.ShowWarningValidation = ModelState.IsValid == false;
            ViewBag.Action = "NewPickingListWithScannerV2";
            ViewBag.SalesReadyForPicking = GetSalesReadyForPicking();
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.PickingList);
            var _CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            decimal _PercentageExcess = ((decimal)_CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;
            ViewBag.PercentageExcessAllowed = _PercentageExcess;
            return View(vm);

        }

        public ActionResult EditPickingListWithScannerV2(int Id)
        {
           
                PickingListVM vm = new PickingListVM();
                var PickingListData = _PickingListRepository.FindBy(a => a.Id == Id &&
                                                       a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       a.SA_StatusId_FK == 100 && a.ItsADraft)
                                           .FirstOrDefault();

            if (PickingListData == null)
                return RedirectToAction("Index");


            var StarFOlio = PickingListData.Sale.Company.CompanyStartFolio;
            int WarehouseId = PickingListData.Sale.WHS_WarehouseId_FK;


           var SaleItemIds= PickingListData.PickingListItem.Select(a => a.SA_SaleItemId_FK);
           var saleItems= PickingListData.Sale.SaleItem.Where(a => !SaleItemIds.Contains(a.Id))
                                          .ToList();

            vm = new PickingListVM(PickingListData,false,false);



            var vm2 = new PickingListVM(PickingListData.Sale, PickingListData.Sale.Company.CompanyStartFolio.PrefixSale);


            vm2.Lst_PickingListItem = vm2.Lst_PickingListItem.Where(a => !SaleItemIds.Contains(a.SA_SaleItemId.Value))
                                                            .ToList();

            foreach (var item in vm2.Lst_PickingListItem)
            {
                var DataLots = _Warehouse_LotRepository.GetAvalaibleLotsByItem(WarehouseId, item.ArticleId.Value);
                var Lots = new List<PickingListItemLotVM>();

                foreach (var lot in DataLots)
                    foreach (var item2 in lot.Warehouse_LotItem.Where(a => a.Consolidated != false))
                        Lots.Add(new PickingListItemLotVM(item2, lot.Lot));
                item.Lst_PickingListItemLotVM = Lots;



            }

            foreach (var item in vm.Lst_PickingListItem)
            {
                item.ArticleAvailableInStore += item.QuantityPickingList;
                

                foreach (var lot in item.Lst_PickingListItemLotVM)
                {
                    lot.Existence += lot.Quantity;
                }


                var LotsId= item.Lst_PickingListItemLotVM.Select(a => a.LotId);
                var DataLots = _Warehouse_LotRepository.GetAvalaibleLotsByItem(WarehouseId, item.ArticleId.Value)
                    .Where(a => !LotsId.Contains(a.Id)
                    )
                                                       .AsNoTracking()
                                                       .ToList();
                var Lots = new List<PickingListItemLotVM>();

                foreach (var lot in DataLots)
                    foreach (var item2 in lot.Warehouse_LotItem.Where(a => a.Consolidated != false))
                        Lots.Add(new PickingListItemLotVM(item2, lot.Lot));
                item.Lst_PickingListItemLotVM.AddRange(Lots);

              

            }

            vm.Lst_PickingListItem.AddRange(vm2.Lst_PickingListItem);

            var pallets = vm.Lst_PickingListItem
                         .Where(x => x.Lst_DataLabelVM != null)
                         .SelectMany(x => x.Lst_DataLabelVM)
                         .Where(x => x.Pallet.HasValue)
                         .Select(x => x.Pallet.Value)
                         .Distinct()
                         .OrderBy(x => x)
                         .ToList();

            ViewBag.Pallets = CbmPallets(pallets);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PickingList);
            var _CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            decimal PercentageExcess = ((decimal)_CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;
            ViewBag.PercentageExcessAllowed = PercentageExcess;
            return View("NewPickingListWithScannerV2", vm);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPickingListWithScannerV2(PickingListVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;

            var PickingListData = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK == 100 && a.ItsADraft)
                .FirstOrDefault();
            if(PickingListData==null)
                ModelState.AddModelError("", string.Format("{0} -1", Resource.AnUnexpectedError));

            var SaleData = _SaleRepository.FindBy(a => a.Id == vm.SA_SaleId &&
                                                       a.Cat_CompanyId_FK == CurrentCompanyId
                                                      )
                                           .FirstOrDefault();

            if (SaleData == null)
                ModelState.AddModelError("", Resource.AnUnexpectedError);




            vm.WHS_WarehouseId = SaleData.WHS_WarehouseId_FK;

            var SaleItemsId = vm.Lst_PickingListItem.Where(a => a.QuantityPickingList > 0)
                                                    .Select(a => a.SA_SaleItemId)
                                                    .ToList();


            if (SaleItemsId.Count == 0)
            {
                ModelState.AddModelError("", Resource.YouMustAddOneArticle);
                goto _return;
            }


            var SaleItemsData = _SaleItemRepository.FindBy(a => SaleItemsId.Contains(a.Id))
                                                    .ToList();

            decimal PercentageExcess = ((decimal)SaleData.Company.CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;

            for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
            {
                vm.Lst_PickingListItem[i].JsonLots = "";
                if (vm.Lst_PickingListItem[i].QuantityPickingList <= 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                    continue;

                var SaleItemData = SaleItemsData.Where(a => a.Id == vm.Lst_PickingListItem[i].SA_SaleItemId).FirstOrDefault(); ;

                if (SaleItemData == null)
                {
                    ModelState.AddModelError($"Lst_PickingListItem[{i}].Article", Resource.NoDataFound);
                    continue;
                }
                

                decimal ExcessAllowed = SaleItemData.Quantity * PercentageExcess;

                decimal LimiteSuperior = SaleItemData.Quantity + ExcessAllowed;
                decimal LimiteInferior = SaleItemData.Quantity - ExcessAllowed;

                if (vm.Lst_PickingListItem[i].QuantityPickingList > LimiteSuperior)
                    ModelState.AddModelError($"Lst_PickingListItem[{i}].QuantityPickingList", Resource.ExceedsTheAmountRequested);

                if (vm.Lst_PickingListItem[i].Lst_DataLabelVM != null && vm.Lst_PickingListItem[i].Lst_DataLabelVM.Count > 0)
                {
                    vm.Lst_PickingListItem[i].Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();

                    List<Warehouse_LotItem> LotsData = new List<Warehouse_LotItem>();



                    LotsData = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == SaleItemData.Cat_ArticleId_FK &&
                                                             a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == vm.WHS_WarehouseId &&
                                                             a.Finished == false &&
                                                             a.CurrentQuantity > 0
                                                             ).ToList();
                    int PickingItemIdToFind = vm.Lst_PickingListItem[i].Id.Value;

                   var Reservado= _PickingListItemLotRepository.FindBy(a => a.Pil_PickingListItemId_FK == PickingItemIdToFind)
                                                                .Select(a => a.Quantity)
                                                                .DefaultIfEmpty(0)
                                                                .Sum();

                    if (LotsData.Sum(a => a.CurrentQuantity)+ Reservado < vm.Lst_PickingListItem[i].Lst_DataLabelVM.Sum(a => a.Weight))
                    {
                        ModelState.AddModelError($"Lst_PickingListItem[{i}].QuantityPickingList", Resource.QuantityExceedsInventory);
                        continue;
                    }

                    if (SaleItemData.Article.Expire)
                        LotsData.OrderBy(a => a.ExpireDate);
                    else
                        LotsData.OrderBy(a => a.Warehouse_Lot.Lot);

                    ///hasta aqui
                    decimal QtyRequest = vm.Lst_PickingListItem[i].QuantityPickingList ?? 0;

                    var LotsToUse = new List<PickingListItemLotVM>();
                    foreach (var LotData in LotsData)
                    {
                        if (QtyRequest <= 0)
                            break;

                        if (LotData.CurrentQuantity < QtyRequest)
                        {
                            QtyRequest -= LotData.CurrentQuantity;
                            LotsToUse.Add(new PickingListItemLotVM()
                            {
                                QuantitySupplied = LotData.CurrentQuantity,
                                LotId = LotData.WHS_WarehouseLotId_FK,
                                WHS_WarehouseLotItemId = LotData.Id,


                            });
                        }
                        else
                        {

                            LotsToUse.Add(new PickingListItemLotVM()
                            {
                                QuantitySupplied = QtyRequest,
                                LotId = LotData.WHS_WarehouseLotId_FK,
                                WHS_WarehouseLotItemId = LotData.Id,
                            });
                            QtyRequest = 0;
                        }


                    }

                    vm.Lst_PickingListItem[i].Lst_PickingListItemLotVM = LotsToUse;



                }

            }



            if (!ModelState.IsValid)
                goto _return;

            using (TransactionScope scope = new TransactionScope())
            {
                int FOlioBackup = PickingListData.Folio;
                ReleaseLotsFromPicking(PickingListData.Id, true, $"Draft Folio:{PickingListData.Folio}", true);


                for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
                {
                    vm.Lst_PickingListItem[i].JsonLots = "";
                    if (vm.Lst_PickingListItem[i].QuantityPickingList <= 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                        continue;

                    var SaleItemData = SaleItemsData.Where(a => a.Id == vm.Lst_PickingListItem[i].SA_SaleItemId).FirstOrDefault(); ;

                    
                    if (vm.Lst_PickingListItem[i].Lst_DataLabelVM != null && vm.Lst_PickingListItem[i].Lst_DataLabelVM.Count > 0)
                    {
                        vm.Lst_PickingListItem[i].Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();

                        List<Warehouse_LotItem> LotsData = new List<Warehouse_LotItem>();



                        LotsData = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == SaleItemData.Cat_ArticleId_FK &&
                                                                 a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == vm.WHS_WarehouseId &&
                                                                 a.Finished == false &&
                                                                 a.CurrentQuantity > 0
                                                                 ).ToList();

                        int PickingItemIdToFind = vm.Lst_PickingListItem[i].Id.Value;

                        var Reservado = _PickingListItemLotRepository.FindBy(a => a.Pil_PickingListItemId_FK == PickingItemIdToFind)
                            .Select(a=>a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();


                        if (SaleItemData.Article.Expire)
                            LotsData.OrderBy(a => a.ExpireDate);
                        else
                            LotsData.OrderBy(a => a.Warehouse_Lot.Lot);

                        ///hasta aqui
                        decimal QtyRequest = vm.Lst_PickingListItem[i].QuantityPickingList ?? 0;

                        var LotsToUse = new List<PickingListItemLotVM>();
                        foreach (var LotData in LotsData)
                        {
                            if (QtyRequest <= 0)
                                break;

                            if (LotData.CurrentQuantity < QtyRequest)
                            {
                                QtyRequest -= LotData.CurrentQuantity;
                                LotsToUse.Add(new PickingListItemLotVM()
                                {
                                    QuantitySupplied = LotData.CurrentQuantity,
                                    LotId = LotData.WHS_WarehouseLotId_FK,
                                    WHS_WarehouseLotItemId = LotData.Id,


                                });
                            }
                            else
                            {

                                LotsToUse.Add(new PickingListItemLotVM()
                                {
                                    QuantitySupplied = QtyRequest,
                                    LotId = LotData.WHS_WarehouseLotId_FK,
                                    WHS_WarehouseLotItemId = LotData.Id,
                                });
                                QtyRequest = 0;
                            }


                        }

                        vm.Lst_PickingListItem[i].Lst_PickingListItemLotVM = LotsToUse;



                    }

                }



                if (NewPinckingListV3(vm, FOlioBackup))
                {
                    scope.Complete();
                    return RedirectToAction("Index");
                }
                

            }





        _return:
            ViewBag.ShowWarningValidation = ModelState.IsValid == false;
            ViewBag.Action = "EditPickingListWithScannerV2";
            ViewBag.SalesReadyForPicking = GetSalesReadyForPicking();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PickingList);
            var _CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            decimal _PercentageExcess = ((decimal)_CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;
            ViewBag.PercentageExcessAllowed = _PercentageExcess;
            return View("NewPickingListWithScannerV2",vm);
        }



        public ActionResult SupplyPickingListV2(int Id)
        {
            PickingListVM vm = new PickingListVM();

            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 100).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");


                vm = new PickingListVM(data, false);
                ViewBag.WarehoueDoingInventory = data.Sale.Warehouse.DoingInventory;
            }
            catch
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "SupplyPickingListV2";

            ViewBag.Title = Resource.Supply + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("NewPinckingList", vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SupplyPickingListV2(PickingListVM vm)
        {
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK == 100).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                foreach (var item in vm.Lst_PickingListItem)
                {
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;
                    }
                }

                ViewBag.WarehoueDoingInventory = data.Sale.Warehouse.DoingInventory;


                if (data.Sale.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {

                        #region Version2
                        foreach (var item in vm.Lst_PickingListItem)
                        {
                            var pickitem = data.PickingListItem.Where(a => a.Id == item.Id).FirstOrDefault();

                            if (pickitem != null)
                            {
                                foreach (var item2 in item.Lst_PickingListItemLotVM)
                                {
                                    pickitem.Accepted = item.Accepted.Value;

                                    if (item.Accepted == true)
                                        pickitem.AssortedQuantity = pickitem.Quantity;

                                    pickitem.ObservationAarehouse = item.ObservationAarehouse;
                                    pickitem.Modified_User = CurrentUserId;
                                    pickitem.Modified_Date = DateTime.Now;
                                    _PickingListItemRepository.Edit(pickitem);

                                    _unitOfWork.Commit();
                                }
                            }
                        }

                        if (data.PickingListItem.Any(a => a.Accepted == false))
                        {
                            data.SA_StatusId_FK = 120;

                            foreach (var item in data.PickingListItem)
                            {

                                if (item.SaleItem.QuantityPickingList != 0)
                                {
                                    item.SaleItem.QuantityPickingList -= item.Quantity;
                                    item.SaleItem.Sale.SA_StatusId_FK = 4;


                                    _SaleItemRepository.Edit(item.SaleItem);
                                    _SaleRepository.Edit(item.SaleItem.Sale);

                                    foreach (var lot in item.PickingListItemLot)
                                    {
                                        #region Historico
                                        decimal AverageCost = lot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                        Warehouse_Historical historical = new Warehouse_Historical();
                                        historical.AddWarehouseHistorical(lot.Warehouse_LotItem, 1, data.Id, lot.Warehouse_LotItem.CurrentQuantity, lot.Quantity, true, CurrentUserId, data.Folio, lot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                        _Warehouse_HistoricalRepository.Add(historical);

                                        lot.Warehouse_LotItem.CurrentQuantity += lot.Quantity;
                                        lot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity += lot.Quantity;
                                        lot.Warehouse_LotItem.Finished = false;

                                        _Warehouse_LotItemRepository.Edit(lot.Warehouse_LotItem);

                                        #endregion

                                        #region Reservados

                                        var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == lot.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                        if (reserva != null && reserva.Quantity >= lot.Quantity)
                                        {
                                            reserva.UpdateWarehouseReserved(lot.Id, lot.Quantity, reserva.Quantity, 1, data.Id, CurrentUserId, false, false, data.Folio);
                                            _Warehouse_ReservedRepository.Edit(reserva);
                                        }
                                        #endregion
                                    }
                                }
                            }
                        }

                        else
                            data.SA_StatusId_FK = 110;
                        #endregion

                        _unitOfWork.Commit();
                        scope.Complete();
                    }

                    if (data.PickingListItem.Any(a => a.Accepted == false))
                        _NotificationServices.AuthorizedPickingList(data.Id, Resource.Rejected);
                    else
                        _NotificationServices.AuthorizedPickingList(data.Id, Resource.Accepted);

                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, data.Id, CurrentUserId, CurrentCompanyId);

                    return RedirectToAction("Index");

                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "SupplyPickingListV2";

            ViewBag.Title = Resource.Supply + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("NewPinckingList", vm);

        }

        public ActionResult SupplyPickingListWithScanner(int Id)
        {
            PickingListScannerVM vm = new PickingListScannerVM();
            try
            {
                Model.PickingList PIL = new Model.PickingList();
                if (_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                {
                      PIL = _PickingListRepository.FindBy(a => a.Id == Id && (a.SA_StatusId_FK == 100 || a.SA_StatusId_FK == 140)).FirstOrDefault(); 
                }
                else
                {
                      PIL = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 100).FirstOrDefault(); 
                }
                if (PIL == null)
                    return RedirectToAction("Index");
                ViewBag.WarehoueDoingInventory = PIL.Sale.Warehouse.DoingInventory;
                vm = new PickingListScannerVM(PIL);

            }
            catch { }

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
      

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SupplyPickingListWithScanner(PickingListScannerVM vm)
        {
            bool CompleteAssortment = true;
            try
            {
                var PIL = _PickingListRepository.GetSingle(a => a.Id == vm.Id && (a.SA_StatusId_FK == 100 || a.SA_StatusId_FK == 140));//.Include(a=>a.Sale.Company.CompanySystemAlteration);
                if (PIL == null)
                    return RedirectToAction("Index");

                ViewBag.WarehoueDoingInventory = PIL.Sale.Warehouse.DoingInventory;

                if (PIL.Sale.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));


                var SaleItemsData = _SaleItemRepository.FindBy(a => a.SA_SaleId_FK == PIL.SA_SaleId_FK)
                                                       .AsNoTracking()
                                                       .ToList();

                foreach (var item in vm.Item)
                {
                    //var PilLot = _PickingListItemLotRepository.GetSingle(a => a.Id == item.Id, a => a.PickingListItem);
                    var PickingLotData = _PickingListItemLotRepository.FindBy(a => a.Id == item.Id)
                                                .AsNoTracking()
                                                .FirstOrDefault();

                    if (PickingLotData.Warehouse_LotItem.Consolidated == true)
                    {
                        ModelState.AddModelError("", Resource.ErrorPickingConsolidated);
                        continue;
                    }

                    

                    var saleItemData = SaleItemsData.Where(a => a.Id == PickingLotData.PickingListItem.SA_SaleItemId_FK).FirstOrDefault();
                    var Item_UM = saleItemData.Article.Cat_UnitOfMeasureId_FK;
                    var SaleItem_UM = saleItemData.Cat_UnitOfMeasureId_FK;
                    decimal UM_ConversionEquivalent = _UnitOfMeasureConversion.GetEquivalentUMConversions(SaleItem_UM, Item_UM, saleItemData.Cat_ArticleId_FK);

                    bool UOM = Item_UM == SaleItem_UM;

                    if (!UOM && PickingLotData.Warehouse_LotItem.BoxAverangeWeight!=null && PickingLotData.Warehouse_LotItem.BoxAverangeWeight>0)
                    {


                        decimal pesoProm = PickingLotData.Warehouse_LotItem.BoxAverangeWeight.Value;
                        decimal cajas = (decimal)item.Quantity;
                        decimal inventarioLbs = (decimal)PickingLotData.Warehouse_LotItem.CurrentQuantity;

                        decimal pesoTeorico = cajas * pesoProm;
                        decimal diferencia = Math.Abs(inventarioLbs - pesoTeorico);
                        decimal umbral = pesoProm * 0.05m;


                        if (inventarioLbs==0)
                        {

                            item.QuantityBaseInventory = PickingLotData.Quantity;
                        }
                        else
                        {

                            item.QuantityBaseInventory = cajas * pesoProm;
                        }


                        //item.QuantityBaseInventory = item.Quantity * PickingLotData.Warehouse_LotItem.BoxAverangeWeight;
                    }
                    else
                    {
                        item.QuantityBaseInventory = item.Quantity * UM_ConversionEquivalent;
                    }

                    

                    //if (saleItemData != null)
                    //{
                    //    var Item_UM = saleItemData.Article.Cat_UnitOfMeasureId_FK;
                    //    var SaleItem_UM = saleItemData.Cat_UnitOfMeasureId_FK;


                    //    decimal UM_ConversionEquivalent = 1;
                    //   _UnitOfMeasureConversion.GetEquivalentUMConversions(SaleItem_UM, Item_UM,saleItemData.Cat_ArticleId_FK)

                    //    if (Item_UM != SaleItem_UM)
                    //    {
                    //        if (saleItemData.Article.UnitOfMeasureConversionByItem.Any())
                    //        {
                    //            var _Um_ConversionEquivalent= saleItemData.Article.UnitOfMeasureConversionByItem.Where(a => a.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == Item_UM)
                    //                                                                                            .FirstOrDefault();
                    //            if (_Um_ConversionEquivalent != null)
                    //            {
                    //                Um_Conversion = _Um_ConversionEquivalent.UnitOfMeasureConversion;
                    //            }

                    //        }
                    //        else
                    //        {
                    //             Um_Conversion = _UnitOfMeasureConversion.FindBy(a => a.UM_Base_UnitOfMeasureId_FK == SaleItem_UM &&
                    //                                                                       a.UM_Convert_UnitOfMeasureId_FK == Item_UM)
                    //                                                          .AsNoTracking()
                    //                                                          .FirstOrDefault();

                    //        }

                    //        if (Um_Conversion != null)
                    //            UM_ConversionEquivalent = Um_Conversion.Equivalent;


                    //    }

                    //    item.QuantityBaseInventory = item.Quantity * UM_ConversionEquivalent;
                    //}





                }  

                if(PIL.Sale.Company.CompanySystemAlteration.AutomaticInvoice && PIL.Sale.Customer.AutomaticInvoice)
                {
                    if (PIL.Sale.Incoterm.Code == "TP")
                    {
                        if (vm.InvoiceTransferInformationVM == null)
                            ModelState.AddModelError("", Resource.Required);
                        else
                        {
                            if (vm.InvoiceTransferInformationVM.AutoTransporteId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.AutoTransporteId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.IdentificacionVehicularId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.IdentificacionVehicularId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.SeguroId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.SeguroId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.TiposFiguraTransporteId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.TiposFiguraTransporteId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.DistanciaRecorrida == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.DistanciaRecorrida", Resource.Required);

                        }
                    }
                }

                var DataCompany = _Company.GetSingle(a => a.Id == CurrentCompanyId);
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    { 
                        foreach (var item in vm.Item)
                        {
                            var PilLot = _PickingListItemLotRepository.FindBy(a => a.Id == item.Id)
                                                                     .AsNoTracking()
                                                                     .FirstOrDefault();
                            if (PilLot == null)
                                CompleteAssortment = false;

                            //if (PilLot.Quantity != item.Quantity)
                            //    CompleteAssortment = false;
                            if (PilLot.Quantity != item.QuantityBaseInventory)
                                CompleteAssortment = false;

                        }

                        foreach (var item in vm.Item)
                        {
                            var PilLot = _PickingListItemLotRepository.GetSingle(a => a.Id == item.Id, a => a.PickingListItem.SaleItem.Sale);

                            if (!CompleteAssortment || (!CompleteAssortment && DataCompany.CompanySystemAlteration.AutoPick))
                            {

                                //PilLot.PickingListItem.AcceptedPinckingListItem(false, PilLot.Quantity, CurrentUserId);
                                PilLot.PickingListItem.AcceptedPinckingListItem(false, PilLot.PickingListItem.Quantity, CurrentUserId);

                                if (DataCompany.CompanySystemAlteration.AutoPick)
                                    PilLot.PickingListItem.AssortedQuantity = item.Quantity;
                                

                                #region Historico
                                decimal AverageCost = PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                //historical.AddWarehouseHistorical(PilLot.Warehouse_LotItem, 1, PIL.Id, PilLot.Warehouse_LotItem.CurrentQuantity, PilLot.Quantity, true, CurrentUserId, PIL.Folio, PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                historical.AddWarehouseHistorical(PilLot.Warehouse_LotItem, 1, PIL.Id, PilLot.Warehouse_LotItem.CurrentQuantity, PilLot.Quantity, true, CurrentUserId, PIL.Folio, PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                _Warehouse_HistoricalRepository.Add(historical);

                                PilLot.Warehouse_LotItem.CurrentQuantity += PilLot.Quantity;
                                PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity += PilLot.Quantity;
                                PilLot.Warehouse_LotItem.Finished = false;
                             

                                _Warehouse_LotItemRepository.Edit(PilLot.Warehouse_LotItem);

                                #endregion

                                #region Reservados
                                
                                    var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == PilLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                    if (PIL.ReservedItems && reserva != null && reserva.Quantity >= PilLot.Quantity)
                                    {
                                        reserva.UpdateWarehouseReserved(PilLot.Id, PilLot.Quantity, reserva.Quantity, 1, PIL.Id, CurrentUserId, false, false, PIL.Folio);
                                        _Warehouse_ReservedRepository.Edit(reserva);
                                    }
                                
                                #endregion
                            }
                            else
                            {
                                PilLot.PickingListItem.AcceptedPinckingListItem(true, item.Quantity, CurrentUserId);

                                
                            }




                            _unitOfWork.Commit();
                        }

                        if (!CompleteAssortment)
                        {
                            if (!_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                            {
                                PIL.ChangeStatusPinckingList(120, CurrentUserId);
                                _NotificationServices.AuthorizedPickingList(PIL.Id, Resource.Rejected);
                            }
                            else
                            {
                                PIL.ChangeStatusPinckingList(140, CurrentUserId);
                            }
                        }
                        else
                        {
                            PIL.ChangeStatusPinckingList(110, CurrentUserId);
                            _NotificationServices.AuthorizedPickingList(PIL.Id, Resource.Accepted);
                        }


                        _unitOfWork.Commit();
                        scope.Complete();

                       
                    }
                  
                    ClsReturnInvoice AnyError = new ClsReturnInvoice();
                    if (PIL.Sale.Company.CompanySystemAlteration.AutomaticInvoice && PIL.Sale.Customer.AutomaticInvoice)
                    {
                         AnyError = InvoicedPickingList(PIL.Id,vm.InvoiceTransferInformationVM);
                        var PickingData = _PickingListRepository.GetSingle(a => a.Id == PIL.Id);

                        if (AnyError.Error)
                        {
                            

                            PickingData.AutomaticInvoiced =false;
                            PickingData.Invoiced = false;
                            foreach (var item in PickingData.PickingListItem)
                            {
                                item.Invoiced = false;
                                _PickingListItemRepository.Edit(item);
                            }

                            
                        }
                        else
                        {
                            PickingData.AutomaticInvoiced = true;
                            PickingData.Invoiced = true;
                        }

                        _PickingListRepository.Edit(PickingData);
                        _unitOfWork.Commit();



                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PIL.Id, CurrentUserId, CurrentCompanyId);
                        return RedirectToAction("Index", new { SendMail = AnyError.Error == false, InvoiceId = AnyError.InvoiceId });
                    }

                    return RedirectToAction("Index");

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
           

            return View(vm);
        }
         
        public ActionResult SupplyPickingListWithScannerHH(int Id)
        {
            PickingListScannerVM vm = new PickingListScannerVM();
            try
            {
                Model.PickingList PIL = new Model.PickingList();
                if (_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                {
                    PIL = _PickingListRepository.FindBy(a => a.Id == Id && (a.SA_StatusId_FK == 100 || a.SA_StatusId_FK == 140)).FirstOrDefault();
                }
                else
                {
                    PIL = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 100).FirstOrDefault();
                }
                if (PIL == null)
                    return RedirectToAction("Index");
                ViewBag.WarehoueDoingInventory = PIL.Sale.Warehouse.DoingInventory;
                vm = new PickingListScannerVM(PIL);

            }
            catch { }

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SupplyPickingListWithScannerHH(PickingListScannerVM vm)
        {
            bool CompleteAssortment = true;
            try
            {
                var PIL = _PickingListRepository.FindBy(a => a.Id == vm.Id && (a.SA_StatusId_FK == 100 || a.SA_StatusId_FK == 140)).Include(a => a.Sale.Company.CompanySystemAlteration).FirstOrDefault();
                if (PIL == null)
                    return RedirectToAction("Index");

                ViewBag.WarehoueDoingInventory = PIL.Sale.Warehouse.DoingInventory;

                if (PIL.Sale.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

                foreach (var item in vm.Item)
                {
                    var PilLot = _PickingListItemLotRepository.GetSingle(a => a.Id == item.Id, a => a.PickingListItem);

                    if (PilLot.Warehouse_LotItem.Consolidated == true)
                        ModelState.AddModelError("", Resource.ErrorPickingConsolidated);
                }
                if (PIL.Sale.Company.CompanySystemAlteration.AutomaticInvoice && PIL.Sale.Customer.AutomaticInvoice)
                {
                    if (PIL.Sale.Incoterm.Code == "TP")
                    {
                        if (vm.InvoiceTransferInformationVM == null)
                            ModelState.AddModelError("", Resource.Required);
                        else
                        {
                            if (vm.InvoiceTransferInformationVM.AutoTransporteId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.AutoTransporteId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.IdentificacionVehicularId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.IdentificacionVehicularId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.SeguroId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.SeguroId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.TiposFiguraTransporteId == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.TiposFiguraTransporteId", Resource.Required);

                            if (vm.InvoiceTransferInformationVM.DistanciaRecorrida == null)
                                ModelState.AddModelError("InvoiceTransferInformationVM.DistanciaRecorrida", Resource.Required);

                        }
                    }
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        foreach (var item in vm.Item)
                        {
                            var PilLot = _PickingListItemLotRepository.GetSingle(a => a.Id == item.Id, a => a.PickingListItem);
                            if (PilLot == null)
                                CompleteAssortment = false;

                            if (PilLot.Quantity != item.Quantity)
                                CompleteAssortment = false;

                        }

                        foreach (var item in vm.Item)
                        {
                            var PilLot = _PickingListItemLotRepository.GetSingle(a => a.Id == item.Id, a => a.PickingListItem.SaleItem.Sale);

                            if (!CompleteAssortment || (!CompleteAssortment && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick))
                            {
                                if (item.Quantity == item.Requested)
                                    PilLot.PickingListItem.AcceptedPinckingListItem(false, PilLot.Quantity, CurrentUserId);

                                if (_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                                {
                                    PilLot.PickingListItem.AssortedQuantity = item.Quantity;
                                }

                                #region Historico
                                decimal AverageCost = PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                historical.AddWarehouseHistorical(PilLot.Warehouse_LotItem, 1, PIL.Id, PilLot.Warehouse_LotItem.CurrentQuantity, PilLot.Quantity, true, CurrentUserId, PIL.Folio, PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                _Warehouse_HistoricalRepository.Add(historical);

                                PilLot.Warehouse_LotItem.CurrentQuantity += PilLot.Quantity;
                                PilLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity += PilLot.Quantity;
                                PilLot.Warehouse_LotItem.Finished = false;

                                _Warehouse_LotItemRepository.Edit(PilLot.Warehouse_LotItem);

                                #endregion

                                #region Reservados

                                var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == PilLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                if (reserva != null && reserva.Quantity >= PilLot.Quantity)
                                {
                                    reserva.UpdateWarehouseReserved(PilLot.Id, PilLot.Quantity, reserva.Quantity, 1, PIL.Id, CurrentUserId, false, false, PIL.Folio);
                                    _Warehouse_ReservedRepository.Edit(reserva);
                                }
                                #endregion
                            }
                            else
                                PilLot.PickingListItem.AcceptedPinckingListItem(true, item.Quantity, CurrentUserId);

                            _unitOfWork.Commit();
                        }

                        if (!CompleteAssortment)
                        {
                            if (!_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                            {
                                PIL.ChangeStatusPinckingList(120, CurrentUserId);
                                _NotificationServices.AuthorizedPickingList(PIL.Id, Resource.Rejected);
                            }
                            else
                            {
                                PIL.ChangeStatusPinckingList(140, CurrentUserId);
                            }
                        }
                        else
                        {
                            PIL.ChangeStatusPinckingList(110, CurrentUserId);
                            _NotificationServices.AuthorizedPickingList(PIL.Id, Resource.Accepted);
                        }


                        _unitOfWork.Commit();
                        scope.Complete();


                    }

                    ClsReturnInvoice AnyError = new ClsReturnInvoice();
                    if (PIL.Sale.Company.CompanySystemAlteration.AutomaticInvoice && PIL.Sale.Customer.AutomaticInvoice)
                    {
                        AnyError = InvoicedPickingList(PIL.Id, vm.InvoiceTransferInformationVM);

                        var PickingData = _PickingListRepository.GetSingle(a => a.Id == PIL.Id);

                        PickingData.AutomaticInvoiced = AnyError.Error != true;

                        _PickingListRepository.Edit(PickingData);
                        _unitOfWork.Commit();

                        _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PIL.Id, CurrentUserId, CurrentCompanyId);
                        return RedirectToAction("Index", new { SendMail = AnyError.Error == false, InvoiceId = AnyError.InvoiceId });
                    }

                    return RedirectToAction("Index");

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(vm);
        }
         
        public ActionResult EditPickingList(int Id)
        {
            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                ViewBag.WarehoueDoingInventory = data.Sale.Warehouse.DoingInventory;


                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data,
                 _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList),
                 _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale)
                 );

                if (_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                {
                    foreach (var art in vm.Lst_PickingListItem)
                    {
                        var total = art.ToDeliver;
                        art.QuantityPickingList = 0;
                        var r = GetLotSForArticleAuto(art.ArticleId.Value, false); 
                        art.Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();
                        foreach (var l in r)
                        {
                            if (total == 0)
                                break;
                             
                            List<string> ListSerie = new List<string>();
                            ListSerie = l.Serie.Split(',').ToList();

                            PickingListItemLotVM LI = new PickingListItemLotVM();
                            LI.Warehouse = l.Warehouse;
                            LI.LotId = l.LotId;
                            LI.Lot = l.Lot;
                            LI.Existence = l.Existence;
                            LI.QuantitySupplied = total <= LI.Existence ? total : l.Existence;
                            LI.LotItemFolio = l.LotItemFolio;
                            LI.OrderSale = l.OrderSale;
                            LI.PurchaseOrder = l.PurchaseOrder;
                            LI.Serie = ListSerie.Count == 0 ? l.Serie : ListSerie[0];
                            LI.ThisProductHasSeries = l.ThisProductHasSeries;
                            LI.ExpirationDate = l.ExpirationDate;
                            LI.Ubication = l.Ubication;
                            if (art.Lst_PickingListItemLotVM == null)
                                art.Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();
                            art.Lst_PickingListItemLotVM.Add(LI);
                            art.QuantityPickingList += LI.QuantitySupplied;
                            total -= LI.QuantitySupplied;
                        }
                        art.JsonLots = JsonConvert.SerializeObject(art.Lst_PickingListItemLotVM);
                    }
                }
            }
            catch
            {

                return RedirectToAction("Index");
            }

            ViewBag.Action = "EditPickingList";

            ViewBag.Title = Resource.Edit + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            if (ViewBag.PICK_automatico)
                return View("NewPinckingListAuto", vm);
            else
                return View("NewPinckingList", vm);
        }

        [HttpPost]
        public ActionResult EditPickingList(PickingListVM vm)
        {
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                ViewBag.WarehoueDoingInventory = data.Sale.Warehouse.DoingInventory;

                if (data.Sale.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

                if (vm != null)
                {
                    if (vm.Lst_PickingListItem != null)
                    {
                        if (!vm.Lst_PickingListItem.Any(a => a.QuantityPickingList > 0))
                            ModelState.AddModelError("Lst_PickingListItem", Resource.ErrorQuantityPickingList);
                    }
                }

                foreach (var item in vm.Lst_PickingListItem)
                {
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_PickingListItemLotVM = ListItem;


                        if (vm != null)
                        {
                            if (vm.Lst_PickingListItem != null)
                            {
                                if (!vm.Lst_PickingListItem.Any(a => a.QuantityPickingList > 0))
                                    ModelState.AddModelError("Lst_PickingListItem", Resource.ErrorQuantityPickingList);
                            }
                        }


                        if (item.Lst_PickingListItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_PickingListItemLotVM)
                            {
                                if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0)
                                {
                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);
                                    if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.QuantitySupplied && Lots.CurrentQuantity <= (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                        ModelState.AddModelError("", Resource.ErrorPicking);
                                }
                            }
                        }


                    }
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {

                        foreach (var item in vm.Lst_PickingListItem)
                        {

                            var PickItem = data.PickingListItem.Where(a => a.Id == item.Id).FirstOrDefault();


                            if (PickItem != null)
                            {
                                _PickingListItemLotRepository.DeleteWhere(a => a.Pil_PickingListItemId_FK == PickItem.Id);

                                if (item.QuantityPickingList != null && item.QuantityPickingList.Value > 0)
                                {
                                    PickItem.Observations = item.Observations;
                                    PickItem.Quantity = item.QuantityPickingList.Value;
                                    _PickingListItemRepository.Edit(PickItem);

                                    PickItem.SaleItem.QuantityPickingList += item.QuantityPickingList.Value;

                                    _SaleItemRepository.Edit(PickItem.SaleItem);
                                    _unitOfWork.Commit();

                                    if (item.Lst_PickingListItemLotVM != null)
                                    {


                                        foreach (var item2 in item.Lst_PickingListItemLotVM)
                                        {

                                            if (item2.QuantitySupplied != null && item2.QuantitySupplied > 0)
                                            {
                                                var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value, a => a.Warehouse_Lot.WarehouseItem.Article);
                                                if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= item2.QuantitySupplied)
                                                {
                                                    PickingListItemLot _lot = new PickingListItemLot()
                                                    {
                                                        Pil_PickingListItemId_FK = PickItem.Id
                                                        ,
                                                        WHS_WarehouseLotItemId_FK = item2.LotId.Value
                                                        ,
                                                        Quantity = item2.QuantitySupplied.Value
                                                        ,
                                                        Created_Date = DateTime.Now
                                                        ,
                                                        Created_User = CurrentUserId
                                                    };

                                                    #region Lote Fisico
                                                    Lots.CurrentQuantity -= item2.QuantitySupplied.Value;
                                                    Lots.Warehouse_Lot.WarehouseItem.Quantity = Lots.Warehouse_Lot.WarehouseItem.Quantity - item2.QuantitySupplied.Value;

                                                    //if (Lots.CurrentQuantity <= 0)
                                                    //    Lots.Finished = true;

                                                    if (Lots.CurrentQuantity <= 0)
                                                    {

                                                        var LotItems = Helpers.Utilities.GetLotItemChildrens(Lots, null);
                                                        if (LotItems.Any())
                                                        {
                                                            if (LotItems.All(a => a.Finished))
                                                            {
                                                                Lots.Finished = true;

                                                                if (Lots.Warehouse_Ubication != null)
                                                                    Lots.Warehouse_Ubication.In_use = false;
                                                            }

                                                        }
                                                    }

                                                    _Warehouse_LotItemRepository.Edit(Lots);
                                                    _PickingListItemLotRepository.Add(_lot);
                                                    #endregion

                                                    #region Historico

                                                    decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                    Warehouse_Historical historical = new Warehouse_Historical();
                                                    historical.AddWarehouseHistorical(Lots, 1, data.Id, (Lots.CurrentQuantity + item2.QuantitySupplied.Value), item2.QuantitySupplied.Value, false, CurrentUserId, data.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + item2.QuantitySupplied.Value, AverageCost, AverageCost);
                                                    _Warehouse_HistoricalRepository.Add(historical);

                                                    #endregion

                                                    #region Reservados

                                                    var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == item2.LotId.Value).FirstOrDefault();

                                                    if (reserva == null)
                                                    {

                                                        Warehouse_Reserved reserved = new Warehouse_Reserved();
                                                        reserved.UpdateWarehouseReserved(item2.LotId.Value, item2.QuantitySupplied.Value, 0, 1, data.Id, CurrentUserId, true, true, data.Folio);
                                                        _Warehouse_ReservedRepository.Add(reserved);
                                                    }
                                                    else
                                                    {
                                                        reserva.UpdateWarehouseReserved(item2.LotId.Value, item2.QuantitySupplied.Value, reserva.Quantity, 1, data.Id, CurrentUserId, false, true, data.Folio);
                                                        _Warehouse_ReservedRepository.Edit(reserva);
                                                    }

                                                    #endregion
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    PickItem.SaleItem.QuantityPickingList -= item.QuantityPickingList.Value;
                                    _SaleItemRepository.Edit(PickItem.SaleItem);

                                    _PickingListItemRepository.DeleteWhere(a => a.Id == PickItem.Id);
                                    _unitOfWork.Commit();
                                }
                            }
                            data.SA_StatusId_FK = 100;

                            _PickingListRepository.Edit(data);
                            _unitOfWork.Commit();

                        }
                        ///Full PickingList
                        if (data.Sale.SaleItem.Any(a => a.Quantity > a.QuantityPickingList))
                            data.Sale.SA_StatusId_FK = 4;
                        else
                            data.Sale.SA_StatusId_FK = 5;

                        _SaleRepository.Edit(data.Sale);
                        _unitOfWork.Commit();

                        scope.Complete();
                        return RedirectToAction("Index");
                    }

                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "EditPickingList";

            ViewBag.Title = Resource.Edit + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            if (ViewBag.PICK_automatico)
                return View("NewPinckingListAuto", vm);
            else
                return View("NewPinckingList", vm);

        }

        public ActionResult Detail(int Id)
        {
            PickingListVM vm;


            try
            {

                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                if (data.Sale.Sys_TypeSaleId_FK == (int)EnumTypeSales.ManifiestoSalida)
                    return RedirectToAction("Detail", "ExitByManifiesto", new { Id });
                

                vm = new PickingListVM(data, false);

                ViewBag.WarehoueDoingInventory = false;
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            var CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
            ViewBag.PICK_automatico = CompanyData.CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = CompanyData.CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            ViewBag.ManageCases = CompanyData.CompanySystemAlteration.RequiredBoxesAtRecepcion;
            bool InEnglish = CompanyData.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            if (ViewBag.PICK_automatico)
                return View("NewPinckingListAuto", vm);
            else
                return View("NewPinckingList", vm); 
             
        }

        public ActionResult CancelPickingList(int Id)
        {
            PickingListVM vm;

            try
            {
                var Data = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK != 130 && a.SA_StatusId_FK != 120).FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");
                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;

                ViewBag.WarehoueDoingInventory = Data.Sale.Warehouse.DoingInventory;

                switch (Data.SA_StatusId_FK)
                {
                    case 100:
                        if (!UserSales)
                            return RedirectToAction("AccessDenied", "Home", new { Area = "" });
                        break;
                    case 110:
                        if (!UserWarehouse)
                            return RedirectToAction("AccessDenied", "Home", new { Area = "" });
                        break;
                }


                vm = new PickingListVM(Data, false)
                {
                    CancelPickingList = false
                };
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.ActionMenuUrl = "/PickingList/PickingList/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Action = "CancelPickingList";
            ViewBag.Title = Resource.Cancel + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true); 

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View("NewPinckingList", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelPickingList(PickingListVM vm)
        {

            try
            {

                int SAleId = 0;

                if (vm.Id == null)
                    return RedirectToAction("Index");

                if (vm.CancelPickingList != null)
                {
                    if (vm.CancelPickingList.Value && vm.ObservationsCancel == "")
                        ModelState.AddModelError(vm.ObservationsCancel, Resource.Required);
                    if (!vm.CancelPickingList.Value)
                        return RedirectToAction("Index");
                }
                var Data = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK != 130 && a.SA_StatusId_FK != 120).FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

                var _CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId);

                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                bool AddReservado = Data.ReservedItems; 

                //if (_CompanySystemAlteration.CompanySystemAlteration.Branch || _CompanySystemAlteration.CompanySystemAlteration.PickingListTakesInventory)
                //{
                //    AddReservado = false;
                //}

                switch (Data.SA_StatusId_FK)
                {
                    case 100:
                        if (!UserSales)
                            return RedirectToAction("AccessDenied", "Home", new { Area = "" });
                        break;
                    case 110:
                        if (!UserWarehouse)
                            return RedirectToAction("AccessDenied", "Home", new { Area = "" });
                        break;
                }

                ViewBag.WarehoueDoingInventory = Data.Sale.Warehouse.DoingInventory;


                if (Data.Sale.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

                //validacion de lotes reservados, cuando se trabaja por almancenes no se reservan
                if (Data.PickingListItem != null && AddReservado )
                {
                    foreach (var item in Data.PickingListItem)
                    {

                        if (item.PickingListItemLot != null)
                        {
                            foreach (var itemLot in item.PickingListItemLot)
                            {

                                #region Inventario Reservados

                                var LotReservado = _Warehouse_ReservedRepository.FindBy(
                                                                                        a => a.WHS_WarehouseLotItemId_FK == itemLot.WHS_WarehouseLotItemId_FK &&
                                                                                        a.Quantity >= itemLot.Quantity
                                                                                        ).FirstOrDefault();

                                if (LotReservado == null)
                                    ModelState.AddModelError("", "La cantidad  rebasa los reservados, contacte a soporte de favor. Codigo de reservado:" + LotReservado.WHS_WarehouseLotItemId_FK);

                                #endregion
                            }
                        }
                    }
                }


                SAleId = Data.SA_SaleId_FK;

                if (ModelState.IsValid)
                {
                    ReleaseLotsFromPicking(Data.Id, AddReservado, vm.ObservationsCancel);

                    NewStatusSale(SAleId);
             


                    _ManifiestoFinancialServices.ReleaseValeFromPicking(new List<int>() { vm.Id.Value }, CurrentUserId);

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/PickingList/PickingList/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Action = "CancelPickingList";
            ViewBag.Title = Resource.Cancel + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("NewPinckingList", vm);
        }

        public ActionResult CancelPickingReject(int Id)
        {
            PickingListVM vm;

            try
            {
                var Data = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 120).FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(Data, false)
                {
                    CancelPickingList = false
                };
                ViewBag.WarehoueDoingInventory = Data.Sale.Warehouse.DoingInventory;
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.ActionMenuUrl = "/PickingList/PickingList/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Action = "CancelPickingReject";
            ViewBag.Title = Resource.Cancel + " " + Resource.PickingList;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);

            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            return View("NewPinckingList", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelPickingReject(PickingListVM vm)
        {
            try
            {
                if (vm.Id == null)
                    return RedirectToAction("Index");

                if (vm.CancelPickingList != null)
                {
                    if (vm.CancelPickingList.Value && vm.ObservationsCancel == "")
                        ModelState.AddModelError(vm.ObservationsCancel, Resource.Required);

                    if (!vm.CancelPickingList.Value)
                        return RedirectToAction("Index");
                }

                var Data = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK == 120).FirstOrDefault();
                if (Data == null)
                    return RedirectToAction("Index");
             
                if (ModelState.IsValid)
                {
                    int SAleId = Data.SA_SaleId_FK;

                    Data.SA_StatusId_FK = 130;
                    Data.ObservationsCancel = vm.ObservationsCancel;
                    Data.Modified_Date = DateTime.Now;
                    Data.Modified_User = CurrentUserId;

                    _PickingListRepository.Edit(Data);
                    _unitOfWork.Commit();
                    _ManifiestoFinancialServices.ReleaseValeFromPicking(new List<int>() { vm.Id.Value }, CurrentUserId);
                    NewStatusSale(SAleId);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/PickingList/PickingList/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Action = "CancelPickingReject";
            ViewBag.Title = Resource.Cancel + " " + Resource.PickingList;


            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);


            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");


            return View("NewPinckingList", vm);
        }

        public ActionResult GetPdfPicking(int Id)
        {

            PDFPickingListProduct vm;
            string Leyenda = "";
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id && (a.Sale.Sys_TypeSaleId_FK == 1 || a.Sale.Sys_TypeSaleId_FK == 4)).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new PDFPickingListProduct(data);
                switch (data.SA_StatusId_FK)
                {
                    case 120:
                        Leyenda = Resource.Rejected;
                        break;
                    case 130:
                        Leyenda = Resource.Cancelled;
                        break;
                    default:
                        Leyenda = "";
                        break;
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
            }


            var builder = new PDFResult(this, "PdfPicking", vm, false, Leyenda);
            //var builder = new PDFResult(this, "PdfPickingListWithPOCustomer", vm, false, Leyenda);
            return builder.GetPdf();




        }

        public ActionResult GetPdfPickingV2(int Id)
        {

            var ComoanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.FormatDate = CurrentFormatDate;
            PDFPickingListProduct vm;
            string Leyenda = "";
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id && (a.Sale.Sys_TypeSaleId_FK == 1 || a.Sale.Sys_TypeSaleId_FK == 4)).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new PDFPickingListProduct(data);
                switch (data.SA_StatusId_FK)
                {
                    case 120:
                        Leyenda = Resource.Rejected;
                        break;
                    case 130:
                        Leyenda = Resource.Cancelled;
                        break;
                    default:
                        Leyenda = "";
                        break;
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
            }
            string PDF = "PdfPickingV2";

            if (InEnglish)
                PDF = "PdfPackingEnglish";

            var builder = new PDFResult(this, PDF, vm, false, Leyenda);
            //var builder = new PDFResult(this, "PdfPickingListWithPOCustomer", vm, false, Leyenda);
            return builder.GetPdf();




        }

        public ActionResult GetPdfPickingAuto(int Id)
        {

            PDFPickingListProduct vm;
            string Leyenda = "";
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id && (a.Sale.Sys_TypeSaleId_FK == 1 || a.Sale.Sys_TypeSaleId_FK == 4)).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new PDFPickingListProduct(data);
                switch (data.SA_StatusId_FK)
                {
                    case 120:
                        Leyenda = Resource.Rejected;
                        break;
                    case 130:
                        Leyenda = Resource.Cancelled;
                        break;
                    default:
                        Leyenda = "";
                        break;
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
            }


            var builder = new PDFResult(this, "PdfPickingAuto", vm, false, Leyenda); 
            return builder.GetPdf();




        }

        #endregion

        #region pickingProject

        [HttpGet]
        public ActionResult NewPickingWithoutItems(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            PickingListVM vm = new PickingListVM();
            try
            {

                var Data = _SaleRepository
                    .FindBy(a =>
                        a.Id == Id && a.Sys_TypeSaleId_FK == 2
                        && (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4)
                        && a.Close != true && !a.PickingList.Any(b => b.SA_StatusId_FK == 100)
                    ).FirstOrDefault();

                if (Data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(Data);
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.Action = "NewPickingWithoutItems";
            ViewBag.Title = Resource.New + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.Transit = _ComboBoxExtensions.GetTransit(true);
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;

            return View("NewPickingWithoutItems", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewPickingWithoutItems(PickingListVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (vm.LST_SaleProjectVM != null)
                {
                    if (!vm.LST_SaleProjectVM.Any(a => a.Item.Any(b => b.Import != null && b.Import > 0)))
                        ModelState.AddModelError("LST_SaleProjectVM[0].Item", Resource.ErrorQuantityPickingList);
                }

                var saleItem = _SaleItemRepository.FindBy(a =>
                                                                a.SA_SaleId_FK == vm.SA_SaleId &&
                                                                (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4) &&
                                                                a.Sale.Close != true
                                                                ).FirstOrDefault();

                var Pending = _PickingListRepository.FindBy(a => a.SA_SaleId_FK == vm.SA_SaleId && a.SA_StatusId_FK == 100);

                if (Pending != null)
                    if (Pending.Count() > 0)
                        ModelState.AddModelError("", Resource.ExistPendigEstimate);

                if (saleItem == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                decimal RetentionRate = 0;
                if (vm.Retention && vm.TaxeId != null)
                {
                    var Dataretention = _ValueTaxesRepository.GetSingle(a => a.Id == vm.TaxeId.Value);
                    if (Dataretention == null)
                        ModelState.AddModelError("TaxeId", Resource.Invalid);
                    else
                        RetentionRate = Dataretention.Value;
                }



                if (ModelState.IsValid)
                {

                    using (TransactionScope scope = new TransactionScope())
                    {
                        SaleItem NewSaleItem = new SaleItem();
                        NewSaleItem = saleItem;


                        decimal NewUnitPrice = 0;
                        Model.PickingList NewPick = new Model.PickingList();
                        int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);
                        NewPick.NewPinckingListV2(vm, Folio, CurrentUserId, true);
                        NewPick.ProjectSale_InternalObservations = vm.ProjectSale_InternalObservations;
                        NewPick.ProjectSale_Terms = vm.ProjectSale_Terms;

                        if (vm.Retention)
                        {
                            NewPick.Cat_ValueTaxesId_FK = vm.TaxeId;
                            NewPick.RetentionRate = RetentionRate;
                            NewPick.RetentionAmount = (RetentionRate / 100) * vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.SubtotalPicking));
                        }

                        var WHS_WarehouseLotItemId = _Warehouse_LotItemRepository.GetSingle(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == saleItem.Cat_ArticleId_FK).Id;

                        PickingListItem NewpickingListItem = new PickingListItem()
                        {
                            Pil_PickingListId_FK = NewPick.Id,
                            SA_SaleItemId_FK = NewSaleItem.Id,
                            Quantity = 1,
                            Observations = "",
                            Invoiced = false,
                            AmountInvoiced = 0,
                            AssortedQuantity = 0,
                            ObservationAarehouse = "",
                            AlternateInvoiceText = true,
                            InvoiceText = vm.PiL_Observations,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,

                        };
                        ICollection<PickingListItem> pickingListItem = new List<PickingListItem>() { NewpickingListItem };
                        PickingListItemLot NewPickingListItemLotLot = new PickingListItemLot()
                        {
                            Pil_PickingListItemId_FK = NewpickingListItem.Id,
                            WHS_WarehouseLotItemId_FK = WHS_WarehouseLotItemId,
                            Quantity = 1,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        };
                        ICollection<PickingListItemLot> pickingListItemLot = new List<PickingListItemLot>
                    {
                        NewPickingListItemLotLot
                    };
                        NewpickingListItem.PickingListItemLot = pickingListItemLot;
                        NewPick.PickingListItem = pickingListItem;
                        _PickingListRepository.Add(NewPick);

                        ICollection<PickingListItem_ProjectGroupItem> Project = new List<PickingListItem_ProjectGroupItem>();

                        foreach (var group in vm.LST_SaleProjectVM)
                        {

                            foreach (var concept in group.Item)
                            {
                                var concepProject = _Sale_ProjectGroupItemRepository.GetSingle(a => a.Id == concept.Id);

                                if (concepProject == null)
                                    continue;

                                concepProject.CurrentQuantity -= (concept.Import == null ? 0 : concept.Import.Value);
                                _Sale_ProjectGroupItemRepository.Edit(concepProject);

                                PickingListItem_ProjectGroupItem item = new PickingListItem_ProjectGroupItem()
                                {
                                    Pil_PickingListId_FK = NewPick.Id,
                                    SA_ProjectGroupItemId_FK = concept.Id.Value,
                                    Quantity = concept.Import == null ? 0 : concept.Import.Value,
                                    CumulativeEstimate = concept.EstimateAccumulatedView == null ? 0 : concept.EstimateAccumulatedView.Value,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };

                                Project.Add(item);
                                if (concept.Import != null)
                                    NewUnitPrice += (concept.Import.Value * concept.UnitPrice.Value);
                            }

                        }

                        NewPick.PickingListItem_ProjectGroupItem = Project;
                        NewSaleItem.Quantity = 1;
                        NewSaleItem.LastPrice = NewUnitPrice;
                        NewSaleItem.UnitPrice = NewUnitPrice;
                        _SaleItemRepository.Add(NewSaleItem);

                        var importSales = vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.ImportContract));
                        var currenSales = vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.ImportAccumulated));

                        if (importSales <= currenSales)
                            saleItem.Sale.SA_StatusId_FK = 5;
                        else
                            saleItem.Sale.SA_StatusId_FK = 4;

                        _SaleRepository.Edit(saleItem.Sale);
                        _unitOfWork.Commit();

                        #region Files

                        if (fileUpload != null && fileUpload.Count > 0)
                        {
                            string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", saleItem.Sale.Folio.ToString(), "PickingList", NewPick.Folio.ToString());
                            Directory.CreateDirectory(pathString);
                            string Department = "PickingList";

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
                                        SA_SaleId_FK = saleItem.SA_SaleId_FK,
                                        Created_User = CurrentUserId,
                                        Created_Date = DateTime.Now
                                        , PickingListId_FK = NewPick.Id

                                    };


                                    _SaleFilesRepository.Add(sa_files);
                                }
                                i++;
                            }
                        }

                        _unitOfWork.Commit();
                        #endregion

                        scope.Complete();
                    }

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "NewPickingWithoutItems";
            ViewBag.Title = Resource.New + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);


            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            return View("NewPickingWithoutItems", vm);
        }

        public ActionResult DetailPickingProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";

            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data, false);
            }
            catch
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View("NewPickingWithoutItems", vm);
        }

        public ActionResult AuthorizationProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";

            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 100).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data, false);
            }
            catch
            {

                return RedirectToAction("Index");
            }

            ViewBag.Action = "AuthorizationProject";
            ViewBag.Title = Resource.Authorize + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View("NewPickingWithoutItems", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthorizationProject(PickingListVM vm)
        {
            try
            {
                if (vm != null)
                {
                    if (vm.Status == null)
                        ModelState.AddModelError("Status", Resource.Required);

                    if (vm.Status == true && (vm.CodeAuthorization == "" || vm.CodeAuthorization == null))
                        ModelState.AddModelError("CodeAuthorization", Resource.Required);

                    if (vm.Status == false && (vm.ObservationWarehouse == "" || vm.ObservationWarehouse == null))
                        ModelState.AddModelError("ObservationWarehouse", Resource.Required);


                }

                var data = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK == 100).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    if (vm.Status == true)
                    {
                        data.SA_StatusId_FK = 110;
                        data.CodeAuthorizationProject = vm.CodeAuthorization;
                        foreach (var item in data.PickingListItem)
                        {
                            item.Accepted = true;
                            item.AssortedQuantity = item.Quantity;
                            _PickingListItemRepository.Edit(item);
                        }
                    }
                    data.ObservationAarehouse = vm.ObservationWarehouse;

                    /*
                    else
                    {
                        var Acumulados = _PickingListItem_ProjectGroupItemRepository.FindBy(a =>
                                                                          a.PickingList.SA_SaleId_FK == data.SA_SaleId_FK &&
                                                                          a.PickingList.SA_StatusId_FK != 120 &&
                                                                          a.PickingList.SA_StatusId_FK != 130 &&
                                                                          a.PickingList.Created_Date >= data.Created_Date &&
                                                                          a.Pil_PickingListId_FK != data.Id
                                                                      ).OrderBy(a => a.Created_Date);

                        //data.SA_StatusId_FK = 120;
                        foreach (var item in data.PickingListItem)
                        {
                            item.Accepted = false;
                            item.AssortedQuantity = 0;// -= item.Quantity;

                            _PickingListItemRepository.Edit(item);
                        }

                        foreach (var item in data.PickingListItem_ProjectGroupItem)
                        {
                            item.Sale_ProjectGroupItem.CurrentQuantity += item.Quantity;
                            _Sale_ProjectGroupItemRepository.Edit(item.Sale_ProjectGroupItem);
                        }


                        if (Acumulados != null)
                        {
                            foreach (var item in Acumulados)
                            {
                                var acomItem = data.PickingListItem_ProjectGroupItem.Where(a => a.SA_ProjectGroupItemId_FK == item.SA_ProjectGroupItemId_FK).FirstOrDefault();

                                if (acomItem != null)
                                {
                                    item.CumulativeEstimate -= acomItem.CumulativeEstimate;
                                    _PickingListItem_ProjectGroupItemRepository.Edit(item);
                                }
                            }
                        }

                    }
                    */
                    _PickingListRepository.Edit(data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "AuthorizationProject";
            ViewBag.Title = Resource.Authorize + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");


            return View("NewPickingWithoutItems", vm);
        }

        public ActionResult EditPickingProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Edit";

            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data, true);
            }
            catch
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "EditPickingProject";
            ViewBag.Title = Resource.Edit + " " + Resource.Estimate + ":" + vm.Pil_Folio;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");


            return View("NewPickingWithoutItems", vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPickingProject(PickingListVM vm, ICollection<HttpPostedFileBase> fileUpload)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
                ViewBag.ActionMenuOperation = "Edit";

                var data = _PickingListRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");


                decimal RetentionRate = 0;
                if (vm.Retention && vm.TaxeId != null)
                {
                    var Dataretention = _ValueTaxesRepository.GetSingle(a => a.Id == vm.TaxeId.Value);
                    if (Dataretention == null)
                        ModelState.AddModelError("TaxeId", Resource.Invalid);
                    else
                        RetentionRate = Dataretention.Value;
                }


                if (ModelState.IsValid)
                {
                    decimal NewUnitPrice = 0;

                    var PickingListItem = data.PickingListItem.FirstOrDefault();
                    data.SA_StatusId_FK = 100;

                    data.ProjectSale_InternalObservations = vm.ProjectSale_InternalObservations;
                    data.ProjectSale_Terms = vm.ProjectSale_Terms;

                    _PickingListRepository.Edit(data);

                    if (vm.Retention)
                    {
                        data.Cat_ValueTaxesId_FK = vm.TaxeId;
                        data.RetentionRate = RetentionRate;
                        data.RetentionAmount = (RetentionRate / 100) * vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.SubtotalPicking));
                    }
                    else
                    {
                        data.Cat_ValueTaxesId_FK = null;
                        data.RetentionRate = null;
                        data.RetentionAmount = null;
                    }

                    if (PickingListItem != null)
                    {
                        PickingListItem.InvoiceText = vm.PiL_Observations;
                        _PickingListItemRepository.Edit(PickingListItem);
                    }

                    foreach (var sale in vm.LST_SaleProjectVM)
                    {
                        foreach (var project in sale.Item)
                        {

                            project.Import = project.Import == null ? 0 : project.Import;

                            var dataproject = _PickingListItem_ProjectGroupItemRepository.FindBy(a => a.Id == project.Id).FirstOrDefault();
                            var concepProjectSale = _Sale_ProjectGroupItemRepository.GetSingle(a => a.Id == project.Sale_ProjectGroupItemId);

                            if (dataproject == null || concepProjectSale == null)
                                continue;

                            var Acumulados = _PickingListItem_ProjectGroupItemRepository.FindBy(a =>
                                                                a.PickingList.SA_StatusId_FK != 120 &&
                                                                a.PickingList.SA_StatusId_FK != 130 &&
                                                                a.PickingList.Created_Date >= dataproject.Created_Date &&
                                                                a.SA_ProjectGroupItemId_FK == concepProjectSale.Id
                                                            ).OrderBy(a => a.Created_Date);

                            if (dataproject.Quantity < project.Import)
                            {
                                //Aumento

                                var Res = project.Import.Value - dataproject.Quantity; ;
                                concepProjectSale.CurrentQuantity -= Res;

                                dataproject.CumulativeEstimate = project.EstimateAccumulatedView.Value;
                                dataproject.Quantity = project.Import.Value;

                                _Sale_ProjectGroupItemRepository.Edit(concepProjectSale);

                                #region Acomulados
                                foreach (var item in Acumulados)
                                {
                                    item.CumulativeEstimate += Res;
                                    _PickingListItem_ProjectGroupItemRepository.Edit(item);

                                }
                                #endregion

                            }
                            else if (dataproject.Quantity > project.Import)
                            {
                                //Disminuyo

                                var Res2 = dataproject.Quantity - project.Import.Value; ;
                                concepProjectSale.CurrentQuantity += Res2;
                                dataproject.CumulativeEstimate = project.EstimateAccumulatedView.Value;
                                dataproject.Quantity = project.Import.Value;
                                _Sale_ProjectGroupItemRepository.Edit(concepProjectSale);

                                #region Acomulados

                                foreach (var item in Acumulados)
                                {
                                    item.CumulativeEstimate -= Res2;
                                    _PickingListItem_ProjectGroupItemRepository.Edit(item);
                                }

                                #endregion
                            }

                            //else
                            //  Console.WriteLine("si movimientos");

                            NewUnitPrice += (project.Import.Value * project.UnitPrice.Value);
                        }
                    }

                    PickingListItem.SaleItem.UnitPrice = NewUnitPrice;

                    var importSales = vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.ImportContract));
                    var currenSales = vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.ImportAccumulated));

                    if (importSales <= currenSales)
                        data.Sale.SA_StatusId_FK = 5;
                    else
                        data.Sale.SA_StatusId_FK = 4;
                    _SaleItemRepository.Edit(PickingListItem.SaleItem);
                    _SaleRepository.Edit(data.Sale);

                    #region Files

                    if (fileUpload != null && fileUpload.Count > 0)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", data.Sale.Folio.ToString(), "PickingList", data.Folio.ToString());
                        Directory.CreateDirectory(pathString);
                        string Department = "PickingList";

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
                                    SA_SaleId_FK = data.SA_SaleId_FK,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                    ,
                                    PickingListId_FK = data.Id
                                };
                                _SaleFilesRepository.Add(sa_files);
                            }
                            i++;
                        }
                    }

                    _unitOfWork.Commit();
                    #endregion


                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "EditPickingProject";
            ViewBag.Title = Resource.Edit + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");


            return View("NewPickingWithoutItems", vm);
        }

        public ActionResult ClonePickingProject(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "create";

            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data, true, true);
            }
            catch
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "ClonePickingProject";
            ViewBag.Title = Resource.Clone + " " + Resource.Estimate + ":" + vm.Pil_Folio;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");


            return View("NewPickingWithoutItems", vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClonePickingProject(PickingListVM vm)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (vm.LST_SaleProjectVM != null)
                {
                    if (!vm.LST_SaleProjectVM.Any(a => a.Item.Any(b => b.Import != null && b.Import > 0)))
                        ModelState.AddModelError("LST_SaleProjectVM[0].Item", Resource.ErrorQuantityPickingList);
                }

                var saleItem = _SaleItemRepository.FindBy(a => a.SA_SaleId_FK == vm.SA_SaleId).FirstOrDefault();

                if (saleItem == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (ModelState.IsValid)
                {
                    SaleItem NewSaleItem = new SaleItem();
                    NewSaleItem = saleItem;

                    decimal NewUnitPrice = 0;
                    Model.PickingList NewPick = new Model.PickingList();
                    int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);
                    NewPick.NewPinckingListV2(vm, Folio, CurrentUserId, true);


                    var WHS_WarehouseLotItemId = _Warehouse_LotItemRepository.GetSingle(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == saleItem.Cat_ArticleId_FK).Id;

                    PickingListItem NewpickingListItem = new PickingListItem()
                    {
                        Pil_PickingListId_FK = NewPick.Id,
                        SA_SaleItemId_FK = NewSaleItem.Id,
                        Quantity = 1,
                        Observations = "",
                        Invoiced = false,
                        AmountInvoiced = 0,
                        AssortedQuantity = 0,
                        ObservationAarehouse = "",
                        AlternateInvoiceText = true,
                        InvoiceText = vm.PiL_Observations,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                    };

                    ICollection<PickingListItem> pickingListItem = new List<PickingListItem>() { NewpickingListItem };



                    //_PickingListItemRepository.Add(NewpickingListItem);

                    PickingListItemLot NewPickingListItemLotLot = new PickingListItemLot()
                    {
                        Pil_PickingListItemId_FK = NewpickingListItem.Id,
                        WHS_WarehouseLotItemId_FK = WHS_WarehouseLotItemId,
                        Quantity = 1,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now
                    };

                    ICollection<PickingListItemLot> pickingListItemLot = new List<PickingListItemLot>
                    {
                        NewPickingListItemLotLot
                    };

                    //_PickingListItemLotRepository.Add(NewPickingListItemLotLot);

                    NewpickingListItem.PickingListItemLot = pickingListItemLot;
                    //pickingListItem.Add(NewpickingListItem);
                    NewPick.PickingListItem = pickingListItem;

                    _PickingListRepository.Add(NewPick);

                    ICollection<PickingListItem_ProjectGroupItem> Project = new List<PickingListItem_ProjectGroupItem>();

                    foreach (var group in vm.LST_SaleProjectVM)
                    {

                        foreach (var concept in group.Item)
                        {
                            var concepProject = _Sale_ProjectGroupItemRepository.GetSingle(a => a.Id == concept.Id);

                            if (concepProject == null)
                                continue;

                            concepProject.CurrentQuantity -= (concept.Import == null ? 0 : concept.Import.Value);
                            _Sale_ProjectGroupItemRepository.Edit(concepProject);

                            PickingListItem_ProjectGroupItem item = new PickingListItem_ProjectGroupItem()
                            {
                                Pil_PickingListId_FK = NewPick.Id,
                                SA_ProjectGroupItemId_FK = concept.Id.Value,
                                Quantity = concept.Import == null ? 0 : concept.Import.Value,
                                CumulativeEstimate = concept.EstimateAccumulatedView == null ? 0 : concept.EstimateAccumulatedView.Value,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };

                            Project.Add(item);
                            if (concept.Import != null)
                                NewUnitPrice += (concept.Import.Value * concept.UnitPrice.Value);
                        }

                    }

                    NewPick.PickingListItem_ProjectGroupItem = Project;
                    NewSaleItem.Quantity = 1;
                    NewSaleItem.LastPrice = NewUnitPrice;
                    NewSaleItem.UnitPrice = NewUnitPrice;

                    _SaleItemRepository.Add(NewSaleItem);

                    var importSales = vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.ImportContract));
                    var currenSales = vm.LST_SaleProjectVM.Sum(a => a.Item.Sum(b => b.ImportAccumulated));

                    if (importSales <= currenSales)
                        saleItem.Sale.SA_StatusId_FK = 5;
                    else
                        saleItem.Sale.SA_StatusId_FK = 4;

                    _SaleRepository.Edit(saleItem.Sale);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "ClonePickingProject";
            ViewBag.Title = Resource.Clone + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");


            return View("NewPickingWithoutItems", vm);
        }


        public ActionResult PDF_Estimate(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";

            string Leyenda = "";
            PreInvoice vm = new PreInvoice();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();


                if (data == null)
                    return RedirectToAction("Index");

                vm = new PreInvoice(data, _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList),
                                _Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixSale));

                switch (data.SA_StatusId_FK)
                {
                    case 100:
                        Leyenda = "";
                        break;
                    case 110:
                        Leyenda = "";
                        break;
                    case 120:
                        Leyenda = "Rechazado";
                        break;
                    case 130:
                        Leyenda = "Cancelado";
                        break;
                }
            }
            catch
            {
                return RedirectToAction("Index");
            }
            //return View("PreInvoice", vm);
            var builder = new PDFResult(this, "PDF_Estimate", vm, true, Leyenda);
            return builder.GetPdf();

        }

        public ActionResult PDF_PreInvoice(int Id)
        {
            ProjectInvoicePDF vm = new ProjectInvoicePDF();

            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new ProjectInvoicePDF(data, decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")));

                string LetrasN = "";
                if (!data.Sale.Customer.ReportES_IN)
                    LetrasN = NumberToText_IN.Convert(vm.Import + vm.Iva, true, "", data.Sale.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        LetrasN = NumberToText_IN.Convert(vm.Import + vm.Iva, true, "", data.Sale.Currency.Code);
                    else
                        LetrasN = NumberToText_ES.Convert(vm.Import + vm.Iva, true, "pesos", data.Sale.Currency.Code); 
                } 

                ViewBag.AmountLetter = LetrasN;
            }
            catch
            {
                return RedirectToAction("Index");
            }

            //return View("PDF_PreInvoice", vm);

            var builder = new PDFResult(this, "PDF_PreInvoice", vm, false, "");
            return builder.GetPdf();
        }

        public ActionResult CancelEstimate(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";

            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data, false);
            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "CancelEstimate";
            ViewBag.Title = Resource.Cancel + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View("NewPickingWithoutItems", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelEstimate(PickingListVM vm)
        {
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == vm.Id && (a.SA_StatusId_FK == 100 || a.SA_StatusId_FK == 110) && a.Invoiced != true).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");



                if (ModelState.IsValid) {

                    var Acumulados = _PickingListItem_ProjectGroupItemRepository.FindBy(a =>
                                                                             a.PickingList.SA_SaleId_FK == data.SA_SaleId_FK &&
                                                                             a.PickingList.SA_StatusId_FK != 120 &&
                                                                             a.PickingList.SA_StatusId_FK != 130 &&
                                                                             a.PickingList.Created_Date >= data.Created_Date &&
                                                                             a.Pil_PickingListId_FK != data.Id
                                                                         ).OrderBy(a => a.Created_Date);
                    data.SA_StatusId_FK = 130;
                    foreach (var item in data.PickingListItem)
                    {
                        item.Accepted = false;
                        item.AssortedQuantity = 0;// -= item.Quantity;

                        _PickingListItemRepository.Edit(item);
                    }

                    foreach (var item in data.PickingListItem_ProjectGroupItem)
                    {
                        item.Sale_ProjectGroupItem.CurrentQuantity += item.Quantity;
                        _Sale_ProjectGroupItemRepository.Edit(item.Sale_ProjectGroupItem);
                    }


                    if (Acumulados != null)
                    {
                        foreach (var item in Acumulados)
                        {
                            var acomItem = data.PickingListItem_ProjectGroupItem.Where(a => a.SA_ProjectGroupItemId_FK == item.SA_ProjectGroupItemId_FK).FirstOrDefault();

                            if (acomItem != null)
                            {
                                item.CumulativeEstimate -= acomItem.CumulativeEstimate;
                                _PickingListItem_ProjectGroupItemRepository.Edit(item);
                            }
                        }
                    }

                    _PickingListRepository.Edit(data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

            }

            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Action = "CancelEstimate";
            ViewBag.Title = Resource.Cancel + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View("NewPickingWithoutItems", vm);

        }

        public ActionResult CancelEstimateReject(int Id)
        {
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.ActionMenuOperation = "Detail";

            PickingListVM vm = new PickingListVM();
            try
            {
                var data = _PickingListRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PickingListVM(data, false);
            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "CancelEstimateReject";
            ViewBag.Title = Resource.Detail + " " + Resource.Estimate;
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Incoterm = _ComboBoxExtensions.GetIncoterm(true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Articles = _ComboBoxExtensions.GetArticlesForCompanyWarehouse(true, 2, CurrentCompanyId);
            ViewBag.WHS_Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Taxes = _ComboBoxExtensions.GetValueTaxes(2, 2, true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View("NewPickingWithoutItems", vm);
        }


        public ActionResult DownloadSaleFilesItem(int Id)
        {
            try
            {
                string pathString = "", FileName = "";

                var SaleFile = _SaleFilesRepository.GetSingle(a => a.Id == Id);

                if (SaleFile == null)
                    return Content("No file name provided");
                FileName = SaleFile.Name;

                if (SaleFile.PickingList != null)
                    pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "SalesFiles", SaleFile.Sale.Folio.ToString(), "PickingList", SaleFile.PickingList.Folio.ToString());
                else
                    return Content("No file name provided");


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

        #region PackingBox


        public ActionResult PackingBoxHH(int Id)
        {
            PickingListScannerVM vm = new PickingListScannerVM();
            try
            {
                Model.PickingList PIL = new Model.PickingList();
                PIL = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 110).FirstOrDefault();

                if (PIL == null)
                    return RedirectToAction("Index");
                ViewBag.WarehoueDoingInventory = PIL.Sale.Warehouse.DoingInventory;
                vm = new PickingListScannerVM(PIL);

            }
            catch (Exception e)
            { }
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(vm);
        }

        public ActionResult PackingBox(int Id)
        {
            PickingListScannerVM vm = new PickingListScannerVM();
            try
            {
                Model.PickingList PIL = new Model.PickingList(); 
                PIL = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 110).FirstOrDefault();

                if (PIL == null)
                    return RedirectToAction("Index");
                ViewBag.WarehoueDoingInventory = PIL.Sale.Warehouse.DoingInventory;
                vm = new PickingListScannerVM(PIL);

            }
            catch (Exception e) 
            { } 
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true); 


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(vm);
        }
         
        public ActionResult PackingBoxLogistic(int Id)
        {
            PickingListScannerVM vm = new PickingListScannerVM();
            try
            {
                Model.PickingList PIL = new Model.PickingList();
                PIL = _PickingListRepository.FindBy(a => a.Id == Id && a.SA_StatusId_FK == 110).FirstOrDefault();

                if (PIL == null)
                    return RedirectToAction("Index"); 

                vm = new PickingListScannerVM(PIL);
                vm.PakingBox = vm.PakingBox.Where(w => w.StatusId != 3).ToList();

            }
            catch (Exception e)
            { }
            ViewBag.Provider = _ComboBoxExtensions.GetProviderCarrier(CurrentCompanyId, true,true);


            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public ActionResult PackingBoxLogistic(PickingListScannerVM vm)
        {
            
            try
            {
                if (vm.PakingBox.Any(a => a.NoTracking == null || a.NoTracking == ""))
                {
                    ModelState.AddModelError("", "Los números de rastreo son obligatorios");



                    Model.PickingList PIL = new Model.PickingList();
                    PIL = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK == 110).FirstOrDefault();

                    if (PIL == null)
                        return RedirectToAction("Index");

                    vm = new PickingListScannerVM(PIL);
                    vm.PakingBox = vm.PakingBox.Where(w => w.StatusId != 3).ToList();

                    return View(vm);
                }
                else
                {
                    foreach (var b in vm.PakingBox)
                    {
                        var box = _PackingBoxRepository.GetSingle(s => s.Id == b.Id);
                        box.NoTracking = b.NoTracking;
                        box.PackingBoxStatusId_FK = 2;
                        box.Modified_Date = DateTime.Now;
                        box.Modified_User = CurrentUserId;
                        _PackingBoxRepository.Edit(box);

                        foreach (var loteRe in box.PackingBox_WarehouseItem)
                        {
                            var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                            if (reservado != null)
                            {
                                reservado.UpdateWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, box.PickingList.Id, CurrentUserId, false, false, box.PickingList.Folio);
                                _Warehouse_ReservedRepository.Edit(reservado);
                            }
                        }

                        PackingBoxLog PBL = new PackingBoxLog();
                        PBL.Comments = "";
                        PBL.Created_Date = DateTime.Now;
                        PBL.Created_User = CurrentUserId;
                        PBL.PackingBoxStatusId_FK = box.PackingBoxStatusId_FK; 
                        box.PackingBoxLog.Add(PBL);
                    }
                    _unitOfWork.Commit();


                    Model.PickingList PIL = new Model.PickingList();
                    PIL = _PickingListRepository.FindBy(a => a.Id == vm.Id && a.SA_StatusId_FK == 110).FirstOrDefault();

                    if (PIL == null)
                        return RedirectToAction("Index");

                    vm = new PickingListScannerVM(PIL);
                    vm.PakingBox = vm.PakingBox.Where(w => w.StatusId != 3).ToList();
                }
            }
            catch (Exception e)
            { }
            ViewBag.Provider = _ComboBoxExtensions.GetProviderCarrier(CurrentCompanyId, true, true);
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            return View(vm);
        }
         
        public ActionResult PackingBoxWeight()
        {
            PickingListScannerVM vm = new PickingListScannerVM();
            try
            { 

            }
            catch (Exception e)
            { }  
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(vm);
        }

        public ActionResult PDFPackingBOX(int Id)
        {
            PakingBoxVM vm = new PakingBoxVM();
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/PakingBox");
            try
            {
                Model.PackingBox PIL = new Model.PackingBox();
                PIL = _PackingBoxRepository.FindBy(a => a.Id == Id ).FirstOrDefault();

                if (PIL == null)
                    return RedirectToAction("Index"); 

                vm = new PakingBoxVM(PIL);

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);

                //Folio
                System.Drawing.Image ImgFolio = BarCode.BarCodeQR(vm.FolioComplet.ToString());
                FullPath = PathTemp + "/" + vm.Folio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;  

                #endregion

                var builder = new PDFResult(this, "PDFPackingBOX", vm, true, 200, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();
                 
                if (!Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp);

                return pdf;

            }
            catch (Exception e)
            { }  

            return View(vm);
        }
         
        public ActionResult GetPDFPackingBOX(int Id)
        {
            PakingBoxVM vm = new PakingBoxVM();
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/PakingBox");
             
            if (Directory.Exists(PathTemp))
            {
                var diC = new DirectoryInfo(PathTemp).GetDirectories(); 
                foreach (var DicF in diC)
                {
                    foreach (FileInfo file in DicF.GetFiles())
                    {
                        file.Delete();
                    }
                    DicF.Delete(true);
                }
                System.IO.DirectoryInfo di = new DirectoryInfo(PathTemp);
                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                Directory.Delete(PathTemp);
            }

            if (!Directory.Exists(PathTemp))
                Directory.CreateDirectory(PathTemp);
            try
            { 
               var datas = _PickingListRepository.FindBy(a => a.Id == Id)
                      .Include(i => i.PackingBox )
                      .FirstOrDefault();

                if (datas == null)
                    return RedirectToAction("Index");

                byte[] mergedPdf = null;
                List<byte[]> pdf = new List<byte[]>();
                var pgSize = new iTextSharp.text.Rectangle(200, 297);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (Document document = new Document())
                    {
                        document.SetPageSize(pgSize);
                        document.SetMargins(3, 3, 3, 3);
                        using (PdfCopy copy = new PdfCopy(document, ms))
                        {
                            document.Open();
                            foreach (var P in datas.PackingBox.Where(w=> w.PackingBoxStatusId_FK!=3))
                            {
                                Model.PackingBox PIL = new Model.PackingBox();
                                PIL = _PackingBoxRepository.FindBy(a => a.Id == P.Id).FirstOrDefault();

                                if (PIL == null)
                                    return RedirectToAction("Index");

                                vm = new PakingBoxVM(PIL);

                                #region Bar Codes

                                //Folio
                                System.Drawing.Image ImgFolio = BarCode.BarCodeQR(vm.FolioComplet.ToString());
                                FullPath = PathTemp + "/" + vm.Folio.ToString() + "_" + "Folio.png";
                                ImgFolio.Save(FullPath);
                                ViewBag.ImgFolio = FullPath;

                                #endregion
                                var builder = new PDFResult(this, "PDFPackingBOX", vm, true, 180, 297, 3, 3, 3, 3);
                                var pdf2 = builder.GetPdfLabels();
                                var Path = PathTemp + "/" + vm.Folio.ToString() + "_" + "Folio.pdf";
                                System.IO.File.WriteAllBytes(Path, pdf2.FileContents); 

                                using (var reader = new PdfReader(Path))
                                {
                                    copy.AddDocument(reader);
                                }
                            }  
                            document.Close();
                        }
                    }
                    mergedPdf = ms.ToArray();
                    return File(mergedPdf, "application/pdf");
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
            }
        }
         
        public ActionResult PDFPackingBOXLog(int Id)
        {
            PakingBoxVM vm = new PakingBoxVM();
            string FullPath = ""; 
            try
            {
                Model.PackingBox PIL = new Model.PackingBox();
                PIL = _PackingBoxRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (PIL == null)
                    return RedirectToAction("Index");

                string PathTemp = Server.MapPath("~/Files/Labels/PakingBox/" + PIL.Id);

                vm = new PakingBoxVM(PIL);

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);

                //Folio
                System.Drawing.Image ImgFolio = BarCode.BarCodeQR(vm.FolioComplet.ToString());
                FullPath = PathTemp + "/" + vm.Folio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;


                //Folio
                System.Drawing.Image NoTracking = BarCode.BarCode128(vm.NoTracking.ToString(),60);
                FullPath = PathTemp + "/" + vm.NoTracking.ToString() + "_" + "Folio.png";
                NoTracking.Save(FullPath);
                ViewBag.NoTracking = FullPath;
                #endregion

                var builder = new PDFResult(this, "PDFPackingBOXLog", vm, true, 400, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                if (Directory.Exists(PathTemp))
                {
                    System.IO.DirectoryInfo di = new DirectoryInfo(PathTemp);
                    foreach (FileInfo file in di.GetFiles())
                    {
                        file.Delete();
                    }
                    Directory.Delete(PathTemp);
                }

                return pdf;

            }
            catch (Exception e)
            { }

            return View(vm);
        }
         
        public ActionResult BoxReport()  
        {
            ICollection<PakingBoxVM> lst = new List<PakingBoxVM>();

            DateTime DateStart = DateTime.Now.AddDays(-21);
            DateTime DateEnd = DateTime.Now.AddDays(1);

            try
            {
                var data = _PackingBoxRepository.GetAll().Where(w => w.Created_Date >= DateStart && w.Created_Date <= DateEnd);

                if (data != null)
                {
                    foreach (var item in data)
                        lst.Add(new PakingBoxVM(item));
                } 
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Report Box;";
                Helpers.Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
            }
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.StatusBox = GetBoxStatus();

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(lst);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoxReport(DateTime DateStart, DateTime DateEnd, int? cmbProvider, int? cmbStatus )
        {
            ICollection<PakingBoxVM> lst = new List<PakingBoxVM>();

            try
            {
                DateEnd = DateEnd.AddDays(1);
                  var data = _PackingBoxRepository.GetAll().Where(w=> w.Created_Date>= DateStart && w.Created_Date <= DateEnd
                && (w.ProviderId_FK== cmbProvider || cmbProvider==null)
                && (w.PackingBoxStatusId_FK == cmbStatus || cmbStatus == null)
                );

                if (data != null)
                {
                    foreach (var item in data)
                        lst.Add(new PakingBoxVM(item));
                }


                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Report Box;";
                Helpers.Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
            }
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.StatusBox = GetBoxStatus();  

            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(lst);
        }
         
        public ActionResult IndexBox(bool SendMail = false, int? InvoiceId = null)
        {
            ICollection<PickingListVM> lst = new List<PickingListVM>();

            try
            {
                DateTime DateStart = DateTime.Now.AddDays(-21);
                DateTime DateEnd = DateTime.Now;


                int? cmbSeller = null;
                if (User.IsInRole("Vendedor") && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var data = _PickingListRepository.GetPickingList(DateStart, DateEnd, null, null, CurrentCompanyId, cmbSeller).Where(w => w.SA_StatusId_FK == 110);
                 
                foreach (var item in data)
                    lst.Add(new PickingListVM(item));

                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                ViewBag.UserWarehouse = UserWarehouse;
                ViewBag.UserSales = UserSales;

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo PickingList;";
                Helpers.Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch
            {
            }

            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.Status = CmbStatus;
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.SendMail = SendMail;
            ViewBag.InvoiceId = InvoiceId;
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexBox(DateTime DateStart, DateTime DateEnd, int? cmbApplicant, int? cmbSeller)
        {
            ICollection<PickingListVM> lst = new List<PickingListVM>();

            try
            {
                if (User.IsInRole("Vendedor") && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var data = _PickingListRepository.GetPickingList(DateStart, DateEnd, cmbApplicant, null, CurrentCompanyId, cmbSeller).Where(w => w.SA_StatusId_FK == 110);

                if (data != null)
                {
                    foreach (var item in data)
                        lst.Add(new PickingListVM(item));
                }

                bool UserWarehouse = false, UserSales = false;

                if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
                    UserWarehouse = true;

                if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
                    UserSales = true;


                ViewBag.UserWarehouse = UserWarehouse;
                ViewBag.UserSales = UserSales;
            }
            catch
            {
            }
            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.Status = CmbStatus;
            ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            ViewBag.SendMail = false;
            ViewBag.InvoiceId = null;
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(lst);
        }
         
        public ActionResult ValLabelPackingBox()
        {
            PakingBoxVM vm = new PakingBoxVM();
            try
            {

            }
            catch (Exception e)
            { }
            ViewBag.PICK_automatico = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick;
            ViewBag.Mayoreo = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Mayoreo;
            ViewBag.PICK_Caducidad = User.IsInRole("PICK_Caducidad");
            ViewBag.PICK_Cambio_Lote = User.IsInRole("PICK_Cambio_Lote");

            return View(vm);
        }
        #endregion


        #endregion

        #region PackingBox 


        [HttpPost]
        public ActionResult GetArticleInventory(string Code)
        {
            try
            {
                var data = _WarehouseItemRepository.FindBy(a => a.Article.Code == Code && a.Quantity!=0 && a.Warehouse.Code == "EBJ").FirstOrDefault();
                if (data == null)
                    return Json(0);
                var dataLote = data.Warehouse_Lot.Where(w => w.Warehouse_LotItem.Any(a=> a.CurrentQuantity != 0)).FirstOrDefault();
                var LotItemOriginal = Helpers.Utilities.GetLotItemParent(dataLote.Warehouse_LotItem.FirstOrDefault());
                return Json(
                                new
                                {
                                    Article = data.Article.Code+" | "+ data.Article.Name,
                                    ArticleCode = data.Article.Code,
                                    LotItemFolio = LotItemOriginal.Folio,
                                    Serie = dataLote.Warehouse_LotItem.FirstOrDefault().NoSerie,
                                    Lot = dataLote.Lot,
                                    AddQuantity = 1
                                }
                            );
            }
            catch
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult SaveBox(int Id,int Folio, List<PakingBoxItemVM> Box, List<PakingBoxItemVM> Picking)
        {
            try
            {
                var PIC = _PickingListRepository.GetSingle(s => s.Id == Id);

                PackingBox PB = new PackingBox(); 
                PB.Folio = Folio;
                PB.PickingListId_FK = Id;
                PB.PackingBoxStatusId_FK = 1;
                PB.Created_Date = DateTime.Now;
                PB.Created_User = CurrentUserId;


                PackingBoxLog PBL = new PackingBoxLog();
                PBL.Comments = "";
                PBL.Created_Date = DateTime.Now;
                PBL.Created_User = CurrentUserId;
                PBL.PackingBoxStatusId_FK = PB.PackingBoxStatusId_FK;
                PB.PackingBoxLog.Add(PBL);

                foreach (var b in Box)
                {
                    var WI = _Warehouse_LotItemRepository.GetSingle(s => s.Warehouse_Lot.Lot == b.Lot && s.CurrentQuantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Code == "EBJ");
                    PackingBox_WarehouseItem PBW = new PackingBox_WarehouseItem();
                    PBW.Quantity = b.AddQuantity;
                    PBW.WHS_WarehouseLotItemId_FK = WI.Id;
                    PBW.Created_Date = DateTime.Now;
                    PBW.Created_User = CurrentUserId;
                    PB.PackingBox_WarehouseItem.Add(PBW); 

                    if (b.AddQuantity > 0 )
                    {
                        var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WI.Id, a => a.Warehouse_Lot.WarehouseItem.Article);
                        if (Lots.CurrentQuantity > 0 && Lots.CurrentQuantity >= b.AddQuantity)
                        { 

                            Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - b.AddQuantity, CurrentUserId);
                            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - b.AddQuantity, CurrentUserId);

                            _Warehouse_LotItemRepository.Edit(Lots); 

                            #region Historico

                            decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                            Warehouse_Historical historical = new Warehouse_Historical();
                            historical.AddWarehouseHistorical(Lots, 1, PIC.Id, (Lots.CurrentQuantity + b.AddQuantity), b.AddQuantity, false, CurrentUserId, PIC.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + b.AddQuantity, AverageCost, AverageCost);
                            _Warehouse_HistoricalRepository.Add(historical);

                            #endregion

                            #region Reservados

                            var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == WI.Id).FirstOrDefault();
                            if (reserva == null)
                            {
                                Warehouse_Reserved reserved = new Warehouse_Reserved();
                                reserved.UpdateWarehouseReserved(WI.Id, b.AddQuantity, 0, 1, PIC.Id, CurrentUserId, true, true, PIC.Folio);
                                _Warehouse_ReservedRepository.Add(reserved);
                            }
                            else
                            {
                                reserva.UpdateWarehouseReserved(WI.Id, b.AddQuantity, reserva.Quantity, 1, PIC.Id, CurrentUserId, false, true, PIC.Folio);
                                _Warehouse_ReservedRepository.Edit(reserva);
                            }

                            #endregion
                        }
                    }
                }  
                foreach (var b in Picking)
                {
                    var WI = _PickingListItemLotRepository.GetSingle(s => s.Warehouse_LotItem.Warehouse_Lot.Lot == b.Lot 
                    && s.Quantity != 0
                    && s.PickingListItem.PickingList.Id==Id);

                    PackingBox_PickingItem PBW = new PackingBox_PickingItem();
                    PBW.Quantity = b.AddQuantity;
                    PBW.PIL_PickingListItemLotId_FK = WI.Id;
                    PBW.Created_Date = DateTime.Now;
                    PBW.Created_User = CurrentUserId;
                    PB.PackingBox_PickingItem.Add(PBW);
                }
                _PackingBoxRepository.Add(PB);
                _unitOfWork.Commit();
                return Json(PB.Id);

            }
            catch(Exception e)
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult DeleteBox(int Id )
        {
            try
            {
                var PB = _PackingBoxRepository.GetSingle(s => s.Id == Id);

                PB.PackingBoxStatusId_FK = 3;
                PB.Modified_Date = DateTime.Now;
                PB.Modified_User = CurrentUserId;

                PackingBoxLog PBL = new PackingBoxLog();
                PBL.Comments = "";
                PBL.Created_Date = DateTime.Now;
                PBL.Created_User = CurrentUserId;
                PBL.PackingBoxStatusId_FK = PB.PackingBoxStatusId_FK;
                PB.PackingBoxLog.Add(PBL);

                foreach (var box in PB.PackingBox_WarehouseItem)
                {
                    #region Inventario Fisico
                    var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == box.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                    if (LotFisico != null)
                    {
                        LotFisico.CurrentQuantity += box.Quantity;
                        LotFisico.Warehouse_Lot.WarehouseItem.Quantity += box.Quantity;
                        LotFisico.Finished = false;

                        _Warehouse_LotItemRepository.Edit(LotFisico);

                        #region Historico

                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        Warehouse_Historical historical = new Warehouse_Historical();
                        historical.AddWarehouseHistorical(LotFisico, 1, PB.PickingList.Id, (LotFisico.CurrentQuantity - box.Quantity), box.Quantity, true, CurrentUserId, PB.PickingList.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - box.Quantity, AverageCost, AverageCost);
                        _Warehouse_HistoricalRepository.Add(historical);

                        #endregion
                    }
                    #endregion

                    #region Inventario Reservados

                    var LotReservado = _Warehouse_ReservedRepository.FindBy(
                                                                            a => a.WHS_WarehouseLotItemId_FK == box.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                    if (LotReservado != null)
                    {
                        LotReservado.UpdateWarehouseReserved(box.WHS_WarehouseLotItemId_FK, box.Quantity, LotReservado.Quantity, 10, PB.PickingList.Id, CurrentUserId, false, false, PB.PickingList.Folio);
                        _Warehouse_ReservedRepository.Edit(LotReservado);
                    }

                    #endregion 
                }

                _PackingBoxRepository.Edit(PB);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult SearchPacking(string LotItemFolio)
        {
            try
            {
                var PB = LotItemFolio.Split('-');
                var Pref = _CompanyStartFolio.GetSingle(s => s.Cat_CompanyId_FK == CurrentCompanyId).PrefixPickingList;

                if (PB.Count() == 0)
                {
                    return Json(0);
                }
                else
                {
                    string PickFolio =  PB[0].Replace(Pref, "").Trim();
                    string BoxFolio = PB[1].Trim();

                    var Picking = _PackingBoxRepository.GetSingle(s => s.Folio+"" == BoxFolio && s.PickingList.Folio+"" == PickFolio);
                    return Json(new { id = Picking.Id, exist = (Picking.Weight != null && Picking.Weight != 0) });

                } 

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult SavePackingWeight(int Id, decimal Weight)
        {
            try
            {
                var PB = _PackingBoxRepository.GetSingle(s => s.Id == Id);

                PB.Weight = Weight;
                PB.Modified_Date = DateTime.Now;
                PB.Modified_User = CurrentUserId;
                if (PB.PickingList.PackingBox.Any(a => a.Weight != null && a.Weight != 0))
                {
                    PB.PackingBoxStatusId_FK = 5;
                }

                PackingBoxLog PBL = new PackingBoxLog();
                PBL.Comments = Resource.Capture + " " + Resource.Weight;
                PBL.Created_Date = DateTime.Now;
                PBL.Created_User = CurrentUserId;
                PBL.PackingBoxStatusId_FK = PB.PackingBoxStatusId_FK;
                PB.PackingBoxLog.Add(PBL);

                _PackingBoxRepository.Edit(PB);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult SaveProvider(int Id, int cmbProvider)
        {
            try
            {
                var PIC = _PickingListRepository.GetSingle(s => s.Id == Id);

                foreach (var PB in PIC.PackingBox)
                {
                    PB.ProviderId_FK = cmbProvider;
                    PB.Modified_Date = DateTime.Now;
                    PB.Modified_User = CurrentUserId;
                    _PackingBoxRepository.Edit(PB);
                }
                _unitOfWork.Commit();
                return Json(1);

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }
         
        [HttpPost]
        public ActionResult ConfirmReception(int Id)
        {
            try
            {
                var PB = _PackingBoxRepository.GetSingle(s => s.Id == Id);

                PB.PackingBoxStatusId_FK = 4;
                PB.Modified_Date = DateTime.Now;
                PB.Modified_User = CurrentUserId;


                PackingBoxLog PBL = new PackingBoxLog();
                PBL.Comments = "";
                PBL.Created_Date = DateTime.Now;
                PBL.Created_User = CurrentUserId;
                PBL.PackingBoxStatusId_FK = PB.PackingBoxStatusId_FK;
                PB.PackingBoxLog.Add(PBL);

                _PackingBoxRepository.Edit(PB);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }
         
        public ActionResult PackingBoxLogSee(int Id)
        {
            try
            {
                var data = _PackingBoxRepository.GetSingle(a => a.Id == Id,
                    i => i.PackingBoxLog.Select(s => s.User),
                    i => i.PackingBoxLog.Select(s => s.PackingBoxStatus));

                List<PPInvoiceHistoricalVM> Result = new List<PPInvoiceHistoricalVM>();
                foreach (var log in data.PackingBoxLog)
                {
                    Result.Add(new PPInvoiceHistoricalVM(log));
                }

                return Json(Result);
            }
            catch
            {

                return Json(0);
            }
        }


        public ActionResult ValLabelPB(string NoTracking, string Folio)
        {
            try
            { 
                var PB = Folio.Split('-');
                var Pref = _CompanyStartFolio.GetSingle(s => s.Cat_CompanyId_FK == CurrentCompanyId).PrefixPickingList;

                if (PB.Count() == 0)
                {
                    return Json(0);
                }
                else
                {
                    string PickFolio = PB[0].Replace(Pref, "").Trim();
                    string BoxFolio = PB[1].Trim();

                    var Val = _PackingBoxRepository.GetAll().Any(a => a.PickingList.Folio+"" == PickFolio && a.Folio+"" == BoxFolio && a.NoTracking == NoTracking && a.PackingBoxStatusId_FK != 3);

                    return Json(Val);

                } 
            }
            catch
            {

                return Json(0);
            }
        }


        public ActionResult ValNoTrackingExist(string NoTracking)
        {
            try
            {
                 
                var Val = _PackingBoxRepository.GetAll().Any(a => a.NoTracking == NoTracking && a.PackingBoxStatusId_FK != 3);

                return Json(Val);
            }
            catch
            {

                return Json(0);
            }
        }
        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult GetDefaulValuesForCustomer(int CustomerId, int WarehouseId)
        {
            try
            {
                var data = _CustomerRepository.FindBy(a => a.Id == CustomerId).FirstOrDefault();
                if (data == null)
                    return Json(0);
                var Articles = _ComboBoxExtensions.GetArticleForCustomer(CustomerId, WarehouseId);
                List<GenericCatalogVM> vmShipto = new List<GenericCatalogVM>();
                foreach (var item in data.CustomerShipTo)
                    vmShipto.Add(new GenericCatalogVM(item));

                return Json(
                                new
                                {
                                    Currency = data.Cat_CurrencyId_FK,
                                    CreditDays = data.Cat_PaymentTermsId_FK,
                                    Incoterm = data.Cat_IncotermId_FK,
                                    data.Foreign,
                                    ShipTo = vmShipto,
                                    Articles
                                }
                            );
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
        public ActionResult GetLotSForArticle(int WarehouseId, int ArticleId, int? UM_ToShowId=null)
        {
            ICollection<PickingListItemLotVM> Lot = new List<PickingListItemLotVM>();

            //TODO
            try
            {

                var ItemData = _ArticleRepository.FindBy(a => a.Id == ArticleId && a.Cat_CompanyId_FK == CurrentCompanyId)
                                                 .AsNoTracking()
                                                 .FirstOrDefault();
                bool CodeSat = ItemData.Cat_UnitOfMeasureId_FK== UM_ToShowId;

                decimal Um_conversion_equivalent = 1;
                if(ItemData != null && UM_ToShowId!=null)
                    Um_conversion_equivalent = _UnitOfMeasureConversion.GetEquivalentUMConversions(ItemData.Cat_UnitOfMeasureId_FK, UM_ToShowId.Value, ItemData.Id);
                

                if (_Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutoPick)
                {
                    Lot = GetLotSForArticleAuto(ArticleId);
                }
                else
                {


                    Lot= _Warehouse_LotItemRepository.FindBy(a =>
                                                            a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                                            a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId &&
                                                            a.CurrentQuantity > 0 &&
                                                            a.Finished == false &&
                                                            a.Consolidated != true &&
                                                            a.Warehouse_Lot.IntegratedCost)
                                                .AsNoTracking()
                                                .ToList()
                                                .Select(lot => new PickingListItemLotVM(lot, Um_conversion_equivalent, CodeSat)).ToList();

                                }


                var jsonResult = Json(Lot.OrderBy(o => o.Date_Expiration).ToList());
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        public ActionResult ExitInventoryByManualInvoice(int PickingId)
        {
            try
            {


                var DataPicking = _PickingListRepository.GetSingle(a => a.Id == PickingId && a.Sale.Cat_CompanyId_FK==CurrentCompanyId);

                if (DataPicking == null)
                    return Json(9);

                if (DataPicking.Invoiced == true || DataPicking.SA_StatusId_FK != 110)
                    return Json(0);

                var _CompanyData = _Company.GetSingle(a => a.Id == CurrentCompanyId);
                if (!_CompanyData.CompanySystemAlteration.InventoryExitByManualInvoice)
                    return Json(0);

                Model.Bank _BankData=null;

                if ( _CompanyData.CompanySystemAlteration.ManualInvoiceBankId_FK != null)
                {
                    _BankData = _BankRepository.GetSingle(a => a.Id == _CompanyData.CompanySystemAlteration.ManualInvoiceBankId_FK && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                    if (_BankData == null)
                        return Json(0);
                }




                //
                //if (DataPicking.Sale.Sys_TypeSaleId_FK != 4 && !DataPicking.Sale.Company.CompanySystemAlteration.ExitNote)
                //return Json(0);

                bool MermaAdjust = false;

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    DataPicking.Invoiced = true;
                    DataPicking.ExitInventoryManual = true;
                    DataPicking.AutomaticInvoiced = false;
                    MermaAdjust = DataPicking.ExitInventoryManual.Value;
                    decimal TotalInvoice = 0;
                    foreach (var PickingItem in DataPicking.PickingListItem)
                    {
                        PickingItem.Invoiced = true;
                        TotalInvoice += (PickingItem.AssortedQuantity * PickingItem.SaleItem.UnitPrice).Value;

                        foreach (var itemLot in PickingItem.PickingListItemLot)
                        {

                            #region Inventario Fisico
                            var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                            if (LotFisico != null)
                            {
                                decimal LotCurrentQantity = LotFisico.CurrentQuantity;
                                decimal WItemQuantity = LotFisico.Warehouse_Lot.WarehouseItem.Quantity;

                                decimal LotQuantityAfterReturn = LotCurrentQantity+itemLot.Quantity;
                                decimal WItemAfterAdjust = WItemQuantity + itemLot.Quantity;

                                //LotFisico.CurrentQuantity += itemLot.Quantity;
                                //LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                //LotFisico.Finished = false;

                                //_Warehouse_LotItemRepository.Edit(LotFisico);

                                #region Historico

                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historicalReturn = new Warehouse_Historical();
                                historicalReturn.AddWarehouseHistorical(LotFisico, (int)Enum_Sys_HistoricalTypeMovement.PickingList,
                                                                  DataPicking.Id, LotCurrentQantity, itemLot.Quantity, true, 
                                                                  CurrentUserId, DataPicking.Folio,WItemQuantity,
                                                                  AverageCost,AverageCost);
                                _Warehouse_HistoricalRepository.Add(historicalReturn);


                                Warehouse_Historical historicalAdjust = new Warehouse_Historical();
                                historicalAdjust.AddWarehouseHistorical(LotFisico, (int)Enum_Sys_HistoricalTypeMovement.Merma,
                                                                  DataPicking.Id, LotQuantityAfterReturn, itemLot.Quantity,false,
                                                                  CurrentUserId, DataPicking.Folio, WItemAfterAdjust,
                                                                  AverageCost, AverageCost);
                                _Warehouse_HistoricalRepository.Add(historicalAdjust);


                                #endregion
                            }
                            #endregion


                            #region Reservados
                            var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                            if (reservado != null)
                            {
                                reservado.UpdateWarehouseReserved(itemLot.WHS_WarehouseLotItemId_FK, itemLot.Quantity, reservado.Quantity, 1, PickingId, CurrentUserId, false, false, DataPicking.Folio);
                                _Warehouse_ReservedRepository.Edit(reservado);
                            }
                            #endregion

                        }
                    }

                    if (_BankData != null)
                    {
                     
                        BankTransactionVM transactionVM = new BankTransactionVM
                        {
                            Concept = string.Format("{0}{1}", _CompanyData.CompanyStartFolio.PrefixPickingList, DataPicking.Folio),
                            Deposit = TotalInvoice,
                            ExchangeRate = 1,
                            Balance = _BankData.Balance + TotalInvoice,
                            BankId=_BankData.Id,
                            DateBank=DateTime.Now,
                            WayToPayId=22,//Efectivo
                            TypeTransactionId=3//Deposito
                            

                        };
                        BankTransaction NewBT = new BankTransaction
                        {
                            Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId)
                        };

                        _BankData.Balance += TotalInvoice;
                        NewBT.UpdateBankTransaction(transactionVM, CurrentUserId, true, false);
                        _BankTransactionRepository.Add(NewBT);
                        _BankRepository.Edit(_BankData);
                    }

                    _unitOfWork.Commit();

                    scope.Complete();
                }

                _IPolicyService.CreatePolicy(321, DataPicking.Id, CurrentCompanyId, 1);

                return Json(1);

            }
            catch (Exception e)
            {

                return Json(0);
            }


        }

        [HttpPost]
        public ActionResult GetDataSale(int SaleId)
        {
            try
            {
                var DataSale = _SaleRepository.GetSingle(a => a.Id == SaleId);

                if (DataSale == null)
                    return Json(1);

                PickingListVM vm = new PickingListVM();
                vm = new PickingListVM(DataSale, DataSale.Company.CompanyStartFolio.PrefixSale);

                foreach (var item in vm.Lst_PickingListItem)
                {
                    var DataLots = _Warehouse_LotRepository.GetAvalaibleLotsByItem(DataSale.WHS_WarehouseId_FK, item.ArticleId.Value);
                    var Lots = new List<PickingListItemLotVM>();

                    foreach (var lot in DataLots)
                        foreach (var item2 in lot.Warehouse_LotItem.Where(a => a.Consolidated != false))
                            Lots.Add(new PickingListItemLotVM(item2, lot.Lot));
                    item.Lst_PickingListItemLotVM = Lots;



                }

                return Json(vm);
                //return Json(new { DataSale.Cat_CustomerId_FK, DataSale.CommitmentDate, DataSale.SaleItem.Select(a=>a.Idm) });
            }
            catch
            {

                return Json(0);
            }
        }


        public ActionResult GetSaleDataGral(int SaleId)
        {
            var DataSale = _SaleRepository.FindBy(a => a.Id == SaleId &&
                                                          a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                          (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4))//status=> autoizado|| picking parcial

                                           .AsNoTracking()
                                           .FirstOrDefault();

            if (DataSale == null)
                return Json(0);


            return Json(new
            {
                CustomerId = DataSale.Cat_CustomerId_FK,
                CommitmentDate=DataSale.CommitmentDate.ToString("yyyy-MM-dd"),
                Customer = string.Format("{0} | {1}", DataSale.Customer.Code, DataSale.Customer.Name)
            });




        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetDataSaleItem(int SaleId)
        {

            PickingListVM vm = new PickingListVM
            {
                Lst_PickingListItem = GetPickingListItemBySale(SaleId)
            };

            return PartialView("pvPickingListWithScannerV2tBody", vm);
            
        }

        [HttpPost]
        public ActionResult GetLotDataByLotItemFolio(int Folio, int SaleId)
        {
            try
            {
                var dataLot = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == Folio);

                if (dataLot == null)
                    return Json(0);

                int ArticleId = dataLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                var dataSale = _SaleRepository.GetSingle(a => a.Id == SaleId);

                if (dataSale != null)
                {
                    if (!dataSale.SaleItem.Any(a => a.Cat_ArticleId_FK == ArticleId))
                        return Json(1);
                }

                return Json(new { ItemId = ArticleId });
            }
            catch
            {

                return Json(0);
            }

        }

        public ActionResult GetAssuranceByVehicleIndentification(int VehicleIndentificationId)
        {
            try
            {
                var VehicleData = _IdentificacionVehicularRepository.GetSingle(a => a.Id == VehicleIndentificationId);

                if (VehicleData != null)
                    return Json(new {SeguroId= VehicleData.Cat_SegurosId_FK,OperadorId=VehicleData.TiposFiguraId_FK });

            }
            catch (Exception)
            {


            }

            return Json(0);
        }

        public ActionResult ChangeInvoiced(int PickingId)
        {
            try
            {
                var data = _PickingListRepository.GetSingle(a => a.Id == PickingId);

                if (data == null)
                    return Json(0);

                data.Invoiced = false;

                foreach (var item in data.PickingListItem)
                    item.Invoiced = false;

                _PickingListRepository.Edit(data);
                _unitOfWork.Commit();

                return Json(1);

            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        public ActionResult ChangeDate(int PickingId, DateTime date)
        {
            // date llega correctamente como DateTime

            try
            {
                var data = _PickingListRepository.GetSingle(x => x.Id == PickingId);

                if (data == null)
                    return Json(0);

                data.Created_Date = date;
                data.Modified_Date = DateTime.Now;
                data.Modified_User = CurrentUserId;

                _PickingListRepository.Edit(data);
                _unitOfWork.Commit();



                return Json(1);
            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion

        #region Private



        private bool NewPinckingListV3(PickingListVM vm, int? _Folio=null)
        {

            int PickingListId = 0;
            bool Succes = true;
            try
            {
                if (!ModelState.IsValid)
                    return false;


                var SaleData = _SaleRepository.GetSingle(a => a.Id == vm.SA_SaleId && a.Customer.Suspended == false);
                if (SaleData == null)
                    return false;

                if (SaleData.Company.CompanySystemAlteration.RequiredBoxesAtRecepcion)
                {
                   
                        
                        for(int i=0; i<vm.Lst_PickingListItem.Count; i++)
                        {
                            if (vm.Lst_PickingListItem[i].ItsInventory == false)
                                continue;

                            if (vm.Lst_PickingListItem[i].QuantityPickingList == 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                                continue;

                            if (vm.Lst_PickingListItem[i].Lst_DataLabelVM != null && vm.Lst_PickingListItem[i].Lst_DataLabelVM.Count > 0)
                                continue;

                            if (vm.Lst_PickingListItem[i].Cases > 0)
                                continue;

                            if(vm.Lst_PickingListItem[i].Cases==null)
                                ModelState.AddModelError($"Lst_PickingListItem[{i}].Cases", Resource.Required);
                            else
                                ModelState.AddModelError($"Lst_PickingListItem[{i}].Cases", Resource.GreaterThan +" 0");
                        }
                       
                }

                decimal PercentageExcess = ((decimal)SaleData.Company.CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;

                #region Validations

                if (!vm.Lst_PickingListItem.Any(a => a.QuantityPickingList > 0))
                    ModelState.AddModelError("Lst_PickingListItem", Resource.ErrorQuantityPickingList);

                var PickingSalesid = vm.Lst_PickingListItem.Where(a => a.QuantityPickingList > 0)
                                                           .Select(a => a.SA_SaleItemId)
                                                           .ToList();

                var SalesItems = _SaleItemRepository.FindBy(a => PickingSalesid.Contains(a.Id))
                                                    .AsNoTracking()
                                                    .ToList();
                var SalesToProcessVM = vm.Lst_PickingListItem.Where(a => a.QuantityPickingList > 0).ToList();
                for (int i = 0; i < SalesToProcessVM.Count(); i++)
                {

                    var item = SalesToProcessVM[i];   
                    var SaleItemId = item.SA_SaleItemId;

                    var SaleItem_Data = SalesItems
                                        .Where(a => a.Id == SaleItemId)
                                        .FirstOrDefault();
                  
                    if (SaleItem_Data == null)
                    {
                        ModelState.AddModelError("", string.Format("{0} ({1}{2})", Resource.AnUnexpectedError, SaleData.Id, item.SA_SaleItemId));
                        goto _return;

                    }
                    decimal Request = SaleItem_Data.Quantity - SaleItem_Data.QuantityPickingList;
                    var Um_ConversionEquivalent = _UnitOfMeasureConversion.GetEquivalentUMConversions(SaleItem_Data.Cat_UnitOfMeasureId_FK, SaleItem_Data.Article.Cat_UnitOfMeasureId_FK, SaleItem_Data.Cat_ArticleId_FK);

                    decimal ExcessAllowed = Request * PercentageExcess;

                    decimal LimiteSuperior = Request + ExcessAllowed;
                    //decimal LimiteInferior = Request - ExcessAllowed;

                    if (item.ItsInventory)
                    {
                        if (item.QuantityPickingList > LimiteSuperior)
                        {
                            if (vm.Lst_PickingListItem[i].QuantityPickingList > LimiteSuperior)
                                ModelState.AddModelError($"Lst_PickingListItem[{i}].QuantityPickingList", Resource.ExceedsTheAmountRequested);

                        }
                    }


                    if (item.ItsInventory)
                    {

                        if (item.ItsSerie && !string.IsNullOrEmpty(item.NoSeries))
                        {
                            item.Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();
                            List<string> Series = item.NoSeries.Split(',').Distinct().ToList();
                            var SeriesToProcess = Series.Where(a => !string.IsNullOrEmpty(a)).ToList();
                            var Lotes = _Warehouse_LotItemRepository.GetLotItemBySerieNoTrackingALL(item.ArticleId.Value, vm.WHS_WarehouseId.Value, false);

                            foreach (string serie in SeriesToProcess.AsParallel())
                            {
                                if (string.IsNullOrEmpty(serie))
                                    continue;

                                string _serie = serie.Trim();
                                _serie = _serie.Replace(" ", "");
                                var LotSerie = Lotes.Where(s => s.NoSerie.Contains(_serie)).FirstOrDefault();
                                if (LotSerie == null)
                                    ModelState.AddModelError("Lst_PickingListItem[" + i + "].NoSeries", string.Format("{0}={1} {2}", serie, Resource.NoSerie, Resource.NotFound));

                            }

                            if (item.QuantityPickingList < item.Lst_PickingListItemLotVM.Select(a => a.QuantitySupplied).Sum())
                                ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", "No es posible entregar mas de lo solicitado");

                        }
                        else//Lotes
                        {

                            if (!string.IsNullOrEmpty(item.JsonLots))//V1 se manejaban los lotes como json
                            {
                                var ListItem = new JavaScriptSerializer().Deserialize<List<PickingListItemLotVM>>(item.JsonLots);

                                if (ListItem != null)
                                    item.Lst_PickingListItemLotVM = ListItem;
                            }






                           
                            if (item.Lst_PickingListItemLotVM != null)
                            {
                                var LotsSupplied = item.Lst_PickingListItemLotVM.Where(a => a.QuantitySupplied > 0).ToList();
                                //foreach (var itemLot in LotsSupplied)
                                //    itemLot.QuantityBaseInventory = itemLot.QuantitySupplied * Um_ConversionEquivalent;


                                foreach (var item2 in LotsSupplied)
                                {
                                    var article = _ArticleRepository.GetSingle(x => x.Id == item.ArticleId);
                                    bool UOM = article.Cat_UnitOfMeasureId_FK == item.UnitOfMeasureId;
                                    var isAverange = _Warehouse_LotItemRepository.GetSingle(x => x.Id == item2.LotId);
                                    if (isAverange.BoxAverangeWeight != null&&isAverange.BoxAverangeWeight>0 && !UOM)
                                    {


                                        decimal pesoProm = isAverange.BoxAverangeWeight.Value;      
                                        decimal cajas = (decimal)item2.QuantitySupplied;                       
                                        decimal inventarioLbs = (decimal)isAverange.CurrentQuantity;          

                                        decimal pesoTeorico = cajas * pesoProm;                       
                                        decimal diferencia = Math.Abs(inventarioLbs - pesoTeorico);   
                                        decimal umbral = pesoProm * 0.05m;                            

                                     
                                        if (diferencia < umbral)
                                        {
                                            
                                            item2.QuantityBaseInventory = inventarioLbs;
                                        }
                                        else
                                        {
                                            
                                            item2.QuantityBaseInventory = cajas * pesoProm;
                                        }


                                        //item2.QuantityBaseInventory = item2.QuantitySupplied * isAverange.BoxAverangeWeight;
                                    }
                                    else
                                    {
                                        item2.QuantityBaseInventory = item2.QuantitySupplied * Um_ConversionEquivalent;
                                    }

                                   

                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId.Value);

                                    if (Lots.Finished || Lots.CurrentQuantity <= 0)
                                    {
                                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", string.Format("{0}:{1} {2}({3})", Resource.Error, Resource.Lot, Resource.Finished, Lots.Warehouse_Lot.Lot));
                                        continue;
                                    }

                                    if (Lots.Consolidated == true)
                                    {
                                        vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingConsolidated);
                                        continue;
                                    }




                                    //if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.QuantitySupplied && Lots.CurrentQuantity <= (item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantitySupplied)))
                                    //{
                                    //    ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPicking);
                                    //    vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                    //}

                                   

                                

                                    decimal TotalLote = item.Lst_PickingListItemLotVM.Where(a => a.LotId == item2.LotId.Value).Sum(b => b.QuantityBaseInventory) ?? 0;
                                    if (Lots.CurrentQuantity < item2.QuantityBaseInventory || Lots.CurrentQuantity < TotalLote)
                                    {
                                        ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPicking);
                                        vm.Lst_PickingListItem[i].QuantityToBeSupplied = 0;
                                    }

                                }
                            }


                        }

                    }
                    else
                    {
                        if (item.QuantityPickingList > item.Amount)
                            ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", "No es posible entregar mas de lo solicitado");
                    }

                    if (vm.Lst_PickingListItem[i].Kit)
                    {
                        if (vm.Lst_PickingListItem[i].QuantityPickingList == 0 || vm.Lst_PickingListItem[i].QuantityPickingList == null)
                            ModelState.AddModelError("Lst_PickingListItem[" + i + "].QuantityPickingList", Resource.ErrorPickingKit);
                    }
                }



                #endregion

                ViewBag.WarehoueDoingInventory = SaleData.Warehouse.DoingInventory;

                if (SaleData.Warehouse.DoingInventory)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));

                var CompanySystemAlteration = _Company.GetSingle(a => a.Id == CurrentCompanyId);

                bool PickingListUnified = CompanySystemAlteration.CompanySystemAlteration.UnifiedPickingList;


                bool AddReservado = true;
                
                if(CompanySystemAlteration.CompanySystemAlteration.Branch==true || CompanySystemAlteration.CompanySystemAlteration.PickingListTakesInventory==true)
                    AddReservado = false;

                if (vm.SaveAsDraft)
                {
                    AddReservado = true;
                    PickingListUnified = false;
                }

                vm.ItemsReserved = AddReservado;

                if (!ModelState.IsValid)
                    return false;


                int Folio = 0;

                if (_Folio == null)
                    Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);
                else
                    Folio = _Folio.Value;

                using (TransactionScope scope = new TransactionScope())
                {
                    Model.PickingList pickingList = new Model.PickingList();
                    pickingList.NewPinckingListV2(vm, Folio, CurrentUserId, true, PickingListUnified);
                    _PickingListRepository.Add(pickingList);
                    _unitOfWork.Commit();
                    PickingListId = pickingList.Id;

                    #region VersionII
                    var ItemsToProcess = vm.Lst_PickingListItem.Where(a => a.QuantityPickingList > 0).ToList();
                    foreach (var item in ItemsToProcess)
                    {

                        item.QuantityToBeSupplied = item.QuantityPickingList;
                        var dataItemSale = SaleData.SaleItem.Where(a => a.Id == item.SA_SaleItemId.Value).FirstOrDefault();


                        if (dataItemSale.Article.Gift == false)
                        {
                            dataItemSale.QuantityPickingList += item.QuantityToBeSupplied.Value;
                            _SaleItemRepository.Edit(dataItemSale);
                        }

                        PickingListItem PickingItem = new PickingListItem
                        {
                            Pil_PickingListId_FK = PickingListId
                        };
                        PickingItem.NewPickingListItem(item, CurrentUserId, true, PickingListUnified);
                        _PickingListItemRepository.Add(PickingItem);
                        _unitOfWork.Commit();
                        //////////////
                        ///
                        if (item.ItsInventory)
                        {
                            decimal AverageCost = dataItemSale.Article.AverageCost;
                            List<PickingListItemLot> lstPickingLots = new List<PickingListItemLot>();
                            List<Warehouse_Historical> lsthistorical = new List<Warehouse_Historical>();
                            List<Warehouse_Reserved> LstLoteReservas = new List<Warehouse_Reserved>();
                            if (item.ItsSerie)
                            {
                                item.Lst_PickingListItemLotVM = new List<PickingListItemLotVM>();
                                List<string> Series = item.NoSeries.Split(',').Distinct().ToList();


                                var SeriesToProcess = Series.Where(a => !string.IsNullOrEmpty(a)).ToList();

                                var ListLot = _Warehouse_LotItemRepository.GetLotItemBySerieNoTrackingEditALL(item.ArticleId.Value, vm.WHS_WarehouseId.Value, false);
                                var Witem = _WarehouseItemRepository.GetSingle(s => s.Cat_ArticleId_FK == item.ArticleId.Value && s.WHS_WarehouseId_FK == vm.WHS_WarehouseId.Value);
                                foreach (string serie in SeriesToProcess.AsParallel())
                                {
                                    if (string.IsNullOrEmpty(serie))
                                        continue;

                                    string _serie = serie.Trim();
                                    _serie = _serie.Replace(" ", "");
                                    var LotSerie = ListLot.Where(w => w.NoSerie.Contains(_serie)).FirstOrDefault();

                                    if (LotSerie == null)
                                    {
                                        ModelState.AddModelError("", string.Format("{0}({1}): {2} {3}", _serie, "", Resource.Serie, Resource.NotFound));
                                        Succes = false;
                                        goto _return;
                                    }
                                    else
                                    {

                                        PickingListItemLot _lot = new PickingListItemLot()
                                        {
                                            Pil_PickingListItemId_FK = PickingItem.Id,
                                            WHS_WarehouseLotItemId_FK = LotSerie.Id,
                                            Quantity = 1,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId
                                        };

                                        //LotSerie.UpdateWarehouseLotItemValue(LotSerie.CurrentQuantity - 1, CurrentUserId);
                                        //LotSerie.CurrentQuantity = 0; 
                                        lstPickingLots.Add(_lot);

                                        #region Historico



                                        Warehouse_Historical historical = new Warehouse_Historical();
                                        historical.AddWarehouseHistorical(LotSerie, 1, pickingList.Id, (LotSerie.CurrentQuantity), 1, false, CurrentUserId, pickingList.Folio, LotSerie.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost,"Draft");
                                        //_Warehouse_HistoricalRepository.Add(historical);
                                        lsthistorical.Add(historical);
                                        #endregion 
                                        #region Reservados
                                        if (AddReservado)//Agregar reservado
                                        {

                                            var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotSerie.Id);
                                            if (reserva == null)
                                            {
                                                Warehouse_Reserved reserved = new Warehouse_Reserved();
                                                reserved.UpdateWarehouseReserved(LotSerie.Id, 1, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                                                LstLoteReservas.Add(reserved);
                                                ///_Warehouse_ReservedRepository.Add(reserved);

                                            }
                                            else
                                            {
                                                reserva.UpdateWarehouseReserved(LotSerie.Id, 1, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);
                                                _unitOfWork.Commit();
                                            }
                                        }



                                        #endregion 
                                    }
                                }


                                if(lstPickingLots.Sum(a=>a.Quantity)!= PickingItem.Quantity)
                                {
                                    ModelState.AddModelError("", $"Error entre lotes y cantidadews en el articulo " +
                                                                $"{item.Article}, surtido: {item.QuantityPickingList}, " +
                                                                $"suma series: {item.Lst_PickingListItemLotVM.Sum(a => a.Quantity)}");

                                        throw new InvalidOperationException("Error validacion entre surtido y lotes (series)");
                                }

                                Witem.ChangeQuantityWarehouseItem(Witem.Quantity - SeriesToProcess.Count(), CurrentUserId);
                                _WarehouseItemRepository.Edit(Witem);


                            }
                            else
                            {
                                var Um_ConversionEquivalent = _UnitOfMeasureConversion.FindBy(a => a.UM_Base_UnitOfMeasureId_FK == dataItemSale.Article.Cat_UnitOfMeasureId_FK &&
                                                                                                 a.UM_Convert_UnitOfMeasureId_FK == dataItemSale.Cat_UnitOfMeasureId_FK)
                                                                                    .AsNoTracking()
                                                                                    .FirstOrDefault();

                                var LotsToProcess = item.Lst_PickingListItemLotVM.Where(a => a.QuantitySupplied > 0).ToList();
                                foreach (var ItemLot in LotsToProcess.AsParallel())
                                {


                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == ItemLot.LotId &&
                                                                                           //a.CurrentQuantity >= ItemLot.QuantitySupplied &&
                                                                                           a.CurrentQuantity >= ItemLot.QuantityBaseInventory &&
                                                                                           a.Finished == false);

                                    if (Lots == null)
                                    {
                                        Succes = false;
                                        ModelState.AddModelError("", string.Format("{0}({1}): {2} {3}", ItemLot.Serie, ItemLot.LotId, Resource.Serie, Resource.NotFound));
                                        goto _return;
                                    }


                                    PickingListItemLot _lot = new PickingListItemLot()
                                    {
                                        Pil_PickingListItemId_FK = PickingItem.Id,
                                        WHS_WarehouseLotItemId_FK = ItemLot.LotId.Value,
                                        //Quantity = ItemLot.QuantitySupplied.Value,
                                        Quantity = ItemLot.QuantityBaseInventory.Value,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId
                                    };

                                    //Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - ItemLot.QuantitySupplied.Value, CurrentUserId);
                                    //Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - ItemLot.QuantitySupplied.Value, CurrentUserId);
                                    Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - ItemLot.QuantityBaseInventory.Value, CurrentUserId);
                                    Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - ItemLot.QuantityBaseInventory.Value, CurrentUserId);

                                    lstPickingLots.Add(_lot);


                                    #region Historico

                                    //decimal AverageCost = Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    Warehouse_Historical historical = new Warehouse_Historical();
                                    //historical.AddWarehouseHistorical(Lots, 1, pickingList.Id, (Lots.CurrentQuantity + ItemLot.QuantitySupplied.Value), ItemLot.QuantitySupplied.Value, false, CurrentUserId, pickingList.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + ItemLot.QuantitySupplied.Value, AverageCost, AverageCost);
                                    historical.AddWarehouseHistorical(Lots, 1, pickingList.Id, (Lots.CurrentQuantity + ItemLot.QuantityBaseInventory.Value), ItemLot.QuantityBaseInventory.Value, false, CurrentUserId, pickingList.Folio, Lots.Warehouse_Lot.WarehouseItem.Quantity + ItemLot.QuantityBaseInventory.Value, AverageCost, AverageCost);
                                    lsthistorical.Add(historical);
                                    #endregion

                                    #region Reservados

                                    if (AddReservado)
                                    {
                                        var reserva = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == ItemLot.LotId.Value).FirstOrDefault();
                                        if (reserva == null)
                                        {
                                            Warehouse_Reserved reserved = new Warehouse_Reserved();
                                            //reserved.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantitySupplied.Value, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                                            reserved.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantityBaseInventory.Value, 0, 1, pickingList.Id, CurrentUserId, true, true, pickingList.Folio);
                                            _Warehouse_ReservedRepository.Add(reserved);
                                        }
                                        else
                                        {
                                            //reserva.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantitySupplied.Value, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);
                                            reserva.UpdateWarehouseReserved(ItemLot.LotId.Value, ItemLot.QuantityBaseInventory.Value, reserva.Quantity, 1, pickingList.Id, CurrentUserId, false, true, pickingList.Folio);

                                        }

                                    }


                                    #endregion



                                }


                            }

                            if (item.ItsSerie)
                            {
                                _Warehouse_ReservedRepository.AddRange(LstLoteReservas);

                                var Id = lstPickingLots.Select(s => s.WHS_WarehouseLotItemId_FK);
                                foreach (var lot in _Warehouse_LotItemRepository.GetAll().Where(w => Id.Contains(w.Id)))
                                {
                                    lot.UpdateWarehouseLotItemValue(lot.CurrentQuantity - 1, CurrentUserId);
                                }
                            }

                            _PickingListItemLotRepository.AddRange(lstPickingLots);
                            _Warehouse_HistoricalRepository.AddRange(lsthistorical);
                        }
                    }
                    #endregion


                    if (SaleData.SaleItem.Any(a => a.Quantity > a.QuantityPickingList))
                        SaleData.SA_StatusId_FK = 4;
                    else
                        SaleData.SA_StatusId_FK = 5;

                    if (ItemsToProcess.Where(w => w.ItsInventory).Count() == 0)
                        pickingList.SA_StatusId_FK = 110;

                    _unitOfWork.Commit();
                    scope.Complete();
                }


                if (PickingListUnified)//PickingList Unificado
                    _NotificationServices.AuthorizedPickingList(PickingListId, Resource.Accepted);
                else
                    _NotificationServices.NewPickingList(PickingListId);

                _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PickingListId, CurrentUserId, CurrentCompanyId);



            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                Succes = false;
            }


        _return:
            return Succes;
        }


        private void GetViewbags()
        {
            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
        }
        private IEnumerable<SelectListItem> CmbStatus
        {
            get
            {
                yield return new SelectListItem { Text = string.Format("{0}", Resource.Created), Value = 100.ToString() };
                yield return new SelectListItem { Text = string.Format("{0}", Resource.Assorted), Value = 110.ToString() };
                yield return new SelectListItem { Text = string.Format("{0}", Resource.Invoiced), Value = 110.ToString() };
                yield return new SelectListItem { Text = string.Format("{0}", Resource.Cancelled), Value = 130.ToString() };
                yield return new SelectListItem { Text = string.Format("{0}", Resource.Rejected), Value = 120.ToString() };
            }
        }

        private string GetPickingStatus(int StatusId, bool? Invoiced, int? TypeSale)
        {
            switch (StatusId)
            {
                case 100:
                    return Resource.Created;
                case 110:
                    {
                        if (Invoiced == true)
                            return Resource.Invoiced;
                        else
                        {
                            switch (TypeSale.Value)
                            {
                                case 1:
                                    return Resource.Assorted;
                                case 2:
                                    return Resource.Authorized;
                            }

                            return Resource.PendingInvoice;
                        }
                    }
                case 120:
                    return Resource.Rejected;
                case 130:
                    return Resource.Cancelled;
                default:
                    return "N/A";
            }
        }

        private IEnumerable<SelectListItem> GetSalesReadyForPicking(int? saleId=null)
        {

            var CompanyData = _Company.FindBy(a => a.Id == CurrentCompanyId)
                                      .AsNoTracking()
                                      .FirstOrDefault();

            string PrefixS = CompanyData.CompanyStartFolio.PrefixSale;

            var DataSale = _SaleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       (saleId==null || a.Id==saleId)&&
                                                      a.Folio > CompanyData.CompanyStartFolio.Sale &&
                                                      (a.SA_StatusId_FK == 2 || a.SA_StatusId_FK == 4)&&
                                                       !a.PickingList.Any(b => b.SA_StatusId_FK == 100 && b.ItsADraft == true)
                                                      
                                                  ).Select(a=>new { a.Folio, a.Id})
                                                  .AsNoTracking()
                                                  .ToList();

          
                foreach (var item in DataSale)
                    yield return new SelectListItem { Text = string.Format("{0}{1}", PrefixS, item.Folio), 
                        Value = item.Id.ToString() ,
                        Selected=item.Id==saleId
                    };
            

        }

        private List<PickingListItemVM> GetPickingListItemBySale(int SaleId)
        {
            var lstLots = new List<PickingListItemVM>();

            var DataSaleItems = _SaleItemRepository.FindBy(a => a.SA_SaleId_FK == SaleId &&
                                                          a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                          (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4) &&
                                                          a.QuantityPickingList < a.Quantity)//status=> autoizado|| picking parcial

                                           .AsNoTracking()
                                           .ToList();

            if (DataSaleItems == null)
                return lstLots;

            PickingListVM vm = new PickingListVM();
            //vm = new PickingListVM(DataSale, DataSale.Company.CompanyStartFolio.PrefixSale);

            foreach (var item in DataSaleItems)
                vm.Lst_PickingListItem.Add(new PickingListItemVM(item));


            int WarehouseId = DataSaleItems.First().Sale.WHS_WarehouseId_FK;
            foreach (var item in vm.Lst_PickingListItem)
            {
                var DataLots = _Warehouse_LotRepository.GetAvalaibleLotsByItem(WarehouseId, item.ArticleId.Value)
                                                       .AsNoTracking()
                                                       .ToList();
                //.Select(a => new PickingListItemLotVM());
                var Lots = new List<PickingListItemLotVM>();

                foreach (var lot in DataLots)
                    foreach (var item2 in lot.Warehouse_LotItem.Where(a => a.Consolidated != false))
                        Lots.Add(new PickingListItemLotVM(item2, lot.Lot));
                item.Lst_PickingListItemLotVM = Lots;



            }

            lstLots = vm.Lst_PickingListItem;
            return lstLots;
        }

        private ClsReturnInvoice InvoicedPickingList(int PickingId, InvoiceTransferInformationVM _InvoiceTransferInformationVM )
        {
            ResponseStamped stamped = new ResponseStamped();
            int newInvoiceId = 0;
            ClsReturnInvoice clsReturnInvoice = new ClsReturnInvoice();

            try
            {
                var pick = _PickingListRepository.GetSingle(a => a.Id == PickingId && a.SA_StatusId_FK == 110 );
                var StampInvoice = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.StampInvoice;

                if (pick == null)
                {
                    clsReturnInvoice.Error = true;
                    return clsReturnInvoice;
                }
                    //return false;

                InvoiceVM vm = new InvoiceVM
                {
                    CustomerId = pick.Sale.Cat_CustomerId_FK,
                    Cat_CurrencyId = pick.Sale.Cat_CurrencyId_FK,
                    Observations = pick.Observations,
                    PurchaseOrder = pick.Sale.PurchaseOrder,
                    ShipTo = pick.Sale.Cat_CustomerShipToId_FK,
                    StartDateForCreditDays = DateTime.Now,///Reisar de donde sale este dato
                    Cat_PaymentTermsId=pick.Sale.Cat_PaymentTermsId_FK,
                    ValueTaxesId = null,
                    RetentionRate = null,
                    Retention = false,
                    AddCfDI_Transfer = false,
                    ZeroRate = pick.Sale.ZeroRate,
                    PDFInvoiceTaxDetail = true,///Revisar
                };

                if (_InvoiceTransferInformationVM != null)
                {
                    vm.InvoiceTransferInformationVM = _InvoiceTransferInformationVM;
                    vm.AddCfDI_Transfer = pick.Sale.Incoterm.Code == "TP";
                    vm.WithCartaPorte = vm.AddCfDI_Transfer!=null && vm.AddCfDI_Transfer.Value;
                }
                

                var CustomerF = pick.Sale.Customer;
                ICollection<InvoiceItemVM> ListToInvoice = new List<InvoiceItemVM>();

                string PrefixPick = pick.Sale.Company.CompanyStartFolio.PrefixPickingList;
                foreach (var item in pick.PickingListItem)
                {
                    var _PickingListItem = new InvoiceItemVM(item, PrefixPick, (pick.Sale.ZeroRate ? 0 : decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"))));

                    if (_PickingListItem.Lst_item_items == null)
                        _PickingListItem.Lst_item_items = new List<InvoiceItem_ItemVM>();
                    _PickingListItem.Invoiced = true;
                    _PickingListItem.PickingListId = item.Pil_PickingListId_FK;

                    _PickingListItem.Lst_item_items.Add(new InvoiceItem_ItemVM() {
                        
                    Id=_PickingListItem.Id,
                    SA_SaleItemId_FK=_PickingListItem.SA_SaleItemId_FK,
                     AverageCost=_PickingListItem.AverageCost,
                     ArticleId=_PickingListItem.ArticleId,
                     Article=_PickingListItem.Article,
                     Code_SAT=_PickingListItem.Code_SAT,
                     UnitOfMeasure=_PickingListItem.UnitOfMeasure,
                     UnitPrice=_PickingListItem.UnitPrice,
                     QuantityToBeSupplied=_PickingListItem.QuantityToBeSupplied,
                     Impuesto=_PickingListItem.Impuesto,
                      Importe=_PickingListItem.Importe,
                      Observation=_PickingListItem.Observation
                    });
                    
                    ListToInvoice.Add(_PickingListItem);

                }


                #region ProcesoPrincipal
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    int Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    vm.Foreign = CustomerF.Foreign;
                    var ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency(pick.Sale.Cat_CurrencyId_FK);
                    //var ListToInvoice = vm.Lst_items.Where(s => s.Invoiced == true).ToList();
                    var ShipData = pick.Sale.CustomerShipTo; //_CustomerShipToRepository.FindBy(a => a.Id == vm.ShipTo).FirstOrDefault();

                    vm.Cat_SAT_UseCFDIId = CustomerF.Cat_SAT_UseCFDIId_FK;


                    CFDI_Invoice NewInvoice = new CFDI_Invoice
                    {
                        Cat_LegentInvoiceId_FK = pick.Sale.CustomerShipTo?.Cat_LegentInvoiceId_FK,
                        Cat_CompanyId_FK = CurrentCompanyId,
                        IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA")),
                        Cat_PaymentTermsId_FK = CustomerF.Cat_PaymentTermsId_FK.Value,
                        //Cat_SAT_UseCFDIId_FK = _CustomerRepository.GetSingle(s => s.Id == CustomerF.Id).Cat_SAT_UseCFDIId_FK.Value,
                        CurrentCfdiVersion = CurrentCfdiVersion
                    };
                    

                    if (StampInvoice == false)
                        NewInvoice.UUID = Guid.NewGuid().ToString().ToUpper();

                    NewInvoice.Cat_SAT_WayToPayId_FK = CustomerF.Cat_SAT_WayToPayId_FK.Value;
                    NewInvoice.Cat_SAT_PaymentMethodId_FK = CustomerF.Cat_SAT_PaymentMethodId_FK.Value;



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

                    _InvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();


             
                    var invoy = _PickingListRepository.GetSingle(a => a.Id == PickingId);//item.PickingListId);

                                invoy.Invoiced = true;

                                if (vm.ValueTaxesId != null && vm.Retention == true && vm.Foreign == false && vm.ZeroRate == false)
                                {
                                    invoy.Sale.Retention = true;
                                    invoy.Sale.RetentionRate = vm.RetentionRate;
                                    invoy.Sale.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;

                                }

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
                                                    reservado.UpdateWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, NewInvoice.Id, CurrentUserId, false, false, NewInvoice.Folio);
                                                    _Warehouse_ReservedRepository.Edit(reservado);
                                                }
                                            }
                                        }
                                        break;

                                }



                                _PickingListRepository.Edit(invoy);

                            //}
                       // }
                    

                    _unitOfWork.Commit();
                    if (StampInvoice)
                    {
                        stamped = SendInvoicePack(NewInvoice.Id);

                        if (!stamped.Error)
                        {
                            newInvoiceId = NewInvoice.Id;
                            scope.Complete();
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.PickingList, PickingId, CurrentUserId, CurrentCompanyId);
                            _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, newInvoiceId, CurrentUserId, CurrentCompanyId);
                        }
                        else
                        {
                            clsReturnInvoice.Error = true;
                            return clsReturnInvoice;
                        }
                    }
                    else
                    {
                        newInvoiceId = NewInvoice.Id;
                        scope.Complete();
                    }
                       
                        //return true;
                       // ModelState.AddModelError("", stamped.Msj);
                }
                #endregion

                #region Póliza
                /*
                 *  Si hay una nueva factura, generar la póliza correspondiente
                 *  y enviar a la pantalla detalle de la factura
                 */
                if (newInvoiceId > 0)
                {
                    var Invoice = _InvoiceRepository.FindBy(a => a.Id == newInvoiceId).FirstOrDefault();

                    if (Invoice != null &&StampInvoice)
                    {
                        /*
                        string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                        string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));


                        string uuid = new XMlToClassCFDI(CurrentCfdiVersion, PathXml).Get_UUID();
                        */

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
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.CFDI_Invoice, newInvoiceId, CurrentUserId, CurrentCompanyId);
                    //SendMailInvoice(newInvoiceId);
                    
                }
                #endregion

                #region Factura de Traslado

          

                if (stamped.Error == false && pick.Sale.Incoterm.Code == "TP")///Transporte propio, se le agrega Traslado
                {
                    TranferInvoice(newInvoiceId);
                }

                
                #endregion

                //return stamped.Error;
                clsReturnInvoice.Error = stamped.Error;
                clsReturnInvoice.InvoiceId = newInvoiceId;
                return clsReturnInvoice;

            }
            catch (Exception e)
            {
                clsReturnInvoice.Error = true;
                return clsReturnInvoice;
               // return true;
            }

          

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
                        DistanciaRecorrida = data.CFDI_InvoiceTransferInformation.DistanciaRecorrida,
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


        private ResponseStamped SendInvoicePack(int IdInvoice)
        {
            try
            {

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
                   , a => a.Company
                   ,a=>a.Company.SAT_TaxRegime
                   , a => a.CFDI_InvoiceItem
                   , a => a.SAT_UseCFDI
                   , a => a.CFDI_InvoiceItem.Select(s => s.Article)
                   , a => a.CFDI_InvoiceItem.Select(s => s.Article.UnitOfMeasure)
                   , a => a.CFDI_InvoiceItem.Select(b => b.PickingListItem.SaleItem.Sale)
                   , a => a.LegendInvoice
                   );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataInvoiceLocal.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.Folio.ToString();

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
                    UsoCFDI = dataInvoiceLocal.SAT_UseCFDI.Code,// "P01";
                    RegimenFiscalReceptor = dataInvoiceLocal.Customer.SAT_TaxRegime?.Code,


                };


                bool Foreign = dataInvoiceLocal.Customer.Foreign;
                if (dataInvoiceLocal.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                data.DataReceptor.RazonSocial = dataInvoiceLocal.Customer.CustomerBillTo.LegalName;
                data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Customer.CustomerBillTo.PostalCode;

                //XEXX010101000
                if (dataInvoiceLocal.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Sale_InvoiceTo != null)
                {
                    Sale_InvoiceTo sale_InvoiceTo = dataInvoiceLocal.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Sale_InvoiceTo;
                    data.DataReceptor.RFC = sale_InvoiceTo.RFC;



                    //data.DataReceptor.UsoCFDI = dataInvoiceLocal.SAT_UseCFDI.Code;//sale_InvoiceTo.SAT_UseCFDI.Code;

                    if (sale_InvoiceTo.RFC == "XAXX010101000")
                    {
                        //data.DataReceptor.RazonSocial = "PUBLICO EN GENERAL";
                        data.DataReceptor.DomicioFIscal = sale_InvoiceTo.Sale.Company.PostalCode;
                    }
                    else
                    {
                        data.DataReceptor.RazonSocial = sale_InvoiceTo.LegalName;
                        data.DataReceptor.DomicioFIscal = sale_InvoiceTo.PostalCode;
                    }
                    //data.DataReceptor.RegimenFiscalReceptor= dataInvoiceLocal.Customer.CustomerBillTo.re;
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







                List<ComercioExterior20.ComercioExteriorMercancia> comercioExteriorMercancias = new List<ComercioExterior20.ComercioExteriorMercancia>();
                //concepto

                if (dataInvoiceLocal.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceItem.Where(w => w.UnitPrice != 0))
                    {

                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            ClaveProdServ = item.Article.SAT_ProdServ_Key,
                            Cantidad = Tofixed._Tofixed(item.Quantity, 2),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Unidad = item.Article.UnitOfMeasure.DescriptionSAT,

                            Descripcion = item.Article.SAT_ProdServ_Key + "/" + item.Article.SAT_ProdServ_KeyDescription + "/" + item.Article.Name,//oConcepto.Descripcion = "Un misil para la guerra";
                            ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 6),
                            //NoIdentificacion= string.IsNullOrEmpty(item.Article.TariffFraction)?string.Empty: item.Article.TariffFraction,

                        };

                        if (!string.IsNullOrEmpty(item.Article.TariffFraction))
                            oConcepto.NoIdentificacion = item.Article.TariffFraction;

                        //if (!item.CFDI_InvoiceItemTaxes.Any())
                        oConcepto.ValorUnitario = Tofixed._Tofixed(oConcepto.ValorUnitario, 4);


                        oConcepto.Importe = Tofixed._Tofixed(oConcepto.Cantidad * oConcepto.ValorUnitario, 2);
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
                        decimal TasaIva = 0.160000m;
                        if (item.PickingListItem.SaleItem.ZeroRate || item.PickingListItem.SaleItem.Sale.Customer.Foreign || item.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId == 1)
                            TasaIva = 0.000000m;
                        var BaseOperaciones = Tofixed._Tofixed(item.Amount, 2);

                        if (item.Discount != null)
                        {
                            BaseOperaciones -= item.Discount.Value;
                            oImpuestoTrasladado.Base = Tofixed._Tofixed(BaseOperaciones, 2);
                        }
                        else
                        {
                            oImpuestoTrasladado.Base = BaseOperaciones;//Tofixed._Tofixed(item.Amount, 2);
                        }

                        if (item.CFDI_InvoiceItemTaxes != null && item.CFDI_InvoiceItemTaxes.Any())
                        {
                            if (item.PickingListItem.SaleItem.Article.Sys_TypeTaxeId_FK == 2)//impuestos incluidos
                            {
                                if (item.Invoice.InvoiceTaxSummary == false)//impuestos desglosados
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


                                        impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 6);

                                        tax.Total = impuestoTrasladado.Importe;

                                        _CFDI_InvoiceItemTaxesRepository.Edit(tax);

                                        if (tax.Iva)
                                        {
                                            BaseIva += (tax.Value * oConcepto.Cantidad);
                                            UnitPriceTax += Tofixed._Tofixed(tax.Value, 6);
                                            IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                        }
                                        else
                                        {
                                            UnitPriceWithTax -= Tofixed._Tofixed(tax.Value, 6);

                                        }
                                        lstImpuestosTrasladados.Add(impuestoTrasladado);
                                    }

                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                    {
                                        oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                        oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();


                                        oImpuestoTrasladado.TasaOCuota = tax.Value;

                                        item.UnitPrice = (Tofixed._Tofixed((UnitPriceWithTax / (1 + (tax.Value / 100))) - UnitPriceTax, 6));
                                        BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                        oImpuestoTrasladado.Base = Tofixed._Tofixed(BaseIva, 2);


                                        IvaSubtotal += (tax.Value * item.UnitPrice) / 100;

                                        oImpuestoTrasladado.TasaOCuota = TasaIva;
                                        oImpuestoTrasladado.Importe = Tofixed._Tofixed(IvaSubtotal * oConcepto.Cantidad, 2); //((item.UnitPrice * tax.Value) / 100) * oImpuestoTrasladado.Base;

                                        tax.Total = oImpuestoTrasladado.Importe;

                                        oConcepto.ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 2);
                                        oConcepto.Importe = Tofixed._Tofixed(item.UnitPrice * oConcepto.Cantidad, 2);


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


                                        impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 2);

                                        tax.Total = impuestoTrasladado.Importe;

                                        _CFDI_InvoiceItemTaxesRepository.Edit(tax);

                                        if (tax.Iva)
                                        {
                                            BaseIva += (tax.Value * oConcepto.Cantidad);
                                            UnitPriceTax += Tofixed._Tofixed(tax.Value, 6);
                                            IvaSubtotal += (tax.Value * tax.IvaValue) / 100;
                                        }
                                        else
                                        {
                                            UnitPriceWithTax -= Tofixed._Tofixed(tax.Value, 6);
                                            impuestoEstatal += Tofixed._Tofixed(tax.Value, 6);
                                        }



                                        lstImpuestosTrasladados.Add(impuestoTrasladado);
                                    }


                                    foreach (var tax in item.CFDI_InvoiceItemTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.Percentage))
                                    {


                                        oImpuestoTrasladado.TipoFactor = tax.ValueTaxes.Percentage ? "Tasa" : "Cuota";
                                        oImpuestoTrasladado.Impuesto = tax.ValueTaxes.Taxes.Code.ToString();
                                        oImpuestoTrasladado.TasaOCuota = tax.Value;


                                        oConcepto.ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 6);
                                        oConcepto.Importe = Tofixed._Tofixed(item.UnitPrice * oConcepto.Cantidad, 2);


                                        decimal UnitPrice = (Tofixed._Tofixed((item.UnitPrice - impuestoEstatal) / (1 + (tax.Value / 100)) - UnitPriceTax, 6));


                                        //BaseIva += (item.UnitPrice * oConcepto.Cantidad);
                                        oImpuestoTrasladado.Base = Tofixed._Tofixed((oConcepto.Importe - (impuestoEstatal * oConcepto.Cantidad)), 6);///BaseIva;


                                        IvaSubtotal += (tax.Value * UnitPrice) / 100;

                                        oImpuestoTrasladado.TasaOCuota = TasaIva;
                                        oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * tax.Value) / 100, 2);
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


                                    impuestoTrasladado.Importe = Tofixed._Tofixed((impuestoTrasladado.Base * impuestoTrasladado.TasaOCuota), 2);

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
                                    oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * TasaIva), 2);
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
                            oImpuestoTrasladado.Importe = Tofixed._Tofixed((oImpuestoTrasladado.Base * TasaIva), 2);


                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);
                        }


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
                                Importe = Tofixed._Tofixed((BaseOperaciones * item.Invoice.RetentionRate.Value) / 100, 2)// item.RetentionAmount.Value, 2)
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

                                if (comercioExteriorMercancias != null && comercioExteriorMercancias.Count > 0)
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

                                            mercancia.CantidadAduana += Tofixed._Tofixed(oConcepto.Cantidad * item.PickingListItem.SaleItem.Article.StandardMeasurement.Value, 3);

                                            NewItemCE = false;
                                        }
                                    }
                                }

                                if (NewItemCE)
                                {
                                    ComercioExterior20.ComercioExteriorMercancia Mercancia = new ComercioExterior20.ComercioExteriorMercancia()
                                    {

                                        CantidadAduana = Tofixed._Tofixed(oConcepto.Cantidad * item.PickingListItem.SaleItem.Article.StandardMeasurement.Value, 3),
                                        CantidadAduanaSpecified = true,
                                        FraccionArancelaria = item.Article.TariffFraction,
                                        FraccionArancelariaSpecified = !string.IsNullOrEmpty(item.Article.TariffFraction),
                                        NoIdentificacion = oConcepto.NoIdentificacion,
                                        UnidadAduana = item.PickingListItem.SaleItem.Article.SAT_CustomsUnitMeasurement.Code,

                                        UnidadAduanaSpecified = !string.IsNullOrEmpty(item.PickingListItem.SaleItem.Article.SAT_CustomsUnitMeasurement.Code),



                                    };
                                    Mercancia.ValorDolares = decimal.Round((dataInvoiceLocal.Cat_CurrencyId_FK == 2 ? oConcepto.Importe : (oConcepto.Importe * item.Invoice.ExchangeRate) / Exchangerate_US), 4);
                                    Mercancia.ValorUnitarioAduana = decimal.Round(Mercancia.ValorDolares / Mercancia.CantidadAduana, 4);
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
                        if (dataInvoiceLocal.LegendInvoice.TaxProvision.Length >= 1)
                            LeyendaFiscal.disposicionFiscal = dataInvoiceLocal.LegendInvoice.TaxProvision;
                    }

                    if (dataInvoiceLocal.LegendInvoice.Rule != "" && dataInvoiceLocal.LegendInvoice.Rule != null)
                    {
                        if (dataInvoiceLocal.LegendInvoice.Rule.Length >= 1)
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




                ///Comprobante
                data.DataComprobante = new DataComprobante
                {


                    //datos de comprobamte 
                    TipoDeComprobante = "I",
                    MetodoPago = dataInvoiceLocal.SAT_PaymentMethod.Code,//// "PUE";
                                                                         //LugarDeExpedicion = dataInvoiceLocal.Company.PostalCode

                };
                if (dataInvoiceLocal.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataInvoiceLocal.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataInvoiceLocal.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Company.Prefix, "SO", dataInvoiceLocal.Folio);
                data.DataComprobante.FormaPago = dataInvoiceLocal.SAT_WayToPay.Code;//CustomerRequest.Customer.WayToPay.0Folio;
                data.DataComprobante.CondicionesDePago = dataInvoiceLocal?.PaymentTerms?.Name;


                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Moneda = dataInvoiceLocal.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataInvoiceLocal.PurchaseOrder;

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                data.DataComprobante.Descuento = (dataInvoiceLocal.DiscountAmount == null ? 00 : dataInvoiceLocal.DiscountAmount.Value);

                data.DataComprobante.Total -= data.DataComprobante.Descuento;

                if (dataInvoiceLocal.Customer.Foreign)
                    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                else
                {
                    if (data.ListDataComprobanteConcepto.ListConceptos.Any(a => a.Impuestos != null))
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 
                        decimal descuento = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Descuento); //dataInvoiceLocal.Total; 

                        decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                        data.DataComprobante.Total = Tofixed._Tofixed((impuesto + (sub - descuento)), 2); ////el IVA se busacara por cliente

                        if (dataInvoiceLocal.Retention)
                        {
                            retention = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe));
                            data.DataComprobante.Total -= retention;
                        }
                    }
                }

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
                            TotalUSD = decimal.Round(comercioExteriorMercancias.Sum(a => a.ValorDolares), 2),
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
                                MunicipioSpecified = true,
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

                            }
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
                                // Calle = dataInvoiceLocal.CustomerShipTo.Street,

                            }
                        };

                        Lst_CEDestinatario.Add(new ComercioExterior20.ComercioExteriorDestinatario()
                        {
                            NumRegIdTrib = dataInvoiceLocal.CustomerShipTo.TAxId,
                            Nombre = dataInvoiceLocal.CustomerShipTo.Name,
                            Domicilio = comercioExteriorDestinatarioDomicilios.ToArray()

                        });


                        comercioExterior20.Mercancias = comercioExteriorMercancias.ToArray();
                        data.ComercioExterior20 = comercioExterior20;

                    

                    }
                    catch
                    {

                        return new ResponseStamped(Resource.ErrorDataForeignTrade, true);
                    }


                }

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                Security security = new Security();

                var DtaCompany = _Company.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

           

                string PassSAT = DtaCompany.PasswordSAT;
                
                string PathCER = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;

                Stamped stamped = new Stamped();

                string UserPAQ = "";
                string PassPaq = "";
                if (DtaCompany.ConfigPACS.Any(a=>a.PACId== DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq= EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                     UserPAQ = DtaCompany.UserNamePac;
                     PassPaq = DtaCompany.UserPasswordPac;
                }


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

            catch (Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
                //return false;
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
                                                                    a => a.CFDI_InvoiceTransferInformation.Seguros,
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
                string ParameterInvoice = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixInvoice;
                //_Company.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixCreditNote);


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
                    RegimenFiscal = "601",
                    RazonSocial = dataTranslate.Company.LegalName
                };

                if (dataTranslate.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataTranslate.Company.SAT_TaxRegime.Name;


                //receptor
                data.DataReceptor = new DataReceptor
                {
                    RFC = dataTranslate.Customer.RFC,
                    RegimenFiscalReceptor = dataTranslate.Customer.SAT_TaxRegime?.Code,
                    UsoCFDI = CurrentCfdiVersion == Model.System.enums.CfdiVersion.cfdi_33 ? "P01" : "S01",
                    
                    //dataTranslate.Customer.SAT_UseCFDI.Code,

                };

                //XEXX010101000

                if (dataTranslate.Customer.Foreign)
                    data.DataReceptor.RFC = "XEXX010101000";
                //else
                //    data.DataReceptor.RFC = "XAXX010101000";





                if (dataTranslate.Customer.CustomerBillTo == null)
                    return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);

                data.DataReceptor.RazonSocial = dataTranslate.Customer.CustomerBillTo.LegalName;
                //data.DataReceptor.UsoCFDI = data.DataReceptor.UsoCFDI;///"P01";//dataTranslate.SAT_UseCFDI.Code;// 

                data.DataReceptor.DomicioFIscal = dataTranslate.Customer.PostalCode;
                ///data.DataReceptor.RecidenciaFIscal = dataTranslate.Customer?.SAT_TaxRegime?.Code;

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
                            Cantidad = decimal.Parse(item.Quantity.ToString("0.00")),
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Importe = 0m,

                            Descripcion = item.Article.SAT_ProdServ_Key + "/" + item.Article.SAT_ProdServ_KeyDescription + "/" + item.Article.Name,//oConcepto.Descripcion = "Un misil para la guerra";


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
                if (dataTranslate.CFDI_InvoiceTransferInformation != null)
                {

                    data.CartaPorte = new CartaPorte
                    {
                        //data.CartaPorte.Ubicaciones;
                        TotalDistRec = 500.00m,
                        TotalDistRecSpecified = false,
                        TranspInternac = "No"//Sí || NO validar
                    };

                    #region Ubicacion

                    List<CartaPorteUbicacion> Lst_OrigenDestino = new List<CartaPorteUbicacion>
                {
                    new CartaPorteUbicacion()//Origen
                    {

                        FechaHoraSalidaLlegada = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        Domicilio = new CartaPorteUbicacionDomicilio()
                        {
                            Calle=dataTranslate.Company.Street,
                            NumeroExterior=dataTranslate.Company.OutdoorNumber,
                            CodigoPostal = dataTranslate.Company.PostalCode.ToString(),
                            Municipio=dataTranslate.Company.City.SAT_Code,
                            Pais = dataTranslate.Company.City?.State?.Country?.Code,
                            Estado = dataTranslate.Company.City?.State.CustomCode,

                        },
                        TipoUbicacion = CartaPorteUbicacionTipoUbicacion.Origen,
                        IDUbicacion = "OR000001",
                        RFCRemitenteDestinatario = dataTranslate.Company.RFC,
                        NombreRemitenteDestinatario = dataTranslate.Company.LegalName,
                        //DistanciaRecorrida=500m,


                    }
                };

                    var Destino = new CartaPorteUbicacion()//Destino
                    {
                        FechaHoraSalidaLlegada = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        //origin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.RequiredDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                        Domicilio = new CartaPorteUbicacionDomicilio()
                        {
                            Calle = origin.CustomerShipTo.Street,
                            NumeroExterior = origin.CustomerShipTo.OutdoorNumber,
                            CodigoPostal = origin.CustomerShipTo.PostalCode.ToString(),
                            Municipio = origin.CustomerShipTo.City.SAT_Code,
                            Pais = origin.CustomerShipTo.City?.State?.Country?.Code,
                            Estado = origin.CustomerShipTo.City?.State.CustomCode,

                        },
                        TipoUbicacion = CartaPorteUbicacionTipoUbicacion.Destino,
                        IDUbicacion = "DE000001",
                        RFCRemitenteDestinatario = (dataTranslate.Customer.Foreign ? "XEXX010101000" : dataTranslate.Customer.RFC),
                        NombreRemitenteDestinatario = dataTranslate.Customer.Name,
                        //DistanciaRecorrida = 500.00m,
                        DistanciaRecorrida=dataTranslate.CFDI_InvoiceTransferInformation.DistanciaRecorrida ?? 0,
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

                    data.CartaPorte.Ubicaciones = Lst_OrigenDestino.ToArray();
                    data.CartaPorte.TotalDistRec = data.CartaPorte.Ubicaciones.Where(a => a.DistanciaRecorridaSpecified == true).Sum(a => a.DistanciaRecorrida);
                    data.CartaPorte.TotalDistRecSpecified = true;
                    #endregion

                    #region Mercancias
                    List<CartaPorteMercanciasMercancia> Lst_mercancias = new List<CartaPorteMercanciasMercancia>();

                    foreach (var item in origin.CFDI_InvoiceItem)
                    {
                        CartaPorteMercanciasMercancia cartaPorteMercancias = new CartaPorteMercanciasMercancia()
                        {
                            BienesTransp = item.Article.SAT_ProdServ_Key,
                            Descripcion = string.Format("{0}", item.Article.SAT_ProdServ_KeyDescription),
                            Cantidad = item.Amount,
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            PesoEnKg = 10,
                            MaterialPeligroso = CartaPorteMercanciasMercanciaMaterialPeligroso.No,
                            //Embalaje = "",   
                        };



                        List<CartaPorteMercanciasMercanciaCantidadTransporta> _CartaPorteMercanciasMercanciaCantidadTransporta
                               = new List<CartaPorteMercanciasMercanciaCantidadTransporta>
                               {
                               new CartaPorteMercanciasMercanciaCantidadTransporta()
                               {

                                   Cantidad = item.Amount,
                                   IDOrigen = "OR000001",
                                   IDDestino = "DE000001"
                               }
                               };

                        cartaPorteMercancias.CantidadTransporta = _CartaPorteMercanciasMercanciaCantidadTransporta.ToArray();

                        Lst_mercancias.Add(cartaPorteMercancias);
                    }
                    data.CartaPorte.Mercancias = new CartaPorteMercancias
                    {
                        PesoBrutoTotal = 10,
                        UnidadPeso = "KGM",
                        NumTotalMercancias = Lst_mercancias.Count(),
                        Mercancia = Lst_mercancias.ToArray()
                    };


                    #endregion

                    var CartaPorteData = dataTranslate.CFDI_InvoiceTransferInformation;

                    #region AutoTransporte


                    CartaPorteMercanciasAutotransporte AutoTransporte = new CartaPorteMercanciasAutotransporte
                    {
                        PermSCT = CartaPorteData.AutoTransporte.SAT_CPorte_TipoPermiso.Code,//"TPAF01",
                        NumPermisoSCT = CartaPorteData.AutoTransporte.NumPermiso//"0X2XTXZ0X5X0X3X2X1X0"
                        ,
                    };

                    ///-------------------------------------------------------------
                    ///##############Datos del vehiculo############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.IdentificacionVehicular != null)
                    {
                        CartaPorteMercanciasAutotransporteIdentificacionVehicular identificacionvehicular = new CartaPorteMercanciasAutotransporteIdentificacionVehicular
                        {
                            ConfigVehicular = CartaPorteData.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular.Code,
                            PlacaVM = CartaPorteData.IdentificacionVehicular.Placa,// "501&&",///En este campo se deberá registrar la 
                                                                                   //placa del vehículo en el que se realiza el traslado de bienes y / o
                                                                                   //mercancías, se deben registrar solo los caracteres alfanuméricos, sin guiones y espacios
                                                                                   //data.CartaPorte.Mercancias.Autotransporte
                            AnioModeloVM = CartaPorteData.IdentificacionVehicular.AnioModelo,

                        };

                        AutoTransporte.IdentificacionVehicular = identificacionvehicular;
                    }

                    ///-------------------------------------------------------------
                    ///##############Datos del seguro############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.Seguros != null)
                    {

                        CartaPorteMercanciasAutotransporteSeguros seguro = new CartaPorteMercanciasAutotransporteSeguros
                        {
                            AseguraCarga = CartaPorteData.Seguros.AseguraCarga,// "SW Seguros",
                            AseguraRespCivil = CartaPorteData.Seguros.AseguraRespCivil,// "SW Seguros",
                            PolizaRespCivil = CartaPorteData.Seguros.PolizaRespCivil,// "123456789",
                                                                                     //AseguraMedAmbiente = CartaPorteData.Seguros,
                                                                                     //PolizaMedAmbiente = "",
                            PolizaCarga = CartaPorteData.Seguros.PolizaCarga,
                            PrimaSeguroSpecified = (CartaPorteData.Seguros.PrimaSeguro != null && CartaPorteData.Seguros.PrimaSeguro > 0),



                        };
                        seguro.PrimaSeguro = (seguro.PrimaSeguroSpecified ? CartaPorteData.Seguros.PrimaSeguro.Value : 0);

                        AutoTransporte.Seguros = seguro;
                    }

                    ////////if (CartaPorteData.Remolques != null)
                    ////////{
                    ////////    List<CartaPorteMercanciasAutotransporteRemolque> remolques = new List<CartaPorteMercanciasAutotransporteRemolque>();

                    ////////    CartaPorteMercanciasAutotransporteRemolque remolque = new CartaPorteMercanciasAutotransporteRemolque()
                    ////////    {
                    ////////        Placa = CartaPorteData.Remolques.Placa,
                    ////////        SubTipoRem = CartaPorteData.Remolques.SAT_CPorte_SubTipoRemolque.Code,
                    ////////    };

                    ////////    remolques.Add(remolque);



                    ////////    AutoTransporte.Remolques = remolques.ToArray();
                    ////////}





                    data.CartaPorte.Mercancias.Autotransporte = AutoTransporte;
                    #endregion

                    #region Figura Transporte


                    List<CartaPorteTiposFigura> Lst_CartaPorteTiposFiguraPartesTransporte = new List<CartaPorteTiposFigura>
                {
                    new CartaPorteTiposFigura()
                    {
                        TipoFigura = CartaPorteData.TiposFigura.SAT_CPorte_TiposFigura.Code,//"01",
                        RFCFigura = CartaPorteData.TiposFigura.RFCFigura,//"CUMP391215F4A",
                        NumLicencia = CartaPorteData.TiposFigura.NumeroLiciencia,//"000004",
                        NombreFigura=CartaPorteData.TiposFigura.NombreFigura,//"juanito Perez", 
                        
                        Domicilio=new CartaPorteTiposFiguraDomicilio()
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

                    data.CartaPorte.FiguraTransporte = Lst_CartaPorteTiposFiguraPartesTransporte.ToArray();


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
                if (dataTranslate.Company.ConfigPACS.Any(a => a.PACId == dataTranslate.Company.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = dataTranslate.Company.ConfigPACS.Where(a => a.PACId == dataTranslate.Company.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = dataTranslate.Company.UserNamePac;
                    PassPaq = dataTranslate.Company.UserPasswordPac;
                }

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
                    dataTranslate.Company.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
        }

     
        private class ClsReturnInvoice
        {
            public bool Error { get; set; }
            public int InvoiceId { get; set; }
        }

        private void ReleaseLotsFromPicking(int PickingId, bool Reservado, string ObservationsCancel, bool ChangeFolio=false)
        {
            var Data = _PickingListRepository.FindBy(a => a.Id == PickingId ).FirstOrDefault();


            using (TransactionScope scope = new TransactionScope())
            {
                List<Warehouse_Historical> ListWarehouse_Historical = new List<Warehouse_Historical>();
                if (Data.PickingListItem != null)
                {
                    foreach (var item in Data.PickingListItem)
                    {
                        #region Activar Ventas
                        if (item.SaleItem.Article.Gift == false)
                            item.SaleItem.QuantityPickingList -= item.Quantity;
                        item.SaleItem.Sale.SA_StatusId_FK = 4;
                        _SaleItemRepository.Edit(item.SaleItem);
                        #endregion

                        var Id = item.PickingListItemLot.Select(s => s.WHS_WarehouseLotItemId_FK);

                        if (item.PickingListItemLot != null)
                        {
                            foreach (var LotFisico in _Warehouse_LotItemRepository.GetAll().Where(a => Id.Contains(a.Id)))
                            {
                                var itemLot = item.PickingListItemLot.Where(w => w.WHS_WarehouseLotItemId_FK == LotFisico.Id).FirstOrDefault();

                                #region Inventario Fisico  
                                LotFisico.CurrentQuantity += itemLot.Quantity;
                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                LotFisico.Finished = false;

                                #region Historico

                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                Warehouse_Historical historical = new Warehouse_Historical();
                                historical.AddWarehouseHistorical(LotFisico, 1, Data.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, Data.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity, AverageCost, AverageCost,(ChangeFolio?"Draft":""));
                                ListWarehouse_Historical.Add(historical);

                                #endregion

                                #endregion

                                #region Inventario Reservados
                                if (Reservado)
                                {
                                    var LotReservado = _Warehouse_ReservedRepository.FindBy(
                                                                                            a => a.WHS_WarehouseLotItemId_FK == itemLot.WHS_WarehouseLotItemId_FK)
                                                                                    .FirstOrDefault();
                                    if (LotReservado != null)
                                    {
                                        LotReservado.UpdateWarehouseReserved(itemLot.WHS_WarehouseLotItemId_FK, itemLot.Quantity, LotReservado.Quantity, 10, Data.Id, CurrentUserId, false, false, Data.Folio);
                                        _Warehouse_ReservedRepository.Edit(LotReservado);
                                    }

                                }
                                #endregion
                            }
                        }
                    }
                }

                Data.SA_StatusId_FK = 130;
                Data.ObservationsCancel = ObservationsCancel;
                Data.Modified_Date = DateTime.Now;
                Data.Modified_User = CurrentUserId;

                if (ChangeFolio)
                {
                    int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);

                    Data.Folio = Folio * -1;
                }

                _Warehouse_HistoricalRepository.AddRange(ListWarehouse_Historical);
                _PickingListRepository.Edit(Data);
                
                _unitOfWork.Commit();


                scope.Complete();
            }
        }
        private void NewStatusSale(int SaleId)
        {
            var SaleData = _SaleRepository.FindBy(a => a.Id == SaleId && a.Cat_CompanyId_FK == CurrentCompanyId)
                                          .FirstOrDefault();

            if (SaleData == null)
                return;

            bool AllCancelled = false;
            if (SaleData.PickingList.All(a => a.Invoiced==true))
            {
                AllCancelled =SaleData.PickingList.All(a =>
                                                        a.PickingListItem.All(b => b.CFDI_InvoiceItem.All(c =>
                                                        c.Invoice.InvoiceStatusId_FK == 9))
                                                        );
            }
            else
            {
                var PickingInvoiced = SaleData.PickingList.Where(a => a.Invoiced == true);
                var PickingListWithOutInvoice = SaleData.PickingList.Where(a => a.Invoiced != true);

                var _PickingInvoicedAllCancelled = PickingInvoiced.All(a => a.PickingListItem
                                                                  .All(b => b.CFDI_InvoiceItem
                                                                  .All(c => c.Invoice.InvoiceStatusId_FK == 9)));
                
                var _PickingListWithOutInvoiceAllCancelled = PickingListWithOutInvoice.All(a => a.SA_StatusId_FK == 130);

                if (_PickingInvoicedAllCancelled && _PickingListWithOutInvoiceAllCancelled)
                {
                    AllCancelled = true;
                }
                
            }

            SaleData.SA_StatusId_FK= AllCancelled ? 2 : 4;
            _SaleRepository.Edit(SaleData);
            _unitOfWork.Commit();

        }
        #endregion

        #region PickingAuto
         
        public ICollection<PickingListItemLotVM> GetLotSForArticleAuto( int ArticleId, bool Caducidad = true)
        {
            ICollection<PickingListItemLotVM> Lot = new List<PickingListItemLotVM>(); 
            try
            {
                decimal time = _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ExpirationTime == null ? 0 : 
                    _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.ExpirationTime.Value;

                List<Warehouse_Lot> data = _Warehouse_LotRepository
                    .FindBy(a =>
                        a.WarehouseItem.Cat_ArticleId_FK == ArticleId 
                        && a.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == 1
                        && a.Warehouse_LotItem.Any(b => b.CurrentQuantity > 0 && b.Consolidated != true && !b.Finished)
                        && a.IntegratedCost == true
                    )
                    .OrderBy(a => a.Lot).ToList();


                if (data == null)
                    return Lot;

                foreach (var item in data)
                    foreach (var item2 in item.Warehouse_LotItem.Where(a => a.Consolidated != false))
                    {
                        var lot = new PickingListItemLotVM(item2, item.Lot);
                        if ((User.IsInRole("PICK_Caducidad") || time==0 )&& Caducidad == true)
                        {
                            if(lot.Date_Expiration >= DateTime.Now) 
                            Lot.Add(lot);
                        }
                        else
                        { 
                            if (lot.Date_Expiration >= DateTime.Now.AddMonths((int)time))
                                Lot.Add(lot); 
                        }
                    }



                return  Lot.OrderBy(o => o.Date_Expiration).ToList() ;

            }
            catch
            {
                return Lot;
            }
        }
         
        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_ComboBoxExtensions.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_ComboBoxExtensions.GetCity(state, true));
        }


        [HttpPost]
        public ActionResult SaveShipto(PackingBoxShipToVM model, bool Full)
        {
            try
            {
                var Data = _PackingBoxRepository.GetSingle(s => s.Id == model.PackingBoxId);

                if (!Full)
                {
                    if (Data.PackingBox_ShipTo.Count == 0)
                    {
                        PackingBox_ShipTo ST = new PackingBox_ShipTo();
                        ST.Name = model.Name;
                        ST.Txt_City = model.Txt_City;
                        ST.Txt_Country = model.Txt_Country;
                        ST.Txt_State = model.Txt_State;
                        ST.Street = model.Street;
                        ST.OutdoorNumber = model.OutdoorNumber;
                        ST.InteriorNumber = model.InteriorNumber;
                        ST.ReferenceStreet = model.ReferenceStreet;
                        ST.Colony = model.Colony;
                        ST.PostalCode = model.PostalCode;
                        ST.PhoneNumber = model.Phones;

                        ST.Created_Date = DateTime.Now;
                        ST.Created_User = CurrentUserId;
                        Data.PackingBox_ShipTo.Add(ST);
                    }
                    else
                    {
                        PackingBox_ShipTo ST = Data.PackingBox_ShipTo.FirstOrDefault();
                        ST.Name = model.Name;
                        ST.Txt_City = model.Txt_City;
                        ST.Txt_Country = model.Txt_Country;
                        ST.Txt_State = model.Txt_State;
                        ST.Street = model.Street;
                        ST.OutdoorNumber = model.OutdoorNumber;
                        ST.InteriorNumber = model.InteriorNumber;
                        ST.ReferenceStreet = model.ReferenceStreet;
                        ST.Colony = model.Colony;
                        ST.PostalCode = model.PostalCode;
                        ST.PhoneNumber = model.Phones;

                        ST.Created_Date = DateTime.Now;
                        ST.Created_User = CurrentUserId;
                    }
                    _PackingBoxRepository.Edit(Data); 
                }
                else
                {
                    foreach (var P in Data.PickingList.PackingBox)
                    {

                        if (P.PackingBox_ShipTo.Count == 0)
                        {
                            PackingBox_ShipTo ST = new PackingBox_ShipTo();
                            ST.Name = model.Name;
                            ST.Txt_City = model.Txt_City;
                            ST.Txt_Country = model.Txt_Country;
                            ST.Txt_State = model.Txt_State;
                            ST.Street = model.Street;
                            ST.OutdoorNumber = model.OutdoorNumber;
                            ST.InteriorNumber = model.InteriorNumber;
                            ST.ReferenceStreet = model.ReferenceStreet;
                            ST.Colony = model.Colony;
                            ST.PostalCode = model.PostalCode;
                            ST.PhoneNumber = model.Phones;

                            ST.Created_Date = DateTime.Now;
                            ST.Created_User = CurrentUserId;
                            P.PackingBox_ShipTo.Add(ST);
                        }
                        else
                        {
                            PackingBox_ShipTo ST = P.PackingBox_ShipTo.FirstOrDefault();
                            ST.Name = model.Name;
                            ST.Txt_City = model.Txt_City;
                            ST.Txt_Country = model.Txt_Country;
                            ST.Txt_State = model.Txt_State;
                            ST.Street = model.Street;
                            ST.OutdoorNumber = model.OutdoorNumber;
                            ST.InteriorNumber = model.InteriorNumber;
                            ST.ReferenceStreet = model.ReferenceStreet;
                            ST.Colony = model.Colony;
                            ST.PostalCode = model.PostalCode;
                            ST.PhoneNumber = model.Phones;

                            ST.Created_Date = DateTime.Now;
                            ST.Created_User = CurrentUserId;
                        }
                        _PackingBoxRepository.Edit(P);
                    }
                }
                _unitOfWork.Commit();

            }
            catch (Exception e)
            {
                return Json(0);
            }
               
            return Json(1);
        }


        private IEnumerable<SelectListItem> GetBoxStatus()
        {

            var DataSale = _PackingBoxStatusRepository.GetAll();

            if (DataSale != null)
            {
                foreach (var item in DataSale)
                    yield return new SelectListItem { Text = string.Format("{0}", item.Name), Value = item.Id.ToString() };
            }

        }
        #endregion


        //Layout Recepcion
        public ActionResult DownloadSeriesLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout PickingSeries.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout PickingSeries.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }


        private IEnumerable<SelectListItem> CbmPallets(List<int> pallets)
        {
            foreach (var pallet in pallets.OrderBy(x => x))
            {
                yield return new SelectListItem
                {
                    Text = "Pallet " + pallet,
                    Value = pallet.ToString()
                };
            }
        }
    }
}