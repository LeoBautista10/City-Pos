using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model; 
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class WarehouseAssignPriceListController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<PriceList> _PriceListRepository;
        
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public WarehouseAssignPriceListController(
              IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<PriceList> PriceListRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _WarehouseRepository = WarehouseRepository;
            _PriceListRepository = PriceListRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        // GET: Warehouses/WarehouseAssignPriceList
        #region Actions
        public ActionResult Index(bool IsMayoreo = false)
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/WarehouseAssignPriceList/Index";
            //ViewBag.ActionMenuOperation = "Write";
            
            ViewBag.Title = IsMayoreo==true? "Asignar listas de precios MAYOREO" : "Asignar listas de precios POS";
            ViewBag.Action = "Index";
            ViewBag.IsMayoreo = IsMayoreo;

            GetViewBags(IsMayoreo);
            return View();
        }

        public ActionResult IndexMayoreo()
        {
            return RedirectToAction("Index", new { IsMayoreo = true });
        }

        #endregion

        #region Ajax

        public ActionResult GetWarehouses(int? TypeWarehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType,
            bool IsMayoreo
            )
        {
            try
            {
                List<WarehouseAssignPriceListVM> Warehouses = new List<WarehouseAssignPriceListVM>();
                Warehouses = _WarehouseRepository.GetWarehouses(CurrentCompanyId, TypeWarehouse, Zone,
                                                      Division, State, City, Plaza, BranchClassification, BranchType, IsMayoreo
                                                      ).ToList()
                                                      .Select(a => new WarehouseAssignPriceListVM()
                                                      {
                                                          WarehouseId = a.Id,
                                                          WarehouseName =  a.Name,
                                                          PriceList= a.PriceList?.Name,
                                                           DiscountList= a.SpeecialOffer?.Name
                                                      }).ToList();

                
        

                ViewBag.PriceList = GetPriceListActive(true, IsMayoreo);
                ViewBag.DiscountList = GetPriceListActive(false, IsMayoreo);
                return PartialView("pvWarehousePriceListTBody", Warehouses);
            
            }
            catch 
            {
                return Json(0);
            }
        }
        public ActionResult AssignPriceList(List<WarehouseAssignPriceListVM> WarehousePricelist)
        {
            if (WarehousePricelist == null || WarehousePricelist.Count == 0)
                return Json(0);

            try
            {
                foreach (var item in WarehousePricelist.GroupBy(a => a.PriceListId))
                {

                    var PriceList = _PriceListRepository.GetSingle(a => a.Id == item.Key &&
                                                                        a.Active &&
                                                                        a.IsThisAPriceList&&
                                                                        a.Cat_CompanyId_FK == CurrentCompanyId);

                    if (PriceList == null)
                        continue;

                    foreach (var whs in WarehousePricelist.Where(a => a.PriceListId == item.Key))
                    {
                        var Warehousedata = _WarehouseRepository.GetSingle(a => a.Id == whs.WarehouseId);

                        if (Warehousedata == null)
                            continue;

                        Warehousedata.Cat_PriceListId_FK = PriceList.Id;
                        Warehousedata.Modified_Date = DateTime.Now;
                        Warehousedata.Modified_User = CurrentUserId;
                        _WarehouseRepository.Edit(Warehousedata);
                    }

                }

                foreach (var item in WarehousePricelist.GroupBy(a => a.DiscountListId))
                {
                    int? PriceListId = null;
                    if (item.Key == 0)
                        goto AssignDiscountId;

                    PriceListId = _PriceListRepository.GetSingle(a => a.Id == item.Key &&
                                                                        a.Active &&
                                                                        !a.IsThisAPriceList&&
                                                                        a.Cat_CompanyId_FK == CurrentCompanyId).Id;

                   

                    AssignDiscountId:
                    var GruposDDD = WarehousePricelist.Where(a => a.DiscountListId == item.Key);
                    foreach (var whs in GruposDDD)
                    {
                        var Warehousedata = _WarehouseRepository.GetSingle(a => a.Id == whs.WarehouseId);

                        if (Warehousedata == null)
                            continue;

                        Warehousedata.Cat_PLSpeecialOfferId_FK = PriceListId;
                        Warehousedata.Modified_Date = DateTime.Now;
                        Warehousedata.Modified_User = CurrentUserId;
                        _WarehouseRepository.Edit(Warehousedata);
                    }

                }

                _unitOfWork.Commit();

                return Json(1);
            }
            catch 
            {

                return Json(0);
            }
        }
        #endregion
        #region Private 

        private void GetViewBags(bool IsMayoreo)
        {
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            
            
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.PriceList = GetPriceListActive(true, IsMayoreo);
         
            ViewBag.DiscountList = GetPriceListActive(false, IsMayoreo);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true).Where(x => x.Value != "6");
            if (IsMayoreo)
            {
                ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true).Where(x => x.Value == "6");
            }
        }

            private IEnumerable<SelectListItem> GetPriceListActive(bool PriceList, bool IsMayoreo)
        {

            DateTime DStart = DateTime.Now;
            var data = _PriceListRepository.FindBy(a => a.DateEnd >= DStart && a.Active && a.IsThisAPriceList== PriceList &&
                                                        a.POSMayoreo== IsMayoreo && a.Cat_CompanyId_FK == CurrentCompanyId)
                                            .AsNoTracking()
                                            .ToList();

            foreach (var item in data)
                yield return new SelectListItem { Text = string.Format("{0} ({1:yyyy-MM-dd}-{2:yyyy-MM-dd})", item.Name,item.DateStart,item.DateEnd), Value = item.Id.ToString() };


        }


        #endregion
    }
}