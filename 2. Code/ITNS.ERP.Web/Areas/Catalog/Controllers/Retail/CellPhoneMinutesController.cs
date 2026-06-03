using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class CellPhoneMinutesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.CellPhoneMinutes> _CellPhoneMinutesRepository;
        #endregion

        public CellPhoneMinutesController(
            IEntityBaseRepository<Model.CellPhoneMinutes> CellPhoneMinutesRepository,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CellPhoneMinutesRepository = CellPhoneMinutesRepository;
        }

        // GET: Catalog/CellPhoneMinutes
        public ActionResult Index()
        {
            List<CellPhoneMinutesVM> lstItems = new List<CellPhoneMinutesVM>();
            _CellPhoneMinutesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                       .ToList()
                                       .ForEach(item => lstItems.Add(new CellPhoneMinutesVM(item)));
            
            return View(lstItems);
        }
    }
}