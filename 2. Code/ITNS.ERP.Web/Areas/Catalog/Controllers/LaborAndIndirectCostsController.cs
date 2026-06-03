using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class LaborAndIndirectCostsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<LaborAndIndirectCosts> _LaborAndIndirectCostsRepository;
        private readonly IEntityBaseRepository<Machine> _MachineRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public LaborAndIndirectCostsController(
            IEntityBaseRepository<LaborAndIndirectCosts> LaborAndIndirectCostsRepository
            , IEntityBaseRepository<Machine> MachineRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _LaborAndIndirectCostsRepository = LaborAndIndirectCostsRepository;
            _MachineRepository = MachineRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/LaborAndIndirectCosts/Index";

            List<MachineVM> machines = new List<MachineVM>();

            try
            {
                foreach (var item in _MachineRepository.GetItems(CurrentCompanyId, null))
                    machines.Add(new MachineVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo  Mano de obra y costos indirectos ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View("Index", machines);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(List<MachineVM> Machines)
        {
            ViewBag.ActionMenuUrl = "/Catalog/LaborAndIndirectCosts/Index";

            if (ModelState.IsValid)
            {
                try
                {
                    bool IsNew = false;

                    if (Machines != null)
                    {
                        foreach (MachineVM machine in Machines)
                        {
                            IsNew = false;
                            LaborAndIndirectCosts LaborAndIndirectCosts = _LaborAndIndirectCostsRepository.GetSingle(a => a.Cat_MachineId_FK == machine.Id);
                            IsNew = LaborAndIndirectCosts == null;
                            if (IsNew)
                                LaborAndIndirectCosts = new LaborAndIndirectCosts();

                            LaborAndIndirectCosts.SetData(machine, CurrentUserId, IsNew);
                            if (IsNew)
                            {
                                _LaborAndIndirectCostsRepository.Add(LaborAndIndirectCosts);
                            }
                            else
                            {
                                _LaborAndIndirectCostsRepository.Edit(LaborAndIndirectCosts);
                            }
                        }
                    }

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }

            return View("Index", Machines);
        }

        #endregion
    }
}