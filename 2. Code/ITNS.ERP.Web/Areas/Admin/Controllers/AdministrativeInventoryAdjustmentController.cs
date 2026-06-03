using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services.ReportsServices.Entities.Warehouse;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class AdministrativeInventoryAdjustmentController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Warehouse_LotItem> _Warehouse_LotItemRepositpory;
        private readonly IEntityBaseRepository<Model.WarehouseItem> _WarehouseItemRepository;


        #endregion 
        #region Cosntructor
        public AdministrativeInventoryAdjustmentController(
            IEntityBaseRepository<Model.Warehouse_LotItem> Warehouse_LotItemRepositpory,
            IEntityBaseRepository<Model.WarehouseItem> WarehouseItemRepository,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _Warehouse_LotItemRepositpory = Warehouse_LotItemRepositpory;
            _WarehouseItemRepository = WarehouseItemRepository;
        }

        #endregion
        // GET: Admin/AdministrativeInventoryAdjustment
        public ActionResult Index()
        {

            return View();
        }

        public ActionResult Index(int WarehouseId, int ItemId,string serie="")
        {
           var Lots= _Warehouse_LotItemRepositpory.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
            a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
            a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemId &&
            (serie == "" || serie.ToUpper().Contains(a.NoSerie.ToUpper()))
            ).AsNoTracking().ToList().Select(a => new WarehouseLotVM(a));

            return View(Lots);
        }

        public ActionResult Adjust(int WareHouseLotItemId, decimal Quantity)
        {
           var LotItemData= _Warehouse_LotItemRepositpory.FindBy(a => a.Id == WareHouseLotItemId &&
                                                                      a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK==CurrentCompanyId
                                                                      ).FirstOrDefault();

            if (LotItemData == null)
                return Json(0);

            try
            {
                int WarehouseItemId = LotItemData.Warehouse_Lot.WHS_WarehouseItemId_FK;

                using (TransactionScope scope = new TransactionScope())
                {
                    if (LotItemData.CurrentQuantity != Quantity)
                    {
                        LotItemData.UpdateWarehouseLotItemValue(Quantity, CurrentUserId);
                        _Warehouse_LotItemRepositpory.Edit(LotItemData);
                        _unitOfWork.Commit();
                    }

                    var WItem = _WarehouseItemRepository.FindBy(a => a.Id == WarehouseItemId).FirstOrDefault();

                    decimal CurrentQtyItem = WItem.Warehouse_Lot.Sum(a =>
                                              a.Warehouse_LotItem.Where(b => b.Finished == false && b.CurrentQuantity > 0)
                                                                  .Sum(c => c.CurrentQuantity));

                    WItem.ChangeQuantityWarehouseItem(CurrentQtyItem, CurrentUserId);
                    _WarehouseItemRepository.Edit(WItem);
                    _unitOfWork.Commit();
                    scope.Complete();

                    return Json(1);
                }
            }
            catch 
            {

                return Json(0);
            }

       


        }


    }
}