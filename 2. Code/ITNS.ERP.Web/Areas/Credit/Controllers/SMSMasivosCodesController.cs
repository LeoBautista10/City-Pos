using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class SMSMasivosCodesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        #endregion

        #region Constructor
        public SMSMasivosCodesController(
            IEntityBaseRepository<CreCredito> CreCreditoRepository,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
        }
        #endregion

        #region Actions
        // GET: Credit/SMSMasivosCodes
        public ActionResult Index()
        {
            var First50Codes = _CreCreditoRepository
                .FindBy(x => !string.IsNullOrEmpty(x.SMSCode))
                .AsNoTracking()
                .OrderByDescending(x => x.VigenciaCodigoSMS)
                .Take(50)
                .ToList()
                .Select(x => new CreSMSMasivosCodesVM(x));

            return View(First50Codes);
        }
        #endregion
    }
}