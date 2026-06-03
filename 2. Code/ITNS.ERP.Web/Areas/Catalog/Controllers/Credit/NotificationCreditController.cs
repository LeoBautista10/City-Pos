using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Catalog;
using ITNS.ERP.Data.Extensions.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Credit
{
    public class NotificationCreditController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Cre_Notificaciones> _Cre_NotificacionesRepository;
        #endregion

        #region Constructor
        public NotificationCreditController(
            IEntityBaseRepository<Cre_Notificaciones> Cre_NotificacionesRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _Cre_NotificacionesRepository = Cre_NotificacionesRepository;
        }
        #endregion




        #region Actions

        // GET: Catalog/NotificationCredit
        public ActionResult Index()
        {


            ICollection<NotificationCreditVM> result = new List<NotificationCreditVM>();
            try
            {
                var data = _Cre_NotificacionesRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId).ToList();


                foreach (var item in data.OrderBy(z=>z.DiasVencidos))
                    result.Add(new NotificationCreditVM(item));


                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Notificaion Credito;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch {}

            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Notification + " " + Resource.Credit;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NotificationCreditVM Model)
        {

            try
            {


                if (_Cre_NotificacionesRepository.DayExists(Model.DiasVencidos,null, CurrentCompanyId))
                    ModelState.AddModelError("DiasVencidos", "Ya existe");


                if (ModelState.IsValid)
                {
                    Cre_Notificaciones newNotification = new Cre_Notificaciones();
                    newNotification.updateCre_Notificaciones(Model,CurrentUserId, CurrentCompanyId, true);
                    _Cre_NotificacionesRepository.Add(newNotification);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch 
            {
                
            }

            ViewBag.Title = Resource.Catalog + ":" + Resource.Notification + " " + Resource.Credit;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }



        public ActionResult Edit(int Id)
        {
            var data = _Cre_NotificacionesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (data == null)
                return RedirectToAction("Index");

            NotificationCreditVM Model = new NotificationCreditVM(data);

            ViewBag.Title = Resource.Edit + ": " +Resource.Notification + " " + Resource.Credit + " " + Model.DiasVencidos.ToString("N0");
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NotificationCreditVM Model)
        {
            try
            {
                var data = _Cre_NotificacionesRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (data == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {

                    if (_Cre_NotificacionesRepository.DayExists(Model.DiasVencidos, null, CurrentCompanyId))
                        ModelState.AddModelError("DiasVencidos", "Ya existe");


                    data.updateCre_Notificaciones(Model, CurrentUserId, CurrentCompanyId, false);
                    _Cre_NotificacionesRepository.Edit(data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch
            {

               
            }

            ViewBag.Title = Resource.Edit + ": " + Resource.Notification + " " + Resource.Credit + " " + Model.DiasVencidos.ToString("N0");
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", Model);
        }



        public ActionResult Detail(int Id)
        {
            var data = _Cre_NotificacionesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (data == null)
                return RedirectToAction("Index");

            NotificationCreditVM Model = new NotificationCreditVM(data);

            ViewBag.Title = Resource.Edit + ": " + Resource.Notification + " " + Resource.Credit + " " + Model.DiasVencidos.ToString("N0");
            ViewBag.Action = "Detail";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        #endregion


    }
}