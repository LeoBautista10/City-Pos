using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Admin.Log.SellerCenter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Service.Controllers
{
    public class LogSyncContractController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Model.Log> _LogRepository;
        private readonly IEntityBaseRepository<LogItem> _LogItemRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Contructor
        public LogSyncContractController(
            IEntityBaseRepository<Model.Log> LogRepository
            , IEntityBaseRepository<LogItem> LogItemRepository
            , IComboBox IComboBox
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _LogRepository = LogRepository;
            _LogItemRepository = LogItemRepository;
            _IComboBox = IComboBox;
        }

        #endregion
        // GET: Service/LogSyncContract



        #region Actions

        public ActionResult Index()
        {
            //ViewBag.ActionMenuUrl = "/Admin/LogSyncSellerCenter";
            //ViewBag.ActionMenuOperation = "Detail";

            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            List<LogVM> lst = new List<LogVM>();
            try
            {
                var DataLog = _LogRepository.FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1));

                foreach (var item in DataLog)
                    lst.Add(new LogVM(item));



            }
            catch (Exception)
            {
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Sellercenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Area = GetArea;
            return View(lst);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, bool? OperationSuccessful, LogType? Area)
        {
            //ViewBag.ActionMenuUrl = "/Admin/LogSyncSellerCenter";
            //ViewBag.ActionMenuOperation = "Detail";
            List<LogVM> lst = new List<LogVM>();
            try
            {
                var DataLog = _LogRepository.FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) && (OperationSuccessful ==null || a.OperationSuccessful== OperationSuccessful)&&(Area==null || a.LogType==Area));

                foreach (var item in DataLog)
                    lst.Add(new LogVM(item));



            }
            catch (Exception)
            {
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Sellercenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Area = GetArea;
            return View(lst);
        }

        #endregion


        #region private

        private IEnumerable<SelectListItem> GetArea
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Contact, Value = "1", Selected = true };
                yield return new SelectListItem { Text = Resource.Seller, Value = "2" };
                yield return new SelectListItem { Text = Resource.Sale, Value = "3" };
                yield return new SelectListItem { Text = Resource.Purchase, Value = "4" };

                

            }
        }



        #endregion

    }
}