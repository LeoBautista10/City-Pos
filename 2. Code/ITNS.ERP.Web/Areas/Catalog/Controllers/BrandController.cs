using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class BrandController : BaseController
    {
        // GET: Catalog/Brand
        #region Propierties
        private readonly IEntityBaseRepository<Model.Brand> _BrandRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public BrandController(IEntityBaseRepository<Model.Brand> BrandRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _BrandRepository = BrandRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<BrandVM> list = new List<BrandVM>();
            try
            {
                var Data = _BrandRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                           .AsNoTracking()
                                           .ToList();

                foreach (var item in Data)
                    list.Add(new BrandVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo  Marca ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            

            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Brand;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true,false);

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BrandVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Brand;
            try

            {
                if (_BrandRepository.CodeExists(vm.Name, null,CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Brand newBrand = new Model.Brand();
                    newBrand.UpdateBrand(vm, CurrentUserId, CurrentCompanyId, true);
                    _BrandRepository.Add(newBrand);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, true);

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            BrandVM Model = new BrandVM();

            try
            {
                var updateBrandRepository = _BrandRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBrandRepository == null)
                    return RedirectToAction("Index");

                Model = new BrandVM(updateBrandRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Brand + ": " + Model.Name;
            ViewBag.Action = "Edit";

            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BrandVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Brand + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateBrandRepository = _BrandRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBrandRepository == null)
                    return RedirectToAction("Index");

                if (_BrandRepository.CodeExists(vm.Name, vm.Id,CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateBrandRepository.UpdateBrand(vm, CurrentUserId, CurrentCompanyId, false);
                    _BrandRepository.Edit(updateBrandRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            return View("Create", vm);
        }

        public ActionResult GetExcelBrand()
        {
            try
            {
                DataTable DT = new DataTable(); ;

                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add(Resource.Buyer, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));

                var Data = _BrandRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                           .AsNoTracking()
                                           .ToList();

                foreach(var item in Data)
                {
                    BrandVM DataVM = new BrandVM(item);

                    DT.Rows.Add(
                        DataVM.Code,
                        DataVM.Name,
                        DataVM.Description,
                        DataVM.Buyer,
                        DataVM.Active ? "Si" : "No"
                        );
                }

                string FileName = string.Format(Resource.Brand);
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