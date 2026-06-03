using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TranformationMaterials;
using ITNS.ERP.Web.ViewModels.PickingList;
using ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;


namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class TransformationMaterialsController : BaseController
    {

        #region Properties          
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseTypeProduct> _WarehouseTypeProductRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversion;
        private readonly IEntityBaseRepository<TransformationMaterial> _TransformationMaterialRepository;
        private readonly IEntityBaseRepository<TransformationMaterialItem> _TransformationMaterialItemRepository;
        private readonly IEntityBaseRepository<TransformationMaterialItemLot> _TransformationMaterialItemLotRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Model.Adjust> _AdjustRepository;
        protected readonly IComboBox _IComboBox;

        protected readonly PolicyService _PolicyService;

        #endregion

        #region Constructor 
        public TransformationMaterialsController(
            IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseTypeProduct> WarehouseTypeProductRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversion
            , IEntityBaseRepository<TransformationMaterial> TransformationMaterialRepository
            , IEntityBaseRepository<TransformationMaterialItem> TransformationMaterialItemRepository
            , IEntityBaseRepository<TransformationMaterialItemLot> TransformationMaterialItemLotRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , PolicyService IPolicyService
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _WarehouseRepository = WarehouseRepository;
            _WarehouseTypeProductRepository = WarehouseTypeProductRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _ArticleRepository = ArticleRepository;
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _UnitOfMeasureConversion = UnitOfMeasureConversion;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _TransformationMaterialRepository = TransformationMaterialRepository;
            _TransformationMaterialItemRepository = TransformationMaterialItemRepository;
            _TransformationMaterialItemLotRepository = TransformationMaterialItemLotRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _AdjustRepository = AdjustRepository;
            _PolicyService = IPolicyService;
        }
        #endregion

        #region Actions

        // GET: Warehouses/TransformationMaterials
        public ActionResult Index()
        {
            List<TransformationMaterialVM> lst = new List<TransformationMaterialVM>();
            try
            {
                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                _TransformationMaterialRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                                      a.Created_Date < DateEnd &&
                                                                      a.Cat_CompanyId_FK == CurrentCompanyId
                                                                      ).ToList().ForEach(item => lst.Add(new TransformationMaterialVM(item)));



      

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo Transformation;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch 
            {

                
            }
            List<int> TypeArticle = new List<int>
            {
                1,
                2
            };
            ViewBag.cmbFinishedProduct_selected = null;
            ViewBag.RawMaterial_selected = null;
            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Articles = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeArticle, true);

            //ViewBag.ActionMenuUrl = "/Warehouses/TransformationMaterials";
            //ViewBag.ActionMenuOperation = "Detail";

            return View(lst);
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd,int? cmbWarehouse, List<int> cmbRawMaterial, List<int> cmbFinishedProduct)
        {
            List<TransformationMaterialVM> lst = new List<TransformationMaterialVM>();
            try
            {

                var data = _TransformationMaterialRepository.GetTransformationMaterial(CurrentCompanyId, DateStart, DateEnd, cmbWarehouse);

                if (cmbRawMaterial != null && cmbRawMaterial.Count() > 0)
                    data = data.Where(a => a.TransformationMaterialItem.Where(b => b.ItIsMaterialRaw && cmbRawMaterial.Contains(b.ArticleId_FK)).Any()).ToList();

                if (cmbFinishedProduct != null && cmbFinishedProduct.Count() > 0)
                    data = data.Where(a => a.TransformationMaterialItem.Where(b => !b.ItIsMaterialRaw && cmbFinishedProduct.Contains(b.ArticleId_FK)).Any()).ToList();

                foreach (var item in data)
                    lst.Add(new TransformationMaterialVM(item));



                ViewBag.cmbFinishedProduct_selected = cmbFinishedProduct;
                ViewBag.RawMaterial_selected = cmbRawMaterial;
            }
            catch 
            {

                
            }
            List<int> TypeArticle = new List<int>
            {
                1,
                2
            };

            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Articles = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeArticle,true);
            //ViewBag.ActionMenuUrl = "/Warehouses/TransformationMaterials";
            //ViewBag.ActionMenuOperation = "Detail";

            return View(lst);
        }

        public ActionResult Create()
        {
            TransformationMaterialVM vM = new TransformationMaterialVM
            {
                UserCreate = CurrentUserFullName,
                CreateDate = DateTime.Now
            };

            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true,CurrentUserWarehouseId,null);
            ViewBag.TransformationMaterialMerma = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.TransformationMaterialMerma;


            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Warehouses/TransformationMaterials";
            //ViewBag.ActionMenuOperation = "Write";

            return View(vM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TransformationMaterialVM vM)
        {
            try
            {
                int NewAdjust_ID = 0;

                foreach (var item in vM.Product_MP)
                {
                    if (item.JsonLots != "" && item.JsonLots != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                        Deserialize<List<TransformationMaterialItemLotVM>>(item.JsonLots);

                        if (ListItem != null)
                            item.Lst_TransformationMaterialItemLotVM = ListItem;

                        if (item.Lst_TransformationMaterialItemLotVM != null)
                        {
                            foreach (var item2 in item.Lst_TransformationMaterialItemLotVM.Where(a => a.Quantity > 0))
                            {

                                var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId);
                                if (Lots.CurrentQuantity <= 0 && Lots.CurrentQuantity <= item2.Quantity)
                                    ModelState.AddModelError("", Resource.ErrorPicking);

                                if (Lots.Consolidated == true)
                                    ModelState.AddModelError("", Resource.ErrorPickingConsolidated);

                                if (Lots.Finished)
                                    ModelState.AddModelError("", string.Format("{0}:{1} {2}({3})", Resource.Error, Resource.Lot, Resource.Finished, Lots.Warehouse_Lot.Lot));

                            }
                        }
                    }
                }

                if (_CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.TransformationMaterialMerma == false)
                {

                    foreach (var item in vM.Product_PT)
                    {
                        if (item.JsonLots != "" && item.JsonLots != null)
                        {
                            var ListItem = new JavaScriptSerializer().
                            Deserialize<List<TransformationMaterialItemLotVM>>(item.JsonLots);

                            if (ListItem != null)
                                item.Lst_TransformationMaterialItemLotVM = ListItem;

                            if (item.Lst_TransformationMaterialItemLotVM != null)
                            {
                                foreach (var item2 in item.Lst_TransformationMaterialItemLotVM.Where(a => a.Quantity > 0))
                                {
                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item2.LotId);

                                    if (Lots.Finished)
                                        ModelState.AddModelError("", string.Format("{0}:{1} {2}({3})", Resource.Error, Resource.Lot, Resource.Finished, Lots.Warehouse_Lot.Lot));

                                }
                            }
                        }
                    }



                    if (vM.Product_MP.Sum(a => a.Amount) != vM.Product_PT.Sum(a => a.Amount))
                        ModelState.AddModelError("", Resource.ErrorTotalConvertMaterials);

                    if (vM.Product_PT.Sum(a => a.PercentageUnitCost) < 100)
                        ModelState.AddModelError("Product_PT", Resource.TheSumOfTheValuesMustBe + " 100 %");

                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {

                        decimal? BoxAverangeWeight = null,
                            TotalQuantityMP = vM.Product_MP.Where(a => a.Amount > 0).Sum(a => a.Amount),
                            TotalQuantityPT = vM.Product_PT.Where(a => a.Amount > 0).Sum(a => a.Amount);

                        TransformationMaterial NewTransformationMaterial = new TransformationMaterial();
                        int CurrentFolio = _TransformationMaterialRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        vM.Folio = CurrentFolio;
                        
                        NewTransformationMaterial.UpdateTransformationMaterials(vM, CurrentCompanyId, CurrentUserId, true);
                        _TransformationMaterialRepository.Add(NewTransformationMaterial);
                        _unitOfWork.Commit(); 
                        #region Material Raw 
                        foreach (var itemMP in vM.Product_MP.Where(a => a.Amount > 0))
                        {
                            TransformationMaterialItem ItemTransformationMaterial = new TransformationMaterialItem()
                            {
                                TransformationMaterialId_FK = NewTransformationMaterial.Id,
                                ArticleId_FK = itemMP.ArticleId.Value,
                                UnitOfMeasurementId_FK = itemMP.UMId.Value,
                                Quantity = itemMP.Amount.Value,
                                Comments = itemMP.Comments,
                                UnitCost = itemMP.AverageCost,
                                ItIsMaterialRaw = true,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                ReceptionDate= DateTime.Now,
                                ExpireDate=DateTime.Now
                            };

                            ICollection<TransformationMaterialItemLot> TransformationMaterialItemLots = new List<TransformationMaterialItemLot>();

                            foreach (var lotsItem in itemMP.Lst_TransformationMaterialItemLotVM.Where(a => a.Quantity > 0))
                            { 

                                var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == lotsItem.LotId.Value, a => a.Warehouse_Lot.WarehouseItem.Article);
                                BoxAverangeWeight = Lots.BoxAverangeWeight;
                                TransformationMaterialItemLots.Add(new TransformationMaterialItemLot()
                                {
                                    TransformationMaterialItemId_FK = ItemTransformationMaterial.Id,
                                    WHS_WarehouseLotItemId_FK = Lots.Id,// lotsItem.WHS_WarehouseLotItemId.Value,
                                    Quantity = lotsItem.Quantity.Value,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                });

                                decimal LotItem_initial = Lots.CurrentQuantity;
                                decimal GralQuantity = Lots.Warehouse_Lot.WarehouseItem.Quantity;

                                Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - lotsItem.Quantity.Value, CurrentUserId);
                                Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - lotsItem.Quantity.Value, CurrentUserId);

                                _Warehouse_LotItemRepository.Edit(Lots);

                                #region Historical
                                Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                                NewLotHistorical.AddWarehouseHistorical(Lots, 9, NewTransformationMaterial.Id, LotItem_initial, lotsItem.Quantity.Value, false, CurrentUserId, NewTransformationMaterial.Folio, GralQuantity, Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost, Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost);
                                _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                                #endregion
                            }

                            ItemTransformationMaterial.TransformationMaterialItemLot = TransformationMaterialItemLots;
                            //TransformationMaterialItems.Add(ItemTransformationMaterial);
                            _TransformationMaterialItemRepository.Add(ItemTransformationMaterial);
                            _unitOfWork.Commit();

                        }
                        #endregion

                        #region newLots
                        decimal? TotalBoxAverangeWeightPT = null;
                        if (BoxAverangeWeight != null)
                            TotalBoxAverangeWeightPT = (BoxAverangeWeight * TotalQuantityMP) / TotalQuantityPT;

                        ICollection<TransformationMaterialItem> TransformationMaterialPTItems = new List<TransformationMaterialItem>();
                        foreach (var itemPT in vM.Product_PT.Where(a => a.Amount > 0))
                        {
                            TransformationMaterialItem PT = new TransformationMaterialItem
                            {
                                TransformationMaterialId_FK = NewTransformationMaterial.Id,
                                ArticleId_FK = itemPT.ArticleId.Value,
                                Comments = itemPT.Comments,
                                Quantity = itemPT.Amount.Value,
                                UnitOfMeasurementId_FK = itemPT.UMId.Value,
                                ItIsMaterialRaw = false,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                UnitCost = itemPT.UnitCost == null ? vM.Product_MP.FirstOrDefault().AverageCost : itemPT.UnitCost,
                                PercentageUnitCost = itemPT.PercentageUnitCost,
                                ReceptionDate = itemPT.ReceptionDate,
                                ExpireDate = itemPT.ExpireDate

                            };


                            if (itemPT.Lst_TransformationMaterialItemLotVM != null && itemPT.Lst_TransformationMaterialItemLotVM.Count > 0)
                            {


                                ICollection<TransformationMaterialItemLot> TransformationMaterialItemLots = new List<TransformationMaterialItemLot>();

                                foreach (var lotsItem in itemPT.Lst_TransformationMaterialItemLotVM.Where(a => a.Quantity > 0))
                                {


                                    var Lots = _Warehouse_LotItemRepository.GetSingle(a => a.Id == lotsItem.LotId.Value, a => a.Warehouse_Lot.WarehouseItem.Article);

                                    TransformationMaterialItemLots.Add(new TransformationMaterialItemLot()
                                    {
                                        TransformationMaterialItemId_FK = PT.Id,
                                        WHS_WarehouseLotItemId_FK = Lots.Id,// lotsItem.WHS_WarehouseLotItemId.Value,
                                        Quantity = lotsItem.Quantity.Value,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId
                                    });

                                    decimal LotItem_initial = Lots.CurrentQuantity;
                                    decimal GralQuantity = Lots.Warehouse_Lot.WarehouseItem.Quantity;

                                    Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity + lotsItem.Quantity.Value, CurrentUserId);
                                    Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity + lotsItem.Quantity.Value, CurrentUserId);

                                    _Warehouse_LotItemRepository.Edit(Lots);

                                    #region Historical
                                    Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                                    NewLotHistorical.AddWarehouseHistorical(Lots, 9, NewTransformationMaterial.Id, LotItem_initial, lotsItem.Quantity.Value, true, CurrentUserId, NewTransformationMaterial.Folio, GralQuantity, Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost, Lots.Warehouse_Lot.WarehouseItem.Article.AverageCost);
                                    _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                                    #endregion
                                }

                                PT.TransformationMaterialItemLot = TransformationMaterialItemLots;
                                ;


                            }
                            else
                            {
                                int WHS_WarehouseLotItemId = 0;
                                int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                                int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);
                                var Article = _ArticleRepository.GetSingle(a => a.Id == itemPT.ArticleId.Value);

                                #region WarehouseItem
                                var WarehouseItem = _WarehouseItemRepository
                                    .GetSingle(a =>
                                        a.Cat_ArticleId_FK == Article.Id
                                        && a.WHS_WarehouseId_FK == vM.WarehouseId.Value
                                    );
                                if (WarehouseItem == null)
                                {
                                    WarehouseItem = new WarehouseItem();
                                    WarehouseItem.AddWarehouseItem(vM.WarehouseId.Value, Article.Id, itemPT.Amount.Value, CurrentUserId); 
                                    _WarehouseItemRepository.Add(WarehouseItem);
                                }
                                else
                                {
                                    decimal NewQuantity = WarehouseItem.Quantity + itemPT.Amount.Value;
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
                                            LotItem.Warehouse_Lot.UnitCost = itemPT.UnitCost == null ? vM.Product_MP.FirstOrDefault().AverageCost.Value : itemPT.UnitCost.Value;
                                            LotItem.Quantity += itemPT.Amount.Value;
                                            LotItem.CurrentQuantity += itemPT.Amount.Value;
                                            LotItem.ExpireDate = itemPT.ExpireDate;
                                            NewWarehouseLot.IntegratedCost = true;
                                        }
                                    }
                                    else
                                    {
                                        NewWarehouseLot.AddWarehouseLot(WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId, TotalBoxAverangeWeightPT);
                                        NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Quantity = itemPT.Amount.Value;
                                        NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().CurrentQuantity = itemPT.Amount.Value;
                                        NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().ExpireDate = itemPT.ExpireDate;
                                        NewWarehouseLot.UnitCost = itemPT.UnitCost == null ? vM.Product_MP.FirstOrDefault().AverageCost.Value : itemPT.UnitCost.Value;
                                        NewWarehouseLot.IntegratedCost = true;
                                        _Warehouse_LotRepository.Add(NewWarehouseLot);
                                    }
                                }
                                else
                                {

                                    NewWarehouseLot.AddWarehouseLot(WarehouseItem.Id, (Article.Lot ? NextLot : 0), FolioLotItem, CurrentUserId, TotalBoxAverangeWeightPT);
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Quantity = itemPT.Amount.Value;
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().CurrentQuantity = itemPT.Amount.Value;
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().ExpireDate = itemPT.ExpireDate;
                                    NewWarehouseLot.UnitCost = itemPT.UnitCost == null ? vM.Product_MP.FirstOrDefault().AverageCost.Value : itemPT.UnitCost.Value;
                                    NewWarehouseLot.IntegratedCost = true;
                                    _Warehouse_LotRepository.Add(NewWarehouseLot);
                                }


                                _unitOfWork.Commit();

                                WHS_WarehouseLotItemId = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Id;
                                #endregion


                                #region Article AverageCost

                                //decimal NewAverageCost = CurrentAverageCost;
                                ////if (PO.IntegratedCost == false)
                                ////{
                                //decimal UnitCost = NewWarehouseLot.UnitCost;
                                //decimal AddQuantity = NewWarehouseLot.Warehouse_LotItem.Sum(a => a.Quantity);
                                //var AverageCost = UnitCost * AddQuantity;

                                //NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + AddQuantity + Reserved);

                                //Article.AverageCost = NewAverageCost;


                                ////}

                                #endregion
                                #region Warehouse_Historical
                                foreach (var item2 in NewWarehouseLot.Warehouse_LotItem)
                                {
                                    if (!Article.Lot && !Article.Serialized)
                                    {
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        decimal CurrentQuantity = item2.CurrentQuantity - itemPT.Amount.Value;
                                        decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - itemPT.Amount.Value;
                                        NewHistorical.AddWarehouseHistorical(item2, 9, NewTransformationMaterial.Id, CurrentQuantity, itemPT.Amount.Value, true, CurrentUserId, NewTransformationMaterial.Folio, GeneralCurrentQuantity, Article.AverageCost, Article.AverageCost);
                                        _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    }
                                    else
                                    {
                                        decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - itemPT.Amount.Value;
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        NewHistorical.AddWarehouseHistorical(item2, 9, NewTransformationMaterial.Id, 0, item2.Quantity, true, CurrentUserId, NewTransformationMaterial.Folio, GeneralCurrentQuantity, Article.AverageCost, Article.AverageCost);
                                        _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    }
                                }
                                #endregion
                                _unitOfWork.Commit();
                                #region TransfromationMaterial NewLots
                                List<TransformationMaterialItemLot> Lst_TransformationMaterialItemLot = new List<TransformationMaterialItemLot>
                                    {
                                        new TransformationMaterialItemLot()
                                        {
                                            TransformationMaterialItemId_FK = PT.Id,
                                            Quantity = PT.Quantity,
                                            WHS_WarehouseLotItemId_FK = WHS_WarehouseLotItemId,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId
                                        }
                                    };
                                PT.TransformationMaterialItemLot = Lst_TransformationMaterialItemLot;
                                #endregion
                            }
                            _TransformationMaterialItemRepository.Add(PT);
                            _unitOfWork.Commit();

                        }

                        decimal NewValue = vM.Product_PT.Sum(a => a.Amount.Value) - vM.Product_MP.Sum(a => a.Amount.Value);
                        decimal NewAmount = vM.Product_PT.Sum(a => a.Amount.Value * a.UnitCost.Value) - vM.Product_MP.Sum(a => a.Amount.Value * a.AverageCost.Value);
                        if (NewAmount != 0 || NewValue!=0)
                        {
                            #region Adjust
                            NewValue = NewValue == 0 ? 1 : NewValue;
                            decimal NewUnitCost = NewAmount/ NewValue;
                            int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                            var MP = vM.Product_MP[0].Lst_TransformationMaterialItemLotVM[0].LotId.Value;
                            var LotItemOriginal =  _Warehouse_LotItemRepository.GetSingle(a => a.Id == MP, a => a.Warehouse_Lot.WarehouseItem.Article);
                            Adjust NewAdjust = new Adjust();
                            var Total = vM.Product_PT.Sum(a => a.Amount.Value);
                            NewAdjust.AddAdjust(Folio, LotItemOriginal, true, vM.Product_MP[0].AverageCost.Value, Total, CurrentCompanyId, CurrentUserId);
                            //if (NewAmount < 0 && NewValue>0)
                            //{
                            //    NewValue = NewValue * -1; 
                            //}
                            if (NewAmount > 0)
                            {
                                NewAdjust.CurrentQuantity = NewValue > 0? NewValue : NewValue *-1;
                                NewAdjust.NewQuantity = 0;
                            }
                            else
                            {
                                NewAdjust.NewQuantity = NewValue > 0 ? NewValue : NewValue * -1;
                                NewAdjust.CurrentQuantity = 0;
                            }
                            NewAdjust.AverageCost = NewUnitCost<0? NewUnitCost*-1: NewUnitCost;

                            _AdjustRepository.Add(NewAdjust);

                            _unitOfWork.Commit();

                            #endregion

                            #region Historical 

                            Warehouse_Historical HistoricalAjust = new Warehouse_Historical();
                            HistoricalAjust.AddWarehouseHistorical(LotItemOriginal, 4, NewAdjust.Id, 0, NewValue < 0 ? NewValue*-1 : NewValue, NewAmount > 0 ? true : false, CurrentUserId, NewAdjust.Folio, Total, NewAdjust.AverageCost, NewAdjust.AverageCost);
                            _Warehouse_HistoricalRepository.Add(HistoricalAjust);

                            #endregion

                            #region Policy

                            NewAdjust_ID = NewAdjust.Id;
                            #endregion
                        }

                        #endregion

                        scope.Complete();
                    }

                    if (NewAdjust_ID != 0)
                    { 
                        int ERPOperation = 320;
                        _PolicyService.CreatePolicy(ERPOperation, NewAdjust_ID, CurrentCompanyId,2);
                    }

                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            { 
            }
            //ViewBag.ActionMenuUrl = "/Warehouses/TransformationMaterials";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Action = "Create";
            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TransformationMaterialMerma = _CompanyRepository.GetSingle(s=> s.Id==CurrentCompanyId, i=> i.CompanySystemAlteration).CompanySystemAlteration.TransformationMaterialMerma;
            return View(vM);
        }

        public ActionResult Detail(int Id)
        {
            TransformationMaterialVM vm = new TransformationMaterialVM();
            try
            {
                var data = _TransformationMaterialRepository.GetSingle(a => a.Id == Id);
                vm = new TransformationMaterialVM(data);

            }
            catch 
            {

                
            }
            //ViewBag.ActionMenuUrl = "/Warehouses/TransformationMaterials";
            //ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Action = "Detail";
            return View("Create",vm);
        }

        
        public ActionResult ConvertProductClearance()
        {
            ViewBag.Items = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId,new List<int>() {2},true);
            return View("ConvertProductClearance");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConvertProductClearance(ConvertProductClearanceVM vm)
        {
            try
            {
                var ItemDataToCOnvert = _ArticleRepository.GetSingle(a => a.Id == vm.ItemId);
                
                var LotsToConvert= _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == vm.ItemId &&
                                                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId&&
                                                        a.Finished==false && a.CurrentQuantity>0
                                                        ).ToList();

                if(ItemDataToCOnvert==null || LotsToConvert.Count() == 0)
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                    goto _return;
                }


                var Warehouses = LotsToConvert.GroupBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK);

                int CurrentFolio = _TransformationMaterialRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                decimal ItemAverageCost = ItemDataToCOnvert.AverageCost;

                List<TransformationMaterial> Lst_NewTransformationMaterial = new List<TransformationMaterial>();
                foreach (var warehouse in Warehouses.AsParallel())
                {
                    var LotsToConvertBYWarehouse = LotsToConvert.Where(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == warehouse.Key).ToList();

                    TransformationMaterial NewTransformationMaterial = new TransformationMaterial();

                    TransformationMaterialVM CVM = new TransformationMaterialVM
                    {
                        Folio = CurrentFolio,
                    };
                    NewTransformationMaterial.UpdateTransformationMaterials(CVM, CurrentCompanyId, CurrentUserId, true);


                    TransformationMaterialItem ItemTransformationMaterial = new TransformationMaterialItem()
                    {
                        ArticleId_FK = ItemDataToCOnvert.Id,
                        UnitOfMeasurementId_FK = ItemDataToCOnvert.Cat_UnitOfMeasureId_FK,
                        Quantity = LotsToConvertBYWarehouse.Sum(a => a.CurrentQuantity),
                        Comments = "",
                        UnitCost = ItemAverageCost,
                        ItIsMaterialRaw = true,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        ReceptionDate = DateTime.Now,
                        ExpireDate = DateTime.Now,
                    };

                    ICollection<TransformationMaterialItemLot> TransformationMaterialItemLots = new List<TransformationMaterialItemLot>();
                    foreach (var Lots in LotsToConvertBYWarehouse)
                    {

                        TransformationMaterialItemLots.Add(new TransformationMaterialItemLot()
                        {
                            WHS_WarehouseLotItemId_FK = Lots.Id,// lotsItem.WHS_WarehouseLotItemId.Value,
                            Quantity = Lots.CurrentQuantity,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        });

                        decimal LotItem_initial = Lots.CurrentQuantity;
                        decimal GralQuantity = Lots.Warehouse_Lot.WarehouseItem.Quantity;

                        Lots.UpdateWarehouseLotItemValue(Lots.CurrentQuantity - Lots.CurrentQuantity, CurrentUserId);
                        Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(Lots.Warehouse_Lot.WarehouseItem.Quantity - Lots.CurrentQuantity, CurrentUserId);

                        _Warehouse_LotItemRepository.Edit(Lots);

                        #region Historical
                        Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                        NewLotHistorical.AddWarehouseHistorical(Lots, 9, NewTransformationMaterial.Id, LotItem_initial, Lots.CurrentQuantity, false, CurrentUserId, NewTransformationMaterial.Folio, GralQuantity, ItemAverageCost, ItemAverageCost);
                        _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                        #endregion
                    }
                    ItemTransformationMaterial.TransformationMaterialItemLot = TransformationMaterialItemLots;

                    List<TransformationMaterialItem> Lst_TransformationMaterialItem = new List<TransformationMaterialItem>
                    {
                        ItemTransformationMaterial
                    };

                    NewTransformationMaterial.TransformationMaterialItem = Lst_TransformationMaterialItem;
                    Lst_NewTransformationMaterial.Add(NewTransformationMaterial);
                    CurrentFolio++;
                }

                
                

                

            }
            catch 
            {

                
            }
            _return:
            ViewBag.Items = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, new List<int>() { 2 }, true);
            return View("ConvertProductClearance");
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetArticlesByWarehouse(int WarwehouseId, int? MP )
        {
            try
            {


                var Articles = _WarehouseItemRepository
                    .FindBy(a =>
                            a.WHS_WarehouseId_FK == WarwehouseId &&
                            a.Article.Active &&
                           ((a.Quantity != 0 && MP==1) || MP==0 || MP == null) &&
                            a.Article.ArticleTypeProduct
                            .Any(
                                    b => b.Sys_TypeProductId_FK == 1 || b.Sys_TypeProductId_FK == 2) 
                                    );

                if (Articles == null)
                    return Json(0);

                List<SelectListItem> Lst_Articles = new List<SelectListItem>();

                foreach (var item in Articles)
                {
                    Lst_Articles.Add(new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Article.Code, item.Article.Name)
                        ,
                        Value = item.Cat_ArticleId_FK.ToString()
                    });
                }

                return Json(Lst_Articles);

            }
            catch 
            {

                return Json(0);
            }

        }

        public ActionResult GetLotSForArticle(int WarehouseId, int ArticleId, bool IsItMP)
        {
            List<TransformationMaterialItemLotVM> Lot = new List<TransformationMaterialItemLotVM>();

            //TODO
            try
            {
                var data = _Warehouse_LotRepository
                    .FindBy(a =>
                        a.WarehouseItem.Cat_ArticleId_FK == ArticleId
                        && a.WarehouseItem.WHS_WarehouseId_FK == WarehouseId
                        && a.Warehouse_LotItem.Any(b => b.CurrentQuantity > 0 && b.Consolidated != true && !b.Finished)
                        && a.IntegratedCost == true
                    )
                    .OrderByDescending(a => a.Lot);

                if (data == null)
                    return Json(0);

                foreach (var item in data)
                    foreach (var item2 in item.Warehouse_LotItem.Where(a => a.Consolidated != false))
                        Lot.Add(new TransformationMaterialItemLotVM(item2, item.Lot));

                if (Lot.Count() == 0)
                    return Json(2);

                return PartialView((IsItMP ? "pvTbodyModalDTMP" : "pvTbodyModalDTPT"), Lot);
                
            }
            catch
            {
                return Json(0);
            }
        }


        [HttpPost]
        public ActionResult GetUnitMeasurement(int ArticleId)
        {

            try
            {
                var id_unit = _ArticleRepository.GetSingle(a => a.Id == ArticleId);
                if (id_unit == null)
                    return Json(0);

                var UnitMeasurement = _UnitOfMeasureConversion.FindBy(a => a.Active == true && a.UM_Base_UnitOfMeasureId_FK == id_unit.Cat_UnitOfMeasureId_FK);

                return Json(GetUM(UnitMeasurement, id_unit.Cat_UnitOfMeasureId_FK));

            }
            catch { return Json(0); }

        }


      

        #endregion

        #region Private
        private IEnumerable<SelectListItem> GetUM(IQueryable<UnitOfMeasureConversion> data, int Cat_UnitOfMeasureId_FK)
        {
            foreach (var item in data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.UM_Convert_UnitOfMeasure.Code, item.UM_Convert_UnitOfMeasure.Name),
                    Value = item.Id.ToString(),
                    Selected = (item.UM_Base_UnitOfMeasureId_FK == Cat_UnitOfMeasureId_FK && item.UM_Convert_UnitOfMeasureId_FK == Cat_UnitOfMeasureId_FK)
                };
            }
        }
        #endregion

    }
}