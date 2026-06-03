using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;

namespace ITNS.ERP.Services.DataToSync
{

    #region Interfaces
    public interface IDataToSync
    {
        int NewDataToSync(Model.System.enums.ModelsToSync modelsToSync, int Id, int UserId, int COmpanyId);
    }
    #endregion

    #region Services
    public class DataToSyncService : IDataToSync
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Company> _CompanyRepositor;
        private readonly IEntityBaseRepository<Model.DataToSync> _DataToSyncRepository;
        protected readonly IUnitOfWork _unitOfWork;

        
        #endregion

        #region Constructor
        public DataToSyncService(
            IEntityBaseRepository<Model.Company> CompanyRepository
            , IEntityBaseRepository<Model.DataToSync> DataToSyncRepository
            , IUnitOfWork unitOfWork
            )
        {
            _CompanyRepositor = CompanyRepository;
            _unitOfWork = unitOfWork;
            _DataToSyncRepository = DataToSyncRepository;
        }
        #endregion
        public int NewDataToSync(Model.System.enums.ModelsToSync ModelToSync, int OperationId, int UserId, int CompanyId)
        {
            try
            {
                if (!_CompanyRepositor.GetSingle(a => a.Id == CompanyId).CompanySystemAlteration.ProductionConnectionWithSomeAPI)
                    return 0;


                Model.DataToSync NewData = new Model.DataToSync()
                {
                    Cat_CompanyId_FK = CompanyId,
                    ModelToSync = ModelToSync,
                    OperatioId = OperationId,
                    Syncronized = false,
                    Created_User = UserId,
                    Created_Date = System.DateTime.Now
                };

                _DataToSyncRepository.Add(NewData);
                _unitOfWork.Commit();

                return NewData.Id;
            }
            catch (System.Exception)
            {

                return -1;
            }

            
        }

    }
    #endregion



}
