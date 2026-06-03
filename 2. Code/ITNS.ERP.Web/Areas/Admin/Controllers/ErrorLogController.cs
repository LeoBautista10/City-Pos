using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.ErrorLog;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class ErrorLogController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public ErrorLogController(
            IEntityBaseRepository<ErrorLog> ErrorLogRepository
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _ErrorLogRepository = ErrorLogRepository;
        }
        #endregion


        #region Actions
        public ActionResult Index()
        {

            ViewBag.ActionMenuUrl = "/Admin/ErrorLog";

            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            ViewBag.Process = null;
            ViewBag.Controllers = null;
            ViewBag.Controller = "";
            ViewBag.SingleProcess = 0;
            ViewBag.ItemCount = 0;

            List<ErrorLogVM> ErrorLogVM = new List<ErrorLogVM>();
            try
            {
                foreach (var item in _ErrorLogRepository.GetAll())
                    ErrorLogVM.Add(new ErrorLogVM(item));

                ViewBag.Process = JsonConvert.SerializeObject(_ErrorLogRepository.GetAll().Select(a => a.ProcessId).Distinct().ToList());
                ViewBag.Controllers = JsonConvert.SerializeObject(_ErrorLogRepository.GetAll().Select(a => a.ControllerName).Distinct().ToList());
                ViewBag.ItemCount = ErrorLogVM.Count();
            }
            catch { }
            return View(ErrorLogVM);
        }

        [HttpPost]
        public ActionResult Index(string controller, string process)
        {

            ViewBag.ActionMenuUrl = "/Admin/ErrorLog";

            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            ViewBag.Process = null;
            ViewBag.Controllers = null;
            ViewBag.ItemCount = 0;

            List<ErrorLogVM> ErrorLogVM = new List<ErrorLogVM>();
            try
            {
                controller = controller.Trim();

                int iProcess = 0;
                if (process.Trim().Length > 0)
                    iProcess = Convert.ToInt32(process);

                foreach (var item in _ErrorLogRepository.FindBy(a=> (controller.Length == 0 || a.ControllerName == controller) && (iProcess == 0 || a.ProcessId == iProcess)))
                    ErrorLogVM.Add(new ErrorLogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo ErrorLog;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

                ViewBag.Process = JsonConvert.SerializeObject(_ErrorLogRepository.GetAll().Select(a => a.ProcessId).Distinct().ToList());
                ViewBag.Controllers = JsonConvert.SerializeObject(_ErrorLogRepository.GetAll().Select(a => a.ControllerName).Distinct().ToList());
                ViewBag.Controller = controller;
                ViewBag.SingleProcess = iProcess;
                ViewBag.ItemCount = ErrorLogVM.Count();
            }
            catch { }
            return View(ErrorLogVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string delete, string controller, string process)
        {
            switch (delete)
            {
                case "*":
                    _ErrorLogRepository.DeleteWhere(a => a.Id > 0);
                    break;
                case "controller":
                    _ErrorLogRepository.DeleteWhere(a => a.ControllerName == controller);
                    break;
                case "process":
                    int ProcessId = Convert.ToInt32(process);
                    _ErrorLogRepository.DeleteWhere(a => a.ProcessId == ProcessId);
                    break;
            }
            _unitOfWork.Commit();
            return RedirectToAction("Index");
        }
        #endregion

    }
}