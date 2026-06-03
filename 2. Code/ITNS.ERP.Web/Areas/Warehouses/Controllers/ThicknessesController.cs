using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Warehouses.Thicknesses;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class ThicknessesController : BaseController
    {
        #region Properties

        private readonly IEntityBaseRepository<Warehouse_Thicknesses> _Warehouse_ThicknessesRepository;
        private readonly IEntityBaseRepository<Warehouse_ThicknessesItem> _Warehouse_ThicknessesItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Thicknesses_ConstantsForChart> _Warehouse_Thicknesses_ConstantsForChartRepository;
        private readonly IComboBox _IComboBox;

        #endregion

        #region Constructor
        public ThicknessesController(
            IEntityBaseRepository<Warehouse_Thicknesses> Warehouse_ThicknessesRepository
            ,IEntityBaseRepository<Warehouse_ThicknessesItem> Warehouse_ThicknessesItemRepository
            ,IEntityBaseRepository<Warehouse_Thicknesses_ConstantsForChart> Warehouse_Thicknesses_ConstantsForChartRepository
            ,IComboBox IComboBox
            ,IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _Warehouse_ThicknessesRepository = Warehouse_ThicknessesRepository;
            _Warehouse_ThicknessesItemRepository = Warehouse_ThicknessesItemRepository;
            _Warehouse_Thicknesses_ConstantsForChartRepository = Warehouse_Thicknesses_ConstantsForChartRepository;
            _IComboBox = IComboBox;
        }

        #endregion

        #region Actions

        public ActionResult GetExcelThicknesses(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? ID, int? DocumentWarehouse)
        {
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Lot, typeof(double));
                DT.Columns.Add("ID", typeof(double));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Tolerance, "A"), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Tolerance, "B"), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "#", Resource.Plate), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", "#", Resource.Reading), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Reading, "A"), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Reading, "B"), typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Reading, "C"), typeof(decimal));
                DT.Columns.Add(Resource.Date, typeof(DateTime));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;

                var Thicknesses = _Warehouse_ThicknessesRepository.GetWarehouse_Thicknesses(DateStart, DateEnd, CurrentCompanyId, Warehouse, Article, ID, DocumentWarehouse);
                foreach (var item in Thicknesses)
                {
                    Warehouse_ThicknessesVM DataVM = new Warehouse_ThicknessesVM(item);
                    foreach (var item2 in item.Warehouse_ThicknessesItem)
                    {
                        Warehouse_Thicknesses_ItemVM vmItem = new Warehouse_Thicknesses_ItemVM(item2);
                        DT.Rows.Add(
                            DataVM.DocumentWarehouse,
                            DataVM.Article,
                            DataVM.Lot,
                            DataVM.LotItemFolio,
                            DataVM.ToleranceA,
                            DataVM.ToleranceB,
                            vmItem.Plate,
                            vmItem.Index,
                            vmItem.Reading_A,
                            vmItem.Reading_B,
                            vmItem.Reading_C,
                            vmItem.Date
                            );
                    }
                }

                string FileName = string.Format("{0}_{1}_{2}", Resource.Report + "_" + Resource.Thicknesses, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult Thicknesses()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Thicknesses/Thicknesses";

            ICollection<Warehouse_ThicknessesVM> Result = new List<Warehouse_ThicknessesVM>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Thicknesses(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? ID, int? DocumentWarehouse)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Thicknesses/Thicknesses";

            List<Warehouse_ThicknessesVM> Result = new List<Warehouse_ThicknessesVM>();
            try
            {
                var Data = _Warehouse_ThicknessesRepository.GetWarehouse_Thicknesses(DateStart, DateEnd, CurrentCompanyId, Warehouse, Article, ID, DocumentWarehouse);
                foreach (var item in Data)
                    Result.Add(new Warehouse_ThicknessesVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo Thicknesses;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }

        public ActionResult CPK()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Thicknesses/CPK";

            ViewBag.Article = CbmArticles;

            return View();
        }

        #endregion

        #region Ajax

        public ActionResult GetThicknessesReadings(int Article)
        {
            try
            {
                ICollection<SelectListItem> Thicknesses = new List<SelectListItem>();
                var _Thicknesses = _Warehouse_ThicknessesRepository.FindBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article);
                foreach (var item in _Thicknesses)
                    Thicknesses.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1} | {2}{3}"
                            ,item.Warehouse_LotItem.Warehouse_Lot.Lot
                            ,item.Warehouse_LotItem.Folio
                            ,item.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                            ,item.DocumentWarehouse.Folio
                            )
                        ,Value = item.Id.ToString()
                    });

                return Json(Thicknesses);
            }
            catch { return Json(0); }
        }

        public ActionResult GetReadForThicknesses(int Thicknesses)
        {
            try
            {
                ICollection<SelectListItem> Plates = new List<SelectListItem>();
                var ThicknessesItem = _Warehouse_ThicknessesItemRepository.FindBy(a => a.WHS_ThicknessesId_FK == Thicknesses).GroupBy(a => a.Plate);
                foreach (var item in ThicknessesItem)
                    Plates.Add(new SelectListItem()
                    {
                        Text = item.Key.ToString()
                        ,
                        Value = item.Key.ToString()
                    });

                return Json(Plates);
            }
            catch { return Json(0); }
        }

        public ActionResult GetThicknesses(int Thicknesses, IEnumerable<int> Plates)
        {
            try
            {
                CPKVM Result = new CPKVM();
                var _Thicknesses = _Warehouse_ThicknessesRepository.FindBy(a => a.Id == Thicknesses).FirstOrDefault();

                var CPK_Constants = _Warehouse_Thicknesses_ConstantsForChartRepository.GetAll();

                Result = new CPKVM(_Thicknesses, Plates, CPK_Constants);

                return PartialView("pvCPK_Helper", Result);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmArticles
        {
            get
            {
                var Articles = _Warehouse_ThicknessesRepository
                .GetAll()
                .Where(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId)
                .GroupBy(a => new
                {
                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Id
                    ,a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                    ,a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                });

                foreach (var item in Articles)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Key.Code, item.Key.Name)
                        ,Value = item.Key.Id.ToString()
                    };
                }
            }
        }

        #endregion
    }
}