using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Data;
using System.Transactions;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin, CRE_Admin")]
    public class CandadoController : BaseController
    {

        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;

        public CandadoController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreCandadoRepository = CreCandadoRepository;
        }

        public ActionResult Index() {
            List<CreCandadoVM> vm = new List<CreCandadoVM>();
            try
            {
                foreach (var item in _CreCandadoRepository.All)
                {
                    vm.Add(new CreCandadoVM(item));
                }
            }
            catch { vm = new List<CreCandadoVM>(); }
            return View(vm);
        }

        public ActionResult Detail(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            ViewBag.Id = Id;
            ViewBag.Action = "Detail";
            return View(GetRecord(Id));
        }

        public ActionResult Edit(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("Index");

            ViewBag.Id = Id;
            ViewBag.Action = "Edit";
            return View(GetRecord(Id));
        }

        [HttpPost]
        public ActionResult Edit(CreCandadoVM vm)
        {
            return RedirectToAction("Index");
        }

        private CreCandadoVM GetRecord(string Id)
        {
            CreCandadoVM vm = null;
            try
            {

                int _Id = 0;
                if (int.TryParse(Id, out _Id))
                {
                    var result = _CreCandadoRepository.GetSingle(a => a.Id == _Id);
                    if (result != null)
                        vm = new CreCandadoVM(result);
                }


            }
            catch { vm = null; }
            return vm;
        }

    }
}