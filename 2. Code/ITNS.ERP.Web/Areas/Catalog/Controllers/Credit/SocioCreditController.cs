using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Credit;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Credit
{
    public class SocioCreditController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_Socio> _Cre_SocioRepository;
        private readonly IEntityBaseRepository<Cre_SocioConvenios> _Cre_SocioConveniosRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region Constructor
        public SocioCreditController(
            IEntityBaseRepository<Cre_Socio> Cre_SocioRepository,
            IEntityBaseRepository<Cre_SocioConvenios> Cre_SocioConveniosRepository,
            IComboBox ComboBoxExtensiones
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _Cre_SocioRepository = Cre_SocioRepository;
            _Cre_SocioConveniosRepository = Cre_SocioConveniosRepository;
            _ComboBoxExtensiones = ComboBoxExtensiones;
        }
        #endregion

        #region Actions



        public ActionResult Index()
        {
            ICollection<SocioCreditVM> list = new List<SocioCreditVM>();
            try
            {
                var datos = _Cre_SocioRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var items in datos)
                {
                    list.Add(new SocioCreditVM(items));

                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo Socio Creditos;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/SocioCredit/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", list);
        }

        public ActionResult Create()
        {
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Partner);
            ViewBag.ActionView = "/Catalog/SocioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SocioCreditVM Model)
        {
            try
            {
                if (_Cre_SocioRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Cre_Socio newCre_Socio = new Cre_Socio();
                    newCre_Socio.UpdateSocioCredit(Model, CurrentUserId, CurrentCompanyId, true);
                    _Cre_SocioRepository.Add(newCre_Socio);

                    

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + Resource.Partner;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/SocioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);


            return View("Create", Model);
        }



        public ActionResult Edit(int Id)
        {
            SocioCreditVM vm = new SocioCreditVM();
            try
            {
                var Data = _Cre_SocioRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new SocioCreditVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Partner);
            ViewBag.Action = "Edit";
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);
            ViewBag.ActionView = "/Catalog/SocioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SocioCreditVM vm)
        {
           
            try
            {
                var Data = _Cre_SocioRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_Cre_SocioRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

          

                if (ModelState.IsValid)
                {

                    _Cre_SocioConveniosRepository.DeleteWhere(a => a.Cat_Cre_SocioId_FK == vm.Id); 
                    Data.UpdateSocioCredit(vm, CurrentUserId, CurrentCompanyId, false);
                    _Cre_SocioRepository.Edit(Data);
                    

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Partner);
            ViewBag.Action = "Edit";
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);
            ViewBag.ActionView = "/Catalog/SocioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }



        #endregion
    }
}