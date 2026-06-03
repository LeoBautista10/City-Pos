using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Web.ViewModels.Credit.ConektaEfectivo;
using ITNS.ERP.Web.ViewModels.Credit.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ConektaController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoOrdenDePago> _CreConektaEfectivoOrdenDePagoRepository;
        private readonly IEntityBaseRepository<Cre_ConektaTarjetaOrdenDePago> _CreConektaTarjetaOrdenDePagoRepository;

        #endregion

        #region Constructor
        public ConektaController(
              IEntityBaseRepository<Cre_ConektaEfectivoOrdenDePago> CreConektaEfectivoOrdenDePagoRepository
            , IEntityBaseRepository<Cre_ConektaTarjetaOrdenDePago> CreConektaTarjetaOrdenDePagoRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreConektaEfectivoOrdenDePagoRepository = CreConektaEfectivoOrdenDePagoRepository;
            _CreConektaTarjetaOrdenDePagoRepository = CreConektaTarjetaOrdenDePagoRepository;
        }
        #endregion

        #region Actions 

        #region CashPayments
        // GET: Credit/Conekta
        public ActionResult CashPayments()
        {
            
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.ActionMenuUrl = "/Credit/Conekta/CashPayments";
            ViewBag.ActionMenuOperation = "Detail";

            return View( new List<CKEfec_PaymentsReceivedVM>());
        }

        [HttpPost]
        public ActionResult CashPayments(DateTime DateStart, DateTime DateEnd)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            var CKEfectivo = _CreConektaEfectivoOrdenDePagoRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date)
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CKEfec_PaymentsReceivedVM(x));

            ViewBag.ActionMenuUrl = "/Credit/Conekta/CashPayments";
            ViewBag.ActionMenuOperation = "Detail";

            return View(CKEfectivo);
        }
        #endregion

        #region CardPayments
        // GET: Credit/Conekta
        public ActionResult CardPayments()
        {

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.ActionMenuUrl = "/Credit/Conekta/CardPayments";
            ViewBag.ActionMenuOperation = "Detail";

            return View(new List<CKCard_PaymentsReceivedVM>());
        }

        [HttpPost]
        public ActionResult CardPayments(DateTime DateStart, DateTime DateEnd)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            var CKEfectivo = _CreConektaTarjetaOrdenDePagoRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date)
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CKCard_PaymentsReceivedVM(x));

            ViewBag.ActionMenuUrl = "/Credit/Conekta/CardPayments";
            ViewBag.ActionMenuOperation = "Detail";

            return View(CKEfectivo);
        }
        #endregion

        #endregion
    }
}