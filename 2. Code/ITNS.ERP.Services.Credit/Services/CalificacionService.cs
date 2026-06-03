using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ICalificacionService
    {
        void EvaluateCredit(int socioId, int convenioId, int creditoId);
        void EvaluateCredit(ERPContext _context,int socioId, int convenioId, int creditoId);
    }
    public class CalificacionService : ICalificacionService
    {

        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_Dinamico> _CreDinamicoRepository;

        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor

        public CalificacionService(IEntityBaseRepository<CreCredito> CreCreditoRepository
                                 , IEntityBaseRepository<Cre_Dinamico> CreDinamicoRepository
                                 , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDinamicoRepository = CreDinamicoRepository;
            _unitOfWork = unitOfWork;
        }

        #endregion

        #region Actions
        public void EvaluateCredit(int socioId, int convenioId, int creditoId)
        {
            try
            {
                CreCredito creCredito = _CreCreditoRepository.GetSingle(x => x.Id == creditoId);

                CalificacionCredito? calificacionCredito = null;
                if (creCredito == null)
                {
                    return;
                }

                switch (creCredito.Estatus)
                {
                    case EstatusCredito.TerminadoFraude:
                        calificacionCredito = CalificacionCredito.Fraude;
                        break;
                    case EstatusCredito.TerminadoCancelado:
                        calificacionCredito = CalificacionCredito.Cancelado;
                        break;
                    case EstatusCredito.TerminadoDevolucion:
                        calificacionCredito = CalificacionCredito.Devuelto;
                        break;
                    case EstatusCredito.TerminadoCorrecto:
                        Cre_Dinamico cre_Dinamico = _CreDinamicoRepository.GetSingle(x => x.Cre_SocioId_FK == socioId && x.Cre_ConvenioId_FK == convenioId);
                        calificacionCredito = EvaluateTerminadoCorrecto(creCredito, cre_Dinamico);
                        break;
                    default:
                        break;
                }

                if (calificacionCredito.HasValue)
                {
                    creCredito.Calificacion = calificacionCredito;
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex)
            {
                Utilities.LogError(ex,1, 0);
            }
        }

        public void EvaluateCredit(ERPContext _context,int socioId, int convenioId, int creditoId)
        {
            try
            {
                CreCredito creCredito = _context.CreCredito.FirstOrDefault(x => x.Id == creditoId);

                CalificacionCredito? calificacionCredito = null;
                if (creCredito == null)
                {
                    return;
                }

                switch (creCredito.Estatus)
                {
                    case EstatusCredito.TerminadoFraude:
                        calificacionCredito = CalificacionCredito.Fraude;
                        break;
                    case EstatusCredito.TerminadoCancelado:
                        calificacionCredito = CalificacionCredito.Cancelado;
                        break;
                    case EstatusCredito.TerminadoDevolucion:
                        calificacionCredito = CalificacionCredito.Devuelto;
                        break;
                    case EstatusCredito.TerminadoCorrecto:
                        Cre_Dinamico cre_Dinamico = _context.CreDinamico.FirstOrDefault(x => x.Cre_SocioId_FK == socioId && x.Cre_ConvenioId_FK == convenioId);
                        calificacionCredito = EvaluateTerminadoCorrecto(creCredito, cre_Dinamico);
                        break;
                    default:
                        break;
                }

                if (calificacionCredito.HasValue)
                {
                    creCredito.Calificacion = calificacionCredito;
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Utilities.LogError(ex, 1, 0);
            }
        }


        #endregion

        #region Privates

        public CalificacionCredito? EvaluateTerminadoCorrecto(CreCredito creCredito, Cre_Dinamico cre_Dinamico)
        {
            CreAmortizacion ultimaAmortizacion = creCredito.Amortizaciones.OrderByDescending(x => x.FechaVencim).FirstOrDefault();
            if (cre_Dinamico == null || ultimaAmortizacion == null)
            {
                return null;
            }

            if (ultimaAmortizacion.FechaPago <= ultimaAmortizacion.FechaVencimientoOriginal)
            {
                if (creCredito.Amortizaciones.All(x => x.FechaPago.Value <= x.FechaVencimientoOriginal))
                {
                    return CalificacionCredito.TerminadoExcelente;
                }

                if (creCredito.Amortizaciones.Any(x => x.FechaPago.Value > x.FechaVencimientoOriginal))
                {
                    return CalificacionCredito.TerminadoEnTiempo;
                }
            }
            else
            {
                int diasRetraso = (ultimaAmortizacion.FechaPago.Value - ultimaAmortizacion.FechaVencimientoOriginal.Value).Days;

                if (diasRetraso > cre_Dinamico.DiasRestraso)
                {
                    return CalificacionCredito.TerminadoConRetrasoMayor;
                }
                if (diasRetraso <= cre_Dinamico.DiasRestraso)
                {
                    return CalificacionCredito.TerminadoConRetraso;
                }
            }
            return null;
        }

        #endregion
    }
}
