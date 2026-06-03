using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers.Reports
{
    public class InventoryReportsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;  
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        public InventoryReportsController(IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
           
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _IComboBox = IComboBox;
            _ParameterRepository = ParameterRepository;
            _CompanyRepository = CompanyRepository;
            _SaleItemRepository = SaleItemRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
        }

        // GET: Warehouses/InventoryReports
        public ActionResult Index()
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/InventoryReports/Index";
            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId)
                                                            .CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;
            ICollection<InventoryVM> Result = new List<InventoryVM>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);  
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
         
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, 
             int? GroupId, int? SubGroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id)
        {
            bool WithExistence = false;
            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;

            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/Index";

            ICollection<InventoryVM> lst_Inventory = new List<InventoryVM>();


            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
           
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

           var InventoryData = _WarehouseItemRepository
                .GetWarehouses(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, GroupId, SubGroupId, WithExistence, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id)
                .AsNoTracking()
                .ToList();

           var ItemsId= InventoryData.Select(a => a.Cat_ArticleId_FK);

            var saleItemsReserved = _SaleItemRepository.FindBy(a => (Warehouse==null || a.Sale.WHS_WarehouseId_FK == Warehouse) &&
                                                                    a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    (a.Sale.SA_StatusId_FK == 2 || a.Sale.SA_StatusId_FK == 4) &&
                                                                    ItemsId.Contains(a.Cat_ArticleId_FK)
                                                                )
                                                        .Select(a => new 
                                                                        { a.Cat_ArticleId_FK, 
                                                                            a.Sale.WHS_WarehouseId_FK, 
                                                                            a.Quantity, 
                                                                            a.QuantityPickingList 
                                                                        })
                                                        .ToList();

            var dateStart = DateTime.Now.AddDays(-29);
            var itemsInvoiced = _InvoiceItemRepository.FindBy(a => ItemsId.Contains(a.Cat_ArticleId_FK) &&
            a.Invoice.Cat_TypeInvoiceId_FK==1 &&
                                                (Warehouse == null || a.Invoice.WHS_WarehouseId_FK == Warehouse) &&
                                                a.Invoice.InvoiceStatusId_FK != 8 &&
                                                a.Invoice.InvoiceStatusId_FK != 9 &&
                                                a.Invoice.InvoiceStatusId_FK != 10 && a.Created_Date > dateStart)
                               .Select(a => new { a.Quantity, a.Cat_ArticleId_FK, a.PickingListItem.SaleItem.Sale.WHS_WarehouseId_FK })
                               .ToList();

            foreach (var item in InventoryData)
            {
                decimal OnSales = 0, avgSold=0;

                if ( saleItemsReserved.Count > 0)
                {
                   var sold= saleItemsReserved.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK && 
                   a.WHS_WarehouseId_FK == item.WHS_WarehouseId_FK);

                    if (sold.Any())
                    {
                        OnSales = sold.Sum(a => a.Quantity - a.QuantityPickingList);
                        //if (OnSales < 0)
                        //    OnSales = 0;
                    }

                }

                if (itemsInvoiced.Any())
                {
                    var avgSoldData = itemsInvoiced.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK &&
                    a.WHS_WarehouseId_FK == item.WHS_WarehouseId_FK).ToList();
                    if (avgSoldData != null)
                    {
                        avgSold = avgSoldData.Sum(a => a.Quantity) / 4;
                    }
                }


                lst_Inventory.Add(new InventoryVM(item,true) {OnSales= OnSales,AverageWeeklyMovement= avgSold });
            }


         
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            return View(lst_Inventory);
        }


        [HttpPost]
        public JsonResult GetDataPagination(int? Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct,  int? GroupId, int? SubGroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id, int offset, int limit)
        {
            bool WithExistence = true;

            var query = _WarehouseItemRepository
                .GetWarehouses(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, GroupId, SubGroupId, WithExistence, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id)
                .AsNoTracking();

            
            var total = query.Count();

            
            var rows = query.Skip(offset)
                            .Take(limit)
                            .ToList() 
                            .Select(a => new InventoryVM(a));

            return Json(new { total, rows }, JsonRequestBehavior.AllowGet);
        }
    }
}