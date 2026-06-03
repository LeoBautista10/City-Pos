using BenGribaudoLLC.IEnumerableHelpers.DataReaderAdapter;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.ETL.DatabaseConfig;
using ITNS.ERP.Services.ETL.Services.Cty.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL.Services
{
    public interface ICtyETLServices
    {
        void Creditos();
        void Amortizaciones();
        void Pagos();
        void Dispositivos();
    }
    public class CtyETLServices : ICtyETLServices
    {
        #region Properties
        private readonly IUnitOfWork _unitOfWork;
        public readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        public readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        public readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        public readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;

        #endregion

        #region Constructor

        public CtyETLServices(IUnitOfWork unitOfWork
                            , IEntityBaseRepository<CreCredito> CreCreditoRepository
                            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
                            , IEntityBaseRepository<CrePagos> CrePagosRepository
                            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository)
        {
            _unitOfWork = unitOfWork;
            _CreCreditoRepository = CreCreditoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CrePagosRepository = CrePagosRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
        }
        #endregion

        public void Creditos()
        {
            DateTime fechaProceso = DateTime.Now;
            var creCreditos = _CreCreditoRepository.FindBy(x=>x.Estatus!=EstatusCredito.Caducado)
                                                .ToList()
                                                .Select(x => new CreCreditoVM(x, fechaProceso))
                                                .ToList();

            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("Id", "Id");
                    bulkCopy.ColumnMappings.Add("NombreProducto", "NombreProducto");
                    bulkCopy.ColumnMappings.Add("DescripcionProducto", "DescripcionProducto");
                    bulkCopy.ColumnMappings.Add("MontoMaximoCredito", "MontoMaximoCredito");
                    bulkCopy.ColumnMappings.Add("CalifBuroCredito", "CalifBuroCredito");
                    bulkCopy.ColumnMappings.Add("InteresOrdinarioAnual", "InteresOrdinarioAnual");
                    bulkCopy.ColumnMappings.Add("DiasGracia", "DiasGracia");
                    bulkCopy.ColumnMappings.Add("DiasFraude", "DiasFraude");
                    bulkCopy.ColumnMappings.Add("SemanasPlazo", "SemanasPlazo");
                    bulkCopy.ColumnMappings.Add("Tipo", "Tipo");
                    bulkCopy.ColumnMappings.Add("ReactivacionLinea", "ReactivacionLinea");
                    bulkCopy.ColumnMappings.Add("TotalCredito", "TotalCredito");
                    bulkCopy.ColumnMappings.Add("TotalCapital", "TotalCapital");
                    bulkCopy.ColumnMappings.Add("TotalIntereses", "TotalIntereses");
                    bulkCopy.ColumnMappings.Add("CapitalPagado", "CapitalPagado");
                    bulkCopy.ColumnMappings.Add("InteresPagado", "InteresPagado");
                    bulkCopy.ColumnMappings.Add("PathFotoEntrega", "PathFotoEntrega");
                    bulkCopy.ColumnMappings.Add("MinCalifMin", "MinCalifMin");
                    bulkCopy.ColumnMappings.Add("MinCalifMax", "MinCalifMax");
                    bulkCopy.ColumnMappings.Add("MinCreditoMax", "MinCreditoMax");
                    bulkCopy.ColumnMappings.Add("MedCalifMin", "MedCalifMin");
                    bulkCopy.ColumnMappings.Add("MedCalifMax", "MedCalifMax");
                    bulkCopy.ColumnMappings.Add("MedCreditoMax", "MedCreditoMax");
                    bulkCopy.ColumnMappings.Add("AltoCalifMin", "AltoCalifMin");
                    bulkCopy.ColumnMappings.Add("AltoCalifMax", "AltoCalifMax");
                    bulkCopy.ColumnMappings.Add("AltoCreditoMax", "AltoCreditoMax");
                    bulkCopy.ColumnMappings.Add("Activo", "Activo");
                    bulkCopy.ColumnMappings.Add("ClienteId_FK", "ClienteId_FK");
                    bulkCopy.ColumnMappings.Add("ProductoId_FK", "ProductoId_FK");
                    bulkCopy.ColumnMappings.Add("CompanyId_FK", "CompanyId_FK");
                    bulkCopy.ColumnMappings.Add("WarehouseId_FK", "WarehouseId_FK");
                    bulkCopy.ColumnMappings.Add("VendedorId_FK", "VendedorId_FK");
                    bulkCopy.ColumnMappings.Add("Created_User", "Created_User");
                    bulkCopy.ColumnMappings.Add("Created_Date", "Created_Date");
                    bulkCopy.ColumnMappings.Add("Modified_User", "Modified_User");
                    bulkCopy.ColumnMappings.Add("Modified_Date", "Modified_Date");
                    bulkCopy.ColumnMappings.Add("MontoPreAutorizado", "MontoPreAutorizado");
                    bulkCopy.ColumnMappings.Add("FehaVigenciaPre", "FehaVigenciaPre");
                    bulkCopy.ColumnMappings.Add("stpClabe", "stpClabe");
                    bulkCopy.ColumnMappings.Add("Estatus", "Estatus");
                    bulkCopy.ColumnMappings.Add("TipoCredito", "TipoCredito");
                    bulkCopy.ColumnMappings.Add("Enagnche", "Enagnche");
                    bulkCopy.ColumnMappings.Add("SMSCode", "SMSCode");
                    bulkCopy.ColumnMappings.Add("VigenciaCodigoSMS", "VigenciaCodigoSMS");
                    bulkCopy.ColumnMappings.Add("MontoPagoInicial", "MontoPagoInicial");
                    bulkCopy.ColumnMappings.Add("MontoPagoEnganche", "MontoPagoEnganche");
                    bulkCopy.ColumnMappings.Add("MontoPagoComisiones", "MontoPagoComisiones");
                    bulkCopy.ColumnMappings.Add("MontoPagoDiferencial", "MontoPagoDiferencial");
                    bulkCopy.ColumnMappings.Add("FechaActivacionCredito", "FechaActivacionCredito");
                    bulkCopy.ColumnMappings.Add("CirculoCreditoId_FK", "CirculoCreditoId_FK");
                    bulkCopy.ColumnMappings.Add("SA_POSId_FK", "SA_POSId_FK");
                    bulkCopy.ColumnMappings.Add("CalifiCirculoCredito", "CalifiCirculoCredito");
                    bulkCopy.ColumnMappings.Add("CalifBuro", "CalifBuro");
                    bulkCopy.ColumnMappings.Add("PagoAdicional", "PagoAdicional");
                    bulkCopy.ColumnMappings.Add("ModoOperacion", "ModoOperacion");
                    bulkCopy.ColumnMappings.Add("PrecioOriginalEquipo", "PrecioOriginalEquipo");
                    bulkCopy.ColumnMappings.Add("RetailTypeSaleId_FK", "RetailTypeSaleId_FK");
                    bulkCopy.ColumnMappings.Add("ClubPagoReferencia", "ClubPagoReferencia");
                    bulkCopy.ColumnMappings.Add("MontoPagoAutorizado", "MontoPagoAutorizado");
                    bulkCopy.ColumnMappings.Add("VigenciaMontoPagoAutorizado", "VigenciaMontoPagoAutorizado");
                    bulkCopy.ColumnMappings.Add("Warehouse_Name", "Warehouse_Name");
                    bulkCopy.ColumnMappings.Add("FechaProceso", "FechaProceso");

                    bulkCopy.DestinationTableName = "dbo.Tb_Cre_Credito";
                    var reader = creCreditos.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }
        }

        public void Amortizaciones()
        {
            DateTime fechaProceso = DateTime.Now;
            var creAmortizaciones = _CreAmortizacionRepository.All
                                                           .ToList()
                                                           .Select(x => new CreAmortizacionVM(x, fechaProceso))
                                                           .ToList();

            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("Id", "Id");
                    bulkCopy.ColumnMappings.Add("FechaVencim", "FechaVencim");
                    bulkCopy.ColumnMappings.Add("MontoTotal", "MontoTotal");
                    bulkCopy.ColumnMappings.Add("Capital", "Capital");
                    bulkCopy.ColumnMappings.Add("Intereses", "Intereses");
                    bulkCopy.ColumnMappings.Add("Activo", "Activo");
                    bulkCopy.ColumnMappings.Add("FechaPago", "FechaPago");
                    bulkCopy.ColumnMappings.Add("CreditoId_FK", "CreditoId_FK");
                    bulkCopy.ColumnMappings.Add("Created_User", "Created_User");
                    bulkCopy.ColumnMappings.Add("Created_Date", "Created_Date");
                    bulkCopy.ColumnMappings.Add("Modified_User", "Modified_User");
                    bulkCopy.ColumnMappings.Add("Modified_Date", "Modified_Date");
                    bulkCopy.ColumnMappings.Add("SaldoPendienteCapital", "SaldoPendienteCapital");
                    bulkCopy.ColumnMappings.Add("SaldoPendienteIntereses", "SaldoPendienteIntereses");
                    bulkCopy.ColumnMappings.Add("FechaVencimientoOriginal", "FechaVencimientoOriginal");
                    bulkCopy.ColumnMappings.Add("Idx", "Idx");
                    bulkCopy.ColumnMappings.Add("FechaProceso", "FechaProceso");



                    bulkCopy.DestinationTableName = "dbo.Tb_Cre_Amortizacion";
                    var reader = creAmortizaciones.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();




            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }
        }

        public void Pagos()
        {
            DateTime fechaProceso = DateTime.Now;
            var crePagos = _CrePagosRepository.All
                                              .ToList()
                                              .Select(x => new CrePagosVM(x, fechaProceso))
                                              .ToList();

            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("Id", "Id");
                    bulkCopy.ColumnMappings.Add("FechaPago", "FechaPago");
                    bulkCopy.ColumnMappings.Add("MontoPago", "MontoPago");
                    bulkCopy.ColumnMappings.Add("CanalPago", "CanalPago");
                    bulkCopy.ColumnMappings.Add("CreditoId_FK", "CreditoId_FK");
                    bulkCopy.ColumnMappings.Add("Created_User", "Created_User");
                    bulkCopy.ColumnMappings.Add("Created_Date", "Created_Date");
                    bulkCopy.ColumnMappings.Add("Modified_User", "Modified_User");
                    bulkCopy.ColumnMappings.Add("Modified_Date", "Modified_Date");
                    bulkCopy.ColumnMappings.Add("FechaProceso", "FechaProceso");

                    bulkCopy.DestinationTableName = "dbo.Tb_Cre_Pagos";
                    var reader = crePagos.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }
        }

        public void Dispositivos()
        {
            DateTime fechaProceso = DateTime.Now;
            var creDispositivos = _CreDispositivoRepository.All
                                                .ToList()
                                                .Select(x => new CreDispositivoVM(x, fechaProceso))
                                                .ToList();

            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("Id", "Id");
                    bulkCopy.ColumnMappings.Add("InventarioId_FK", "InventarioId_FK");
                    bulkCopy.ColumnMappings.Add("Propiedad", "Propiedad");
                    bulkCopy.ColumnMappings.Add("Estatus", "Estatus");
                    bulkCopy.ColumnMappings.Add("EstatusBloqueo", "EstatusBloqueo");
                    bulkCopy.ColumnMappings.Add("TipoCel", "TipoCel");
                    bulkCopy.ColumnMappings.Add("IMEI1", "IMEI1");
                    bulkCopy.ColumnMappings.Add("IMEI2", "IMEI2");
                    bulkCopy.ColumnMappings.Add("NumSerie", "NumSerie");
                    bulkCopy.ColumnMappings.Add("CelMarca", "CelMarca");
                    bulkCopy.ColumnMappings.Add("CelModelo", "CelModelo");
                    bulkCopy.ColumnMappings.Add("CelColor", "CelColor");
                    bulkCopy.ColumnMappings.Add("CelCapacidad", "CelCapacidad");
                    bulkCopy.ColumnMappings.Add("CostoOriginal", "CostoOriginal");
                    bulkCopy.ColumnMappings.Add("PrecioOriginal", "PrecioOriginal");
                    bulkCopy.ColumnMappings.Add("CreditoId_FK", "CreditoId_FK");
                    bulkCopy.ColumnMappings.Add("Created_User", "Created_User");
                    bulkCopy.ColumnMappings.Add("Created_Date", "Created_Date");
                    bulkCopy.ColumnMappings.Add("Modified_User", "Modified_User");
                    bulkCopy.ColumnMappings.Add("Modified_Date", "Modified_Date");
                    bulkCopy.ColumnMappings.Add("PrecioLista", "PrecioLista");
                    bulkCopy.ColumnMappings.Add("DescripcionPOS", "DescripcionPOS");
                    bulkCopy.ColumnMappings.Add("CandadoId_FK", "CandadoId_FK");
                    bulkCopy.ColumnMappings.Add("CelPantalla", "CelPantalla");
                    bulkCopy.ColumnMappings.Add("CelRAM", "CelRAM");
                    bulkCopy.ColumnMappings.Add("CelCamaraFrontal", "CelCamaraFrontal");
                    bulkCopy.ColumnMappings.Add("CelCamaraTrasera", "CelCamaraTrasera");
                    bulkCopy.ColumnMappings.Add("CelSistemaOperativo", "CelSistemaOperativo");
                    bulkCopy.ColumnMappings.Add("CelProcesador", "CelProcesador");
                    bulkCopy.ColumnMappings.Add("CelRed", "CelRed");
                    bulkCopy.ColumnMappings.Add("CelBateria", "CelBateria");
                    bulkCopy.ColumnMappings.Add("CelHuella", "CelHuella");
                    bulkCopy.ColumnMappings.Add("CelArticulo", "CelArticulo");

                    bulkCopy.ColumnMappings.Add("FechaProceso", "FechaProceso");

                    bulkCopy.DestinationTableName = "dbo.Tb_Cre_Dispositivo";
                    var reader = creDispositivos.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }
        }


    }
}
