using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.ViewModels.CreditInfo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Info
{
    public interface ICreditInfoService
    {
        string GetError();
        int IdVentaAsociada(int CreditoId);
        SA_POS CreditoAsociado(int SA_POS_Id);
        string IMEIBySale(int SA_POS_Id);
        string IMEIByCredit(int Credit_Id);
        string IMEIByCURP(string CURP);
        bool PuedeCancelarse(int CreditoId);
        bool PuedeDevolverse(int CreditoId);
        bool PuedeCambiarse(int CreditoId);
        decimal SaldoPendiente(int CreditoId);
        DateTime? FechaMaximaCancelacion(int CreditoId);
        DateTime? FechaMaximaDevolucion(int CreditoId);
        string TextoEstatusCredito(int CreditoId);
        CreFoliosAutorizacion FolioAutorizacion(int CreditoId);
        DateTime? FechaActivacion(int CreditoId);
        decimal TotalPagado(int CreditoId);
        bool IMEIValido(string IMEI, int CreditoId);
        decimal MontoPagadoDiaActual(int CreditoId);
        decimal MaxMontoPago (int CreditoId);
        bool CantidadMaximoPagoExcedida(int CreditoId);
        int CreditoIdPorVentaId(int SA_POS_Id);
        string DescripcionEquipoCredito(int CreditoId);
        bool ClienteEnBuroInterno(int ClienteId);
        CreditoPreautorizado CreditoPreAutorizadoId(int ClienteId);
        List<int> FiltroPorStatus(string EstatusCredito);
        List<int> FiltroPorStatus(int[] EstatusCredito);
        CreAmortizacion SiguienteAmortizacionPendiente(int CreditoId);
        decimal MontoPendientePago(int CreditoId);
        bool FoliosAutorizacionPendientes(int SucursalId);
        string DescripcionEquipoCredito(int CreditoId, bool FromSwap = false);
        EquipoCredito EquipoCredito(int CreditoId, bool FromSwap = false);
        CreditoPreautorizado CreditoPreAutorizado(string CURP, string Phone, int CreditoId);
        bool VerificarSiIMEIYaEstaAsignado(string IMEI);
        User GetUser(int UserId);
        bool CreditoPagoHoy(int CreditoId);
        //Numero aleatorio entre 0 y 100, para elegir de donde se obtendrá el score para otorgación de crédito
        // (Circulo Credito(Numero<50), Modelias(Numero>=50))
        int GetRandomNumber();

        // Parámetros

        string CustomerFolder(int CompanyId, int CustomerId);
        string CustomerPersonalProofFolder(int CompanyId, int CustomerId);
        string CustomerPersonalProofOfAddressFolder(int CompanyId, int CustomerId);
        string AdvertisingFolder(int CompanyId);
        string CreditCancelFolder(int CompanyId, int CreditId);
        string CreditPayDayChangeFolder(int CompanyId, int CreditId);
        string CreditReturnFolder(int CompanyId, int CreditId);
        string CreditSwapFolder(int CompanyId, int CreditId);
        string ValorParametro(string Category, string Name);
        string ParamValueString(string Category, string Name);
        int ParamValueInteger(string Category, string Name);
        decimal? ParamValueDecimal(string Category, string Name);
        DateTime? ParamValueDateTime(string Category, string Name);
        bool? ParamValueBoolean(string Category, string Name);

        // Plazos

        EstructuraCreditoVM VerificarPlazos(int CreditoId, double ValorCompra = 0, double MontoAdicional = 0);

        // Grupos de equipos permitidos para venta a crédito
        List<string> GruposVenta();

    }

    public class CreditInfoService : ICreditInfoService
    {

        private static readonly Random _random = new Random();

        #region public

        public int GetRandomNumber()
        {
            return _random.Next(0, 101);
        }

        public User GetUser(int UserId)
        {
            User result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var user = _context.User.FirstOrDefault(a => a.Id == UserId);
                    if (user != null)
                    {
                        result = user;
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public bool VerificarSiIMEIYaEstaAsignado(string IMEI)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var dispositivo = _context.CreDispositivo.Where(a => a.IMEI1.Contains(IMEI) && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
                    if (dispositivo != null)
                    {
                        var credito = _context.CreCredito.Where(a => a.Id == dispositivo.CreditoId_FK && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso)).FirstOrDefault();
                        if (credito != null)
                        {
                            result = true;
                        }
                    }
                }
            }
            catch { }
            return result;
        }

        public CreditoPreautorizado CreditoPreAutorizado(string CURP, string Phone, int CreditoId)
        {
            CreditoPreautorizado result = null;
            try
            {
                CreCredito credito = null;
                using (ERPContext _context = new ERPContext())
                {
                    if (CreditoId > 0)
                    {
                        credito = _context.CreCredito.AsNoTracking().OrderByDescending(a => a.Created_Date).Where(a => a.Id == CreditoId && a.Estatus == EstatusCredito.PreAutorizado).FirstOrDefault();
                    }
                    if (!string.IsNullOrEmpty(CURP))
                    {
                        credito = _context.CreCredito.AsNoTracking().OrderByDescending(a=>a.Created_Date).Where(a => a.Estatus == EstatusCredito.PreAutorizado && a.Cliente.CURP == CURP).FirstOrDefault();
                    }
                    if (!string.IsNullOrEmpty(Phone))
                    {
                        credito = _context.CreCredito.AsNoTracking().OrderByDescending(a => a.Created_Date).Where(a => a.Estatus == EstatusCredito.PreAutorizado && a.Cliente.Telefono == Phone).FirstOrDefault();
                    }
                    if (credito != null)
                    {
                        result = new CreditoPreautorizado
                        {
                            ClienteId = credito.ClienteId_FK,
                            CreditoId = credito.Id,
                            MontoPreautorizado = credito.MontoPreAutorizado,
                            ProductoCreditoNombre = credito.DescripcionProducto,
                            SucursalNombre = credito.Warehouse.Name,
                            SucursalId = credito.WarehouseId_FK,
                            ClienteNombreCompleto = credito.Cliente.NombreCompleto,
                            OrigenCredito = credito.OrigenCredito.ToString()

                        };
                    }
                }
            }
            catch { }
            return result;
        }

        public EquipoCredito EquipoCredito(int CreditoId, bool FromSwap = false)
        {
            EquipoCredito result = null;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        var SA_POS = credito.SA_POS;
                        if (SA_POS != null)
                        {
                            int idx = 0;
                            SA_POSItems item = null;
                            if (FromSwap && SA_POS.SwapOriginPOSId_FK != null)
                            {
                                int SwapOriginPOSId_FK = Convert.ToInt32(SA_POS.SwapOriginPOSId_FK);
                                SA_POS = _context.SA_POS.Where(a => a.Id == SwapOriginPOSId_FK).FirstOrDefault();
                            }
                            if (SA_POS != null)
                            {
                                item = SA_POS.SA_POSItems.ElementAt(idx);
                                if (item != null)
                                {
                                    var itemLot = item.SA_POSItemsLot.ElementAt(idx);
                                    if (itemLot != null)
                                    {

                                        //public string Color { get; set; } // Classification_1
                                        //public string Modelo { get; set; } // Classification_2
                                        //public string Pantalla { get; set; } // Classification_3
                                        //public string RAM { get; set; } // Classification_4
                                        //public string ROM { get; set; } // Classification_5
                                        //public string CamaraFrontal { get; set; } // Classification_6
                                        //public string CamaraTrasera { get; set; } // Classification_7
                                        //public string SistemaOperativo { get; set; } // Classification_8
                                        //public string Procesador { get; set; } // Classification_9
                                        //public string Red { get; set; } // Classification_10
                                        //public string Bateria { get; set; } // Classification_11
                                        //public string Huella { get; set; } // Classification_12


                                        var Marca = _context.Brand.FirstOrDefault(a => a.Cat_CompanyId_FK == credito.CompanyId_FK && a.Id == itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK);
                                        result = new EquipoCredito
                                        {
                                            Cat_Brand_Name = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name,
                                            Code = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code,
                                            Classification_2 = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_2?.Name,
                                            Description = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.GetFullName_POS,
                                            Name = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name,
                                            NoSerie = itemLot.Warehouse_LotItem.NoSerie,

                                            Marca = Marca == null ? itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name : Marca.Name,
                                            Color = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_1?.Name,
                                            Modelo = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name,
                                            Pantalla = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_3?.Name,
                                            RAM = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_4?.Name,
                                            ROM = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name,
                                            CamaraFrontal = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_6?.Name,
                                            CamaraTrasera = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_7?.Name,
                                            SistemaOperativo = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8?.Name,
                                            Procesador = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_9?.Name,
                                            Red = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_10?.Name,
                                            Bateria = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_11?.Name,
                                            Huella = itemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_12?.Name,
                                        };
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch(Exception ex) { result = null; }

            return result;
        }

        public string DescripcionEquipoCredito(int CreditoId, bool FromSwap = false)
        {
            string result = null;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        var SA_POS = credito.SA_POS;
                        if (SA_POS != null)
                        {
                            int idx = 0;
                            SA_POSItems item = null;
                            if (FromSwap && SA_POS.SwapOriginPOSId_FK != null)
                            {
                                int SwapOriginPOSId_FK = Convert.ToInt32(SA_POS.SwapOriginPOSId_FK);
                                SA_POS = _context.SA_POS.Where(a => a.Id == SwapOriginPOSId_FK).FirstOrDefault();
                            }
                            if (SA_POS != null)
                            {
                                item = SA_POS.SA_POSItems.ElementAt(idx);
                                if (item != null)
                                {
                                    var itemLot = item.SA_POSItemsLot.ElementAt(idx);
                                    if (itemLot != null)
                                    {
                                        result = itemLot.Warehouse_LotItem.ArticleFullName;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { result = null; }

            return result;
        }

        public CreditoPreautorizado CreditoPreAutorizadoId(int ClienteId) {
            CreditoPreautorizado result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.ClienteId_FK == ClienteId && a.Estatus == EstatusCredito.PreAutorizado).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    if (credito != null)
                    {
                        result = new CreditoPreautorizado
                        {
                            ClienteId = credito.ClienteId_FK,
                            CreditoId = credito.Id,
                            MontoPreautorizado = credito.MontoPreAutorizado,
                            ProductoCreditoNombre = credito.DescripcionProducto,
                            SucursalNombre = credito.Warehouse.Name,
                            SucursalId = credito.WarehouseId_FK
                        };
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public SA_POS CreditoAsociado(int SA_POS_Id)
        {
            SA_POS result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    result = _context.SA_POS.Where(a => a.Id == SA_POS_Id).FirstOrDefault();
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public int IdVentaAsociada(int CreditoId)
        {
            int result = 0;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var SA_POS_Credito = _context.CreSAPOSCredito.Where(a => a.CreditoId== CreditoId).FirstOrDefault();
                    if (SA_POS_Credito != null)
                    {
                        result = SA_POS_Credito.SA_POSId;
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = 0; }
            return result;
        }

        public int CreditoIdPorVentaId(int SA_POS_Id)
        {
            int result = 0;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var SA_POS = _context.SA_POS.Where(a => a.Id == SA_POS_Id).FirstOrDefault();
                    if (SA_POS != null)
                    {
                        CreCredito credito = null;
                        if (SA_POS.SwapOriginPOSId_FK == null) {
                            credito = _context.CreCredito.Where(a => a.SA_POSId_FK == SA_POS_Id).FirstOrDefault();
                        }
                        else
                        {
                            int SwapOriginPOSId_FK = Convert.ToInt32(SA_POS.SwapOriginPOSId_FK);
                            var rel = _context.CreSAPOSCredito.Where(a => a.SA_POSId == SwapOriginPOSId_FK).FirstOrDefault();
                            if (rel != null)
                            {
                                credito = _context.CreCredito.Where(a => a.Id == rel.CreditoId).FirstOrDefault();
                            }
                        }
                        if (credito != null)
                        {
                            result = credito.Id;
                        }
                    }

                }
            }
            catch (Exception ex) { _error = ex.Message; result = 0; }
            return result;
        }

        public bool IMEIValido(string IMEI, int CreditoId)
        {
            try
            {
                return IMEIByCredit(CreditoId).Trim().Contains(IMEI.Trim());
            }
            catch (Exception ex) { _error = ex.Message; }
            return false;
        } 

        public string IMEIByCredit(int Credit_Id)
        {
            string result = string.Empty;
            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    var device = _context.CreDispositivo.Where(a => a.CreditoId_FK == Credit_Id && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
                    if (device!= null)
                    {
                        result = device.IMEI1.Trim();
                        if (result.Contains(','))
                        {
                            result = result.Split(',')[0].Trim();
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = string.Empty; }
            return result;
        }

        public string DescripcionEquipoCredito(int Credit_Id)
        {
            string result = string.Empty;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == Credit_Id).FirstOrDefault();
                    if (credito != null)
                    {
                        var SA_POS = credito.SA_POS;
                        if (SA_POS != null)
                        {
                            var item = SA_POS.SA_POSItems.FirstOrDefault();
                            if (item != null)
                            {
                                var itemLot = item.SA_POSItemsLot.FirstOrDefault();
                                if (itemLot != null)
                                {
                                    result = itemLot.Warehouse_LotItem.ArticleFullName;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = string.Empty; }
            return result;
        }

        public string PropiedadesArticulo(int Credit_Id)
        {
            string result = string.Empty;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == Credit_Id).FirstOrDefault();
                    if (credito != null)
                    {
                        var SA_POS = credito.SA_POS;
                        if (SA_POS != null)
                        {
                            var item = SA_POS.SA_POSItems.FirstOrDefault();
                            if (item != null)
                            {
                                var itemLot = item.SA_POSItemsLot.FirstOrDefault();
                                if (itemLot != null)
                                {
                                    result = itemLot.Warehouse_LotItem.ArticleFullName;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = string.Empty; }
            return result;
        }

        public string IMEIByCURP(string CURP)
        {
            string result = string.Empty;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var cliente = _context.CreCliente.Where(a => a.CURP == CURP).FirstOrDefault();
                    if (cliente != null)
                    {
                        var credito = _context.CreCredito.Where(a => a.ClienteId_FK == cliente.Id).OrderByDescending(a => a.FechaActivacionCredito != null).FirstOrDefault();
                        if (credito != null)
                        {
                            result = IMEIByCredit(credito.Id);
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = string.Empty; }
            return result;
        }

        public string IMEIBySale(int SA_POS_Id)
        {
            string result = string.Empty;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.SA_POSId_FK == SA_POS_Id).FirstOrDefault();
                    if (credito != null)
                    {
                        result = IMEIByCredit(credito.Id);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = string.Empty; }
            return result;
        }

        public DateTime? FechaMaximaCancelacion(int CreditoId)
        {
            DateTime? result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        result = _fechaMaximaCancelacion(credito);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public DateTime? FechaMaximaDevolucion(int CreditoId)
        {
            DateTime? result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        result = _fechaMaximaDevolucion(credito);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public bool PuedeCancelarse(int CreditoId)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId && a.Activo && (a.Estatus == EstatusCredito.PreAutorizado || a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso)).FirstOrDefault();
                    if (credito != null)
                    {
                        if (credito.FechaActivacionCredito == null)
                        {
                            result = true;
                        } else
                        {
                            DateTime? dt = _fechaMaximaCancelacion(credito);
                            if (dt != null)
                            {
                                result = DateTime.Now > dt ? false : true;
                            }
                            var folio = _folioAutorizacion(credito.Id);
                            if (folio != null)
                            {
                                if (folio.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente || folio.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                                {
                                    result = false;
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; result = false; }
            return result;
        }

        public bool PuedeDevolverse(int CreditoId)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId && a.Activo && (a.Estatus == EstatusCredito.PreAutorizado || a.Estatus ==  EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso)).FirstOrDefault();
                    if (credito != null)
                    {
                        if (credito.FechaActivacionCredito == null)
                        {
                            result = true;
                        } else
                        {
                            DateTime? dt = _fechaMaximaDevolucion(credito);
                            if (dt != null)
                            {
                                result = DateTime.Now > dt ? false : true;
                            }
                            var folio = _folioAutorizacion(credito.Id);
                            if (folio != null)
                            {
                                if (folio.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente || folio.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                                {
                                    result = false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = false; }
            return result;
        }

        public bool PuedeCambiarse(int CreditoId)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId && a.Activo && a.Estatus == EstatusCredito.ActivoEnTiempo).FirstOrDefault();
                    if (credito != null)
                    {
                        DateTime? dt = _fechaMaximaCambioEquipo(credito);
                        if (dt != null)
                        {
                            result = DateTime.Now > dt ? false : true;
                        }
                        var folio = _folioAutorizacion(credito.Id);
                        if (folio != null)
                        {
                            if (folio.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente || folio.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                            {
                                result = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = false; }
            return result;
        }

        public decimal SaldoPendiente(int CreditoId)
        {
            decimal result = -1;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        result = (credito.TotalCapital - credito.CapitalPagado) + (credito.TotalIntereses - credito.InteresPagado);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = -1; }
            return result;

        }

        public decimal TotalPagado(int CreditoId)
        {
            decimal result = -1;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        result = (credito.CapitalPagado) + (credito.InteresPagado);
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; result = -1; }
            return result;

        }

        public string TextoEstatusCredito(int CreditoId)
        {
            string result = string.Empty;

            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    if (credito != null)
                    {
                        if
                            (
                            credito.Estatus == EstatusCredito.Cancelado
                            )
                        {

                            var folio = _context.CreFoliosAutorizacion.Where
                        (
                        a => a.CancelacionCredito.CreditoId_FK == CreditoId
                        && (a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                        )
                        .OrderByDescending(a => a.Created_Date)
                        .FirstOrDefault();
                            if (folio != null)
                            {
                                result = "Cancelado, Fecha: " + folio.FechaAprobacion.Value.ToString("dd/MM/yyyy") + ", Revisado por: " + folio.Aprobo.FullName + ", Comentarios: " + folio.CancelacionCredito.ComentariosAprobador;
                            }
                        }


                        if (string.IsNullOrEmpty(result))
                        {
                            var folio = _context.CreFoliosAutorizacion.Where
                        (
                        a => a.CancelacionCredito.CreditoId_FK == CreditoId
                        && (a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                        )
                        .OrderByDescending(a => a.Created_Date)
                        .FirstOrDefault();
                            if (folio != null)
                            {
                                switch (folio.EstatusAprobacion)
                                {
                                    case EstatusFolioAutorizacion.Aprobado:
                                        result = "El folio de autorización " + folio.Id + " de este crédito fue aprobada., Fecha: " + folio.FechaAprobacion.Value.ToString("dd/MM/yyyy") + ", Revisado por: " + folio.Aprobo.FullName + ", Comentarios: " + folio.CancelacionCredito.ComentariosAprobador; break;
                                    case EstatusFolioAutorizacion.Pendiente:
                                        result = "Este crédito está en revisión. Folio: " + folio.Id.ToString();
                                        break;
                                    case EstatusFolioAutorizacion.NoAprobado:
                                        result = "El folio de autorización  " + folio.Id + " de este crédito fue denegado., Fecha: " + folio.FechaAprobacion.Value.ToString("dd/MM/yyyy") + ", Revisado por: " + folio.Aprobo.FullName + ", Comentarios: " + folio.CancelacionCredito.ComentariosAprobador;
                                        break;
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(result))
                        {
                            result = credito.Estatus.ToString();
                        }


                        if (string.IsNullOrEmpty(result))
                        {
                            var _FechaMaximaCancelacion = _fechaMaximaCancelacion(credito);
                            if (_FechaMaximaCancelacion != null)
                            {
                                if (DateTime.Now > _FechaMaximaCancelacion)
                                {
                                    result = "Se excedió el máximo de días permitidos para cancelar este crédito";
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(result))
                        {
                            var _FechaMaximaDevolucion = _fechaMaximaDevolucion(credito);
                            if (_FechaMaximaDevolucion != null)
                            {
                                if (DateTime.Now > _FechaMaximaDevolucion)
                                {
                                    result = "Se excedió el máximo de días permitidos para devolver este crédito";
                                }
                            }
                        }

                    }

                }
            }



            return result;
        }

        public CreFoliosAutorizacion FolioAutorizacion(int CreditoId)
        {
            CreFoliosAutorizacion result = null;
            try
            {
                result = _folioAutorizacion(CreditoId);
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public DateTime? FechaActivacion(int CreditoId)
        {
            DateTime? result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        if (credito.FechaActivacionCredito != null)
                        {
                            result = Convert.ToDateTime(credito.FechaActivacionCredito);
                        }
                        else
                        {
                            if (credito.SA_POS != null)
                            {
                                result = credito.SA_POS.Created_Date;
                            }
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; }
            return result;
        }

        public decimal MontoPagadoDiaActual(int CreditoId)
        {
            decimal result = 0;
            try
            {

                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        DateTime dt = DateTime.Now;
                        DateTime i = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
                        DateTime f = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                        result = credito.Pagos.Where(a => a.FechaPago >= i && a.Created_Date <= f).Sum(a => a.MontoPago);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = 0; }
            return result;
        }

        public decimal MaxMontoPago(int CreditoId)
        {
            decimal result = 0;
            try
            {

                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        if (credito.Producto.MaxMontoPago != null)
                        {
                            result = Convert.ToDecimal(credito.Producto.MaxMontoPago);
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; result = 0; }
            return result;
        }

        public bool CantidadMaximoPagoExcedida(int CreditoId)
        {
            bool result = true;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        // Pago anticipado
                        if (credito.VigenciaMontoPagoAutorizado != null)
                        {
                            DateTime dt = DateTime.Now;
                            if (dt > credito.VigenciaMontoPagoAutorizado)
                            {
                                credito.VigenciaMontoPagoAutorizado = null;
                                _context.Commit();
                            } else
                            {
                                result = false;
                            }
                        } else
                        {
                            decimal MaxMontoPago = 0;
                            DateTime dt = DateTime.Now;
                            DateTime i = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
                            DateTime f = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                            decimal CantidadPagada = credito.Pagos.Where(a => a.FechaPago >= i && a.Created_Date <= f).Sum(a => a.MontoPago);
                            if (credito.Producto.MaxMontoPago != null)
                            {
                                MaxMontoPago = Convert.ToDecimal(credito.Producto.MaxMontoPago);
                            }
                            result = CantidadPagada >= MaxMontoPago;

                        }

                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = true; }
            return result;

        }

        public string GetError()
        {
            return _error;
        }

        public bool ClienteEnBuroInterno(int ClienteId)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var cliente = _context.CreCliente.Where(a => a.Id == ClienteId).FirstOrDefault();
                    if (cliente != null)
                    {
                        var EnBuro = cliente.BuroInternoPersonas.Where(a => a.ClienteId_FK == ClienteId).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
                        if (EnBuro != null)
                        {
                            if(EnBuro.EstatusBuro == TipoEstatusBuroPersona.EnBuro)
                            {
                                result = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = true; }
            return result;

        }

        public List<int> FiltroPorStatus(string EstatusCredito)
        {
            List<int> result = new List<int>();
            Array values = Enum.GetValues(typeof(EstatusCredito));
            foreach (EstatusCredito item in values)
            {
                if (item.ToString().ToUpper().Contains(EstatusCredito.ToUpper()))
                {
                    result.Add(Convert.ToInt32(item));
                }
            }
            return result;
        }

        public List<int> FiltroPorStatus(int[] EstatusCredito)
        {
            List<int> result = new List<int>();
            Array values = Enum.GetValues(typeof(EstatusCredito));
            foreach (EstatusCredito item in values)
            {
                foreach(var i in EstatusCredito)
                {
                    if (Convert.ToInt32(item) == i)
                    {
                        result.Add(Convert.ToInt32(item));
                    }
                }

            }
            return result;
        }

        public CreAmortizacion SiguienteAmortizacionPendiente(int CreditoId)
        {
            CreAmortizacion result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        var amortizacion = _context.CreAmortizacion.OrderBy(a => a.FechaVencim).Where(a => a.CreditoId_FK == CreditoId && a.Activo && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).FirstOrDefault();
                        if (amortizacion != null)
                        {
                            result = amortizacion;
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        public decimal MontoPendientePago(int CreditoId)
        {
            decimal result = 0;
            try
            {

                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId && a.Activo).FirstOrDefault();
                    if (credito != null)
                    {
                        var amortizacionesRetraso = credito.Amortizaciones.Where(a => a.Activo && DateTime.Now > a.FechaVencim).ToList();

                        if (amortizacionesRetraso.Count>0)
                        {
                            result = amortizacionesRetraso.Sum(x => x.SaldoPendienteCapital + x.SaldoPendienteIntereses);
                        }
                        else
                        {
                            CreAmortizacion creAmortizacion = SiguienteAmortizacionPendiente(CreditoId);
                            result = creAmortizacion.SaldoPendienteCapital + creAmortizacion.SaldoPendienteIntereses;
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; result = 0; }
            return result;
        }

        public bool FoliosAutorizacionPendientes(int SucursalId)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var folios = _context.CreFoliosAutorizacion.Where(a => a.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente);
                    if (folios != null)
                    {
                        foreach(var folio in folios)
                        {

                            var solicitud = _context.CreCancelacionCredito.Where(a => a.Id == folio.SolicitudId_FK).FirstOrDefault();
                            if (solicitud != null)
                            {
                                var credito = _context.CreCredito.Where(a => a.Id == solicitud.CreditoId_FK).FirstOrDefault();
                                if (credito != null)
                                {
                                    if (credito.WarehouseId_FK == SucursalId)
                                    {
                                        result = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; result = false; }
            return result;
        }

        public EstructuraCreditoVM VerificarPlazos(int CreditoId, double ValorCompra = 0, double MontoAdicional = 0)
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


                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        Plazos = credito.SemanasPlazo;
                        InteresAnual = Convert.ToDouble(credito.InteresOrdinarioAnual);
                        InteresSemanal = ((InteresAnual / 365) * 7) * .01;
                        MontoMinimoCredito = ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");
                        Precio = ValorCompra;
                        EngancheCredito = Convert.ToDouble(credito.Enagnche);
                        PorcentajeEnganche = (EngancheCredito * .01);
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

                        EstructuraCreditoVM result = new EstructuraCreditoVM
                        {
                            MontoPreAutorizado = CreditoAutorizado,
                            MontoTotalCompra = Precio,

                            MontoPagoInicial = MontoPagoInicial,
                            MontoPagoInicialRounded = Math.Round(MontoPagoInicial, 0, MidpointRounding.AwayFromZero),
                            MontoPagoEnganche = MontoPagoEnganche,
                            MontoPagoDiferencial = MontoPagoDiferencial,
                            MontoPagoComisiones = MontoPagoComisiones,
                            PagoAdicional = PagoAdicional,

                            MontoCapitalSemanal = MontoCapitalSemanal,
                            MontoInteresSemanal = MontoInteresSemanal,
                            MontoSemanalidad = MontoSemanalidad,
                            CapitalSemanalRounded = CapitalSemanalRounded,
                            InteresSemanalRounded = InteresSemanalRounded,
                            SemanalidadRounded = SemanalidadRounded,

                            TotalCapitalDelCredito = TotalCapitalDelCredito,
                            TotalInteresesDelCredito = TotalInteresesDelCredito,
                            TotalCredito = TotalCredito,

                            CapitalAFinanciar = CapitalAFinanciar,
                            CapitalAFinanciarRounded = Math.Round(CapitalAFinanciar, 0, MidpointRounding.AwayFromZero),

                            PorcentajeEnganche = PorcentajeEnganche

                        };





                        foreach (var p in PlazosCredito)
                        {

                            var CapitalSemanal = Math.Ceiling((CapitalAFinanciar / p));
                            var IntSemanal = Math.Ceiling(CapitalAFinanciar * (InteresSemanal));
                            var TotalSemanal = Math.Ceiling(CapitalSemanal + IntSemanal);

                            PlazosCreditoVM model = new PlazosCreditoVM();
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



            }
            catch { }

            return null;
        }

        public bool CreditoPagoHoy(int CreditoId)
        {
            bool result = true;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        DateTime dt = DateTime.Now;
                        DateTime i = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
                        DateTime f = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                        var pago = credito.Pagos.Where(a => a.FechaPago >= i && a.Created_Date <= f).FirstOrDefault();
                        if (pago == null)
                            result = false;
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = true; }
            return result;
        }

        public List<string> GruposVenta()
        {
            List<string> GruposVenta = new List<string>();

            using (ERPContext _context = new ERPContext())
            {
                var param = _context.CreParametros.Where(a => a.Categoria == "CreditPOS" && a.Nombre == "GruposVenta").FirstOrDefault();
                if (param != null)
                {
                    string valor = param.Valor.Trim();
                    if (valor.IndexOf(",") > -1)
                    {
                        var arr = valor.Split(',');
                        foreach (var s in arr)
                        {
                            GruposVenta.Add(s.Trim());
                        }
                    }
                    else
                    {
                        GruposVenta.Add(valor);
                    }

                }

            }

            return GruposVenta;
        }


        #region Parametros


        public string CustomerFolder(int CompanyId, int CustomerId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCliente");
            result = result.Replace("[CustomerId]", CustomerId.ToString());
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string CustomerPersonalProofFolder(int CompanyId, int CustomerId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosClienteIdentificacion");
            result = result.Replace("[CustomerId]", CustomerId.ToString());
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string CustomerPersonalProofOfAddressFolder(int CompanyId, int CustomerId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosClienteDireccion");
            result = result.Replace("[CustomerId]", CustomerId.ToString());
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string AdvertisingFolder(int CompanyId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosPublicidad");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string CreditCancelFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoCancelacion");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string CreditPayDayChangeFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoCambioDiaPago");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string CreditReturnFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoDevolucion");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string CreditSwapFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoSwap");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string ValorParametro(string Category, string Name)
        {
            string result = string.Empty;
            using (ERPContext _context = new ERPContext())
            {
                var Parametro = GetRecord(Category, Name);
                if (Parametro != null)
                {
                    result = Parametro.Valor.Trim();
                }
            }
            return result;
        }
        public string ParamValueString(string Category, string Name)
        {
            string result = string.Empty;
            try
            {
                var Parametro = GetRecord(Category, Name);
                if (Parametro != null)
                {
                    result = Parametro.Valor.Trim();
                }
            }
            catch { result = string.Empty; }
            return result;
        }
        public int ParamValueInteger(string Category, string Name)
        {
            int result = 0;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToInt32(valor);
                }
            }
            catch { result = 0; }
            return result;
        }
        public decimal? ParamValueDecimal(string Category, string Name)
        {
            decimal? result = 0;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToDecimal(valor);
                }
            }
            catch { result = 0; }
            return result;
        }
        public DateTime? ParamValueDateTime(string Category, string Name)
        {
            DateTime? result = null;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToDateTime(valor);
                }
            }
            catch { }
            return result;
        }
        public bool? ParamValueBoolean(string Category, string Name)
        {
            bool? result = null;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToBoolean(valor);
                }
            }
            catch { }
            return result;
        }


        #endregion

        #endregion

        #region private

        private string _error { get; set; } = string.Empty;

        private CreCredito _obtenerRegistroCredito(int CreditoId)
        {
            CreCredito result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        result = credito;
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;

        }

        private DateTime? _fechaMaximaCancelacion(CreCredito credito)
        {
            DateTime? result = null;
            try
            {
                if (credito != null)
                {
                    if (credito.Producto.DiasCancelacion != null && credito.FechaActivacionCredito != null)
                    {
                        var DiasCancelacion = (int)credito.Producto.DiasCancelacion;
                        //var dtMax = credito.Created_Date.AddDays(DiasCancelacion);
                        var dtMax = credito.FechaActivacionCredito.Value.AddDays(DiasCancelacion);
                        result = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;
        }

        private DateTime? _fechaMaximaDevolucionA(CreCredito credito)
        {
            DateTime? result = null;
            try
            {
                if (credito != null)
                {
                    var rel = credito.CreSA_POS_Credito.FirstOrDefault(a => a.CreditoId == credito.Id);
                    if (rel != null)
                    {
                        var FechaVenta = rel.SA_POS.Created_Date;
                        if (credito.Producto.DiasDevolucion != null)
                        {
                            var DiasDevolucion = (int)credito.Producto.DiasDevolucion;
                            var dtMax = FechaVenta.AddDays(DiasDevolucion);
                            result = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;

        }

        private DateTime? _fechaMaximaDevolucion(CreCredito credito)
        {

            DateTime? result = null;
            try
            {
                if (credito != null)
                {
                    if (credito.Producto.DiasDevolucion != null && credito.FechaActivacionCredito != null)
                    {
                        var DiasDevolucion = (int)credito.Producto.DiasDevolucion;
                        //var dtMax = credito.Created_Date.AddDays(DiasDevolucion);
                        var dtMax = credito.FechaActivacionCredito.Value.AddDays(DiasDevolucion);
                        result = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;

        }

        private DateTime? _fechaMaximaCambioEquipo(CreCredito credito)
        {
            DateTime? result = null;
            try
            {
                if (credito != null)
                {
                    var rel = credito.CreSA_POS_Credito.FirstOrDefault(a => a.CreditoId == credito.Id);
                    if (rel != null)
                    {
                        var FechaVenta = rel.SA_POS.Created_Date;
                        if (credito.Producto.DiasAceptacionSwap != null)
                        {
                            var DiasAceptacionSwap = (int)credito.Producto.DiasAceptacionSwap;
                            var dtMax = FechaVenta.AddDays(DiasAceptacionSwap);
                            result = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
                        }
                    }
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }
            return result;

        }

        private CreFoliosAutorizacion _folioAutorizacion(int CreditoId, int EstatusFolio = 0)
        {
            CreFoliosAutorizacion result = null;

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    var oEstatus = (EstatusFolioAutorizacion)Enum.ToObject(typeof(EstatusFolioAutorizacion), EstatusFolio);

                    result = _context.CreFoliosAutorizacion.Where
                        (
                        a => a.CancelacionCredito.CreditoId_FK == CreditoId
                        && (EstatusFolio == 0 || a.EstatusAprobacion == oEstatus)
                        )
                        .OrderByDescending(a=>a.Created_Date)
                        .FirstOrDefault();
                }
            }
            catch (Exception ex) { _error = ex.Message; result = null; }

            return result;
        }

        private CreParametros GetRecord(string Category, string Name)
        {
            CreParametros result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    result = _context.CreParametros.Where(a => a.Categoria == Category && a.Nombre == Name && a.Activo).FirstOrDefault();
                }
            }
            catch { }
            return result;
        }


        #endregion

    }

    public class CreditoPreautorizado { 
        public int CreditoId { get; set; }
        public int ClienteId { get; set; }
        public int SucursalId { get; set; }
        public string ProductoCreditoNombre { get; set; }
        public string SucursalNombre { get; set; }
        public decimal MontoPreautorizado { get; set; }
        public string ClienteNombreCompleto { get; set; }
        public string sqid { get; set; }
        public string Articulo { get; set; }
        public decimal ArticuloPrecio { get; set; }
        public string IMEI { get; set; }
        public int Candado { get; set; }
        public string OrigenCredito { get; set; }
    }

    public class EquipoCredito
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Classification_2 { get; set; } // Modelo
        public string Description { get; set; }
        public string Cat_Brand_Name { get; set; }
        public string NoSerie { get; set; }

        public string Marca { get; set; } // Cat_Brand_Name
        public string Color { get; set; } // Classification_1
        public string Modelo { get; set; } // Classification_2
        public string Pantalla { get; set; } // Classification_3
        public string RAM { get; set; } // Classification_4
        public string ROM { get; set; } // Classification_5
        public string CamaraFrontal { get; set; } // Classification_6
        public string CamaraTrasera { get; set; } // Classification_7
        public string SistemaOperativo { get; set; } // Classification_8
        public string Procesador { get; set; } // Classification_9
        public string Red { get; set; } // Classification_10
        public string Bateria { get; set; } // Classification_11
        public string Huella { get; set; } // Classification_12



    }

}
