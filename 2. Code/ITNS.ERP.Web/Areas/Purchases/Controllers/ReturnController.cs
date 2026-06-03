using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Purchases.Return;
using ITNS.ERP.Web.ViewModels.Warehouses;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class ReturnController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoice_Return> _PPInvoice_ReturnRepository;
        private readonly IEntityBaseRepository<PPInvoice_ReturnItemLot> _PPInvoice_ReturnItemLotRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        protected readonly IComboBox _IComboBox;
        protected readonly PolicyService _IPolicyService;

        #endregion

        #region Constructor 
        public ReturnController(
            IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            ,IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            ,IEntityBaseRepository<PPInvoice_Return> PPInvoice_ReturnRepository
            ,IEntityBaseRepository<PPInvoice_ReturnItemLot> PPInvoice_ReturnItemLotRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IComboBox IComboBox
            ,PolicyService IPolicyService
            ,IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _PPInvoice_ReturnRepository = PPInvoice_ReturnRepository;
            _PPInvoice_ReturnItemLotRepository = PPInvoice_ReturnItemLotRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _IPolicyService = IPolicyService;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<ReturnVM> Result = new List<ReturnVM>();

            try
            {
                var PPInvoice_Return = _PPInvoice_ReturnRepository
                    .FindBy(a =>
                        a.Created_Date >= DateTime.Now.AddMonths(-4)
                        && a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1)
                    );
                foreach (var item in _PPInvoice_ReturnRepository.GetAll())
                    Result.Add(new ReturnVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo Return;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");



            }
            catch { }

            ViewBag.Provide = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.ToReturn = false;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Provider)
        {
            ICollection<ReturnVM> Result = new List<ReturnVM>();

            try
            {
                var PPInvoice_Return = _PPInvoice_ReturnRepository
                    .FindBy(a =>
                        a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && (Provider == null || a.PPInvoice.Cat_ProviderId_FK == Provider)
                    );
                foreach (var item in _PPInvoice_ReturnRepository.GetAll())
                    Result.Add(new ReturnVM(item));
            }
            catch { }

            ViewBag.Provide = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.ToReturn = false;

            return View(Result);
        }

        public ActionResult IndexToReturn()
        {
            ICollection<ReturnVM> Result = new List<ReturnVM>();

            try
            {
                foreach (var item in _PPInvoice_ReturnRepository.FindBy(a => a.Status == null))
                    Result.Add(new ReturnVM(item));
            }
            catch { }

            ViewBag.Provide = _IComboBox.GetProvider(CurrentCompanyId, null);
            ViewBag.ToReturn = true;

            return View("Index", Result);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.New + " " + Resource.ReturnMaterial;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Action = "Create";

            return View("Return");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ReturnVM vm)
        {
            try
            {
                var PPInvoice = _PPInvoiceRepository
                    .GetSingle(a =>
                        a.Cat_ProviderId_FK == vm.ProviderId
                        && a.InvoiceFolio == vm.InvoiceFolio
                        && a.CreditNote
                        && a.PP_InvoiceStatusID_FK!=9
                        ,a => a.PPInvoiceOC
                    );

                #region Validations

                if (PPInvoice == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (PPInvoice.PP_InvoiceStatusID_FK != 2 && PPInvoice.PP_InvoiceStatusID_FK != 7)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                #endregion

                if (ModelState.IsValid)
                {
                    int Folio = _PPInvoice_ReturnRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    PPInvoice_Return NewReturn = new PPInvoice_Return();
                    NewReturn.AddInvoice_Return(vm, PPInvoice.Id, Folio, CurrentCompanyId, CurrentUserId);
                    _PPInvoice_ReturnRepository.Add(NewReturn);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.New + " " + Resource.ReturnMaterial;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Action = "Create";

            return View("Return", vm);
        }

        public ActionResult ToReturn(int Id)
        {
            ReturnVM vm = new ReturnVM();
            try
            {
                var Return = _PPInvoice_ReturnRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Return == null || Return.Status != null)
                    return RedirectToAction("Index");

                vm = new ReturnVM(Return);
            }
            catch { }

            ViewBag.Title = Resource.Return + " " + Resource.Material + " " + Resource.Folio + ": " + vm.ReturnFolio;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Action = "ToReturn";

            return View("Return", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToReturn(ReturnVM vm)
        {
            bool Error = false;

            try
            {
                var InvoiceReturn = _PPInvoice_ReturnRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (InvoiceReturn == null || InvoiceReturn.Status != null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.Item.Any(a => a.QuantityLot == null || a.QuantityLot == 0))
                    ModelState.AddModelError("", Resource.ReturnError10);
                else if (vm.Item.Any(a => a.QuantityLot != a.ToReturn))
                    ModelState.AddModelError("", Resource.ReturnError10);

                if (ModelState.IsValid)
                {
                    foreach (var item in vm.Item)
                    {
                        var records = JsonConvert.DeserializeObject<List<ToReturnHelper>>(item.JsonLot);
                        var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == vm.WarehouseId && a.Cat_ArticleId_FK == item.ArticleId);
                        if (WarehouseItem == null)
                        {
                            Error = true;
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                            break;
                        }

                        decimal Total = 0;

                        if (records != null && records.Count > 0)
                        {
                            foreach (var json in records)
                            {
                                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == json.LotItemId);
                                if (LotItem != null)
                                {
                                    decimal AverageCost = LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    if (json.Quantity > LotItem.CurrentQuantity)
                                    {
                                        Error = true;
                                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                                        break;
                                    }

                                    PPInvoice_ReturnItemLot NewIRIL = new PPInvoice_ReturnItemLot();
                                    NewIRIL.AddInvoice_ReturnItemLot(item.Id, json.LotItemId, json.Quantity, CurrentUserId);
                                    _PPInvoice_ReturnItemLotRepository.Add(NewIRIL);

                                    #region Warehouse_Historical
                                    Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                    NewHistorical.AddWarehouseHistorical(LotItem, 16, InvoiceReturn.Id, LotItem.CurrentQuantity, json.Quantity, false, CurrentUserId, InvoiceReturn.Folio, LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                    _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    #endregion

                                    #region Update LotItem
                                    decimal NewValue = LotItem.CurrentQuantity - json.Quantity;
                                    LotItem.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                    #endregion

                                    Total += json.Quantity;
                                }
                            }

                            if (Total > WarehouseItem.Quantity)
                            {
                                Error = true;
                                ModelState.AddModelError("", Resource.AnUnexpectedError);
                                break;
                            }

                            var NewQuantity = WarehouseItem.Quantity - Total;
                            WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                        }
                    }

                    if (!Error)
                    {
                        InvoiceReturn.Status = true;
                        InvoiceReturn.Modified_User = CurrentUserId;
                        InvoiceReturn.Modified_Date = DateTime.Now;

                        int ERPOperation = 121;
                        _IPolicyService.CreatePolicy(ERPOperation, InvoiceReturn.Id, CurrentCompanyId);

                        _unitOfWork.Commit();

                        return RedirectToAction("Index");
                    }
                }
            }
            catch(Exception e) 
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.Return + " " + Resource.Material + " " + Resource.Folio + ": " + vm.ReturnFolio;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Action = "ToReturn";

            return View("Return", vm);
        }

        public ActionResult Detail(int Id)
        {
            ReturnVM vm = new ReturnVM();
            try
            {
                var Return = _PPInvoice_ReturnRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Return == null)
                    return RedirectToAction("Index");

                if (Return.Status == null)
                    vm = new ReturnVM(Return);
                else
                    vm = new ReturnVM(Return, true);
            }
            catch { }

            ViewBag.Title = Resource.Detail + " " + Resource.Return + " " + Resource.Material + " " + Resource.Folio + ": " + vm.ReturnFolio;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Action = "Detail";

            return View("Return", vm);
        }

        #endregion

        #region Ajax

        public ActionResult GetPurchaseOrder(int Provider, string InvoiceFolio)
        {
            try
            {
                var PPInvoice = _PPInvoiceRepository
                    .GetSingle(a => 
                        a.Cat_ProviderId_FK == Provider
                        && a.InvoiceFolio == InvoiceFolio
                        && a.PP_InvoiceStatusID_FK!=9
                        && a.CreditNote
                        ,a => a.PPInvoiceOC
                    );

                if (PPInvoice == null)
                    return Json(2);

                if (PPInvoice.PP_InvoiceStatusID_FK != 2 && PPInvoice.PP_InvoiceStatusID_FK != 7)
                    return Json(3);

                if (PPInvoice.PPInvoiceOC == null)
                    return Json(4);

                if (PPInvoice.PPInvoiceOC.Count != 1)
                    return Json(4);

                var POId = PPInvoice.PPInvoiceOC.FirstOrDefault().PO_PurchaseOrderId_FK;
                var PO = _PurchaseOrderRepository.GetSingle(a => a.Id == POId, a => a.Reception);
                if (PO == null)
                    return Json(5);

                if (PO.Sys_PurchaseStatusId_FK != 24)
                    return Json(6);

                if (PO.Sys_PurchaseStatusId_FK == 24 && !PO.Reception.Any())
                    return Json(7);

                if (_PPInvoice_ReturnRepository.FindBy(a => a.PP_InvoiceId_FK == PPInvoice.Id).Any())
                    return Json(8);

                var Data = new ReturnVM(PO,PPInvoice.Rate);
                Data.CreditNoteTotal = PPInvoice.AmountMXN;
                Data.SCreditNoteTotal = PPInvoice.AmountMXN.ToString("c2");

                var html =  this.RenderPartialViewToString( "pvArticle_Helper", Data);

                return Json(new { Data, html });
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetArticleDetail(int Warehouse, int Article)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                foreach (var item in _Warehouse_LotItemRepository.GetArticleByWarehouseArticle(Warehouse, Article, true))
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }
                  ///  Result.Add(new WarehouseLotVM(item));

                if (Result != null && Result.Count > 0)
                    return PartialView("dtDetailArticle", Result);
                else
                    return Json(-1);
            }
            catch { return Json(0); }
        }

        #endregion
    }
}