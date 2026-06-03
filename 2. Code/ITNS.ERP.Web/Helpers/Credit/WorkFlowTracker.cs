using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Services.Credit.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{

    public interface IWorkFlowTracker
    {
        int? WorkFlowId { get; }
        int? EventId { get; }
        int? EventType { get; }
        string WorkFlowCode { set; }
        string EventCode { set; }
        void RegistrarProceso(int CurrentUserId,
                                     int? WorkFlowTypeId,
                                     int? WorkFlowMeasurementId,
                                     int? WorkFlowTypeEventId,
                                     int? WorkFlowEventMeasurementId);
        void RegistrarProceso(int CurrentUserId);

        void RegistrarProceso(int CurrentUserId, string WorkFlowCode, string EventCode);

        void TerminarProceso(int CurrentUserId, int WorkFlowMeasurementId);

        void TerminarProceso(int CurrentUserId, int? WorkFlowEventMeasurementId, int? WorkFlowMeasurementId);

        void RegistrarEvento(int CurrentUserId, int WorkFlowTypeEventId, int WorkFlowEventMeasurementId);

        void TerminarEvento(int CurrentUserId, int WorkFlowEventMeasurementId);

        int? GetWorkFlowIdByCode(string Code);

        int? GetEventIdByCode(string Code);
    }


    public class WorkFlowTracker : IWorkFlowTracker
    {
        private readonly IWorkFlowService _WorkFlowService;
        private readonly IEntityBaseRepository<Cre_WorkFlow_Type> _CreWorkFlowTypeRepository;
        private readonly IEntityBaseRepository<Cre_WorkFlow_TypeEvent> _CreWorkFlowTypeEventRepository;

        public int? WorkFlowId { get; private set; } = 0;
        public int? EventId { get; private set; } = 0;
        public int? EventType { get; private set; } = 0;

        public string WorkFlowCode { private get; set; } = string.Empty;
        public string EventCode { private get; set; } = string.Empty;

        public WorkFlowTracker(IWorkFlowService WorkFlowService,
                               IEntityBaseRepository<Cre_WorkFlow_Type> CreWorkFlowTypeRepository,
                               IEntityBaseRepository<Cre_WorkFlow_TypeEvent> CreWorkFlowTypeEventRepository) {
            _WorkFlowService = WorkFlowService;
            _CreWorkFlowTypeRepository = CreWorkFlowTypeRepository;
            _CreWorkFlowTypeEventRepository = CreWorkFlowTypeEventRepository;
        }


        public void RegistrarProceso(int CurrentUserId,
                                     int? WorkFlowTypeId,
                                     int? WorkFlowMeasurementId,
                                     int? WorkFlowTypeEventId,
                                     int? WorkFlowEventMeasurementId)
        {

            if (WorkFlowTypeId != null)
            {
                var WorkflowResponse = _WorkFlowService.WorkFlowMeasurementStart(WorkFlowTypeId.Value, CurrentUserId);
                if (WorkflowResponse.Success)
                {
                    WorkFlowMeasurementId = WorkflowResponse.Value.WorkFlowMeasurementId;
                    WorkFlowId = WorkFlowMeasurementId.Value;

                    if (WorkFlowTypeEventId != null)
                    {
                        var EventResponse = _WorkFlowService.WorkFlowEventMeasurementStart(WorkFlowMeasurementId.Value, WorkFlowTypeEventId.Value, CurrentUserId);
                        if (EventResponse.Success)
                        {
                            WorkFlowEventMeasurementId = EventResponse.Value.WorkFlowEventMeasurementId;
                            EventId = WorkFlowEventMeasurementId.Value;
                        }
                    }
                }
            }
        }

        public void RegistrarEvento(int CurrentUserId,
                                     int WorkFlowTypeEventId,
                                     int WorkFlowEventMeasurementId)
        {

            var EventResponse = _WorkFlowService.WorkFlowEventMeasurementStart(WorkFlowEventMeasurementId, WorkFlowTypeEventId, CurrentUserId);
            if (EventResponse.Success)
            {
                WorkFlowEventMeasurementId = EventResponse.Value.WorkFlowEventMeasurementId;
                EventId = WorkFlowEventMeasurementId;
                WorkFlowId = WorkFlowEventMeasurementId;
                EventType = WorkFlowTypeEventId;
            }

        }

        public void RegistrarProceso(int CurrentUserId)
        {

            int? WorkFlowTypeId = GetWorkFlowIdByCode(WorkFlowCode);
            if (WorkFlowTypeId != null)
            {
                var WorkflowResponse = _WorkFlowService.WorkFlowMeasurementStart(WorkFlowTypeId.Value, CurrentUserId);
                if (WorkflowResponse.Success)
                {
                    int? WorkFlowMeasurementId = WorkflowResponse.Value.WorkFlowMeasurementId;
                    WorkFlowId = WorkFlowMeasurementId.Value;

                    int? WorkFlowTypeEventId = GetEventIdByCode(EventCode);
                    if (WorkFlowTypeEventId != null)
                    {
                        var EventResponse = _WorkFlowService.WorkFlowEventMeasurementStart(WorkFlowMeasurementId.Value, WorkFlowTypeEventId.Value, CurrentUserId);
                        if (EventResponse.Success)
                        {
                            int? WorkFlowEventMeasurementId = EventResponse.Value.WorkFlowEventMeasurementId;
                            EventId = WorkFlowEventMeasurementId.Value;
                        }
                    }
                }
            }
        }

        public void RegistrarProceso(int CurrentUserId, string WorkFlowCode, string EventCode)
        {

            if (string.IsNullOrEmpty(WorkFlowCode) || string.IsNullOrEmpty(EventCode))
                return;

            int? WorkFlowTypeId = GetWorkFlowIdByCode(WorkFlowCode);
            if (WorkFlowTypeId != null)
            {
                var WorkflowResponse = _WorkFlowService.WorkFlowMeasurementStart(WorkFlowTypeId.Value, CurrentUserId);
                if (WorkflowResponse.Success)
                {
                    int? WorkFlowMeasurementId = WorkflowResponse.Value.WorkFlowMeasurementId;
                    WorkFlowId = WorkFlowMeasurementId.Value;

                    int? WorkFlowTypeEventId = GetEventIdByCode(EventCode);
                    if (WorkFlowTypeEventId != null)
                    {
                        EventType = WorkFlowTypeEventId.Value;
                        var EventResponse = _WorkFlowService.WorkFlowEventMeasurementStart(WorkFlowMeasurementId.Value, WorkFlowTypeEventId.Value, CurrentUserId);
                        if (EventResponse.Success)
                        {
                            int? WorkFlowEventMeasurementId = EventResponse.Value.WorkFlowEventMeasurementId;
                            EventId = WorkFlowEventMeasurementId.Value;
                        }
                    }
                }
            }
        }

        public void TerminarProceso(int CurrentUserId, int? WorkFlowEventMeasurementId, int? WorkFlowMeasurementId)
        {

            if (WorkFlowEventMeasurementId != null)
                _WorkFlowService.WorkFlowEventMeasurementFinish(WorkFlowEventMeasurementId.Value, CurrentUserId);

            if (WorkFlowMeasurementId != null)
                _WorkFlowService.WorkFlowMeasurementFinish(WorkFlowMeasurementId.Value, CurrentUserId);
        }

        public void TerminarProceso(int CurrentUserId, int WorkFlowMeasurementId)
        {
            _WorkFlowService.WorkFlowMeasurementFinish(WorkFlowMeasurementId, CurrentUserId);
        }

        public void TerminarEvento(int CurrentUserId, int WorkFlowEventMeasurementId)
        {
            _WorkFlowService.WorkFlowEventMeasurementFinish(WorkFlowEventMeasurementId, CurrentUserId);
        }

        public int? GetWorkFlowIdByCode(string Code)
        {
            var data = _CreWorkFlowTypeRepository.All.AsNoTracking().Where(a => a.Code == Code).FirstOrDefault();
            if (data == null)
                return null;

            return data.Id;
        }

        public int? GetEventIdByCode(string Code)
        {
            var data = _CreWorkFlowTypeEventRepository.All.AsNoTracking().Where(a => a.Code == Code).FirstOrDefault();
            if (data == null)
                return null;

            return data.Id;
        }

    }
}