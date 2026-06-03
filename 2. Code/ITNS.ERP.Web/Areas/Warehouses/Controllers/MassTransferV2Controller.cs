using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Warehouse;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class MassTransferV2Controller : BaseController
    {
        private readonly ICollection<string> lst_ErrorsLockSQL = new List<string>() {
        "An exception has been raised that is likely due to a transient failure. If you are connecting to a SQL Azure database consider using SqlAzureExecutionStrategy.",
        "Transaction (Process ID 56) was deadlocked on lock resources with another process and has been chosen as the deadlock victim. Rerun the transaction."

        };
        #region Properties
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        private readonly IEntityBaseRepository<MassTransferItem> _MassTransferItemRepository;
        private readonly IEntityBaseRepository<MassTransferAdjustment> _MassTransferAdjustmentRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<TypeMassTransfer> _TypeMassTransferRepository;
        private readonly IEntityBaseRepository<POSItems_Denied> _POSItems_DeniedRepository;
        private readonly IEntityBaseRepository<TypeProductMassTransfer> _TypeProductMassTransferRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<MassTransferStatus> _MassTransferStatusRepository;
        private readonly IEntityBaseRepository<Group_SpecialOfferItems> _Group_SpecialOfferItemsRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public MassTransferV2Controller(
            IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IEntityBaseRepository<MassTransferItem> MassTransferItemRepository
            , IEntityBaseRepository<MassTransferAdjustment> MassTransferAdjustmentRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<TypeMassTransfer> TypeMassTransferRepository
            , IEntityBaseRepository<POSItems_Denied> POSItems_DeniedRepository
            , IEntityBaseRepository<TypeProductMassTransfer> TypeProductMassTransferRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<MassTransferStatus> MassTransferStatusRepository
            , IEntityBaseRepository<Group_SpecialOfferItems> Group_SpecialOfferItemsRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , PolicyService IPolicyService
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _MassTransferRepository = MassTransferRepository;
            _MassTransferItemRepository = MassTransferItemRepository;
            _MassTransferAdjustmentRepository = MassTransferAdjustmentRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _AdjustRepository = AdjustRepository;
            _CompanyRepository = CompanyRepository;
            _IPolicyService = IPolicyService;
            _TypeMassTransferRepository = TypeMassTransferRepository;
            _POSItems_DeniedRepository = POSItems_DeniedRepository;
            _TypeProductMassTransferRepository = TypeProductMassTransferRepository;
            _ArticleRepository = ArticleRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _IComboBox = IComboBox;
            _MassTransferStatusRepository = MassTransferStatusRepository;
            _Group_SpecialOfferItemsRepository = Group_SpecialOfferItemsRepository;
            _ProviderRepository = ProviderRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion
        // GET: Warehouses/MassTransferV2
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create(Enum_TypeMassTransfer Type  )
        {
             if(Type== Enum_TypeMassTransfer.Surtido)// SURTIDO
                    return RedirectToAction("CreateSol", "MassTransfer", new { type = (int)Type });

            MassTransferVM vm = new MassTransferVM
            {
                _TypeMassTransfer = Type,
                TypeMassTransferId = (int)Type,
                Created_Date = System.DateTime.Now,
                Created_User = CurrentUserFullName,
                StatusName = Resource.Working,
                Folio = "0000"
            };

            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.Transfer);
            GetViewBags(Type);
            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MassTransferVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;


                #region Validate Lots


                var WhsItemId = vm.Item.Where(a => a.Serialized != true && a.Quantity > 0 && a.WarehouseItemId != null)
                                                  .Select(a => a.WarehouseItemId.Value).ToList();

                var SeriesLotItemId = vm.Item.Where(a => a.Serialized == true && a.Quantity > 0 && a._LotItemId != null)
                                              .Select(a => a._LotItemId.Value);



                var LoItemsData = _Warehouse_LotItemRepository.FindBy(a => a.Finished == false &&
                                                                           a.CurrentQuantity > 0 &&
                                                                           a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == vm.Warehouse_Start_Id &&
                                                                           a.Warehouse_Lot.WarehouseItem.Article.Serialized == false &&
                                                                           a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                           WhsItemId.Contains(a.Warehouse_Lot.WarehouseItem.Id))
                                                                .OrderBy(a => a.Created_Date);
                                                                //.ToList();

                var lotItemsSeriesData = _Warehouse_LotItemRepository.FindBy(a => a.Finished == false &&
                                                                              a.CurrentQuantity > 0 &&
                                                                              a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK==vm.Warehouse_Start_Id &&
                                                                              a.Warehouse_Lot.WarehouseItem.Article.Serialized == true &&
                                                                              a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                              SeriesLotItemId.Contains(a.Id))
                                                                     .ToList();


                List<Warehouse_LotItem> Warehouse_LotItem = new List<Warehouse_LotItem>();
                List<MassTransferItemLotsVM> Lst_Lots = new List<MassTransferItemLotsVM>();

                for (int i = 0; i < vm.Item.Count; i++)
                {
                    if (vm.Item[i].Serialized)
                    {
                        int _LotItemId = vm.Item[i]._LotItemId.Value;
                        var LotSerie = lotItemsSeriesData.SingleOrDefault(a => a.Id == _LotItemId);
                        if (LotSerie == null)
                        {
                            ModelState.AddModelError("Item[" + i + "].Quantity", Resource.NoDataFound);
                            continue;
                        }
                        Warehouse_LotItem.Add(LotSerie);
                        Lst_Lots.Add(new MassTransferItemLotsVM()
                        {
                            Quantity = 1,
                            WHS_LotItemId = vm.Item[i]._LotItemId.Value,
                            WHS_WarehouseItemId = LotSerie.Warehouse_Lot.WHS_WarehouseItemId_FK,
                            AverageCost = LotSerie.Warehouse_Lot.WarehouseItem.Article.AverageCost,
                            ItsASerial = true
                        });

                    }
                    else //Lote
                    {
                        decimal QuantityToDeliver = vm.Item[i].Quantity.Value;
                        int _WarehouseItemId = vm.Item[i].WarehouseItemId.Value;
                        var Lots = LoItemsData.Where(a => a.Warehouse_Lot.WHS_WarehouseItemId_FK == _WarehouseItemId).ToList();

                        if (Lots == null)
                        {
                            ModelState.AddModelError("Item[" + i + "].Quantity", Resource.NoDataFound);
                            continue;
                        }

                        if (Lots.Sum(a => a.CurrentQuantity) < QuantityToDeliver)
                        {
                            ModelState.AddModelError("Item[" + i + "].Quantity", Resource.Overstock);
                            continue;
                        }

                        foreach (var lotItem in Lots.AsParallel())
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
                            Warehouse_LotItem.Add(lotItem);
                            Lst_Lots.Add(new MassTransferItemLotsVM()
                            {
                                Quantity = ItemLotQuantity,
                                WHS_LotItemId = lotItem.Id,
                                WHS_WarehouseItemId = lotItem.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                AverageCost = lotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost,
                                ItsASerial = false,
                            });

                        }
                    }
                }



                #endregion

                if (!ModelState.IsValid)
                    goto _return;

                TransactionOptions options = new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    Timeout = new TimeSpan(0, 1, 0)

                };

                var timer = new Stopwatch();
                timer.Start();

                MassTransfer NewMassTransfer = null;
                TransferValidation:
                if (vm.Id == null)
                {
                    NewMassTransfer = new MassTransfer();


                    int NewFolio = _MassTransferRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    
                    NewMassTransfer.AddMassTransfer(vm, NewFolio, CurrentCompanyId, CurrentUserId);
                    NewMassTransfer.Sys_MassTransferStatusId_FK = -1;
                    _MassTransferRepository.Add(NewMassTransfer);
                    _unitOfWork.Commit();
                }
                else
                    NewMassTransfer= _MassTransferRepository.GetSingle(a => a.Id == vm.Id.Value && a.Cat_CompanyId_FK == CurrentCompanyId);    
                

                if(NewMassTransfer==null && vm.Id!=null)
                {
                    vm.Id = null;
                    goto TransferValidation;
                }

                int Folio = NewMassTransfer.Folio;
                vm.Id = NewMassTransfer.Id;

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                        ICollection<MassTransferItem> MassTransferItems = new List<MassTransferItem>();
                        List<Warehouse_Historical> Warehouse_Historical = new List<Warehouse_Historical>();
                        List<Warehouse_Reserved> Warehouse_Reserved = new List<Warehouse_Reserved>();

                        var LotsByWarehouseItem = Lst_Lots.GroupBy(a => a.WHS_WarehouseItemId);
                        IEnumerable<int> SeriesIds = Lst_Lots.Where(a => a.ItsASerial)?.Select(a => a.WHS_LotItemId);

                        foreach (var itemGroup in LotsByWarehouseItem.AsParallel())
                        {
                            var TransferItem = Lst_Lots.Where(a => a.WHS_WarehouseItemId == itemGroup.Key);

                            var LotIds = TransferItem.Select(a => a.WHS_LotItemId);
                            var LocalLots = Warehouse_LotItem.Where(a => LotIds.Contains(a.Id));

                            if (LotIds.Count() != LocalLots.Count())
                            {
                                ModelState.AddModelError("", Resource.AnUnexpectedError + "*" + itemGroup.Key);
                                goto _return;
                            }

                            var WItem = LocalLots.First().Warehouse_Lot.WarehouseItem;
                            decimal CurrentQuantityGral = WItem.Quantity;


                            foreach (var item in TransferItem.AsParallel())
                            {
                                Warehouse_Historical Historical = new Warehouse_Historical();

                                var lot = LocalLots.SingleOrDefault(a => a.Id == item.WHS_LotItemId);

                                #region Manage movement history 
                                Historical.AddWarehouseHistorical(lot, (int)Enum_Sys_HistoricalTypeMovement.TransferenciaMasiva,
                                                                NewMassTransfer.Id,
                                                                lot.CurrentQuantity,
                                                                item.Quantity,
                                                                false,
                                                                CurrentUserId,
                                                                NewMassTransfer.Folio,
                                                                CurrentQuantityGral,
                                                                item.AverageCost,
                                                                item.AverageCost);
                                Warehouse_Historical.Add(Historical);
                                #endregion

                                #region manage reserve
                                var Reserved = lot.Warehouse_Reserved;

                                if (Reserved == null)
                                {
                                    Reserved = new Warehouse_Reserved();
                                    Reserved.UpdateWarehouseReserved(lot.Id,
                                                                     item.Quantity,
                                                                     0,
                                                                     (int)Enum_Sys_HistoricalTypeMovement.TransferenciaMasiva,
                                                                     NewMassTransfer.Id,
                                                                     CurrentUserId,
                                                                     true,
                                                                     true,
                                                                     Folio);
                                    Warehouse_Reserved.Add(Reserved);
                                }
                                else
                                    Reserved.UpdateWarehouseReserved(lot.Id, item.Quantity,
                                                                     Reserved.Quantity,
                                                                     (int)Enum_Sys_HistoricalTypeMovement.TransferenciaMasiva,
                                                                     NewMassTransfer.Id,
                                                                     CurrentUserId,
                                                                     false,
                                                                     true,
                                                                     Folio
                                                                     );
                                #endregion


                                
                                if (item.ItsASerial == false)
                                {
                                    decimal LotCurrentQuantity = lot.CurrentQuantity - item.Quantity;
                                    bool Finish = (LotCurrentQuantity <= 0);

                                    string SqlQueryLotUpdate = string.Format("UPDATE Tb_WHS_Warehouse_LotItem SET Finished=@Finish,CurrentQuantity=@LotCurrentQuantity,Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id=@LotItemId");
                                    Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        { "Finish",Finish?"1":"0"},
                                        { "LotCurrentQuantity",LotCurrentQuantity},
                                        { "LotItemId",lot.Id},
                                        { "UserId", CurrentUserId },
                                    };

                                    int lotsAfected = _Warehouse_LotItemRepository.ExecuteSqlCommand(SqlQueryLotUpdate, Parameters);
                                }




                                MassTransferItems.Add(new MassTransferItem()
                                {
                                    Tran_MassTransferId_FK = NewMassTransfer.Id,
                                    WHS_Start_WarehouseLotItemId_FK = lot.Id,
                                    Quantity = item.Quantity,
                                    RealQuantity = 0,
                                    Difference = 0,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now,
                                    Sys_TypeProductMassTransferId_FK = 1
                                });

                                CurrentQuantityGral-= item.Quantity;
                            }

                            //WarehouseItem
                            WItem.ChangeQuantityWarehouseItem(CurrentQuantityGral, CurrentUserId);
                        }

                        if (SeriesIds.Count() > 0)
                        {
                            string SqlQueryLotUpdate = string.Format("UPDATE Tb_WHS_Warehouse_LotItem SET Finished=1,CurrentQuantity=0,Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN({0})", string.Join(", ", SeriesIds));
                            Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        { "UserId", CurrentUserId },
                                    };

                            int lotsAfected = _Warehouse_LotItemRepository.ExecuteSqlCommand(SqlQueryLotUpdate, Parameters);

                        }


                        _MassTransferItemRepository.AddRange(MassTransferItems);
                        _Warehouse_HistoricalRepository.AddRange(Warehouse_Historical);
                        _Warehouse_ReservedRepository.AddRange(Warehouse_Reserved);

                    int NewMassTransferId = NewMassTransfer.Id;
                   var MassTranferToEdit= _MassTransferRepository.GetSingle(a => a.Id == NewMassTransferId);
                    MassTranferToEdit.Sys_MassTransferStatusId_FK = 1;
                    _MassTransferRepository.Edit(MassTranferToEdit);

                    _unitOfWork.Commit();

                    
                  
                    scope.Complete();

                    timer.Stop();

                    TimeSpan timeTaken = timer.Elapsed;
                    string foo = "Time taken: " + timeTaken.ToString(@"m\:ss\.fff");
                    Console.Error.WriteLine(foo);
                    return RedirectToAction("Index", "MassTransfer", new { Area = "Warehouses" });
                    
                }


            }
            catch (System.Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _return:
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.Transfer);
            GetViewBags((Enum_TypeMassTransfer)vm.TypeMassTransferId);
            return View(vm);
            
        }

        
        public ActionResult Reception(int Id)
        {
            MassTransferVM vm = new MassTransferVM();
            try
            {
                var MT = _MassTransferRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK==CurrentCompanyId);

                if (MT == null || MT.Sys_MassTransferStatusId_FK != 5)
                    return RedirectToAction("Index", "MassTransfer");

                vm = new MassTransferVM(MT,0);
                if (MT.IsInReception == false)
                {
                    MT.IsInReception = true;
                    MT.UserReceptionId_FK = CurrentUserId;
                    _MassTransferRepository.Edit(MT);
                    _unitOfWork.Commit();
                }
            }
            catch(Exception e) 
            { }

            ViewBag.TMA_AceptAll_MinQty = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.TMA_AceptAll_MinQty;
            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;

            ViewBag.Action = "Reception";
            ViewBag.Title = Resource.Receive + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;

            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Reception (MassTransferVM vm)
        {
            if (!ModelState.IsValid)
                goto _Return;

            var MassTranferData = _MassTransferRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Sys_MassTransferStatusId_FK==5);

            if (MassTranferData == null)
                return RedirectToAction("Index", "MassTransfer");

            if (MassTranferData.UserReceptionId_FK != null)
                if (MassTranferData.UserReceptionId_FK != CurrentUserId)
                    ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, "No se puede recibir esta reservada por: " + MassTranferData.User_Reception.FullName));

            if (MassTranferData == null || MassTranferData.Sys_MassTransferStatusId_FK != 5 || MassTranferData.Received_Date != null)
                return RedirectToAction("Index", "MassTransfer");

            if (!vm.Item.Any(a=>a.ToReceive>0))
                ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, "Debe capturar mínimo un Articulo como recibido"));

            if(vm.Item.Any(a=>a.ToReceive>a.Quantity))
                ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, "No puede recibir mas de lo enviado"));

            if (!ModelState.IsValid)
                goto _Return;

            var TempBackupItems = vm.Item;

            try
            {
               List<int>  ItemsToReceive = vm.Item.Select(a => a.ArticleId.Value).Distinct().ToList();

                List<WarehouseItem> _WarehouseItems_End = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == MassTranferData.WHS_End_WarehouseId_FK &&
                                                                           a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                           ItemsToReceive.Contains(a.Cat_ArticleId_FK))
                                                              .ToList();

                #region Agregar Items no existentye en almacen destino
               

                if (ItemsToReceive.Count() != _WarehouseItems_End.Count())
                {
                    List<WarehouseItem> NewWarehouseItems = new List<WarehouseItem>();

                   var ItemsInDB= _WarehouseItems_End.Select(a => a.Cat_ArticleId_FK).ToList();

                    var DIffItems = ItemsToReceive.ToList().Except(ItemsInDB);

                    foreach (var ItemGroup in DIffItems)
                    {
                        var ItemData = _WarehouseItems_End.FirstOrDefault(a => a.Cat_ArticleId_FK == ItemGroup);
                        if (ItemData == null)//No Found in warehouse END
                        {
                            NewWarehouseItems.Add(new WarehouseItem
                            {
                                Active = true,
                                Cat_ArticleId_FK = ItemGroup,
                                Quantity = 0,
                                WHS_WarehouseId_FK = MassTranferData.WHS_End_WarehouseId_FK,
                                MaxArticle = 0,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            });


                        }
                    }

                    if (NewWarehouseItems.Any())
                    {
                        _WarehouseItemRepository.AddRange(NewWarehouseItems);
                        _unitOfWork.Commit();

                    }
                }
                
                #endregion



                #region Repartir lotes 

                //var LotsToProcess = vm.Item.Where(a => a.Serialized == false && a.lst_LotItemId.Count > 1 && a.ToReceive>0);
                //var ItemsToRemove = LotsToProcess;
                //var NewItems = new List<MassTransferItemVM>();


                //if (LotsToProcess.Any())
                //{
                //    foreach(var item in ItemsToRemove)
                //        vm.Item.Remove(item);


                //    foreach (var item in LotsToProcess)
                //    {
                //        var ItemTemp = item;
                //        decimal Qty = item.ToReceive.Value;
                //        foreach (var lot in item.lst_LotItemId)
                //        {


                //        }
                //    }
                //}

                #endregion


                var LotsTOSearch = vm.Item.SelectMany(a => a.lst_LotItemId);



               
                if (!_MassTransferRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        a.Sys_MassTransferStatusId_FK == 5).Any())
                {
                    ModelState.AddModelError("", "Favor de validar que esta transferencia este en status Enviado");
                    goto _Return;

                }

                var TimeScope = new TimeSpan(0, 2, 0);

                if (User.IsInRole("Admin"))
                    TimeScope = new TimeSpan(0, 5, 0);

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, TimeScope))
                {
                

                    int NextFolio = _Warehouse_LotItemRepository.NextFolio();

                    _WarehouseItems_End = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == MassTranferData.WHS_End_WarehouseId_FK &&
                                                                         a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                         ItemsToReceive.Contains(a.Cat_ArticleId_FK))
                                                                    .ToList();


                    var _Warehouse_LotItem_Start = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == MassTranferData.WHS_Start_WarehouseId_FK &&
                                                                             a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                            LotsTOSearch.Contains(a.Id)
                                                                             )
                                                                .ToList();




                    var GroupByItem = vm.Item.GroupBy(a => a.ArticleId);


                    ICollection<Warehouse_LotItem> Lst_NewItemLots = new List<Warehouse_LotItem>();
                    foreach (var item in GroupByItem.AsParallel())
                    {
                        var Items = vm.Item.Where(a => a.ArticleId == item.Key);
             
                        var ItemData = _ArticleRepository.FindBy(a => a.Id == item.Key && a.Cat_CompanyId_FK==CurrentCompanyId)
                                                         .AsNoTracking()
                                                         .FirstOrDefault();
                        decimal AverageCost = ItemData.AverageCost;


                        var WarehouseItemToTransfer = _WarehouseItems_End.FirstOrDefault(a => a.Cat_ArticleId_FK == item.Key);
                        decimal MNovement = Items.Sum(a => a.ToReceive)??0;

                        decimal WarehouseItemCurrentQuantity = WarehouseItemToTransfer.Quantity;
                        decimal NewQuantity = WarehouseItemToTransfer.Quantity + MNovement;
                        WarehouseItemToTransfer.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                        _unitOfWork.Commit();

                        var GroupByLot = Items.GroupBy(a => a.LotId);
                        //ICollection<Warehouse_LotItem> ItemLots = new List<Warehouse_LotItem>();
                        var _Lots = GroupByLot.AsEnumerable();
                        foreach (var lot_Group in _Lots.AsParallel())
                        {
                            var Lots = Items.Where(a => a.LotId == lot_Group.Key && a.Quantity>0);
                            var lotTosearch = Lots.First();
                       var LotData= _Warehouse_LotItem_Start.FirstOrDefault(a => a.Id == lotTosearch._LotItemId);
                            
                            #region Creando Lotes almacen final

                            if(ItemData.Lot==false && ItemData.Serialized == false)
                            {
                                //SOlo inventario

                                ModelState.AddModelError("", "Favor de contactar a soporte, Tranferencia sin lote, no implementado..");
                                goto _Return;
                            }
                            else
                            {
                                //loteado y serializado
                                Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                NewWarehouseLot.AddWarehouseLot(WarehouseItemToTransfer.Id,
                                                                LotData.Warehouse_Lot.Lot,
                                                                LotData.Warehouse_Lot.TemporaryImport,
                                                                LotData.Warehouse_Lot.IntegratedCost,
                                                                LotData.Warehouse_Lot.UnitCost,
                                                                CurrentUserId);
                                _Warehouse_LotRepository.Add(NewWarehouseLot);
                                _unitOfWork.Commit();

              
                                decimal TempGeneralInitial = WarehouseItemCurrentQuantity;
                                foreach (var lot in Lots.AsParallel())
                                {
                                    var MTItem = MassTranferData.MassTransferItem.FirstOrDefault(a => a.Id == lot.Id);

                                    var LotItemOriginal = _Warehouse_LotItem_Start.FirstOrDefault(a => a.Id == lot._LotItemId);
                                    if (LotItemOriginal == null)
                                    {
                                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                                        goto _Return;
                                    }



                                    var ItemLot = new Warehouse_LotItem
                                    {
                                        WHS_WarehouseLotItem_ParentId_FK=LotItemOriginal.Id,
                                        WHS_WarehouseLotId_FK = NewWarehouseLot.Id,
                                        Folio = NextFolio,
                                        Quantity = LotItemOriginal.Quantity,
                                        CurrentQuantity=lot.ToReceive.Value,
                                        Shelf = string.IsNullOrEmpty(lot.Shelf) ? "A1" : lot.Shelf,
                                        Finished = false,
                                        ExpireDate = LotItemOriginal.ExpireDate,
                                        Created_User = CurrentUserId,
                                        Created_Date = DateTime.Now,
                                        NoSerie = LotItemOriginal.NoSerie
                                    };

                                    Warehouse_Historical Historical = new Warehouse_Historical();
                                    Historical.AddWarehouseHistorical(ItemLot, (int)Enum_Sys_HistoricalTypeMovement.TransferenciaMasiva, MassTranferData.Id, 0, ItemLot.CurrentQuantity, true, CurrentUserId, MassTranferData.Folio, TempGeneralInitial, AverageCost, AverageCost);
                                    ItemLot.Warehouse_Historical.Add(Historical);

                                    Lst_NewItemLots.Add(ItemLot);
                                    ///Actualizar reservados
                                    //_Warehouse_LotItemRepository.Add(ItemLot);
                                    var Reserved = LotItemOriginal.Warehouse_Reserved;
                                    Reserved.UpdateWarehouseReserved(LotItemOriginal.Id, lot.ToReceive.Value, Reserved.Quantity, (int)Enum_Sys_HistoricalTypeMovement.TransferenciaMasiva, MassTranferData.Id, CurrentUserId, false, false, MassTranferData.Folio);

                                    //string QuerySQL = "update Tb_Tran_MassTransferItem set RealQuantity=@ToReceive, Difference=@Difference,WHS_End_WarehouseLotItemId_FK=@LotItemEndId,Modified_User=@UserId,Modified_Date=(select GETDATE()) where Id=0";
                                  //  _unitOfWork.Commit();
                                    ///Historico de lotes nuevos en alamacen final
                      

                                    //Lst_Historical.Add(Historical);
                                    TempGeneralInitial += lot.ToReceive.Value;

                                    //Actualizar Item de trasnferencia
                                    MTItem.ToReceiveMassTransferItem(lot, ItemLot.Id, CurrentUserId);

                                    NextFolio++;
                                }
                                
                              
                            }



                            #endregion





                            _unitOfWork.Commit();
                        }

                    }
                    if (Lst_NewItemLots.Count > 0)
                    {
                        _Warehouse_LotItemRepository.AddRange(Lst_NewItemLots);
                        _unitOfWork.Commit();
                    }
                    //if (Lst_Historical.Count > 0)
                    //{
                    //    _Warehouse_HistoricalRepository.AddRange(Lst_Historical);
                    //    _unitOfWork.Commit();
                    //}

                    MassTranferData.ReceivedMassTransfer(MassTranferData.MassTransferItem.Any(a => a.Quantity != a.RealQuantity), CurrentUserId);

                    _unitOfWork.Commit();

               

                    scope.Complete();
                 


                }
                #region Policy
                int ERPOperation = 311;
                _IPolicyService.CreatePolicy(ERPOperation, MassTranferData.Id, CurrentCompanyId);
                #endregion
                return RedirectToAction("Index", "MassTransfer");
            }
            catch (Exception e)
            {
                if (!string.IsNullOrEmpty(e.Message) )
                {
                    if (e.Message.Contains( "An exception has been raised that is likely due to a transient failure. If you are connecting to a SQL Azure database consider using SqlAzureExecutionStrategy."))
                    {
                        ModelState.AddModelError("", "El proceso de transferencia esta sobre cargado, favor de intentar guardar nuevamente en unos minutos");
                        goto _Return;
                    }
                }
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

            }





            _Return:
            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;

            ViewBag.Action = "Reception";
            ViewBag.Title = Resource.Receive + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;
            ViewBag.TMA_AceptAll_MinQty = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.TMA_AceptAll_MinQty;
            return View("Create", vm);
        }


        #region Ajax
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetItemsByBranch(int BranchId, Enum_TypeMassTransfer Type_MassTransfer, int PageNumber=1)
        {
            List<MassTransferItemResultV2> Lst_Items = new List<MassTransferItemResultV2>();

            int ToTalPages = 0;
            try
            {
                int pageSize = 300;
                
                List<int> TypeItemsId = new List<int>();
                switch (Type_MassTransfer)
                {
                    case Enum_TypeMassTransfer.Indirecto:
                        TypeItemsId.Add(5);
                        break;
                    default:
                        TypeItemsId.Add(1);
                        TypeItemsId.Add(2);
                        break;
                }


                if(PageNumber==1)
                {
                    var TotalLots = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == BranchId &&
                                                           a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                           a.Article.Serialized == false &&
                                                           a.Active && a.Quantity > 0 &&
                                                           a.Article.ArticleTypeProduct.Any(b => TypeItemsId.Contains(b.Sys_TypeProductId_FK))
                                               ).Count();


                    ToTalPages = Helpers.Utilities.GetPaggingCount(TotalLots, pageSize);
                }


                var lotsItem = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == BranchId &&
                                                                    a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    a.Article.Serialized==false &&
                                                                    a.Active && a.Quantity > 0 &&
                                                                    a.Article.ArticleTypeProduct.Any(b => TypeItemsId.Contains(b.Sys_TypeProductId_FK))
                                                        )
                    .OrderBy(a=>a.Quantity)
                                                .Skip((PageNumber - 1) * pageSize)
                                                .Take(pageSize)
                                                .AsNoTracking()
                                                .ToList();

                
                foreach(var item in lotsItem.AsParallel())
                {
                    Lst_Items.Add
                      (new MassTransferItemResultV2()
                      {
                          Name = item.ArticleFullName,
                          Existence = item.Quantity,
                          ItemId = item.Cat_ArticleId_FK,
                          WarehouseItemIdOrLotItemId = item.Id,
                          ItsASerial = false
                      });
                }

                if (PageNumber == 1)
                {
                    var ToTalSeries = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId &&
                                                                     a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                     a.CurrentQuantity > 0 && a.Finished == false &&
                                                                     a.Warehouse_Lot.WarehouseItem.Article.Serialized == true &&
                                                                     a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => TypeItemsId.Contains(b.Sys_TypeProductId_FK))
                                                         ).Count();

                   int _ToTalPagesSeries= Helpers.Utilities.GetPaggingCount(ToTalSeries, pageSize);

                    if (_ToTalPagesSeries > ToTalPages)
                        ToTalPages = _ToTalPagesSeries;


                }
              


                var ItemSeries = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId &&
                                                                                a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                a.CurrentQuantity > 0 && a.Finished == false &&
                                                                                a.Warehouse_Lot.WarehouseItem.Article.Serialized == true &&
                                                                                a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => TypeItemsId.Contains(b.Sys_TypeProductId_FK))
                                                                    )
                    .OrderBy(a=>a.Folio)
                                                              .Skip((PageNumber - 1) * pageSize)
                                                            .Take(pageSize)
                                                            .AsNoTracking()
                                                            .ToList();


                foreach (var serial in ItemSeries.AsParallel())
                {
                    Lst_Items.Add(new MassTransferItemResultV2()
                    {
                        ItsASerial = true,
                        Name = serial.ArticleFullName,
                        Existence = 1,
                        ItemId = serial.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK,
                        WarehouseItemIdOrLotItemId = serial.Id,
                        Series = serial.NoSerie.Trim(),
                    });
                }




              

            }
            catch(Exception e)
            {
                return Json(0);
            }

            
            return Json(new { Data=Lst_Items , ToTalPages });
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult GetItemsByExcel()
        {
            List<MassTransferItemVM> MassTranferItems = new List<MassTransferItemVM>();

            try
            {
                int BranchId = Convert.ToInt32(Request.Form["Warehouse_Start_Id"]);

                if (Request.Files == null || Request.Files.Count == 0)
                    return Json(0);
                System.Web.HttpPostedFileBase ExcelItemFile = Request.Files[0];
                IExcelDataReader reader = ExcelReaderFactory.CreateReader(ExcelItemFile.InputStream);

                var conf = new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = a => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                };

                DataSet dataSet = reader.AsDataSet(conf);
                var dataTable = dataSet.Tables[0];

                List<MassTransferItemResultV2> ItemsToFind = new List<MassTransferItemResultV2>();

                foreach (DataRow row in dataTable.Rows.AsParallel())
                {
                    if (row == null)
                        continue;

                    try
                    {
                        string ArtCode = row.ItemArray[0].ToString().Trim();

                        int Qty = 0;
                        if(row.ItemArray[1]!=null)
                        {
                            if(!string.IsNullOrEmpty(row.ItemArray[1].ToString()))
                                Qty= Convert.ToInt32(row.ItemArray[1].ToString().Trim()); 
                        }
                        
                        string NoSerie = row.ItemArray[2].ToString().Trim();
                        ItemsToFind.Add(new MassTransferItemResultV2()
                        {
                            Series = NoSerie?.Replace(" ",""),
                            ItsASerial = !string.IsNullOrEmpty(NoSerie),
                            Name = ArtCode?.Replace(" ",""),
                            Existence = Qty,
                        });
                    }
                    catch (Exception e)
                    {

                        Console.Error.WriteLine(e.Message);
                    }
                }



                 var _SeriesToFind = ItemsToFind.Where(a => a.ItsASerial);

                if (_SeriesToFind.Count() > 0)
                {
                    IEnumerable<string> SeriesToFind = _SeriesToFind?.Select(a => a.Series).Distinct();

                    var Series = _Warehouse_LotItemRepository.FindBy(a => SeriesToFind.Contains(a.NoSerie) &&
                                                                     a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId&&
                                                                     a.Finished==false && a.CurrentQuantity>0
                                                                    ).AsNoTracking()
                                                                    .ToList();

                    foreach (var serie in _SeriesToFind)
                    {
                        var SerieData = Series.SingleOrDefault(a => serie.Series.Contains(a.NoSerie));

                        if (SerieData == null)
                        {
                            MassTranferItems.Add(new MassTransferItemVM()
                            {
                                Existence = 0,
                                ItemId = null,
                                Serialized = true,
                                ArticleFullName = serie.Name,
                                Series = serie.Series,
                                _LotItemId = null,
                                Message = string.Format("{0} | {1}=0", Resource.NoDataFound,Resource.CurrentQuantity)
                            });
                            continue;
                        }

                        MassTranferItems.Add(new MassTransferItemVM()
                        {
                            Existence = SerieData.CurrentQuantity,
                            ItemId = SerieData.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK,
                            Serialized = true,
                            ArticleFullName = SerieData.ArticleFullName,
                            Series = serie.Series,
                            _LotItemId = SerieData.Id,
                            Quantity = 1

                        });

                    }

                }

                var WhsItemsToFind = ItemsToFind.Where(a => a.ItsASerial == false);
                IEnumerable<string> itemsLotToFind = WhsItemsToFind.Select(a => a.Name).ToList();

                if (itemsLotToFind.Count() > 0)
                {
                    itemsLotToFind = itemsLotToFind.Distinct();

                    var WshItemsData = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == BranchId &&
                                                           a.Quantity > 0 &&
                                                           itemsLotToFind.Contains(a.Article.Code))
                                             .AsNoTracking()
                                             .ToList();

                    foreach (var itemCode in WhsItemsToFind)
                    {
                        var ItemData = WshItemsData.SingleOrDefault(a => a.Article.Code == itemCode.Name);

                        if (ItemData == null)
                        {
                            MassTranferItems.Add(new MassTransferItemVM()
                            {
                                Existence = 0,
                                ItemId = null,
                                Serialized = false,
                                ArticleFullName = itemCode.Name,
                                Series = "",
                                _LotItemId = null,
                                Message = Resource.NoDataFound
                            });
                            continue;
                        }


                        MassTranferItems.Add(new MassTransferItemVM()
                        {
                            Existence = ItemData.Quantity,
                            ItemId = ItemData.Id,
                            Serialized = false,
                            ArticleFullName = ItemData.ArticleFullName,
                            Series = "",
                            _LotItemId = null,
                            Quantity = itemCode.Existence,
                            Message = (ItemData.Quantity < itemCode.Existence ? Resource.QuantityExceedsInventory : "")
                        });

                    }
                }
            }
            catch (Exception e)
            {

                return Json(0);
            }

            MassTransferVM vm = new MassTransferVM
            {
                Item = MassTranferItems
            };
            return PartialView("pvTBody", vm);

        }
        #endregion

        #region Private
        private void GetViewBags(Enum_TypeMassTransfer Type)
        {

            ViewBag.TypeMassTransfer= _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false);
            ViewBag.TMA_AceptAll_MinQty = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.TMA_AceptAll_MinQty;
            switch (Type)
            {
                case Enum_TypeMassTransfer.Surtido:// SURTIDO
                    //return RedirectToAction("CreateSol", new { type = (int)Type });
                case Enum_TypeMassTransfer.Sucursal: // SUCURSAL

                    if (User.IsInRole("POS_Vendedor"))
                    {
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    }
                    else
                    if (User.IsInRole("POS_Supervisor"))
                    {
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    }
                    break;
                case Enum_TypeMassTransfer.Distribucion:// DISTRIBUCION   
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    break;
                case Enum_TypeMassTransfer.Traspaso:// TRASPASO  
                    if (User.IsInRole("POS_Vendedor"))
                    {
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    }
                    else
                    if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                    {
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    }
                    break;
                case Enum_TypeMassTransfer.Garantia:// GARANTIA  
                    if (User.IsInRole("POS_Vendedor"))
                    {
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    }
                    else
                    if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                    {
                        ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    }
                    break;
                case Enum_TypeMassTransfer.Indirecto:// Indirectos  
                                                     //Almacen Indirectos
                    ViewBag.Warehouse = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, true, null, "7");
                    break;
            }
        }


        #endregion
    }
}