using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Credit.apis.STP;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Credit.ViewModels.STP;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ConciliacionSTPController : BaseController
    {
        #region
        private readonly IEntityBaseRepository<Cre_STPConciliacion> _CreSTPConciliacionRepository;

        #endregion
        public ConciliacionSTPController(
              IEntityBaseRepository<Cre_STPConciliacion> CreSTPConciliacionRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreSTPConciliacionRepository = CreSTPConciliacionRepository;
        }
        // GET: Credit/ConciliacionSTP
        public ActionResult Index()
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

            var STPConciliacion = _CreSTPConciliacionRepository.All
                .AsNoTracking()
                .Where(x => DbFunctions.TruncateTime(x.FechaOperacion) == DateStart.Date)
                .ToList()
                .Select(x => new CreSTPConciliacionVM(x));

            ViewBag.DateStart = DateStart;
            return View(STPConciliacion);
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd)
        {
            var STPConciliacion = _CreSTPConciliacionRepository.All
                .AsNoTracking()
                .Where(x => DbFunctions.TruncateTime(x.FechaOperacion) >= DateStart.Date && 
                DbFunctions.TruncateTime(x.FechaOperacion)<=DateEnd)
                .OrderBy(x=>x.FechaOperacion)
                .ToList()
                .Select(x => new CreSTPConciliacionVM(x));
            ViewBag.DateStart = DateStart;
            return View(STPConciliacion);
        }
    }
}