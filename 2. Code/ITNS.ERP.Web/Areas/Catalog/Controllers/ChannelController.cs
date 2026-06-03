using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ChannelController : BaseController
    {
        // GET: Catalog/Channel

        #region propiedades
        private readonly IEntityBaseRepository<Model.Channel> _ChannelRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public ChannelController(IEntityBaseRepository<Model.Channel> ChannelRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ChannelRepository = ChannelRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var dato = _ChannelRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Canales;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Channel;
            ViewBag.Action = "Create";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM Model)
        {
            try
            {
                if (_ChannelRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.Channel newChannel = new Model.Channel();
                    newChannel.UpdateChannel(Model, CurrentUserId, CurrentCompanyId, true);
                    _ChannelRepository.Add(newChannel);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + Resource.Channel;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateChannelRepository = _ChannelRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateChannelRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(updateChannelRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.Channel + ": " + Model.Name;
            ViewBag.Action = "Edit";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeService + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateChannelRepository = _ChannelRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateChannelRepository == null)
                    return RedirectToAction("Index");

                if (_ChannelRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateChannelRepository.UpdateChannel(Model, CurrentUserId, CurrentCompanyId, false);
                    _ChannelRepository.Edit(updateChannelRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        #endregion

    }
}