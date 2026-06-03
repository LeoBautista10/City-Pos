using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Helpers.Comisiones;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Notification;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IConvenioComisionesService
    {

        /// <summary>
        ///   Busca y aplica la comision por evaluacion asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementEvaluation(int ConvenioId, int SocioId, int WarehouseId, int UserId);

        /// <summary>
        ///   Busca y aplica las comisiones por CreditoOtorgado, Pago Inicial y Venta asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicaron las comisiones o no se encontraron ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionForEquipmentSale(int CreditoId ,int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Pago de Pago Inicial  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementInitialPayment(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoInicial, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Monto Financiado  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementFinancedAmount(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoFinanciado, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Recepcion Pago Sucursal  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementForReceivedPaymentWarehouse(int CreditoId, decimal MontoPagoRecibido, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Recepcion Pago Financiera  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementForReceivedPaymentFinance(int CreditoId, decimal MontoPagoRecibido, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Cargo Mensual Renta Plataforma  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementMonthlyCharge(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Swap  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementSwap(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoSwap, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Devolucion  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementRefund(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoDevolucion, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Cancelacion  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementCancellation(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoCancelacion, int UserId);

        /// <summary>
        ///   Busca y aplica la comision por Fraude  asociada a un Convenio y un Socio específico.
        ///   Si no existe una comision configurada, el proceso finaliza sin aplicar ningún cargo.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se aplicó la comision o no se encontro ninguna comision. Falso en caso de error</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CommissionAgreementFraud(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoFraude, int UserId);

        /// <summary>
        ///   Aplicar la comision por Cargo Mensual Renta Plataforma  a todos los credito que tengan un estatus "Activo en Tiempo" o "Activo con Retraso"
        ///   Si no existe una comision configurada al credito, el proceso finaliza sin aplicar ningún cargo a ese credito y continua con el siguiente.
        /// </summary>
        void ApplyCommissionAgreementMonthlyCharge();

        void SendExcelReconcileCommissionsByDay();
    }
    public class ConvenioComisionesService : IConvenioComisionesService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreConvenioComisionConfig> _CreConvenioComisionConfigRepository;
        private readonly IEntityBaseRepository<CreConvenioComisionTransacciones> _CreConvenioComisionTransaccionesRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<Cre_SocioConvenios> _CreSocioConvenioRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        private readonly ICreditDataTableService _CreditDataTableService;
        private readonly INotificationServices _NotificationServices;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public ConvenioComisionesService(
              IEntityBaseRepository<CreConvenioComisionConfig> CreConvenioComisionConfigRepository
            , IEntityBaseRepository<CreConvenioComisionTransacciones> CreConvenioComisionTransaccionesRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<Cre_SocioConvenios> CreSocioConvenioRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository

            , ICreditDataTableService CreditDataTableService
            , INotificationServices NotificationServices

            , IUnitOfWork unitOfWork)
        {
            _CreConvenioComisionConfigRepository = CreConvenioComisionConfigRepository;
            _CreConvenioComisionTransaccionesRepository = CreConvenioComisionTransaccionesRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreSocioConvenioRepository = CreSocioConvenioRepository;
            _CreditDataTableService = CreditDataTableService;
            _CreParametrosRepository = CreParametrosRepository;
            _NotificationServices = NotificationServices;
            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions

        public ResponseServiceSuccessVM CommissionAgreementEvaluation(int ConvenioId, int SocioId, int WarehouseId, int UserId)
        {
            ResponseServiceSuccessVM Response = new ResponseServiceSuccessVM();
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.PorEvaluacion;
            try
            {
                var Comisiones = _CreConvenioComisionConfigRepository.
                    FindBy(x => x.TipoOperacion == TypeOperation && x.Activo 
                    && x.Cre_ConvenioId_FK == ConvenioId 
                    && x.Cre_SocioId_FK == SocioId)
                    .ToList();

                if (!Comisiones.Any())
                {
                    Response.Success = true;
                    Response.Message = $"{Resource.NoActiveCommissionsWereFoundForTheTransactionType}: {Utilities.GetDisplayName(TypeOperation)}";
                    return Response;
                }

                List<CreConvenioComisionTransacciones> ListComisionTransacciones = Comisiones.Select(Comision =>
                {
                    decimal MontoOperado = (Comision.TipoMonto == TipoMontoConvenioComisiones.Porcentaje)
                        ? Comision.Monto
                        : Comision.Monto;

                    CreConvenioComisionTransacciones ComisionTransacciones = new CreConvenioComisionTransacciones();
                    ComisionTransacciones.AddConvenioComisionesTransacciones(ConvenioId, SocioId, WarehouseId, null, Comision, MontoOperado, UserId);
                    return ComisionTransacciones;
                }).ToList();

                _CreConvenioComisionTransaccionesRepository.AddRange(ListComisionTransacciones);
                _UnitOfWork.Commit();
                Response.Success = true;
                return Response;
            }
            catch (Exception ex)
            {
                Response.Success = false;
                Response.Message = Resource.AnUnexpectedError;
                return Response;

            }
        }

        public ResponseServiceSuccessVM CommissionForEquipmentSale(int CreditoId, int UserId)
        {
            try
            {
                ResponseServiceSuccessVM Result = new ResponseServiceSuccessVM();
                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (Credito == null)
                {
                    Result.Success = false;
                    Result.Message = $"{Resource.Credit} {CreditoId} {Resource.NotFound}";
                    return Result;
                }
                TipoOperacionConvenioComisiones TypeMontoVenta = TipoOperacionConvenioComisiones.MontoVenta;
                TipoOperacionConvenioComisiones TypePagoInicial = TipoOperacionConvenioComisiones.PagoInicial;
                TipoOperacionConvenioComisiones TypeCreditoOtorgado = TipoOperacionConvenioComisiones.PorVentaEquipo;

                var MontoVenta = GetTransactionAmountTypeOfOperation(TypeMontoVenta, Credito);
                var PagoInicial = GetTransactionAmountTypeOfOperation(TypePagoInicial, Credito);
                var CreditoOtorgado = GetTransactionAmountTypeOfOperation(TypeCreditoOtorgado, Credito);

                Result = ProcessCommissionTransactionsSale(Credito,
                    MontoVenta.Value,
                    UserId,
                    TypeMontoVenta);

                if (!Result.Success)
                    return Result;


                Result = ProcessCommissionTransactionsSale(Credito,
                    PagoInicial.Value,
                    UserId,
                    TypePagoInicial);

                if (!Result.Success)
                    return Result;

                Result = ProcessCommissionTransactionsSale(Credito,
                    CreditoOtorgado.Value,
                    UserId,
                    TypeCreditoOtorgado);

                if (!Result.Success)
                    return Result;

                _UnitOfWork.Commit();

                return Result;
            }
            catch (Exception)
            {
                return new ResponseServiceSuccessVM() { Success = false, Message = Resource.AnUnexpectedError };
            }

        }

        //Pendiente de ver
        //-----------------------------
        public ResponseServiceSuccessVM CommissionAgreementInitialPayment(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoInicial, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.PagoDePagoInicial;                                  

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, MontoInicial, UserId, TypeOperation);
            return Result;
        }
        //-----------------------------

        public ResponseServiceSuccessVM CommissionAgreementFinancedAmount(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoFinanciado, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.MontoFinanciado;

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, MontoFinanciado, UserId, TypeOperation);
            return Result;
        }
        public ResponseServiceSuccessVM CommissionAgreementForReceivedPaymentWarehouse(int CreditoId, decimal MontoPagoRecibido, int UserId)
        {
            ResponseServiceSuccessVM Result = new ResponseServiceSuccessVM();

            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            if (Credito == null)
            {
                Result.Success = false;
                Result.Message = $"{Resource.Credit} {CreditoId} {Resource.NotFound}";
                return Result;
            }

            TipoOperacionConvenioComisiones TypeRecepcionPago = TipoOperacionConvenioComisiones.RecepcionPagoSucursal;

            Result = ProcessCommissionTransactionsSale(Credito,
                MontoPagoRecibido,
                UserId,
                TypeRecepcionPago);

            if (!Result.Success)
                return Result;


            _UnitOfWork.Commit();
            return Result;
        }
        public ResponseServiceSuccessVM CommissionAgreementForReceivedPaymentFinance(int CreditoId, decimal MontoPagoRecibido, int UserId)
        {
            ResponseServiceSuccessVM Result = new ResponseServiceSuccessVM();

            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            if (Credito == null)
            {
                Result.Success = false;
                Result.Message = $"{Resource.Credit} {CreditoId} {Resource.NotFound}";
                return Result;
            }

            TipoOperacionConvenioComisiones TypeRecepcionPago = TipoOperacionConvenioComisiones.RecepcionPagoFinanciera;


            Result = ProcessCommissionTransactionsSale(Credito,
                MontoPagoRecibido,
                UserId,
                TypeRecepcionPago);

            if (!Result.Success)
                return Result;

            _UnitOfWork.Commit();
            return Result;
        }

        public ResponseServiceSuccessVM CommissionAgreementMonthlyCharge(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.CargoMensualRentaPlataforma;

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, UserId, TypeOperation);
            return Result;
        }
        public ResponseServiceSuccessVM CommissionAgreementSwap(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoSwap, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.Swap;

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, MontoSwap, UserId, TypeOperation);
            return Result;
        }
        public ResponseServiceSuccessVM CommissionAgreementRefund(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoDevolucion, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.Devolucion;

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, MontoDevolucion, UserId, TypeOperation);
            return Result;
        }
        public ResponseServiceSuccessVM CommissionAgreementCancellation(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoCancelacion, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.Cancelacion;

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, MontoCancelacion, UserId, TypeOperation);
            return Result;
        }
        public ResponseServiceSuccessVM CommissionAgreementFraud(int ConvenioId, int SocioId, int WarehouseId, int CreditoId, decimal MontoFraude, int UserId)
        {
            TipoOperacionConvenioComisiones TypeOperation = TipoOperacionConvenioComisiones.Fraude;

            var Result = ProcessCommissionTransactions(ConvenioId, SocioId, WarehouseId, CreditoId, MontoFraude, UserId, TypeOperation);
            return Result;
        }

        public void ApplyCommissionAgreementMonthlyCharge()
        {
            try
            {
                var Creditos = _CreCreditoRepository
                    .FindBy(x => x.Activo && (x.Estatus == EstatusCredito.ActivoEnTiempo || x.Estatus == EstatusCredito.ActivoRetraso))
                    .ToList();

                if (Creditos == null)
                    return;
                foreach (var Credito in Creditos)
                {
                    if (!Credito.ConvenioId.HasValue || !Credito.SocioId.HasValue)
                        continue; 
                    CommissionAgreementMonthlyCharge(Credito.ConvenioId.Value, Credito.SocioId.Value, Credito.WarehouseId_FK, Credito.Id, 1);

                    continue;
                }
                return;
            }
            catch (Exception ex)
            {
                return;
            }

        }

        public void SendExcelReconcileCommissionsByDay()
        {
            var DataTables = _CreditDataTableService.GetDataTableTransactionsByDay();
            if (DataTables == null)
                return;

            var excelFileName = $"{Resource.Transactions}_{Resource.Daily}_{DateTime.Now.ToString("yyyyMMdd")}.xlsx";

            foreach (var item in DataTables)
            {
                var hojas = item.Worksheet.ToDictionary(
                    w => w.Name,
                    w => ($"{Resource.Transactions} {w.Name} {Resource.Daily}", w.DataTable));


                var fileBytes = Utilities.DataTableToExcel(hojas, true, DateTime.Now.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("es-MX")), item.LogoPath, item.Info, 13, "#92D050");

                using (var stream = new MemoryStream(fileBytes))
                {
                    var attachment = new Attachment(stream, excelFileName);


                    var CC_Comisiones = _CreParametrosRepository.GetSingle(x => x.Nombre == "CC_Comisiones" && x.Categoria == "ParametrosGenerales").Valor;
                    if (CC_Comisiones == null)
                        return;

                    List<string> to = new List<string>();
                    List<string> CC = new List<string>();

                    to = item.Email.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(x => x.Trim())
                                                        .ToList();

                    if (!string.IsNullOrEmpty(CC_Comisiones))
                    {
                        CC = CC_Comisiones.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(x => x.Trim())
                                                        .ToList();
                    }
                    var Email = _NotificationServices.SendCreditServices(to, $"Lista {Resource.Transactions} Diaria {DateTime.Now.ToString("dd/MM/yyyy")}", $"Se adjunta Excel {Resource.Transactions} - Diaria", new List<Attachment> { attachment }, CC);
                }

            }
        }
        #endregion

        #region Privates

        private ResponseServiceSuccessVM ProcessCommissionTransactions(
            int ConvenioId, int SocioId, int WarehouseId, int CreditoId,
            decimal MontoBase, int UserId, TipoOperacionConvenioComisiones TypeOperation)
        {
            ResponseServiceSuccessVM Response = new ResponseServiceSuccessVM();

            try
            {
                var Comisiones = _CreConvenioComisionConfigRepository.FindBy(x => x.TipoOperacion == TypeOperation 
                && x.Cre_ConvenioId_FK == ConvenioId
                && x.Cre_SocioId_FK == SocioId 
                && x.Activo)
                    .ToList();

                if (!Comisiones.Any())
                {
                    Response.Success = true;
                    Response.Message = $"{Resource.NoActiveCommissionsWereFoundForTheTransactionType}: {Utilities.GetDisplayName(TypeOperation)}";
                    return Response;
                }

                var ListComisionTransacciones = Comisiones.Select(Comision =>
                {
                    decimal MontoOperado = (Comision.TipoMonto == TipoMontoConvenioComisiones.Porcentaje)
                        ? MontoBase * (Comision.Monto / 100)
                        : Comision.Monto;

                    CreConvenioComisionTransacciones ComisionTransacciones = new CreConvenioComisionTransacciones();
                    ComisionTransacciones.AddConvenioComisionesTransacciones(ConvenioId, SocioId, WarehouseId, CreditoId, Comision, MontoOperado, UserId);
                    return ComisionTransacciones;
                }).ToList();

                _CreConvenioComisionTransaccionesRepository.AddRange(ListComisionTransacciones);
                _UnitOfWork.Commit();
                Response.Success = true;
            }
            catch (Exception)
            {
                Response.Success = false;
                Response.Message = Resource.AnUnexpectedError;
            }

            return Response;
        }

        private ResponseServiceSuccessVM ProcessCommissionTransactions(
            int ConvenioId, int SocioId, int WarehouseId, int CreditoId,
            int UserId, TipoOperacionConvenioComisiones TypeOperation)
        {
            ResponseServiceSuccessVM Response = new ResponseServiceSuccessVM();

            try
            {
                var Comisiones = _CreConvenioComisionConfigRepository.
                    FindBy(x => x.TipoOperacion == TypeOperation 
                    && x.Cre_ConvenioId_FK == ConvenioId 
                    && x.Cre_SocioId_FK == SocioId
                    && x.Activo)
                    .ToList();

                if (!Comisiones.Any())
                {
                    Response.Success = true;
                    Response.Message = $"{Resource.NoActiveCommissionsWereFoundForTheTransactionType}: {Utilities.GetDisplayName(TypeOperation)}";
                    return Response;
                }

                var ListComisionTransacciones = Comisiones.Select(Comision =>
                {
                    decimal MontoOperado = (Comision.TipoMonto == TipoMontoConvenioComisiones.Porcentaje)
                        ? Comision.Monto
                        : Comision.Monto;

                    CreConvenioComisionTransacciones ComisionTransacciones = new CreConvenioComisionTransacciones();
                    ComisionTransacciones.AddConvenioComisionesTransacciones(ConvenioId, SocioId, WarehouseId, CreditoId, Comision, MontoOperado, UserId);
                    return ComisionTransacciones;
                }).ToList();

                _CreConvenioComisionTransaccionesRepository.AddRange(ListComisionTransacciones);
                _UnitOfWork.Commit();
                Response.Success = true;
            }
            catch (Exception)
            {
                Response.Success = false;
                Response.Message = Resource.AnUnexpectedError;
            }

            return Response;
        }

        private ResponseServiceSuccessVM ProcessCommissionTransactions(
            CreCredito Credito, decimal MontoBase, int UserId, TipoOperacionConvenioComisiones TypeOperation)
        {
            ResponseServiceSuccessVM Response = new ResponseServiceSuccessVM();

            try
            {
                var Comisiones = _CreConvenioComisionConfigRepository.
                    FindBy(x => x.TipoOperacion == TypeOperation 
                    && x.Cre_ConvenioId_FK == Credito.ConvenioId 
                    && x.Cre_SocioId_FK == Credito.SocioId
                    && x.Activo)
                    .ToList();

                if (!Comisiones.Any())
                {
                    Response.Success = false;
                    Response.Message = $"{Resource.NoActiveCommissionsWereFoundForTheTransactionType}: {Utilities.GetDisplayName(TypeOperation)}";
                    return Response;
                }

                var ListComisionTransacciones = Comisiones.Select(Comision =>
                {
                    decimal MontoOperado = (Comision.TipoMonto == TipoMontoConvenioComisiones.Porcentaje)
                        ? MontoBase * (Comision.Monto / 100)
                        : Comision.Monto;

                    CreConvenioComisionTransacciones ComisionTransacciones = new CreConvenioComisionTransacciones();
                    ComisionTransacciones.AddConvenioComisionesTransacciones(Comision, MontoOperado, UserId,Credito);
                    return ComisionTransacciones;
                }).ToList();

                _CreConvenioComisionTransaccionesRepository.AddRange(ListComisionTransacciones);
                //_UnitOfWork.Commit();
                Response.Success = true;
            }
            catch (Exception ex)
            {
                Response.Success = false;
                Response.Message = Resource.AnUnexpectedError;
            }

            return Response;
        }


        private ResponseServiceSuccessVM ProcessCommissionTransactionsSale(
            CreCredito Credito,decimal MontoBase,int UserId, TipoOperacionConvenioComisiones TypeOperation)
        {
            ResponseServiceSuccessVM Response = new ResponseServiceSuccessVM();

            try
            {
                var Comisiones = _CreConvenioComisionConfigRepository.
                    FindBy(x => x.TipoOperacion == TypeOperation 
                    && x.Cre_ConvenioId_FK == Credito.ConvenioId 
                    && x.Cre_SocioId_FK == Credito.SocioId 
                    && x.Activo)
                    .ToList();

                if (!Comisiones.Any())
                {
                    Response.Success = true;
                    Response.Message = $"{Resource.NoActiveCommissionsWereFoundForTheTransactionType}: {Utilities.GetDisplayName(TypeOperation)}";
                    return Response;
                }

                var ListComisionTransacciones = Comisiones.Select(Comision =>
                {
                    decimal MontoOperado = (Comision.TipoMonto == TipoMontoConvenioComisiones.Porcentaje)
                        ? MontoBase * (Comision.Monto / 100)
                        : Comision.Monto;

                    CreConvenioComisionTransacciones ComisionTransacciones = new CreConvenioComisionTransacciones();
                    ComisionTransacciones.AddConvenioComisionesTransacciones(Comision, MontoOperado, UserId,Credito, DataDeviceByCredit(Credito.Id));
                    return ComisionTransacciones;
                }).ToList();

                _CreConvenioComisionTransaccionesRepository.AddRange(ListComisionTransacciones);
                //_UnitOfWork.Commit();
                Response.Success = true;
            }
            catch (Exception ex)
            {
                Response.Success = false;
                Response.Message = Resource.AnUnexpectedError;
            }

            return Response;
        }


        //private ResponseServiceSuccessVM ProcessCommissionTransactionsFull(int CreditoId,int UserId, List<TipoOperacionConvenioComisiones> TypeOperations)
        //{
        //    ResponseServiceSuccessVM Response = new ResponseServiceSuccessVM();

        //    try
        //    {
        //        var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
        //        if (Credito == null)
        //        {
        //            Response.Success = false;
        //            Response.Message = $"{Resource.Credit} {CreditoId} {Resource.NotFound}";
        //            return Response;
        //        }
        //        var Comisiones = _CreConvenioComisionConfigRepository.FindBy(x => TypeOperations.Contains(x.TipoOperacion) && x.Cre_ConvenioId_FK == ConvenioId && x.Activo)
        //            .ToList();

        //        if (!Comisiones.Any())
        //        {
        //            Response.Success = false;
        //            string ListTypes = string.Join(", ", TypeOperations.Select(t => Utilities.GetDisplayName(t)));
        //            Response.Message = $"{Resource.NoActiveCommissionsWereFoundForTheTransactionType}: {ListTypes}";
        //            return Response;
        //        }

        //        var ListComisionTransacciones = Comisiones.Select(Comision =>
        //        {
        //            decimal MontoOperado = (Comision.TipoMonto == TipoMontoConvenioComisiones.Porcentaje)
        //                ? Credito.monto * (Comision.Monto / 100)
        //                : Comision.Monto;

        //            CreConvenioComisionTransacciones ComisionTransacciones = new CreConvenioComisionTransacciones();

        //            if (Comision.TipoOperacion == TipoOperacionConvenioComisiones.MontoVenta || 
        //                Comision.TipoOperacion == TipoOperacionConvenioComisiones.PagoInicial )
        //            {

        //               ComisionTransacciones.AddConvenioComisionesTransacciones(
        //                    Comision,
        //                    MontoOperado,
        //                    UserId,
        //                    Credito,
        //                    DataDeviceByCredit(CreditoId));
        //            }
        //            else
        //            {
        //                ComisionTransacciones.AddConvenioComisionesTransacciones(
        //                    Comision,
        //                    MontoOperado,
        //                    UserId,
        //                    Credito);
        //            }

        //            return ComisionTransacciones;
        //        }).ToList();

        //        _CreConvenioComisionTransaccionesRepository.AddRange(ListComisionTransacciones);
        //        _UnitOfWork.Commit();
        //        Response.Success = true;
        //    }
        //    catch (Exception)
        //    {
        //        Response.Success = false;
        //        Response.Message = Resource.AnUnexpectedError;
        //    }

        //    return Response;
        //}


        #endregion

        #region Privates
        private DataDeviceVM DataDeviceByCredit(int Credit_Id)
        {
            string Marca = null;
            string Modelo = null;
            string IMEI = null;
            try
            {
                var device = _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == Credit_Id && a.Estatus != EstatusDispositivo.Inactivo)
                    .OrderByDescending(a => a.Created_Date)
                    .FirstOrDefault();

                Marca = device.CelMarca;
                Modelo = device.CelModelo;
                if (device != null)
                {
                    IMEI = device.IMEI1.Trim();
                    if (IMEI.Contains(','))
                    {
                        IMEI = IMEI.Split(',')[0].Trim();
                    }
                }

            }
            catch (Exception ex) { return null; }
            return new DataDeviceVM {Marca = Marca, Modelo = Modelo, IMEI = IMEI };
        }
        private string ModeloByCredit(int Credit_Id)
        {
            string result = string.Empty;
            try
            {
                var device = _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == Credit_Id && a.Estatus != EstatusDispositivo.Inactivo)
                    .OrderByDescending(a => a.Created_Date)
                    .FirstOrDefault();

                result = device.CelModelo;
            }
            catch (Exception ex) { }
            return result;
        }
        private ResponseServiceSuccessDecimalVM GetTransactionAmountTypeOfOperation(TipoOperacionConvenioComisiones Type,CreCredito Credito)
        {
            decimal? Monto = null;
            switch (Type)
            {
                // Transaccion de Venta

                case TipoOperacionConvenioComisiones.MontoVenta:
                    Monto = Credito.PrecioOriginalEquipo;
                    break;
                case TipoOperacionConvenioComisiones.PagoInicial:
                    Monto = Credito.MontoPagoInicial;
                    break;
                //case TipoOperacionConvenioComisiones.RecepcionPago:
                //    Monto = Credito.PrecioOriginalEquipo;
                //    break;

                // Transaccion Comisiones

                case TipoOperacionConvenioComisiones.PorVentaEquipo:
                    Monto = Credito.TotalCapital;
                    break;

                default:
                    break;
            }
            if (Monto==null)
                return new ResponseServiceSuccessDecimalVM() { Success = true, Message = $"{Resource.NoValidAmountWasFoundForTheTypeOfOperation}: {Utilities.GetDisplayName(Type)}", Value = 0 };

            return new ResponseServiceSuccessDecimalVM() {Success = true, Message="", Value = Monto.Value };
        }

        #endregion

        #region Public Class
        public class DataDeviceVM
        {
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string IMEI { get; set; }
        }
        #endregion
    }
}
