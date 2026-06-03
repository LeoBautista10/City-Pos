using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers.VentaCancelada;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.VentaCancelada;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IVentaCanceladaService
    {
        // Crea una nueva venta cancelada a partir de un crédito existente.
        ResponseServiceSuccessVM<VentaCanceladaVM> CreateVentaCancelada(int CreditoId, int VendedorId, int SucursalId,
            string Marca, string Modelo, string IMEI, int UserId);

        // Actualiza la causa de cancelación de una venta cancelada existente.
        ResponseServiceSuccessVM UpdateVentaCancelada(int VentaCanceladaId, string CausaCancelacion, int UserId, int CreCatMotivoVentaCanceladaId_FK);

        IEnumerable<GetCancelacionVentaVM> GetCancelacionVenta(DateTime FechaIni, DateTime FechaFin, EstatusCredito? Estatus);
    }
    public class VentaCanceladaService : IVentaCanceladaService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_VentaCancelada> _CreVentaCanceladaRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public VentaCanceladaService(
              IEntityBaseRepository<Cre_VentaCancelada> CreVentaCanceladaRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IUnitOfWork unitOfWork)
        {
            _CreVentaCanceladaRepository = CreVentaCanceladaRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _WarehouseRepository = WarehouseRepository;

            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions

        public IEnumerable<GetCancelacionVentaVM> GetCancelacionVenta(DateTime FechaIni,DateTime FechaFin,EstatusCredito? Estatus)
        {

            var VentasCanceladas = _CreVentaCanceladaRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= FechaIni.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= FechaFin.Date
                && (!Estatus.HasValue || x.Credito.Estatus == Estatus.Value))
                .OrderByDescending(x => x.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x=>new GetCancelacionVentaVM(x));

            return VentasCanceladas;
        }

        public ResponseServiceSuccessVM<VentaCanceladaVM> CreateVentaCancelada(int CreditoId,int VendedorId,int SucursalId,
            string Marca,string Modelo,string IMEI,int UserId)
        {
            ResponseServiceSuccessVM<VentaCanceladaVM> VentaCanceladaVM = new ResponseServiceSuccessVM<VentaCanceladaVM>();
            try
            {
                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (Credito == null)
                {
                    VentaCanceladaVM.Success = false;
                    VentaCanceladaVM.Message = $"{Resource.Credit} {Resource.NotFound}";
                    VentaCanceladaVM.Value = null;

                    return VentaCanceladaVM;
                }
                Cre_VentaCancelada VentaCancelada = new Cre_VentaCancelada();
                VentaCancelada.AddVentaCancelada(CreditoId, VendedorId, SucursalId, Marca, Modelo, IMEI, UserId);
                _CreVentaCanceladaRepository.Add(VentaCancelada);
                _UnitOfWork.Commit();

                VentaCanceladaVM.Success = true;
                VentaCanceladaVM.Message =null;
                VentaCanceladaVM.Value = new VentaCanceladaVM { VentaCanceladaId = VentaCancelada.Id};
            }
            catch (Exception ex)
            {
                VentaCanceladaVM.Success = false;
                VentaCanceladaVM.Message = Resource.AnUnexpectedError;
                VentaCanceladaVM.Value = null;

            }
            return VentaCanceladaVM;

        }

        public ResponseServiceSuccessVM UpdateVentaCancelada(int VentaCanceladaId, string CausaCancelacion,int UserId, int CreCatMotivoVentaCanceladaId_FK)
        {
            ResponseServiceSuccessVM VentaCanceladaVM = new ResponseServiceSuccessVM();
            try
            {
                var VentaCancelada = _CreVentaCanceladaRepository.GetSingle(x => x.Id == VentaCanceladaId);
                if (VentaCancelada == null)
                {
                    VentaCanceladaVM.Success = false;
                    VentaCanceladaVM.Message = $"{Resource.SaleCanceled} {Resource.NotFound}";

                    return VentaCanceladaVM;
                }

                if (CausaCancelacion.Length>500)
                {
                    VentaCanceladaVM.Success = false;
                    VentaCanceladaVM.Message = $"{Resource.CauseCancellation}: {Resource.MaxStringLength} 500";

                    return VentaCanceladaVM;
                }
                VentaCancelada.Modified_Date = DateTime.Now;
                VentaCancelada.Modified_User = UserId;
                VentaCancelada.CreCatMotivoVentaCanceladaId_FK = CreCatMotivoVentaCanceladaId_FK;
                VentaCancelada.CausaCancelacion = CausaCancelacion;

                _CreVentaCanceladaRepository.Edit(VentaCancelada);
                _UnitOfWork.Commit();

                VentaCanceladaVM.Success = true;
                VentaCanceladaVM.Message = null;
            }
            catch (Exception ex)
            {
                VentaCanceladaVM.Success = false;
                VentaCanceladaVM.Message = Resource.AnUnexpectedError;
            }
            return VentaCanceladaVM;

        }

        #endregion
    }
}
