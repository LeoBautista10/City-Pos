using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class RecargasRegionController : BaseController
    {


        #region Properties
        private readonly IEntityBaseRepository<POS_RecargasRegion> _POS_RecargasRegionRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public RecargasRegionController(
            IEntityBaseRepository<POS_RecargasRegion> POS_RecargasRegionRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _POS_RecargasRegionRepository = POS_RecargasRegionRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        // GET: Catalog/RecargasRegion
        public ActionResult Index()
        {
            List<RecargasRegionVM> lst_data = new List<RecargasRegionVM>();

            var data = _POS_RecargasRegionRepository.GetAll();

            foreach (var item in data)
                lst_data.Add(new RecargasRegionVM(item));

            return View(lst_data);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": Recargas Lada" ;
            ViewBag.Action = "Create";
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RecargasRegionVM vm)
        {
            try
            {

                if (_POS_RecargasRegionRepository.GetAll().Any(a => a.Value == vm.Value && a.Code == vm.Code))
                {
                    ModelState.AddModelError("Code", Resource.CodeExists);
                    ModelState.AddModelError("Value", Resource.CodeExists);
                    goto _Return;
                }
                if (ModelState.IsValid)
                {
                    POS_RecargasRegion Data = new POS_RecargasRegion();
                    Data.Code = vm.Code;
                    Data.Value = vm.Value;
                    Data.Active = vm.Active;
                    Data.Created_Date = DateTime.Now;
                    Data.Created_User = CurrentUserId;

                    _POS_RecargasRegionRepository.Add(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

               

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Recargas Loalizacion;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _Return:
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            RecargasRegionVM Model = new RecargasRegionVM();

            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            try
            {
                var DataUpdate = _POS_RecargasRegionRepository.GetSingle(a => a.Id == Id);
                if (DataUpdate == null)
                    return RedirectToAction("Index");

                Model = new RecargasRegionVM(DataUpdate);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " : " + Model.Code;
            ViewBag.Action = "Edit";


            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RecargasRegionVM vm)
        {
            ViewBag.Title = Resource.Edit + " : " + vm.Code;
            ViewBag.Action = "Edit";
            if (_POS_RecargasRegionRepository.GetAll().Any(a => a.Value == vm.Value && a.Code==vm.Code && a.Id!=vm.Id))
            {
                ModelState.AddModelError("Code", Resource.CodeExists);
                ModelState.AddModelError("Value", Resource.CodeExists);
                goto _Return;
            }
                

            try
            {
                var DataUpdate = _POS_RecargasRegionRepository.GetSingle(a => a.Id == vm.Id);
                if (DataUpdate == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    DataUpdate.Value = vm.Value;
                    DataUpdate.Active = vm.Active;
                    DataUpdate.Modified_Date = DateTime.Now;
                    DataUpdate.Modified_User = CurrentUserId;

                    _POS_RecargasRegionRepository.Edit(DataUpdate);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
           _Return:
            return View("Create", vm);
        }


    }
}