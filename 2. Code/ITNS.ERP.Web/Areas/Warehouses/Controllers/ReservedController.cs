using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Data;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class ReservedController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved_Historical> _Warehouse_Reserved_HistoricalRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public ReservedController(
            IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            ,IEntityBaseRepository<Warehouse_Reserved_Historical> Warehouse_Reserved_HistoricalRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_Reserved_HistoricalRepository = Warehouse_Reserved_HistoricalRepository;
            _CompanyRepository = CompanyRepository;
            _UserGroupRepository = UserGroupRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Reserved/Index";

            ICollection<ReservedVM> Result = new List<ReservedVM>();
            try
            {
                //foreach (var item in _Warehouse_ReservedRepository.GetWarehouse_Reserveds(CurrentCompanyId, null, null, null))
                //    Result.Add(new ReservedVM(item));
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? Warehouse, int? Article, int? TypeMovement, int? ID)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Reserved/Index";

            ICollection<ReservedVM> Result = new List<ReservedVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _Warehouse_ReservedRepository.GetWarehouse_Reserveds(CurrentCompanyId, Warehouse, Article, ID,users))
                    Result.Add(new ReservedVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Reserved;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);

            return View(Result);
        }

        public ActionResult History()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Reserved/History";

            ICollection<HistoryVM> Result = new List<HistoryVM>();
            try
            {
                //var Data = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null);

                //foreach (var item in Data)
                //    Result.Add(new HistoryVM(item));
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult History(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Reserved/History";

            ICollection<HistoryVM> Result = new List<HistoryVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var Data = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateStart, DateEnd, CurrentCompanyId, Warehouse, Article, TypeMovement, ID, users);

                foreach (var item in Data)
                    Result.Add(new HistoryVM(item));
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;

            return View(Result);
        }

        public ActionResult GetExcelReserved(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID)
        {
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.TypeMovement, typeof(string));
                DT.Columns.Add("ID", typeof(double));
                DT.Columns.Add(Resource.Lot, typeof(double));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.Initial, typeof(decimal));
                DT.Columns.Add(Resource.Movement, typeof(decimal));
                DT.Columns.Add(Resource.Balance, typeof(decimal));

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var History = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateStart, DateEnd,
                    CurrentCompanyId, Warehouse, Article, TypeMovement, ID, users);

                foreach (var item in History)
                {
                    HistoryVM DataVM = new HistoryVM(item);

                    DT.Rows.Add(
                        DataVM.Warehouse,
                        DataVM.Article,
                        DataVM.UnitOfMeasure,
                        DataVM.TypeMovement,
                        DataVM.Folio,
                        DataVM.Lot,
                        string.Format("{0:yyyy-MM-dd hh:mm tt}", DataVM.Date),
                        string.Format("{0:n2}", DataVM.Inicial),
                        string.Format("{0:n2}", DataVM.Movement),
                        string.Format("{0:n2}", DataVM.Balance)
                        );
                }

                string FileName = string.Format("{0}_{1}_{2}", Resource.Reserved + "_" + Resource.Historical, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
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


        public ActionResult ReservedToExcel(int? Warehouse, int? Article, int? TypeMovement, int? ID)
        {
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));                               
                DT.Columns.Add(Resource.Lot, typeof(double));
                DT.Columns.Add(Resource.Id,typeof(double));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var History = _Warehouse_ReservedRepository.GetWarehouse_Reserveds(CurrentCompanyId, Warehouse, Article, ID, users);

                foreach (var item in History)
                {
                    ReservedVM DataVM = new ReservedVM(item);

                    DT.Rows.Add(
                        DataVM.Warehouse,
                        DataVM.Article,
                        DataVM.UnitOfMeasure,
                        DataVM.Lot,
                        DataVM.LotItemFolio,
                        DataVM.Quantity
                        );
                }

                string FileName = string.Format( Resource.Reserved);
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));                 
            
            }
            catch (Exception e) { return Content("No file name provided");
            }
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmHistoricalTypeMovement
        {
            get
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), Resource.PickingList)
                    ,Value = "1"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), Resource.Invoice)
                    ,Value = "2"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDocumentWarehouse), Resource.DocumentWarehouse)
                    ,Value = "6"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReturnDocumentWarehouse), Resource.ReturnDocumentWarehouse)
                    ,Value = "7"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixFinishedProduct), Resource.FinishedProduct)
                    ,Value = "8"
                };
            }
        }

        #endregion
    }
}