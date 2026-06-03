using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.Credit;
using System.Data.Entity.Validation;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class MarcaController : BaseController
    {
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;

        public MarcaController(
            IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreMarcaRepository = CreMarcaRepository;
        }
        public ActionResult Index(int OS = 0)
        {
            List<CreMarcaVM> vm = new List<CreMarcaVM>();
            foreach (var item in _CreMarcaRepository.All)
                vm.Add(new CreMarcaVM(item));

            return View(vm);
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            return View("Detail", new CreMarcaVM());
        }

        [HttpPost]
        public ActionResult Create(CreMarcaVM vm)
        {
            ViewBag.Action = "Create";

            try
            {
                CreMarca item = new CreMarca();
                if (_CreMarcaRepository.Existe(vm.Nombre, null))
                {
                    ModelState.AddModelError("Nombre", "Ya existe una marca con este nombre.");
                } 
                else
                {
                    item.SetData(vm, CurrentUserId, true);
                    _CreMarcaRepository.Add(item);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (DbEntityValidationException ee)
            {
                CreditPOSHelper.LogError("Marca.Create: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Marca.Create");
            }
            catch (Exception ex)
            {
                CreditPOSHelper.LogError("Marca.Create: " + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "Credit.Marca.Create");
            }



            return View("Detail", vm);
        }

        public ActionResult Detail(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            CreMarcaVM vm = null;
            try
            {
                int _Id = Convert.ToInt32(Id);
                var item = _CreMarcaRepository.GetSingle(a => a.Id == _Id);
                if (item != null)
                {
                    vm = new CreMarcaVM(item);
                }
            }
            catch { }
            ViewBag.Action = "Detail";
            return View("Detail", vm);

        }

        public ActionResult Edit(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            CreMarcaVM vm = null;
            try
            {
                int _Id = Convert.ToInt32(Id);
                var item = _CreMarcaRepository.GetSingle(a => a.Id == _Id);
                if (item != null)
                {
                    vm = new CreMarcaVM(item);
                }
            }
            catch { }
            ViewBag.Action = "Edit";
            return View("Detail", vm);

        }

        [HttpPost]
        public ActionResult Edit(CreMarcaVM vm)
        {
            ViewBag.Action = "Edit";

            try
            {
                CreMarca item = new CreMarca();
                item.SetData(vm, CurrentUserId, true);
                _CreMarcaRepository.Edit(item);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch { }
            return View("Detail", vm);
        }

    }
}