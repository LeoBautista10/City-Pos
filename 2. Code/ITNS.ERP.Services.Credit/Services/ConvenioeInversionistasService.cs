using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers.ConvenioeInversionistas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.Services.ConvenioeInversionistasService;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IConvenioeInversionistasService
    {
        //Calcula el porcentaje de participación de los inversionistas en un convenio especifico basado en el capital que cada uno ha invertido.
        void CalculateParticipation(int ConvenioId);

        //Verifica si un convenio tiene sificiente capital disponible para cubrir una cantidad especifica.
        ResultConvenioeInversionistasServiceVM CheckCapitalAvailabilityAgreement(int ConvenioId, decimal Capital);

        //Verifica si un convenio tiene sificiente capital total para cubrir una cantidad especifica.
        ResultConvenioeInversionistasServiceVM CheckCapitalTotalAgreement(int ConvenioId, decimal Capital);

        //Verifica si un convenio tiene sificiente capital en créditos para cubrir una cantidad especifica.
        ResultConvenioeInversionistasServiceVM CheckCapitalAgreementInCredits(int ConvenioId, decimal Capital);

        //Verifica si un convenio tiene sificiente capital disponible para fraudes para cubrir una cantidad especifica.
        ResultConvenioeInversionistasServiceVM CheckCapitalAgreementFraud(int ConvenioId, decimal Capital);

        //Verifica si un inversionista dentro de un convenio tiene suficiente capital para cubrir un monto específico.
        ResultConvenioeInversionistasServiceVM CheckCapitalInvestorAgreement(int InversionistaEnConvenioId, decimal Capital);


        //Otorga capital en creditos a un convenio por una cantidad específica.
        ResultConvenioeInversionistasServiceVM GrantCapitalInCredits(int ConvenioId, decimal Capital,int UserId);

        //Cancela capital en creditos en un convenio por una cantidad específica.
        ResultConvenioeInversionistasServiceVM CancellationCapitalInCredits(int ConvenioId, decimal Capital, int UserId);

        //Devuelve capital en creditos en un convenio por una cantidad especifica
        ResultConvenioeInversionistasServiceVM ReturnCapitalInCredits(int ConvenioId, decimal Capital, int UserId);

        //Transfiere un monto de capital desde los creditos hacia el capital de fraude de un convenio por una cantidad especifica.
        ResultConvenioeInversionistasServiceVM FraudInCredits(int ConvenioId, decimal Capital, int UserId);

        //Gestiona el proceso de pago de un capital para un convenio por una cantidad especifica.
        ResultConvenioeInversionistasServiceVM PaymentCapital(int ConvenioId, decimal Capital, int UserId);

        //Gestiona el pago de un capital relacionado con fraude, reduciendo el monto en la seccion de fraude por una catidad especifica;
        ResultConvenioeInversionistasServiceVM PaymentFraud(int ConvenioId, decimal Capital, int UserId);
    }
    public class ConvenioeInversionistasService : IConvenioeInversionistasService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreInversionistaEnConvenio> _CreInversionistaEnConvenioRepository;
        private readonly IEntityBaseRepository<Cre_Convenio> _CreConvenioRepository;
        private readonly IEntityBaseRepository<CreMovimientosCapitalConvenio> _CreMovimientosCapitalConvenioRepository;
        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public ConvenioeInversionistasService(
              IEntityBaseRepository<CreInversionistaEnConvenio> CreInversionistaEnConvenioRepository
            , IEntityBaseRepository<CreMovimientosCapitalConvenio> CreMovimientosCapitalConvenioRepository
            , IEntityBaseRepository<Cre_Convenio> CreConvenioRepository
            , IUnitOfWork unitOfWork)
        {
            _CreInversionistaEnConvenioRepository = CreInversionistaEnConvenioRepository;
            _CreMovimientosCapitalConvenioRepository = CreMovimientosCapitalConvenioRepository;
            _CreConvenioRepository = CreConvenioRepository;
            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions
        public void CalculateParticipation(int ConvenioId)
        {
           var InversionistaEnConvenio = _CreInversionistaEnConvenioRepository
                .GetAll()
                .Where(x=>x.Cre_ConvenioId_FK == ConvenioId)
                .ToList();
            if (InversionistaEnConvenio.Count() <= 0)
                return;

            decimal totalCapital = InversionistaEnConvenio.Sum(x => x.CapitalInversionista);

            if (totalCapital > 0)
            {
                foreach (var inversionista in InversionistaEnConvenio)
                {
                    inversionista.PorcentajeParticipacion = Math.Round((inversionista.CapitalInversionista / totalCapital) * 100, 6);
                }
            }
            _UnitOfWork.Commit();
        }

        public ResultConvenioeInversionistasServiceVM CheckCapitalAvailabilityAgreement(int ConvenioId, decimal Capital)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };

                bool BalanceAgreement = (Convenio.CapitalDisponibleConvenio ?? 0) >= Capital;

                return new ResultConvenioeInversionistasServiceVM { Success = BalanceAgreement, 
                    Message = BalanceAgreement ? "" : $"{Resource.ThereIsNotEnoughCapitalAvailableInTheAgreement}" };
            }
            catch (Exception)
            {
                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError};
            }
        }
        public ResultConvenioeInversionistasServiceVM CheckCapitalTotalAgreement(int ConvenioId, decimal Capital)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };

                bool BalanceAgreement = (Convenio.CapitalTotalConvenio ?? 0) >= Capital;

                return new ResultConvenioeInversionistasServiceVM { Success = BalanceAgreement, 
                    Message = BalanceAgreement ? "" : $"{Resource.ThereIsNotEnoughTotalCapitalInTheAgreement}" };
            }
            catch (Exception)
            {
                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }
        public ResultConvenioeInversionistasServiceVM CheckCapitalAgreementInCredits(int ConvenioId, decimal Capital)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };

                bool BalanceAgreement = (Convenio.CapitalConvenioEnCreditos ?? 0) >= Capital;

                return new ResultConvenioeInversionistasServiceVM
                {
                    Success = BalanceAgreement,
                    Message = BalanceAgreement ? "" : $"{Resource.ThereIsNotEnoughCapitalInCreditsInTheAgreement}"
                };
            }
            catch (Exception)
            {
                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }
        public ResultConvenioeInversionistasServiceVM CheckCapitalAgreementFraud(int ConvenioId, decimal Capital)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };

                bool BalanceAgreement = (Convenio.CapitalConvenioFraude ?? 0) >= Capital;

                return new ResultConvenioeInversionistasServiceVM
                {
                    Success = BalanceAgreement,
                    Message = BalanceAgreement ? "" : $"{Resource.ThereIsNotEnoughFraudCapitalInTheAgreement}"
                };
            }
            catch (Exception)
            {
                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }
        public ResultConvenioeInversionistasServiceVM CheckCapitalInvestorAgreement(int InversionistaEnConvenioId, decimal Capital)
        {
            try
            {
                var InversionistaConvenio = _CreInversionistaEnConvenioRepository.GetSingle(x => x.Id == InversionistaEnConvenioId);
                if (InversionistaConvenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Investor} {Resource.In} {Resource.Agreement} {Resource.NotFound}" };

                bool BalanceAgreement = InversionistaConvenio.CapitalInversionista >= Capital;

                return new ResultConvenioeInversionistasServiceVM
                {
                    Success = BalanceAgreement,
                    Message = BalanceAgreement ? "" : $"{Resource.TheInvestorDoesNotHaveEnoughCapital}"
                };
            }
            catch (Exception)
            {
                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }

        public ResultConvenioeInversionistasServiceVM GrantCapitalInCredits(int ConvenioId, decimal Capital,int UserId)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };
                var CheckCapitalAvailability = CheckCapitalAvailabilityAgreement(ConvenioId, Capital);
                if (!CheckCapitalAvailability.Success)
                    return new ResultConvenioeInversionistasServiceVM { Message = CheckCapitalAvailability.Message };
          
                Convenio.CapitalConvenioEnCreditos = (Convenio.CapitalConvenioEnCreditos ?? 0) + Capital;
                Convenio.CapitalDisponibleConvenio = Math.Max((Convenio.CapitalDisponibleConvenio ?? 0) - Capital, 0);

                CreMovimientosCapitalConvenio MovimientosCapitalConvenio = new CreMovimientosCapitalConvenio();
                MovimientosCapitalConvenio.AddMovimientosCapitalConvenio(ConvenioId,
                    TipoMovimientoConvenio.Abono,
                    OrigenMovimientoConvenio.OtorgacionCredito,
                    Capital,
                    UserId);

                _CreMovimientosCapitalConvenioRepository.Add(MovimientosCapitalConvenio);
                _CreConvenioRepository.Edit(Convenio);
                _UnitOfWork.Commit();
                return new ResultConvenioeInversionistasServiceVM { Success = true, Message = null };
            }
            catch (Exception)
            {

                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }

        public ResultConvenioeInversionistasServiceVM CancellationCapitalInCredits(int ConvenioId, decimal Capital,int UserId)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };
                var CheckCapitalAvailability = CheckCapitalAgreementInCredits(ConvenioId, Capital);
                if (!CheckCapitalAvailability.Success)
                    return new ResultConvenioeInversionistasServiceVM { Message = CheckCapitalAvailability.Message };

                Convenio.CapitalConvenioEnCreditos = Math.Max((Convenio.CapitalConvenioEnCreditos ?? 0) - Capital,0);
                Convenio.CapitalDisponibleConvenio = (Convenio.CapitalDisponibleConvenio ?? 0) + Capital;

                CreMovimientosCapitalConvenio MovimientosCapitalConvenio = new CreMovimientosCapitalConvenio();
                MovimientosCapitalConvenio.AddMovimientosCapitalConvenio(ConvenioId,
                    TipoMovimientoConvenio.Cargo,
                    OrigenMovimientoConvenio.CancelacionCredito,
                    Capital,
                    UserId);

                _CreMovimientosCapitalConvenioRepository.Add(MovimientosCapitalConvenio);
                _CreConvenioRepository.Edit(Convenio);
                _UnitOfWork.Commit();
                return new ResultConvenioeInversionistasServiceVM { Success = true, Message = null };
            }
            catch (Exception)
            {

                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }
        public ResultConvenioeInversionistasServiceVM ReturnCapitalInCredits(int ConvenioId, decimal Capital, int UserId)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };
                var CheckCapitalAvailability = CheckCapitalAgreementInCredits(ConvenioId, Capital);
                if (!CheckCapitalAvailability.Success)
                    return new ResultConvenioeInversionistasServiceVM { Message = CheckCapitalAvailability.Message };

                Convenio.CapitalConvenioEnCreditos = Math.Max((Convenio.CapitalConvenioEnCreditos ?? 0) - Capital, 0);
                Convenio.CapitalDisponibleConvenio = (Convenio.CapitalDisponibleConvenio ?? 0) + Capital;

                CreMovimientosCapitalConvenio MovimientosCapitalConvenio = new CreMovimientosCapitalConvenio();
                MovimientosCapitalConvenio.AddMovimientosCapitalConvenio(ConvenioId,
                    TipoMovimientoConvenio.Cargo,
                    OrigenMovimientoConvenio.DevolucionCredito,
                    Capital,
                    UserId);

                _CreMovimientosCapitalConvenioRepository.Add(MovimientosCapitalConvenio);
                _CreConvenioRepository.Edit(Convenio);
                _UnitOfWork.Commit();
                return new ResultConvenioeInversionistasServiceVM { Success = true, Message = null };
            }
            catch (Exception)
            {

                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }

        public ResultConvenioeInversionistasServiceVM FraudInCredits(int ConvenioId, decimal Capital, int UserId)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };
                var CheckCapitalAvailability = CheckCapitalAgreementInCredits(ConvenioId, Capital);
                if (!CheckCapitalAvailability.Success)
                    return new ResultConvenioeInversionistasServiceVM { Message = CheckCapitalAvailability.Message };

                Convenio.CapitalConvenioEnCreditos = Math.Max((Convenio.CapitalConvenioEnCreditos ?? 0) - Capital, 0);
                Convenio.CapitalConvenioFraude = (Convenio.CapitalConvenioFraude ?? 0) + Capital;

                CreMovimientosCapitalConvenio MovimientosCapitalConvenio = new CreMovimientosCapitalConvenio();
                MovimientosCapitalConvenio.AddMovimientosCapitalConvenio(ConvenioId,
                    TipoMovimientoConvenio.Cargo,
                    OrigenMovimientoConvenio.Fraude,
                    Capital,
                    UserId);

                _CreMovimientosCapitalConvenioRepository.Add(MovimientosCapitalConvenio);
                _CreConvenioRepository.Edit(Convenio);
                _UnitOfWork.Commit();
                return new ResultConvenioeInversionistasServiceVM { Success = true, Message = null };
            }
            catch (Exception)
            {

                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }

        public ResultConvenioeInversionistasServiceVM PaymentCapital(int ConvenioId, decimal Capital, int UserId)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };
                var CheckCapitalAvailability = CheckCapitalAgreementInCredits(ConvenioId, Capital);
                if (!CheckCapitalAvailability.Success)
                    return new ResultConvenioeInversionistasServiceVM { Message = CheckCapitalAvailability.Message };

                Convenio.CapitalConvenioEnCreditos = Math.Max((Convenio.CapitalConvenioEnCreditos ?? 0) - Capital, 0);
                Convenio.CapitalDisponibleConvenio = (Convenio.CapitalDisponibleConvenio ?? 0) + Capital;

                CreMovimientosCapitalConvenio MovimientosCapitalConvenio = new CreMovimientosCapitalConvenio();
                MovimientosCapitalConvenio.AddMovimientosCapitalConvenio(ConvenioId,
                    TipoMovimientoConvenio.Abono,
                    OrigenMovimientoConvenio.PagoCapital,
                    Capital,
                    UserId);

                _CreMovimientosCapitalConvenioRepository.Add(MovimientosCapitalConvenio);
                _CreConvenioRepository.Edit(Convenio);
                _UnitOfWork.Commit();
                return new ResultConvenioeInversionistasServiceVM { Success = true, Message = null };
            }
            catch (Exception)
            {

                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }
        public ResultConvenioeInversionistasServiceVM PaymentFraud(int ConvenioId, decimal Capital, int UserId)
        {
            try
            {
                var Convenio = _CreConvenioRepository.GetSingle(x => x.Id == ConvenioId);
                if (Convenio == null)
                    return new ResultConvenioeInversionistasServiceVM { Message = $"{Resource.Agreement} {Resource.NotFound}" };
                var CheckCapitalAvailability = CheckCapitalAgreementFraud(ConvenioId, Capital);
                if (!CheckCapitalAvailability.Success)
                    return new ResultConvenioeInversionistasServiceVM { Message = CheckCapitalAvailability.Message };

                Convenio.CapitalConvenioFraude = Math.Max((Convenio.CapitalConvenioFraude ?? 0) - Capital, 0);
                Convenio.CapitalDisponibleConvenio = (Convenio.CapitalDisponibleConvenio ?? 0) + Capital;

                CreMovimientosCapitalConvenio MovimientosCapitalConvenio = new CreMovimientosCapitalConvenio();
                MovimientosCapitalConvenio.AddMovimientosCapitalConvenio(ConvenioId,
                    TipoMovimientoConvenio.Abono,
                    OrigenMovimientoConvenio.PagoFraude,
                    Capital,
                    UserId);

                _CreMovimientosCapitalConvenioRepository.Add(MovimientosCapitalConvenio);
                _CreConvenioRepository.Edit(Convenio);
                _UnitOfWork.Commit();
                return new ResultConvenioeInversionistasServiceVM { Success = true, Message = null };
            }
            catch (Exception)
            {

                return new ResultConvenioeInversionistasServiceVM { Message = Resource.AnUnexpectedError };
            }
        }

        #endregion

        #region Class
        public class ResultConvenioeInversionistasServiceVM
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }
        #endregion

        #region Privates
        #endregion



    }

}

