using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ConfigLedgerLMXController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.ConfigurationLedgerLMX> _ConfigurationLedgerLMXRepository;
    
        #endregion
        public ConfigLedgerLMXController(IUnitOfWork unitOfWork,
            IEntityBaseRepository<Model.ConfigurationLedgerLMX> ConfigurationLedgerLMXRepository
            ) : base(unitOfWork)
        {
            _ConfigurationLedgerLMXRepository = ConfigurationLedgerLMXRepository;
        }

        // GET: Catalog/ConfigLedgerLMX
        public ActionResult Index()
        {
        _init:
            bool added = false;
           var Data= _ConfigurationLedgerLMXRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                             .AsNoTracking()
                                             .ToList()
                                             .Select(a=>new ConfigurationLedgerLMXVM(a));

            if (Data.Count() == 0 && added == false)
            {
                ConfigurationLedgerLMX NewConfig = new ConfigurationLedgerLMX
                {
                    Cat_CompanyId_FK = CurrentCompanyId,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    EnableFinanceCost = false,
                    FinanceCostIn = 0,
                    FinanceCostOut = 0,
                    EnableDistributionCost = false,
                    DistributionCost = 0
                };
                _ConfigurationLedgerLMXRepository.Add(NewConfig);
                _unitOfWork.Commit();
                added = true;
                goto _init;
            }

            return View(Data);
        }

        public ActionResult Edit(int Id)
        {
            var Data = _ConfigurationLedgerLMXRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                                                        .AsNoTracking()
                                                        .FirstOrDefault();

            if (Data == null)
                return RedirectToAction("Index");

            var vm = new ConfigurationLedgerLMXVM(Data);
            ViewBag.Action = "Edit";
            return View("ConfigLedger",vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ConfigurationLedgerLMXVM vm)
        {



            try
            {

                var Data = _ConfigurationLedgerLMXRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            
                if (Data == null)
                    return RedirectToAction("Index");

                Data.EnableDistributionCost = vm.EnableDistributionCost;
                Data.DistributionCost = vm.DistributionCost;
                Data.EnableFinanceCost = vm.EnableFinanceCost;
                Data.FinanceCostIn = vm.FinanceCostIn;
                Data.FinanceCostOut = vm.FinanceCostOut;
                Data.Modified_Date = DateTime.Now;
                Data.Modified_User = CurrentUserId;
                _ConfigurationLedgerLMXRepository.Edit(Data);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            

            ViewBag.Action = "Edit";
            return View("ConfigLedger", vm);

        }
    }
}