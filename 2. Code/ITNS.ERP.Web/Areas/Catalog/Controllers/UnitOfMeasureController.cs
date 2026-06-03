using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System;
using ITNS.ERP.Controllers;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class UnitOfMeasureController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public UnitOfMeasureController(
            IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            ,IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository
            , IComboBox ComboBoxExtensions
            ,IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ICollection<UnitOfMeasureVM> result = new List<UnitOfMeasureVM>();
            
            try
            {
                //var getUnit = _UnitOfMeasureConversionRepository.GetSingle(a=>a.Active);
                foreach (var item in _UnitOfMeasureRepository.GetAll())
                    result.Add(new UnitOfMeasureVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Unidad de Medida;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasure/Index"; 

            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasure/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.UnitOfMeasure;
            ViewBag.Action = "Create";
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            return View("UnitOfMeasure");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UnitOfMeasureVM Model)
        {
            
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.UnitOfMeasure;
            ViewBag.Action = "Create";
            

            try
            {
                if (_UnitOfMeasureRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UnitOfMeasure NewMeasuretUnit = new UnitOfMeasure();
                    UnitOfMeasureConversion NewMeasuretUnitCV = new UnitOfMeasureConversion();
                    

                    NewMeasuretUnit.UpdateMeasureUNit(Model, CurrentUserId, true);
                    _UnitOfMeasureRepository.Add(NewMeasuretUnit);

                    UnitOfMeasureConversionVM UMCVM = new UnitOfMeasureConversionVM()
                    {
                        UnitOfMeasureIdBase = NewMeasuretUnit.Id,
                        ConvertaUnitOfMeasureId = NewMeasuretUnit.Id,
                        Equivalent = 1,
                        Active = true

                    };


                    NewMeasuretUnitCV.UpdateConversionWeightUnits(UMCVM, CurrentUserId, true);
                    _UnitOfMeasureConversionRepository.Add(NewMeasuretUnitCV);
         
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {ModelState.AddModelError("", Resource.AnUnexpectedError);}

            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasure/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            return View("UnitOfMeasure", Model);
        }

        public ActionResult Edit(int Id)
        {
            var UpdateMeasurementUnit = _UnitOfMeasureRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (UpdateMeasurementUnit == null)
                return RedirectToAction("Index");

            UnitOfMeasureVM Model = new UnitOfMeasureVM(UpdateMeasurementUnit);
            

            ViewBag.Title = Resource.Edit + " " + Resource.UnitOfMeasure + ": " + Model.Name;
            ViewBag.Icon = "fa fa-edit";
            ViewBag.Action = "Edit";
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);

            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasure/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("UnitOfMeasure", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UnitOfMeasureVM vm)
        {
         
            try
            {
                
                var UpdateMeasureUnit = _UnitOfMeasureRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (UpdateMeasureUnit == null)
                    return RedirectToAction("Index");
                

                if (_UnitOfMeasureRepository.CodeExists(vm.Code,vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateMeasureUnit.UpdateMeasureUNit(vm,CurrentUserId, false);
                    _UnitOfMeasureRepository.Edit(UpdateMeasureUnit);

                    
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = Resource.Edit + " " + Resource.UnitOfMeasure + ": " + vm.Name;
            ViewBag.Icon = "fa fa-edit";
            ViewBag.Action = "Edit";
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);

            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasure/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("UnitOfMeasure", vm);
        }

        #endregion

        #region Ajax

       
        #endregion
    }
}