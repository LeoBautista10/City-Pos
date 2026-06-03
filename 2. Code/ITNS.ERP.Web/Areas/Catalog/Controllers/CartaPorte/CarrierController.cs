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
    public class CarrierController : BaseController
    {
        // GET: Catalog/Carrier
        #region Properties
        private readonly IEntityBaseRepository<TiposFigura> _TiposFiguraRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public CarrierController(IEntityBaseRepository<TiposFigura> TiposFiguraRepository,
        IComboBox ComboBoxExtensions,
        IUnitOfWork _UnitofWork) : base(_UnitofWork)
        {
            _TiposFiguraRepository = TiposFiguraRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }

        #endregion

        #region Actions
        public ActionResult Index()
        {
            List<TiposFiguraVM> vm_lst = new List<TiposFiguraVM>();
            try
            {
                var Data_AutoTransPorte = _TiposFiguraRepository.FindBy(a=>a.Cat_CompanyId_FK==CurrentCompanyId);


                foreach (var item in Data_AutoTransPorte)
                    vm_lst.Add(new TiposFiguraVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Carrier;";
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
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.CarrierData);
            ViewBag.Action = "Create";
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(TiposFiguraVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TiposFigura newAutoTransporte = new TiposFigura();
                    newAutoTransporte.UpdateTiposFigura(vm, CurrentUserId, CurrentCompanyId, true);
                    _TiposFiguraRepository.Add(newAutoTransporte);
                    _unitOfWork.Commit();

                    return RedirectToAction("Detail", new { newAutoTransporte.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.CarrierData);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var data = _TiposFiguraRepository.GetSingle(a => a.Id == Id);

            if (data == null)
                return RedirectToAction("Index");

            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.CarrierData);
            ViewBag.Action = "Edit";
            return View("Create", new TiposFiguraVM(data));

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(TiposFiguraVM vm)
        {
            try
            {
                var dataEdit = _TiposFiguraRepository.GetSingle(a => a.Id == vm.Id);

                if (dataEdit == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    dataEdit.UpdateTiposFigura(vm, CurrentUserId, CurrentCompanyId, false);
                    _TiposFiguraRepository.Edit(dataEdit);
                    _unitOfWork.Commit();
                    return RedirectToAction("Detail", new { vm.Id });
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.CarrierData);
            ViewBag.Action = "Edit";
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var data = _TiposFiguraRepository.GetSingle(a => a.Id == Id);

            if (data == null)
                return RedirectToAction("Index");

            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.CarrierData);
            ViewBag.Action = "Detail";
            return View("Create", new TiposFiguraVM(data));

        }

        public ActionResult GetExcelCarrier()
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.TypesFigure, typeof(string));
                DT.Columns.Add(Resource.RFC, typeof(string));
                DT.Columns.Add(Resource.DriversLicense, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));


                var Data_AutoTransPorte = _TiposFiguraRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);


                foreach (var item in Data_AutoTransPorte)
                {
                    var DataVM = new TiposFiguraVM(item);

                    DT.Rows.Add(
                        DataVM.TipoFIgura,
                        DataVM.RFCFigura,
                        DataVM.NumeroLiciencia,
                        DataVM.NombreFigura,
                        DataVM.Active ? "Si" : "No"
                        );
                }



                string FileName = string.Format("{0}", Resource.Catalog + " " + Resource.CarrierData);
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