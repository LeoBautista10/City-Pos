using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class CirculoCreditoController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCirculoCredito> _CreCirculoCreditoRepository;
        #endregion

        #region Constrictor
        public CirculoCreditoController(
              IEntityBaseRepository<CreCirculoCredito> CreCirculoCreditoRepository
            , IUnitOfWork unitOfWork 
            ) :base(unitOfWork)
        {
            _CreCirculoCreditoRepository = CreCirculoCreditoRepository;
        }
        #endregion
        // GET: Credit/CirculoCredito
        public ActionResult Index()
        {
            var CirculoCreditoData = _CreCirculoCreditoRepository.All
                .AsNoTracking()
                .Include(x=>x.CC_Persona)
                .ToList()
                .Select(x=> new CreCirculoCreditoIndexVM(x));


            return View(CirculoCreditoData);
        }

        public ActionResult Detail(int Id)
        {
            CreCirculoCreditoVM vm = new CreCirculoCreditoVM();
            var CirculoCreditoData = _CreCirculoCreditoRepository.FindBy(x=>x.Id == Id)
                .AsNoTracking()
                .Include(x=>x.CC_Score)
                .Include(x=>x.CC_Persona)
                .Include(x=>x.CC_Consultas)
                .FirstOrDefault();

            if (CirculoCreditoData == null)
            {
                return RedirectToAction("Index");
            }
            vm = new CreCirculoCreditoVM(CirculoCreditoData);

            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = "/Credit/CirculoCredito/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.CirculoCredito;
            return View("CirculoCredito", vm);
        }
    }
}