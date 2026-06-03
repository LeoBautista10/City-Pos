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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.CartaPorte
{
    public class InsuranceController : BaseController
    {
        // GET: Catalog/Insurance
       
        #region Properties
        private readonly IEntityBaseRepository<Seguros> _SegurosRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public InsuranceController(IEntityBaseRepository<Seguros> SegurosRepository,
        IComboBox ComboBoxExtensions,
        IUnitOfWork _UnitofWork) : base(_UnitofWork)
        {
            _SegurosRepository = SegurosRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }

        #endregion

        #region Actions
        public ActionResult Index()
        {
            List<InsuranceVM> vm_lst = new List<InsuranceVM>();
            try
            {
                var Data_AutoTransPorte = _SegurosRepository.FindBy(a=>a.Cat_CompanyId_FK==CurrentCompanyId);


                foreach (var item in Data_AutoTransPorte)
                    vm_lst.Add(new InsuranceVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Insurance;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch
            {


            }

            return View(vm_lst);
        }

        public ActionResult Create()
        {
            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Insurance);
            ViewBag.Action = "Create";
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(InsuranceVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Seguros newAutoTransporte = new Seguros();
                    newAutoTransporte.UpdateSeguros(vm, CurrentUserId, CurrentCompanyId, true);
                    _SegurosRepository.Add(newAutoTransporte);
                    _unitOfWork.Commit();

                    return RedirectToAction("Detail", new { newAutoTransporte.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Insurance);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var data = _SegurosRepository.GetSingle(a => a.Id == Id);

            if (data == null)
                return RedirectToAction("Index");

            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Insurance);
            ViewBag.Action = "Edit";
            return View("Create", new InsuranceVM(data));

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(InsuranceVM vm)
        {
            try
            {
                var dataEdit = _SegurosRepository.GetSingle(a => a.Id == vm.Id);

                if (dataEdit == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    dataEdit.UpdateSeguros(vm, CurrentUserId, CurrentCompanyId, false);
                    _SegurosRepository.Edit(dataEdit);
                    _unitOfWork.Commit();
                    return RedirectToAction("Detail", new { vm.Id });
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Insurance);
            ViewBag.Action = "Edit";
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var data = _SegurosRepository.GetSingle(a => a.Id == Id);

            if (data == null)
                return RedirectToAction("Index");

            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Insurance);
            ViewBag.Action = "Detail";
            return View("Create", new InsuranceVM(data));

        }

        public ActionResult GetExcelInsurance()
        {
            try
            {

                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.CargoInsurer, typeof(string));
                DT.Columns.Add(Resource.CargoPolicy, typeof(string));
                DT.Columns.Add(Resource.LiabilityInsurance, typeof(string));
                DT.Columns.Add(Resource.CivilLiabilityPolicy, typeof(string));
                DT.Columns.Add(Resource.EnvironmentInsurer, typeof(string));
                DT.Columns.Add(Resource.EnvironmentPolicy, typeof(string));
                DT.Columns.Add(Resource.SurePrime, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));

                var Historical = _SegurosRepository.GetAll();

                foreach(var item in Historical)
                {
                    var DataVM = new InsuranceVM(item);

                    DT.Rows.Add(
                        DataVM.AseguraCarga,
                        DataVM.PolizaCarga,
                        DataVM.AseguraRespCivil,
                        DataVM.PolizaRespCivil,
                        DataVM.AseguraMedAmbiente,
                        DataVM.PolizaMedAmbiente,
                        DataVM.PrimaSeguro,
                        DataVM.Active ? "Si" : "No"
                        );
                }



                string FileName = string.Format("{0}", Resource.Catalog + " " + Resource.Insurance);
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
        #region Private

        private void GetViewbags()
        {
            ViewBag.TypesFigure = _ComboBoxExtensions.GetTypesFigure(true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
        }

        #endregion


    }
}