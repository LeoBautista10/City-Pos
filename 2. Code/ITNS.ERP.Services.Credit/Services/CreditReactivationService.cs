using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.Helpers.CreditReactivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ICreditReactivationService
    {
        ResponseServiceSuccessVM CreditReactivation(int creditId);
    }
    public class CreditReactivationService : ICreditReactivationService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CreBuroInternoCelular> _CreBuroInternoCelularRepository;
        private readonly IEntityBaseRepository<CreBuroInternoPersona> _CreBuroInternoPersonaRepository;
        private readonly IEntityBaseRepository<CreReactivacionCreditoLog> _CreReactivacionCreditoLog;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor
        public CreditReactivationService(IEntityBaseRepository<CreCredito> CreCreditoRepository
                                       , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
                                       , IEntityBaseRepository<CreBuroInternoCelular> CreBuroInternoCelulaRepository
                                       , IEntityBaseRepository<CreBuroInternoPersona> CreBuroInternoPersonaRepository
                                       , IEntityBaseRepository<CreReactivacionCreditoLog> CreReactivacionCreditoLog
                                       , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CreBuroInternoCelularRepository = CreBuroInternoCelulaRepository;
            _CreBuroInternoPersonaRepository = CreBuroInternoPersonaRepository;
            _CreReactivacionCreditoLog = CreReactivacionCreditoLog;
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region Actions
        public ResponseServiceSuccessVM CreditReactivation(int creditId)
        {
            ResponseServiceSuccessVM responseServiceSuccessVM = new ResponseServiceSuccessVM() { Success = false };
            CreReactivacionCreditoLog reactivacionCreditoLog = new CreReactivacionCreditoLog();
            DateTime? fechaUltimoPago = null;
            DateTime fechaSiguente = DateTime.Now;
            decimal totalPagado = 0;

            try
            {
                CreCredito creCredit = _CreCreditoRepository.GetSingle(x => x.Estatus == EstatusCredito.TerminadoFraude && x.Id == creditId);

                if (creCredit == null)
                {
                    responseServiceSuccessVM.Message = string.Format("{0} {1}", Resource.CreditNumber, Resource.NotFound);
                    return responseServiceSuccessVM;
                }

                fechaUltimoPago = creCredit.Amortizaciones.Max(x => x.FechaPago);
                fechaSiguente = creCredit.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.Idx).FirstOrDefault().FechaVencim;
                totalPagado = creCredit.CapitalPagado + creCredit.InteresPagado;

                creCredit.Estatus = EstatusCredito.ActivoRetraso;
                creCredit.Activo = true;

                RecalculateAmortizationDates(creCredit.Id);

                PersonBureauRelease(creCredit.ClienteId_FK, creCredit.Id);
                CellphoneBureauRelease(creCredit.ClienteId_FK, creCredit.Id);

                reactivacionCreditoLog.AddreReactivacionCreditoLog(creCredit.TotalCapital, creCredit.TotalIntereses, totalPagado, fechaUltimoPago, fechaSiguente, creCredit.Id, 1);
                _CreReactivacionCreditoLog.Add(reactivacionCreditoLog);

                _unitOfWork.Commit();

                responseServiceSuccessVM.Success = true;
                responseServiceSuccessVM.Message = string.Format("{0} {1}", Resource.Operation, Resource.SuccessfullyProcessed);

                return responseServiceSuccessVM;
            }
            catch (Exception e)
            {
                Utilities.LogError($"Reactivacion credito: {e.StackTrace}", 1, 1);
                return responseServiceSuccessVM;
            }
        }
        #endregion

        #region privates

        private void PersonBureauRelease(int clientId, int creditId)
        {
            CreBuroInternoPersona creBureauPerson = _CreBuroInternoPersonaRepository.GetSingle(s => s.ClienteId_FK == clientId && s.EstatusBuro == TipoEstatusBuroPersona.EnBuro);
            if (creBureauPerson != null)
            {
                creBureauPerson.UserLiberacion = 1;
                creBureauPerson.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                creBureauPerson.ComentarioLiberacion = string.Format("Reactivacion credito: Credito {0} Activo en Retraso", creditId.ToString("D8"));
                creBureauPerson.Liberacion = DateTime.Now;
            }
        }

        private void CellphoneBureauRelease(int clientId, int creditId)
        {
            CreBuroInternoCelular creBureauCellphone = _CreBuroInternoCelularRepository.GetSingle(s => s.ClienteId_FK == clientId && s.EstatusBuro == TipoEstatusBuroCelular.EnBuro);
            if (creBureauCellphone != null)
            {
                creBureauCellphone.UserLiberacion = 1;
                creBureauCellphone.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                creBureauCellphone.ComentarioLiberacion = string.Format("Reactivacion credito: Credito {0} Activo en Retraso", creditId.ToString("D8"));
                creBureauCellphone.Liberacion = DateTime.Now;
            }
        }

        private void RecalculateAmortizationDates(int creditId)
        {
            var creAmortizations = _CreAmortizacionRepository.FindBy(x => x.CreditoId_FK == creditId && x.Activo).OrderBy(x => x.Idx);
            CreAmortizacion amortizationPiv = creAmortizations.Where(x => x.Activo).FirstOrDefault();

            if (amortizationPiv != null)
            {
                DateTime amortizationDatePiv = DateTime.Now.AddDays(-7);
                amortizationPiv.FechaVencim = amortizationDatePiv;

                int idx = 0;
                foreach (var amortization in creAmortizations.Where(x => x.Id != amortizationPiv.Id))
                {
                    idx++;
                    DateTime dueDate = amortizationDatePiv.AddDays(7 * idx);
                    amortization.FechaVencim = dueDate;
                }
            }
        }

        #endregion

    }
}
