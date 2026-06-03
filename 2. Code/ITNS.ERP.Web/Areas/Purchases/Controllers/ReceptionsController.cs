using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Receptions;
using ITNS.ERP.Model.System.enums.Warehouse;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Production;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using ITNSPDF;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class ReceptionsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;
        private readonly IEntityBaseRepository<ReceptionItemItems> _ReceptionItemItemsRepository;
        private readonly IEntityBaseRepository<ReceptionItemManifiesto> _ReceptionItemManifiestoRepository;
        private readonly IEntityBaseRepository<ReceptionItem_DataLabel> _ReceptionItem_DataLabelRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotPallet> _Warehouse_LotPalletRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Ubication> _Warehouse_UbicationRepository;
        private readonly IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository;
        private readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasurementConversionRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<ReceptionFile> _ReceptionFileRepository;
        private readonly IEntityBaseRepository<SP_RE_ValidationSerieExist> _SP_RE_ValidationSerieExistRepository;
        protected readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public ReceptionsController(
            IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository
            , IEntityBaseRepository<ReceptionItemItems> ReceptionItemItemsRepository
            , IEntityBaseRepository<ReceptionItemManifiesto> ReceptionItemManifiestoRepository
            , IEntityBaseRepository<ReceptionItem_DataLabel> ReceptionItem_DataLabelRepository
            , IEntityBaseRepository<SP_RE_ValidationSerieExist> SP_RE_ValidationSerieExistRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            ,IEntityBaseRepository<PurchaseOrderItem> PurchaseOrderItemRepository
            ,IEntityBaseRepository<Article> ArticleRepository
            ,IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotPallet> Warehouse_LotPalletRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            ,IEntityBaseRepository<DocumentWarehouse> DocumentWarehouseRepository
            , IEntityBaseRepository<Warehouse_Ubication> Warehouse_UbicationRepository
            , IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            ,IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasurementConversionRepository
            ,IEntityBaseRepository<UserGroup> UserGroupRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<ReceptionFile> ReceptionFileRepository
            , PolicyService IPolicyService
            ,IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _SP_RE_ValidationSerieExistRepository = SP_RE_ValidationSerieExistRepository;
            _ReceptionRepository = ReceptionRepository;
            _ReceptionItemRepository = ReceptionItemRepository;
            _ReceptionItemManifiestoRepository = ReceptionItemManifiestoRepository;
            _ReceptionItemItemsRepository = ReceptionItemItemsRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PurchaseOrderItemRepository = PurchaseOrderItemRepository;
            _ArticleRepository = ArticleRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_UbicationRepository = Warehouse_UbicationRepository;
            _DocumentWarehouseRepository = DocumentWarehouseRepository;
            _PlanningHeadRepository = PlanningHeadRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _IComboBox = IComboBox;
            _Warehouse_LotPalletRepository = Warehouse_LotPalletRepository;
            _UnitOfMeasurementConversionRepository = UnitOfMeasurementConversionRepository;
            _UserGroupRepository = UserGroupRepository;
            _ParameterRepository = ParameterRepository;
            _ReceptionFileRepository = ReceptionFileRepository;
            _ReceptionItem_DataLabelRepository = ReceptionItem_DataLabelRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";

            ICollection<ReceptionVM> Result = new List<ReceptionVM>();

            DateTime DateStart = DateTime.Now.AddMonths(-2);
            DateTime DateEnd = DateTime.Now;
            try
            {
                //var PurchaseOrders = _PurchaseOrderRepository
                //    .FindBy(a =>
                //        a.Cat_CompanyId_FK == CurrentCompanyId
                //        && a.Received != true
                //        && a.Sys_PurchaseStatusId_FK == 24
                //        && a.ArticleService
                //    );

                //var ReceptionWithInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration ).CompanySystemAlteration.ReceptionWithInvoice;
                //foreach (var item in PurchaseOrders)
                //    Result.Add(new ReceptionVM(item, ReceptionWithInvoice));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Receptions;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

                //Result.GroupBy(a => a.Provider);
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.PrefixPurchaseOrder = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPurchaseOrder;
            ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.Title = Resource.Reception + " " + Resource.Material;
            ViewBag.Action = "Index";

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? ProviderId, int Received, int? FolioOC)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {

                List<PurchaseOrder> PurchaseOrders = null;

                if (FolioOC != null)
                {
                    PurchaseOrders = _PurchaseOrderRepository.FindBy(a => a.Folio == FolioOC && a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Received != true &&
                                                                   a.Sys_PurchaseStatusId_FK == 24 ).AsNoTracking().ToList();
                }
                else
                {

                    PurchaseOrders = _PurchaseOrderRepository.FindBy(a =>
                                                                   a.RequiredDate >= DateStart &&
                                                                   a.RequiredDate < DbFunctions.AddDays(DateEnd, 1) &&
                                                                   a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Received != true &&
                                                                   a.Sys_PurchaseStatusId_FK == 24 &&
                                                                   a.ArticleService &&
                                                                   (ProviderId == null || a.Cat_ProviderId_FK == ProviderId) &&
                                                                   (users == null || a.Quotation.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                                                               ).AsNoTracking()
                                                               .ToList();
                }


                var ReceptionWithInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration.ReceptionWithInvoice;

                foreach (var item in PurchaseOrders)
                    Result.Add(new ReceptionVM(item, ReceptionWithInvoice));

                Result.GroupBy(a => a.Provider);

                if (Received == 1)
                    Result = Result.Where(w => w.Invoice == true && w.InvoiceC == true && w.Received == null).ToList();

            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.Title = Resource.Reception + " " + Resource.Material;
            ViewBag.Action = "Index";
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;


            return View(Result);
        }

        public ActionResult IndexService() 
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";

            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                var PurchaseOrders = _PurchaseOrderRepository
                    .FindBy(a =>
                        a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.Received != true
                        && a.Sys_PurchaseStatusId_FK == 24
                        && !a.ArticleService
                    );

                var ReceptionWithInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration.ReceptionWithInvoice;
                foreach (var item in PurchaseOrders)
                    Result.Add(new ReceptionVM(item, ReceptionWithInvoice));

                Result.GroupBy(a => a.Provider);
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.Title = Resource.Reception + " " + Resource.Service;
            ViewBag.Action = "IndexService";
            ViewBag.Detail = true;
            return View("Index",Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexService(DateTime DateStart, DateTime DateEnd, int? ProviderId, bool Detail=false)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";

            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                var PurchaseOrders = _PurchaseOrderRepository
                    .FindBy(a =>
                        a.RequiredDate >= DateStart
                        &&
                        a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                        &&
                        a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.Received != true
                        && a.Sys_PurchaseStatusId_FK == 24
                        && !a.ArticleService    
                        && (ProviderId == null || a.Cat_ProviderId_FK == ProviderId)
                    );

                var ReceptionWithInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration.ReceptionWithInvoice;
                foreach (var item in PurchaseOrders)
                    Result.Add(new ReceptionVM(item, ReceptionWithInvoice));

                
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.Title = Resource.Reception + " " + Resource.Service;
            ViewBag.Action = "IndexService";
            ViewBag.Detail = Detail;
            return View("Index",Result);
        }

        public ActionResult Create(int PurchaseOrderId)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Produccion_Admin = false;
            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;

            ReceptionVM vm = new ReceptionVM();
            IEnumerable<SelectListItem> Pedimentos = null;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == PurchaseOrderId && 
                                                              a.Cat_CompanyId_FK==CurrentCompanyId&&
                                                              a.Sys_PurchaseStatusId_FK==24 &&
                                                              a.Received!=true)
                                                 .AsNoTracking()
                                                 .FirstOrDefault();

                if (PO == null)
                    return RedirectToAction("Index");


                if (PO.Reception.Any(a => a.Draft && a.Cancel==false))
                {
                    var ReceptionDraft = PO.Reception.FirstOrDefault(a => a.Draft && a.Cancel == false);
                    if (ReceptionDraft != null)
                        return RedirectToAction("EditDraft", "Receptions", new { Id = ReceptionDraft.Id });
                }
                


                vm = new ReceptionVM(PO,
                                     CompanySystemAlteration.ReceptionWithInvoice,
                                     CompanySystemAlteration.LotQuantity);

                

                if (!vm.Invoice)
                    return RedirectToAction("Index");

                if (PO.Cat_Prodvider_CBId_FK != null)
                    Pedimentos = GetPedimentos(PO.Cat_Prodvider_CBId_FK.Value);
                else
                    Pedimentos = GetPedimentos(-1);

            }
            catch { }
            

            ViewBag.InEnglish = InEnglish;
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.Reception + " " + Resource.PurchaseOrder + ": " + vm.PurchaseOrderFolio + " (" + (vm.ArticleService ? Resource.Article : Resource.Service) + ")";

            ViewBag.Pedimentos = Pedimentos;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.HandlesScanning = CompanySystemAlteration.HandlesScanningAtReception;
            ViewBag.RequiredBoxes = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            return View("Reception", vm);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ReceptionVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";
            IEnumerable<SelectListItem> Pedimentos = null;
            bool Completed = false;
            int ReceptionId = 0;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.Produccion_Admin = false;
            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.PurchaseOrderId).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Received == true || PO.Sys_PurchaseStatusId_FK != 24)
                    return RedirectToAction("Index");

              

                PPInvoice Pediment=null;

                if (PO.Cat_Prodvider_CBId_FK != null)
                    Pedimentos = GetPedimentos(PO.Cat_Prodvider_CBId_FK.Value);
                else
                    Pedimentos = GetPedimentos(-1);


                if (PO.Reception.Any(a => a.Draft))
                {
                    if (vm.ReceptionId != null)
                    {
                       bool ExistDraft= PO.Reception.Any(a => a.Draft&& a.Cancel==false && a.Id != vm.ReceptionId);

                        if (ExistDraft)
                            ModelState.AddModelError("", Resource.ADraftAlreadyExists);
                        
                    }
                }




                if (vm.PedimentoId != null)
                {
                    Pediment = new PPInvoice();
                    Pediment = _PPInvoiceRepository.GetSingle(a => a.Id == vm.PedimentoId && a.UsedPediment != true);

                    if (Pediment == null)
                        ModelState.AddModelError("PedimentoId", string.Format("{0} {1}", Resource.Pediment, Resource.Used));
                }

                #region valid

                decimal ReceptionTotal = 0;
                for (int i=0; i<vm.Item.Count; i++)
                {
                    if (vm.Item[i].ToReceive != null)
                    {
                        var PO_Item = PO.PurchaseOrderItem.Where(a => a.Id == vm.Item[i].PurchaseOrderItemId).FirstOrDefault();
                        if (PO_Item == null)
                            continue;

                        vm.Item[i].UnitCost = PO_Item.UnitCost;

                        decimal PercetageExcedente= ((decimal)CompanySystemAlteration.ReceptionWithSurplusesPercentage / 100);
                        decimal ExcedentePermitido = PO_Item.CurrentQuantity * PercetageExcedente;
                        if (vm.Item[i].ItemBarcodeData==null || vm.Item[i].ItemBarcodeData.Count == 0)
                        {
                            if (CompanySystemAlteration.RequiredBoxesAtRecepcion)//Por ahora solo aplica para LFI
                            {
                                int QuantityCases = vm.Item[i].QuantityCases ?? 0;

                                //existe una conversion
                                if (PO_Item.CurrentQuantity < QuantityCases)
                                {
                                    vm.Item[i].SurplusQuantity = QuantityCases - PO_Item.CurrentQuantity;

                                    if ((PO_Item.CurrentQuantity + ExcedentePermitido) < QuantityCases)
                                        ModelState.AddModelError("Item[" + i + "].ToReceive", Resource.ExceedsTheAmountRequested);
                                }
                            }
                            else
                            {
                                vm.Item[i].SurplusQuantity = vm.Item[i].ToReceive - PO_Item.CurrentQuantity;

                                if (vm.Item[i].ToReceive > (PO_Item.CurrentQuantity + ExcedentePermitido))
                                    ModelState.AddModelError("Item[" + i + "].ToReceive", Resource.ExceedsTheAmountRequested);

                            }
                           

                        }
                        else
                        {
                            if(PO_Item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK== PO_Item.Article.Cat_UnitOfMeasureId_FK)
                            {
                                //NO Hay conversion de por medio
                                if(PO_Item.CurrentQuantity < vm.Item[i].ToReceive)
                                {
                                    vm.Item[i].SurplusQuantity = vm.Item[i].ToReceive - PO_Item.CurrentQuantity;
                                    if ((PO_Item.CurrentQuantity + ExcedentePermitido) < vm.Item[i].ToReceive)
                                        ModelState.AddModelError("Item[" + i + "].ToReceive", Resource.ExceedsTheAmountRequested);

                                }
                                

                            }
                            else
                            {
                                int QuantityCases = vm.Item[i].QuantityCases??0;

                                //existe una conversion
                                if (PO_Item.CurrentQuantity  < QuantityCases)
                                {
                                    vm.Item[i].SurplusQuantity = QuantityCases - PO_Item.CurrentQuantity;

                                    if ((PO_Item.CurrentQuantity + ExcedentePermitido) < QuantityCases)
                                        ModelState.AddModelError("Item[" + i + "].ToReceive", Resource.ExceedsTheAmountRequested);
                                }
                                    



                            }
                        }

                        if (CompanySystemAlteration.RequiredBoxesAtRecepcion)
                        {
                            if(vm.Item[i].ToReceive>0)
                            {
                                if (vm.Item[i].QuantityCases == null)
                                    ModelState.AddModelError($"Item[{i}].QuantityCases", Resource.Required);
                                if (vm.Item[i].QuantityCases <= 0)
                                    ModelState.AddModelError($"Item[{i}].QuantityCases", Resource.GreaterThan+" 0");
                            }
                            if(vm.Item[i].ToReceive > 0 && vm.Item[i].QuantityCases>0)  
                                vm.Item[i].BoxAverageWeight = vm.Item[i].ToReceive / vm.Item[i].QuantityCases;
                            
                        }

                        ///else
                    if (vm.Item[i].Serialized)
                        {
                            if (vm.Item[i].NoSerie!=null || vm.Item[i].NoSerie != "")
                            {
                                string Serie = vm.Item[i].NoSerie;
                                int ArticleId = vm.Item[i].ArticleId;
                                bool existSerie = _ReceptionItemRepository.FindBy(a => 
                                                                                        a.NoSerialized ==Serie  && 
                                                                                        a.PurchaseOrderItem.Cat_ArticleId_FK ==ArticleId  && 
                                                                                        a.PurchaseOrderItem.PurchaseOrder.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                        a.Reception.Cancel==true
                                                                                    ).Any();
                                
                                if (existSerie)   
                                        ModelState.AddModelError("Item[" + i + "].NoSerie", Resource.TheSeriesAlreadyExists);

                                if(vm.Item.Where(a=>a.NoSerie== vm.Item[i].NoSerie).Count() > 1)
                                    ModelState.AddModelError("Item[" + i + "].NoSerie", Resource.TheSeriesShouldNotBeRepeated);
                                
                            }
                                //
                        }
                    }
                    #region Inspection val 
                    if (vm.Inspection)
                        if (vm.Item[i].File == null)
                            ModelState.AddModelError("Item[" + i + "].File", Resource.Required);

                    #endregion
                }

                if (!PO.OpenPurchaseOrder)
                {
                    if (PO.Company.CompanySystemAlteration.Waymatch)
                    {
                        decimal amountP = (PO.Total- PO.TotalIVA)* ((decimal)PO.Company.CompanySystemAlteration.Waymatch_Percentage / 100);
                        decimal amountS = (PO.Total - PO.TotalIVA) - amountP;
                        decimal amountE = (PO.Total - PO.TotalIVA) + amountP;
                        ReceptionTotal = 0;
                        for (int i = 0; i < vm.Item.Count; i++)
                        {
                            if (vm.Item[i].ToReceive != null)
                            {
                                var SA_Item = PO.PurchaseOrderItem.Where(a => a.Id == vm.Item[i].PurchaseOrderItemId).FirstOrDefault();
                                if (SA_Item == null)
                                    continue;
                                ReceptionTotal += vm.Item[i].ToReceive.Value * SA_Item.UnitCost;
                            }
                        }

                        if (ReceptionTotal < amountS || ReceptionTotal > amountE)
                            ModelState.AddModelError("", Resource.ExceedsTheAmountRequested);
                    }
                }

                #endregion

                


                if (ModelState.IsValid)
                {
                    foreach (var item in vm.Item.Where(a => a.ToReceive != null ))
                    {
                        var PO_item = PO.PurchaseOrderItem.Where(a => a.Id == item.PurchaseOrderItemId).FirstOrDefault();
                        decimal Um_Equivalente = _UnitOfMeasurementConversionRepository.GetEquivalentUMConversions(PO_item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, PO_item.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK, item.ArticleId);
                        item.ReceivedInCurrentUnitOfMeasure = decimal.Round(item.ToReceive.Value, 6);

                        if (item.ItemBarcodeData!=null && item.ItemBarcodeData.Count > 0 || CompanySystemAlteration.RequiredBoxesAtRecepcion)
                        {
                            if (Um_Equivalente != 1)
                            {
                                //item.ToReceive = item.ReceivedInCurrentUnitOfMeasure;
                                item.ReceivedInCurrentUnitOfMeasure = item.QuantityCases;//.ItemBarcodeData.Count();

                                var ItemXCaja = item.ToReceive.Value / item.QuantityCases;

                                item.UnitCost /= ItemXCaja.Value;
                            }
                            
                        }
                        else
                        {
                          
                            if (PO_item != null && PO_item.UnitOfMeasureConversion != null)
                            {
                                decimal? Recibe = item.ReceivedInCurrentUnitOfMeasure.Value * Um_Equivalente;

                                if (PO_item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == PO_item.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)
                                    item.ToReceive = Recibe == null ? 0 : Recibe.Value;
                                else
                                {
                                    if (Recibe > 1)
                                        item.ToReceive = Recibe == null ? 0 : decimal.Round(Recibe.Value, 0);
                                    else
                                        item.ToReceive = Recibe == null ? 0 : Recibe.Value;
                                }
                                item.UnitCost /= Um_Equivalente;
                            }
                            else
                            {
                                item.ToReceive = decimal.Round(item.ToReceive.Value, 6);
                                item.UnitOfMeasureConversionId = _UnitOfMeasurementConversionRepository.GetUMConversions_Id(PO_item.Article.Cat_UnitOfMeasureId_FK, PO_item.Article.Cat_UnitOfMeasureId_FK);
                            }
                        }
                    
                    }
                   
                    

                    using (TransactionScope scope = new TransactionScope())
                    {
                        Reception NewReception = new Reception();

                        if (vm.ReceptionId != null)
                        {
                            var receptionData = _ReceptionRepository.FindBy(a => a.Id == vm.ReceptionId && a.Draft)
                                                                    .FirstOrDefault(); ;

                            if (receptionData != null)
                            {


                                var ItemsToRemove = receptionData.ReceptionItem.ToList();

                               //var AssetsToRemove= ItemsToRemove.SelectMany(a => a.Assets);
                                var ReceptionItemItemsToRemove = ItemsToRemove.SelectMany(a => a.ReceptionItemItems);
                                var ReceptionFileToRemove = ItemsToRemove.SelectMany(a => a.ReceptionFile);
                                var ReceptionItemManifiestoToRemove = ItemsToRemove.SelectMany(a => a.ReceptionItemManifiesto);
                                var ReceptionItem_DataLabelToRemove = ItemsToRemove.SelectMany(a => a.ReceptionItem_DataLabel);

                                _ReceptionItemItemsRepository.RemoveRange(ReceptionItemItemsToRemove);
                                _ReceptionFileRepository.RemoveRange(ReceptionFileToRemove);
                                _ReceptionItemManifiestoRepository.RemoveRange(ReceptionItemManifiestoToRemove);
                                _ReceptionItem_DataLabelRepository.RemoveRange(ReceptionItem_DataLabelToRemove);
                                _ReceptionItemRepository.RemoveRange(ItemsToRemove);
                                NewReception = receptionData;

                                receptionData.Draft = vm.SaveAsDraft;
                                receptionData.Modified_Date = DateTime.Now;
                                receptionData.Modified_User = CurrentUserId;
                                _ReceptionRepository.Edit(receptionData);

                                _unitOfWork.Commit();
                            }

                        }
                        int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                        int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);


                        #region Reception

                        if(NewReception==null || NewReception.Id ==0)
                        {
                            int ReceptionFolio = _ReceptionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);


                            NewReception.AddReception(vm, CurrentCompanyId, ReceptionFolio, (PO.IntegratedCost == null ? false : PO.IntegratedCost.Value), CurrentUserId);
                            _ReceptionRepository.Add(NewReception);
                            _unitOfWork.Commit();

                            if (Pediment != null && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SingleUseImportRequest)
                            {
                                Pediment.UsedPediment = true;
                                Pediment.Modified_User = CurrentUserId;
                                Pediment.DateFinish = DateTime.Now;
                                _PPInvoiceRepository.Edit(Pediment);
                                _unitOfWork.Commit();
                            }

                        }

                        ReceptionId = NewReception.Id;

                        #region Draft

                        if (vm.SaveAsDraft)
                        {
                            List<ReceptionItem> lst_RItems = new List<ReceptionItem>();
                            var _ItemsToReceiveGroupbyItem = vm.Item.Where(a => a.ToReceive != null && a.ToReceive > 0).GroupBy(a => a.ArticleId);
                            foreach (var item in _ItemsToReceiveGroupbyItem)
                            {
                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);
                                foreach (var item2 in Items)
                                {
                                    ReceptionItem NewReceptionItem = new ReceptionItem();
                                    NewReceptionItem.AddReceptionItem(item2, NewReception.Id, null, CurrentUserId);

                                    NewReceptionItem.ToReceive = item2.ReceivedInCurrentUnitOfMeasure.Value;
                                    NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                    NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;
                                    
                                    lst_RItems.Add(NewReceptionItem);

                                }
                            }
                            _ReceptionItemRepository.AddRange(lst_RItems);
                            _unitOfWork.Commit();
                            scope.Complete();
                            return RedirectToAction("Index");

                        }
                        #endregion

                        #endregion

                        ICollection<DocumentWarehouseItem> DWItems = new List<DocumentWarehouseItem>();
                        ICollection<DocumentWarehouseItem> DWItems_Service = new List<DocumentWarehouseItem>();
                        bool Service = false;

                        var ItemsToReceiveGroupbyItem = vm.Item.Where(a => a.ToReceive != null && a.ToReceive > 0).GroupBy(a => a.ArticleId);

                        foreach (var item in ItemsToReceiveGroupbyItem)
                        {
                            var Article = _ArticleRepository.GetSingle(a => a.Id == item.Key);
                            decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                .FindBy(a =>
                                    a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                    && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    //&& a.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.CurrentQuantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal Reserved = _Warehouse_ReservedRepository
                                .FindBy(a =>
                                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    //&& a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.Quantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal CurrentCalAverageCost = Article.AverageCost * (AllCurrentQuantity + Reserved);
                            decimal CurrentAverageCost = Article.AverageCost;

                            

                            if (Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))///servicio
                            {
                                decimal ToReceive= item.Where(a => a.ToReceive != null).Sum(a => a.ToReceive.Value);

                                DocumentWarehouseItem NewDWI = new DocumentWarehouseItem()
                                {
                                    Cat_ArticleId_FK = Article.Id
                                    ,
                                    Quantity = ToReceive
                                    ,
                                    Created_User = CurrentUserId
                                    ,
                                    Created_Date = DateTime.Now
                                };

                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                #region WarehouseItem
                                var WarehouseItem = _WarehouseItemRepository
                                    .GetSingle(a =>
                                        a.Cat_ArticleId_FK == Article.Id
                                        && a.WHS_WarehouseId_FK == PO.WHS_WarehouseId_FK
                                    );

                                if (WarehouseItem == null)
                                {
                                    WarehouseItem = new WarehouseItem();
                                    WarehouseItem.AddWarehouseItem(PO.WHS_WarehouseId_FK.Value, Article.Id, ToReceive, CurrentUserId);
                                    _WarehouseItemRepository.Add(WarehouseItem);
                                }
                                else
                                {
                                    decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                                    WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                #region Warehouse_Lot

                                Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                if (!Article.Lot && !Article.Serialized)
                                {
                                    if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                                    {
                                        NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                        if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                        {
                                            var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                            LotItem.Warehouse_Lot.UnitCost = Items.FirstOrDefault().UnitCost;
                                            LotItem.Quantity += ToReceive;
                                            LotItem.CurrentQuantity += ToReceive;
                                            LotItem.Finished = false;
                                        }
                                    }
                                    else
                                    {
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);
                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }
                                }
                                else
                                {
                                    bool IntegratedCost = PO.IntegratedCost.Value;

                                    if (Article.Lot)
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                                    else
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                                    _Warehouse_LotRepository.Add(NewWarehouseLot);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                ICollection<DocumentWarehouseItemLot> NewDWIL = new List<DocumentWarehouseItemLot>();
                                foreach (var LotItems in NewWarehouseLot.Warehouse_LotItem)
                                {
                                    NewDWIL.Add(new DocumentWarehouseItemLot()
                                    {
                                        DcW_DocumentWarehouseItemId_FK = NewDWI.Id
                                        , WHS_WarehouseLotItemId_FK = LotItems.Id
                                        , Quantity = ToReceive//LotItems.CurrentQuantity
                                        , Created_User = CurrentUserId
                                        , Created_Date = DateTime.Now
                                    });

                                    
                                    LotItems.CurrentQuantity = 0;
                                }

                                NewDWI.DocumentWarehouseItemLot = NewDWIL;
                                DWItems.Add(NewDWI);
                                /////////////-------------------------------------------------------------
                                Service = true;
                            }

                            if (Article.Inventory)
                            {
                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                #region WarehouseItem
                                var WarehouseItem = _WarehouseItemRepository
                                    .GetSingle(a =>
                                        a.Cat_ArticleId_FK == Article.Id
                                        && a.WHS_WarehouseId_FK == PO.WHS_WarehouseId_FK
                                    );

                                decimal ToReceive = item.Where(a => a.ToReceive != null).Sum(a => a.ToReceive.Value);

                                if (WarehouseItem == null)
                                {
                                    WarehouseItem = new WarehouseItem();
                                    WarehouseItem.AddWarehouseItem(PO.WHS_WarehouseId_FK.Value, Article.Id, ToReceive, CurrentUserId);
                                    _WarehouseItemRepository.Add(WarehouseItem);
                                }
                                else
                                {
                                    decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                                    WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                #region Warehouse_Lot

                                Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                if (!Article.Lot && !Article.Serialized)
                                {
                                    if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                                    {
                                        NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                        if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                        {
                                            var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                            LotItem.Warehouse_Lot.UnitCost = Items.FirstOrDefault().UnitCost;
                                            LotItem.Quantity += ToReceive;
                                            LotItem.CurrentQuantity += ToReceive;
                                            LotItem.Finished = false;
                                        }
                                    }
                                    else
                                    {
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);


                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }
                                }
                                else
                                {
                                    bool IntegratedCost = PO.IntegratedCost == null ? false : PO.IntegratedCost.Value;

                                    if (Article.Lot)
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                                    else
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                                    _Warehouse_LotRepository.Add(NewWarehouseLot);
                                }

                                #region Pallets
                                if (vm.LotQuantity)
                                {
                                    Warehouse_LotPallet warehouse_LotPallet = new Warehouse_LotPallet()
                                    {
                                        Cat_UnitOfMeasureId_FK = vm.Cat_UnitMeasurementId.Value,
                                        Quantity = vm.Quantity.Value,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId,
                                        Warehouse_LotId_FK = NewWarehouseLot.Id,
                                        Description = vm.PalletDescription
                                    };
                                    NewWarehouseLot.Warehouse_LotPallet = warehouse_LotPallet;
                                }

                                #endregion
                                _unitOfWork.Commit();
                                #endregion

                                #region ReceptionItem and Update PurchaseOrderItem
                                ICollection<int> Used = new List<int>();

                                foreach (var item2 in Items)
                                {
                                    int LotItemId = 0;
                                    if (Article.Expire)
                                    {
                                        LotItemId = NewWarehouseLot
                                                   .Warehouse_LotItem.Where(a =>
                                                                               a.ExpireDate == item2.ExpireDate &&
                                                                               !Used.Contains(a.Id))
                                                                               .FirstOrDefault().Id;
                                    }
                                    else
                                    {
                                        LotItemId = NewWarehouseLot
                                                   .Warehouse_LotItem.Where(a =>
                                                                               !Used.Contains(a.Id))
                                                                               .FirstOrDefault().Id;
                                    }

                                    Used.Add(LotItemId);

                                    ReceptionItem NewReceptionItem = new ReceptionItem();
                                    NewReceptionItem.AddReceptionItem(item2, NewReception.Id, LotItemId, CurrentUserId);

                                    NewReceptionItem.ToReceive = item2.ReceivedInCurrentUnitOfMeasure.Value;
                                    NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                    NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;
                                    string PathFiles = CurrentPathFiles + CurrentCompanyId + @"\Reception\" + NewReception.Folio + @"\";
                                    if (item2.File != null)
                                    {
                                        foreach (var file in item2.File)
                                        {
                                            if (file != null && file.ContentLength > 0)
                                            {
                                                string fileName = Path.GetFileName(file.FileName);
                                                string fullPath = Path.Combine(PathFiles, fileName);

                                                if (!Directory.Exists(PathFiles))
                                                    Directory.CreateDirectory(PathFiles);

                                                file.SaveAs(fullPath);

                                                ReceptionFile newFile = new ReceptionFile
                                                {
                                                    Created_User = CurrentUserId,
                                                    Created_Date = DateTime.Now,
                                                    Name = fileName,
                                                    Active = true,
                                                    Type = Reception_FilesType.Inspection
                                                };

                                                NewReceptionItem.ReceptionFile.Add(newFile);
                                            }
                                        }
                                    }

                                    if (item2.FileQuality != null && item2.FileQuality.Any())
                                    {
                                        foreach (var file in item2.FileQuality)
                                        {
                                            if (file != null && file.ContentLength > 0)
                                            {
                                                string fileName = Path.GetFileName(file.FileName);
                                                string fullPath = Path.Combine(PathFiles, fileName);

                                                if (!Directory.Exists(PathFiles))
                                                    Directory.CreateDirectory(PathFiles);

                                                file.SaveAs(fullPath);

                                                ReceptionFile newFile = new ReceptionFile
                                                {
                                                    Created_User = CurrentUserId,
                                                    Created_Date = DateTime.Now,
                                                    Name = fileName,
                                                    Active = true,
                                                    Type = Reception_FilesType.Quality
                                                };

                                                NewReceptionItem.ReceptionFile.Add(newFile);
                                            }
                                        }
                                    }

                                    if (item2.FileOrigin != null && item2.FileOrigin.Any())
                                    {
                                        foreach (var file in item2.FileOrigin)
                                        {
                                            if (file != null && file.ContentLength > 0)
                                            {
                                                string fileName = Path.GetFileName(file.FileName);
                                                string fullPath = Path.Combine(PathFiles, fileName);

                                                if (!Directory.Exists(PathFiles))
                                                    Directory.CreateDirectory(PathFiles);

                                                file.SaveAs(fullPath);

                                                ReceptionFile newFile = new ReceptionFile
                                                {
                                                    Created_User = CurrentUserId,
                                                    Created_Date = DateTime.Now,
                                                    Name = fileName,
                                                    Active = true,
                                                    Type = Reception_FilesType.Origin
                                                };

                                                NewReceptionItem.ReceptionFile.Add(newFile);
                                            }
                                        }
                                    }





                                    _ReceptionItemRepository.Add(NewReceptionItem);

                                    var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId);
                                    //POItem.UpdateCurrentQuantityPOItem(item2.ToReceive.Value, CurrentUserId);
                                    POItem.UpdateCurrentQuantityPOItem(item2.ReceivedInCurrentUnitOfMeasure.Value, CurrentUserId, item2.SurplusQuantity??0);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                #region PurchaseOrder
                                var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);

                                if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                    PO.FinishPurchaseOrder(false, CurrentUserId);
                                else
                                    PO.FinishPurchaseOrder(true, CurrentUserId);

                                if (vm.Item.Any(a => a.SurplusQuantity > 0))
                                    PO.Total = POItems.Sum(a => a.SubTotal);
                                


                                _unitOfWork.Commit();
                                #endregion

                                #region Article AverageCost

                                decimal NewAverageCost = CurrentAverageCost;
                                //if (PO.IntegratedCost == false)
                                //{
                                decimal UnitCost = NewWarehouseLot.UnitCost;
                                decimal AddQuantity = NewWarehouseLot.Warehouse_LotItem.Sum(a => a.Quantity);
                                var AverageCost = UnitCost * AddQuantity;

                                NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + AddQuantity + Reserved);

                                Article.AverageCost = NewAverageCost;


                                //}

                                #endregion

                                #region Warehouse_Historical
                                foreach (var item2 in NewWarehouseLot.Warehouse_LotItem)
                                {
                                    if (!Article.Lot && !Article.Serialized)
                                    {
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        decimal CurrentQuantity = item2.CurrentQuantity - ToReceive;
                                        decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                        NewHistorical.AddWarehouseHistorical(item2, 3, NewReception.Id, CurrentQuantity, ToReceive, true, CurrentUserId, NewReception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                        _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    }
                                    else
                                    {
                                        decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        NewHistorical.AddWarehouseHistorical(item2, 3, NewReception.Id, 0, item2.Quantity, true, CurrentUserId, NewReception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                        _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    }
                                }
                                #endregion

                                //FolioLotItem = NewWarehouseLot.Warehouse_LotItem.Select(a => a.Folio).Max() + 1;
                                FolioLotItem = _Warehouse_LotItemRepository.NextFolio();

                                _unitOfWork.Commit();
                            }
                            else
                            {
                                #region ReceptionItem and Update PurchaseOrderItem
                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                foreach (var item2 in Items)
                                {
                                    ReceptionItem NewReceptionItem = new ReceptionItem();
                                    NewReceptionItem.AddReceptionItem(item2, NewReception.Id, null, CurrentUserId);
                                    NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                    NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;

                                    _ReceptionItemRepository.Add(NewReceptionItem);

                                    var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId);
                                    POItem.UpdateCurrentQuantityPOItem(item2.ReceivedInCurrentUnitOfMeasure.Value, CurrentUserId);
                                    ///(item2.ToReceive.Value, CurrentUserId);

                                }
                                _unitOfWork.Commit();

                                #endregion

                                #region PurchaseOrder
                                var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                                if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                    PO.FinishPurchaseOrder(false, CurrentUserId);
                                else
                                    PO.FinishPurchaseOrder(true, CurrentUserId);

                                _unitOfWork.Commit();
                                #endregion
                            }
                            Article.OCCost = PO.PurchaseOrderItem.Where(w => w.Cat_ArticleId_FK == Article.Id).FirstOrDefault().UnitCost * NewReception.ExchangeRate; // NewWarehouseLot.UnitCost;
                        }

                        if (Service)
                        {
                            var SaleItem = PO.PurchaseOrderItem?.FirstOrDefault().RequisitionItem?.FirstOrDefault().Requisition?.Sale?.SaleItem?.FirstOrDefault();
                            if (SaleItem != null)
                            {
                                var Requisition = PO.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition;
                                var Head = _PlanningHeadRepository.GetSingle(a => a.SaleItem.SA_SaleId_FK == SaleItem.SA_SaleId_FK);

                                if (Head == null)
                                {
                                    int Folio_Head = _PlanningHeadRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                                    Head = new PlanningHead();
                                    Head.AddPlanningHead(SaleItem, Folio_Head, CurrentCompanyId, CurrentUserId);
                                    _PlanningHeadRepository.Add(Head);

                                    _unitOfWork.Commit();
                                }

                                int Folio_DW = _DocumentWarehouseRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                DocumentWarehouse NewDW = new DocumentWarehouse()
                                {
                                    Cat_CompanyId_FK = CurrentCompanyId
                                    ,Folio = Folio_DW
                                    ,Sys_DocumentWarehouseStatusId_FK = 2
                                    ,Cat_LocationId_FK = Requisition.Cat_LocationId_FK
                                    ,Cat_DepartmentId_FK = Requisition.Cat_DepartmentId_FK
                                    ,WHS_WarehouseId_FK = PO.WHS_WarehouseId_FK.Value
                                    ,Pln_PlanningHeadId_FK = Head.Id
                                    ,Created_User = CurrentUserId
                                    ,Created_Date = DateTime.Now
                                    ,DocumentWarehouseItem = DWItems
                                };

                                _DocumentWarehouseRepository.Add(NewDW);
                            }

                            _unitOfWork.Commit();
                        }

                        #region Logistic
                        var PO_Log = _PurchaseOrderRepository.GetSingle(s => s.Id == vm.PurchaseOrderId);
                        if (PO_Log.Warehouse.Logistic != null)
                        { 
                            if (PO_Log.Warehouse.Logistic.Value)
                            {  
                                if (PO.Logistic.Count() != 0)
                                {
                                    PO.Logistic.FirstOrDefault();
                                    PO.Logistic.FirstOrDefault().Sys_StatusId_FK = 4;
                                    PO.Logistic.FirstOrDefault().Modified_Date = DateTime.Now;
                                    PO.Logistic.FirstOrDefault().Modified_User = CurrentUserId;
                                }
                            }
                        } 
                        _PurchaseOrderRepository.Edit(PO_Log);
                        _unitOfWork.Commit();
                        #endregion


                        scope.Complete();

                        Completed = true;
                    }
                }
            }
            catch(Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            #region Try Policy
            if (vm.ArticleService) //Article= true|| service==false
            {
                try
                {
                    if (Completed)
                    {
                        decimal ReceptionTotal = _ReceptionItemRepository
                            .FindBy(a =>
                                a.RE_ReceptionId_FK == ReceptionId
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                            )
                            .Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.Reception.ExchangeRate);

                        if (ReceptionTotal > 0)
                        {
                            int ERPOperation = 120;
                            _IPolicyService.CreatePolicy(ERPOperation, ReceptionId, CurrentCompanyId);
                        }

                        return RedirectToAction("Detail", new { Id = ReceptionId });
                    }
                }
                catch { return RedirectToAction("Detail", new { Id = ReceptionId }); }
            }
            else
                return RedirectToAction("Detail", new { Id = ReceptionId });

            #endregion
            

            ViewBag.InEnglish = InEnglish;
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.Reception + " " + Resource.PurchaseOrder + ": " + vm.PurchaseOrderFolio + " (" + (vm.ArticleService ? Resource.Article : Resource.Service) + ")";
            //ViewBag.Pedimentos = GetPedimentos();
            ViewBag.Pedimentos = Pedimentos;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.HandlesScanning = CompanySystemAlteration.HandlesScanningAtReception;
            ViewBag.RequiredBoxes = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            ViewBag.ShowWarningValidation = ModelState.IsValid==false;
            return View("Reception", vm);
        }

        public ActionResult EditDraft(int Id)
        {
            ReceptionVM vm = new ReceptionVM();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
           
                var Reception = _ReceptionRepository.FindBy(a => a.Id == Id && a.Cancel==false && a.Draft).FirstOrDefault();
                if (Reception == null)
                    return RedirectToAction("Index");

                if (Reception.PurchaseOrder.IsManifiesto)
                    return RedirectToAction("Detail", "ReceptionByManifiesto", new { Id });

                var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
                int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
                vm = new ReceptionVM(Reception, DayParam);

            var PO = Reception.PurchaseOrder;

            if (PO != null&& PO.Received != true && PO.Sys_PurchaseStatusId_FK == 24)
            {
               var VmPOReception= new ReceptionVM(PO,
                                     CompanySystemAlteration.ReceptionWithInvoice,
                                     CompanySystemAlteration.LotQuantity);

               var PoItemIds = vm.Item.Select(a => a.PurchaseOrderItemId);
               var PoItems= VmPOReception.Item.Where(a => !PoItemIds.Contains(a.PurchaseOrderItemId));
                vm.Item.AddRange(PoItems);

            }

                


            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.URL = @"~\Files\" + CurrentCompanyId + @"\Reception\";

            ViewBag.Produccion_Admin = false;
            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;


            ViewBag.Action = "Create";
            ViewBag.Title =string.Format("{0} {1} {2}: {3}", Resource.Edit, Resource.Reception,Resource.Folio ,  vm.ReceptionFolio);
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.InEnglish = InEnglish;

            ViewBag.HandlesScanning = CompanySystemAlteration.HandlesScanningAtReception;
            ViewBag.RequiredBoxes = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            return View("Reception", vm);
        }

        #region Recepcion servicio(No proyecto) 

        public ActionResult Reception(int Id) 
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";

            ReceptionVM vm = new ReceptionVM();
            IEnumerable<SelectListItem> Pedimentos = null;

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Received == true || PO.Sys_PurchaseStatusId_FK != 24)
                    return RedirectToAction("Index");

                bool InEnglish = PO.Company.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
                ViewBag.InEnglish = InEnglish;

                var ReceptionWithInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration.ReceptionWithInvoice;
                vm = new ReceptionVM(PO, ReceptionWithInvoice);



                if (!vm.Invoice)
                    return RedirectToAction("Index");

                if (PO.Cat_Prodvider_CBId_FK != null)
                    Pedimentos = GetPedimentos(PO.Cat_Prodvider_CBId_FK.Value);
                else
                    Pedimentos = GetPedimentos(-1);

            }
            catch { }

            ViewBag.Action = "Reception";
            ViewBag.Title = Resource.Reception + " " + Resource.PurchaseOrder + ": " + vm.PurchaseOrderFolio + " (" + (vm.ArticleService ? Resource.Article : Resource.Service) + ")";

            ViewBag.Pedimentos = Pedimentos;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            return View("Reception", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reception(ReceptionVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";
            IEnumerable<SelectListItem> Pedimentos = null;
            bool Completed = false;
            int ReceptionId = 0;

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.PurchaseOrderId).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Received == true || PO.Sys_PurchaseStatusId_FK != 24 || PO.ArticleService)
                    return RedirectToAction("Index");
                 
                if (PO.Cat_Prodvider_CBId_FK != null)
                    Pedimentos = GetPedimentos(PO.Cat_Prodvider_CBId_FK.Value);
                else
                    Pedimentos = GetPedimentos(-1);

                bool InEnglish = PO.Company.CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
                ViewBag.InEnglish = InEnglish;

                if (ModelState.IsValid)
                {
                    foreach (var item in vm.Item.Where(a => a.ToReceive != null))
                        item.ToReceive = decimal.Round(item.ToReceive.Value, 6);

                    using (TransactionScope scope = new TransactionScope())
                    {
                        int ReceptionFolio = _ReceptionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                        int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);

                        #region Reception
                        Reception NewReception = new Reception();
                        NewReception.AddReception(vm, CurrentCompanyId, ReceptionFolio, PO.IntegratedCost.Value, CurrentUserId);
                        _ReceptionRepository.Add(NewReception);

                        _unitOfWork.Commit();

                        ReceptionId = NewReception.Id;
                        #endregion
                        foreach (var item in vm.Item.Where(a => a.ToReceive != null && a.ToReceive > 0).GroupBy(a => a.ArticleId))
                        {

                            #region ReceptionItem and Update PurchaseOrderItem
                            var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                            foreach (var item2 in Items)
                            {
                                ReceptionItem NewReceptionItem = new ReceptionItem();
                                NewReceptionItem.AddReceptionItem(item2, NewReception.Id, null, CurrentUserId);
                                _ReceptionItemRepository.Add(NewReceptionItem);

                                var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId);
                                POItem.UpdateCurrentQuantityPOItem(item2.ToReceive.Value, CurrentUserId);
                            }
                            _unitOfWork.Commit();

                            #endregion

                            #region PurchaseOrder
                            var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                            if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                PO.FinishPurchaseOrder(false, CurrentUserId);
                            else
                                PO.FinishPurchaseOrder(true, CurrentUserId);

                            _unitOfWork.Commit();

                            #endregion
                        }

                        scope.Complete();

                        Completed = true;
                    }
                }
                if (Completed)
                    return RedirectToAction("Detail", new { Id = ReceptionId });
            }

            catch (Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }



            ViewBag.Action = "Reception";
            ViewBag.Title = Resource.Reception + " " + Resource.PurchaseOrder + ": " + vm.PurchaseOrderFolio + " (" + (vm.ArticleService ? Resource.Article : Resource.Service) + ")";
            //ViewBag.Pedimentos = GetPedimentos();
            ViewBag.Pedimentos = Pedimentos;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            return View("Reception", vm);
        }


        #endregion

        public ActionResult Historical()
        {

            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Historical";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.URL = @"~\Files\" + CurrentCompanyId + @"\Reception\";

            ViewBag.Produccion_Admin = false;

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;

            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            int page = 1;
            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {

                ///var ListItem = _ReceptionRepository.GetReceptions(DateTime.Now.AddDays(-150), DateTime.Now, CurrentCompanyId, null)
                //.AsNoTracking()
                //.ToList();


                //foreach (var item in ListItem)//ListItem.Where(x=>x.ReceptionItem.Any(b=>!b.Hidden)))
                //    Result.Add(new ReceptionVM(item, DayParam, true));



                //pageSize = 100;
                //TotalRecords = Result.Count();
                //totalPages = (int)Math.Ceiling((double)TotalRecords / pageSize);
                //var resultTotal = Result; // sin paginar
                //Result = Result.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            }
            catch { }




            var model = new PaginateVM<ReceptionVM>(Result, page, totalPages, pageSize, TotalRecords);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Historical, Resource.Reception, Resource.Article);
            ViewBag.Action = "Historical";
            ViewBag.InEnglish = InEnglish;

            return View(model);
        }

        [HttpPost] 
        public ActionResult HistoricalData(DateTime DateStart, DateTime DateEnd, int? Provider, int? InTime, int? FolioOC, int page = 1)
        {
            Stopwatch stopwatch = new Stopwatch();
            var dataStopwatch = Stopwatch.StartNew();
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Historical";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.URL = @"~\Files\" + CurrentCompanyId + @"\Reception\";

            ViewBag.Produccion_Admin = User.IsInRole("Produccion_Admin") || User.IsInRole("Admin");


            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;


            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
            int pageSize = 100;

            ICollection<ReceptionVM> Result = new List<ReceptionVM>();

            try
            {

                var query = _ReceptionRepository
                    .GetReceptions(DateStart, DateEnd, CurrentCompanyId, Provider, true, FolioOC)
                    .Where(r => r.ReceptionItem.Any(i => !i.Hidden));

                if (InTime == 2) // Busca recepciones que ya tienen los certificados necesarios o no los requieren
                {
                    query = query.Where(r =>
                        (!r.PurchaseOrder.Warehouse.QualityCertificate && !r.PurchaseOrder.Warehouse.OriginCertificate)
                        || r.ReceptionItem.All(item =>
                            item.ReceptionFile.Any(f => f.Type == Reception_FilesType.Quality && f.Active) &&
                            item.ReceptionFile.Any(f => f.Type == Reception_FilesType.Origin && f.Active)));
                }
                else if (InTime == 3) /// Busca recepciones pendientes de certificados, es decir, que sí los requieren pero no los tienen completos
                {
                    query = query.Where(r =>
                        (r.PurchaseOrder.Warehouse.QualityCertificate || r.PurchaseOrder.Warehouse.OriginCertificate)
                        && !r.ReceptionItem.All(item =>
                            item.ReceptionFile.Any(f => f.Type == Reception_FilesType.Quality && f.Active) &&
                            item.ReceptionFile.Any(f => f.Type == Reception_FilesType.Origin && f.Active)));
                }


                int totalRecords = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);


                //var pagedReceptions = query
                //    .OrderByDescending(r => r.Created_Date)
                //    .Skip((page - 1) * pageSize)
                //    .Take(pageSize)
                //    .AsNoTracking()
                //    .ToList();



                var pagedReceptions = query
                   .Include(r => r.PurchaseOrder)
                        .Include(r => r.PurchaseOrder.Quotation)
                        .Include(r => r.PurchaseOrder.Quotation.Group)
                        .Include(r => r.PurchaseOrder.Quotation.RequisitionItem.Select(ri => ri.Requisition))
                        .Include(r => r.PurchaseOrder.Quotation.RequisitionItem.Select(ri => ri.Requisition.User_Created_User))
                        .Include(r => r.PurchaseOrder.Quotation.RequisitionItem.Select(ri => ri.Requisition.Company.CompanyStartFolio))
                        .Include(r => r.PurchaseOrder.Company.CompanyStartFolio)
                        .Include(r => r.PurchaseOrder.Provider)
                        .Include(r => r.PurchaseOrder.Warehouse)
                        .Include(r => r.Company.CompanyStartFolio)
                        .Include(r => r.PPInvoice)
                        .Include(r => r.ReceptionItem.Select(ri => ri.ReceptionFile))
                        .Include(r => r.ReceptionItem.Select(ri => ri.PurchaseOrderItem.Article))
                        .OrderByDescending(r => r.Created_Date)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .AsNoTracking()
                        .ToList();
                dataStopwatch.Stop();
                
                Result = pagedReceptions
                .AsParallel()
                .Select(item => new ReceptionVM(item, DayParam, true))
                .ToList();





                


             
                var model = new PaginateVM<ReceptionVM>(Result, page, totalPages, pageSize, totalRecords);
               

                ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
                ViewBag.Title = $"{Resource.Historical} {Resource.Reception} {Resource.Article}";
                ViewBag.Action = "Historical";
                ViewBag.InEnglish = InEnglish;

                return Json(model);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
         
        public ActionResult HistoricalService()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Historical";
            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            int page = 1;
            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                //foreach (var item in _ReceptionRepository.GetReceptions(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null,false))
                //    Result.Add(new ReceptionVM(item,DayParam));
            }
            catch { }
            var model = new PaginateVM<ReceptionVM>(Result, page, totalPages, pageSize, TotalRecords);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Historical, Resource.Reception, Resource.Service);
            ViewBag.Action = "HistoricalService";
            return View("Historical", model);
        }

        [HttpPost] 
        public ActionResult HistoricalServiceData(DateTime DateStart, DateTime DateEnd, int? Provider, int page = 1)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Historical";
            ViewBag.URL = @"~\Files\" + CurrentCompanyId + @"\Reception\";

            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                foreach (var item in _ReceptionRepository.GetReceptions(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, Provider,false))
                    Result.Add(new ReceptionVM(item, DayParam));


                pageSize = 100;
                TotalRecords = Result.Count();
                totalPages = (int)Math.Ceiling((double)TotalRecords / pageSize);
                var resultTotal = Result; // sin paginar
                Result = Result.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            }
            catch { }
            var model = new PaginateVM<ReceptionVM>(Result, page, totalPages, pageSize, TotalRecords);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Historical, Resource.Reception, Resource.Service);
            ViewBag.Action = "HistoricalService";
            return Json(model);
        }
         
        public ActionResult CloseReception()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/CloseReception";

            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);

            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                foreach (var item in _ReceptionRepository.GetReceptions(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null))
                    Result.Add(new ReceptionVM(item,DayParam));
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CloseReception(DateTime DateStart, DateTime DateEnd, int? Provider)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/CloseReception";
            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                foreach (var item in _ReceptionRepository.GetReceptions(DateStart, DateEnd, CurrentCompanyId, Provider))
                    Result.Add(new ReceptionVM(item, DayParam));
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);

            return View(Result);
        }

        public ActionResult Detail(int Id)
        {
           
            ReceptionVM vm = new ReceptionVM();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            try
            {
                
                var Reception = _ReceptionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Reception == null)
                    return RedirectToAction("Index");

                if (Reception.PurchaseOrder.IsManifiesto)
                        return RedirectToAction("Detail", "ReceptionByManifiesto",new { Id});

                var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
                int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
                vm = new ReceptionVM(Reception,DayParam);

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.URL = @"~\Files\" + CurrentCompanyId + @"\Reception\";

            ViewBag.Produccion_Admin = false;
            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;
  

            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.Reception + " " + Resource.Folio + ": " +  vm.ReceptionFolio;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.InEnglish = InEnglish;
            
            ViewBag.HandlesScanning = CompanySystemAlteration.HandlesScanningAtReception;
            ViewBag.RequiredBoxes = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            return View("Reception", vm);
        }

        public ActionResult Pdf(int Id)
        {
            PDFReceptionVM vm = new PDFReceptionVM();


            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.FormatDate = CurrentFormatDate;

         
                var Reception = _ReceptionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Reception == null)
                    return RedirectToAction("Index");

                if (Reception.PurchaseOrder.IsManifiesto)
                    return RedirectToAction("Detail", "ReceptionByManifiesto", new { Id });

                vm = new PDFReceptionVM(Reception);


            string WaterMark = "";
            if (Reception.Draft)
                WaterMark = Resource.Draft;
            
            var builder = new PDFResult(this, "Pdf", vm, false, WaterMark);
            return builder.GetPdf();

        }
         
        public ActionResult ReceptionsForArticle()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/ReceptionsForArticle";
            ViewBag.ActionMenuOperation = "Detail";

            IEnumerable<int> TypeProduct = new List<int>()
            {
                1
            };

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReceptionsForArticle(DateTime DateStart, DateTime DateEnd, int? Provider, int? Article)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/ReceptionsForArticle";

            ICollection<ReceptionForArticleVM> Result = new List<ReceptionForArticleVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _ReceptionItemRepository.GetReceptionItems(DateStart, DateEnd, CurrentCompanyId, Provider, Article, users))
                    Result.Add(new ReceptionForArticleVM(item));
            }
            catch { }

            IEnumerable<int> TypeProduct = new List<int>()
            {
                1
            };

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);

            return View(Result);
        }

        //se usara este reporte para empresas que trabajen con manifiestos
        public ActionResult ReceptionByItem()
        {
            //ViewBag.ActionMenuUrl = "/Purchases/Receptions/ReceptionByItem";
            //ViewBag.ActionMenuOperation = "Detail";

            IEnumerable<int> TypeProduct = new List<int>()
            {
                1
            };

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReceptionByItem(DateTime DateStart, DateTime DateEnd, int? Provider, int? Article, int? PurchaseOrder)
        {
            //ViewBag.ActionMenuUrl = "/Purchases/Receptions/ReceptionByItem";
            //ViewBag.ActionMenuOperation = "Detail";

            ICollection<ReceptionForArticleVM> Result = new List<ReceptionForArticleVM>();
            try
            {

                var ReceptionData = _ReceptionItemRepository.GetReceptionItems2(DateStart, DateEnd, CurrentCompanyId, Provider, Article, PurchaseOrder)
                                                            .AsNoTracking()
                                                            .ToList();

                foreach (var item in ReceptionData)
                    Result.Add(new ReceptionForArticleVM(item));
            }
            catch { }

            IEnumerable<int> TypeProduct = new List<int>()
            {
                1
            };

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);

            return View(Result);
        }
         
        public ActionResult ReceptionsForArticleProvider()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/ReceptionsForArticleProvider";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<ReceptionForArticleVM> Result = new List<ReceptionForArticleVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _ReceptionItemRepository.GetReceptionItems(DateTime.Now.AddDays(-(DateTime.Now.Day - 1)), DateTime.Now, CurrentCompanyId, null, null, users))
                    Result.Add(new ReceptionForArticleVM(item));

                Result.GroupBy(a => a.Provider);
            }
            catch { }
            IEnumerable<int> TypeProduct = new List<int>()
            {
                1
            };

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);

            



            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReceptionsForArticleProvider(DateTime DateStart, DateTime DateEnd, int? Provider, int? Article)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/ReceptionsForArticleProvider";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<ReceptionForArticleVM> Result = new List<ReceptionForArticleVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _ReceptionItemRepository.GetReceptionItems(DateStart, DateEnd, CurrentCompanyId, Provider, Article, users))
                    Result.Add(new ReceptionForArticleVM(item));

                    Result.GroupBy(a => a.Provider);
            }
            catch { }

            IEnumerable<int> TypeProduct = new List<int>()
            {
                1
            };

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, null);
           

            return View(Result);
        }
         
        #region Edit Reception Pallets
        public ActionResult EditPallet(int Id) 
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Edit";
            var Parameter = _ParameterRepository.GetSingle(s => s.Category == "WarningCertificate" && s.Name == "MaximumDaysCertificate");
            int DayParam = Parameter == null ? 0 : Convert.ToInt32(Parameter.Value);
            ReceptionVM vm = new ReceptionVM();
            try
            {

                var Reception = _ReceptionRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Reception == null)
                    return RedirectToAction("Index");

                vm = new ReceptionVM(Reception, DayParam);

            }
            catch { }

            ViewBag.Action = "EditPallet";
            ViewBag.Title = Resource.Edit + " " + Resource.Reception + " " + Resource.Folio + ": " + vm.ReceptionFolio;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);

            return View("Reception", vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult EditPallet(ReceptionVM vm)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
                ViewBag.ActionMenuOperation = "Edit";

                var data = _ReceptionRepository.GetSingle(a => a.Id == vm.ReceptionId);
                if (data == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    if(data.ReceptionItem.Any(a => a.Warehouse_LotItem != null))
                    {
                        foreach(var item in data.ReceptionItem)
                        {
                            Warehouse_LotPallet warehouse_LotPallet = item.Warehouse_LotItem.Warehouse_Lot.Warehouse_LotPallet;
                            warehouse_LotPallet.Cat_UnitOfMeasureId_FK = vm.Cat_UnitMeasurementId.Value;
                            warehouse_LotPallet.Quantity = vm.Quantity.Value;
                            warehouse_LotPallet.Description = vm.PalletDescription;
                            warehouse_LotPallet.Modified_User = CurrentUserId;
                            warehouse_LotPallet.Modified_Date = DateTime.Now;
                            _Warehouse_LotPalletRepository.Edit(warehouse_LotPallet);

                        }
                        
                        _unitOfWork.Commit();

                        return RedirectToAction("Detail", new { Id = vm.ReceptionId });
                    }
                }

            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "EditPallet";
            ViewBag.Title = Resource.Edit + " " + Resource.Reception + " " + Resource.Folio + ": " + vm.ReceptionFolio;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);

            return View("Reception", vm);
        }
        #endregion

        #region ChangeCost 
        public ActionResult ChangeCost()
        {

            ViewBag.Action = "ChangeCost";
            ViewBag.Title = Resource.Edit + " " + Resource.Cost + " " + Resource.Reception; 

            try
            {

              
            }
            catch { }

            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ChangeCost(int Folio, int ArticleId, decimal Cost)
        {
            try
            {
                ViewBag.Action = "ChangeCost";
                ViewBag.Title = Resource.Edit + " " + Resource.Cost + " " + Resource.Reception;
                var data = _ReceptionItemRepository.GetSingle(a => a.Reception.Cat_CompanyId_FK == CurrentCompanyId && a.Reception.Folio == Folio && a.PurchaseOrderItem.Cat_ArticleId_FK == ArticleId);
                var _Article = _ArticleRepository.GetSingle(s => s.Id == ArticleId);
                if (data == null)
                    ModelState.AddModelError("",Folio+" "+ Resource.NotFound);

                if (Cost == 0)
                    ModelState.AddModelError("", Resource.UnitCost + " " + Resource.Required);

                if (ArticleId == 0)
                    ModelState.AddModelError("", Resource.Article + " " + Resource.Required);

                if (Folio == 0)
                    ModelState.AddModelError("", Resource.Article + " " + Resource.Required);

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {

                        var Lot = data.Warehouse_LotItem.Warehouse_Lot.Lot;
                        decimal EqualsQuantity = 0;
                        int q = 0;
                        foreach (var lotes in _Warehouse_LotItemRepository.GetAll().Where(w => w.Warehouse_Lot.Lot == Lot
                        && w.CurrentQuantity !=0
                        && w.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                        && w.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId))
                        {
                            lotes.Warehouse_Lot.UnitCost = Cost;
                            EqualsQuantity += lotes.CurrentQuantity;
                            q++;
                        }


                        _unitOfWork.Commit();

                        #region AverageCost
                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                .FindBy(a =>
                                    a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId
                                    && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    && a.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.CurrentQuantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - EqualsQuantity;
                        decimal NewCurrentAverageCost = _Article.AverageCost;
                        decimal NewCurrentCalAverageCost = _Article.AverageCost * RealAllCurrentQuantity;

                        var AverageCost = Cost * EqualsQuantity;
                        decimal NewAverageCost = (AverageCost + NewCurrentCalAverageCost) / (RealAllCurrentQuantity + EqualsQuantity);

                        _Article.AverageCost = NewAverageCost;

                        #endregion

                        _unitOfWork.Commit();

                        scope.Complete();

                        ModelState.AddModelError("",  Resource.SuccessfullyProcessed+": "+ q+" "+ Resource.Processed);

                    }
                }

            }
            catch
            { 
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            } 

            return View();
        }


        [HttpPost]
        public ActionResult LoadChangeCostData(int Folio, int ArticleId)
        {
            try
            { 
                var data = _ReceptionItemRepository.GetSingle(a => a.Reception.Cat_CompanyId_FK == CurrentCompanyId && a.Reception.Folio == Folio && a.PurchaseOrderItem.Cat_ArticleId_FK == ArticleId);
                if (data == null)
                    return  Json(0);

                    List<InventoryReVM> ItemsInv = new List<InventoryReVM>(); 
                    var Lot = data.Warehouse_LotItem.Warehouse_Lot.Lot; 
                    foreach (var lotes in _Warehouse_LotRepository.GetAll().Where(w => w.Lot == Lot
                    && w.Warehouse_LotItem.Any(a => a.CurrentQuantity > 0)
                    && w.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && w.WarehouseItem.Cat_ArticleId_FK == ArticleId))
                    {
                            foreach (var item in lotes.Warehouse_LotItem)
                                ItemsInv.Add(new InventoryReVM(item));
                    }

                return Json(ItemsInv);
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            return Json(0);
        }

        [HttpPost]
        public ActionResult LoadChangeCostArtcile(int Folio )
        {
            try
            { 
                var data = _ReceptionItemRepository.GetAll().Where(a => a.Reception.Cat_CompanyId_FK == CurrentCompanyId && a.Reception.Folio == Folio );
                if (data == null)
                    return Json(0);

                List<SelectListItem> ItemsInv = new List<SelectListItem>(); 
                 
                foreach (var item in data)
                {
                    if (!ItemsInv.Any(a => a.Value == item.PurchaseOrderItem.Article.Id + ""))
                    {
                        ItemsInv.Add(new SelectListItem
                        {
                            Text = string.Format("{0} | {1} | {2}", item.PurchaseOrderItem.Article.Code, item.PurchaseOrderItem.Article.Name, item.PurchaseOrderItem.Article.UnitOfMeasure.Code)
                            ,
                            Value = item.PurchaseOrderItem.Article.Id.ToString()
                        });
                    }
                }

                return Json(ItemsInv);
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            return Json(0);
        }
        #endregion

        #endregion

        #region Branch 

        public ActionResult CreateS(int PurchaseOrderId)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Produccion_Admin = false;
            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;

            ReceptionVM vm = new ReceptionVM();
            IEnumerable<SelectListItem> Pedimentos = null;

            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == PurchaseOrderId).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Received == true || PO.Sys_PurchaseStatusId_FK != 24)
                    return RedirectToAction("Index");

                var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;


                vm = new ReceptionVM(PO, CompanySystemAlteration.ReceptionWithInvoice, CompanySystemAlteration.LotQuantity);



                if (!vm.Invoice)
                    return RedirectToAction("Index");

                if (PO.Cat_Prodvider_CBId_FK != null)
                    Pedimentos = GetPedimentos(PO.Cat_Prodvider_CBId_FK.Value);
                else
                    Pedimentos = GetPedimentos(-1);

            }
            catch { }

            ViewBag.Action = "CreateS";
            ViewBag.Title = Resource.Reception + " " + Resource.PurchaseOrder + ": " + vm.PurchaseOrderFolio + " (" + (vm.ArticleService ? Resource.Article : Resource.Service) + ")";

            ViewBag.Pedimentos = Pedimentos;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true); 

            return View("CreateS", vm);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateS(ReceptionVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";
            IEnumerable<SelectListItem> Pedimentos = null;
            bool Completed = false;
            int ReceptionId = 0;

            ViewBag.Produccion_Admin = false;
            if (User.IsInRole("Produccion_Admin") || User.IsInRole("Admin"))
                ViewBag.Produccion_Admin = true;

            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            try
            {
                var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.PurchaseOrderId).FirstOrDefault();
                if (PO == null || PO.Cat_CompanyId_FK != CurrentCompanyId || PO.Received == true || PO.Sys_PurchaseStatusId_FK != 24)
                    return RedirectToAction("Index");

                PPInvoice Pediment = null;

                if (PO.Cat_Prodvider_CBId_FK != null)
                    Pedimentos = GetPedimentos(PO.Cat_Prodvider_CBId_FK.Value);
                else
                    Pedimentos = GetPedimentos(-1);


                if (vm.PedimentoId != null)
                {
                    Pediment = new PPInvoice();
                    Pediment = _PPInvoiceRepository.GetSingle(a => a.Id == vm.PedimentoId && a.UsedPediment != true);

                    if (Pediment == null)
                        ModelState.AddModelError("PedimentoId", string.Format("{0} {1}", Resource.Pediment, Resource.Used));
                }

                #region valid

                decimal ReceptionTotal = 0;
                List<string> ListSerieFull = new List<string>();
                for (int i = 0; i < vm.Item.Count; i++)
                {
                    if (vm.Item[i].ToReceive != null)
                    {
                        var SA_Item = PO.PurchaseOrderItem.Where(a => a.Id == vm.Item[i].PurchaseOrderItemId).FirstOrDefault();
                        if (SA_Item == null)
                            continue;

                        if (SA_Item.CurrentQuantity < vm.Item[i].ToReceive)
                            ModelState.AddModelError("Item[" + i + "].ToReceive", Resource.ExceedsTheAmountRequested);
                        
                        if (vm.Item[i].Serialized && vm.Item[i].NoSerie!=null && vm.Item[i].NoSerie != "")
                        {
                            vm.Item[i].NoSerie = vm.Item[i].NoSerie.Replace(System.Environment.NewLine, ",");
                            if (vm.Item[i].IMEI2 != null)
                            vm.Item[i].IMEI2 = vm.Item[i].IMEI2.Replace(System.Environment.NewLine, ",");


                            vm.Item[i].NoSerie = vm.Item[i].NoSerie.Trim().Replace(" ", ",");
                            if (vm.Item[i].IMEI2 != null)
                                vm.Item[i].IMEI2 = vm.Item[i].IMEI2.Trim().Replace(" ", ",");

                            List<string> ListSerie = vm.Item[i].NoSerie.Split(',').ToList();
                            List<string> ListIMEI2 = vm.Item[i].IMEI2 == null ? new List<string>() : vm.Item[i].IMEI2.Split(',').ToList();

                            var seriesItemsNoValid = ListSerie.Where(w => string.IsNullOrEmpty(w) || string.IsNullOrWhiteSpace(w)).ToList();
                            if (seriesItemsNoValid.Any())
                            {
                                ListSerie.RemoveAll(a=> string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a));
                            }
                            if (ListIMEI2.Any(a => string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a)))
                            {
                                ListIMEI2.RemoveAll(a => string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a));
                            }
                              
                            if (ListSerie.Count() != 0)
                            {
                                if(ListSerie.Count() != vm.Item[i].ToReceive)
                                    ModelState.AddModelError("Item[" + i + "].NoSerie", Resource.ExceedsTheAmountRequested);

                                ListSerieFull.AddRange(ListSerie);

                                if (ListIMEI2.Count() != 0)
                                {
                                    if (ListIMEI2.Count() != vm.Item[i].ToReceive)
                                        ModelState.AddModelError("Item[" + i + "].IMEI2", Resource.ExceedsTheAmountRequested);

                                    ListSerieFull.AddRange(ListIMEI2);
                                    if (ListIMEI2.Count() != ListSerie.Count())
                                        ModelState.AddModelError("Item[" + i + "].IMEI2", Resource.IMEI2Error); 
                                }

                                if (ListSerieFull.Select(s => s.Trim()).Count() != ListSerieFull.Select(s => s.Trim()).Distinct().Count())
                                {
                                    ModelState.AddModelError("Item[" + i + "].IMEI2", Resource.TheSeriesShouldNotBeRepeated);
                                    ModelState.AddModelError("Item[" + i + "].NoSerie", Resource.TheSeriesShouldNotBeRepeated);
                                }

                                string Serie = vm.Item[i].NoSerie;
                                int ArticleId = vm.Item[i].ArticleId;

                                Dictionary<string, object> Pa = new Dictionary<string, object>
                                    {
                                        {"CompanyId", CurrentCompanyId },
                                        { "ListSerie", vm.Item[i].NoSerie.Replace(".","") },
                                        { "ListIMEI2",vm.Item[i].IMEI2==null?"":vm.Item[i].IMEI2.Replace(".","")},
                                    };

                                var RowAfect = _SP_RE_ValidationSerieExistRepository.ExecuteStoreProcedure("sp_RE_ValidationSerieExist", Pa);

                                if(RowAfect != null)
                                    if (RowAfect.Count()!=0)
                                    {
                                        ModelState.AddModelError("Item[" + i + "].NoSerie", Resource.TheSeriesAlreadyExists);
                                        if(ListIMEI2.Count()!=0)
                                        ModelState.AddModelError("Item[" + i + "].IMEI2", Resource.TheSeriesAlreadyExists);
                                    }

                            }
                        }
                    }
                    #region Inspection val 
                    if (vm.Inspection)
                        if (vm.Item[i].File == null)
                            ModelState.AddModelError("Item[" + i + "].File", Resource.Required);

                    #endregion
                }

                if (!PO.OpenPurchaseOrder)
                {
                    if (PO.Company.CompanySystemAlteration.Waymatch)
                    {
                        decimal amountP = (PO.Total - PO.TotalIVA) * ((decimal)PO.Company.CompanySystemAlteration.Waymatch_Percentage / 100);
                        decimal amountS = (PO.Total - PO.TotalIVA) - amountP;
                        decimal amountE = (PO.Total - PO.TotalIVA) + amountP;
                        ReceptionTotal = 0;
                        for (int i = 0; i < vm.Item.Count; i++)
                        {
                            if (vm.Item[i].ToReceive != null)
                            {
                                var SA_Item = PO.PurchaseOrderItem.Where(a => a.Id == vm.Item[i].PurchaseOrderItemId).FirstOrDefault();
                                if (SA_Item == null)
                                    continue;
                                ReceptionTotal += vm.Item[i].ToReceive.Value * SA_Item.UnitCost;
                            }
                        }

                        if (ReceptionTotal < amountS || ReceptionTotal > amountE)
                            ModelState.AddModelError("", Resource.ExceedsTheAmountRequested);
                    }
                }

                #endregion

                if (ModelState.IsValid)
                {
                    foreach (var item in vm.Item.Where(a => a.ToReceive != null).AsParallel())
                    {
                        item.ReceivedInCurrentUnitOfMeasure = decimal.Round(item.ToReceive.Value, 6);

                        var PO_item = PO.PurchaseOrderItem.Where(a => a.Id == item.PurchaseOrderItemId).FirstOrDefault();
                        if (PO_item != null && PO_item.UnitOfMeasureConversion != null)
                        {
                            decimal Um_Equivalente = _UnitOfMeasurementConversionRepository.GetEquivalentUMConversions(PO_item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, PO_item.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                            decimal? Recibe = item.ReceivedInCurrentUnitOfMeasure.Value * Um_Equivalente;

                            if (PO_item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == PO_item.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)
                                item.ToReceive = Recibe == null ? 0 : Recibe.Value;
                            else
                            {
                                if (Recibe > 1)
                                    item.ToReceive = Recibe == null ? 0 : decimal.Round(Recibe.Value, 0);
                                else
                                    item.ToReceive = Recibe == null ? 0 : Recibe.Value;
                            }
                            item.UnitCost /= Um_Equivalente;
                        }
                        else
                        {
                            item.ToReceive = decimal.Round(item.ToReceive.Value, 6);
                            item.UnitOfMeasureConversionId = _UnitOfMeasurementConversionRepository.GetUMConversions_Id(PO_item.Article.Cat_UnitOfMeasureId_FK, PO_item.Article.Cat_UnitOfMeasureId_FK);
                        }
                    }

                    using (TransactionScope scope = new TransactionScope())
                    {
                        int ReceptionFolio = _ReceptionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                        int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);

                        #region Reception
                        Reception NewReception = new Reception();
                        NewReception.AddReception(vm, CurrentCompanyId, ReceptionFolio, (PO.IntegratedCost == null ? false : PO.IntegratedCost.Value), CurrentUserId);
                        _ReceptionRepository.Add(NewReception);
                        _unitOfWork.Commit();

                        if (Pediment != null && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SingleUseImportRequest)
                        {
                            Pediment.UsedPediment = true;
                            Pediment.Modified_User = CurrentUserId;
                            Pediment.DateFinish = DateTime.Now;
                            _PPInvoiceRepository.Edit(Pediment);
                            _unitOfWork.Commit();
                        }

                        ReceptionId = NewReception.Id;
                        #endregion

                        ICollection<DocumentWarehouseItem> DWItems = new List<DocumentWarehouseItem>();
                        ICollection<DocumentWarehouseItem> DWItems_Service = new List<DocumentWarehouseItem>();
                        bool Service = false;
                        foreach (var item in vm.Item.Where(a => a.ToReceive != null && a.ToReceive > 0).GroupBy(a => a.ArticleId).AsParallel())
                        { 
                            var Article = _ArticleRepository.GetSingle(a => a.Id == item.Key);
                            decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                .FindBy(a =>
                                    a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                    && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId 
                                )
                                .Select(a => a.CurrentQuantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal Reserved = _Warehouse_ReservedRepository
                                .FindBy(a =>
                                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId 
                                )
                                .Select(a => a.Quantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal CurrentCalAverageCost = Article.AverageCost * (AllCurrentQuantity + Reserved);
                            decimal CurrentAverageCost = Article.AverageCost;
                             
                            if (Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))///servicio
                            {
                                decimal ToReceive = item.Where(a => a.ToReceive != null).Sum(a => a.ToReceive.Value);

                                DocumentWarehouseItem NewDWI = new DocumentWarehouseItem()
                                {
                                    Cat_ArticleId_FK = Article.Id
                                    ,
                                    Quantity = ToReceive
                                    ,
                                    Created_User = CurrentUserId
                                    ,
                                    Created_Date = DateTime.Now
                                };

                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                #region WarehouseItem
                                var WarehouseItem = _WarehouseItemRepository
                                    .GetSingle(a =>
                                        a.Cat_ArticleId_FK == Article.Id
                                        && a.WHS_WarehouseId_FK == PO.WHS_WarehouseId_FK
                                    );

                                if (WarehouseItem == null)
                                {
                                    WarehouseItem = new WarehouseItem();
                                    WarehouseItem.AddWarehouseItem(PO.WHS_WarehouseId_FK.Value, Article.Id, ToReceive, CurrentUserId);
                                    _WarehouseItemRepository.Add(WarehouseItem);
                                }
                                else
                                {
                                    decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                                    WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                #region Warehouse_Lot

                                Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                if (!Article.Lot && !Article.Serialized)
                                {
                                    if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                                    {
                                        NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                        if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                        {
                                            var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                            LotItem.Warehouse_Lot.UnitCost = Items.FirstOrDefault().UnitCost;
                                            LotItem.Quantity += ToReceive;
                                            LotItem.CurrentQuantity += ToReceive;
                                            LotItem.Finished = false;
                                        }
                                    }
                                    else
                                    {
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);
                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }
                                }
                                else
                                {
                                    bool IntegratedCost = PO.IntegratedCost.Value;

                                    if (Article.Lot)
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                                    else
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                                    _Warehouse_LotRepository.Add(NewWarehouseLot);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                ICollection<DocumentWarehouseItemLot> NewDWIL = new List<DocumentWarehouseItemLot>();
                                foreach (var LotItems in NewWarehouseLot.Warehouse_LotItem)
                                {
                                    NewDWIL.Add(new DocumentWarehouseItemLot()
                                    {
                                        DcW_DocumentWarehouseItemId_FK = NewDWI.Id
                                        ,
                                        WHS_WarehouseLotItemId_FK = LotItems.Id
                                        ,
                                        Quantity = ToReceive//LotItems.CurrentQuantity
                                        ,
                                        Created_User = CurrentUserId
                                        ,
                                        Created_Date = DateTime.Now
                                    });


                                    LotItems.CurrentQuantity = 0;
                                }

                                NewDWI.DocumentWarehouseItemLot = NewDWIL;
                                DWItems.Add(NewDWI);
                                /////////////-------------------------------------------------------------
                                Service = true;
                            }

                            if (Article.Inventory)
                            {
                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);
                                 
                                #region WarehouseItem
                                var WarehouseItem = _WarehouseItemRepository
                                    .GetSingle(a =>
                                        a.Cat_ArticleId_FK == Article.Id
                                        && a.WHS_WarehouseId_FK == PO.WHS_WarehouseId_FK
                                    );

                                decimal ToReceive = item.Where(a => a.ToReceive != null).Sum(a => a.ToReceive.Value);

                                if (WarehouseItem == null)
                                {
                                    WarehouseItem = new WarehouseItem();
                                    WarehouseItem.AddWarehouseItem(PO.WHS_WarehouseId_FK.Value, Article.Id, ToReceive, CurrentUserId);
                                    _WarehouseItemRepository.Add(WarehouseItem);
                                }
                                else
                                {
                                    decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                                    WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                #region Warehouse_Lot

                                Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                if (!Article.Lot && !Article.Serialized)
                                {
                                    if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                                    {
                                        NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                        if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                        {
                                            var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                            LotItem.Warehouse_Lot.UnitCost = Items.FirstOrDefault().UnitCost;
                                            LotItem.Quantity += ToReceive;
                                            LotItem.CurrentQuantity += ToReceive;
                                            LotItem.Finished = false;
                                        }
                                    }
                                    else
                                    {
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId); 
                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }
                                }
                                else
                                {
                                    bool IntegratedCost = PO.IntegratedCost == null ? false : PO.IntegratedCost.Value;

                                    if (Article.Lot)
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                                    else
                                        NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                                    _Warehouse_LotRepository.Add(NewWarehouseLot);
                                }


                                #region Pallets
                                if (vm.LotQuantity)
                                {
                                    Warehouse_LotPallet warehouse_LotPallet = new Warehouse_LotPallet()
                                    {
                                        Cat_UnitOfMeasureId_FK = vm.Cat_UnitMeasurementId.Value,
                                        Quantity = vm.Quantity.Value,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId,
                                        Warehouse_LotId_FK = NewWarehouseLot.Id,
                                        Description = vm.PalletDescription
                                    };
                                    NewWarehouseLot.Warehouse_LotPallet = warehouse_LotPallet;
                                }

                                #endregion
                                _unitOfWork.Commit();
                                #endregion

                                #region ReceptionItem and Update PurchaseOrderItem
                                ICollection<int> Used = new List<int>();
                                foreach (var item2 in Items)
                                {
                                    if (item2.Serialized)
                                    {
                                        List<string> ListSerie = item2.NoSerie?.Split(',').ToList();

                                        List<string> ListIMEI2 = new List<string>();

                                        if(!string.IsNullOrEmpty(item2.IMEI2))
                                            ListIMEI2= item2.IMEI2.Split(',').ToList();

                                        List<ReceptionItemVM> RIVM = new List<ReceptionItemVM>();


                                        //var seriesItemsNoValid = ListSerie.Where(w => string.IsNullOrEmpty(w) || string.IsNullOrWhiteSpace(w)).ToList();
                                        //if (seriesItemsNoValid.Any())
                                        //{

                                        //    ListSerie.Remove("");
                                        //    ListSerie.Remove(string.Empty);

                                        //}

                                        var seriesItemsNoValid = ListSerie.Where(w => string.IsNullOrEmpty(w) || string.IsNullOrWhiteSpace(w)).ToList();
                                        if (seriesItemsNoValid.Any())
                                        {
                                            ListSerie.RemoveAll(a => string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a));
                                        }

                                        int index = 0;
                                        var ReceptionItemList = new List<ReceptionItem>();
                                        foreach (var noserie in ListSerie.AsParallel())
                                        {
                                            int LotItemId = NewWarehouseLot
                                                            .Warehouse_LotItem.Where(a =>
                                                                                        a.ExpireDate == item2.ExpireDate &&
                                                                                        !Used.Contains(a.Id))
                                                                                        .FirstOrDefault().Id;
                                           Used.Add(LotItemId);

                                            ReceptionItem NewReceptionItem = new ReceptionItem();
                                            if ( ListIMEI2.Count == 0)
                                            {
                                                item2.NoSerie = noserie;
                                            }
                                            else
                                            {
                                                item2.NoSerie = (noserie + "," + ListIMEI2[index]).Trim();
                                            }

                                            if(item2.NoSerie.Contains("."))
                                            item2.NoSerie = item2.NoSerie.Replace(".", "");

                                            NewReceptionItem.AddReceptionItem(item2, NewReception.Id, LotItemId, CurrentUserId); 
                                            NewReceptionItem.ToReceive = 1;
                                            NewReceptionItem.Delivered = 0;
                                            NewReceptionItem.ToDeliver = 1;
                                            NewReceptionItem.ReceivedInCurrentUnitOfMeasure = 1;
                                            NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                            string PathFiles = CurrentPathFiles + CurrentCompanyId + @"\Reception\" + NewReception.Folio + @"\";
                                            if (item2.File != null)
                                            {
                                                foreach (var file in item2.File)
                                                {
                                                    if (file != null && file.ContentLength > 0)
                                                    {
                                                        string fileName = Path.GetFileName(file.FileName);
                                                        string fullPath = Path.Combine(PathFiles, fileName);

                                                        if (!Directory.Exists(PathFiles))
                                                            Directory.CreateDirectory(PathFiles);

                                                        file.SaveAs(fullPath);

                                                        ReceptionFile newFile = new ReceptionFile
                                                        {
                                                            Created_User = CurrentUserId,
                                                            Created_Date = DateTime.Now,
                                                            Name = fileName,
                                                            Active = true,
                                                            Type = Reception_FilesType.Inspection
                                                        };

                                                        NewReceptionItem.ReceptionFile.Add(newFile);
                                                    }
                                                }
                                            }

                                            if (item2.FileQuality != null && item2.FileQuality.Any())
                                            {
                                                foreach (var file in item2.FileQuality)
                                                {
                                                    if (file != null && file.ContentLength > 0)
                                                    {
                                                        string fileName = Path.GetFileName(file.FileName);
                                                        string fullPath = Path.Combine(PathFiles, fileName);

                                                        if (!Directory.Exists(PathFiles))
                                                            Directory.CreateDirectory(PathFiles);

                                                        file.SaveAs(fullPath);

                                                        ReceptionFile newFile = new ReceptionFile
                                                        {
                                                            Created_User = CurrentUserId,
                                                            Created_Date = DateTime.Now,
                                                            Name = fileName,
                                                            Active = true,
                                                            Type = Reception_FilesType.Quality
                                                        };

                                                        NewReceptionItem.ReceptionFile.Add(newFile);
                                                    }
                                                }
                                            }

                                            if (item2.FileOrigin != null && item2.FileOrigin.Any())
                                            {
                                                foreach (var file in item2.FileOrigin)
                                                {
                                                    if (file != null && file.ContentLength > 0)
                                                    {
                                                        string fileName = Path.GetFileName(file.FileName);
                                                        string fullPath = Path.Combine(PathFiles, fileName);

                                                        if (!Directory.Exists(PathFiles))
                                                            Directory.CreateDirectory(PathFiles);

                                                        file.SaveAs(fullPath);

                                                        ReceptionFile newFile = new ReceptionFile
                                                        {
                                                            Created_User = CurrentUserId,
                                                            Created_Date = DateTime.Now,
                                                            Name = fileName,
                                                            Active = true,
                                                            Type = Reception_FilesType.Origin
                                                        };

                                                        NewReceptionItem.ReceptionFile.Add(newFile);
                                                    }
                                                }
                                            }

                                            ReceptionItemList.Add(NewReceptionItem);
                                            index++;
                                        }
                                        _ReceptionItemRepository.AddRange(ReceptionItemList);
                                    }
                                    else
                                    {
                                        int LotItemId = NewWarehouseLot
                                                        .Warehouse_LotItem.Where(a =>
                                                                                    a.ExpireDate == item2.ExpireDate &&
                                                                                    !Used.Contains(a.Id))
                                                                                    .FirstOrDefault().Id;
                                        Used.Add(LotItemId);

                                        ReceptionItem NewReceptionItem = new ReceptionItem(); 
                                        NewReceptionItem.AddReceptionItem(item2, NewReception.Id, LotItemId, CurrentUserId); 
                                        NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                        NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;
                                        string PathFiles = CurrentPathFiles + CurrentCompanyId + @"\Reception\" + NewReception.Folio + @"\";
                                        if (item2.File != null)
                                        {
                                            foreach (var file in item2.File)
                                            {
                                                if (file != null && file.ContentLength > 0)
                                                {
                                                    string fileName = Path.GetFileName(file.FileName);
                                                    string fullPath = Path.Combine(PathFiles, fileName);

                                                    if (!Directory.Exists(PathFiles))
                                                        Directory.CreateDirectory(PathFiles);

                                                    file.SaveAs(fullPath);

                                                    ReceptionFile newFile = new ReceptionFile
                                                    {
                                                        Created_User = CurrentUserId,
                                                        Created_Date = DateTime.Now,
                                                        Name = fileName,
                                                        Active = true,
                                                        Type = Reception_FilesType.Inspection
                                                    };

                                                    NewReceptionItem.ReceptionFile.Add(newFile);
                                                }
                                            }
                                        }

                                        if (item2.FileQuality != null && item2.FileQuality.Any())
                                        {
                                            foreach (var file in item2.FileQuality)
                                            {
                                                if (file != null && file.ContentLength > 0)
                                                {
                                                    string fileName = Path.GetFileName(file.FileName);
                                                    string fullPath = Path.Combine(PathFiles, fileName);

                                                    if (!Directory.Exists(PathFiles))
                                                        Directory.CreateDirectory(PathFiles);

                                                    file.SaveAs(fullPath);

                                                    ReceptionFile newFile = new ReceptionFile
                                                    {
                                                        Created_User = CurrentUserId,
                                                        Created_Date = DateTime.Now,
                                                        Name = fileName,
                                                        Active = true,
                                                        Type = Reception_FilesType.Quality
                                                    };

                                                    NewReceptionItem.ReceptionFile.Add(newFile);
                                                }
                                            }
                                        }

                                        if (item2.FileOrigin != null && item2.FileOrigin.Any())
                                        {
                                            foreach (var file in item2.FileOrigin)
                                            {
                                                if (file != null && file.ContentLength > 0)
                                                {
                                                    string fileName = Path.GetFileName(file.FileName);
                                                    string fullPath = Path.Combine(PathFiles, fileName);

                                                    if (!Directory.Exists(PathFiles))
                                                        Directory.CreateDirectory(PathFiles);

                                                    file.SaveAs(fullPath);

                                                    ReceptionFile newFile = new ReceptionFile
                                                    {
                                                        Created_User = CurrentUserId,
                                                        Created_Date = DateTime.Now,
                                                        Name = fileName,
                                                        Active = true,
                                                        Type = Reception_FilesType.Origin
                                                    };

                                                    NewReceptionItem.ReceptionFile.Add(newFile);
                                                }
                                            }
                                        }

                                        _ReceptionItemRepository.Add(NewReceptionItem);

                                    }

                                    var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId); 
                                    POItem.UpdateCurrentQuantityPOItem(item2.ReceivedInCurrentUnitOfMeasure.Value, CurrentUserId);
                                }

                                _unitOfWork.Commit();
                                #endregion

                                #region PurchaseOrder
                                var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                                if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                    PO.FinishPurchaseOrder(false, CurrentUserId);
                                else
                                    PO.FinishPurchaseOrder(true, CurrentUserId);

                                _unitOfWork.Commit();
                                #endregion

                                #region Article AverageCost

                                decimal NewAverageCost = CurrentAverageCost;
                                //if (PO.IntegratedCost == false)
                                //{
                                decimal UnitCost = NewWarehouseLot.UnitCost;
                                decimal AddQuantity = NewWarehouseLot.Warehouse_LotItem.Sum(a => a.Quantity);
                                var AverageCost = UnitCost * AddQuantity;

                                NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + AddQuantity + Reserved);

                                Article.AverageCost = NewAverageCost;


                                //}

                                #endregion

                                #region Warehouse_Historical
                                List<Warehouse_Historical> WH = new List<Warehouse_Historical>();
                                foreach (var item2 in NewWarehouseLot.Warehouse_LotItem)
                                {
                                    if (!Article.Lot && !Article.Serialized)
                                    {
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        decimal CurrentQuantity = item2.CurrentQuantity - ToReceive;
                                        decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                        NewHistorical.AddWarehouseHistorical(item2, 3, NewReception.Id, CurrentQuantity, ToReceive, true, CurrentUserId, NewReception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                        WH.Add(NewHistorical);
                                    }
                                    else
                                    {
                                        decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        NewHistorical.AddWarehouseHistorical(item2, 3, NewReception.Id, 0, item2.Quantity, true, CurrentUserId, NewReception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                        WH.Add(NewHistorical);
                                    }
                                }
                                _Warehouse_HistoricalRepository.AddRange(WH);
                                #endregion

                                FolioLotItem = _Warehouse_LotItemRepository.NextFolio();

                                _unitOfWork.Commit();
                            }
                            else
                            {
                                #region ReceptionItem and Update PurchaseOrderItem
                                var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                foreach (var item2 in Items)
                                {
                                    ReceptionItem NewReceptionItem = new ReceptionItem();
                                    NewReceptionItem.AddReceptionItem(item2, NewReception.Id, null, CurrentUserId);
                                    NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                    NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;

                                    _ReceptionItemRepository.Add(NewReceptionItem);

                                    var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId);
                                    POItem.UpdateCurrentQuantityPOItem(item2.ReceivedInCurrentUnitOfMeasure.Value, CurrentUserId);
                                    ///(item2.ToReceive.Value, CurrentUserId);

                                }
                                _unitOfWork.Commit();

                                #endregion

                                #region PurchaseOrder
                                var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                                if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                    PO.FinishPurchaseOrder(false, CurrentUserId);
                                else
                                    PO.FinishPurchaseOrder(true, CurrentUserId);

                                _unitOfWork.Commit();
                                #endregion
                            }
                            Article.OCCost = PO.PurchaseOrderItem.Where(w => w.Cat_ArticleId_FK == Article.Id).FirstOrDefault().UnitCost * NewReception.ExchangeRate;
                        }

                        if (Service)
                        {
                            var SaleItem = PO.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition.Sale.SaleItem.FirstOrDefault();
                            if (SaleItem != null)
                            {
                                var Requisition = PO.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition;
                                var Head = _PlanningHeadRepository.GetSingle(a => a.SaleItem.SA_SaleId_FK == SaleItem.SA_SaleId_FK);

                                if (Head == null)
                                {
                                    int Folio_Head = _PlanningHeadRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                                    Head = new PlanningHead();
                                    Head.AddPlanningHead(SaleItem, Folio_Head, CurrentCompanyId, CurrentUserId);
                                    _PlanningHeadRepository.Add(Head);

                                    _unitOfWork.Commit();
                                }

                                int Folio_DW = _DocumentWarehouseRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                DocumentWarehouse NewDW = new DocumentWarehouse()
                                {
                                    Cat_CompanyId_FK = CurrentCompanyId
                                    ,
                                    Folio = Folio_DW
                                    ,
                                    Sys_DocumentWarehouseStatusId_FK = 2
                                    ,
                                    Cat_LocationId_FK = Requisition.Cat_LocationId_FK
                                    ,
                                    Cat_DepartmentId_FK = Requisition.Cat_DepartmentId_FK
                                    ,
                                    WHS_WarehouseId_FK = PO.WHS_WarehouseId_FK.Value
                                    ,
                                    Pln_PlanningHeadId_FK = Head.Id
                                    ,
                                    Created_User = CurrentUserId
                                    ,
                                    Created_Date = DateTime.Now
                                    ,
                                    DocumentWarehouseItem = DWItems
                                };

                                _DocumentWarehouseRepository.Add(NewDW);
                            }

                            _unitOfWork.Commit();
                        }

                        #region Logistic
                        var PO_Log = _PurchaseOrderRepository.GetSingle(s => s.Id == vm.PurchaseOrderId);
                        if (PO_Log.Warehouse.Logistic != null)
                        {
                            if (PO_Log.Warehouse.Logistic.Value)
                            {
                                if (PO.Logistic.Count() != 0)
                                {
                                    PO.Logistic.FirstOrDefault();
                                    PO.Logistic.FirstOrDefault().Sys_StatusId_FK = 4;
                                    PO.Logistic.FirstOrDefault().Modified_Date = DateTime.Now;
                                    PO.Logistic.FirstOrDefault().Modified_User = CurrentUserId;
                                }
                            }
                        }
                        _PurchaseOrderRepository.Edit(PO_Log);
                        _unitOfWork.Commit();
                        #endregion


                        scope.Complete();

                        Completed = true;
                    }
                }
            }
            catch (Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            #region Try Policy
            if (vm.ArticleService) //Article= true|| service==false
            {
                try
                {
                    if (Completed)
                    {
                        decimal ReceptionTotal = _ReceptionItemRepository
                            .FindBy(a =>
                                a.RE_ReceptionId_FK == ReceptionId
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                            )
                            .Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.Reception.ExchangeRate);

                        if (ReceptionTotal > 0)
                        {
                            int ERPOperation = 120;
                            _IPolicyService.CreatePolicy(ERPOperation, ReceptionId, CurrentCompanyId);
                        }

                        return RedirectToAction("Detail", new { Id = ReceptionId });
                    }
                }
                catch { return RedirectToAction("Detail", new { Id = ReceptionId }); }
            }
            else
                return RedirectToAction("Detail", new { Id = ReceptionId });

            #endregion

            ViewBag.Action = "CreateS";
            ViewBag.Title = Resource.Reception + " " + Resource.PurchaseOrder + ": " + vm.PurchaseOrderFolio + " (" + (vm.ArticleService ? Resource.Article : Resource.Service) + ")";
            ViewBag.Pedimentos = Pedimentos;
            ViewBag.UM = _IComboBox.GetUnitOfMeasure(true);
            return View("CreateS", vm);
        }
        #endregion

        #region loadExcel 
        public ActionResult LoadExcel()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title =Resource.Reception+" "+ Resource.Excel;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoadExcel(HttpPostedFileBase Program )
        {
            ViewBag.ActionMenuUrl = "/Purchases/Receptions/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.Reception + " " + Resource.Excel;
            List<ReceptionVM> L_ReceptionVM = new List<ReceptionVM>();
            List<ReceptionExcelVM> ReceptionExcel = new List<ReceptionExcelVM>();
            bool Completed = false;
            int ReceptionId = 0;
            try
            {
                if (Program != null)
                {
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(Program.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
                    bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        ReceptionExcelVM RE = new ReceptionExcelVM();

                        RE.CodigoArticulo = row.ItemArray[4].ToString();
                        RE.OrdenCompra = row.ItemArray[30].ToString();
                        RE.NumeroSerie = row.ItemArray[29].ToString();
                        RE.Cantidad = row.ItemArray[9].ToString();
                        RE.Error = false;
                        if (RE.OrdenCompra != "")
                        {
                            if (_PurchaseOrderRepository.GetAll().Any(a => a.Folio + "" == RE.OrdenCompra))
                            {
                                var PO = _PurchaseOrderRepository.GetSingle(s => s.Folio + "" == RE.OrdenCompra);
                                decimal Quatity = 0;
                                decimal.TryParse(RE.Cantidad, out Quatity);
                                if (PO.PurchaseOrderItem.Any(a => a.Article.Code == RE.CodigoArticulo && a.ReceptionItem.Sum(s => s.ToReceive) != Quatity))
                                {
                                    L_ReceptionVM.Add(new ReceptionVM(PO, CompanySystemAlteration.ReceptionWithInvoice, CompanySystemAlteration.LotQuantity, RE));
                                }
                                else
                                    RE.Error = true;
                            }
                            else
                                RE.Error = true;
                        }
                        else
                            RE.Error = true;

                        ReceptionExcel.Add(RE);
                    }

                    foreach (var vm in L_ReceptionVM)
                    { 
                        var PO = _PurchaseOrderRepository.FindBy(a => a.Id == vm.PurchaseOrderId).FirstOrDefault(); 
                        
                        foreach (var item in vm.Item.Where(a => a.ToReceive != null))
                        {
                            item.ReceivedInCurrentUnitOfMeasure = decimal.Round(item.ToReceive.Value, 6);

                            var PO_item = PO.PurchaseOrderItem.Where(a => a.Id == item.PurchaseOrderItemId).FirstOrDefault();
                            if (PO_item != null && PO_item.UnitOfMeasureConversion != null)
                            {
                                decimal Um_Equivalente = _UnitOfMeasurementConversionRepository.GetEquivalentUMConversions(PO_item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, PO_item.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                                decimal? Recibe = item.ReceivedInCurrentUnitOfMeasure.Value * Um_Equivalente;

                                if (PO_item.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == PO_item.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)
                                    item.ToReceive = Recibe == null ? 0 : Recibe.Value;
                                else
                                {
                                    if (Recibe > 1)
                                        item.ToReceive = Recibe == null ? 0 : decimal.Round(Recibe.Value, 0);
                                    else
                                        item.ToReceive = Recibe == null ? 0 : Recibe.Value;
                                }
                                item.UnitCost /= Um_Equivalente;
                            }
                            else
                            {
                                item.ToReceive = decimal.Round(item.ToReceive.Value, 6);
                                item.UnitOfMeasureConversionId = _UnitOfMeasurementConversionRepository.GetUMConversions_Id(PO_item.Article.Cat_UnitOfMeasureId_FK, PO_item.Article.Cat_UnitOfMeasureId_FK);
                            }
                        }

                        using (TransactionScope scope = new TransactionScope())
                        {
                            int ReceptionFolio = _ReceptionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                            int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                            int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);

                            #region Reception
                            Reception NewReception = new Reception();
                            NewReception.AddReception(vm, CurrentCompanyId, ReceptionFolio, PO.IntegratedCost.Value, CurrentUserId);
                            _ReceptionRepository.Add(NewReception);
                            _unitOfWork.Commit();

                            //if (Pediment != null && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SingleUseImportRequest)
                            //{
                            //    Pediment.UsedPediment = true;
                            //    Pediment.Modified_User = CurrentUserId;
                            //    Pediment.DateFinish = DateTime.Now;
                            //    _PPInvoiceRepository.Edit(Pediment);
                            //    _unitOfWork.Commit();
                            //}

                            ReceptionId = NewReception.Id;
                            #endregion

                            ICollection<DocumentWarehouseItem> DWItems = new List<DocumentWarehouseItem>();
                            ICollection<DocumentWarehouseItem> DWItems_Service = new List<DocumentWarehouseItem>();
                            bool Service = false;
                            foreach (var item in vm.Item.Where(a => a.ToReceive != null && a.ToReceive > 0).GroupBy(a => a.ArticleId))
                            {
                                var Article = _ArticleRepository.GetSingle(a => a.Id == item.Key);
                                decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                    .FindBy(a =>
                                        a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                        && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    //&& a.Warehouse_Lot.IntegratedCost == true
                                    )
                                    .Select(a => a.CurrentQuantity)
                                    .DefaultIfEmpty(0)
                                    .Sum();

                                decimal Reserved = _Warehouse_ReservedRepository
                                    .FindBy(a =>
                                        a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    //&& a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                    )
                                    .Select(a => a.Quantity)
                                    .DefaultIfEmpty(0)
                                    .Sum();

                                decimal CurrentCalAverageCost = Article.AverageCost * (AllCurrentQuantity + Reserved);
                                decimal CurrentAverageCost = Article.AverageCost;



                                if (Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))///servicio
                                {
                                    decimal ToReceive = item.Where(a => a.ToReceive != null).Sum(a => a.ToReceive.Value);

                                    DocumentWarehouseItem NewDWI = new DocumentWarehouseItem()
                                    {
                                        Cat_ArticleId_FK = Article.Id
                                        ,
                                        Quantity = ToReceive
                                        ,
                                        Created_User = CurrentUserId
                                        ,
                                        Created_Date = DateTime.Now
                                    };

                                    var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                    #region WarehouseItem
                                    var WarehouseItem = _WarehouseItemRepository
                                        .GetSingle(a =>
                                            a.Cat_ArticleId_FK == Article.Id
                                            && a.WHS_WarehouseId_FK == PO.WHS_WarehouseId_FK
                                        );

                                    if (WarehouseItem == null)
                                    {
                                        WarehouseItem = new WarehouseItem();
                                        WarehouseItem.AddWarehouseItem(PO.WHS_WarehouseId_FK.Value, Article.Id, ToReceive, CurrentUserId);
                                        _WarehouseItemRepository.Add(WarehouseItem);
                                    }
                                    else
                                    {
                                        decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                    }

                                    _unitOfWork.Commit();
                                    #endregion

                                    #region Warehouse_Lot

                                    Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                    if (!Article.Lot && !Article.Serialized)
                                    {
                                        if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                                        {
                                            NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                            if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                            {
                                                var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                                LotItem.Warehouse_Lot.UnitCost = Items.FirstOrDefault().UnitCost;
                                                LotItem.Quantity += ToReceive;
                                                LotItem.CurrentQuantity += ToReceive;
                                            }
                                        }
                                        else
                                        {
                                            NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);
                                            _Warehouse_LotRepository.Add(NewWarehouseLot);
                                        }
                                    }
                                    else
                                    {
                                        bool IntegratedCost = PO.IntegratedCost.Value;

                                        if (Article.Lot)
                                            NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                                        else
                                            NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }

                                    _unitOfWork.Commit();
                                    #endregion

                                    ICollection<DocumentWarehouseItemLot> NewDWIL = new List<DocumentWarehouseItemLot>();
                                    foreach (var LotItems in NewWarehouseLot.Warehouse_LotItem)
                                    {
                                        NewDWIL.Add(new DocumentWarehouseItemLot()
                                        {
                                            DcW_DocumentWarehouseItemId_FK = NewDWI.Id
                                            ,
                                            WHS_WarehouseLotItemId_FK = LotItems.Id
                                            ,
                                            Quantity = ToReceive//LotItems.CurrentQuantity
                                            ,
                                            Created_User = CurrentUserId
                                            ,
                                            Created_Date = DateTime.Now
                                        });


                                        LotItems.CurrentQuantity = 0;
                                    }

                                    NewDWI.DocumentWarehouseItemLot = NewDWIL;
                                    DWItems.Add(NewDWI);
                                    /////////////-------------------------------------------------------------
                                    Service = true;
                                }

                                if (Article.Inventory)
                                {
                                    var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                    #region WarehouseItem
                                    var WarehouseItem = _WarehouseItemRepository
                                        .GetSingle(a =>
                                            a.Cat_ArticleId_FK == Article.Id
                                            && a.WHS_WarehouseId_FK == PO.WHS_WarehouseId_FK
                                        );

                                    decimal ToReceive = item.Where(a => a.ToReceive != null).Sum(a => a.ToReceive.Value);

                                    if (WarehouseItem == null)
                                    {
                                        WarehouseItem = new WarehouseItem();
                                        WarehouseItem.AddWarehouseItem(PO.WHS_WarehouseId_FK.Value, Article.Id, ToReceive, CurrentUserId);
                                        _WarehouseItemRepository.Add(WarehouseItem);
                                    }
                                    else
                                    {
                                        decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                    }

                                    _unitOfWork.Commit();
                                    #endregion

                                    #region Warehouse_Lot

                                    Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                    if (!Article.Lot && !Article.Serialized)
                                    {
                                        if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                                        {
                                            NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                            if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                            {
                                                var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                                LotItem.Warehouse_Lot.UnitCost = Items.FirstOrDefault().UnitCost;
                                                LotItem.Quantity += ToReceive;
                                                LotItem.CurrentQuantity += ToReceive;
                                            }
                                        }
                                        else
                                        {
                                            NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);


                                            _Warehouse_LotRepository.Add(NewWarehouseLot);
                                        }
                                    }
                                    else
                                    {
                                        bool IntegratedCost = PO.IntegratedCost.Value;

                                        if (Article.Lot)
                                            NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                                        else
                                            NewWarehouseLot.AddWarehouseLot(Items, PO.ImportType, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }

                                    #region Pallets
                                    if (vm.LotQuantity)
                                    {
                                        Warehouse_LotPallet warehouse_LotPallet = new Warehouse_LotPallet()
                                        {
                                            Cat_UnitOfMeasureId_FK = vm.Cat_UnitMeasurementId.Value,
                                            Quantity = vm.Quantity.Value,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId,
                                            Warehouse_LotId_FK = NewWarehouseLot.Id,
                                            Description = vm.PalletDescription
                                        };
                                        NewWarehouseLot.Warehouse_LotPallet = warehouse_LotPallet;
                                    }

                                    #endregion
                                    _unitOfWork.Commit();
                                    #endregion

                                    #region ReceptionItem and Update PurchaseOrderItem
                                    ICollection<int> Used = new List<int>();
                                    foreach (var item2 in Items)
                                    {
                                        int LotItemId = NewWarehouseLot.Warehouse_LotItem.Where(a => a.ExpireDate == item2.ExpireDate && !Used.Contains(a.Id)).FirstOrDefault().Id;
                                        Used.Add(LotItemId);

                                        ReceptionItem NewReceptionItem = new ReceptionItem();
                                        NewReceptionItem.AddReceptionItem(item2, NewReception.Id, LotItemId, CurrentUserId);

                                        NewReceptionItem.ToReceive = item2.ReceivedInCurrentUnitOfMeasure.Value;
                                        NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                        NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;

                                        _ReceptionItemRepository.Add(NewReceptionItem);

                                        var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId);
                                        //POItem.UpdateCurrentQuantityPOItem(item2.ToReceive.Value, CurrentUserId);
                                        POItem.UpdateCurrentQuantityPOItem(item2.ReceivedInCurrentUnitOfMeasure.Value, CurrentUserId);
                                    }

                                    _unitOfWork.Commit();
                                    #endregion

                                    #region PurchaseOrder
                                    var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                                    if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                        PO.FinishPurchaseOrder(false, CurrentUserId);
                                    else
                                        PO.FinishPurchaseOrder(true, CurrentUserId);

                                    _unitOfWork.Commit();
                                    #endregion

                                    #region Article AverageCost

                                    decimal NewAverageCost = CurrentAverageCost;
                                    //if (PO.IntegratedCost == false)
                                    //{
                                    decimal UnitCost = NewWarehouseLot.UnitCost;
                                    decimal AddQuantity = NewWarehouseLot.Warehouse_LotItem.Sum(a => a.Quantity);
                                    var AverageCost = UnitCost * AddQuantity;

                                    NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + AddQuantity + Reserved);

                                    Article.AverageCost = NewAverageCost;


                                    //}

                                    #endregion

                                    #region Warehouse_Historical
                                    foreach (var item2 in NewWarehouseLot.Warehouse_LotItem)
                                    {
                                        if (!Article.Lot && !Article.Serialized)
                                        {
                                            Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                            decimal CurrentQuantity = item2.CurrentQuantity - ToReceive;
                                            decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                            NewHistorical.AddWarehouseHistorical(item2, 3, NewReception.Id, CurrentQuantity, ToReceive, true, CurrentUserId, NewReception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                            _Warehouse_HistoricalRepository.Add(NewHistorical);
                                        }
                                        else
                                        {
                                            decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                            Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                            NewHistorical.AddWarehouseHistorical(item2, 3, NewReception.Id, 0, item2.Quantity, true, CurrentUserId, NewReception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                            _Warehouse_HistoricalRepository.Add(NewHistorical);
                                        }
                                    }
                                    #endregion

                                    //FolioLotItem = NewWarehouseLot.Warehouse_LotItem.Select(a => a.Folio).Max() + 1;
                                    FolioLotItem = _Warehouse_LotItemRepository.NextFolio();

                                    _unitOfWork.Commit();
                                }
                                else
                                {
                                    #region ReceptionItem and Update PurchaseOrderItem
                                    var Items = vm.Item.Where(a => a.ToReceive > 0 && a.ArticleId == item.Key);

                                    foreach (var item2 in Items)
                                    {
                                        ReceptionItem NewReceptionItem = new ReceptionItem();
                                        NewReceptionItem.AddReceptionItem(item2, NewReception.Id, null, CurrentUserId);
                                        NewReceptionItem.UnitOfMeasureConversionId_FK = item2.UnitOfMeasureConversionId;
                                        NewReceptionItem.ReceivedInCurrentUnitOfMeasure = item2.ToReceive;


                                        _ReceptionItemRepository.Add(NewReceptionItem);

                                        var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item2.PurchaseOrderItemId);
                                        POItem.UpdateCurrentQuantityPOItem(item2.ReceivedInCurrentUnitOfMeasure.Value, CurrentUserId);///(item2.ToReceive.Value, CurrentUserId);
                                    }
                                    _unitOfWork.Commit();

                                    #endregion

                                    #region PurchaseOrder
                                    var POItems = _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                                    if (POItems.Any(a => a.Completed == false || a.Completed == null))
                                        PO.FinishPurchaseOrder(false, CurrentUserId);
                                    else
                                        PO.FinishPurchaseOrder(true, CurrentUserId);

                                    _unitOfWork.Commit();
                                    #endregion
                                }
                                Article.OCCost = PO.PurchaseOrderItem.Where(w => w.Cat_ArticleId_FK == Article.Id).FirstOrDefault().UnitCost * NewReception.ExchangeRate;
                            }

                            if (Service)
                            {
                                var SaleItem = PO.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition.Sale.SaleItem.FirstOrDefault();
                                if (SaleItem != null)
                                {
                                    var Requisition = PO.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition;
                                    var Head = _PlanningHeadRepository.GetSingle(a => a.SaleItem.SA_SaleId_FK == SaleItem.SA_SaleId_FK);

                                    if (Head == null)
                                    {
                                        int Folio_Head = _PlanningHeadRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                                        Head = new PlanningHead();
                                        Head.AddPlanningHead(SaleItem, Folio_Head, CurrentCompanyId, CurrentUserId);
                                        _PlanningHeadRepository.Add(Head);

                                        _unitOfWork.Commit();
                                    }

                                    int Folio_DW = _DocumentWarehouseRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                    DocumentWarehouse NewDW = new DocumentWarehouse()
                                    {
                                        Cat_CompanyId_FK = CurrentCompanyId
                                        ,
                                        Folio = Folio_DW
                                        ,
                                        Sys_DocumentWarehouseStatusId_FK = 2
                                        ,
                                        Cat_LocationId_FK = Requisition.Cat_LocationId_FK
                                        ,
                                        Cat_DepartmentId_FK = Requisition.Cat_DepartmentId_FK
                                        ,
                                        WHS_WarehouseId_FK = PO.WHS_WarehouseId_FK.Value
                                        ,
                                        Pln_PlanningHeadId_FK = Head.Id
                                        ,
                                        Created_User = CurrentUserId
                                        ,
                                        Created_Date = DateTime.Now
                                        ,
                                        DocumentWarehouseItem = DWItems
                                    };

                                    _DocumentWarehouseRepository.Add(NewDW);
                                }

                                _unitOfWork.Commit();
                            }

                            scope.Complete();

                            Completed = true;
                        }
                    }
                }

                 

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(ReceptionExcel);
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult SaveCloseReception(int Reception)
        {
            try
            {
                var _Reception = _ReceptionRepository.FindBy(a => a.Id == Reception).FirstOrDefault();

                if (_Reception == null || _Reception.Closed)
                    return Json(0);

                using (TransactionScope scope = new TransactionScope())
                {
                    foreach (var item in _Reception.ReceptionItem.Where(a => a.WHS_WarehouseLotItemId_FK != null))
                    {
                        var Article = _ArticleRepository.GetSingle(a => a.Id == item.PurchaseOrderItem.Cat_ArticleId_FK);

                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                            .FindBy(a =>
                                a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                && a.Warehouse_Lot.IntegratedCost == true
                            )
                            .Select(a => a.CurrentQuantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        
                        decimal AddQuantity = item.ToReceive;
                        decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved;
                        decimal CurrentAverageCost = item.PurchaseOrderItem.Article.AverageCost * RealAllCurrentQuantity;

                        decimal UnitCost = item.Warehouse_LotItem.Warehouse_Lot.UnitCost;
                        
                        var AverageCost = UnitCost * AddQuantity;

                        decimal NewAverageCost = (AverageCost + CurrentAverageCost) / (RealAllCurrentQuantity + AddQuantity);

                        Article.AverageCost = NewAverageCost;

                        item.Warehouse_LotItem.Warehouse_Lot.WarehouseLotIntegratedCost(CurrentUserId);


                        //Update Children
                        LotChildren(item.Warehouse_LotItem);

                        _unitOfWork.Commit();
                    }

                    _Reception.CloseReception(CurrentUserId);

                    _unitOfWork.Commit();

                    scope.Complete();
                }

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetPossibleToCancel_Reception(int Id)
        {
            try
            {
                var data = _ReceptionRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (data == null)
                    return Json(0);

                if (data.Draft)
                    return Json(true); ;

                bool PossibleToCancel = true;
                List<ReceptionItem> receptionItems = new List<ReceptionItem>();
                if (data.PurchaseOrder.IsManifiesto)
                    receptionItems= data.ReceptionItem.Where(a => a.Hidden).ToList();
                else
                    receptionItems = data.ReceptionItem.ToList();
                

                foreach(var RItem in receptionItems)//data.ReceptionItem)
                {

                    if (RItem.PurchaseOrderItem.Article.Inventory)
                    {
                        var ChildLots = Helpers.Utilities.GetLotItemChildrens(RItem.Warehouse_LotItem, RItem.Reception.PurchaseOrder.WHS_WarehouseId_FK);
                        if (ChildLots != null)
                        {
                            if (RItem.ReceivedInCurrentUnitOfMeasure > ChildLots.Where(a => !a.Finished).Sum(a => a.CurrentQuantity))
                                PossibleToCancel = false;
                        }
                    }

                }

                return Json(PossibleToCancel);

               
            }
            catch 
            {
                return Json(0);
            }
        }

        
        [HttpPost]
        [Obsolete("__SaveCancelReception is deprecated, please use SaveCancelReception instead.", true)]
        public ActionResult __SaveCancelReception(int Id, string Observations)
        {
            bool PossibleToCancel = true;
            try
            {
                var dataReception = _ReceptionRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (dataReception == null)
                    return Json(0);



                
                List<ReceptionItem> receptionItems = new List<ReceptionItem>();
                if (dataReception.PurchaseOrder.IsManifiesto)
                    receptionItems = dataReception.ReceptionItem.Where(a => a.Hidden).ToList();
                else
                    receptionItems = dataReception.ReceptionItem.ToList();


                foreach (var RItem in receptionItems.AsParallel())//data.ReceptionItem)
                {

                    if (RItem.PurchaseOrderItem.Article.Inventory)
                    {
                        var ChildLots = Helpers.Utilities.GetLotItemChildrens(RItem.Warehouse_LotItem, RItem.Reception.PurchaseOrder.WHS_WarehouseId_FK);
                        if (ChildLots != null)
                        {
                            if (RItem.ReceivedInCurrentUnitOfMeasure > ChildLots.Where(a => !a.Finished).Sum(a => a.CurrentQuantity))
                                PossibleToCancel = false;
                        }
                    }

                }
                if (!PossibleToCancel)
                    return Json(false);
                int timeOut = 3;

                if (User.IsInRole("Admin"))
                    timeOut = 0;

                TransactionOptions options = new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    Timeout = new TimeSpan(0, timeOut, 0)
                };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, options))
                {
                    dataReception.Cancel = true;
                    dataReception.Modified_Date = DateTime.Now;
                    dataReception.Modified_User = CurrentUserId;

                    _ReceptionRepository.Edit(dataReception);

                    if (_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SingleUseImportRequest)
                    {
                        if (dataReception.PPInvoice != null)
                        {
                            if (dataReception.PPInvoice.UsedPediment == true)
                            {
                                dataReception.PPInvoice.Modified_User = CurrentUserId;
                                dataReception.PPInvoice.DateFinish = null;
                                dataReception.PPInvoice.UsedPediment = false;
                                _PPInvoiceRepository.Edit(dataReception.PPInvoice);
                            }
                        }
                    }


                    List<ReceptionItem> receptionItemsToCancel = new List<ReceptionItem>();
                    if (dataReception.PurchaseOrder.IsManifiesto)
                        receptionItemsToCancel = dataReception.ReceptionItem.Where(a => a.Hidden).ToList();
                    else
                        receptionItemsToCancel = dataReception.ReceptionItem.ToList();

                    List<string> Noserielist = receptionItemsToCancel.Where(a=>a.PurchaseOrderItem.Article.Serialized && 
                                                                                !string.IsNullOrEmpty(a.NoSerialized) && 
                                                                                !string.IsNullOrWhiteSpace(a.NoSerialized)
                                                                                ).Select(s => s.NoSerialized)
                                                                                .ToList();

                    foreach (var item in receptionItemsToCancel.AsParallel())
                    {

                        #region ReturnRecepcionItem_updatePOItem


                        #region ChildLots
                        if (item.PurchaseOrderItem.Article.Inventory)
                        {
                            var ChildLots = Helpers.Utilities.GetLotItemChildrens(item.Warehouse_LotItem, item.Reception.PurchaseOrder.WHS_WarehouseId_FK);
                            if (ChildLots != null)
                            {

                                foreach (var childLot in ChildLots.Where(a => !a.Finished).AsParallel())
                                {
                                    childLot.Finished = true;
                                    childLot.NoSerie = "";
                                    childLot.CurrentQuantity = 0;
                                    childLot.Modified_Date = DateTime.Now;
                                    childLot.Modified_User = CurrentUserId;
                                    if (childLot.Warehouse_Ubication != null)
                                        childLot.Warehouse_Ubication.In_use = false;
                                    //_Warehouse_LotItemRepository.Edit(childLot);
                                }
                            }
                        }
                        #endregion

                        //item.Warehouse_LotItem.CurrentQuantity -= item.ReceivedInCurrentUnitOfMeasure.Value;

                        //if (item.Warehouse_LotItem.CurrentQuantity <= 0)
                        //    item.Warehouse_LotItem.Finished = true;

                        item.Observations += " " + Resource.CancellationComments + ": " + Observations;
                        item.Modified_Date = DateTime.Now;
                        item.Modified_User = CurrentUserId;
                        decimal NewQuantityWHSI = 0;
                        _ReceptionItemRepository.Edit(item);
                        if (item.PurchaseOrderItem.Article.Inventory)
                        {
                            _Warehouse_LotItemRepository.Edit(item.Warehouse_LotItem);

                            #region WarehouseItem
                            NewQuantityWHSI = item.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity - item.ReceivedInCurrentUnitOfMeasure.Value;//item.ToReceive;

                            item.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantityWHSI, CurrentUserId);

                            _WarehouseItemRepository.Edit(item.Warehouse_LotItem.Warehouse_Lot.WarehouseItem);
                        }
                        _unitOfWork.Commit();
                        #endregion



                        var POItem = _PurchaseOrderItemRepository.GetSingle(a => a.Id == item.PO_PurchaseOrderItemId_FK);


                        POItem.CurrentQuantity += item.ToReceive;

                        if (POItem.CurrentQuantity == 0)
                            POItem.Completed = true;
                        else
                            POItem.Completed = false;

                        POItem.Modified_User = CurrentUserId;
                        POItem.Modified_Date = DateTime.Now;
                        _PurchaseOrderItemRepository.Edit(POItem);



                        #endregion

                        #region AverageCostoCalculation
                        
                        var Article = _ArticleRepository.GetSingle(a => a.Id == item.PurchaseOrderItem.Cat_ArticleId_FK);
                        var AllCurrentQuantity = _Warehouse_LotItemRepository
                            .FindBy(a =>
                                a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                            && a.Warehouse_Lot.IntegratedCost == true)
                        .Select(a => a.CurrentQuantity)
                        .DefaultIfEmpty(0)
                        .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        decimal CurrentCalAverageCost = Article.AverageCost * (AllCurrentQuantity + Reserved);
                        decimal CurrentAverageCost = Article.AverageCost;
                        #endregion
                        if (item.PurchaseOrderItem.Article.Inventory)
                        {
                            #region Article AverageCost

                            //decimal NewAverageCost = CurrentAverageCost;

                            decimal NewAverageCost = (((AllCurrentQuantity + item.ReceivedInCurrentUnitOfMeasure.Value) * Article.AverageCost) - (item.ReceivedInCurrentUnitOfMeasure.Value * item.Warehouse_LotItem.Warehouse_Lot.UnitCost)) / (AllCurrentQuantity == 0 ? 1 : AllCurrentQuantity);
                            NewAverageCost = (NewAverageCost < 0 ? 0 : NewAverageCost);
                            Article.AverageCost = NewAverageCost; 

                            #endregion

                            #region Warehouse_Historical

                            if (item.PurchaseOrderItem.Article.Lot && !item.PurchaseOrderItem.Article.Serialized)
                            {
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                decimal CurrentQuantity = NewQuantityWHSI + item.ReceivedInCurrentUnitOfMeasure.Value;///ToReceive;// item2.CurrentQuantity - ToReceive;
                                decimal GeneralCurrentQuantity = item.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity + item.ReceivedInCurrentUnitOfMeasure.Value; //item.ToReceive;// item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                NewHistorical.AddWarehouseHistorical(item.Warehouse_LotItem, 3, item.RE_ReceptionId_FK, CurrentQuantity, item.ReceivedInCurrentUnitOfMeasure.Value, false, CurrentUserId, item.Reception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                _Warehouse_HistoricalRepository.Add(NewHistorical);
                            }
                            else
                            {
                                decimal GeneralCurrentQuantity = item.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity + item.ReceivedInCurrentUnitOfMeasure.Value; //item.ToReceive;//y item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                NewHistorical.AddWarehouseHistorical(item.Warehouse_LotItem, 3, item.RE_ReceptionId_FK, item.Warehouse_LotItem.CurrentQuantity, item.ReceivedInCurrentUnitOfMeasure.Value, false, CurrentUserId, item.Reception.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                _Warehouse_HistoricalRepository.Add(NewHistorical);
                            }

                            #endregion
                        }

                        //_unitOfWork.Commit();
                    }

                    if(Noserielist!=null && Noserielist.Count > 0)
                    {
                        foreach (var wi in _Warehouse_LotItemRepository.GetAll().Where(w => Noserielist.Contains(w.NoSerie)))
                        {
                            wi.NoSerie = "";
                        }
                    }
                    

                    #region PurchaseOrder
                    var POItems = dataReception.PurchaseOrder.PurchaseOrderItem;// _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                    if (POItems.Any(a => a.Completed == false || a.Completed == null))
                        dataReception.PurchaseOrder.FinishPurchaseOrder(false, CurrentUserId);
                    else
                        dataReception.PurchaseOrder.FinishPurchaseOrder(true, CurrentUserId);

                    _PurchaseOrderRepository.Edit(dataReception.PurchaseOrder);
                    _unitOfWork.Commit();
                    #endregion

                   
                    scope.Complete();
                }

                //Se crea poliza de cancelacion Recepcion
                _IPolicyService.CreatePolicy(122, Id, CurrentCompanyId);

            }
            catch (Exception e)
            {

                return Json(0);
            }

            return Json(true);
        }

        [HttpPost]
        public ActionResult SaveCancelReception(int Id, string Observations)
        {
            bool succesOperation = false;
            try
            {
                var dataReception = _ReceptionRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (dataReception == null)
                    goto _return;


                if (dataReception.Draft)
                {
                    dataReception.Cancel = true;
                    dataReception.Modified_Date = DateTime.Now;
                    dataReception.Modified_User = CurrentUserId;
                    dataReception.Comments += string.Format("C: {0}", Observations);
                    _ReceptionRepository.Edit(dataReception);
                    _unitOfWork.Commit();
                    succesOperation = true;
                    goto _return;
                }

                 
                int WarehouseId = dataReception.PurchaseOrder.WHS_WarehouseId_FK.Value;

                List<ReceptionItem> receptionItems = new List<ReceptionItem>();
                if (dataReception.PurchaseOrder.IsManifiesto)
                    receptionItems = dataReception.ReceptionItem.Where(a => a.Hidden).ToList();
                else
                    receptionItems = dataReception.ReceptionItem.ToList();

                List<Warehouse_LotItem> ChildrenLots = new List<Warehouse_LotItem>();
                foreach (var RItem in receptionItems.Where(a => a.PurchaseOrderItem.Article.Inventory).AsParallel())//data.ReceptionItem)
                {
                    var ChildLots = Helpers.Utilities.GetLotItemChildrens(RItem.Warehouse_LotItem, RItem.Reception.PurchaseOrder.WHS_WarehouseId_FK);
                     if (ChildLots == null)
                        goto _return;

                    if (RItem.ReceivedInCurrentUnitOfMeasure > ChildLots.Where(a => !a.Finished).Sum(a => a.CurrentQuantity))
                        goto _return;

                    ChildrenLots.AddRange(ChildLots);  
                }
               
                int timeOut = 2;

                if (User.IsInRole("Admin"))
                    timeOut = 5;

                TransactionOptions options = new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    Timeout = new TimeSpan(0, timeOut, 0)
                };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    dataReception.Cancel = true;
                    dataReception.Modified_Date = DateTime.Now;
                    dataReception.Modified_User = CurrentUserId;
                    dataReception.Comments += string.Format("C: {0}", Observations);
                    _ReceptionRepository.Edit(dataReception);


                    if (dataReception.PPInvoice != null)
                    {
                        if (dataReception.PPInvoice.UsedPediment == true && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SingleUseImportRequest)
                        {
                            dataReception.PPInvoice.Modified_User = CurrentUserId;
                            dataReception.PPInvoice.DateFinish = null;
                            dataReception.PPInvoice.UsedPediment = false;
                            _PPInvoiceRepository.Edit(dataReception.PPInvoice);
                        }
                    }
                    


                    List<ReceptionItem> receptionItemsToCancel = new List<ReceptionItem>();
                    if (dataReception.PurchaseOrder.IsManifiesto)
                        receptionItemsToCancel = dataReception.ReceptionItem.Where(a => a.Hidden).ToList();
                    else
                        receptionItemsToCancel = dataReception.ReceptionItem.ToList();

                    List<string> Noserielist = receptionItemsToCancel.Where(a => a.PurchaseOrderItem.Article.Serialized &&
                                                                                !string.IsNullOrEmpty(a.NoSerialized) &&
                                                                                !string.IsNullOrWhiteSpace(a.NoSerialized)
                                                                                ).Select(s => s.NoSerialized)
                                                                                .ToList();

                    var groupItemsReception = receptionItemsToCancel.GroupBy(a =>new { a.PurchaseOrderItem.Cat_ArticleId_FK , a.PO_PurchaseOrderItemId_FK });
                    foreach (var itemByGroup in groupItemsReception)
                    {
                       var ReceptionItemToCancel= receptionItemsToCancel.Where(a => a.PurchaseOrderItem.Cat_ArticleId_FK == itemByGroup.Key.Cat_ArticleId_FK && a.PO_PurchaseOrderItemId_FK==itemByGroup.Key.PO_PurchaseOrderItemId_FK);

                        var ItemData = _ArticleRepository.GetSingle(a => a.Id == itemByGroup.Key.Cat_ArticleId_FK);
                        decimal ReceivedInCurrentUnitOfMeasure = ReceptionItemToCancel.Sum(a => a.ReceivedInCurrentUnitOfMeasure.Value);
                        var _ChildrenLots = ChildrenLots.Where(a => a.Finished == false && a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == itemByGroup.Key.Cat_ArticleId_FK);

                         var POItem= _PurchaseOrderItemRepository.GetSingle(a => a.Id == itemByGroup.Key.PO_PurchaseOrderItemId_FK);

                        POItem.CurrentQuantity += ReceptionItemToCancel.Sum(a => a.ToReceive);//ReceivedInCurrentUnitOfMeasure;

                        if (POItem.CurrentQuantity <= 0)
                            POItem.Completed = true;
                        else
                            POItem.Completed = false;

                        POItem.Modified_User = CurrentUserId;
                        POItem.Modified_Date = DateTime.Now;
                        _PurchaseOrderItemRepository.Edit(POItem);

                        #region ChildLots
                        if (ItemData.Inventory)
                        {
                            IEnumerable<int> lotIds = _ChildrenLots.Select(a => a.Id);

                            string SqlQueryLotUpdate = string.Format("UPDATE Tb_WHS_Warehouse_LotItem SET Finished=1, NoSerie='',CurrentQuantity=0,Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN({0})", string.Join(", ", lotIds));
                            Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        { "UserId", CurrentUserId },
                                    };

                            int lotsAfected = _Warehouse_LotItemRepository.ExecuteSqlCommand(SqlQueryLotUpdate, Parameters);

                            if (_ChildrenLots.Any(a => a.Warehouse_UbicationId_FK != null))
                            {
                                IEnumerable<int> Ubications = _ChildrenLots.Where(a => a.Warehouse_UbicationId_FK != null).Select(a => a.Warehouse_UbicationId_FK.Value);
                                if (Ubications.Count() > 0)
                                {
                                    var UbicationsData = _Warehouse_UbicationRepository.FindBy(a => Ubications.Contains(a.Id)).ToList();

                                    if (UbicationsData != null)
                                    {
                                        foreach (var ubication in UbicationsData)
                                        {
                                            ubication.In_use = false;
                                            ubication.Modified_Date = DateTime.Now;
                                            ubication.Modified_User = CurrentUserId;
                                            _Warehouse_UbicationRepository.Edit(ubication);
                                        }
                                    }

                                }
                            }
                        }
                        #endregion


                        decimal NewQuantityWHSI = 0;


                        if (ItemData.Inventory)
                        {
                           var WHSItem= _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == WarehouseId && a.Cat_ArticleId_FK == itemByGroup.Key.Cat_ArticleId_FK)
                                                    .FirstOrDefault();
                            NewQuantityWHSI=WHSItem.Quantity - ReceptionItemToCancel.Sum(a => a.ReceivedInCurrentUnitOfMeasure.Value);
                            WHSItem.ChangeQuantityWarehouseItem(NewQuantityWHSI, CurrentUserId);
                            _WarehouseItemRepository.Edit(WHSItem);


                        }
                        _unitOfWork.Commit();
                        #region AverageCostoCalculation
                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                                       .FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemData.Id &&
                                                                   a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Warehouse_Lot.IntegratedCost == true)
                                                       .Select(a => a.CurrentQuantity)
                                                       .DefaultIfEmpty(0)
                                                       .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                                            .FindBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemData.Id &&
                                                        a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true)
                                            .Select(a => a.Quantity)
                                            .DefaultIfEmpty(0)
                                            .Sum();

                        decimal CurrentCalAverageCost = ItemData.AverageCost * (AllCurrentQuantity + Reserved);
                        decimal CurrentAverageCost = ItemData.AverageCost;
                        #endregion

                        if (ItemData.Inventory)
                        {
                            #region Article AverageCost

                            //decimal NewAverageCost = CurrentAverageCost;
                            
                            decimal UniCostLot = ReceptionItemToCancel.Select(a => a.Warehouse_LotItem.Warehouse_Lot.UnitCost).FirstOrDefault();
                            decimal NewAverageCost = (((AllCurrentQuantity + ReceivedInCurrentUnitOfMeasure) * ItemData.AverageCost) - (ReceivedInCurrentUnitOfMeasure * UniCostLot)) / (AllCurrentQuantity == 0 ? 1 : AllCurrentQuantity);
                            NewAverageCost = (NewAverageCost < 0 ? 0 : NewAverageCost);
                            ItemData.AverageCost = NewAverageCost;

                            _ArticleRepository.Edit(ItemData);

                            #endregion

                            #region Warehouse_Historical

                            decimal WarehouseItemQuantity= _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == WarehouseId && a.Cat_ArticleId_FK == itemByGroup.Key.Cat_ArticleId_FK)
                                                    .Select(a=>a.Quantity)
                                                    .DefaultIfEmpty(0)
                                                    .FirstOrDefault();

                            List<Warehouse_Historical> lstHistoricalLots = new List<Warehouse_Historical>();
                            decimal  _GeneralCurrentQuantity = WarehouseItemQuantity + ReceivedInCurrentUnitOfMeasure;




                            decimal _NewQuantityWHSI = NewQuantityWHSI;
                            foreach (var lotItem in _ChildrenLots)
                            {
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();

                             

                                //decimal _ReceivedInCurrentUnitOfMeasure= ReceptionItemToCancel.Where(a => a.WHS_WarehouseLotItemId_FK == lotItem.Id)
                                var OriginalLot = Helpers.Utilities.GetLotItemParent(lotItem);

                                decimal _ReceivedInCurrentUnitOfMeasure= ReceptionItemToCancel.Where(a => a.WHS_WarehouseLotItemId_FK == OriginalLot.Id)
                                                                                          .Select(a => a.ReceivedInCurrentUnitOfMeasure)
                                                                                          .FirstOrDefault().Value;
                                

                              decimal  _CurrentQuantity = _NewQuantityWHSI + _ReceivedInCurrentUnitOfMeasure;

                                if(ItemData.Lot && !ItemData.Serialized)
                                {
                                    NewHistorical.AddWarehouseHistorical(lotItem,
                                                                  (int)Enum_Sys_HistoricalTypeMovement.Recepcion,
                                                                  dataReception.Id,
                                                                  _ReceivedInCurrentUnitOfMeasure,
                                                                  _ReceivedInCurrentUnitOfMeasure,
                                                                  false,
                                                                  CurrentUserId,
                                                                  dataReception.Folio,
                                                                  _GeneralCurrentQuantity,
                                                                  CurrentAverageCost,
                                                                  NewAverageCost);
                                }
                                else
                                {
                                    NewHistorical.AddWarehouseHistorical(lotItem,
                                                                        (int)Enum_Sys_HistoricalTypeMovement.Recepcion,
                                                                        dataReception.Id,
                                                                        1,
                                                                        _ReceivedInCurrentUnitOfMeasure,
                                                                        false,
                                                                        CurrentUserId,
                                                                        dataReception.Folio,
                                                                        _GeneralCurrentQuantity,
                                                                        CurrentAverageCost,
                                                                        NewAverageCost,
                                                                        lotItem.NoSerie
                                                                        );
                                }
                                _GeneralCurrentQuantity--;
                                _NewQuantityWHSI--;
                                lstHistoricalLots.Add(NewHistorical);
                            }

                            if (lstHistoricalLots.Count() > 0)
                            {
                                _Warehouse_HistoricalRepository.AddRange(lstHistoricalLots);

                            }
                        }
                            #endregion
                        }

                    var SeriesToupdate = _Warehouse_LotItemRepository.FindBy(a => Noserielist.Contains(a.NoSerie))
                                                        .Select(a=>a.Id)
                                                        .ToList();

                    if (SeriesToupdate.Count > 0)
                    {
                        string SqlQueryLotUpdate = string.Format("UPDATE Tb_WHS_Warehouse_LotItem SET NoSerie='', Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", SeriesToupdate));
                        Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        { "UserId", CurrentUserId },
                                    };

                        int lotsAfected = _Warehouse_LotItemRepository.ExecuteSqlCommand(SqlQueryLotUpdate, Parameters);
                    }
                                                


                    #region PurchaseOrder
                    var POItems = dataReception.PurchaseOrder.PurchaseOrderItem;// _PurchaseOrderItemRepository.FindBy(a => a.PO_PurchaseOrderId_FK == PO.Id);
                    if (POItems.Any(a => a.Completed != true))
                        dataReception.PurchaseOrder.FinishPurchaseOrder(false, CurrentUserId);
                    else
                        dataReception.PurchaseOrder.FinishPurchaseOrder(true, CurrentUserId);

                    _PurchaseOrderRepository.Edit(dataReception.PurchaseOrder);
                    _unitOfWork.Commit();
                    #endregion

                    succesOperation = true;
                    scope.Complete();
                }

                //Se crea poliza de cancelacion Recepcion
                _IPolicyService.CreatePolicy(122, Id, CurrentCompanyId);

            }
            catch (Exception e)
            {

                goto _return;
            }

            _return:
            return Json(succesOperation);
        }
        public ActionResult DeleteFile(int ReceptionId, Reception_FilesType Type)
        {
            List<string> result = new List<string>();
            try
            {
                // Obtener la recepción y el archivo que se va a "eliminar"
                ReceptionItem Re = _ReceptionItemRepository.GetSingle(s => s.Id == ReceptionId, i => i.ReceptionFile, i => i.Reception);
                ReceptionFile fileToDelete = Re.ReceptionFile.FirstOrDefault(rf => rf.Type == Type && rf.Active);

                if (fileToDelete != null)
                {
                    // Marcar el archivo como inactivo en lugar de eliminarlo
                    //fileToDelete.IsDeleted = true;

                    fileToDelete.Modified_User = CurrentUserId;
                    fileToDelete.Modified_Date = DateTime.Now;
                    fileToDelete.Active = false;
                    Re.ReceptionFile.Add(fileToDelete);

                    _unitOfWork.Commit();

                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
            catch (Exception ex)
            {
                result.Add($"Error: {ex.Message}");
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }

        }


        public ActionResult UploadFile(Reception_FilesType Type)
        {
            List<string> result = new List<string>();

            try
            { 
                int ReceptionId = Convert.ToInt32(Request.Form["ReceptionId"]);
                ReceptionItem Re = _ReceptionItemRepository.GetSingle(s => s.Id == ReceptionId,i=> i.ReceptionFile, i => i.Reception);
                
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i]; 

                    if (file != null)
                    {
                        System.IO.Stream fileStream = file.InputStream;
                        string fileName = file.FileName;
                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\Reception\" + Re.Reception.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        file.SaveAs(FileDirect + fileName);

                        var reFiles = Re.ReceptionFile
                                        .Where(a => a.Type == Type && a.Active)
                                        .ToList();

                        if (reFiles.Any())
                        {
                            foreach (var reFile in reFiles)
                            {
                                reFile.Active = false;
                                reFile.Modified_Date = DateTime.Now;
                                reFile.Modified_User = CurrentUserId;

                                _ReceptionFileRepository.Edit(reFile);
                            }
                        }


                        ReceptionFile NewFiles = new ReceptionFile
                        {
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,
                            Name = fileName,
                            Active = true
                        };
                        NewFiles.Type = Type;
                        Re.ReceptionFile.Add(NewFiles);

                        _unitOfWork.Commit();
                    }

                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
            catch
            { 
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult GetExcelReceptionsMaterial(DateTime DateStart, DateTime DateEnd, int? ProviderId, int Received, int? FolioOC)
        {
            var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
            ICollection<ReceptionVM> Result = new List<ReceptionVM>();
            try
            {
                List<PurchaseOrder> PurchaseOrders = null;

                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.ReadyToReceived, typeof(string));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Type, typeof(string));
                DT.Columns.Add(Resource.OnTime, typeof(string));
                DT.Columns.Add(Resource.Invoice, typeof(string));
                DT.Columns.Add(Resource.Invoice + " " + Resource.Complement, typeof(string));
                DT.Columns.Add(Resource.PurchaseOrder, typeof(string));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.RequiredDate, typeof(DateTime));
                DT.Columns.Add(Resource.Requisitions, typeof(string));
                DT.Columns.Add(Resource.Group, typeof(string));
                DT.Columns.Add(Resource.User + " " + Resource.Requisition, typeof(string));
                DT.Columns.Add(Resource.Provider, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));


                if (FolioOC != null)
                {
                    PurchaseOrders = _PurchaseOrderRepository.FindBy(a => a.Folio == FolioOC && a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Received != true &&
                                                                   a.Sys_PurchaseStatusId_FK == 24).AsNoTracking().ToList();
                }
                else
                {

                    PurchaseOrders = _PurchaseOrderRepository.FindBy(a =>
                                                                   a.RequiredDate >= DateStart &&
                                                                   a.RequiredDate < DbFunctions.AddDays(DateEnd, 1) &&
                                                                   a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Received != true &&
                                                                   a.Sys_PurchaseStatusId_FK == 24 &&
                                                                   a.ArticleService &&
                                                                   (ProviderId == null || a.Cat_ProviderId_FK == ProviderId) &&
                                                                   (users == null || a.Quotation.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                                                               ).AsNoTracking()
                                                               .ToList();
                }


                var ReceptionWithInvoice = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration.ReceptionWithInvoice;

                foreach (var item in PurchaseOrders)
                {
                    var DataVM = new ReceptionVM(item, ReceptionWithInvoice);

                    Result.GroupBy(a => a.Provider);

                    if (Received == 1)
                        Result = Result.Where(w => w.Invoice == true && w.InvoiceC == true && w.Received == null).ToList();




                    DT.Rows.Add(
                        DataVM.Invoice && DataVM.InvoiceC ? "En espera" : " ",
                        DataVM.Received == null ? Resource.WithoutReception :
                        (DataVM.Received == false ? Resource.PartialReception : ""),
                        DataVM.IsEntryNote ? Resource.EntryOrder : Resource.Purchase,
                        DataVM.OnTime ? "✓" : "✗",
                        DataVM.Invoice ? "Si" : "No",
                        DataVM.InvoiceC ? "Si" : "No",
                        DataVM.PurchaseOrderFolio,
                        DataVM.DatePurchaseOrder,
                        DataVM.PurchaseOrderRequiredDate,
                        DataVM.Requisitions,
                        DataVM.GroupPurchaseOrder,
                        DataVM.userRequisitionCreated,
                        DataVM.Provider,
                        DataVM.Warehouse
                        );
                }

                string FileName = string.Format("{0}", Resource.Reception + " " + Resource.Material);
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


        public ActionResult GetExcelReceptionsForArticle(DateTime DateStart, DateTime DateEnd, int? Provider, int? Article)
        {
            ICollection<ReceptionForArticleVM> Result = new List<ReceptionForArticleVM>();
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Reception, typeof(string));
                DT.Columns.Add(Resource.PurchaseOrder, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.PurchaseOrder), typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.RequiredDate, Resource.PurchaseOrder), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Reception), typeof(string));
                DT.Columns.Add(Resource.Provider, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.PurchaseOrder), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.Reception), typeof(decimal));
                DT.Columns.Add(Resource.Lot, typeof(decimal));
                DT.Columns.Add(Resource.Id, typeof(decimal));

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _ReceptionItemRepository.GetReceptionItems(DateStart, DateEnd, CurrentCompanyId, Provider, Article, users))
                {
                    var DataVM = new ReceptionForArticleVM(item);


                    DT.Rows.Add(
                        DataVM.Reception,
                        DataVM.PurchaseOrder,
                        DataVM.Date_PO,
                        DataVM.Date_PO_Required,
                        DataVM.Date_Reception,
                        DataVM.Provider,
                        DataVM.Article,
                        DataVM.Quantity_PO,
                        DataVM.Quantity_RE,
                        DataVM.Lot,
                        DataVM.LotItemFolio
                        );

                }


                string FileName = string.Format("{0}", Resource.Receptions + " " + Resource.For + " " + Resource.Article);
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

        #region Private

        private int CreatePolicy(int ReceptionId, PurchaseOrder PO)
        {
            try
            {
                /*
                 *  Se envía todo el proceso al servicio de pólizas
                 */
                return _IPolicyService.CreatePolicy(120, ReceptionId, CurrentCompanyId);


                //var Reception = _ReceptionRepository.GetSingle(a => a.Id == ReceptionId);
                //var monto = _ReceptionItemRepository
                //    .FindBy(a => 
                //        a.RE_ReceptionId_FK == ReceptionId
                //        && a.PurchaseOrderItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                //    )
                //    .Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.PurchaseOrderItem.PurchaseOrder.Quotation.Currency.ExchangeRate) ?? 0;

                //decimal importe = Convert.ToDecimal(monto);
                //var cuentaProvedorId = PO.Provider.Cat_AccountId_FK;
                //var cuentaProvedor = string.Format("{0}{1}{2}{3}"
                //    ,PO.Provider.Account.Position1
                //    ,PO.Provider.Account.Position2
                //    ,PO.Provider.Account.Position3
                //    ,PO.Provider.Account.Position4
                //    );
                //var cuentaAlmacenId = PO.Warehouse.Cat_AccountId_FK;
                //var cuentaAlmacen = string.Format("{0}{1}{2}{3}"
                //    ,PO.Warehouse.Account.Position1
                //    ,PO.Warehouse.Account.Position2
                //    ,PO.Warehouse.Account.Position3
                //    ,PO.Warehouse.Account.Position4
                //    );

                //string concept = "Recepción material OC" + PO.Folio.ToString();
                //concept += " REC: " + Reception.Folio.ToString() + " PROV: " + PO.Provider.Name;
                //concept += " ALM: " + PO.Warehouse.Name;

                //_IPolicyService.ERPOperation(120);
                //_IPolicyService.ReferenceId(ReceptionId);
                //_IPolicyService.Company(CurrentCompanyId);
                //_IPolicyService.ChargeAccount(cuentaAlmacen);
                //_IPolicyService.SubscriptionAccount(cuentaProvedor);
                //_IPolicyService.Ammount(monto);
                //_IPolicyService.Concept(concept);

                ////Poliza indirecto si hay
                //if (_ReceptionItemRepository.GetAll().Any(a => a.PurchaseOrderItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 5)))
                //{
                //    var IndirectoMonto = _ReceptionItemRepository
                //    .FindBy(a =>
                //        a.RE_ReceptionId_FK == ReceptionId
                //        && a.PurchaseOrderItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 5)
                //    )
                //    .Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.PurchaseOrderItem.PurchaseOrder.Quotation.Currency.ExchangeRate) ?? 0;

                //    decimal IndirectoImporte = Convert.ToDecimal(monto);


                //}

                //return _IPolicyService.CreatePolicy();

            }
            catch { return 0; }
        }

        public void LotChildren(Warehouse_LotItem Item)
        {
            foreach (var item in Item.Warehouse_LotItem_Children)
            {
                item.Warehouse_Lot.WarehouseLotIntegratedCost(CurrentUserId);
                _Warehouse_LotRepository.Edit(item.Warehouse_Lot);
                LotChildren(item);
            }
        }

        private IEnumerable<SelectListItem> GetPedimentos(int CustomsBrokerId)
        {
            var Pedimentos = _PPInvoiceRepository.FindBy(a =>  a.InvoiceFolio != null && a.Cat_ProviderId_FK== CustomsBrokerId  && a.Pedimento && a.UsedPediment!=true);

            foreach (var item in Pedimentos)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.InvoiceFolio)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        
        #endregion

        #region DOWNLOAD LAYUOUT SERIES


        //Layout Recepcion
        public ActionResult DownloadSeriesLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Recepcion.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Recepcion.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }


        #endregion

    }
}