using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.ViewModels.Credito;
using ITNS.ERP.Services.Notification;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ICreditPOSService
    {
        dtoCapPlazosCredit CalculaPlazos(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0);

        dtoCapPlazosCredit CalculaPlazos(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0, int Semanas = 0, double MontoAPagarPorCliente = 0);

        SA_POSItems CT_POSItemSwap(int SA_POSId_FK);

        List<int> CT_ArticulosParaVenta(int? TemplateCreditoId_FK);

        dtoCapPlazosCredit PlazosParaModeloFinanciera(int CreditoId,
                                                             double ValorCompra = 0,
                                                             double MontoAdicional = 0,
                                                             int CurrentCompanyId = 0,
                                                             int ArticleId = 0,
                                                             int Semanas = 0,
                                                             double MontoAPagarPorCliente = 0);
        dtoCapPlazosCredit PlazosConTemplateCreditoV2Test(int CreditoId = 0,
                                                                 double ValorCompra = 0,
                                                                 double MontoAPagarPorCliente = 0,
                                                                 int TemplateCreditoId_FK = 0,
                                                                 int ArticuloTemplateId_FK = 0,
                                                                 int Semanas = 0);
    }

    public class CreditPOSService : ICreditPOSService
    {
        #region Properties
        protected readonly IUnitOfWork _unitOfWork;
        private readonly ICreditInfoService _CreditInfo;
        private readonly IMultiCandadoService _MultiCandadoService;
        private readonly ISMSMasivosService _SMSMasivosService;
        private readonly ISafeUEMService _SafeUEMService;
        //private readonly ICreditInfoV2Service _CreditInfoV2Service;
        private readonly INotificationServices _NotificationServices;
        //private readonly ICreditPOSHelper _CreditPOSHelper;

        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreArticuloPrecio> _CreArticuloPrecioRepository;
        private readonly IEntityBaseRepository<CreArticuloSocio> _CreArticuloSocioRepository;
        private readonly IEntityBaseRepository<CreTemplateCredito> _CreTemplateCreditoRepository;
        private readonly IEntityBaseRepository<CreEvaluacionHistorico> _CreEvaluacionHistoricoRepository;

        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _WarehouseLotItemRepository;

        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;

        private readonly IEntityBaseRepository<CreArticuloTemplateCredito> _CreArticuloTemplateCreditoRepository;

        #endregion

        #region Constructor

        public CreditPOSService(IUnitOfWork unitOfWork
                              , ICreditInfoService CreditInfo
                              , IMultiCandadoService MultiCandadoService
                              , ISMSMasivosService SMSMasivosService
                              , ISafeUEMService SafeUEMService
                              //, ICreditInfoV2Service CreditInfoV2Service
                              , INotificationServices NotificationServices
                              //, ICreditPOSHelper CreditPOSHelper

                              , IEntityBaseRepository<CreParametros> CreParametrosRepository
                              , IEntityBaseRepository<CreCredito> CreCreditoRepository
                              , IEntityBaseRepository<CreCliente> CreClienteRepository
                              , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
                              , IEntityBaseRepository<ErrorLog> ErrorLogRepository
                              , IEntityBaseRepository<CrePagos> CrePagosRepository
                              , IEntityBaseRepository<CreArticulo> CreArticuloRepository
                              , IEntityBaseRepository<CreArticuloPrecio> CreArticuloPrecioRepository
                              , IEntityBaseRepository<CreArticuloSocio> CreArticuloSocioRepository
                              , IEntityBaseRepository<CreTemplateCredito> CreTemplateCreditoRepository

                              , IEntityBaseRepository<CreEvaluacionHistorico> CreEvaluacionHistoricoRepository

                              , IEntityBaseRepository<SA_POS> SA_POSRepository
                              , IEntityBaseRepository<Article> ArticleRepository
                              , IEntityBaseRepository<Warehouse> WarehouseRepository
                              , IEntityBaseRepository<Warehouse_LotItem> WarehouseLotItemRepository

                              , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository

                              , IEntityBaseRepository<CreArticuloTemplateCredito> CreArticuloTemplateCreditoRepository


            )
        {
            _unitOfWork = unitOfWork;
            _CreditInfo = CreditInfo;
            _MultiCandadoService = MultiCandadoService;
            _SMSMasivosService = SMSMasivosService;
            _SafeUEMService = SafeUEMService;
            //_CreditInfoV2Service = CreditInfoV2Service;
            _NotificationServices = NotificationServices;
            //_CreditPOSHelper = CreditPOSHelper;

            _CreParametrosRepository = CreParametrosRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CrePagosRepository = CrePagosRepository;
            _ErrorLogRepository = ErrorLogRepository;
            _CreArticuloRepository = CreArticuloRepository;

            _CreArticuloPrecioRepository = CreArticuloPrecioRepository;
            _CreArticuloSocioRepository = CreArticuloSocioRepository;
            _CreTemplateCreditoRepository = CreTemplateCreditoRepository;

            _CreEvaluacionHistoricoRepository = CreEvaluacionHistoricoRepository;

            _SA_POSRepository = SA_POSRepository;
            _ArticleRepository = ArticleRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseLotItemRepository = WarehouseLotItemRepository;

            _RetailTypeSaleRepository = RetailTypeSaleRepository;

            _CreArticuloTemplateCreditoRepository = CreArticuloTemplateCreditoRepository;

        }

        #endregion

        #region Actions


        public dtoCapPlazosCredit CalculaPlazos(int IdCredito,
                                                List<int> IdArticle,
                                                int WarehouseId,
                                                decimal MontoTotalC,
                                                decimal EngancheAd = 0,
                                                int CurrentCompanyId = 0)
        {
            dtoCapPlazosCredit result = null;
            if (UsarTemplateCredito())
            {
                result = CalculaPlazosConTemplateCredito(IdCredito, IdArticle, WarehouseId, MontoTotalC, EngancheAd, CurrentCompanyId);
            } else
            {
                result = CalculaPlazosSinTemplateCreditoOriginal(IdCredito, IdArticle, WarehouseId, MontoTotalC, EngancheAd, CurrentCompanyId);
            }
            return result;
        }

        public dtoCapPlazosCredit CalculaPlazos(int IdCredito,
                                                List<int> IdArticle,
                                                int WarehouseId,
                                                decimal MontoTotalC,
                                                decimal EngancheAd = 0,
                                                int CurrentCompanyId = 0,
                                                int Semanas = 0,
                                                double MontoAPagarPorCliente = 0)
        {
            dtoCapPlazosCredit result = null;
            if (UsarTemplateCredito())
            {
                result = CalculaPlazosConTemplateCredito(IdCredito, IdArticle, WarehouseId, MontoTotalC, EngancheAd, CurrentCompanyId, Semanas, MontoAPagarPorCliente);
            }
            else
            {
                result = CalculaPlazosSinTemplateCreditoOriginal(IdCredito, IdArticle, WarehouseId, MontoTotalC, EngancheAd, CurrentCompanyId);
            }
            return result;
        }


        public List<int> CT_ArticulosParaVenta(int? TemplateCreditoId_FK)
        {
            if (TemplateCreditoId_FK == null)
                return _ArticleRepository.All.AsNoTracking().Where(a => a.Active && a.Cat_CreArticuloId_Fk != null).Select(a => a.Id).ToList();

            var ArticulosTemplate = _CreArticuloTemplateCreditoRepository.All.Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK).Select(a => a.ArticuloId_FK).ToList();
            return _ArticleRepository.All.AsNoTracking().Where(a => ArticulosTemplate.Contains(a.Cat_CreArticuloId_Fk.Value) &&  a.Active).Select(a => a.Id).ToList();
        }

        private dtoCapPlazosCredit CalculaPlazosSinTemplateCreditoOriginal(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0)
        {

            decimal MontoTotalCompra = 0;
            List<string> Errores = new List<string>();
            dtoCapPlazosCredit Result = new dtoCapPlazosCredit();
            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito);
            //Parametro nuevo general 
            decimal CreditoMinimoOtorgado = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "CreditoMinimoOtorgado").Value;

            ///Validamos si el cliente esta en el buro interno estatus en buro 01 si esta en buro regresamos 0 
            if (_CreditInfo.ClienteEnBuroInterno(Credito.ClienteId_FK))
                Errores.Add("El cliente existe en el buro de credito");

            ///  validamos si esta disponible o en existencia sino regresamos 0 
            string MensajeError = @"
                    <ol>
                    <li>Revisa que tu usuario POS este asignado a la sucursal donde están realizando la venta(evaluación).</li>
                    <li>Solicita a tu Supervisor que asigne tu usuario POS a la sucursal donde están realizando la venta(evaluación).</li>
                    <ol>
                ";

            var Articulos = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => IdArticle.Contains(s.Id) && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
            if (Articulos.Count() == 0)
                Errores.Add(MensajeError);


            Result.Error = Errores;
            if (Result.Error.Count() == 0)
            {
                MontoTotalCompra = MontoTotalC == 0 ? Articulos.Sum(s => s.Warehouse_Lot.UnitCost) : MontoTotalC;

                //Busqueda de variables para calculos

                decimal PorcentajeDeEnganche = Credito.Enagnche;
                decimal InteresSemanal = ConvierteInteresSemanal(Credito.InteresOrdinarioAnual);// (Credito.InteresOrdinarioAnual / 365) * 7;

                List<int> Plazos = Credito.CrePlazos.Select(s => s.SemanasPlazo).OrderBy(o => o).ToList();
                var Comisiones = Credito.CreComisiones.Sum(s => s.Costo);


                // ***************************************************************************************
                // 2025-08-15
                // El Porcentaje de Enganche debe mantenerse sin cambios una vez que se otorgó el crédito
                // Se deshabilita Búsqueda de Porcentaje de Enganche del artículo en el catálogo de la financiera 
                // ***************************************************************************************

                // ***************************************************************************************
                // 2025-08-20
                // Se reactiva búsqueda de Porcentaje de Enganche en el artículo del catálogo de la financiera
                // ***************************************************************************************

                // Búsqueda de Porcentaje de Enganche en el artículo del catálogo de la financiera
                decimal PorcentajeEngancheArticulo = PorcentajeEngancheArticuloFinanciera(IdArticle[0], CurrentCompanyId);
                if (PorcentajeEngancheArticulo > 0)
                {
                    PorcentajeDeEnganche = PorcentajeEngancheArticulo;
                }

                decimal Enganche = MontoTotalCompra * (PorcentajeDeEnganche / 100);
                decimal EngancheAdicional = 0;
                decimal EngancheTotal = 0;
                decimal MontoPreAutorizado = Credito.MontoPreAutorizado;

                if ((Enganche + EngancheAd) >= MontoTotalCompra)
                {
                    Result.Error.Add("El enganche supera el monto total de la compra");
                    return Result;
                }
                if ((MontoTotalCompra - Enganche - EngancheAd) < CreditoMinimoOtorgado)
                {
                    Result.Error.Add("El monto del credito es menor al minimo");
                    return Result;
                }
                if (((Enganche + EngancheAd) + (decimal)Credito.MontoPreAutorizado) < MontoTotalCompra)
                {
                    EngancheAdicional = MontoTotalCompra - (Enganche + EngancheAd) - (decimal)Credito.MontoPreAutorizado;
                }
                if (((Enganche + EngancheAd) + (decimal)Credito.MontoPreAutorizado) > MontoTotalCompra)
                {
                    MontoPreAutorizado = MontoTotalCompra - (Enganche + EngancheAd);
                }

                EngancheTotal = Enganche + EngancheAd + EngancheAdicional + Comisiones;
                Result.Enganche = Enganche; ;
                Result.MontoPreAutorizado = Credito.MontoPreAutorizado;
                Result.MontoPagoComisiones = Comisiones;
                Result.MontoPagoDiferencial = EngancheAdicional;
                Result.MontoAFinanciar = Math.Round(MontoPreAutorizado, 0, MidpointRounding.AwayFromZero);
                Result.EngancheTotal = Math.Round(EngancheTotal, 0, MidpointRounding.AwayFromZero);
                Result.EngancheAdicional = EngancheAd;
                Result.MontoTotalCompra = MontoTotalC;
                Result.Plazos = new List<dtoCapPlazosSemanas>();
                Result.PorcentajeEnganche = PorcentajeDeEnganche;
                foreach (var p in Plazos)
                {
                    var plazo = Credito.CrePlazos.Where(a => a.SemanasPlazo == p).FirstOrDefault();
                    if (plazo.InteresOrdinarioAnual != null)
                    {
                        InteresSemanal = ConvierteInteresSemanal(plazo.InteresOrdinarioAnual.Value);
                    }
                    var CapitalSemala = Math.Ceiling(MontoPreAutorizado / p);
                    var IntSemanal = Math.Ceiling((decimal)MontoPreAutorizado * (InteresSemanal / 100));
                    var TotalSemanal = Math.Ceiling((decimal)CapitalSemala + IntSemanal);
                    var TotalCredito = (decimal)(TotalSemanal * p);

                    dtoCapPlazosSemanas model = new dtoCapPlazosSemanas();
                    model.SemanasPlazos = p;
                    model.TotalCredito = TotalCredito;
                    model.TotalSemanal = TotalSemanal;
                    model.TotalInteresPlazo = IntSemanal;
                    Result.Plazos.Add(model);
                }
            }
            return Result;

        }

        private dtoCapPlazosCredit CalculaPlazosSinTemplateCredito(int IdCredito,
                                                                   List<int> IdArticle,
                                                                   int WarehouseId,
                                                                   decimal MontoTotalC,
                                                                   decimal EngancheAd = 0,
                                                                   int CurrentCompanyId = 0)
        {

            dtoCapPlazosCredit Result = new dtoCapPlazosCredit();

            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito);

            var variablesProceso = new VariablesProceso
            {
                ClienteId_FK = Credito.ClienteId_FK,
                CurrentCompanyId = CurrentCompanyId,
                Enganche = Credito.Enagnche,
                IdArticle = IdArticle,
                MontoAdicional = EngancheAd,
                MontoMinimoCredito = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "CreditoMinimoOtorgado").Value,
                ValorCompra = MontoTotalC,
                WarehouseId = WarehouseId
            };

            Result.Error = ValidarParametrosProceso(variablesProceso);    

            if (Result.Error.Count == 0)
            {
                var plazos = PlazosSinTemplateCredito(IdCredito, Convert.ToDouble(MontoTotalC), Convert.ToDouble(EngancheAd), CurrentCompanyId, WarehouseId, IdArticle);

                Result.Enganche = Convert.ToDecimal(plazos.MontoPagoEnganche);
                Result.MontoPreAutorizado = Convert.ToDecimal(plazos.MontoPreAutorizado);
                Result.MontoPagoComisiones = Convert.ToDecimal(plazos.MontoPagoComisiones);
                Result.MontoPagoDiferencial = Convert.ToDecimal(plazos.MontoPagoDiferencial);
                Result.MontoAFinanciar = Math.Round(Convert.ToDecimal(plazos.CapitalAFinanciar), 0, MidpointRounding.AwayFromZero);
                Result.EngancheTotal = Math.Round(Convert.ToDecimal(plazos.MontoPagoEnganche), 0, MidpointRounding.AwayFromZero);
                Result.EngancheAdicional = Convert.ToDecimal(plazos.PagoAdicional);
                Result.MontoTotalCompra = MontoTotalC;
                Result.Plazos = new List<dtoCapPlazosSemanas>();
                Result.PorcentajeEnganche = Convert.ToDecimal(plazos.PorcentajeEnganche);


                decimal InteresSemanal = Convert.ToDecimal(plazos.InteresSemanalRounded);
                foreach (var p in plazos.Plazos.OrderBy(o => o.SemanasPlazo).ToList())
                {
                    dtoCapPlazosSemanas model = new dtoCapPlazosSemanas();
                    model.SemanasPlazos = p.SemanasPlazo;
                    model.TotalCredito = Convert.ToDecimal(p.TotalCredito);
                    model.TotalSemanal = Convert.ToDecimal(p.PagoSemanal);
                    model.TotalInteresPlazo =  Convert.ToDecimal(p.Interes);
                    Result.Plazos.Add(model);
                }
            }
            return Result;

        }

        private dtoCapPlazosCredit CalculaPlazosConTemplateCredito(
            int IdCredito,
            List<int> IdArticle,
            int WarehouseId,
            decimal MontoTotalC,
            decimal EngancheAd = 0,
            int CurrentCompanyId = 0,
            int Semanas = 0,
            double MontoAPagarPorCliente = 0)
        {

            dtoCapPlazosCredit Result = new dtoCapPlazosCredit();

            var Credito = _CreCreditoRepository.GetSingle(s => s.Id == IdCredito);

            var variablesProceso = new VariablesProceso
            {
                ClienteId_FK = Credito.ClienteId_FK,
                CurrentCompanyId = CurrentCompanyId,
                Enganche = Credito.Enagnche,
                IdArticle = IdArticle,
                MontoAdicional = EngancheAd,
                MontoMinimoCredito = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "CreditoMinimoOtorgado").Value,
                ValorCompra = MontoTotalC,
                WarehouseId = WarehouseId
            };


            //Result.Error = ValidarParametrosProceso(variablesProceso);
            //if (Result.Error.Count == 0)
            //{
            //    Result = PlazosConTemplateCreditoV2(IdCredito, Convert.ToDouble(MontoTotalC), Convert.ToDouble(EngancheAd), CurrentCompanyId, WarehouseId, IdArticle[0], Semanas, MontoAPagarPorCliente);
            //}

            string Error = VerificarParametrosProceso(variablesProceso);
            if (string.IsNullOrEmpty(Error))
            {
                Result = PlazosConTemplateCreditoV2(IdCredito, Convert.ToDouble(MontoTotalC), Convert.ToDouble(EngancheAd), CurrentCompanyId, WarehouseId, IdArticle[0], Semanas, MontoAPagarPorCliente);
            }
            else
            {
                Result.Error.Add(Error);
            }

            return Result;

        }


        public decimal PorcentajeEngancheArticuloFinanciera(int WHS_WarehouseLotItemId, int CurrentCompanyId)
        {
            // Búsqueda de Porcentaje de Enganche en el artículo del catálogo de la financiera
            decimal PorcentajeEnganche = 0;

            try
            {
                var warehouse_LotItem = _WarehouseLotItemRepository.All.AsNoTracking().Where(a => a.Id == WHS_WarehouseLotItemId
                                                                              && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (warehouse_LotItem != null)
                {
                    var ItemData = _ArticleRepository.All.AsNoTracking().Where(a => a.Code == warehouse_LotItem.ArticleCode && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                    if (ItemData != null)
                    {
                        if (ItemData.Cat_CreArticuloId_Fk != null)
                        {
                            CreArticulo creArticulo = _CreArticuloRepository.All.AsNoTracking().Where(a => a.Id == ItemData.Cat_CreArticuloId_Fk.Value).FirstOrDefault();
                            if (creArticulo != null)
                            {
                                PorcentajeEnganche = creArticulo.PorcentajeEnganche.Value;
                            }
                        }
                    }
                }

            }
            catch { PorcentajeEnganche = 0; }

            return PorcentajeEnganche;
        }

        public decimal ConvierteInteresSemanal(decimal InteresOrdinarioAnual)
        {
            return (InteresOrdinarioAnual / 365) * 7;
        }

        public dtoEstructuraCredito PlazosSinTemplateCredito(int CreditoId, double ValorCompra = 0, double MontoAdicional = 0, int CurrentCompanyId = 0, int WarehouseId = 0, List<int> IdArticle = null)
        {
            try
            {


                //double Plazos = 22;
                //double InteresAnual = 200;
                //double InteresSemanal = ((InteresAnual / 365) * 7) * .01; // 3.835616438
                //double MontoMinimoCredito =  1600; // Convert.ToDouble(CreditoMinimoOtorgado); 
                //double Precio = 4200;
                //double EngancheCredito = 15;
                //double PorcentajeEnganche = (EngancheCredito * .01);
                //double Enganche = 630;
                //double MontoPendientedeCapital = (Precio - Enganche); // 3570
                //double CreditoAutorizado = 5600;
                //double DiferencialTemporal = (MontoPendientedeCapital - CreditoAutorizado);
                //double Diferencial = 0;


                double Plazos = 0;
                double InteresAnual = 0;
                double InteresSemanal = 0;
                double MontoMinimoCredito = 0; // Convert.ToDouble(CreditoMinimoOtorgado); 
                double Precio = 0;
                double EngancheCredito = 0;
                double PorcentajeEnganche = 0;
                double Enganche = 0;
                double MontoPendientedeCapital = 0; // 3570
                double CreditoAutorizado = 0;
                double DiferencialTemporal = 0;
                double Diferencial = 0;

                List<string> Errores = new List<string>();

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {

                    // Interés
                    //InteresAnual = Convert.ToDouble(credito.InteresOrdinarioAnual);
                    //InteresSemanal = ((InteresAnual / 365) * 7) * .01;

                    InteresSemanal = CalculaInteresSemanal(credito.InteresOrdinarioAnual);


                    // PorcentajeEnganche
                    EngancheCredito = Convert.ToDouble(credito.Enagnche);
                    PorcentajeEnganche = (EngancheCredito * .01);

                    Plazos = credito.SemanasPlazo;
                    MontoMinimoCredito = _CreditInfo.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");
                    Precio = ValorCompra;

                    Enganche = (Precio * PorcentajeEnganche);
                    MontoPendientedeCapital = (Precio - Enganche);
                    CreditoAutorizado = Convert.ToDouble(credito.MontoPreAutorizado);
                    DiferencialTemporal = (MontoPendientedeCapital - CreditoAutorizado);


                    List<int> PlazosCredito = credito.CrePlazos.Select(s => s.SemanasPlazo).OrderBy(o => o).ToList();


                    // Si DiferencialTemporal <0,0, DiferencialTemporal
                    if (DiferencialTemporal > 0)
                    {
                        Diferencial = DiferencialTemporal;
                    }
                    double CapitalAFinanciar = 0;

                    // Si DiferencialTemporal>=0,CreditoAutorizado,MontoPendienteCapital
                    if (DiferencialTemporal >= 0)
                    {
                        CapitalAFinanciar = CreditoAutorizado;
                    }
                    else
                    {
                        CapitalAFinanciar = MontoPendientedeCapital;
                    }

                    double Comisiones = Convert.ToDouble(credito.CreComisiones.Sum(s => s.Costo));
                    double MontoMinimoAPagar = Enganche + Diferencial + Comisiones;

                    // Si CalculoMontoMinimo<0,0,CalculoMontoMinimo)
                    if (MontoMinimoAPagar < 0)
                    {
                        MontoMinimoAPagar = 0;
                    }
                    double MontoPagadoPorElCliente = 0;

                    double AdicionalTemporal = (MontoPagadoPorElCliente - MontoMinimoAPagar);

                    double Adicional = 0;
                    if (MontoAdicional > 0)
                    {
                        Adicional = MontoAdicional;
                    }

                    // Si AdicionalTemporal <0, 0, AdicionalTemporal
                    if (AdicionalTemporal > 0)
                    {
                        Adicional = AdicionalTemporal;
                    }

                    double MontoPagoEnganche = Enganche;
                    double MontoPagoDiferencial = Diferencial;
                    double MontoPagoComisiones = Comisiones;
                    double PagoAdicional = Adicional;

                    double MontoCapitalSemanal = (CapitalAFinanciar / Plazos);
                    double MontoInteresSemanal = (CapitalAFinanciar * InteresSemanal);
                    double MontoSemanalidad = (MontoCapitalSemanal + MontoInteresSemanal);
                    double CapitalSemanalRounded = Math.Ceiling(MontoCapitalSemanal);
                    double InteresSemanalRounded = Math.Ceiling(MontoInteresSemanal);
                    double SemanalidadRounded = Math.Ceiling(MontoSemanalidad);

                    double TotalCapitalDelCredito = CapitalSemanalRounded * Plazos;
                    double TotalInteresesDelCredito = InteresSemanalRounded * Plazos;
                    double TotalCredito = TotalCapitalDelCredito + TotalInteresesDelCredito;

                    // Enganche + Monto Pago Diferencial + Pago adicional + Comisiones

                    double MontoPagoInicial = MontoPagoEnganche + MontoPagoDiferencial + PagoAdicional + MontoPagoComisiones;

                    dtoEstructuraCredito result = new dtoEstructuraCredito
                    {
                        MontoPreAutorizado = CreditoAutorizado,
                        MontoTotalCompra = Precio,

                        MontoPagoInicial = MontoPagoInicial,
                        MontoPagoInicialRounded = Math.Round(MontoPagoInicial, 0, MidpointRounding.AwayFromZero),
                        MontoPagoEnganche = MontoPagoEnganche,
                        MontoPagoDiferencial = MontoPagoDiferencial,
                        MontoPagoComisiones = MontoPagoComisiones,
                        PagoAdicional = PagoAdicional,

                        CapitalAFinanciar = CapitalAFinanciar,

                        MontoCapitalSemanal = MontoCapitalSemanal,
                        MontoInteresSemanal = MontoInteresSemanal,
                        MontoSemanalidad = MontoSemanalidad,
                        CapitalSemanalRounded = CapitalSemanalRounded,
                        InteresSemanalRounded = InteresSemanalRounded,
                        SemanalidadRounded = SemanalidadRounded,

                        TotalCapitalDelCredito = TotalCapitalDelCredito,
                        TotalInteresesDelCredito = TotalInteresesDelCredito,
                        TotalCredito = TotalCredito,

                        CapitalAFinanciarRounded = Math.Round(CapitalAFinanciar, 0, MidpointRounding.AwayFromZero),

                    };





                    foreach (var p in PlazosCredito)
                    {

                        var plazo = credito.CrePlazos.Where(a => a.SemanasPlazo == p).FirstOrDefault();
                        if (plazo.InteresOrdinarioAnual != null)
                        {
                            InteresAnual = Convert.ToDouble(plazo.InteresOrdinarioAnual.Value);
                            InteresSemanal = ((InteresAnual / 365) * 7) * .01;

                        }

                        var CapitalSemanal = Math.Ceiling((CapitalAFinanciar / p));
                        var IntSemanal = Math.Ceiling(CapitalAFinanciar * (InteresSemanal));
                        var TotalSemanal = Math.Ceiling(CapitalSemanal + IntSemanal);

                        dtoPlazosCredito model = new dtoPlazosCredito();
                        model.SemanasPlazo = p;
                        model.Capital = CapitalSemanal;
                        model.Interes = IntSemanal;
                        model.PagoSemanal = TotalSemanal;
                        model.TotalCredito = (CapitalSemanal * p) + (IntSemanal * p);
                        result.Plazos.Add(model);
                    }


                    return result;


                }



            }
            catch { }

            return null;
        }

        public dtoEstructuraCredito PlazosConTemplateCredito(int CreditoId, double ValorCompra = 0, double MontoAdicional = 0, int CurrentCompanyId = 0, int WarehouseId = 0)
        {
            try
            {

                var wh = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (wh == null)
                    return null;

                var TemplateCredito = _CreTemplateCreditoRepository.GetSingle(a => a.Id == wh.Cre_TemplateCredito_FK);

                if (TemplateCredito == null)
                    return null;


                //double Plazos = 22;
                //double InteresAnual = 200;
                //double InteresSemanal = ((InteresAnual / 365) * 7) * .01; // 3.835616438
                //double MontoMinimoCredito =  1600; // Convert.ToDouble(CreditoMinimoOtorgado); 
                //double Precio = 4200;
                //double EngancheCredito = 15;
                //double PorcentajeEnganche = (EngancheCredito * .01);
                //double Enganche = 630;
                //double MontoPendientedeCapital = (Precio - Enganche); // 3570
                //double CreditoAutorizado = 5600;
                //double DiferencialTemporal = (MontoPendientedeCapital - CreditoAutorizado);
                //double Diferencial = 0;


                double Plazos = 0;
                //double InteresAnual = 0;
                double InteresSemanal = 0;
                double MontoMinimoCredito = 0; // Convert.ToDouble(CreditoMinimoOtorgado); 
                double Precio = 0;
                double EngancheCredito = 0;
                double PorcentajeEnganche = 0;
                double Enganche = 0;
                double MontoPendientedeCapital = 0; // 3570
                double CreditoAutorizado = 0;
                double DiferencialTemporal = 0;
                double Diferencial = 0;

                List<string> Errores = new List<string>();

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {

                    // Interés
                    //InteresSemanal = CalculaInteresSemanal(TemplateCredito.Interes.Value);
                    InteresSemanal = CalculaInteresSemanal(credito.InteresOrdinarioAnual);

                    // PorcentajeEnganche
                    EngancheCredito = Convert.ToDouble(TemplateCredito.Enganche.Value);
                    PorcentajeEnganche = (EngancheCredito * .01);

                    Plazos = TemplateCredito.PlazosTemplate.Count();

                    MontoMinimoCredito = _CreditInfo.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");
                    Precio = ValorCompra;

                    Enganche = (Precio * PorcentajeEnganche);
                    MontoPendientedeCapital = (Precio - Enganche);
                    CreditoAutorizado = Convert.ToDouble(credito.MontoPreAutorizado);
                    DiferencialTemporal = (MontoPendientedeCapital - CreditoAutorizado);


                    List<int> PlazosCredito = TemplateCredito.PlazosTemplate.Select(a => a.Semanas).OrderBy(b => b).ToList();


                    // Si DiferencialTemporal <0,0, DiferencialTemporal
                    if (DiferencialTemporal > 0)
                    {
                        Diferencial = DiferencialTemporal;
                    }
                    double CapitalAFinanciar = 0;

                    // Si DiferencialTemporal>=0,CreditoAutorizado,MontoPendienteCapital
                    if (DiferencialTemporal >= 0)
                    {
                        CapitalAFinanciar = CreditoAutorizado;
                    }
                    else
                    {
                        CapitalAFinanciar = MontoPendientedeCapital;
                    }

                    double Comisiones = Convert.ToDouble(credito.CreComisiones.Sum(s => s.Costo));
                    double MontoMinimoAPagar = Enganche + Diferencial + Comisiones;

                    // Si CalculoMontoMinimo<0,0,CalculoMontoMinimo)
                    if (MontoMinimoAPagar < 0)
                    {
                        MontoMinimoAPagar = 0;
                    }
                    double MontoPagadoPorElCliente = 0;

                    double AdicionalTemporal = (MontoPagadoPorElCliente - MontoMinimoAPagar);

                    // Si AdicionalTemporal <0, 0, AdicionalTemporal
                    if (AdicionalTemporal < 0)
                    {
                        AdicionalTemporal = 0;
                    }

                    double Adicional = 0;
                    if (MontoAdicional > 0)
                    {
                        Adicional = MontoAdicional;
                    }


                    double MontoPagoEnganche = Enganche;
                    double MontoPagoDiferencial = Diferencial;
                    double MontoPagoComisiones = Comisiones;
                    double PagoAdicional = Adicional;

                    double MontoCapitalSemanal = (CapitalAFinanciar / Plazos);
                    double MontoInteresSemanal = (CapitalAFinanciar * InteresSemanal);
                    double MontoSemanalidad = (MontoCapitalSemanal + MontoInteresSemanal);
                    double CapitalSemanalRounded = Math.Ceiling(MontoCapitalSemanal);
                    double InteresSemanalRounded = Math.Ceiling(MontoInteresSemanal);
                    double SemanalidadRounded = Math.Ceiling(MontoSemanalidad);

                    double TotalCapitalDelCredito = CapitalSemanalRounded * Plazos;
                    double TotalInteresesDelCredito = InteresSemanalRounded * Plazos;
                    double TotalCredito = TotalCapitalDelCredito + TotalInteresesDelCredito;

                    // Enganche + Monto Pago Diferencial + Pago adicional + Comisiones

                    double MontoPagoInicial = MontoPagoEnganche + MontoPagoDiferencial + PagoAdicional + MontoPagoComisiones;

                    dtoEstructuraCredito result = new dtoEstructuraCredito
                    {
                        MontoPreAutorizado = CreditoAutorizado,
                        MontoTotalCompra = Precio,

                        MontoPagoInicial = MontoPagoInicial,
                        MontoPagoInicialRounded = Math.Round(MontoPagoInicial, 0, MidpointRounding.AwayFromZero),
                        MontoPagoEnganche = MontoPagoEnganche,
                        MontoPagoDiferencial = MontoPagoDiferencial,
                        MontoPagoComisiones = MontoPagoComisiones,
                        PagoAdicional = PagoAdicional,

                        CapitalAFinanciar = CapitalAFinanciar,

                        MontoCapitalSemanal = MontoCapitalSemanal,
                        MontoInteresSemanal = MontoInteresSemanal,
                        MontoSemanalidad = MontoSemanalidad,
                        CapitalSemanalRounded = CapitalSemanalRounded,
                        InteresSemanalRounded = InteresSemanalRounded,
                        SemanalidadRounded = SemanalidadRounded,

                        TotalCapitalDelCredito = TotalCapitalDelCredito,
                        TotalInteresesDelCredito = TotalInteresesDelCredito,
                        TotalCredito = TotalCredito,

                        CapitalAFinanciarRounded = Math.Round(CapitalAFinanciar, 0, MidpointRounding.AwayFromZero),

                    };


                    foreach (var p in PlazosCredito)
                    {

                        var plazo = TemplateCredito.PlazosTemplate.Where(a => a.Semanas == p).FirstOrDefault();
                        InteresSemanal = CalculaInteresSemanal(plazo.Interes);

                        var CapitalSemanal = Math.Ceiling((CapitalAFinanciar / p));
                        var IntSemanal = Math.Ceiling(CapitalAFinanciar * (InteresSemanal));
                        var TotalSemanal = Math.Ceiling(CapitalSemanal + IntSemanal);

                        dtoPlazosCredito model = new dtoPlazosCredito();
                        model.SemanasPlazo = p;
                        model.Capital = CapitalSemanal;
                        model.Interes = IntSemanal;
                        model.PagoSemanal = TotalSemanal;
                        model.TotalCredito = (CapitalSemanal * p) + (IntSemanal * p);
                        result.Plazos.Add(model);
                    }


                    return result;


                }



            }
            catch { }

            return null;
        }

        public dtoEstructuraCredito PlazosConTemplateCredito(int CreditoId, double ValorCompra = 0, double MontoAdicional = 0, int CurrentCompanyId = 0, int WarehouseId = 0, int ArticleId = 0)
        {

            // Obtener Plazos, Intereses y Enganches del Modelo referenciado mediante ArticleId

            try
            {

                var wh = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (wh == null)
                    return null;

                var TemplateCredito = _CreTemplateCreditoRepository.GetSingle(a => a.Id == wh.Cre_TemplateCredito_FK);

                if (TemplateCredito == null)
                    return null;

                var Articulo = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => s.Id == ArticleId && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).FirstOrDefault();
                if (Articulo == null)
                    return null;

                if (Articulo.Warehouse_Lot.WarehouseItem.Article.Cat_CreArticuloId_Fk == null)
                    return null;

                var Modelo = Articulo.Warehouse_Lot.WarehouseItem.Article.CreArticulo;
                if (Modelo == null)
                    return null;

                var ArticuloTemplate = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.ArticuloId_FK == Modelo.Id && a.TemplateCreditoId_FK == TemplateCredito.Id).FirstOrDefault();
                if (ArticuloTemplate == null)
                    return null;

                if (ArticuloTemplate.Plazos == null)
                    return null;

                if (ArticuloTemplate.Plazos.Count() == 0)
                    return null;

                double Plazos = 0;
                double InteresSemanal = 0;
                double MontoMinimoCredito = 0; 
                double Precio = 0;
                double EngancheCredito = 0;
                double PorcentajeEnganche = 0;
                double Enganche = 0;
                double MontoPendientedeCapital = 0;
                double CreditoAutorizado = 0;
                double DiferencialTemporal = 0;
                double Diferencial = 0;

                List<string> Errores = new List<string>();

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {


                    Plazos = ArticuloTemplate.Plazos.Count();

                    var PrimerPlazo = ArticuloTemplate.Plazos.FirstOrDefault();

                    // Interés
                    InteresSemanal = CalculaInteresSemanal(PrimerPlazo.Interes);

                    // PorcentajeEnganche
                    EngancheCredito = Convert.ToDouble(PrimerPlazo.Enganche);
                    PorcentajeEnganche = (EngancheCredito * .01);

                    MontoMinimoCredito = _CreditInfo.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");
                    Precio = ValorCompra;

                    Enganche = (Precio * PorcentajeEnganche);
                    MontoPendientedeCapital = (Precio - Enganche);
                    CreditoAutorizado = Convert.ToDouble(credito.MontoPreAutorizado);
                    DiferencialTemporal = (MontoPendientedeCapital - CreditoAutorizado);

                    List<int> PlazosCredito = ArticuloTemplate.Plazos.Select(a => a.Semanas).OrderBy(b => b).ToList();


                    // Si DiferencialTemporal <0,0, DiferencialTemporal
                    if (DiferencialTemporal > 0)
                    {
                        Diferencial = DiferencialTemporal;
                    }
                    double CapitalAFinanciar = 0;

                    // Si DiferencialTemporal>=0,CreditoAutorizado,MontoPendienteCapital
                    if (DiferencialTemporal >= 0)
                    {
                        CapitalAFinanciar = CreditoAutorizado;
                    }
                    else
                    {
                        CapitalAFinanciar = MontoPendientedeCapital;
                    }

                    double Comisiones = Convert.ToDouble(credito.CreComisiones.Sum(s => s.Costo));
                    double MontoMinimoAPagar = Enganche + Diferencial + Comisiones;

                    // Si CalculoMontoMinimo<0,0,CalculoMontoMinimo)
                    if (MontoMinimoAPagar < 0)
                    {
                        MontoMinimoAPagar = 0;
                    }
                    double MontoPagadoPorElCliente = 0;

                    double AdicionalTemporal = (MontoPagadoPorElCliente - MontoMinimoAPagar);

                    double Adicional = 0;
                    if (MontoAdicional > 0)
                    {
                        Adicional = MontoAdicional;
                    }

                    // Si AdicionalTemporal <0, 0, AdicionalTemporal
                    if (AdicionalTemporal > 0)
                    {
                        Adicional = AdicionalTemporal;
                    }

                    double MontoPagoEnganche = Enganche;
                    double MontoPagoDiferencial = Diferencial;
                    double MontoPagoComisiones = Comisiones;
                    double PagoAdicional = Adicional;

                    double MontoCapitalSemanal = (CapitalAFinanciar / Plazos);
                    double MontoInteresSemanal = (CapitalAFinanciar * InteresSemanal);
                    double MontoSemanalidad = (MontoCapitalSemanal + MontoInteresSemanal);
                    double CapitalSemanalRounded = Math.Ceiling(MontoCapitalSemanal);
                    double InteresSemanalRounded = Math.Ceiling(MontoInteresSemanal);
                    double SemanalidadRounded = Math.Ceiling(MontoSemanalidad);

                    double TotalCapitalDelCredito = CapitalSemanalRounded * Plazos;
                    double TotalInteresesDelCredito = InteresSemanalRounded * Plazos;
                    double TotalCredito = TotalCapitalDelCredito + TotalInteresesDelCredito;

                    // Enganche + Monto Pago Diferencial + Pago adicional + Comisiones

                    double MontoPagoInicial = MontoPagoEnganche + MontoPagoDiferencial + PagoAdicional + MontoPagoComisiones;

                    dtoEstructuraCredito result = new dtoEstructuraCredito
                    {
                        MontoPreAutorizado = CreditoAutorizado,
                        MontoTotalCompra = Precio,

                        MontoPagoInicial = MontoPagoInicial,
                        MontoPagoInicialRounded = Math.Round(MontoPagoInicial, 0, MidpointRounding.AwayFromZero),
                        MontoPagoEnganche = MontoPagoEnganche,
                        MontoPagoDiferencial = MontoPagoDiferencial,
                        MontoPagoComisiones = MontoPagoComisiones,
                        PagoAdicional = PagoAdicional,

                        CapitalAFinanciar = CapitalAFinanciar,

                        MontoCapitalSemanal = MontoCapitalSemanal,
                        MontoInteresSemanal = MontoInteresSemanal,
                        MontoSemanalidad = MontoSemanalidad,
                        CapitalSemanalRounded = CapitalSemanalRounded,
                        InteresSemanalRounded = InteresSemanalRounded,
                        SemanalidadRounded = SemanalidadRounded,

                        TotalCapitalDelCredito = TotalCapitalDelCredito,
                        TotalInteresesDelCredito = TotalInteresesDelCredito,
                        TotalCredito = TotalCredito,

                        CapitalAFinanciarRounded = Math.Round(CapitalAFinanciar, 0, MidpointRounding.AwayFromZero),

                    };


                    foreach (var p in PlazosCredito)
                    {

                        var plazo = ArticuloTemplate.Plazos.Where(a => a.Semanas == p).FirstOrDefault();
                        InteresSemanal = CalculaInteresSemanal(plazo.Interes);

                        var CapitalSemanal = Math.Ceiling((CapitalAFinanciar / p));
                        var IntSemanal = Math.Ceiling(CapitalAFinanciar * (InteresSemanal));
                        var TotalSemanal = Math.Ceiling(CapitalSemanal + IntSemanal);

                        dtoPlazosCredito model = new dtoPlazosCredito();
                        model.SemanasPlazo = p;
                        model.Capital = CapitalSemanal;
                        model.Interes = IntSemanal;
                        model.PagoSemanal = TotalSemanal;
                        model.TotalCredito = (CapitalSemanal * p) + (IntSemanal * p);
                        result.Plazos.Add(model);
                    }


                    return result;


                }



            }
            catch { }

            return null;
        }

        public dtoCapPlazosCredit PlazosConTemplateCreditoV2(int CreditoId,
                                                             double ValorCompra = 0,
                                                             double MontoAdicional = 0,
                                                             int CurrentCompanyId = 0,
                                                             int WarehouseId = 0,
                                                             int ArticleId = 0,
                                                             int Semanas = 0,
                                                             double MontoAPagarPorCliente = 0)
        {


            if (ValorCompra <= 0)
                return null;

            dtoCapPlazosCredit Result = new dtoCapPlazosCredit();
            List<dtoCapPlazosCredit> ResultList = new List<dtoCapPlazosCredit>();
            List<dtoCapPlazosSemanas> PlazosSemanales = new List<dtoCapPlazosSemanas>();

            var Credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
            if (Credito == null)
                return null;

            var wh = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (wh == null)
                return null;

            var TemplateCredito = _CreTemplateCreditoRepository.GetSingle(a => a.Id == wh.Cre_TemplateCredito_FK);

            if (TemplateCredito == null)
                return null;

            var Articulo = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => s.Id == ArticleId && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).FirstOrDefault();
            if (Articulo == null)
                return null;

            if (Articulo.Warehouse_Lot.WarehouseItem.Article.Cat_CreArticuloId_Fk == null)
                return null;

            var Modelo = Articulo.Warehouse_Lot.WarehouseItem.Article.CreArticulo;
            if (Modelo == null)
                return null;

            var ArticuloTemplate = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.ArticuloId_FK == Modelo.Id && a.TemplateCreditoId_FK == TemplateCredito.Id).FirstOrDefault();
            if (ArticuloTemplate == null)
                return null;

            if (ArticuloTemplate.Plazos == null)
                return null;

            if (ArticuloTemplate.Plazos.Count() == 0)
                return null;

            // Obtener Plazos, Intereses y Enganches del Modelo referenciado mediante ArticleId

            try
            {

                int PlazoActualIdx = -1;

                List<string> Errores = new List<string>();

                int CantidadPlazos = TemplateCredito.PlazosTemplate.Count();

                decimal CreditoMinimoOtorgado = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "CreditoMinimoOtorgado").Value;
 
                foreach (var PlazoActual in ArticuloTemplate.Plazos)
                {
                    PlazoActualIdx++;


                    decimal MontoTotalCompra = Convert.ToDecimal(ValorCompra);

                    decimal PorcentajeDeEnganche = PlazoActual.Enganche;

                    decimal InteresSemanal = ConvierteInteresSemanal(PlazoActual.Interes);

                    decimal PagoInicial = 0;
                    decimal Enganche = Math.Ceiling(MontoTotalCompra * (PorcentajeDeEnganche / 100));
                    decimal MontoPreAutorizado = Credito.MontoPreAutorizado;

                    // 2026-05-20
                    // Sumar el monto calculado a partir del porcentaje de beneficio del plazo del producto del crédito
                    var PorcentajeBeneficio = PorcentajeBeneficioProducto(Credito);
                    var BeneficioObtenido = Math.Ceiling(Enganche * PorcentajeBeneficio);
                    Enganche += BeneficioObtenido;


                    decimal MontoPendienteCapital = MontoTotalCompra - Enganche;
                    decimal DiferencialTemporal = MontoPendienteCapital - MontoPreAutorizado;
                    decimal Diferencial = DiferencialTemporal < 0 ? 0 : DiferencialTemporal;
                    decimal Comisiones = Credito.CreComisiones.Sum(s => s.Costo);
                    decimal MontoMinimoAPagar = Enganche + Diferencial + Comisiones;
                    decimal AdicionalTemporal = Convert.ToDecimal(MontoAPagarPorCliente) - MontoMinimoAPagar;
                    decimal Adicional = AdicionalTemporal < 0 ? 0 : AdicionalTemporal;

                    decimal CapitalAFinanciar = MontoTotalCompra - Enganche - Diferencial - Adicional;

                    if (CapitalAFinanciar < CreditoMinimoOtorgado)
                    {
                        Result.Error.Add("El monto del crédito es menor al mínimo permitido.");
                        return Result;
                    }

                    PagoInicial = Enganche + Adicional + Diferencial + Comisiones;


                    Result.Enganche = Enganche;
                    Result.MontoPreAutorizado = MontoPreAutorizado;
                    Result.MontoPagoComisiones = Comisiones;
                    Result.MontoPagoDiferencial = Diferencial;
                    Result.MontoAFinanciar = CapitalAFinanciar;
                    Result.EngancheTotal = PagoInicial;
                    Result.EngancheAdicional = Adicional;
                    Result.MontoTotalCompra = Convert.ToDecimal(ValorCompra);
                    Result.Plazos = new List<dtoCapPlazosSemanas>();
                    Result.PorcentajeEnganche = PorcentajeDeEnganche;


                    InteresSemanal = ConvierteInteresSemanal(PlazoActual.Interes);
                    var CapitalSemanal = CapitalAFinanciar / PlazoActual.Semanas;
                    var IntSemanal = (decimal)CapitalAFinanciar * (InteresSemanal / 100);


                    // 2026-05-21
                    // Sumar el monto calculado a partir del porcentaje de interés del plazo del producto del crédito
                    var PorcentajeInteres = PorcentajeInteresProducto(Credito);
                    var InteresObtenido = Math.Ceiling(IntSemanal * PorcentajeInteres);
                    IntSemanal += InteresObtenido;
                    
                    CapitalSemanal = Math.Ceiling(CapitalSemanal);
                    IntSemanal = Math.Ceiling(IntSemanal);

                    var TotalSemanal = (decimal)CapitalSemanal + IntSemanal;
                    var TotalCredito = (decimal)(TotalSemanal * PlazoActual.Semanas);

                    dtoCapPlazosSemanas model = new dtoCapPlazosSemanas();
                    model.SemanasPlazos = PlazoActual.Semanas;
                    model.TotalCredito = TotalCredito;
                    model.TotalSemanal = TotalSemanal;
                    model.TotalInteresPlazo = IntSemanal;

                    model.MontoPreAutorizado = Result.MontoPreAutorizado;
                    model.MontoAFinanciar = Result.MontoAFinanciar;
                    model.Enganche = Result.Enganche;
                    model.EngancheTotal = Result.EngancheTotal;
                    model.EngancheAdicional = Result.EngancheAdicional;
                    model.PagoInicial = Result.EngancheTotal;
                    model.MontoTotalCompra = Result.MontoTotalCompra;

                    model.MontoPagoComisiones = Result.MontoPagoComisiones;
                    model.MontoPagoDiferencial = Result.MontoPagoDiferencial;

                    model.PorcentajeEnganche = PorcentajeDeEnganche;
                    model.InteresOrdinarioAnual = PlazoActual.Interes;

                    if (Semanas == 0)
                    {
                        model.Selected = PlazoActualIdx == 0;
                    } else
                    {
                        model.Selected = Semanas == PlazoActual.Semanas;
                    }

                    ResultList.Add(Result);

                    PlazosSemanales.Add(model);

                }

                var r = ResultList[0];
                r.Plazos = PlazosSemanales;

                return r;

            }
            catch { }

            return null;
        }

        public dtoCapPlazosCredit PlazosParaModeloFinanciera(int CreditoId,
                                                             double ValorCompra = 0,
                                                             double MontoAdicional = 0,
                                                             int CurrentCompanyId = 0,
                                                             int ArticleId = 0,
                                                             int Semanas = 0,
                                                             double MontoAPagarPorCliente = 0)
        {


            if (ValorCompra <= 0)
                return null;

            dtoCapPlazosCredit Result = new dtoCapPlazosCredit();
            List<dtoCapPlazosCredit> ResultList = new List<dtoCapPlazosCredit>();
            List<dtoCapPlazosSemanas> PlazosSemanales = new List<dtoCapPlazosSemanas>();

            var Credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
            if (Credito == null)
                return null;

            try
            {

                int PlazoActualIdx = -1;

                List<string> Errores = new List<string>();

                int CantidadPlazos = Credito.Producto.Plazos.Where(a=>a.Activo).Count();

                decimal CreditoMinimoOtorgado = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "CreditoMinimoOtorgado").Value;

                foreach (var PlazoActual in Credito.Producto.Plazos.Where(a => a.Activo).ToList())
                {
                    PlazoActualIdx++;

                    decimal MontoTotalCompra = Convert.ToDecimal(ValorCompra);

                    decimal PorcentajeDeEnganche = Credito.Producto.Enganche;

                    decimal InteresSemanal = ConvierteInteresSemanal(PlazoActual.InteresOrdinarioAnual.Value);

                    decimal PagoInicial = 0;
                    decimal Enganche = MontoTotalCompra * (PorcentajeDeEnganche / 100);
                    decimal MontoPreAutorizado = Credito.MontoPreAutorizado;

                    decimal MontoPendienteCapital = MontoTotalCompra - Enganche;
                    decimal DiferencialTemporal = MontoPendienteCapital - MontoPreAutorizado;
                    decimal Diferencial = DiferencialTemporal < 0 ? 0 : DiferencialTemporal;
                    decimal Comisiones = Credito.CreComisiones.Sum(s => s.Costo);
                    decimal MontoMinimoAPagar = Enganche + Diferencial + Comisiones;
                    decimal AdicionalTemporal = Convert.ToDecimal(MontoAPagarPorCliente) - MontoMinimoAPagar;
                    decimal Adicional = AdicionalTemporal < 0 ? 0 : AdicionalTemporal;

                    decimal CapitalAFinanciar = MontoTotalCompra - Enganche - Diferencial - Adicional;

                    if (CapitalAFinanciar < CreditoMinimoOtorgado)
                    {
                        Result.Error.Add("El monto del crédito es menor al mínimo permitido.");
                        return Result;
                    }

                    PagoInicial = Enganche + Adicional + Diferencial + Comisiones;


                    Result.Enganche = Enganche;
                    Result.MontoPreAutorizado = MontoPreAutorizado;
                    Result.MontoPagoComisiones = Comisiones;
                    Result.MontoPagoDiferencial = Diferencial;
                    Result.MontoAFinanciar = CapitalAFinanciar;
                    Result.EngancheTotal = PagoInicial;
                    Result.EngancheAdicional = Adicional;
                    Result.MontoTotalCompra = Convert.ToDecimal(ValorCompra);
                    Result.Plazos = new List<dtoCapPlazosSemanas>();
                    Result.PorcentajeEnganche = PorcentajeDeEnganche;


                    InteresSemanal = ConvierteInteresSemanal(PlazoActual.InteresOrdinarioAnual.Value);
                    var CapitalSemanal = CapitalAFinanciar / PlazoActual.SemanasPlazo;
                    var IntSemanal = (decimal)CapitalAFinanciar * (InteresSemanal / 100);

                    CapitalSemanal = Math.Ceiling(CapitalSemanal);
                    IntSemanal = Math.Ceiling(IntSemanal);

                    var TotalSemanal = (decimal)CapitalSemanal + IntSemanal;
                    var TotalCredito = (decimal)(TotalSemanal * PlazoActual.SemanasPlazo);

                    dtoCapPlazosSemanas model = new dtoCapPlazosSemanas();
                    model.SemanasPlazos = PlazoActual.SemanasPlazo;
                    model.TotalCredito = TotalCredito;
                    model.TotalSemanal = TotalSemanal;
                    model.TotalInteresPlazo = IntSemanal;

                    model.MontoPreAutorizado = Result.MontoPreAutorizado;
                    model.MontoAFinanciar = Result.MontoAFinanciar;
                    model.Enganche = Result.Enganche;
                    model.EngancheTotal = Result.EngancheTotal;
                    model.EngancheAdicional = Result.EngancheAdicional;
                    model.PagoInicial = Result.EngancheTotal;
                    model.MontoTotalCompra = Result.MontoTotalCompra;

                    model.MontoPagoComisiones = Result.MontoPagoComisiones;
                    model.MontoPagoDiferencial = Result.MontoPagoDiferencial;

                    model.PorcentajeEnganche = PorcentajeDeEnganche;
                    model.InteresOrdinarioAnual = PlazoActual.InteresOrdinarioAnual.Value;

                    if (Semanas == 0)
                    {
                        model.Selected = PlazoActualIdx == 0;
                    }
                    else
                    {
                        model.Selected = Semanas == PlazoActual.SemanasPlazo;
                    }

                    ResultList.Add(Result);

                    PlazosSemanales.Add(model);

                }

                var r = ResultList[0];
                r.Plazos = PlazosSemanales;

                return r;

            }
            catch { }

            return null;
        }


        public dtoCapPlazosCredit PlazosConTemplateCreditoV2Test(int CreditoId = 0,
                                                                 double ValorCompra = 0,
                                                                 double MontoAPagarPorCliente = 0,
                                                                 int TemplateCreditoId_FK = 0,
                                                                 int ArticuloTemplateId_FK = 0,
                                                                 int Semanas = 0)
        {


            if (ValorCompra <= 0)
                return null;

            dtoCapPlazosCredit Result = new dtoCapPlazosCredit();
            List<dtoCapPlazosCredit> ResultList = new List<dtoCapPlazosCredit>();
            List<dtoCapPlazosSemanas> PlazosSemanales = new List<dtoCapPlazosSemanas>();

            var Credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
            if (Credito == null)
                return null;

            var TemplateCredito = _CreTemplateCreditoRepository.GetSingle(a => a.Id == TemplateCreditoId_FK);

            if (TemplateCredito == null)
                return null;

            var ArticuloTemplate = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.Id == ArticuloTemplateId_FK).FirstOrDefault();
            if (ArticuloTemplate == null)
                return null;

            if (ArticuloTemplate.Plazos == null)
                return null;

            if (ArticuloTemplate.Plazos.Count() == 0)
                return null;

            // Obtener Plazos, Intereses y Enganches del Modelo referenciado mediante ArticleId

            try
            {

                int PlazoActualIdx = -1;

                List<string> Errores = new List<string>();

                int CantidadPlazos = TemplateCredito.PlazosTemplate.Count();

                decimal CreditoMinimoOtorgado = _CreditInfo.ParamValueDecimal("ParametrosGenerales", "CreditoMinimoOtorgado").Value;

                foreach (var PlazoActual in ArticuloTemplate.Plazos)
                {
                    PlazoActualIdx++;


                    decimal MontoTotalCompra = Convert.ToDecimal(ValorCompra);

                    decimal PorcentajeDeEnganche = PlazoActual.Enganche;

                    decimal InteresSemanal = ConvierteInteresSemanal(PlazoActual.Interes);

                    decimal PagoInicial = 0;
                    decimal Enganche = Math.Ceiling(MontoTotalCompra * (PorcentajeDeEnganche / 100));
                    decimal MontoPreAutorizado = Credito.MontoPreAutorizado;

                    decimal MontoPendienteCapital = MontoTotalCompra - Enganche;
                    decimal DiferencialTemporal = MontoPendienteCapital - MontoPreAutorizado;
                    decimal Diferencial = DiferencialTemporal < 0 ? 0 : DiferencialTemporal;
                    decimal Comisiones = Credito.CreComisiones.Sum(s => s.Costo);
                    decimal MontoMinimoAPagar = Enganche + Diferencial + Comisiones;
                    decimal AdicionalTemporal = Convert.ToDecimal(MontoAPagarPorCliente) - MontoMinimoAPagar;
                    decimal Adicional = AdicionalTemporal < 0 ? 0 : AdicionalTemporal;

                    decimal CapitalAFinanciar = MontoTotalCompra - Enganche - Diferencial - Adicional;

                    if (CapitalAFinanciar < CreditoMinimoOtorgado)
                    {
                        Result.Error.Add("El monto del crédito es menor al mínimo permitido.");
                        return Result;
                    }

                    PagoInicial = Enganche + Adicional + Diferencial + Comisiones;


                    Result.Enganche = Enganche;
                    Result.MontoPreAutorizado = MontoPreAutorizado;
                    Result.MontoPagoComisiones = Comisiones;
                    Result.MontoPagoDiferencial = Diferencial;
                    Result.MontoAFinanciar = CapitalAFinanciar;
                    Result.EngancheTotal = PagoInicial;
                    Result.EngancheAdicional = Adicional;
                    Result.MontoTotalCompra = Convert.ToDecimal(ValorCompra);
                    Result.Plazos = new List<dtoCapPlazosSemanas>();
                    Result.PorcentajeEnganche = PorcentajeDeEnganche;


                    InteresSemanal = ConvierteInteresSemanal(PlazoActual.Interes);
                    var CapitalSemanal = CapitalAFinanciar / PlazoActual.Semanas;
                    var IntSemanal = (decimal)CapitalAFinanciar * (InteresSemanal / 100);

                    //CapitalSemanal = Math.Round(CapitalSemanal, 0, MidpointRounding.ToEven);
                    //IntSemanal = Math.Round(IntSemanal, 0, MidpointRounding.ToEven);

                    CapitalSemanal = Math.Ceiling(CapitalSemanal);
                    IntSemanal = Math.Ceiling(IntSemanal);

                    var TotalSemanal = (decimal)CapitalSemanal + IntSemanal;
                    var TotalCredito = (decimal)(TotalSemanal * PlazoActual.Semanas);

                    dtoCapPlazosSemanas model = new dtoCapPlazosSemanas();
                    model.SemanasPlazos = PlazoActual.Semanas;
                    model.TotalCredito = TotalCredito;
                    model.TotalSemanal = TotalSemanal;
                    model.TotalInteresPlazo = IntSemanal;

                    model.MontoPreAutorizado = Result.MontoPreAutorizado;
                    model.MontoAFinanciar = Result.MontoAFinanciar;
                    model.Enganche = Result.Enganche;
                    model.EngancheTotal = Result.EngancheTotal;
                    model.EngancheAdicional = Result.EngancheAdicional;
                    model.PagoInicial = Result.EngancheTotal;
                    model.MontoTotalCompra = Result.MontoTotalCompra;

                    model.MontoPagoComisiones = Result.MontoPagoComisiones;
                    model.MontoPagoDiferencial = Result.MontoPagoDiferencial;

                    model.PorcentajeEnganche = PorcentajeDeEnganche;
                    model.InteresOrdinarioAnual = PlazoActual.Interes;

                    if (Semanas == 0)
                    {
                        model.Selected = PlazoActualIdx == 0;
                    }
                    else
                    {
                        model.Selected = Semanas == PlazoActual.Semanas;
                    }

                    ResultList.Add(Result);

                    PlazosSemanales.Add(model);

                }

                var r = ResultList[0];
                r.Plazos = PlazosSemanales;

                return r;

            }
            catch { }

            return null;
        }

        private decimal PorcentajeBeneficioProducto(CreCredito Credito)
        {
            decimal PorcentajeBeneficio = 0;

            var HistoricoEvaluacion = _CreEvaluacionHistoricoRepository.All.AsNoTracking().Where(a => a.CreditoId_FK == Credito.Id).FirstOrDefault();
            if (HistoricoEvaluacion != null)
            {
                if (HistoricoEvaluacion.RangoAsignado != null)
                {
                    var RangoNombre = "RANGO " + HistoricoEvaluacion.RangoAsignado.ToString().ToUpper();
                    var RangoProducto = Credito.Producto.RangoBuro.Where(a => a.Nombre.ToUpper() == RangoNombre).FirstOrDefault();
                    if (RangoProducto != null)
                    {
                        if (RangoProducto.Profit != null)
                        {
                            decimal Beneficio = RangoProducto.Profit.Value;
                            PorcentajeBeneficio = (Beneficio / Convert.ToDecimal(100));
                        }
                    }
                }
            }
            return PorcentajeBeneficio;
        }

        private decimal PorcentajeInteresProducto(CreCredito Credito)
        {
            decimal PorcentajeInteres = 0;

            var HistoricoEvaluacion = _CreEvaluacionHistoricoRepository.All.AsNoTracking().Where(a => a.CreditoId_FK == Credito.Id).FirstOrDefault();
            if (HistoricoEvaluacion != null)
            {
                if (HistoricoEvaluacion.RangoAsignado != null)
                {
                    var RangoNombre = "RANGO " + HistoricoEvaluacion.RangoAsignado.ToString().ToUpper();
                    var RangoProducto = Credito.Producto.RangoBuro.Where(a => a.Nombre.ToUpper() == RangoNombre).FirstOrDefault();
                    if (RangoProducto != null)
                    {
                        if (RangoProducto.Interest != null)
                        {
                            decimal Interest = RangoProducto.Interest.Value;
                            PorcentajeInteres = (Interest / Convert.ToDecimal(100));
                        }
                    }
                }
            }
            return PorcentajeInteres;
        }

        private List<string> ValidarParametrosProceso(VariablesProceso variablesProceso)
        {

            List<string> Errores = new List<string>();

            int ArticleInventoryId = variablesProceso.IdArticle[0];

            var wh = _WarehouseRepository.GetSingle(a => a.Id == variablesProceso.WarehouseId && a.Cat_CompanyId_FK == variablesProceso.CurrentCompanyId);
            if (wh == null)
            {
                Errores.Add("Sucursal no existe.");
            } else
            {
                var TemplateCredito = _CreTemplateCreditoRepository.GetSingle(a => a.Id == wh.Cre_TemplateCredito_FK);
                if (TemplateCredito == null)
                {
                    Errores.Add("Template no existe.");
                } else
                {
                    var Articulo = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => s.Id == ArticleInventoryId && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == variablesProceso.CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == variablesProceso.WarehouseId).FirstOrDefault();
                    if (Articulo == null)
                    {
                        Errores.Add("El artículo no tiene existencia.");
                    } else
                    {
                        if (Articulo.Warehouse_Lot.WarehouseItem.Article.Cat_CreArticuloId_Fk == null)
                        {
                            Errores.Add("El artículo no tiene asignado un modelo en la financiera.");
                        } else
                        {
                            var Modelo = Articulo.Warehouse_Lot.WarehouseItem.Article.CreArticulo;
                            if (Modelo == null)
                            {
                                Errores.Add("El modelo asignado al artículo no existe en la financiera.");
                            } else
                            {
                                var ArticuloTemplate = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.ArticuloId_FK == Modelo.Id && a.TemplateCreditoId_FK == TemplateCredito.Id).FirstOrDefault();
                                if (ArticuloTemplate == null)
                                {
                                    Errores.Add("El modelo no pertenece al template de crédito asignado a esta sucursal.");
                                } else
                                {
                                    if (ArticuloTemplate.Plazos == null)
                                    {
                                        Errores.Add("El template de crédito no tiene plazos.");
                                    } else
                                    {
                                        if (ArticuloTemplate.Plazos.Count() == 0)
                                        {
                                            Errores.Add("El template de crédito no tiene plazos.");
                                        } else
                                        {
                                            if (_CreditInfo.ClienteEnBuroInterno(variablesProceso.ClienteId_FK))
                                            {
                                                Errores.Add("El cliente existe en el buro de crédito.");
                                            } else
                                            {
                                                ///  validamos si esta disponible o en existencia sino regresamos 0 
                                                string MensajeError = @"
                    <ol>
                    <li>Revisa que tu usuario POS este asignado a la sucursal donde están realizando la venta(evaluación).</li>
                    <li>Solicita a tu Supervisor que asigne tu usuario POS a la sucursal donde están realizando la venta(evaluación).</li>
                    <ol>
                ";
                                                var Articulos = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => variablesProceso.IdArticle.Contains(s.Id) && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == variablesProceso.CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == variablesProceso.WarehouseId).ToList();
                                                if (Articulos.Count() == 0)
                                                {
                                                    Errores.Add(MensajeError);
                                                }

                                            }

                                        }

                                    }

                                }

                            }

                        }

                    }

                }

            }

            return Errores;

        }

        private string VerificarParametrosProceso(VariablesProceso variablesProceso)
        {

            var wh = _WarehouseRepository.GetSingle(a => a.Id == variablesProceso.WarehouseId && a.Cat_CompanyId_FK == variablesProceso.CurrentCompanyId);
            if (wh == null)
                return "Sucursal no existe.";

            var TemplateCredito = _CreTemplateCreditoRepository.GetSingle(a => a.Id == wh.Cre_TemplateCredito_FK);
            if (TemplateCredito == null)
                return "Template no existe.";

            int ArticleInventoryId = variablesProceso.IdArticle[0];
            var Articulo = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => s.Id == ArticleInventoryId && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == variablesProceso.CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == variablesProceso.WarehouseId).FirstOrDefault();
            if (Articulo == null)
                return "El artículo no tiene existencia.";

            if (Articulo.Warehouse_Lot.WarehouseItem.Article.Cat_CreArticuloId_Fk == null)
                return "El artículo no tiene asignado un modelo en la financiera.";

            var Modelo = Articulo.Warehouse_Lot.WarehouseItem.Article.CreArticulo;
            if (Modelo == null)
                return "El modelo asignado al artículo no existe en la financiera.";

            var ArticuloTemplate = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.ArticuloId_FK == Modelo.Id && a.TemplateCreditoId_FK == TemplateCredito.Id).FirstOrDefault();
            if (ArticuloTemplate == null)
                return "El modelo no pertenece al template de crédito asignado a esta sucursal.";

            if (ArticuloTemplate.Plazos == null)
                return "El template de crédito no tiene plazos.";

            if (ArticuloTemplate.Plazos.Count() == 0)
                return "El template de crédito no tiene plazos.";

            if (_CreditInfo.ClienteEnBuroInterno(variablesProceso.ClienteId_FK))
                return "El cliente existe en el buro de crédito.";

            string MensajeError = @"
                    <ol>
                    <li>Revisa que tu usuario POS este asignado a la sucursal donde están realizando la venta(evaluación).</li>
                    <li>Solicita a tu Supervisor que asigne tu usuario POS a la sucursal donde están realizando la venta(evaluación).</li>
                    <ol>
                ";
            var Articulos = _WarehouseLotItemRepository.All.AsNoTracking().Where(s => variablesProceso.IdArticle.Contains(s.Id) && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == variablesProceso.CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == variablesProceso.WarehouseId).ToList();
            if (Articulos.Count() == 0)
                return MensajeError;

            return string.Empty;
        }

        public dtoCreTemplateCredito TemplateCreditoVM(int WarehouseId, int CurrentCompanyId)
        {
            dtoCreTemplateCredito vm = null;
            if (UsarTemplateCredito())
            {
                try
                {
                    var wh = _WarehouseRepository.All.AsNoTracking().Where(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                    if (wh != null)
                    {
                        var template = _CreTemplateCreditoRepository.All.AsNoTracking().Where(a => a.Id == wh.Cre_TemplateCredito_FK && a.CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                        if (template != null)
                        {
                            if (template.Enganche != null)
                            {
                                vm = new dtoCreTemplateCredito(template);
                                if (template.PlazosTemplate != null)
                                {
                                    foreach (var plazo in template.PlazosTemplate)
                                    {
                                        vm.Plazos.Add(new dtoCreTemplatePlazos
                                        {
                                            Enganche = plazo.Enganche,
                                            Interes = plazo.Interes,
                                            Semanas = plazo.Semanas,
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
                catch { vm = null; }
            }
            return vm;

        }

        public bool UsarTemplateCredito()
        {
            bool result = false;
            try
            {
                return _CreditInfo.ParamValueBoolean("Operacion", "UsarTemplateCredito").Value;
            }
            catch { result = false; }
            return result;

        }

        public double CalculaInteresSemanal(decimal InteresAnualOrdinario)
        {
            double InteresAnual = Convert.ToDouble(InteresAnualOrdinario);

            return (((InteresAnual / 365) * 7) * .01);
        }

        public SA_POSItems CT_POSItemSwap(int SA_POSId_FK)
        {
            SA_POSItems item = null;

            var RetailTypeSwap = _RetailTypeSaleRepository.GetSingle(a => a.Code == "SWAP_CT");
            var RetailTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Code == "VTACTOTAL");

            if (RetailTypeSale != null)
            {
                var SA_POS = _SA_POSRepository.FindBy(a => a.Id == SA_POSId_FK && a.RetailTypeSaleId_FK == RetailTypeSale.Id).FirstOrDefault();
                if (SA_POS != null)
                {
                    // Verificar si hay un swap de equipo
                    if (RetailTypeSwap != null)
                    {
                        var SWAP = _SA_POSRepository.FindBy(a => a.SwapOriginPOSId_FK == SA_POSId_FK && a.RetailTypeSaleId_FK == RetailTypeSwap.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (SWAP != null)
                        {
                            item = SWAP.SA_POSItems.FirstOrDefault(); 
                        }
                    }
                }
            }
            return item;
        }

        #endregion


    }

    internal class VariablesProceso
    {
        public int ClienteId_FK { get; set; }
        public List<int> IdArticle { get; set; }
        public decimal Enganche { get; set; }
        public decimal MontoAdicional { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal MontoMinimoCredito { get; set; }
        public int CurrentCompanyId { get; set; }
        public int WarehouseId { get; set; }
    }


}
