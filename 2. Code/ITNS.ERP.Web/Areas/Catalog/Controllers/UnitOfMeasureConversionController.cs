using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Controllers;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    
    public class UnitOfMeasureConversionController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversion;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor

        public UnitOfMeasureConversionController(
        IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversion
        ,IComboBox ComboBoxExtensions
        ,IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _UnitOfMeasureConversion = UnitOfMeasureConversion;
            _ComboBoxExtensions = ComboBoxExtensions;
        }

        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<UnitOfMeasureConversionVM> result = new List<UnitOfMeasureConversionVM>();
            try
            {
                var data = _UnitOfMeasureConversion.FindBy(a => a.UM_Base_UnitOfMeasureId_FK != a.UM_Convert_UnitOfMeasureId_FK && a.UnitOfMeasureConversionByItem==null)
                                                   .OrderBy(a => a.UM_Base_UnitOfMeasureId_FK)
                                                   .Include(a=>a.UM_Base_UnitOfMeasure)
                                                   .Include(a=>a.UM_Convert_UnitOfMeasure)
                                                   .AsNoTracking()
                                                   .ToList();
                foreach (var item in data)
                    result.Add(new UnitOfMeasureConversionVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Conversión de unidades de peso;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasureConversion/Index";

            return View(result);
        }
        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasureConversion/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ConversionOfWeightUnits;
            ViewBag.Action = "Create";
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(List<UnitOfMeasureConversionVM> Data)
        {
            try
            {
                for(int i=0; i<Data.Count; i++)
                {
                    UnitOfMeasureConversionVMValidator validator = new UnitOfMeasureConversionVMValidator();
                    UnitOfMeasureConversionVM vm = new UnitOfMeasureConversionVM()
                    {
                        UnitOfMeasureIdBase = Data[i].UnitOfMeasureIdBase,
                        ConvertaUnitOfMeasureId = Data[i].ConvertaUnitOfMeasureId,
                        Equivalent = Data[i].Equivalent,
                        Active = Data[i].Active
                    };

                    var results = validator.Validate(Data[i]);

                    if (!results.IsValid)
                    {
                        foreach (var failure in results.Errors)
                            ModelState.AddModelError(string.Format("[{0}].{1}",i, failure.PropertyName), failure.ErrorMessage);
                        
                    }
                }

                if (ModelState.IsValid)
                {
                    UnitOfMeasureConversion NewConvert = new UnitOfMeasureConversion();

                    foreach (var item in Data)
                    {
                        UnitOfMeasureConversionVM vm = new UnitOfMeasureConversionVM
                        {
                            UnitOfMeasureIdBase = item.UnitOfMeasureIdBase,
                            ConvertaUnitOfMeasureId = item.ConvertaUnitOfMeasureId,
                            Equivalent = item.Equivalent,
                            Active = item.Active
                        };

                        NewConvert.UpdateConversionWeightUnits(vm, CurrentUserId, true);
                        _UnitOfMeasureConversion.Add(NewConvert);
                        _unitOfWork.Commit();
                    }
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasureConversion/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ConversionOfWeightUnits;
            ViewBag.Action = "Create";
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            return View();
        }



        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult SaveUMConversions(List<UnitOfMeasureConversionVM> Data)
        {
            try
            {
                UnitOfMeasureConversion NewConvert = new UnitOfMeasureConversion();

              
                    foreach (var item in Data)
                    {
                    

                        UnitOfMeasureConversionVM vm = new UnitOfMeasureConversionVM
                        {
                            UnitOfMeasureIdBase = item.UnitOfMeasureIdBase,
                            ConvertaUnitOfMeasureId = item.ConvertaUnitOfMeasureId,
                            Equivalent = item.Equivalent,
                            Active = item.Active
                        };

                        NewConvert.UpdateConversionWeightUnits(vm, CurrentUserId, true);
                        _UnitOfMeasureConversion.Add(NewConvert);
                        _unitOfWork.Commit();
                    }
               
                

                return Json(1);
            }
            catch 
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetConversionExist(int Id_1,int Id_2)
        {
           
                var exist = _UnitOfMeasureConversion.GetSingle(a => a.UM_Base_UnitOfMeasureId_FK == Id_1 && a.UM_Convert_UnitOfMeasureId_FK == Id_2);
                if (exist != null)
                    return Json(true);
                else
                    return Json(false);
           

        }

        [HttpPost]
        public ActionResult GetConversionEdit(int Id)
        {
            try
            {
                var _data = _UnitOfMeasureConversion.FindBy(a => a.Id == Id).
                            Select(a=>new
                            {
                                a.Id,
                                a.UM_Base_UnitOfMeasureId_FK,
                                a.UM_Convert_UnitOfMeasureId_FK,
                                a.Equivalent,
                                a.Active
                            });
                if (_data != null)
                    return Json(_data);
                else
                    return Json(0);
            }
            catch
            {
                return Json(0);
            }

        }

        [HttpPost]
        public ActionResult Edit(List<UnitOfMeasureConversionVM> Data)
        {
            try
            {

                foreach (var item in Data)
                {
                    var dat = _UnitOfMeasureConversion.GetAll().FirstOrDefault(a => a.Id == item.Id);
                    if (dat == null)
                        return Json(0);


                    dat.Active = item.Active;
                    dat.Equivalent = item.Equivalent.Value;

                    _UnitOfMeasureConversion.Edit(dat);
                }
                _unitOfWork.Commit();

             
                    return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [OutputCache(Duration = 60, VaryByParam = "base_UOM_Code;convertTo_UOM_Code;", Location = OutputCacheLocation.Server)]
        public ActionResult GetValueUOMConversion(string base_UOM_Code, string convertTo_UOM_Code)
        {


            var uomConversion = _UnitOfMeasureConversion.FindBy(a => a.UM_Base_UnitOfMeasure.Code == base_UOM_Code && 
                                                             a.UM_Convert_UnitOfMeasure.Code == convertTo_UOM_Code && a.Active)
                .Select(a=>new 
                {
                    a.Id, 
                    uomBaseId=a.UM_Base_UnitOfMeasureId_FK, 
                    uomConvertedId=a.UM_Convert_UnitOfMeasureId_FK, 
                    a.Equivalent
                })
                .FirstOrDefault();

            if (uomConversion == null)
                return Json(0);

            return Json(uomConversion);

            
            
        }
        #endregion

    }
}