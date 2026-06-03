using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Services.Credit.Helpers.WorkFlow;
using ITNS.ERP.Services.Credit.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.ViewModels.WorkFlow.WorkFlowEventMeasurementVM;
using static ITNS.ERP.Services.Credit.ViewModels.WorkFlow.WorkFlowMeasurementVM;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IWorkFlowService
    {
        ResponseServiceSuccessVM<WorkFlowMeasurementStartVM> WorkFlowMeasurementStart(int WorkFlowTypeId, int UserId);
        ResponseServiceSuccessVM<WorkFlowEventMeasurementVMStartVM> WorkFlowEventMeasurementStart(int WorkFlowMeasurementId, int WorkFlowTypeEventId, int UserId);
        ResponseServiceSuccessObjectVM WorkFlowMeasurementFinish(int WorkFlowMeasurementId, int UserId);
        ResponseServiceSuccessObjectVM WorkFlowEventMeasurementFinish(int WorkFlowEventMeasurementId, int UserId);
    }
    public class WorkFlowService : IWorkFlowService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_WorkFlow_TypeEvent> _CreWorkFlowTypeEventRepository; 
        private readonly IEntityBaseRepository<Cre_WorkFlow_Type> _CreWorkFlowTypeRepository;
        private readonly IEntityBaseRepository<Cre_WorkFlow_Measurement> _CreWorkFlowMeasurementRepository;
        private readonly IEntityBaseRepository<Cre_WorkFlow_Event_Measurement> _CreWorkFlowEventMeasurementRepository;

        protected readonly IUnitOfWork _UnitOfWork;

        #endregion

        #region Constructor
        public WorkFlowService(
              IEntityBaseRepository<Cre_WorkFlow_TypeEvent> CreWorkFlowTypeEventRepository
            , IEntityBaseRepository<Cre_WorkFlow_Type> CreWorkFlowTypeRepository
            , IEntityBaseRepository<Cre_WorkFlow_Measurement> CreWorkFlowMeasurementRepository
            , IEntityBaseRepository<Cre_WorkFlow_Event_Measurement> CreWorkFlowEventMeasurementRepository
            , IUnitOfWork UnitOfWork)
        {
            _CreWorkFlowTypeEventRepository = CreWorkFlowTypeEventRepository;
            _CreWorkFlowTypeRepository = CreWorkFlowTypeRepository;
            _CreWorkFlowMeasurementRepository = CreWorkFlowMeasurementRepository;
            _CreWorkFlowEventMeasurementRepository = CreWorkFlowEventMeasurementRepository;

            _UnitOfWork = UnitOfWork;
        }
        #endregion

        #region Actions

        #region Get
        #endregion

        #region Add
        public ResponseServiceSuccessVM<WorkFlowMeasurementStartVM> WorkFlowMeasurementStart(int WorkFlowTypeId, int UserId)
        {
            ResponseServiceSuccessVM<WorkFlowMeasurementStartVM> response = new ResponseServiceSuccessVM<WorkFlowMeasurementStartVM>();

            try
            {
                var ValidateWorkFlowType = ExistWorkFlowType(WorkFlowTypeId);
                if (!ValidateWorkFlowType.Success)
                {
                    response.Message = ValidateWorkFlowType.Message;
                    return response;
                }

                Cre_WorkFlow_Measurement CreWorkFlowMeasurement = new Cre_WorkFlow_Measurement();
                CreWorkFlowMeasurement.AddWorkFlowMeasurement(WorkFlowTypeId, UserId);

                _CreWorkFlowMeasurementRepository.Add(CreWorkFlowMeasurement);
                _UnitOfWork.Commit();

                response.Success = true;
                response.Value = new WorkFlowMeasurementStartVM { WorkFlowMeasurementId = CreWorkFlowMeasurement.Id, FechaInicio = CreWorkFlowMeasurement.FechaInicio};

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
                response.Value = null;
                return response;
            }
            return response;
        }

        public ResponseServiceSuccessVM<WorkFlowEventMeasurementVMStartVM> WorkFlowEventMeasurementStart(int WorkFlowMeasurementId, int WorkFlowTypeEventId, int UserId)
        {
            ResponseServiceSuccessVM<WorkFlowEventMeasurementVMStartVM> response = new ResponseServiceSuccessVM<WorkFlowEventMeasurementVMStartVM>();

            try
            {
                var ValidateWorkFlowTypeEvent = ExistWorkFlowTypeEvent(WorkFlowTypeEventId);
                if (!ValidateWorkFlowTypeEvent.Success)
                {
                    response.Message = ValidateWorkFlowTypeEvent.Message;
                    return response;
                }

                var ValidateWorkFlowMeasurement = ExistWorkFlowMeasurement(WorkFlowMeasurementId);
                if (!ValidateWorkFlowMeasurement.Success)
                {
                    response.Message = ValidateWorkFlowMeasurement.Message;
                    return response;
                }

                Cre_WorkFlow_Event_Measurement CreWorkFlowEventMeasurement = new Cre_WorkFlow_Event_Measurement();
                CreWorkFlowEventMeasurement.AddWorkFlowEventMeasurement(WorkFlowTypeEventId, WorkFlowMeasurementId, UserId);

                _CreWorkFlowEventMeasurementRepository.Add(CreWorkFlowEventMeasurement);
                _UnitOfWork.Commit();

                response.Success = true;
                response.Value = new WorkFlowEventMeasurementVMStartVM { WorkFlowEventMeasurementId = CreWorkFlowEventMeasurement.Id, WorkFlowMeasurementId = WorkFlowMeasurementId, WorkFlowTypeEventId= WorkFlowTypeEventId, FechaInicio = CreWorkFlowEventMeasurement.FechaInicio };

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
                response.Value = null;
                return response;
            }
            return response;
        }

        #endregion

        #region Update
        public ResponseServiceSuccessObjectVM WorkFlowMeasurementFinish(int WorkFlowMeasurementId, int UserId)
        {
            ResponseServiceSuccessObjectVM response = new ResponseServiceSuccessObjectVM();

            try
            {
                var ValidateWorkFlowMeasurement = ExistWorkFlowMeasurement(WorkFlowMeasurementId);
                if (!ValidateWorkFlowMeasurement.Success)
                {
                    response.Message = ValidateWorkFlowMeasurement.Message;
                    return response;
                }
                var WorkFlowMeasurement = _CreWorkFlowMeasurementRepository.GetSingle(x => x.Id == WorkFlowMeasurementId);
                WorkFlowMeasurement.FechaFin = DateTime.Now;
                WorkFlowMeasurement.Modified_Date = DateTime.Now;
                WorkFlowMeasurement.Modified_User = UserId;

                _CreWorkFlowMeasurementRepository.Edit(WorkFlowMeasurement);
                _UnitOfWork.Commit();

                response.Success = true;
                response.Value = new { WorkFlowMeasurementId = WorkFlowMeasurement.Id, FechaInicio = WorkFlowMeasurement.FechaFin };

                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
                response.Value = null;
                return response;
            }

        }
        public ResponseServiceSuccessObjectVM WorkFlowEventMeasurementFinish(int WorkFlowEventMeasurementId, int UserId)
        {
            ResponseServiceSuccessObjectVM response = new ResponseServiceSuccessObjectVM();

            try
            {
                var ValidateWorkFlowEventMeasurement = ExistWorkFlowEventMeasurement(WorkFlowEventMeasurementId);
                if (!ValidateWorkFlowEventMeasurement.Success)
                {
                    response.Message = ValidateWorkFlowEventMeasurement.Message;
                    return response;
                }
                var WorkFlowEventMeasurement = _CreWorkFlowEventMeasurementRepository.GetSingle(x => x.Id == WorkFlowEventMeasurementId);
                WorkFlowEventMeasurement.FechaFin = DateTime.Now;
                WorkFlowEventMeasurement.Modified_Date = DateTime.Now;
                WorkFlowEventMeasurement.Modified_User = UserId;

                _CreWorkFlowEventMeasurementRepository.Edit(WorkFlowEventMeasurement);
                _UnitOfWork.Commit();

                response.Success = true;
                response.Value = new { WorkFlowEventMeasurementId = WorkFlowEventMeasurementId, FechaInicio = WorkFlowEventMeasurement.FechaFin };

                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
                response.Value = null;
                return response;
            }

        }

        #endregion

        #region Privates
        public ResponseServiceSuccessVM ExistWorkFlowType(int WorkFlowTypeId)
        {
            ResponseServiceSuccessVM response = new ResponseServiceSuccessVM();
            try
            {
                var WorkFlowType = _CreWorkFlowTypeRepository.GetSingle(x => x.Id == WorkFlowTypeId);
                if (WorkFlowType == null)
                {
                    response.Message = Resource.NoActiveWorkflowTypeFound;
                    return response;
                }
                response.Message = null;
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
            }

            return response;

        }

        public ResponseServiceSuccessVM ExistWorkFlowMeasurement(int WorkFlowMeasurementId)
        {
            ResponseServiceSuccessVM response = new ResponseServiceSuccessVM();
            try
            {
                var WorkFlowMeasurement = _CreWorkFlowMeasurementRepository.GetSingle(x => x.Id == WorkFlowMeasurementId);
                if (WorkFlowMeasurement == null)
                {
                    response.Message = Resource.WorkflowMeasurementIdNotFound;
                    return response;
                }
                response.Message = null;
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
            }

            return response;

        }

        public ResponseServiceSuccessVM ExistWorkFlowTypeEvent(int WorkFlowTypeEventId)
        {
            ResponseServiceSuccessVM response = new ResponseServiceSuccessVM();
            try
            {
                var WorkFlowTypeEvent = _CreWorkFlowTypeEventRepository.GetSingle(x => x.Id == WorkFlowTypeEventId);
                if (WorkFlowTypeEvent == null)
                {
                    response.Message = Resource.NoActiveWorkflowTypeEventFound;
                    return response;
                }
                response.Message = null;
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
            }

            return response;

        }

        public ResponseServiceSuccessVM ExistWorkFlowEventMeasurement(int WorkFlowEventMeasurementId)
        {
            ResponseServiceSuccessVM response = new ResponseServiceSuccessVM();
            try
            {
                var WorkFlowEventMeasurement = _CreWorkFlowEventMeasurementRepository.GetSingle(x => x.Id == WorkFlowEventMeasurementId);
                if (WorkFlowEventMeasurement == null)
                {
                    response.Message = Resource.WorkflowEventMeasurementIdNotFound;
                    return response;
                }
                response.Message = null;
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = Resource.AnUnexpectedError;
            }

            return response;

        }


        #endregion

        #endregion


    }
}
