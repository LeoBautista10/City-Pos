using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web;
using System.IO;
using System.Transactions;
using System.Web.Routing;
using Newtonsoft.Json;
using ITNS.ERP.Data.Extensions.Services;

namespace ITNS.ERP.Web.Areas.Service.Controllers
{
    public class TechnicalController : BaseController
    {
        // GET: Service/Technical
        #region Properties          
        private readonly IEntityBaseRepository<Model.Technical> _TechnicalRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;

        #endregion
        #region Constructor 
        public TechnicalController(IEntityBaseRepository<Model.Technical> TechnicalRepository
          , INotificationServices NotificationServices, IComboBox IComboBox, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _TechnicalRepository = TechnicalRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<TechnicalVM> lista = new List<TechnicalVM>();
            try
            {
                var dato = _TechnicalRepository.FindBy(a => a.CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new TechnicalVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Articulo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {

            ViewBag.Title = Resource.Add + " " + Resource.Technical;
            ViewBag.Action = "Create";
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,null);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }
        [HttpPost]
        [CustomActionFilter]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TechnicalVM vm)
        {
            try
            {
                if (_TechnicalRepository.CodeExists((int)vm.userId, null, CurrentCompanyId))
                    ModelState.AddModelError("userId", Resource.CodeExists);

                


                if (ModelState.IsValid)
                {
                    Model.Technical newTechnical = new Model.Technical();

                    newTechnical.UserId_Fk = vm.userId.Value;
                    newTechnical.ServieOfficeId_FK = vm.ServiceOfficeId.Value;
                    newTechnical.CompanyId_FK = CurrentCompanyId;
                    newTechnical.Created_User = CurrentUserId;
                    newTechnical.Created_Date = DateTime.Now;

                    _TechnicalRepository.Add(newTechnical);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception){ }
            ViewBag.Title = Resource.Add + " " + Resource.Technical;
            ViewBag.Action = "Create";
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,null);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }
        public ActionResult Edit(int Id)
        {
            var updateTechnicalRepository = _TechnicalRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (updateTechnicalRepository == null)
                return RedirectToAction("Index");

            TechnicalVM Model = new TechnicalVM(updateTechnicalRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.Technical + " : " + Model.Name;
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,null);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }
        [HttpPost]
        [CustomActionFilter]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TechnicalVM vm)
        {
            try
            {
                var updateTechnicalRepository = _TechnicalRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (updateTechnicalRepository == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {

                    updateTechnicalRepository.UserId_Fk = vm.userId.Value;
                    updateTechnicalRepository.ServieOfficeId_FK = vm.ServiceOfficeId.Value;
                    updateTechnicalRepository.Modified_User = CurrentUserId;
                    updateTechnicalRepository.Modified_Date = DateTime.Now;

                    _TechnicalRepository.Edit(updateTechnicalRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e) {
                ModelState.AddModelError(e.Message,Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Edit + " " + Resource.Technical + " : " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.Office = _IComboBox.GetServicesOffice(CurrentCompanyId, true,null);
            ViewBag.User = _IComboBox.GetUser(CurrentCompanyId);
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        #endregion
        #region ajax
        
     

        #endregion

    }
}