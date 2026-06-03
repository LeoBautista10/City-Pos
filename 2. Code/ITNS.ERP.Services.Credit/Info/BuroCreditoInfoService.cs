using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.Info.BuroCreditoInfoService;

namespace ITNS.ERP.Services.Credit.Info
{
    public interface IBuroCreditoInfoService
    {
        // Obtiene la cantidad de solicitudes exitosas enviadas a Moffin en la fecha especificada.
        int GetCountMoffinRequestsByDate(DateTime Fecha);

        // Obtiene una lista de solicitudes exitosas enviadas a Moffin en la fecha especificada.
        List<TransaccionBuroCreditoVM> GetMoffinRequestsByDate(DateTime Fecha);

        // Obtiene la cantidad de solicitudes exitosas enviadas a Círculo de Crédito en la fecha especificada.
        int GetCountCirculoRequestsByDate(DateTime Fecha);

        // Obtiene una lista de solicitudes exitosas enviadas a Círculo de Crédito en la fecha especificada.
        List<TransaccionBuroCreditoVM> GetCirculoRequestsByDate(DateTime Fecha);
    }

    public class BuroCreditoInfoService : IBuroCreditoInfoService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_MoffinTransacciones> _CreMoffinTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_CirculoCreditoTransacciones> _CreCirculoCreditoTransaccionesRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor

        public BuroCreditoInfoService(
              IEntityBaseRepository<Cre_MoffinTransacciones> CreMoffinTransaccionesRepository
            , IEntityBaseRepository<Cre_CirculoCreditoTransacciones> CreCirculoCreditoTransaccionesRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IUnitOfWork unitOfWork)
        {
            _CreMoffinTransaccionesRepository = CreMoffinTransaccionesRepository;
            _CreCirculoCreditoTransaccionesRepository = CreCirculoCreditoTransaccionesRepository;
            _CreCreditoRepository = CreCreditoRepository;

            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Action
        public List<TransaccionBuroCreditoVM> GetMoffinRequestsByDate(DateTime Fecha)
        {
            var Transacciones = _CreMoffinTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Fecha) == Fecha.Date
                             && x.Tipo == Cre_MoffinEnums.SolicitudCalificacionCredito
                             && x.Exitoso)
                .AsNoTracking()
                .ToList();

            var Referencias = Transacciones
                .Select(x => new
                {
                    Transaccion = x,
                    ClienteId = int.Parse(x.Referencia1.Trim())
                })
                .ToList();

            var ClienteIds = Referencias.Select(r => r.ClienteId).ToList();

            var Creditos = _CreCreditoRepository
                .FindBy(c => ClienteIds.Contains(c.ClienteId_FK) && c.Activo)
                .AsNoTracking()
                .ToList();
            
            var resultado = Referencias
                .Select(r =>
                {
                    var credito = Creditos.FirstOrDefault(c => c.ClienteId_FK == r.ClienteId);
                    return new TransaccionBuroCreditoVM(r.Transaccion, credito);
                })
                .ToList();

            return resultado; 
        }
        public int GetCountMoffinRequestsByDate(DateTime Fecha)
        {
            var Transacciones = _CreMoffinTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Fecha) == Fecha.Date
                             && x.Tipo == Cre_MoffinEnums.SolicitudCalificacionCredito
                             && x.Exitoso)
                .AsNoTracking()
                .Count();

            return Transacciones;
        }

        public List<TransaccionBuroCreditoVM> GetCirculoRequestsByDate(DateTime Fecha)
        {
            var Transacciones = _CreCirculoCreditoTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Fecha) == Fecha.Date
                             && x.Tipo == (int)CreTransaccionesCirculoCredito.SolicitarReporteConsolidadoFicoPLDCheckScore
                             && x.Exitoso)
                .AsNoTracking()
                .ToList();

            var Referencias = Transacciones
                .Select(x => new
                {
                    Transaccion = x,
                    ClienteId = int.Parse(x.Referencia1.Trim())
                })
                .ToList();

            var ClienteIds = Referencias.Select(r => r.ClienteId).ToList();

            var Creditos = _CreCreditoRepository
                .FindBy(c => ClienteIds.Contains(c.ClienteId_FK) && c.Activo)
                .AsNoTracking()
                .ToList();

            var resultado = Referencias
                .Select(r =>
                {
                    var credito = Creditos.FirstOrDefault(c => c.ClienteId_FK == r.ClienteId);
                    return new TransaccionBuroCreditoVM(r.Transaccion, credito);
                })
                .ToList();

            return resultado;
        }

        public int GetCountCirculoRequestsByDate(DateTime Fecha)
        {
            var Transacciones = _CreCirculoCreditoTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Fecha) == Fecha.Date
                             && x.Tipo == (int)CreTransaccionesCirculoCredito.SolicitarReporteConsolidadoFicoPLDCheckScore
                             && x.Exitoso)
                .AsNoTracking()
                .Count();


            return Transacciones;
        }

        #endregion

        #region Class
        public class TransaccionBuroCreditoVM
        {
            public int ClienteId { get; set; }
            public DateTime FechaTransaccion { get; set; }
            public string Referencia { get; set; }

            public int? SucursalId { get; set; }
            public string Sucursal { get; set; }
            public int? VendedorId { get; set; }
            public string Vendedor { get; set; }
            public int? CreditoId { get; set; }

            public TransaccionBuroCreditoVM(Cre_MoffinTransacciones transaccion, CreCredito credito)
            {
                ClienteId = int.Parse(transaccion.Referencia1.Trim());
                FechaTransaccion = transaccion.Fecha;
                Referencia = transaccion.Referencia1;

                if (credito != null)
                {
                    SucursalId = credito.WarehouseId_FK;
                    Sucursal = credito.Warehouse?.Name;
                    VendedorId = credito.VendedorId_FK;
                    Vendedor = credito.Vendedor?.FullName;
                    CreditoId = credito.Id;
                }
            }
            public TransaccionBuroCreditoVM(Cre_CirculoCreditoTransacciones transaccion, CreCredito credito)
            {
                ClienteId = int.Parse(transaccion.Referencia1.Trim());
                FechaTransaccion = transaccion.Fecha;
                Referencia = transaccion.Referencia1;

                if (credito != null)
                {
                    SucursalId = credito.WarehouseId_FK;
                    Sucursal = credito.Warehouse?.Name;
                    VendedorId = credito.VendedorId_FK;
                    Vendedor = credito.Vendedor?.FullName;
                    CreditoId = credito.Id;
                }
            }
        }

        #endregion

    }
}
