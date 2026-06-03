using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using Utilities = ITNS.ERP.Web.Helpers.Utilities;
using System.Data;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class TaxesController : BaseController
    {
        // GET: Catalog/Taxes
        #region Properties
        private readonly IEntityBaseRepository<Model.Taxes> _TaxesRepository;
        #endregion

        #region Constructor
        public TaxesController(IEntityBaseRepository<Model.Taxes> TaxesRepository
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _TaxesRepository = TaxesRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection< TaxesVM> result = new List<TaxesVM>();
            try
            {
                foreach (var item in _TaxesRepository.GetAll())
                    result.Add(new TaxesVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Taxes;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionView = "/Catalog/Taxes/Index";
            return View(result);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Taxes;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Taxes/Index";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TaxesVM vm)
        {
            try
            {
                
                
                if (_TaxesRepository.CodeExists(vm.Code,null))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.Taxes newTaxes = new Model.Taxes();
                    newTaxes.UpdateTaxes(vm, CurrentUserId, true);
                    _TaxesRepository.Add(newTaxes);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch(Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Taxes;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/Taxes/Index";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Taxes = _TaxesRepository.GetSingle(a => a.Id == Id);
            if (_Taxes == null)
                return RedirectToAction("Index");

            TaxesVM vm = new TaxesVM(_Taxes);
            ViewBag.Title = Resource.Edit + " " + Resource.Taxes + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Taxes/Index";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TaxesVM vm)
        {
            try
            {
                var updateTaxes = _TaxesRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id );

                if (updateTaxes == null)
                    return RedirectToAction("Index");

                if (_TaxesRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateTaxes.UpdateTaxes(vm, CurrentUserId, true);
                    _TaxesRepository.Edit(updateTaxes);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Taxes + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Taxes/Index";
            return View("Create", vm);
        }

        public ActionResult GetExcelTaxes()
        {

            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));

                var Data = _TaxesRepository.GetAll();

                foreach(var item in Data)
                {
                    var DataVM = new TaxesVM(item);

                    DT.Rows.Add(
                        DataVM.Code,
                        DataVM.Name,
                        DataVM.Description,
                        DataVM.Active ? "Si" : "No"
                        );
                }

                string FileName = string.Format("{0} {1}", Resource.Catalog, Resource.Taxes);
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

    }
}