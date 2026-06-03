using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.CartaPorte;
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
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.CartaPorte
{
    public class VehicleIdentificationController : BaseController
    {
        // GET: Catalog/VehicleIdentification
        #region Properties
        private readonly IEntityBaseRepository<IdentificacionVehicular> _IdentificacionVehicularRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public VehicleIdentificationController(IEntityBaseRepository<IdentificacionVehicular> IdentificacionVehicularVMRepository,
        IComboBox ComboBoxExtensions,
        IUnitOfWork _UnitofWork) : base(_UnitofWork)
        {
            _IdentificacionVehicularRepository = IdentificacionVehicularVMRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }

        #endregion

        #region Actions

        public ActionResult Index()
        {
            List<IdentificacionVehicularVM> vm_lst = new List<IdentificacionVehicularVM>();
            try
            {
                var Data_IdentificacionVehicular = _IdentificacionVehicularRepository.FindBy(a=>a.Cat_CompanyId_FK==CurrentCompanyId).Include(a => a.SAT_CPorte_ConfiguracionVehicular);


                foreach (var item in Data_IdentificacionVehicular)
                    vm_lst.Add(new IdentificacionVehicularVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo VehicleIdentification;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            catch
            {


            }
            
            return View(vm_lst);
        }

        public ActionResult Create()
        {
            ViewBag.VehicleConfiguration = _ComboBoxExtensions.GetVehicleConfiguration(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.VehicleIdentification);
            ViewBag.Action = "Create";
            ViewBag.Seguros = _ComboBoxExtensions.GetSeguro(CurrentCompanyId,true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(IdentificacionVehicularVM vm)
        {
            try
            {
                if (_IdentificacionVehicularRepository.PlacaExists(vm.Placa, null, CurrentCompanyId))
                    ModelState.AddModelError("Placa",string.Format("{0} {1}", Resource.LicensePlate, Resource.ItAlreadyExists));

                if (ModelState.IsValid)
                {
                    IdentificacionVehicular newIdentificacionVehicular = new IdentificacionVehicular();
                    newIdentificacionVehicular.UpdateIdentificacionVehicular(vm, CurrentUserId, CurrentCompanyId, true);
                    _IdentificacionVehicularRepository.Add(newIdentificacionVehicular);
                    _unitOfWork.Commit();

                    return RedirectToAction("Detail", new { newIdentificacionVehicular.Id });
                }
            }
            catch (Exception  e)
            {            

                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            ViewBag.VehicleConfiguration = _ComboBoxExtensions.GetVehicleConfiguration(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.VehicleIdentification);
            ViewBag.Action = "Create";
            ViewBag.Seguros = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var data = _IdentificacionVehicularRepository.FindBy(a => a.Id == Id).Include(a => a.SAT_CPorte_ConfiguracionVehicular).FirstOrDefault(); 

            if (data == null)
                return RedirectToAction("Index");

            ViewBag.VehicleConfiguration = _ComboBoxExtensions.GetVehicleConfiguration(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.VehicleIdentification);
            ViewBag.Action = "Edit";
            ViewBag.Seguros = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            return View("Create", new IdentificacionVehicularVM(data));

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(IdentificacionVehicularVM vm)
        {
            try
            {
                var dataEdit = _IdentificacionVehicularRepository.GetSingle(a => a.Id == vm.Id);

                if (dataEdit == null)
                    return RedirectToAction("Index");

                if (_IdentificacionVehicularRepository.PlacaExists(vm.Placa, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Placa", string.Format("{0} {1}", Resource.LicensePlate, Resource.ItAlreadyExists));

                if (ModelState.IsValid)
                {
                    dataEdit.UpdateIdentificacionVehicular(vm, CurrentUserId, CurrentCompanyId, false);
                    _IdentificacionVehicularRepository.Edit(dataEdit);
                    _unitOfWork.Commit();
                    return RedirectToAction("Detail", new { vm.Id });
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.VehicleConfiguration = _ComboBoxExtensions.GetVehicleConfiguration(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.VehicleIdentification);
            ViewBag.Action = "Edit";
            ViewBag.Seguros = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var data = _IdentificacionVehicularRepository.FindBy(a => a.Id == Id).Include(a => a.SAT_CPorte_ConfiguracionVehicular).FirstOrDefault();

            if (data == null)
                return RedirectToAction("Index");

            

            ViewBag.VehicleConfiguration = _ComboBoxExtensions.GetVehicleConfiguration(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.VehicleIdentification);
            ViewBag.Action = "Detail";
            ViewBag.Seguros = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Region = _ComboBoxExtensions.GetRegion(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);

            return View("Create", new IdentificacionVehicularVM(data));

        }

        public ActionResult GetExcelVehicle()
        {

            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Name, typeof(string));
                dt.Columns.Add(Resource.VehicleConfiguration, typeof(string));
                dt.Columns.Add(Resource.LicensePlate, typeof(string));
                dt.Columns.Add(Resource.ModelYear, typeof(string));
                dt.Columns.Add(Resource.Description, typeof(string));
                dt.Columns.Add(Resource.Active, typeof(string));
                dt.Columns.Add(Resource.Region, typeof(string));
                dt.Columns.Add(Resource.Capacities, typeof(decimal));

                var History = _IdentificacionVehicularRepository.GetAll();

                foreach(var item in History)
                {
                    var DataVM = new IdentificacionVehicularVM(item);

                    dt.Rows.Add(
                        DataVM.Code,
                        DataVM.Name,
                        DataVM.ConfiguracionVehicular,
                        DataVM.Placa,
                        DataVM.AnioModelo,
                        DataVM.Description,
                        DataVM.Active ? "Si" : "No",
                        DataVM.Region,
                        DataVM.Max_Load
                        );
                }

                string FileName = string.Format("{0}", Resource.Catalog + " " + Resource.VehicleIdentification);
                var FileBytes = Utilities.DataTableToExcel(dt, FileName, true);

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