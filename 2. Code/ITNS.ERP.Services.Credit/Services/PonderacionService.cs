using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.ViewModels.Ponderacion;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IPonderacionService
    {
        /// <summary>
        /// Obtiene la configuración de puntos de los clientes agrupada por criterio de evaluación.
        /// </summary>
        /// <returns>Lista de criterios con sus valores y puntos asociados .</returns>
        List<GetClientPointsByCriteria> GetClientPointsByCriteria();

        List<GetClientPointsByCriteria> GetClientPointsByCriteria(List<int> DynamicClientPointsIds);


        /// <summary>
        /// Calcula los puntos ponderados de un cliente en base a los criterios del cliente.
        /// </summary>
        /// <param name="ConvenioId"></param>
        /// <param name="SocioId"></param>
        /// <param name="CreditoId"></param>
        /// <returns></returns>
        ClientPointsResultVM CalculateClientPoints(int ConvenioId, int SocioId, int CreditoId);

        /// <summary>
        /// Calcula los puntos ponderados de un crédito a partir de la calificacion
        /// </summary>
        /// <returns></returns>
        CreditPointsVM CalculateCreditPoints(int ConvenioId, int SocioId, int CreditoId);

        /// <summary>
        /// Calcula los puntos de renovación de un crédito para un socio y convenio determinados
        /// </summary>
        /// <returns></returns>
        RenewalPointsVM CalculateRenewalPoints(int ConvenioId, int SocioId, int CreditoId, int Valor);

        /// <summary>
        /// Calcula los beneficios aplicables al cliente (intereses y enganche) en funcion
        /// de los puntos ponderados obtenidos por su comportamiento crediticio, historial de credito
        /// y condiciones de renovacion.
        /// </summary>
        /// <param name="ConvenioId"></param>
        /// <param name="SocioId"></param>
        /// <param name="CreditoId"></param>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        DownPaymentInterestVM DownPaymentInterest(int ConvenioId, int SocioId, int CreditoId, int ClienteId);

        void CreateFullConfigurationPonderacion(int ConvenioId, int SocioId, int UserId);

        /// <summary>
        /// Crea una configuracion inicial  de ponderación para los clientes.
        /// </summary>
        /// <param name="UserId"></param>
        void CreateFullConfigurationPondenracionClient(int UserId);
    }
    public class PonderacionService : IPonderacionService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_Dinamico> _CreDinamicoRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPonderacionCliente> _CreDinamicoPonderacionClienteRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPuntosCliente> _CreDinamicoPuntosClienteRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPuntosCreditos> _CreDinamicoPuntosCreditosRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPuntosRenovacion> _CreDinamicoPuntosRenovacionRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoBeneficios> _CreDinamicoBeneficiosRepository;

        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor
        public PonderacionService(
              IEntityBaseRepository<Cre_Dinamico> CreDinamicoRepository
            , IEntityBaseRepository<Cre_DinamicoPonderacionCliente> CreDinamicoPonderacionClienteRepository
            , IEntityBaseRepository<Cre_DinamicoPuntosCliente> CreDinamicoPuntosClienteRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_DinamicoPuntosCreditos> CreDinamicoPuntosCreditosRepository
            , IEntityBaseRepository<Cre_DinamicoPuntosRenovacion> CreDinamicoPuntosRenovacionRepository
            , IEntityBaseRepository<Cre_DinamicoBeneficios> CreDinamicoBeneficiosRepository
            , IUnitOfWork unitOfWork)
        {
            _CreDinamicoRepository = CreDinamicoRepository;
            _CreDinamicoPonderacionClienteRepository = CreDinamicoPonderacionClienteRepository;
            _CreDinamicoPuntosClienteRepository = CreDinamicoPuntosClienteRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreDinamicoPuntosCreditosRepository = CreDinamicoPuntosCreditosRepository;
            _CreDinamicoPuntosRenovacionRepository = CreDinamicoPuntosRenovacionRepository;
            _CreDinamicoBeneficiosRepository = CreDinamicoBeneficiosRepository;
            _unitOfWork = unitOfWork;

        }

        #endregion

        #region Functions
        public List<GetClientPointsByCriteria> GetClientPointsByCriteria()
        {
            try
            {
                var ClientPointsByCriteria = _CreDinamicoPuntosClienteRepository
                   .FindBy(x => x.Valor != null)
                   .GroupBy(x => x.Cre_PonderacionCliente.Tipo)
                   .AsNoTracking()
                   .ToList()
                   .Select(g => new GetClientPointsByCriteria
                   {
                       Criterio = g.Key,
                       CriterioId = Convert.ToInt32(g.Key),
                       CriterioNombre = Utilities.GetDisplayName(g.Key),
                       Items = g.Select(x => new ClientPointsVM(x)).ToList()
                   })
                   .ToList();

                return ClientPointsByCriteria;

            }
            catch (Exception)
            {
                return new List<GetClientPointsByCriteria>();
            }
        }

        public List<GetClientPointsByCriteria> GetClientPointsByCriteria(List<int> DynamicClientPointsIds)
        {
            try
            {
                var ClientPointsByCriteria = _CreDinamicoPuntosClienteRepository
                   .FindBy(x => DynamicClientPointsIds.Contains(x.Id))
                   .GroupBy(x => x.Cre_PonderacionCliente.Tipo)
                   .AsNoTracking()
                   .ToList()
                   .Select(g => new GetClientPointsByCriteria
                   {
                       Criterio = g.Key,
                       CriterioId = Convert.ToInt32(g.Key),
                       CriterioNombre = Utilities.GetDisplayName(g.Key),
                       Items = g.Select(x => new ClientPointsVM(x)).ToList()
                   })
                   .ToList();

                return ClientPointsByCriteria;

            }
            catch (Exception)
            {
                return new List<GetClientPointsByCriteria>();
            }
        }

        public ClientPointsResultVM CalculateClientPoints(int ConvenioId, int SocioId, int CreditoId)
        {

            try
            {
                ClientPointsResultVM Result = new ClientPointsResultVM();

                var ClientPonderacion = _CreCreditoRepository
                    .FindBy(x => x.Id == CreditoId)
                    .AsNoTracking()
                    .ToList()
                    .Select(x => new CreClientePonderacionVM(x.Cliente))
                    .FirstOrDefault();

                var clientPointsByCriteria = _CreDinamicoPuntosClienteRepository
                    .FindBy(x => x.Valor != null &&
                        (x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.Edad ||
                         x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.DependientesEconomicos ||
                         x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.AntiguedadLaboral ||
                         x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.IngresosSemanal))
                    .AsNoTracking()
                    .ToList();

                ClientPonderacion.DinamicoEdadValor = GetCriterioRango(
                    clientPointsByCriteria.Where(x => x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.Edad).ToList(),
                    ClientPonderacion.DinamicoEdadValor);

                ClientPonderacion.DinamicoDependientesEconomicosValor = GetCriterioRango(
                    clientPointsByCriteria.Where(x => x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.DependientesEconomicos).ToList(),
                    ClientPonderacion.DinamicoDependientesEconomicosValor);

                ClientPonderacion.DinamicoAntiguedadLaboralValor = GetCriterioRango(
                    clientPointsByCriteria.Where(x => x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.AntiguedadLaboral).ToList(),
                    ClientPonderacion.DinamicoAntiguedadLaboralValor);

                ClientPonderacion.DinamicoIngresoSemanalValor = GetCriterioRangoDecimal(
                    clientPointsByCriteria.Where(x => x.Cre_PonderacionCliente.Tipo == CriterioEvaluacionCliente.IngresosSemanal).ToList(),
                    ClientPonderacion.DinamicoIngresoSemanalValor);




                var CriteriaIds = ClientPonderacion.GetType()
                   .GetProperties()
                   .Where(p => p.PropertyType == typeof(int))      
                   .Select(p => (int)p.GetValue(ClientPonderacion)) 
                   .ToList();

                Result.ClientPoints = _CreDinamicoPuntosClienteRepository
                    .FindBy(x => CriteriaIds.Contains(x.Id))
                    .ToList()
                    .Select(x=>new ClientPointsCalculateVM(x))
                    .ToList();

                Result.FillMissingCriterios();

                Result.PonderacionCliente = (decimal?)_CreDinamicoRepository
                    .GetSingle(x => x.Cre_ConvenioId_FK == ConvenioId && x.Cre_SocioId_FK == SocioId)
                    .PonderacionCliente ?? 0m ;

                Result.TotalPuntosPonderados = Result.TotalPuntosPonderadosCriterios * (Result.PonderacionCliente / 100m);

                return Result;
            }
            catch (Exception)
            {
                var result = new ClientPointsResultVM();
                result.FillMissingCriterios();
                return result;
            }
        }

        public CreditPointsVM CalculateCreditPoints(int ConvenioId,int SocioId,int CreditoId)
        {

            try
            {

                var Qualification = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId).Calificacion;
                if (Qualification == null)
                    return new CreditPointsVM();

                var DataCreditPoints = _CreDinamicoPuntosCreditosRepository
                    .FindBy(x => x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId 
                    && x.Cre_Dinamico.Cre_SocioId_FK == SocioId 
                    && x.CalificacionCredito == Qualification)
                    .AsNoTracking()
                    .ToList()
                    .Select(x=> new CreditPointsVM(x))
                    .FirstOrDefault();

                if (DataCreditPoints == null)
                    return new CreditPointsVM();

                return DataCreditPoints;
            }
            catch (Exception)
            {
                return new CreditPointsVM();
            }
        }
        public RenewalPointsVM CalculateRenewalPoints(int ConvenioId, int SocioId, int CreditoId,int ClienteId)
        {

            try
            {
                var Credits = _CreCreditoRepository.FindBy(x => x.ClienteId_FK == ClienteId).OrderByDescending(x=>x.FechaActivacionCredito).ToList();

                var LastCredit = Credits.Where(x => x.Amortizaciones.Any()).FirstOrDefault();
                if (LastCredit == null)
                    return new RenewalPointsVM();

                var LastPaymentDate = LastCredit
                        .Amortizaciones
                        .OrderByDescending(x => x.FechaPago)
                        .FirstOrDefault()?.FechaPago;

                if (!LastPaymentDate.HasValue)
                    return new RenewalPointsVM();

                int DaysGone = (DateTime.Today - LastPaymentDate.Value).Days;


                var Qualification = Credits.FirstOrDefault(x=>x.Id == CreditoId).Calificacion;

                if (Qualification == null || (Qualification != CalificacionCredito.TerminadoExcelente &&
                     Qualification != CalificacionCredito.TerminadoEnTiempo &&
                     Qualification != CalificacionCredito.TerminadoConRetraso))
                    new RenewalPointsVM();

                var DataRenewalPoints = _CreDinamicoPuntosRenovacionRepository
                    .FindBy(x => x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId
                    && x.Cre_Dinamico.Cre_SocioId_FK == SocioId && x.Valor != 0)
                    .ToList();     

                if (!DataRenewalPoints.Any())
                    new RenewalPointsVM();

                var Selected = DataRenewalPoints
                    .Where(x => x.Valor >= DaysGone)
                    .OrderBy(x => x.Valor)
                    .FirstOrDefault();

                if (Selected == null)
                    Selected = DataRenewalPoints.OrderByDescending(x => x.Valor).FirstOrDefault();

                var RenewalPointsVM = new RenewalPointsVM(Selected, DaysGone);
                return RenewalPointsVM;
            }
            catch (Exception)
            {
                return new RenewalPointsVM();
            }
        }

        public DownPaymentInterestVM DownPaymentInterest(int ConvenioId, int SocioId, int CreditoId, int ClienteId)
        {

            try
            {
                var ClientPoints = CalculateClientPoints(ConvenioId, SocioId, CreditoId);
                var CreditPoints = CalculateCreditPoints(ConvenioId, SocioId, CreditoId);
                var RenewalPoints = CalculateRenewalPoints(ConvenioId, SocioId, CreditoId, ClienteId);

                decimal FinalPoints =
                    (ClientPoints.TotalPuntosPonderados) +
                    (CreditPoints.PuntosPonderados ?? 0m) +
                    (RenewalPoints.PuntosPonderados ?? 0m);

                var DataBenefits = _CreDinamicoBeneficiosRepository
                    .FindBy(x => x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId
                    && x.Cre_Dinamico.Cre_SocioId_FK == SocioId && x.Valor != 0)
                    .ToList();

                if (!DataBenefits.Any())
                    return new DownPaymentInterestVM();

                var Selected = DataBenefits
                    .Where(x => x.Valor >= FinalPoints)
                    .OrderBy(x => x.Valor)
                    .FirstOrDefault();

                if (Selected == null)
                    Selected = DataBenefits.OrderByDescending(x => x.Valor).FirstOrDefault();

                return new DownPaymentInterestVM(Selected, FinalPoints, ClientPoints, CreditPoints, RenewalPoints);
            }
            catch (Exception)
            {

                return new DownPaymentInterestVM();
            }
        }

        public void CreateFullConfigurationPonderacion(int ConvenioId, int SocioId, int UserId)
        {
            Cre_Dinamico Dinamico = new Cre_Dinamico
            {
                Cre_ConvenioId_FK = ConvenioId,
                Cre_SocioId_FK = SocioId,
                PonderacionCliente = 33.33m,
                PonderacionCredito = 33.33m,
                PonderacionRenovacion = 33.33m,
                DiasRestraso = -1,

                Created_User = UserId,
                Created_Date = DateTime.Now,

                CreDinamicoBeneficios = new List<Cre_DinamicoBeneficios>(),
                CreDinamicoPuntosRenovacion = new List<Cre_DinamicoPuntosRenovacion>(),
                CreDinamicoPuntosCreditos = new List<Cre_DinamicoPuntosCreditos>(),


            };
            for (int i = 1; i <= 10; i++)
            {
                Dinamico.CreDinamicoBeneficios.Add(new Cre_DinamicoBeneficios
                {
                    Valor = 0,
                    Enganche = 0,
                    Intereses = 0,

                    Created_User = UserId,
                    Created_Date = DateTime.Now
                });
            }
            for (int i = 1; i <= 7; i++)
            {
                Dinamico.CreDinamicoPuntosRenovacion.Add(new Cre_DinamicoPuntosRenovacion
                {
                    Valor = 0,
                    Puntos = 0,

                    Created_User = UserId,
                    Created_Date = DateTime.Now
                });
            }
            var Calificaciones = Enum.GetValues(typeof(CalificacionCredito))
                         .Cast<CalificacionCredito>();

            foreach (var Calificacion in Calificaciones)
            {
                Dinamico.CreDinamicoPuntosCreditos.Add(new Cre_DinamicoPuntosCreditos
                {
                    CalificacionCredito = Calificacion,
                    Puntos = 0,
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                });
            }

            _CreDinamicoRepository.Add(Dinamico);
            _unitOfWork.Commit();
        }
        public void CreateFullConfigurationPondenracionClient(int UserId)
        {
            var listaPonderaciones = new List<Cre_DinamicoPonderacionCliente>();

            var criterios = Enum.GetValues(typeof(CriterioEvaluacionCliente))
                .Cast<CriterioEvaluacionCliente>();

            foreach (var criterio in criterios)
            {
                var ponderacionCliente = new Cre_DinamicoPonderacionCliente
                {
                    Tipo = criterio,
                    Ponderacion = 9.09m,
                    Created_User = UserId,
                    Created_Date = DateTime.Now,
                    CreDinamicoPuntosCliente = new List<Cre_DinamicoPuntosCliente>()
                };

                for (int i = 1; i <= 10; i++)
                {
                    var TipoValor = GetTipoValor(criterio);
                    string ValorInicial = null;
                    if (i <= 5)
                    {
                        switch (TipoValor)
                        {
                            case TipoValor.@int:
                                ValorInicial = "0";
                                break;
                            case TipoValor.@decimal:
                                ValorInicial = "0.00";
                                break;
                            case TipoValor.@string:
                                ValorInicial = Resource.NA;
                                break;
                        }
                    }

                    ponderacionCliente.CreDinamicoPuntosCliente.Add(new Cre_DinamicoPuntosCliente
                    {

                        Valor = ValorInicial,
                        Puntos = 0,
                        TipoValor = TipoValor,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    });
                }

                listaPonderaciones.Add(ponderacionCliente);
            }

            _CreDinamicoPonderacionClienteRepository.AddRange(listaPonderaciones);
            _unitOfWork.Commit();
        }
        #endregion

        #region Privates

        #region Functions
        private TipoValor GetTipoValor(CriterioEvaluacionCliente criterio)
        {
            switch (criterio)
            {
                case CriterioEvaluacionCliente.Edad:
                case CriterioEvaluacionCliente.AntiguedadLaboral:
                case CriterioEvaluacionCliente.DependientesEconomicos:
                    return TipoValor.@int;

                case CriterioEvaluacionCliente.IngresosSemanal:
                    return TipoValor.@decimal;

                case CriterioEvaluacionCliente.Ocupacion:
                case CriterioEvaluacionCliente.NivelEducativo:
                case CriterioEvaluacionCliente.EstadoCivil:
                case CriterioEvaluacionCliente.TipoVivienda:
                case CriterioEvaluacionCliente.ContratoLaboral:
                case CriterioEvaluacionCliente.SegundaIdentificacion:
                case CriterioEvaluacionCliente.Genero:

                    return TipoValor.@string;

                default:
                    throw new ArgumentOutOfRangeException(nameof(criterio), criterio, null);
            }
        }

        private int GetCriterioRango(List<Cre_DinamicoPuntosCliente> criterios, int valorCliente)
        {
            if (valorCliente == 0)
                return 0;

            var criteriosValidos = criterios
                .Where(x => int.TryParse(x.Valor, out _))
                .OrderBy(x => int.Parse(x.Valor))
                .ToList();

            var criterioEncontrado = criteriosValidos
                .Where(x => int.Parse(x.Valor) <= valorCliente)
                .OrderByDescending(x => int.Parse(x.Valor))
                .FirstOrDefault();

            return criterioEncontrado?.Id ?? criteriosValidos.FirstOrDefault()?.Id ?? 0;
        }
        private int GetCriterioRangoDecimal(List<Cre_DinamicoPuntosCliente> criterios, decimal valorCliente)
        {
            if (valorCliente == 0)
                return 0;

            var criteriosValidos = criterios
                .Where(x => decimal.TryParse(x.Valor, out _))
                .OrderBy(x => decimal.Parse(x.Valor))
                .ToList();

            var criterioEncontrado = criteriosValidos
                .Where(x => decimal.Parse(x.Valor) <= valorCliente)
                .OrderByDescending(x => decimal.Parse(x.Valor))
                .FirstOrDefault();

            return criterioEncontrado?.Id ?? criteriosValidos.FirstOrDefault()?.Id ?? 0;
        }

        #endregion

        #endregion
    }
}
