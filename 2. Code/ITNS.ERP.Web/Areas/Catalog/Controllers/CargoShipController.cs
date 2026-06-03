using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using ITNS.ERP.Web.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CargoShipController : BaseController
    {

        #region Propierties
        private readonly IEntityBaseRepository<CargoShip> _CargoShipRepository;        
        #endregion

        #region Constructor
        public CargoShipController(IEntityBaseRepository<CargoShip> CargoShipRepository
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CargoShipRepository = CargoShipRepository;            
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<CargoShipVM> list = new List<CargoShipVM>();
            try
            {
                var Data = _CargoShipRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new CargoShipVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo  CargoShip ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }


            return View("Index", list);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Port;
            ViewBag.Action = "Create";            

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CargoShipVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Port;
            try

            {
                if (_CargoShipRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    CargoShip newBuyers = new CargoShip();
                    newBuyers.UpdateCargoShip(vm, CurrentUserId, CurrentCompanyId, true);
                    _CargoShipRepository.Add(newBuyers);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";            


            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            CargoShipVM Model = new CargoShipVM();

            try
            {
                var updateCargoShipRepository = _CargoShipRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateCargoShipRepository == null)
                    return RedirectToAction("Index");

                Model = new CargoShipVM(updateCargoShipRepository);
            }
            catch
            {
                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Port + ": " + Model.Name;
            ViewBag.Action = "Edit";


            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CargoShipVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Port + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateCargoShipRepository = _CargoShipRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateCargoShipRepository == null)
                    return RedirectToAction("Index");

                if (_CargoShipRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateCargoShipRepository.UpdateCargoShip(vm, CurrentUserId, CurrentCompanyId, false);
                    _CargoShipRepository.Edit(updateCargoShipRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            

            return View("Create", vm);
        }
        #endregion
    }
}