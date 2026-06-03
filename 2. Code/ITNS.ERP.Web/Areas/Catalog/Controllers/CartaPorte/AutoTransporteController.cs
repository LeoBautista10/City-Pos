using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

// GET: Catalog/AutoTransporte
namespace ITNS.ERP.Web.Areas.Catalog.Controllers.CartaPorte
{
    public class AutoTransporteController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<AutoTransporte> _AutoTransporteRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public AutoTransporteController(IEntityBaseRepository<AutoTransporte> AutoTransporteVMRepository,
        IComboBox ComboBoxExtensions,
        IUnitOfWork _UnitofWork) : base(_UnitofWork)
            {
                _AutoTransporteRepository = AutoTransporteVMRepository;
                _ComboBoxExtensions = ComboBoxExtensions;
            }

        #endregion

        #region Actions
        public ActionResult Index()
        {
            List<AutoTransporteVM> vm_lst = new List<AutoTransporteVM>();
            try
            {
                List<AutoTransporte> Data_AutoTransPorte = _AutoTransporteRepository.FindBy(a=>a.Cat_CompanyId_FK==CurrentCompanyId).ToList();


                foreach (AutoTransporte item in Data_AutoTransPorte)
                    vm_lst.Add(new AutoTransporteVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo AutoTransporte;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {


            }

            return View(vm_lst);
        }

        public ActionResult Create()
        {
            ViewBag.PermissionType = _ComboBoxExtensions.GetPermissionType(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.PermissionType);
            ViewBag.Action = "Create";
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(AutoTransporteVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    AutoTransporte newAutoTransporte = new AutoTransporte();
                    newAutoTransporte.UpdateAutoTransporte(vm, CurrentUserId, CurrentCompanyId, true);
                    _AutoTransporteRepository.Add(newAutoTransporte);
                    _unitOfWork.Commit();

                    return RedirectToAction("Detail", new { newAutoTransporte.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            ViewBag.PermissionType = _ComboBoxExtensions.GetPermissionType(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.PermissionType);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var data = _AutoTransporteRepository.GetSingle(a => a.Id == Id);

            if (data == null)
                return RedirectToAction("Index");

            ViewBag.PermissionType = _ComboBoxExtensions.GetPermissionType(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PermissionType);
            ViewBag.Action = "Edit";
            return View("Create", new AutoTransporteVM(data));

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(AutoTransporteVM vm)
        {
            try
            {
                var dataEdit = _AutoTransporteRepository.GetSingle(a => a.Id == vm.Id);

                if (dataEdit == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    dataEdit.UpdateAutoTransporte(vm, CurrentUserId, CurrentCompanyId, false);
                    _AutoTransporteRepository.Edit(dataEdit);
                    _unitOfWork.Commit();
                    return RedirectToAction("Detail", new { vm.Id });
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PermissionType = _ComboBoxExtensions.GetPermissionType(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PermissionType);
            ViewBag.Action = "Edit";
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var data = _AutoTransporteRepository.GetSingle(a => a.Id == Id);

            if (data == null)
                return RedirectToAction("Index");

            ViewBag.PermissionType = _ComboBoxExtensions.GetPermissionType(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PermissionType);
            ViewBag.Action = "Detail";
            return View("Create", new AutoTransporteVM(data));

        }

        public ActionResult GetExcelAutoTransporte()
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.PermitNumber, typeof(string));
                DT.Columns.Add(Resource.PermissionType, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));

                List<AutoTransporte> Data_AutoTransPorte = _AutoTransporteRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).ToList();


                foreach (AutoTransporte item in Data_AutoTransPorte)
                {
                    var DataVM = new AutoTransporteVM(item);

                    DT.Rows.Add(
                        DataVM.NumPermiso,
                        DataVM.TipoPermiso,
                        DataVM.Description,
                        DataVM.Active ? "Si" : "No"
                        );
                }


                string FileName = string.Format("{0}", Resource.Catalog + " AutoTransporte");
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