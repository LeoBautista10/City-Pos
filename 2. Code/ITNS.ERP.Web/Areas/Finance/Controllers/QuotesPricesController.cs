using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions; 
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model; 
using ITNS.ERP.Web.Helpers; 
using ITNS.ERP.Web.ViewModels.Finance.QuotesPrices;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic; 
using System.Linq; 
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class QuotesPricesController : BaseController
    {
        #region Properties  
        private readonly IEntityBaseRepository<Tariff> _TariffRepository;
        private readonly IEntityBaseRepository<Import> _ImportRepository;
        private readonly IEntityBaseRepository<Freight> _FreightRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public QuotesPricesController(
            IEntityBaseRepository<Tariff> TariffRepository
            , IEntityBaseRepository<Import> ImportRepository
            , IEntityBaseRepository<Freight> FreightRepository
            , IEntityBaseRepository<Class> ClassRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<PurchaseOrderItem> PurchaseOrderItemRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IComboBox IComboBox
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _TariffRepository = TariffRepository;
            _ImportRepository = ImportRepository;
            _FreightRepository = FreightRepository;
            _ClassRepository = ClassRepository;
            _WarehouseRepository = WarehouseRepository;
            _PurchaseOrderItemRepository = PurchaseOrderItemRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _UserGroupRepository = UserGroupRepository;
            _IComboBox = IComboBox;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
        }
        #endregion

        #region Edicion de tarifas
        public ActionResult Tariff()
        {
            List<TariffVM> vm = new List<TariffVM>();
            try {

                foreach(var i in _TariffRepository.GetAll().Where(w => w.Group.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    vm.Add(new TariffVM(i));
                }
            }
            catch
            { }
            return View(vm);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Tariff(List<TariffVM> vm)
        {
            try
            {
                if (vm != null)
                {
                    foreach (var i in vm)
                    {
                        var R = _TariffRepository.GetSingle(s => s.Id == i.Id);
                        R.Payment = i.Payment;
                        R.Modified_Date = DateTime.Now;
                        R.Modified_User = CurrentUserId;
                        _TariffRepository.Edit(R);
                    }
                    _unitOfWork.Commit();

                    vm = new List<TariffVM>();
                    foreach (var i in _TariffRepository.GetAll().Where(w => w.Group.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        vm.Add(new TariffVM(i));
                    }
                }
            }
            catch
            { }
            return View(vm);
        }

        public ActionResult Import()
        {
            List<ImportVM> vm = new List<ImportVM>();
            try
            {

                foreach (var i in _ImportRepository.GetAll().Where(w => w.Group.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    vm.Add(new ImportVM(i));
                }
            }
            catch
            { }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Import(List<ImportVM> vm)
        {
            try
            {
                if (vm != null)
                {
                    foreach (var i in vm)
                    {
                        var R = _ImportRepository.GetSingle(s => s.Id == i.Id);
                        R.Payment = i.Payment;
                        R.Modified_Date = DateTime.Now;
                        R.Modified_User = CurrentUserId;
                        _ImportRepository.Edit(R);
                    }
                    _unitOfWork.Commit();

                    vm = new List<ImportVM>();

                    foreach (var i in _ImportRepository.GetAll().Where(w => w.Group.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        vm.Add(new ImportVM(i));
                    }
                }
            }
            catch
            { }
            return View(vm);
        }

        public ActionResult Freight()
        {
            List<FreightVM> vm = new List<FreightVM>();
            try
            {

                foreach (var i in _FreightRepository.GetAll())
                {
                    vm.Add(new FreightVM(i));
                }
            }
            catch
            { }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Freight(List<FreightVM> vm)
        {
            try
            {
                if (vm != null)
                {
                    foreach (var i in vm)
                    {
                        var R = _FreightRepository.GetSingle(s => s.Id == i.Id);
                        R.Payment = i.Payment;
                        R.Outbound = i.Outbound;
                        R.Modified_Date = DateTime.Now;
                        R.Modified_User = CurrentUserId;
                        _FreightRepository.Edit(R);
                    }
                    _unitOfWork.Commit();

                    vm = new List<FreightVM>();

                    foreach (var i in _FreightRepository.GetAll())
                    {
                        vm.Add(new FreightVM(i));
                    }
                }
            }
            catch
            { }
            return View(vm);
        }

        public ActionResult Class()
        {
            List<GenericQuotesVM> vm = new List<GenericQuotesVM>();
            try
            {

                foreach (var i in _ClassRepository.GetAll().Where(w=> w.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    vm.Add(new GenericQuotesVM(i));
                }
            }
            catch
            { }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Class(List<GenericQuotesVM> vm)
        {
            try
            {
                if (vm != null)
                {
                    foreach (var i in vm)
                    {
                        var R = _ClassRepository.GetSingle(s => s.Id == i.Id);
                        R.DayPayment = i.DayPayment;
                        R.Payment = i.Payment;
                        R.Modified_Date = DateTime.Now;
                        R.Modified_User = CurrentUserId;
                        _ClassRepository.Edit(R);
                    }
                    _unitOfWork.Commit();

                    vm = new List<GenericQuotesVM>();

                    foreach (var i in _ClassRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        vm.Add(new GenericQuotesVM(i));
                    }
                }
            }
            catch
            { }
            return View(vm);
        }
          
        public ActionResult Warehouse()
        {
            List<GenericQuotesVM> vm = new List<GenericQuotesVM>();
            try
            {

                foreach (var i in _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    vm.Add(new GenericQuotesVM(i));
                }
            }
            catch
            { }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Warehouse(List<GenericQuotesVM> vm)
        {
            try
            {
                if (vm != null)
                {
                    foreach (var i in vm)
                    {
                        var R = _WarehouseRepository.GetSingle(s => s.Id == i.Id);
                        R.Payment = i.Payment;
                        R.Modified_Date = DateTime.Now;
                        R.Modified_User = CurrentUserId;
                        _WarehouseRepository.Edit(R);
                    }
                    _unitOfWork.Commit();

                    vm = new List<GenericQuotesVM>();

                    foreach (var i in _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        vm.Add(new GenericQuotesVM(i));
                    }
                }
            }
            catch
            { }
            return View(vm);
        }
        #endregion

        #region Reporte

        public ActionResult ReportPO()
        {
            List<ReportQPPOVM> Result = new List<ReportQPPOVM>();
            List<WarehouseLotVM> ResultCMP = new List<WarehouseLotVM>();
            try
            {
                var Invetori = _Warehouse_LotItemRepository.FindBy(a =>
                          a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                         ((a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                         || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                         || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0))
                       ).ToList();
                foreach (var item in Invetori)
                {
                    var I = new WarehouseLotVM(item);
                    if (!ResultCMP.Any(a => a.WarehouseItemId == I.WarehouseItemId && a.POId == I.POId))
                    {
                        ResultCMP.Add(I);
                    }
                }


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var xxx = _PurchaseOrderItemRepository.GetPurchaseOrderItemsQuotesPrices(CurrentCompanyId, null, null, null, null, null, null, null, null, null, null, null, null, users, null, null, null, ResultCMP.Select(s => s.POId).ToList(), ResultCMP.Select(s => s.ArticleId).ToList()).ToList();
                foreach (var item in xxx)
                {
                    if (ResultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                    {
                        foreach (var RCMP in ResultCMP.Where(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                        {
                            Result.Add(new ReportQPPOVM(item, RCMP));
                        }
                    }
                    else
                    {
                        Result.Add(new ReportQPPOVM(item, ResultCMP));
                    }
                }

                Result = Result.Where(w => w.Stock).ToList();
            }
            catch { }

            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Buyer = GetBuyer(Resource.PO);
            ViewBag.Status = CbmStatus;
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            ViewBag.POs = GetPos(Result);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportPO(int? Provider, int? Currency, int? Article, int? Status, int? OC, int? Buyer, int? BuyerInitials , int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? GroupId, int? SubgroupId, int? ClassId, 
            int? Inventory, List<ReportQPPOVM> model, decimal? Markup_MXN, decimal? Markup_POR, int typeButton)
        {
            List<ReportQPPOVM> Result = new List<ReportQPPOVM>(); 
            List<WarehouseLotVM> ResultCMP = new List<WarehouseLotVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var Invetori = _Warehouse_LotItemRepository.GetAll().Where(a =>
                            a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                           ((a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                           || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                           || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)) 
                         ).ToList();
                foreach (var item in Invetori)
                {
                    var I = new WarehouseLotVM(item);
                    if (!ResultCMP.Any(a => a.WarehouseItemId == I.WarehouseItemId && a.POId==I.POId))
                    {
                        if (OC == null || I.POId == OC)
                            ResultCMP.Add(I);
                    }
                }

                List<int> Excluir = model.Where(w => w.DntApli).Select(s => s.Id).ToList();
                foreach (var item in _PurchaseOrderItemRepository.GetPurchaseOrderItemsQuotesPrices(CurrentCompanyId, Provider, Currency, Article, Status, OC, Buyer, BuyerInitials, Cl1, Cl2, Cl3, Cl4, Cl5, users, GroupId, SubgroupId, ClassId, ResultCMP.Select(s => s.POId).ToList(), ResultCMP.Select(s => s.ArticleId).ToList()))
                {
                    if (ResultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                    {
                        foreach (var RCMP in ResultCMP.Where(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                        {
                            var r = new ReportQPPOVM(item, RCMP);
                            if (r.Stock)
                            {
                                if (typeButton == 2)
                                {

                                    if (Excluir.Any(a => a == r.Id))
                                    {
                                        r.DntApli = true;
                                        r.Markup = model.Single(s => s.Id == r.Id).Markup;
                                    }
                                    else
                                    {
                                        decimal MKPor = 0;
                                        if (Markup_POR != 0 && Markup_POR != null)
                                        {
                                            MKPor = r.IntegralCost * (Markup_POR.Value / 100);
                                        }
                                        r.Markup = MKPor < (Markup_MXN == null ? 1 : Markup_MXN.Value) ? Markup_MXN.Value : MKPor;

                                    }
                                }
                                if (typeButton == 3)
                                {
                                    if (model.Any(s => s.Id == r.Id))
                                    {
                                        r.Markup = model.Single(s => s.Id == r.Id).Markup;
                                        var poitem = _PurchaseOrderItemRepository.GetSingle(s => s.Id == r.Id);
                                        poitem.Markup = r.Markup;
                                        _PurchaseOrderItemRepository.Edit(poitem);
                                    }
                                }
                                Result.Add(r);
                            }
                        }
                    }
                    else if(!ResultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK ))
                    { 
                        var r = new ReportQPPOVM(item, ResultCMP);
                        if (r.Stock)
                        {
                            if (typeButton == 2)
                            {

                                if (Excluir.Any(a => a == r.Id))
                                {
                                    r.DntApli = true;
                                    r.Markup = model.Single(s => s.Id == r.Id).Markup;
                                }
                                else
                                {
                                    decimal MKPor = 0;
                                    if (Markup_POR != 0 && Markup_POR != null)
                                    {
                                        MKPor = r.IntegralCost * (Markup_POR.Value / 100);
                                    }
                                    r.Markup = MKPor < (Markup_MXN == null ? 1 : Markup_MXN.Value) ? Markup_MXN.Value : MKPor;

                                }
                            }
                            if (typeButton == 3)
                            {
                                if (model.Any(s => s.Id == r.Id))
                                {
                                    r.Markup = model.Single(s => s.Id == r.Id).Markup;
                                    var poitem = _PurchaseOrderItemRepository.GetSingle(s => s.Id == r.Id);
                                    poitem.Markup = r.Markup;
                                    _PurchaseOrderItemRepository.Edit(poitem);
                                }
                            }
                            Result.Add(r);
                        }
                    }
                }
                _unitOfWork.Commit(); 

                if (Inventory == 1)
                    Result = Result.Where(w => w.DayInventory == 0).ToList();
                if (Inventory == 2)
                    Result = Result.Where(w => w.DayInventory != 0).ToList();



            }
            catch { }

            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Buyer = GetBuyer(Resource.PO);
            ViewBag.Status = CbmStatus;
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.Incoterm = _IComboBox.GetIncoterm(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _IComboBox.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.POs = GetPos(Result);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            return View(Result);
        }
        #endregion

        #region helpers

        private IEnumerable<SelectListItem> GetBuyer(string OC)
        {
            var data = _PurchaseOrderRepository.GetAll().OrderBy(a => a.Created_User);

            foreach (var item in data.GroupBy(a => new { a.User.Id, a.User.Name }))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Key.Name)
                    ,
                    Value = item.Key.Id.ToString()
                };
            }
        }
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "20" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "1", Value = "21" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "2", Value = "22" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "3", Value = "23" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "24" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "25" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "26" };

            }
        }
        private IEnumerable<SelectListItem> GetPos(List<ReportQPPOVM> dataPO)
        {

            if (dataPO != null)
            {
                foreach (var item in dataPO.GroupBy(a => new { a.POId, a.Folio }))
                    yield return new SelectListItem { Text = item.Key.Folio, Value = item.Key.POId.ToString() };
            }



        }
        #endregion
    }
}