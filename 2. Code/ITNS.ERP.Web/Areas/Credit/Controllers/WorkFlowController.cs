using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.ViewModels.Credit.WorkFlow;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class WorkFlowController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_WorkFlow_Event_Measurement> _CreWorkFlowEventMeasurementRepository;
        private readonly IEntityBaseRepository<Cre_WorkFlow_Measurement> _CreWorkFlowMeasurementRepository;

        private readonly IComboBox _ComboBoxExtensions;
        private readonly IWorkFlowService _WorkFlowService;
        #endregion

        #region Constructor
        public WorkFlowController(
              IEntityBaseRepository<Cre_WorkFlow_Event_Measurement> CreWorkFlowEventMeasurementRepository
            , IEntityBaseRepository<Cre_WorkFlow_Measurement> CreWorkFlowMeasurementRepository
            , IComboBox ComboBoxExtensions
            , IWorkFlowService WorkFlowService

            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _CreWorkFlowEventMeasurementRepository = CreWorkFlowEventMeasurementRepository;
            _CreWorkFlowMeasurementRepository = CreWorkFlowMeasurementRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _WorkFlowService = WorkFlowService;

        }
        #endregion

        #region Actions
        // GET: Credit/WorkFlow

        #region WorkFlow
        public ActionResult Index()
        {
            ViewBag.DateStart = DateTime.Now;
            ViewBag.DateEnd = DateTime.Now;

            ViewBag.WFType = _ComboBoxExtensions.GetWorkFlowType(CurrentCompanyId, true);
            ViewBag.WFTypeEvent = _ComboBoxExtensions.GetWorkFlowTypeEvent(CurrentCompanyId, true);

            return View(new List<CreWorkFlowVM>());
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart,DateTime DateEnd,int? TypeId,int? TypeEventId)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            //var xd2 = _CreWorkFlowMeasurementRepository
            //    .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
            //                 && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
            //                 && (!TypeId.HasValue || x.Cre_CreWorkFlowTypeId_FK == TypeId)
            //                 && (!TypeEventId.HasValue ||
            //                     x.Cre_WorkFlowEventMeasurement
            //                         .Any(y => y.Cre_CreWorkFlowTypeEventId_FK == TypeEventId) // Filtra si hay algún evento con ese ID
            //                 ))
            //    .Where(x => x.Cre_WorkFlowEventMeasurement
            //                .Any(y => y.Cre_CreWorkFlowTypeEventId_FK == TypeEventId)) // Asegura que el evento de esa medición tenga el id que buscas
            //    .OrderByDescending(x => x.FechaInicio)
            //    .ToList()
            //    .Select(x => new CreWorkFlowVM(x));



            var WorkFlowEventMeasurement = _CreWorkFlowEventMeasurementRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                 && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                 && (!TypeId.HasValue || x.Cre_WorkFlow_Measurement.Cre_CreWorkFlowTypeId_FK == TypeId)
                 && (!TypeEventId.HasValue || x.Cre_CreWorkFlowTypeEventId_FK == TypeEventId))
                .AsNoTracking()
                .OrderByDescending(x => x.FechaInicio)
                .ToList()
                .Select(x => new CreWorkFlowVM(x));



            ViewBag.WFType = _ComboBoxExtensions.GetWorkFlowType(CurrentCompanyId, true);
            ViewBag.WFTypeEvent = _ComboBoxExtensions.GetWorkFlowTypeEvent(CurrentCompanyId, true);

            return View(WorkFlowEventMeasurement);
        }
        #endregion

        #region WorkFlowTestFunctions
        public ActionResult WorkFlowTestFunctions()
        {
            ViewBag.DateStart = DateTime.Now;
            ViewBag.DateEnd = DateTime.Now;

            ViewBag.WFType = _ComboBoxExtensions.GetWorkFlowType(CurrentCompanyId, true);
            ViewBag.WFTypeEvent = _ComboBoxExtensions.GetWorkFlowTypeEvent(CurrentCompanyId, true);

            return View(new List<CreWorkFlowVM>());
        }
        [HttpPost]
        public ActionResult WorkFlowTestFunctions(
            WorkFlowFunctionType functionType,
            int? WorkFlowTypeId,
            int? WorkFlowMeasurementId,
            int? WorkFlowTypeEventId,
            int? WorkFlowEventMeasurementId)
        {
            JsonResultVM result = new JsonResultVM();

            switch (functionType)
            {
                case WorkFlowFunctionType.WorkFlowMeasurementStart:
                    var WorkFlowMeasurementStart = _WorkFlowService.WorkFlowMeasurementStart(WorkFlowTypeId ?? 0, CurrentUserId);
                    if (!WorkFlowMeasurementStart.Success)
                    {
                        result.Estatus = false;
                        result.Error = WorkFlowMeasurementStart.Message;
                        break;

                    }
                    result.Data = WorkFlowMeasurementStart.Value;
                    result.Estatus = true;

                    break;

                case WorkFlowFunctionType.WorkFlowEventMeasurementStart:
                    var WorkFlowEventMeasurementStart  = _WorkFlowService.WorkFlowEventMeasurementStart(WorkFlowMeasurementId ?? 0, WorkFlowTypeEventId ?? 0, CurrentUserId);
                    if (!WorkFlowEventMeasurementStart.Success)
                    {
                        result.Estatus = false;
                        result.Error = WorkFlowEventMeasurementStart.Message;
                        break;
                    }
                    result.Data = WorkFlowEventMeasurementStart.Value;
                    result.Estatus = true;
                    break;

                case WorkFlowFunctionType.WorkFlowMeasurementFinish:
                    var WorkFlowMeasurementFinish = _WorkFlowService.WorkFlowMeasurementFinish(WorkFlowMeasurementId ?? 0, CurrentUserId);

                    if (!WorkFlowMeasurementFinish.Success)
                    {
                        result.Estatus = false;
                        result.Error = WorkFlowMeasurementFinish.Message;
                        break;
                    }
                    result.Data = WorkFlowMeasurementFinish.Value;
                    result.Estatus = true;
                    break;

                case WorkFlowFunctionType.WorkFlowEventMeasurementFinish:
                    var WorkFlowEventMeasurementFinish = _WorkFlowService.WorkFlowEventMeasurementFinish(WorkFlowEventMeasurementId ?? 0, CurrentUserId);


                    if (!WorkFlowEventMeasurementFinish.Success)
                    {
                        result.Estatus = false;
                        result.Error = WorkFlowEventMeasurementFinish.Message;
                        break;
                    }
                    result.Data = WorkFlowEventMeasurementFinish.Value;
                    result.Estatus = true;
                    break;
            }

            return Json(result);
        }

        public enum WorkFlowFunctionType
        {
            WorkFlowMeasurementStart = 1,
            WorkFlowEventMeasurementStart = 2,
            WorkFlowMeasurementFinish = 3,
            WorkFlowEventMeasurementFinish = 4
        }

        #endregion

        #endregion
    }
}