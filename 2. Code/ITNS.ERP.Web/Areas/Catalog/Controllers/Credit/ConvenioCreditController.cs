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
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Credit
{
    public class ConvenioCreditController : BaseController
    {


        #region Properties
        private readonly IEntityBaseRepository<Cre_Convenio> _Cre_ConvenioRepository;
        #endregion
        #region Constructor
        public ConvenioCreditController(
            IEntityBaseRepository<Cre_Convenio> Cre_ConvenioRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _Cre_ConvenioRepository = Cre_ConvenioRepository;
        }
        #endregion





        #region Actions


        public ActionResult Index()
        {
            ICollection<ConvenioCreditVM> list = new List<ConvenioCreditVM>();
            try
            {
                list = _Cre_ConvenioRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                                   .AsNoTracking()
                                                   .ToList()
                                                   .Select(a => new ConvenioCreditVM(a))
                                                   .ToList();
             

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo Convenio;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch(Exception e) { }
            ViewBag.ActionMenuUrl = "/Catalog/ConvenioCredit/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", list);
        }


        public ActionResult Create()
        {
            
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Agreement);
            ViewBag.ActionView = "/Catalog/ConvenioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ConvenioCreditVM Model)
        {
            try
            {
                if (_Cre_ConvenioRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Cre_Convenio newCre_Convenio = new Cre_Convenio();
                    newCre_Convenio.UpdateConvenioCredit(Model, CurrentUserId, CurrentCompanyId, true);
                    _Cre_ConvenioRepository.Add(newCre_Convenio);



                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.CodeExists); }

            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Partner;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/ConvenioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";



            return View("Create", Model);
        }


        public ActionResult Edit(int Id)
        {
            ConvenioCreditVM vm = new ConvenioCreditVM();
            try
            {
                var Data = _Cre_ConvenioRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new ConvenioCreditVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Partner);
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/ConvenioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ConvenioCreditVM vm)
        {
            try
            {
                var Data = _Cre_ConvenioRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_Cre_ConvenioRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateConvenioCredit(vm, CurrentUserId, CurrentCompanyId, false);
                    _Cre_ConvenioRepository.Edit(Data);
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
            ViewBag.ActionView = "/Catalog/ConvenioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }



        #endregion



    }
}