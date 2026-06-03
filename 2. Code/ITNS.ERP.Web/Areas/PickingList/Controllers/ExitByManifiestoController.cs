using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.PickingList;
using System.Web.Mvc;
using ITNS.ERP.Services;
using ITNS.ERP.Services.DataToSync;
using System.Linq;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.PinckingList;
using ITNS.ERP.Data.Extensions.PickingList;
using System;
using System.Data.Entity.Validation;
using System.Collections.Generic;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.Transactions;
using System.Data.Entity;
using ITNSPDF;
using ITNS.ERP.Services.Financial;

namespace ITNS.ERP.Web.Areas.PickingList.Controllers
{
    public class ExitByManifiestoController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<PickingListItemLot> _PickingListItemLotRepository;
        private readonly IEntityBaseRepository<PickingListItemManifiesto> _PickingListItemManifiestoRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolio;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversion;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IManifiestoFinancialServices _ManifiestoFinancialServices;
        #endregion


        #region Constructor
        public ExitByManifiestoController(
              IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IEntityBaseRepository<Parameter> Parameter
            , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<PickingListItem> PickingListItemRepository
            , IEntityBaseRepository<PickingListItemLot> PickingListItemLotRepository
            , IEntityBaseRepository<PickingListItemManifiesto> PickingListItemManifiestoRepository
            , IEntityBaseRepository<Currency> CurrrencyRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolio
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversion
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
        
            , IComboBox ComboBoxExtensions
            , INotificationServices NotificationServices
           
            , IEntityBaseRepository<SubGroup> SubGroupRepository
            , PolicyService IPolicyService
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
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
            _PickingListItemManifiestoRepository = PickingListItemManifiestoRepository;

            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _CompanyStartFolio = CompanyStartFolio;
            _CompanyRepository = CompanyRepository;
            _UnitOfMeasureConversion = UnitOfMeasureConversion;
            _ComboBoxExtensions = ComboBoxExtensions;
       
            _CustomerRepository = CustomerRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _NotificationServices = NotificationServices;
            _IPolicyService = IPolicyService;
            _SubGroupRepository= SubGroupRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _ManifiestoFinancialServices = ManifiestoFinancialServices;
        }
        #endregion




        public ActionResult Create(int Id)
        {
            PickingListVM vm = new PickingListVM()
            {
                Retention = false,

            };
            try
            {

                var CustomerRequest = _SaleRepository.GetSingle(a => a.Id == Id && a.SA_StatusId_FK < 5 && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (CustomerRequest == null || CustomerRequest.Customer.Suspended)
                    return RedirectToAction("Index", "PickingListV2");
                var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                vm = new PickingListVM(CustomerRequest, CompanyData.CompanyStartFolio.PrefixSale)
                {
                    Pil_Folio = string.Format("{0}{1}", CompanyData.CompanyStartFolio.PrefixPickingList, "0000"),
                    CustomerShipTo = CustomerRequest.CustomerShipTo?.Name,
                    PurchaseOrder_customer=CustomerRequest.PurchaseOrder,
                    BoxWt= CompanyData.CompanySystemAlteration.BoxWt,
                    PalletWt= CompanyData.CompanySystemAlteration.PalletWt
                };

                foreach(var item in vm.Lst_PickingListItem)
                {
                    
                    item.BoxWt = vm.BoxWt;
                    item.PalletWt = vm.PalletWt;
                }



                ViewBag.SurplusesPercentage = CompanyData.CompanySystemAlteration.PickingListWithSurplusesPercentage;
                ViewBag.WarehoueDoingInventory = CustomerRequest.Warehouse.DoingInventory;

                
            }
            catch { return RedirectToAction("Index", "PickingListV2"); }

            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " manifiesto de salida";
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);

            //ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            //ViewBag.ActionMenuOperation = "Write";



            ViewBag.PrefixOc = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPurchaseOrder;


            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PickingListVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                var CustomerRequest = _SaleRepository.GetSingle(a => a.Id == vm.SA_SaleId && a.SA_StatusId_FK < 5 && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (CustomerRequest == null || CustomerRequest.Customer.Suspended)
                    return RedirectToAction("Index", "PickingListV2");


                var _CompanySystemAlteration = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                                .Include(a => a.CompanySystemAlteration)
                                                                .AsNoTracking()
                                                                .FirstOrDefault()
                                                                .CompanySystemAlteration;
                ViewBag.SurplusesPercentage = _CompanySystemAlteration.PickingListWithSurplusesPercentage;
                ViewBag.WarehoueDoingInventory = CustomerRequest.Warehouse.DoingInventory;
             

                if (vm.SaveSend)
                {
                    var lstResumen = new List<PickingListItemManifiestoVM>();

                    for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
                    {
                        var picking = vm.Lst_PickingListItem[i];

                        if (picking.LstItemManifiesto == null || picking.LstItemManifiesto.Count == 0)
                            continue;

                        decimal ExdentePermitido = (picking.ToDeliver.Value * _CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;

                        var SAleItem = _SaleItemRepository.FindBy(a => a.Id == picking.SA_SaleItemId).FirstOrDefault();
                        decimal ToDeliver = SAleItem.Quantity - SAleItem.QuantityPickingList;

                        if (SAleItem.UnitOfMeasure.CodeSat == "XBX")
                        {

                            if (ToDeliver + ExdentePermitido < picking.LstItemManifiesto.Sum(a => a.BultosCajas))
                                ModelState.AddModelError($"Lst_PickingListItem[{i}].ToDeliver", Resource.ExceedTheAmountToBeDelivered);
                        }
                        else
                        {
                            if (ToDeliver + ExdentePermitido < picking.LstItemManifiesto.Sum(a => a.KgNetos))
                                ModelState.AddModelError($"Lst_PickingListItem[{i}].ToDeliver", Resource.ExceedTheAmountToBeDelivered);

                        }
                    }

                    vm.Lst_PickingListItem.ToList().ForEach(manifiesto => {

                        if (manifiesto != null && manifiesto.LstItemManifiesto != null && manifiesto.LstItemManifiesto.Count > 0)
                            lstResumen.AddRange(manifiesto.LstItemManifiesto);
                    });
                    
                    foreach (var item in lstResumen.GroupBy(a => a.ItemId))
                    {
                        
                       var itemData= _WarehouseItemRepository.FindBy(a => a.Cat_ArticleId_FK == item.Key && a.WHS_WarehouseId_FK == CustomerRequest.WHS_WarehouseId_FK);
                        var CasesToSend = lstResumen.Where(a => a.ItemId == item.Key).Sum(a => a.BultosCajas);

                        var currentQuantity = itemData.Sum(a => a.Quantity);

                        if (currentQuantity < CasesToSend)
                            ModelState.AddModelError("", string.Format("{0}, {1}",lstResumen.Where(a=>a.ItemId==item.Key).First().Item, Resource.QuantityExceedsInventory));

                        
                        
                    }
                    
                }

                if (!ModelState.IsValid)
                    goto _return;

                vm.DateRequired = CustomerRequest.CommitmentDate;

                Model.PickingList NewPicking = new Model.PickingList();
                int Folio = _PickingListRepository.NextFolio(_CompanyStartFolio, CurrentCompanyId);
                NewPicking.NewPinckingList(vm, Folio, CurrentUserId, true);
                _PickingListRepository.Add(NewPicking);
                CustomerRequest.SA_StatusId_FK = 5;//Picking FInalizado
                CustomerRequest.Modified_Date = System.DateTime.Now;
                CustomerRequest.Modified_User = CurrentUserId;
             
                _SaleRepository.Edit(CustomerRequest);
                _unitOfWork.Commit();


                if (vm.SaveSend)
                {
                    if (!ManageInventory(NewPicking.Id))
                        goto _return;
                }
                return RedirectToAction("Index", "PickingListV2");

            }
            catch(Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " manifiesto de salida";
            vm.SaveSend = false;
            ViewBag.PrefixOc = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPurchaseOrder;
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var PickingData = _PickingListRepository.GetSingle(a => a.Id == Id && 
                                                                    a.Sale.Cat_CompanyId_FK == CurrentCompanyId&&
                                                                    a.SA_StatusId_FK==100//creado
                                                                    );
            if (PickingData == null)
                return RedirectToAction("Index", "PickingListV2");

            PickingListVM vm = new PickingListVM(PickingData, PickingData.Sale.Company.CompanyStartFolio.PrefixPickingList, PickingData.Sale.Company.CompanyStartFolio.PrefixSale)
            {
                BoxWt = PickingData.Sale.Company.CompanySystemAlteration.BoxWt,
                PalletWt = PickingData.Sale.Company.CompanySystemAlteration.PalletWt

            };
            foreach (var item in vm.Lst_PickingListItem)
            {
                item.BoxWt = vm.BoxWt;
                item.PalletWt = vm.PalletWt;
            }

            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " manifiesto de salida";


            //ViewBag.ActionMenuUrl = "/PickingList/PickingListV2/Index";
            //ViewBag.ActionMenuOperation = "Write";



            ViewBag.PrefixOc = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPurchaseOrder;
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);
            var _CompanySystemAlteration = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                            .Include(a => a.CompanySystemAlteration)
                                                            .AsNoTracking()
                                                            .FirstOrDefault()
                                                            .CompanySystemAlteration;
            ViewBag.SurplusesPercentage = _CompanySystemAlteration.PickingListWithSurplusesPercentage;

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PickingListVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;

            var ManifiestoData = _PickingListRepository.GetSingle(a => a.Id == vm.Id &&
                                                                       a.SA_StatusId_FK == 100 &&
                                                                       a.Sale.Cat_CompanyId_FK == CurrentCompanyId);

            if(ManifiestoData==null)
                return RedirectToAction("Index", "PickingListV2");

            var _CompanySystemAlteration = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                            .Include(a => a.CompanySystemAlteration)
                                                            .AsNoTracking()
                                                            .FirstOrDefault()
                                                            .CompanySystemAlteration;
            ViewBag.SurplusesPercentage = _CompanySystemAlteration.PickingListWithSurplusesPercentage;

            if (vm.SaveSend)
            {
                var lstResumen = new List<PickingListItemManifiestoVM>();
                for (int i = 0; i < vm.Lst_PickingListItem.Count; i++)
                {
                    var picking = vm.Lst_PickingListItem[i];


                    if (picking.LstItemManifiesto == null || picking.LstItemManifiesto.Count == 0)
                        continue;

                    decimal ExdentePermitido = (picking.ToDeliver.Value * _CompanySystemAlteration.PickingListWithSurplusesPercentage) / 100;

                    var SAleItem = _SaleItemRepository.FindBy(a => a.Id == picking.SA_SaleItemId).FirstOrDefault();
                    decimal ToDeliver = SAleItem.Quantity - SAleItem.QuantityPickingList;

                    if (SAleItem.UnitOfMeasure.CodeSat == "XBX")
                    {

                        if (ToDeliver + ExdentePermitido <picking.LstItemManifiesto.Sum(a => a.BultosCajas))
                            ModelState.AddModelError($"Lst_PickingListItem[{i}].ToDeliver", Resource.ExceedTheAmountToBeDelivered);
                    }
                    else
                    {
                        if (ToDeliver + ExdentePermitido < picking.LstItemManifiesto.Sum(a => a.KgNetos))
                            ModelState.AddModelError($"Lst_PickingListItem[{i}].ToDeliver", Resource.ExceedTheAmountToBeDelivered);

                    }
                }
                vm.Lst_PickingListItem.ToList().ForEach(manifiesto => {

                    if (manifiesto != null && manifiesto.LstItemManifiesto!=null && manifiesto.LstItemManifiesto.Count>0)
                        lstResumen.AddRange(manifiesto.LstItemManifiesto);
                    
                
                });
                int WarehouseId = ManifiestoData.Sale.WHS_WarehouseId_FK;
                foreach (var item in lstResumen.GroupBy(a => a.ItemId))
                {
                    var itemData = _WarehouseItemRepository.FindBy(a => a.Cat_ArticleId_FK == item.Key && a.WHS_WarehouseId_FK == WarehouseId);
                    if (itemData.Sum(a => a.Quantity) < lstResumen.Where(a => a.ItemId == item.Key).Sum(a => a.BultosCajas))
                        ModelState.AddModelError("", string.Format("{0}, {1}", lstResumen.Where(a => a.ItemId == item.Key).First().Item, Resource.QuantityExceedsInventory));
                }

            }

            if (!ModelState.IsValid)
                goto _return;


            try
            {
                var itemsIds= ManifiestoData.PickingListItem.Select(a => a.Id).ToList();
                _PickingListItemManifiestoRepository.DeleteWhere(a => itemsIds.Contains(a.Pil_PickingListItemId_FK));
                _PickingListItemRepository.RemoveRange(ManifiestoData.PickingListItem);

                vm.DateRequired = ManifiestoData.Sale.CommitmentDate;
                ManifiestoData.NewPinckingList(vm, ManifiestoData.Folio, CurrentUserId, false);
                _PickingListRepository.Edit(ManifiestoData);
                _unitOfWork.Commit();

                if (vm.SaveSend)
                {
                    if (!ManageInventory(ManifiestoData.Id))
                        goto _return;
                }

                return RedirectToAction("Index", "PickingListV2");
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:
            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " manifiesto de salida";
            vm.SaveSend = false;
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.PrefixOc = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPurchaseOrder;
            
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var PickingData = _PickingListRepository.GetSingle(a => a.Id == Id && a.Sale.Cat_CompanyId_FK==CurrentCompanyId);
            if(PickingData==null)
                return RedirectToAction("Index", "PickingListV2");

            PickingListVM vm = new PickingListVM(PickingData,PickingData.Sale.Company.CompanyStartFolio.PrefixPickingList,PickingData.Sale.Company.CompanyStartFolio.PrefixSale);
            
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " manifiesto de salida";
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.PrefixOc = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPurchaseOrder;
            return View("Create", vm);
        }

        public ActionResult Cancel(int Id)
        {
            var PickingData = _PickingListRepository.GetSingle(a => a.Id == Id && 
                                                                    a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    (a.SA_StatusId_FK==100 ||
                                                                    a.SA_StatusId_FK==110));
            if (PickingData == null)
                return RedirectToAction("Index", "PickingListV2");

            PickingListVM vm = new PickingListVM(PickingData, PickingData.Sale.Company.CompanyStartFolio.PrefixPickingList, PickingData.Sale.Company.CompanyStartFolio.PrefixSale)
            {
                Action = "Cancel",
                BoxWt = PickingData.Sale.Company.CompanySystemAlteration.BoxWt,
                PalletWt = PickingData.Sale.Company.CompanySystemAlteration.PalletWt

            };

            foreach (var item in vm.Lst_PickingListItem)
            {
                item.BoxWt = vm.BoxWt;
                item.PalletWt = vm.PalletWt;
            }
            ViewBag.Action = "Cancel";
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.Title = Resource.Cancel + " manifiesto de salida";

            return View("Create", vm);
        }
            [HttpPost]
            [ValidateAntiForgeryToken]
        public ActionResult Cancel(PickingListVM vm)
        {

            if(vm.CancelPickingList==false)
                return RedirectToAction("Index", "PickingListV2");


            var Picking = _PickingListRepository.GetSingle(a => a.Id == vm.Id && a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    (a.SA_StatusId_FK == 100 ||
                                                                    a.SA_StatusId_FK == 110));

            if (Picking == null)
                return RedirectToAction("Index", "PickingListV2");

            //bool UserWarehouse = false, UserSales = false;

            //if (User.IsInRole("Almacen") || User.IsInRole("Admin"))
            //    UserWarehouse = true;

            //if (User.IsInRole("Ventas") || User.IsInRole("Admin") || User.IsInRole("PickingList"))
            //    UserSales = true;



            if (Picking.SA_StatusId_FK == 110 && Picking.PickingListItem != null)
            {
                var lots = Picking.PickingListItem.Where(a => a.PickingListItemLot != null).ToList();
                foreach (var item in lots)
                {
                    foreach (var itemLot in item.PickingListItemLot)
                    {

                        #region Inventario Reservados

                        var LotReservado = _Warehouse_ReservedRepository.FindBy(
                                                                                a => a.WHS_WarehouseLotItemId_FK == itemLot.WHS_WarehouseLotItemId_FK &&
                                                                                a.Quantity >= itemLot.Quantity
                                                                                ).AsNoTracking()
                                                                                .FirstOrDefault();

                        if (LotReservado == null)
                            ModelState.AddModelError("", "La cantidad  rebasa los reservados, contacte a soporte de favor. Codigo de reservado:" + LotReservado.WHS_WarehouseLotItemId_FK);

                        #endregion
                    }

                }
            }


            if (!ModelState.IsValid)
                goto _return;



            try
            {
                switch (Picking.SA_StatusId_FK)
                {
                    case 100:
                        Picking.SA_StatusId_FK = 130;//Cancelado
                        Picking.ObservationsCancel = vm.ObservationsCancel;
                        Picking.Modified_Date = DateTime.Now;
                        Picking.Modified_User = CurrentUserId;

                        Picking.Sale.SA_StatusId_FK = 2; //Autorizado
                        _PickingListRepository.Edit(Picking);
                        _unitOfWork.Commit();
                        break;
                    case 110:
                        Picking.SA_StatusId_FK = 130;//Cancelado
                        Picking.ObservationsCancel = vm.ObservationsCancel;
                        Picking.Modified_Date = DateTime.Now;
                        Picking.Modified_User = CurrentUserId;
                        _PickingListRepository.Edit(Picking);

                        using (TransactionScope scope = new TransactionScope())
                        {

                            foreach (var item in Picking.PickingListItem)
                            {

                                foreach (var itemLot in item.PickingListItemLot)
                                {
                                    #region Inventario Fisico
                                    var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                    if (LotFisico != null)
                                    {
                                        LotFisico.CurrentQuantity += itemLot.Quantity;
                                        LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                        LotFisico.Finished = false;

                                        _Warehouse_LotItemRepository.Edit(LotFisico);

                                        #region Historico

                                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                        Warehouse_Historical historical = new Warehouse_Historical();
                                        historical.AddWarehouseHistorical(LotFisico, 1, Picking.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, CurrentUserId, Picking.Folio, LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity, AverageCost, AverageCost);
                                        _Warehouse_HistoricalRepository.Add(historical);

                                        #endregion
                                    }
                                    #endregion

                                    #region Inventario Reservados

                                    var LotReservado = _Warehouse_ReservedRepository.FindBy(
                                                                                            a => a.WHS_WarehouseLotItemId_FK == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();

                                    if (LotReservado != null)
                                    {
                                        LotReservado.UpdateWarehouseReserved(itemLot.WHS_WarehouseLotItemId_FK, itemLot.Quantity, LotReservado.Quantity, 10, Picking.Id, CurrentUserId, false, false, Picking.Folio);
                                        _Warehouse_ReservedRepository.Edit(LotReservado);
                                    }

                                    #endregion
                                    _unitOfWork.Commit();
                                }

                            }
                            scope.Complete();
                        };

                        var DataSale = _SaleRepository.FindBy(a => a.Id == Picking.SA_SaleId_FK).FirstOrDefault();

                        if (DataSale != null)
                        {
                            if (DataSale.PickingList.All(a => a.SA_StatusId_FK == 130))
                            {
                                DataSale.SA_StatusId_FK = 2;
                                _SaleRepository.Edit(DataSale);
                                _unitOfWork.Commit();

                            }

                        }

                        break;
                }

                _ManifiestoFinancialServices.ReleaseValeFromPicking(new List<int>() { Picking.Id }, CurrentUserId);
                _ManifiestoFinancialServices.ReleaseProviderInvoiceFromPicking(new List<int>() { Picking.Id });
                return RedirectToAction("Index", "PickingListV2");
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:
            ViewBag.Action = "Cancel";
            ViewBag.GetUM = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.Title = Resource.Cancel + " manifiesto de salida";

            return View("Create", vm);


        }

        public ActionResult GetManifiestoPDF(int Id)
        {
            var PickingData = _PickingListRepository.GetSingle(a => a.Id == Id && a.Sale.Sys_TypeSaleId_FK== (int)Model.System.enums.Sales.EnumTypeSales.ManifiestoSalida&&
                                                                    a.Sale.Cat_CompanyId_FK == CurrentCompanyId);
            if (PickingData == null)
                return RedirectToAction("Index", "PickingListV2");

            PDFPickingListProduct vm = new PDFPickingListProduct(PickingData);

            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " manifiesto de salida";

            var builder = new PDFResult(this, "GetManifiestoPDF", vm);
            //var builder = new PDFResult(this, "PdfPickingListWithPOCustomer", vm, false, Leyenda);
            return builder.GetPdf();

            ;
        }
        #region ajax
        
        
        [HttpPost]
        public ActionResult GetChildItems(int WarehouseId, int ItemSubGroupId)
        {
            var ItemsData = _ComboBoxExtensions.GetArticleBySubGroup(ItemSubGroupId, true, true);

            List<SelectListItem> ItemsToProcess = new List<SelectListItem>();
            if (ItemsData.Any())
            {
                List<int> itemsId = ItemsData.Select(a =>Convert.ToInt32(  a.Value)).ToList();

                _WarehouseItemRepository.FindBy(a =>
                                                                   a.WHS_WarehouseId_FK == WarehouseId &&
                                                                   a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                   a.Quantity > 0 && itemsId.Contains(a.Cat_ArticleId_FK)
                                                                    )
                                                        .AsNoTracking()
                                                        .ToList()
                                                        .ForEach(item => ItemsToProcess.Add(new SelectListItem()
                                                        {
                                                            Value = item.Cat_ArticleId_FK.ToString(),
                                                            Text = string.Format("{0} | {1} | {2} | {3:0.00}", item.Article.Code, item.Article.Name, item.Article.UnitOfMeasure.Code, item.Quantity)

                                                        }));
                                                        //.Select(a => new SelectListItem()
                                                        //    {
                                                        //        Value = a.Cat_ArticleId_FK.ToString(),
                                                        //        Text = string.Format("{0}|{1}|{2}|{3}", a.Article.Code, a.Article.Name, a.Article.UnitOfMeasure.Code, a.Quantity)
                                                        //    })
                                                        //.ToList();

            }

            return Json(ItemsToProcess);
            //return Json(_ComboBoxExtensions.GetArticleBySubGroup(ItemSubGroupId, true, true));
        }
        [HttpPost]
        public ActionResult GetUM(int ItemId)
        {
            var item = _ArticleRepository.GetSingle(x => x.Id == ItemId);

            if (item == null)
                return Json(new { success = false });

            return Json(new
            {
                success = true,
                selectedUM = item.Cat_UnitOfMeasureId_FK
            });
        }

        #endregion
        #region Private

        public bool  ManageInventory(int ManifiestoId)
        {
            
            var ManifiestoData= _PickingListRepository.GetSingle(a => a.Id == ManifiestoId);
            if (ManifiestoData == null)
                return false;

            int WarehouseId = ManifiestoData.Sale.WHS_WarehouseId_FK;
            bool SuccessProcess = true;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    List<PickingListItemLot> ManifiestoLots = new List<PickingListItemLot>();
                    List<Warehouse_Historical> Lsthistorical = new List<Warehouse_Historical>();

                    foreach (var pick in ManifiestoData.PickingListItem)
                    {
                        pick.Accepted = true;
                        _PickingListItemRepository.Edit(pick);
                        foreach (var itemManifiesto in pick.PickingListItemManifiesto)
                        {
                            var ItemLotData = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == itemManifiesto.CatArticle_ItemId_FK &&
                                                                                    a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                                                                    a.Finished == false && a.CurrentQuantity > 0).ToList();
                            decimal DiscountToLot = itemManifiesto.NumberBox;

                            foreach (var lot in ItemLotData)
                            {

                                if (DiscountToLot <= 0)
                                    break;

                                decimal Discounted = 0;
                                decimal TempLotCurrentQ = lot.CurrentQuantity;
                                decimal TempQuantityItem = lot.Warehouse_Lot.WarehouseItem.Quantity;

                                //50 60
                                if (lot.CurrentQuantity >= DiscountToLot)
                                {
                                    Discounted = DiscountToLot;
                                    lot.CurrentQuantity -= DiscountToLot;
                                    DiscountToLot = 0;
                                }
                                else
                                {
                                    Discounted = lot.CurrentQuantity;
                                    lot.CurrentQuantity -= Discounted;
                                    DiscountToLot -= Discounted;
                                }

                                ManifiestoLots.Add(new PickingListItemLot
                                {
                                    Pil_PickingListManifiestoId_FK = itemManifiesto.Id,
                                    Pil_PickingListItemId_FK=pick.Id,
                                    WHS_WarehouseLotItemId_FK = lot.Id,
                                    Quantity = Discounted,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                });
                                lot.UpdateWarehouseLotItemValue(lot.CurrentQuantity, CurrentUserId);
                                lot.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem((TempQuantityItem - Discounted), CurrentUserId);

                                #region Historico

                                decimal AverageCost = lot.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                Warehouse_Historical historical = new Warehouse_Historical();
                                historical.AddWarehouseHistorical(lot, 1, ManifiestoId, TempLotCurrentQ, Discounted, false, CurrentUserId, ManifiestoData.Folio, TempQuantityItem, AverageCost, AverageCost);
                                Lsthistorical.Add(historical);

                                #endregion

                                #region Reservados

                                var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == lot.Id);
                                if (reserva == null)
                                {
                                    Warehouse_Reserved reserved = new Warehouse_Reserved();
                                    reserved.UpdateWarehouseReserved(lot.Id, Discounted, 0, 1, ManifiestoData.Id, CurrentUserId, true, true, ManifiestoData.Folio);
                                    _Warehouse_ReservedRepository.Add(reserved);
                                }
                                else
                                {
                                    reserva.UpdateWarehouseReserved(lot.Id, Discounted, reserva.Quantity, 1, ManifiestoData.Id, CurrentUserId, false, true, ManifiestoData.Folio);

                                }

                                #endregion
                            }
                            _unitOfWork.Commit();

                            if (DiscountToLot > 0)
                            {

                                ModelState.AddModelError("", string.Format("{0} ({1})", Resource.ExceedTheExistenceInTheLot, itemManifiesto.Article.Name));
                                SuccessProcess= false;
                                goto _return;
                            }
                        }
                    }
                    _PickingListItemLotRepository.AddRange(ManifiestoLots);
                    _Warehouse_HistoricalRepository.AddRange(Lsthistorical);
                    _unitOfWork.Commit();
                    scope.Complete();
                } 
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", "Ocurrio un error al tratar de surtir los lotes");
                SuccessProcess= false;
            }

            _return:
            if (!SuccessProcess)
            {
                ManifiestoData.SA_StatusId_FK = 100;//Creado
                foreach(var item in ManifiestoData.PickingListItem)
                    item.Accepted = false;
                _unitOfWork.Commit();
            }
            

            return SuccessProcess;
        }
        #endregion

    }
} 