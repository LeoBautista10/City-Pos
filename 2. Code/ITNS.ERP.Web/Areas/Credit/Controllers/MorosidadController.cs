using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.ReportsCredits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static ITNS.ERP.Services.Credit.Services.ReportsCreditsService;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class MorosidadController : BaseController
    {
        #region Properties
        private readonly IReportsCreditsService _ReportsCreditsService;
        #endregion

        #region Constructor
        public MorosidadController(
              IReportsCreditsService ReportsCreditsService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ReportsCreditsService = ReportsCreditsService;
        }
        #endregion

        #region Actions
        // GET: Credit/Morosidad
        public ActionResult Index()
        {
            ViewBag.TypeMorosidad = CbmStatusCredito;

            var RMorosidad = _ReportsCreditsService.ReportMorosidad(null);

            ViewBag.TotalCreditos = RMorosidad.CantidadTotalCreditos;
            ViewBag.TotalTipo = RMorosidad.CantidadTotalTipo;
            ViewBag.NombreTipo = RMorosidad.NombreTipo;
            return View(RMorosidad.Morosidad);
        }

        [HttpPost]
        public ActionResult Index(int? TypeMorosidadId)
        {
            ViewBag.TypeMorosidad = CbmStatusCredito;

            if (TypeMorosidadId == null)
                return View(new List<RMorosidadByTypeVM>());


            var TipoMorosidadEnum = (ReportsCreditsService.TipoMorosidad)TypeMorosidadId;
            var RMorosidad = _ReportsCreditsService.ReportMorosidad(TipoMorosidadEnum);

            ViewBag.TotalCreditos = RMorosidad.CantidadTotalCreditos;
            ViewBag.TotalTipo = RMorosidad.CantidadTotalTipo;
            ViewBag.NombreTipo = System.Text.RegularExpressions.Regex.Replace(RMorosidad.NombreTipo.ToString(), "(?<!^)([A-Z])", " $1");

            return View(RMorosidad.Morosidad);
        }

        #endregion

        #region PrivateEnums
        private IEnumerable<SelectListItem> CbmStatusCredito =>
        Enum.GetValues(typeof(TipoMorosidad))
        .Cast<TipoMorosidad>()
        .Select(t => new SelectListItem
        {
            Text = System.Text.RegularExpressions.Regex.Replace(t.ToString(), "(?<!^)([A-Z])", " $1"),
            Value = ((int)t).ToString()
        });
        #endregion
    }
}