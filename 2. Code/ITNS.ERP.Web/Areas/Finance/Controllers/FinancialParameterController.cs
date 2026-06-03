using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using System;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{

    public class FinancialParameterController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<LaborAndIndirectCosts> _LaborAndIndirectCostsRepository;
        private readonly IEntityBaseRepository<FinancialParameter> _FinancialParameterRepository;
        private readonly IEntityBaseRepository<Machine> _MachineRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public FinancialParameterController(
            IEntityBaseRepository<LaborAndIndirectCosts> LaborAndIndirectCostsRepository
            , IEntityBaseRepository<FinancialParameter> FinancialParameterRepository
            , IEntityBaseRepository<Machine> MachineRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _LaborAndIndirectCostsRepository = LaborAndIndirectCostsRepository;
            _FinancialParameterRepository = FinancialParameterRepository;
            _MachineRepository = MachineRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Finance/FinancialParameter/Index";

            FinancialParameterVM result = new FinancialParameterVM();
            List<MachineVM> machines = new List<MachineVM>();

            var FinancialParameter = _FinancialParameterRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
            if (FinancialParameter != null)
                result = new FinancialParameterVM(FinancialParameter);

            foreach (var item in _MachineRepository.GetItems(CurrentCompanyId, null))
                machines.Add(new MachineVM(item));

            try
            {

            }
            catch { }

            result.Machines = machines;

            ViewBag.ActionMenuUrl = "/Finance/FinancialParameter/Index";
            ViewBag.ActionMenuOperation = "Index";
            ViewBag.Action = "Index";
            return View("Index", result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(FinancialParameterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/FinancialParameter/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (ModelState.IsValid)
                {
                    bool IsNew = false;

                    List<MachineVM> Machines = vm.Machines;

                    FinancialParameter FinancialParameter = _FinancialParameterRepository.GetSingle(a=>a.Cat_CompanyId_FK==vm.Cat_CompanyId_FK);
                    IsNew = FinancialParameter == null;
                    if (IsNew)
                        FinancialParameter = new FinancialParameter();

                    FinancialParameter.SetData(vm,CurrentUserId,CurrentCompanyId,IsNew);

                    if (IsNew)
                    {
                        _FinancialParameterRepository.Add(FinancialParameter);
                    } else
                    {
                        _FinancialParameterRepository.Edit(FinancialParameter);
                    }

                    if (Machines!=null)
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
            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }

            ViewBag.ActionMenuUrl = "/Finance/FinancialParameter/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Index";

            return View("Index", vm);
        }

        #endregion

    }
}