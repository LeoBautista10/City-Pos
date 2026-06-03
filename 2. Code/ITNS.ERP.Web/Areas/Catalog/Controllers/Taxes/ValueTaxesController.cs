using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;
using System;
using ITNS.ERP.Data.Extensions.Catalog.Taxes;
using System.Data;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ValueTaxesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public ValueTaxesController(
            IEntityBaseRepository<ValueTaxes> ValueTaxesRepository,
            IComboBox ComboBoxExtensions,
            IUnitOfWork _UnitOfWork) : base(_UnitOfWork)
        {
            _ValueTaxesRepository = ValueTaxesRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        // GET: Catalog/ValueTaxes
        public ActionResult Index()
        {
            ICollection<ValueTaxesVM> VT_List = new List<ValueTaxesVM>();

            try
            {
                var Data = _ValueTaxesRepository.GetAll();

                foreach (var item in Data)
                {
                    VT_List.Add(new ValueTaxesVM(item));



                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo ValueTaxes;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/valueTaxes/Index";
            //ViewBag.ActionMenuOperation = "Detail";

            return View("Index", VT_List);
        }

        public ActionResult Create()
        {
            ViewBag.Title = ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Percentage + " " + Resource.Of2 + " " + Resource.Tax;

            ViewBag.TaxClass_Id = _ComboBoxExtensions.GetTaxClass(1, true);
            ViewBag.Tax_Id = _ComboBoxExtensions.GetTax(1, true);

            ViewBag.Action = "Create";
            //ViewBag.ActionView = "/Catalog/ValueTaxes/Index";
            //ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ValueTaxesVM vm)
        {
            ViewBag.Title = ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Percentage + " " + Resource.Of2 + " " + Resource.Tax;

            try
            {

                if (ModelState.IsValid)
                {
                    ValueTaxes newValueTax = new ValueTaxes();
                    newValueTax.UpdateValueTaxes(vm, CurrentUserId, true);
                    _ValueTaxesRepository.Add(newValueTax);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.TaxClass_Id = _ComboBoxExtensions.GetTaxClass(1, true);
            ViewBag.Tax_Id = _ComboBoxExtensions.GetTax(1, true);
            // ViewBag.ActionView = "/Catalog/ValueTaxes/Index";
            //ViewBag.ActionMenuOperation = "Write";

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var updateValueTax = _ValueTaxesRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (updateValueTax == null)
                return RedirectToAction("Index");

            ValueTaxesVM vm = new ValueTaxesVM(updateValueTax);
            ViewBag.Title = Resource.Edit + " " + Resource.Percentage + " " + Resource.Of2 + " " + Resource.Tax;

            ViewBag.Action = "Edit";
            ViewBag.TaxClass_Id = _ComboBoxExtensions.GetTaxClass(1, true);
            ViewBag.Tax_Id = _ComboBoxExtensions.GetTax(1, true);
            //ViewBag.ActionMenuUrl = "/Catalog/valueTaxes/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ValueTaxesVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Percentage + " " + Resource.Of2 + " " + Resource.Tax;
            ViewBag.Action = "Edit";

            try
            {
                var updateValueTax = _ValueTaxesRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (updateValueTax == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    updateValueTax.UpdateValueTaxes(vm, CurrentUserId, false);
                    _ValueTaxesRepository.Edit(updateValueTax);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.TaxClass_Id = _ComboBoxExtensions.GetTaxClass(1, true);
            ViewBag.Tax_Id = _ComboBoxExtensions.GetTax(1, true);
            //ViewBag.ActionMenuUrl = "/Catalog/valueTaxes/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        public ActionResult GetExcelValueTaxes()
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.TaxClass, typeof(string));
                DT.Columns.Add(Resource.Tax, typeof(string));
                DT.Columns.Add(Resource.Percentage, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));

                var Data = _ValueTaxesRepository.GetAll();

                foreach(var item in Data)
                {
                    var DataVM = new ValueTaxesVM(item);

                    DT.Rows.Add(
                        DataVM.TaxClassName,
                        DataVM.TaxName,
                        DataVM.Value,
                        DataVM.Active ? "Si" : "No"
                        );
                }

                string FileName = string.Format("{0}", Resource.Percentage + " " + Resource.Of2 + " " + Resource.Tax);
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch (Exception e)
            {
                return Content(e.Message);
            }

        }

        #endregion

        #region Ajax

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetvalueTaxById(int TaxId)
        {

            try
            {
                var TaxValue = _ValueTaxesRepository.GetTaxValueById(TaxId);// _ValueTaxesRepository.GetSingle(a => a.Id == TaxId && a.Active && a.Percentage);

                if (TaxValue == null)
                    return Json(0);

                return Json(new { TaxValue= TaxValue.Value });
            }
            catch 
            {

                return Json(0);
            }
        }

        #endregion

    }
}