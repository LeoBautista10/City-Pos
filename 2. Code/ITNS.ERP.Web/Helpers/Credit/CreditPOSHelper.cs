using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using System.Text.RegularExpressions;
using System.Data.Entity.Validation;
using ITNS.ERP.Services.Credit.ViewModels.CreditInfo;
using System.Data.Entity;
using ITNS.ERP.Model.Credit;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditPOSHelper
    {

        public static int ProcessCreditAsync(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            /*
             *     CreditoId = POS_CreditoTotalVM.Folio
             *     Enganche = POS_CreditoTotalVM.DownPaymentAmount
             *     MontoCredito = POS_CreditoTotalVM.TotalAmount
             *     Plazo = POS_CreditoTotalVM.WeeksToSettlePayment
             *     
             */
            bool r = true;
            int result = -1;
            try
            {
                int CreditoId = Convert.ToInt32(vm.Folio);
                int OperationType = Convert.ToInt32(vm.OperationType);
                switch (OperationType)
                {
                    case 0: // Pago a crédito
                        //r = RegisterPayment(vm, UserId);
                        if (r)
                        {
                            //CloseSale(vm.SA_POSId.Value);
                        }
                        break;

                    case 1: //  Compra equipo a crédito

                        DetalleCredito DetalleCredito = new DetalleCredito
                        {
                            MontoAFinanciar = vm.MontoAFinanciar.Value,
                            Capital = vm.Capital.Value,
                            Intereses = vm.Intereses.Value,
                            PagoAdicional = vm.PagoAdicional.Value,
                            PagoInicial = vm.PagoInicial.Value,
                            PagoSemanal = vm.PagoSemanal.Value,
                            Semanas = vm.Semanas.Value,
                            TotalCredito = vm.TotalCredito.Value,
                            DiaPago = vm.DiaPago.Value,
                            MontoPagoComisiones = (decimal)vm.MontoPagoComisiones,
                            MontoPagoDiferencial = (decimal)vm.MontoPagoDiferencial,
                        };

                        using (ERPContext _context = new ERPContext()) {


                            decimal Enganche = Convert.ToDecimal(vm.DownPaymentAmount);
                            decimal MontoCredito = Convert.ToDecimal(vm.TotalAmount);
                            int Plazo = Convert.ToInt32(vm.WeeksToSettlePayment);
                            decimal PorcentajeEnganche = Convert.ToDecimal(vm.PorcentajeEnganche);

                            r = CreateCreditAmortizations(_context,CreditoId, DetalleCredito, UserId, vm.SA_POSId, Convert.ToInt32(vm.CurrentCompanyId), vm.SalesWithin_Soriana);
                            if (!r)
                            {
                                LogError("Error creando amortizaciones. CreditId: " + CreditoId, UserId, Convert.ToInt32(vm.CurrentCompanyId), "Credit.CreditPOSHelper.CreateCreditAmortizations");
                            }

                            var Dispositivo = RelatedDeviceV2(_context, vm, UserId); r = Dispositivo != null;
                            if (!r)
                            {
                                LogError("Error asignando equipo a crédito. CreditId: " + CreditoId, UserId, Convert.ToInt32(vm.CurrentCompanyId), "Credit.CreditPOSHelper.RelatedDevice");
                            }

                            r = UpdateCredit(_context, vm, Dispositivo, UserId);
                            if (!r)
                            {
                                LogError("Error actualizando datos del crédito. CreditId: " + CreditoId, UserId, Convert.ToInt32(vm.CurrentCompanyId), "Credit.CreditPOSHelper.UpdateCredit");
                            }

                            if (vm.SalesWithin_Soriana)
                            {
                                r = Update_SA_POS_Soriana(_context, vm, UserId);
                                if (!r)
                                {
                                    LogError("Error actualizando referencia Club Pago. CreditId: " + CreditoId, UserId, Convert.ToInt32(vm.CurrentCompanyId), "Credit.CreditPOSHelper.Update_SA_POS_Soriana");
                                }
                            }
                            else
                            {
                                r = Update_SA_POS(_context, vm, UserId);
                                if (!r)
                                {
                                    LogError("Error actualizando saldo pendiente de pago en SA_POS. CreditId: " + CreditoId, UserId, Convert.ToInt32(vm.CurrentCompanyId), "Credit.CreditPOSHelper.Update_SA_POS");
                                }
                            }
                            _context.SaveChanges();
                        }


                        break;
                    case 2: //  Compra accesorios a crédito
                        r = true;
                        break;
                }
                result = r == true ? OperationType : -1;
            }
            catch { result = -1; }
            return result;
        }

        public static bool RegistrarCambioEquipo(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {

            bool result = true;
            string LocalError = string.Empty;
            try
            {
                int CreditoId = Convert.ToInt32(vm.Folio);
                int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
                List<ViewModels.Sales.POS.POSItemsVM> PosItems = vm.PosItems;
                using (ERPContext _context = new ERPContext())
                {

                    string IMEI_Equipo_Original = PosItems[0].Series[0];
                    var equipo_original = _context.CreDispositivo.Where(a => a.IMEI1.Contains(IMEI_Equipo_Original)  && a.CreditoId_FK == CreditoId && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
                    if (equipo_original != null)
                    {
                        equipo_original.Estatus = EstatusDispositivo.Inactivo;
                        // Desactivar el dispositivo anterior relacionado al crédito
                        LocalError = "Desactivando el dispositivo anterior IMEI " + IMEI_Equipo_Original + " relacionado al crédito " + CreditoId.ToString();
                        //_context.CreDispositivo.Remove(equipo_original);
                        _context.SaveChanges();
                    }

                    int i = 1;
                    int ItemId = PosItems[i].ItemId.Value;
                    var Price = PosItems[i].Price;
                    var PrecioLista = PosItems[i].Price;
                    var ItemData = _context.Article.Where(a => a.Id == ItemId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();
                    if (ItemData != null)
                    {

                        int WHS_WarehouseLotItemId = PosItems[i].WHS_WarehouseLotItemId.Value;
                        Model.Warehouse_LotItem warehouse_LotItem = _context.Warehouse_LotItem.Where(a => a.Id == WHS_WarehouseLotItemId &&
                                                                                                     a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).FirstOrDefault();


                        decimal UnitCost = warehouse_LotItem.Warehouse_Lot.UnitCost;

                        var Marca = _context.Brand.FirstOrDefault(a => a.Cat_CompanyId_FK == CompanyId && a.Id == ItemData.Cat_BrandId_FK);

                        if (warehouse_LotItem != null && Marca != null)
                        {
                            //  Relacionar el nuevo dispositivo al crédito
                            string _marca = Marca.Name;
                            Model.CreDispositivo dispositivo = new Model.CreDispositivo
                            {
                                CelMarca = _marca,
                                CostoOriginal = UnitCost,
                                PrecioOriginal = Convert.ToDecimal(Price),
                                PrecioLista = Convert.ToDecimal(PrecioLista),
                                CelModelo = ItemData.Classification_2.Name,
                                Created_Date = DateTime.Now,
                                Created_User = UserId,
                                CreditoId_FK = CreditoId,
                                Estatus = EstatusDispositivo.Activo,
                                EstatusBloqueo = Model.EstatusBloqueo.Desbloqueado,
                                IMEI1 = warehouse_LotItem.NoSerie,
                                Propiedad = Model.PropiedadDispositivo.CityCell,
                                NumSerie = warehouse_LotItem.NoSerie,
                                TipoCel = (_marca.ToUpper().Contains("IPHONE") || _marca.ToUpper().Contains("APPLE")) ? Model.TipoCel.iOS : Model.TipoCel.Android,
                                DescripcionPOS = warehouse_LotItem.ArticleFullName,
                                CelArticulo = ItemData.Name,
                                CandadoId_FK = ItemData.CreArticulo.CandadoId_FK,
                                InventarioId_FK = warehouse_LotItem.Id
                            };

                            dispositivo = AgregarCaracteristicas(dispositivo, warehouse_LotItem, ItemData);
                            _context.CreDispositivo.Add(dispositivo);

                            LocalError = "Relacionando nuevo dispositivo IMEI " + warehouse_LotItem.NoSerie + " con el crédito " + CreditoId.ToString();
                            _context.SaveChanges();

                            if (vm.SA_POSId != null)
                            {

                                var SA_POSId = Convert.ToInt32(vm.SA_POSId);
                                var SA_POS = _context.SA_POS.Where(a => a.Id == SA_POSId).FirstOrDefault();
                                if (SA_POS != null)
                                {

                                    // Relacionar la 'venta' con el crédito
                                    var CreSAPOSCredito = new Model.CreSA_POS_Credito
                                    {
                                        SA_POSId = Convert.ToInt32(vm.SA_POSId),
                                        CreditoId = CreditoId
                                    };
                                    _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                                    LocalError = "Relacionando SA_POS Id " + Convert.ToInt32(vm.SA_POSId).ToString() + " con el crédito " + CreditoId.ToString();
                                    _context.SaveChanges();

                                    // Actualizar el saldo pendiente del crédito
                                    //ICreditInfoService CreditInfo = new CreditInfoService();
                                    //SA_POS.PendingPayment = CreditInfo.SaldoPendiente(CreditoId);
                                    //LocalError = "Actualizando el saldo pendiente en el registro del swap " + Convert.ToInt32(vm.SA_POSId).ToString();
                                    //_context.SaveChanges();
                                }

                            }

                            var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                            if (credito != null)
                            {
                                //if (vm.SA_POSId != null)
                                //{
                                //    // Actualizar el registro de venta (SWAP) en el crédito
                                //    credito.SA_POSId_FK = Convert.ToInt32(vm.SA_POSId);
                                //    LocalError = "Actualizando el registro de venta " + vm.SA_POSId.Value + " en el crédito " + credito.Id;
                                //    _context.SaveChanges();
                                //}


                                // Cerrar el folio de autorización
                                var folio = _context.CreFoliosAutorizacion.Where(a => a.CancelacionCredito.CreditoId_FK == credito.Id && a.Tipo == TipoFolioAutorizacion.Swap && a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado).OrderByDescending(a => a.Modified_Date).FirstOrDefault();
                                if (folio != null)
                                {
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    folio.Modified_Date = DateTime.Now;
                                    folio.Modified_User = 1;
                                    LocalError = "Cerrando folio de autorización " + folio.Id.ToString();
                                    _context.SaveChanges();

                                }


                                // Desvincular el dispositivo anterior
                                IMultiCandadoService multiCandadoService = new MultiCandadoService();

                                LocalError = "Desbloqueando el equipo anterior IMEI " + IMEI_Equipo_Original;
                                // Desbloquear el dispositivo anterior
                                multiCandadoService.Unlock(_context, IMEI_Equipo_Original, dispositivo.CreditoId_FK);

                                // Desbloquear el dispositivo nuevo
                                LocalError = "Desbloqueando el equipo nuevo IMEI " + dispositivo.IMEI1;
                                multiCandadoService.Unlock(_context, dispositivo.IMEI1, dispositivo.CreditoId_FK);

                            }
                        }
                    }
                }


            }
            catch (Exception ex) { LogError("CreditPOSHelper.RegistrarCambioEquipo: " + LocalError + " " + ex.Message, UserId, Convert.ToInt32(vm.CurrentCompanyId)); result = false; }
            return result;


        }

        public static bool ProcessPayments(List<int> Amortizaciones, List<decimal> Pagos, int UserId)
        {
            bool result = true;
            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    for (var i = 0; i < Amortizaciones.Count; i++)
                    {
                        var pago = Pagos[i];
                        var dt = DateTime.Now;
                        var amortizacion = Amortizaciones[i];
                        Model.CrePagoAmortizacion PagoAmortizacion = new Model.CrePagoAmortizacion
                        {
                            AmortizacionId_FK = amortizacion,
                            FechaPago = dt,
                            MontoPago = pago,
                            Created_Date = dt,
                            Created_User = UserId,
                            CanalPago = Model.CanalPago.Efectivo
                        };
                        _context.CrePagoAmortizacion.Add(PagoAmortizacion);
                    }
                    _context.SaveChanges();
                }
            }
            catch { result = false; }
            return result;
        }

        public static bool CloseSale(int SA_POSId)
        {
            using (ERPContext _context = new ERPContext())
            {
                var SA_POS = _context.SA_POS.Where(a => a.Id == SA_POSId).FirstOrDefault();
                if (SA_POS != null)
                {
                    SA_POS.Status = Model.System.enums.Retail.POSStatus.VentaCerrada;
                    _context.SaveChanges();
                }
            }
            return true;
        }

        public static bool UpdateCredit(ERPContext _context, ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;
            int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
            try
            {

                int CreditoId = Convert.ToInt32(vm.Folio);
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                if (credito != null)
                {

                    //var semanas = Convert.ToInt32(vm.WeeksToSettlePayment);
                    //var amortizacion = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId).FirstOrDefault();

                    var amortizaciones = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId);
                    var semanas = amortizaciones.Count();
                    var amortizacion = amortizaciones.FirstOrDefault();


                    credito.SemanasPlazo = Convert.ToInt32(vm.WeeksToSettlePayment);
                    credito.TotalIntereses = (amortizacion.Intereses * semanas).NoDecimals();
                    credito.TotalCredito = (amortizacion.MontoTotal * semanas).NoDecimals();
                    credito.TotalCapital = (amortizacion.Capital * semanas).NoDecimals();
                    credito.MontoPagoInicial = Convert.ToDecimal(vm.PagoInicial).NoDecimals();

                    credito.PagoAdicional = 0;

                    //credito.MontoPagoComisiones = Convert.ToDecimal(vm.MontoPagoComisiones).NoDecimals();
                    //credito.MontoPagoDiferencial = Convert.ToDecimal(vm.MontoPagoDiferencial).NoDecimals();
                    //credito.MontoPagoEnganche = (Convert.ToDecimal(vm.DownPaymentAmount) * (credito.Enagnche * Convert.ToDecimal(.01))).NoDecimals();

                    CrePlazos plazosCredito = _context.CrePlazos.Where(a => a.CreditoId_FK == credito.Id && a.SemanasPlazo == credito.SemanasPlazo).FirstOrDefault();
                    if (plazosCredito != null)
                    {
                        // Actualizar el interés del crédito
                        // Control de Cambios No.C0044 - Intereses por Plazo
                        credito.InteresOrdinarioAnual = Convert.ToDecimal(plazosCredito.InteresOrdinarioAnual);
                    }

                    // 2025-12-17
                    // Actualizar el interés del crédito
                    // Tomar el valor que viene desde del frontend
                    credito.InteresOrdinarioAnual = Convert.ToDecimal(vm.InteresOrdinarioAnual);

                    // CB-39 Crédito 2315
                    // Se registra la fecha actual como fecha de activación del crédito
                    // Hasta antes de esta fecha, la activación de crédito se difería hasta la captura de evidencias
                    credito.FechaActivacionCredito = DateTime.Now;
                    credito.Estatus = EstatusCredito.ActivoEnTiempo;


                    if (vm.SalesWithin_Soriana)
                    {
                        credito.RetailTypeSaleId_FK = vm.RetailTypeSaleId;
                    }
                    //else
                    //{
                    //    credito.FechaActivacionCredito = DateTime.Now;
                    //}

                    credito.SA_POSId_FK = vm.SA_POSId.Value;
                    credito.VendedorId_FK = UserId;

                    // ***************************************************************************************
                    // 2025-08-20
                    // Se actualiza Porcentaje de Enganche con el valor proveniente desde la venta
                    // ***************************************************************************************
                    credito.Enagnche = vm.PorcentajeEnganche;
                    var PorcEnganche = vm.PorcentajeEnganche * Convert.ToDecimal(.01);

                    decimal PrecioLista = Convert.ToDecimal(vm.PrecioVentaEquipo);

                    var producto = _context.CreProducto.Where(a => a.Id == credito.ProductoId_FK).FirstOrDefault();
                    if (producto != null)
                    {

                        //var PorcEnganche = credito.Enagnche * Convert.ToDecimal(.01);

                        // ***************************************************************************************
                        // 2025-08-15
                        // El Porcentaje de Enganche debe mantenerse sin cambios una vez que se otorgó el crédito
                        // Se deshabilita Búsqueda de Porcentaje de Enganche
                        // ***************************************************************************************

                        //var PorcEnganche = producto.Enganche * Convert.ToDecimal(.01);

                        //// Búsqueda de Porcentaje de Enganche en el artículo del catálogo de la financiera
                        //List<ViewModels.Sales.POS.POSItemsVM> PosItems = vm.PosItems;
                        //int WHS_WarehouseLotItemId = PosItems[0].WHS_WarehouseLotItemId.Value;
                        //decimal PorcentajeEngancheArticulo = CreditHelpers.PorcentajeEngancheArticuloFinanciera(WHS_WarehouseLotItemId, CompanyId);
                        //if (PorcentajeEngancheArticulo > 0)
                        //{
                        //    PorcEnganche = PorcentajeEngancheArticulo * Convert.ToDecimal(.01);
                        //    // Actualizar el procentaje de enganche
                        //    credito.Enagnche = PorcentajeEngancheArticulo;
                        //}




                        var Comisiones = producto.Comisiones.Where(a => a.Activo).Sum(a => a.Costo);
                        var Enganche = (PrecioLista * PorcEnganche);

                        credito.MontoPagoEnganche = Enganche.NoDecimals();
                        credito.MontoPagoComisiones = Comisiones.NoDecimals();
                        credito.PrecioOriginalEquipo = PrecioLista.NoDecimals();

                        var CreditoPreAutorizado = credito.MontoPreAutorizado;
                        if (Convert.ToDecimal(PrecioLista) - (Convert.ToDecimal(Enganche) + Convert.ToDecimal(CreditoPreAutorizado)) < 0)
                        {
                            credito.MontoPagoDiferencial = 0;
                        }
                        else
                        {// Revisar si se requiere incluir comisiones (Enganche + CreditoPreAutorizado + Comisiones) 
                            credito.MontoPagoDiferencial = (PrecioLista - (Enganche + CreditoPreAutorizado)).NoDecimals();
                        }

                        // credito.PagoAdicional = Convert.ToDecimal(vm.PagoAdicional).NoDecimals();

                        var _adicional = credito.MontoPagoInicial - credito.MontoPagoEnganche - credito.MontoPagoComisiones - credito.MontoPagoDiferencial;

                        if (_adicional >= 0)
                        {
                            credito.PagoAdicional = _adicional;
                        }
                        else
                        {
                            credito.PagoAdicional = 0;
                        }

                    }




                    credito.Modified_User = UserId;
                    credito.Modified_Date = DateTime.Now;


                }
                _context.SaveChanges();

            }
            catch (DbEntityValidationException ee)
            {
                LogError("CreditPOSHelper.UpdateCredit: " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.UpdateCredit");
            }
            catch (Exception ex) { LogError(ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.UpdateCredit"); result = false; }
            return result;
        }

        public static bool UpdateCredit(ERPContext _context, ViewModels.Sales.POS.POS_CreditoTotalVM vm, CreDispositivo dispositivo, int UserId)
        {
            bool result = true;
            int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
            try
            {

                int CreditoId = Convert.ToInt32(vm.Folio);
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                if (credito != null)
                {

                    //var semanas = Convert.ToInt32(vm.WeeksToSettlePayment);
                    //var amortizacion = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId).FirstOrDefault();

                    var amortizaciones = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId);
                    var semanas = amortizaciones.Count();
                    var amortizacion = amortizaciones.FirstOrDefault();


                    credito.SemanasPlazo = Convert.ToInt32(vm.WeeksToSettlePayment);
                    credito.TotalIntereses = (amortizacion.Intereses * semanas).NoDecimals();
                    credito.TotalCredito = (amortizacion.MontoTotal * semanas).NoDecimals();
                    credito.TotalCapital = (amortizacion.Capital * semanas).NoDecimals();
                    credito.MontoPagoInicial = Convert.ToDecimal(vm.PagoInicial).NoDecimals();

                    credito.PagoAdicional = 0;

                    //credito.MontoPagoComisiones = Convert.ToDecimal(vm.MontoPagoComisiones).NoDecimals();
                    //credito.MontoPagoDiferencial = Convert.ToDecimal(vm.MontoPagoDiferencial).NoDecimals();
                    //credito.MontoPagoEnganche = (Convert.ToDecimal(vm.DownPaymentAmount) * (credito.Enagnche * Convert.ToDecimal(.01))).NoDecimals();

                    CrePlazos plazosCredito = _context.CrePlazos.Where(a => a.CreditoId_FK == credito.Id && a.SemanasPlazo == credito.SemanasPlazo).FirstOrDefault();
                    if (plazosCredito != null)
                    {
                        // Actualizar el interés del crédito
                        // Control de Cambios No.C0044 - Intereses por Plazo
                        credito.InteresOrdinarioAnual = Convert.ToDecimal(plazosCredito.InteresOrdinarioAnual);
                    }

                    // 2025-12-17
                    // Actualizar el interés del crédito
                    // Tomar el valor que viene desde del frontend
                    credito.InteresOrdinarioAnual = Convert.ToDecimal(vm.InteresOrdinarioAnual);

                    // CB-39 Crédito 2315
                    // Se registra la fecha actual como fecha de activación del crédito
                    // Hasta antes de esta fecha, la activación de crédito se difería hasta la captura de evidencias
                    credito.FechaActivacionCredito = DateTime.Now;
                    credito.Estatus = EstatusCredito.ActivoEnTiempo;


                    if (vm.SalesWithin_Soriana)
                    {
                        credito.RetailTypeSaleId_FK = vm.RetailTypeSaleId;
                    }

                    credito.SA_POSId_FK = vm.SA_POSId.Value;
                    credito.VendedorId_FK = UserId;

                    // ***************************************************************************************
                    // 2025-08-20
                    // Se actualiza Porcentaje de Enganche con el valor proveniente desde la venta
                    // ***************************************************************************************
                    credito.Enagnche = vm.PorcentajeEnganche;
                    var PorcEnganche = vm.PorcentajeEnganche * Convert.ToDecimal(.01);

                    decimal PrecioLista = Convert.ToDecimal(vm.PrecioVentaEquipo);

                    var producto = _context.CreProducto.Where(a => a.Id == credito.ProductoId_FK).FirstOrDefault();
                    if (producto != null)
                    {

                        var Comisiones = producto.Comisiones.Where(a => a.Activo).Sum(a => a.Costo);
                        var Enganche = (PrecioLista * PorcEnganche);

                        credito.MontoPagoEnganche = Enganche.NoDecimals();
                        credito.MontoPagoComisiones = Comisiones.NoDecimals();
                        credito.PrecioOriginalEquipo = PrecioLista.NoDecimals();

                        var CreditoPreAutorizado = credito.MontoPreAutorizado;
                        if (Convert.ToDecimal(PrecioLista) - (Convert.ToDecimal(Enganche) + Convert.ToDecimal(CreditoPreAutorizado)) < 0)
                        {
                            credito.MontoPagoDiferencial = 0;
                        }
                        else
                        {// Revisar si se requiere incluir comisiones (Enganche + CreditoPreAutorizado + Comisiones) 
                            credito.MontoPagoDiferencial = (PrecioLista - (Enganche + CreditoPreAutorizado)).NoDecimals();
                        }

                        // credito.PagoAdicional = Convert.ToDecimal(vm.PagoAdicional).NoDecimals();

                        var _adicional = credito.MontoPagoInicial - credito.MontoPagoEnganche - credito.MontoPagoComisiones - credito.MontoPagoDiferencial;

                        if (_adicional >= 0)
                        {
                            credito.PagoAdicional = _adicional;
                        }
                        else
                        {
                            credito.PagoAdicional = 0;
                        }

                    }

                    var User = _context.User.FirstOrDefault(a => a.Id == credito.VendedorId_FK);

                    DateTime dt = DateTime.Now;
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = UserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Venta {dispositivo.CelMarca} / {dispositivo.CelModelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI1,
                        Marca = dispositivo.CelMarca,
                        Modelo = dispositivo.CelModelo,
                        Monto = credito.TotalCredito,
                        MontoOperado = credito.TotalCredito,
                        VendedorId_FK = credito.VendedorId_FK,
                        WarehouseId_FK = credito.WarehouseId_FK,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.PorVentaEquipo,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = User.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto
                    };
                    _context.Cre_ConvenioComisionTransacciones .Add(transaccion);


                    credito.Modified_User = UserId;
                    credito.Modified_Date = DateTime.Now;


                }
                _context.SaveChanges();

            }
            catch (DbEntityValidationException ee)
            {
                LogError("CreditPOSHelper.UpdateCredit: " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.UpdateCredit");
            }
            catch (Exception ex) { LogError(ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.UpdateCredit"); result = false; }
            return result;
        }

        public static bool Update_SA_POS(ERPContext _context, ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;
            int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
            try
            {
                int CreditoId = Convert.ToInt32(vm.Folio);
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                if (credito != null)
                {
                    //
                    // Agregar a los métodos de pago del registro de la venta el tipo de pago Id = 10 / A Crédito
                    //
                    var RetailPaymentMethod = _context.RetailPaymentMethod.Where(a => a.Cat_CompanyId_FK == CompanyId && a.Code.ToUpper().Trim() == "CREDITO").FirstOrDefault();
                    if (RetailPaymentMethod != null)
                    {
                        SA_POSPaymentsMethod item = new SA_POSPaymentsMethod
                        {
                            SA_POSId_FK = vm.SA_POSId.Value,
                            Amount = credito.TotalCapital,
                            Cat_RetailPaymentMethodId_FK = RetailPaymentMethod.Id,
                            Created_User = UserId,
                            Created_Date = DateTime.Now,
                            Cat_CurrencyId_FK = 1,
                            ExchangeRate = 1,
                            AmountMXN = credito.TotalCapital,
                        };
                        _context.SA_POSPaymentsMethod.Add(item);
                        _context.SaveChanges();
                    }

                    //  Actualizar el registro de venta con datos del crédito
                    var SA_POS = _context.SA_POS.FirstOrDefault(a => a.Id == vm.SA_POSId);
                    if (SA_POS != null)
                    {
                        SA_POS.PendingPayment = credito.TotalCredito - (credito.CapitalPagado + credito.InteresPagado);
                        SA_POS.SA_POSCreditPayJoy.TotalAmount = vm.PrecioVentaEquipo.Value;
                        SA_POS.SA_POSCreditPayJoy.DownPaymentAmount = vm.PagoInicial.Value;
                        _context.SaveChanges();
                    }

                }

            }

            catch (DbEntityValidationException ee)
            {
                LogError("CreditPOSHelper.Update_SA_POS: " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.Update_SA_POS");
            }
            catch (Exception ex) { LogError(ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.Update_SA_POS"); result = false; }
            return result;
        }

        public static bool Update_SA_POS_Soriana(ERPContext _context, ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;
            int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
            var ClubPagoReference = GetClubPagoReference(vm.SA_POSId.Value, CompanyId);
            if (!string.IsNullOrEmpty(ClubPagoReference))
            {
                try
                {
                    int CreditoId = Convert.ToInt32(vm.Folio);
                    var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                    if (credito != null)
                    {
                        credito.SA_POSId_FK = vm.SA_POSId.Value;
                        credito.ClubPagoReferencia = ClubPagoReference;
                        credito.Modified_User = UserId;
                        credito.Modified_Date = DateTime.Now;
                        _context.SaveChanges();

                        //  Actualizar el registro de venta con datos del crédito
                        var SA_POS = _context.SA_POS.FirstOrDefault(a => a.Id == vm.SA_POSId.Value);
                        if (SA_POS != null)
                        {
                            //SA_POS.PendingPayment = credito.TotalCredito - (credito.CapitalPagado + credito.InteresPagado);
                            SA_POS.SA_POSCreditPayJoy.TotalAmount = vm.PrecioVentaEquipo.Value;
                            SA_POS.SA_POSCreditPayJoy.DownPaymentAmount = vm.PagoInicial.Value;
                            _context.SaveChanges();
                        }

                    }


                }

                catch (DbEntityValidationException ee)
                {
                    LogError("CreditPOSHelper.Update_SA_POS_Soriana: " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.Update_SA_POS_Soriana");
                }
                catch (Exception ex) { LogError(ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.Update_SA_POS_Soriana"); result = false; }

            }
            return result;
        }

        public static string GetClubPagoReference(int SA_POS_Id, int CompanyId)
        {
            string result = string.Empty;
            using (ERPContext _context = new ERPContext())
            {
                var PaymentsMethod = _context.SA_POSPaymentsMethod.FirstOrDefault(a => a.SA_POSId_FK == SA_POS_Id && a.ItsClubPago);
                if (PaymentsMethod != null)
                {
                    var ClubPagoData = _context.SA_POSPaymentsMethodExtraInfo.Where(a => a.SA_POSPaymentsMethodId_FK == PaymentsMethod.Id && a.Referencia != null).FirstOrDefault();
                    if (ClubPagoData != null)
                    {
                        if (!string.IsNullOrEmpty(ClubPagoData.Referencia))
                        {
                            result = ClubPagoData.Folio.Trim();
                        }
                    }
                }
            }
            return result;
        }

        public static bool RelatedDevice(ERPContext _context, ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;
            int CreditoId = Convert.ToInt32(vm.Folio);
            int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
            int WHS_WarehouseLotItemId = 0;
            try
            {
                List<ViewModels.Sales.POS.POSItemsVM> PosItems = vm.PosItems;

                for (int i = 0; i < PosItems.Count(); i++)
                {
                    int ItemId = PosItems[i].ItemId.Value;
                    //var PhoneNumber = PosItems[i].PhoneNumber;
                    var Price = vm.PrecioVentaEquipo; //PosItems[i].Price;
                                                      //var IMEI = vm.IMEI;
                    var PrecioLista = PosItems[i].Price;
                    var ItemData = _context.Article.Where(a => a.Id == ItemId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();
                    if (ItemData != null)
                    {
                        if (PosItems[i].WHS_WarehouseLotItemId != null)
                        {

                            WHS_WarehouseLotItemId = PosItems[i].WHS_WarehouseLotItemId.Value;
                            Model.Warehouse_LotItem warehouse_LotItem = _context.Warehouse_LotItem.Where(a => a.Id == WHS_WarehouseLotItemId &&
                                                                                                         a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).FirstOrDefault();


                            decimal UnitCost = warehouse_LotItem.Warehouse_Lot.UnitCost;

                            var Marca = _context.Brand.FirstOrDefault(a => a.Cat_CompanyId_FK == CompanyId && a.Id == ItemData.Cat_BrandId_FK);

                            if (warehouse_LotItem != null && Marca != null && warehouse_LotItem.NoSerie.Contains(vm.IMEI))
                            {
                                string _marca = Marca.Name;
                                Model.CreDispositivo dispositivo = new Model.CreDispositivo
                                {
                                    CelMarca = _marca,
                                    CostoOriginal = UnitCost,
                                    PrecioOriginal = Convert.ToDecimal(Price),
                                    PrecioLista = Convert.ToDecimal(PrecioLista),
                                    CelModelo = ItemData.Classification_2.Name,
                                    Created_Date = DateTime.Now,
                                    Created_User = UserId,
                                    CreditoId_FK = CreditoId,
                                    Estatus = EstatusDispositivo.Activo,
                                    EstatusBloqueo = Model.EstatusBloqueo.Desbloqueado,
                                    IMEI1 = warehouse_LotItem.NoSerie,
                                    Propiedad = Model.PropiedadDispositivo.CityCell,
                                    NumSerie = warehouse_LotItem.NoSerie,
                                    TipoCel = (_marca.ToUpper().Contains("IPHONE") || _marca.ToUpper().Contains("APPLE")) ? Model.TipoCel.iOS : Model.TipoCel.Android,
                                    DescripcionPOS = warehouse_LotItem.ArticleFullName,
                                    CelArticulo = ItemData.Name,
                                    CandadoId_FK = ItemData.CreArticulo.CandadoId_FK,
                                    InventarioId_FK = warehouse_LotItem.Id
                                };

                                dispositivo = AgregarCaracteristicas(dispositivo, warehouse_LotItem, ItemData);
                                _context.CreDispositivo.Add(dispositivo);

                                var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                                if (credito != null)
                                {
                                    DateTime dt = DateTime.Now;
                                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                                    {
                                        Created_Date = dt,
                                        Conciliado = false,
                                        Created_User = UserId,
                                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                                        Cre_CreditoId_FK = credito.Id,
                                        Cre_SocioId_FK = credito.SocioId.Value,
                                        Descripcion = $"Venta {dispositivo.CelMarca} / {dispositivo.CelModelo}",
                                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                                        IMEI = dispositivo.IMEI1,
                                        Marca = dispositivo.CelMarca,
                                        Modelo = dispositivo.CelModelo,
                                        Monto = credito.TotalCredito,
                                        MontoOperado = credito.TotalCredito,
                                        VendedorId_FK = credito.VendedorId_FK,
                                        WarehouseId_FK = credito.WarehouseId_FK,
                                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                                        TipoOperacion = TipoOperacionConvenioComisiones.PorVentaEquipo,
                                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                                        NombreVendedor = credito.Vendedor.FullName,
                                        Semanalidades = credito.SemanasPlazo,
                                        ProductoCredito = credito.DescripcionProducto
                                    };
                                    _context.Cre_ConvenioComisionTransacciones.Add(transaccion);

                                }


                            }

                        }

                    }
                }
                _context.SaveChanges();


            }
            catch (DbEntityValidationException ee)
            {
                LogError("CreditPOSHelper.RelatedDevice: " + WHS_WarehouseLotItemId + " CreditId: " + CreditoId  + " | " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.RelatedDevice");
            }
            catch (Exception ex) { LogError("CreditPOSHelper.RelatedDevice: " + WHS_WarehouseLotItemId + " CreditId: " + CreditoId + " | " + ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.RelatedDevice"); result = false; }
            return result;
        }

        public static CreDispositivo RelatedDeviceV2(ERPContext _context, ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            int CreditoId = Convert.ToInt32(vm.Folio);
            int CompanyId = Convert.ToInt32(vm.CurrentCompanyId);
            int WHS_WarehouseLotItemId = 0;
            CreDispositivo dispositivo = null;
            try
            {
                List<ViewModels.Sales.POS.POSItemsVM> PosItems = vm.PosItems;

                for (int i = 0; i < PosItems.Count(); i++)
                {
                    int ItemId = PosItems[i].ItemId.Value;
                    //var PhoneNumber = PosItems[i].PhoneNumber;
                    var Price = vm.PrecioVentaEquipo; //PosItems[i].Price;
                                                      //var IMEI = vm.IMEI;
                    var PrecioLista = PosItems[i].Price;
                    var ItemData = _context.Article.Where(a => a.Id == ItemId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();
                    if (ItemData != null)
                    {
                        if (PosItems[i].WHS_WarehouseLotItemId != null)
                        {

                            WHS_WarehouseLotItemId = PosItems[i].WHS_WarehouseLotItemId.Value;
                            Model.Warehouse_LotItem warehouse_LotItem = _context.Warehouse_LotItem.Where(a => a.Id == WHS_WarehouseLotItemId &&
                                                                                                         a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).FirstOrDefault();


                            decimal UnitCost = warehouse_LotItem.Warehouse_Lot.UnitCost;

                            var Marca = _context.Brand.FirstOrDefault(a => a.Cat_CompanyId_FK == CompanyId && a.Id == ItemData.Cat_BrandId_FK);

                            if (warehouse_LotItem != null && Marca != null && warehouse_LotItem.NoSerie.Contains(vm.IMEI))
                            {
                                string _marca = Marca.Name;
                                dispositivo = new Model.CreDispositivo
                                {
                                    CelMarca = _marca,
                                    CostoOriginal = UnitCost,
                                    PrecioOriginal = Convert.ToDecimal(Price),
                                    PrecioLista = Convert.ToDecimal(PrecioLista),
                                    CelModelo = ItemData.Classification_2.Name,
                                    Created_Date = DateTime.Now,
                                    Created_User = UserId,
                                    CreditoId_FK = CreditoId,
                                    Estatus = EstatusDispositivo.Activo,
                                    EstatusBloqueo = Model.EstatusBloqueo.Desbloqueado,
                                    IMEI1 = warehouse_LotItem.NoSerie,
                                    Propiedad = Model.PropiedadDispositivo.CityCell,
                                    NumSerie = warehouse_LotItem.NoSerie,
                                    TipoCel = (_marca.ToUpper().Contains("IPHONE") || _marca.ToUpper().Contains("APPLE")) ? Model.TipoCel.iOS : Model.TipoCel.Android,
                                    DescripcionPOS = warehouse_LotItem.ArticleFullName,
                                    CelArticulo = ItemData.Name,
                                    CandadoId_FK = ItemData.CreArticulo.CandadoId_FK,
                                    InventarioId_FK = warehouse_LotItem.Id
                                };

                                dispositivo = AgregarCaracteristicas(dispositivo, warehouse_LotItem, ItemData);
                                _context.CreDispositivo.Add(dispositivo);

                            }

                        }

                    }
                }
                _context.SaveChanges();


            }
            catch (DbEntityValidationException ee)
            {
                LogError("CreditPOSHelper.RelatedDevice: " + WHS_WarehouseLotItemId + " CreditId: " + CreditoId + " | " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.RelatedDevice"); dispositivo = null;
            }
            catch (Exception ex) { LogError("CreditPOSHelper.RelatedDevice: " + WHS_WarehouseLotItemId + " CreditId: " + CreditoId + " | " + ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.RelatedDevice"); dispositivo = null; }
            return dispositivo;
        }

        public static bool UnlockDevice(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;
            try
            {
                var IMEI = vm.IMEI;
                //ISafeUEMService SafeUEM = new SafeUEMService();
                IMultiCandadoService multiCandadoService = new MultiCandadoService();
                //SafeUEM.OnlineUnLock(vm.IMEI, UserId);
                using (ERPContext _context = new ERPContext())
                {
                    multiCandadoService.Unlock(_context, vm.IMEI, Convert.ToInt32(vm.Folio), UserId);
                }


            }
            catch (Exception ex) { LogError(ex.Message, UserId, Convert.ToInt32(vm.CurrentCompanyId)); result = false; }
            return result;
        }

        public static bool CreateCreditAmortizations(ERPContext _context, int CreditoId, DetalleCredito DetalleCredito, int UserId, int? SA_POS_Id, int CompanyId, bool SalesWithin_Soriana = false)
        {
            bool result = true;
            try
            {
                var dt = CreditPOSHelper.FechaPrimerAmortizacion(DetalleCredito.DiaPago); //
                var CreditAmortizacion = new Model.CreAmortizacion
                {
                    Capital = DetalleCredito.Capital.NoDecimals(),
                    CreditoId_FK = CreditoId,
                    FechaVencim = dt,
                    FechaVencimientoOriginal = dt,
                    Intereses = DetalleCredito.Intereses.NoDecimals(),
                    MontoTotal = DetalleCredito.PagoSemanal.NoDecimals(),
                    Created_Date = DateTime.Now,
                    Created_User = UserId,
                    Activo = true,
                    SaldoPendienteCapital = DetalleCredito.Capital.NoDecimals(),
                    SaldoPendienteIntereses = DetalleCredito.Intereses.NoDecimals(),
                    Idx = 1
                };

                _context.CreAmortizacion.Add(CreditAmortizacion);

                for (var i = 2; i <= DetalleCredito.Semanas; i++)
                {
                    dt = dt.AddDays(7);
                    CreditAmortizacion = new Model.CreAmortizacion
                    {
                        Capital = DetalleCredito.Capital.NoDecimals(),
                        CreditoId_FK = CreditoId,
                        FechaVencim = dt,
                        FechaVencimientoOriginal = dt,
                        Intereses = DetalleCredito.Intereses.NoDecimals(),
                        MontoTotal = DetalleCredito.PagoSemanal.NoDecimals(),
                        Created_Date = DateTime.Now,
                        Created_User = UserId,
                        Activo = true,
                        SaldoPendienteCapital = DetalleCredito.Capital.NoDecimals(),
                        SaldoPendienteIntereses = DetalleCredito.Intereses.NoDecimals(),
                        Idx = i
                    };
                    _context.CreAmortizacion.Add(CreditAmortizacion);
                }
                var Credito = _context.CreCredito.Single(a => a.Id == CreditoId);
                if (!SalesWithin_Soriana)
                {
                    Credito.Estatus = Model.EstatusCredito.ActivoEnTiempo;
                }
                if (SA_POS_Id != null)
                {
                    var CreSAPOSCredito = new Model.CreSA_POS_Credito
                    {
                        SA_POSId = Convert.ToInt32(SA_POS_Id),
                        CreditoId = CreditoId
                    };
                    _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                }
                _context.SaveChanges();
            }
            catch (DbEntityValidationException ee)
            {
                LogError("CreditPOSHelper.CreateCreditAmortizations: " + ee.GetEntityValidationErrors(), UserId, CompanyId, "Credit.CreditPOSHelper.CreateCreditAmortizations");
            }
            catch (Exception ex) { LogError(ex.Message, UserId, CompanyId, "Credit.CreditPOSHelper.CreateCreditAmortizations"); result = false; }
            return result;
        }

        public static bool CreateCreditAmortizations(int CreditoId, decimal Enganche, decimal MontoCredito, int Plazo, int UserId, int? SA_POS_Id)
        {
            bool result = true;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var Credito = _context.CreCredito.Single(a => a.Id == CreditoId);
                    var Amortizaciones = Credit.CreditAmortizacion.Amortizaciones(Credito.MontoMaximoCredito, Enganche, Plazo, Credito.InteresOrdinarioAnual);
                    foreach (var Amortizacion in Amortizaciones)
                    {
                        var CreditAmortizacion = new Model.CreAmortizacion
                        {
                            Capital = Amortizacion.Capital.NoDecimals(),
                            CreditoId_FK = CreditoId,
                            FechaVencim = Amortizacion.FechaVencimiento,
                            Intereses = Amortizacion.Intereses.NoDecimals(),
                            MontoTotal = Amortizacion.Total.NoDecimals(),
                            Created_Date = DateTime.Now,
                            Created_User = UserId,
                            Activo = true,
                            FechaPago = Amortizacion.FechaVencimiento, // Modificar tabla para que este campo acepte nulos
                            SaldoPendienteCapital = Amortizacion.Capital.NoDecimals(),
                            SaldoPendienteIntereses = Amortizacion.Intereses.NoDecimals()
                        };
                        _context.CreAmortizacion.Add(CreditAmortizacion);
                    }
                    Credito.Estatus = Model.EstatusCredito.ActivoEnTiempo;
                    if (SA_POS_Id != null) {
                        var CreSAPOSCredito = new Model.CreSA_POS_Credito {
                            SA_POSId = Convert.ToInt32(SA_POS_Id),
                            CreditoId = CreditoId
                        };
                        _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                    }
                    _context.SaveChanges();
                }

            }
            catch { result = false; }
            return result;
        }

        public static bool SwapSA_POS(int? OriginalPosId, int? NewPosId) {
            bool result = true;
            try
            {
                int _NewPosId = (NewPosId == null) ? 0 : Convert.ToInt32(NewPosId);
                int _OriginalPosId = (OriginalPosId == null) ? 0 : Convert.ToInt32(OriginalPosId);
                using (ERPContext _context = new ERPContext()) {
                    var rel = _context.CreSAPOSCredito.Single(a => a.SA_POSId == _OriginalPosId);
                    if (rel != null) {
                        rel.SA_POSId = _NewPosId;
                        _context.SaveChanges();
                    }
                }
            }
            catch { result = false; }
            return result;
        }

        public static bool RegisterPayment(ViewModels.Sales.POS.POS_CreditoTotalVM vm, int UserId)
        {
            bool result = true;
            using (ERPContext _context = new ERPContext())
            {
                var SA_POS = _context.SA_POS.FirstOrDefault(a => a.Id == vm.SA_POSId);
                if (SA_POS != null)
                {
                    IPagoServices _pago = new PagoService(null,null,null,null,null,null,null,null,null,null,null, null,null);
                    int CreditoId = Convert.ToInt32(vm.Folio);
                    var PagoId = _pago.RegistrarPago(CreditoId, SA_POS.Total, CanalPago.POS, UserId);
                    result = PagoId != 0;
                    var CreSAPOSCredito = new Model.CreSA_POS_Credito
                    {
                        SA_POSId = SA_POS.Id,
                        CreditoId = CreditoId
                    };
                    _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                    var Credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    SA_POS.PendingPayment = Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado);
                    _context.SaveChanges();
                }
            }
            return result;

        }

        public static async Task<bool> RegisterPaymentAsync(int CreditoId, decimal MontoPago, int SA_POSId, int CanalPago, int? UserId = 1)
        {
            bool result = true;

            return await Task.FromResult(result);
        }

        public static bool RegistrarPago(int CreditoId, decimal MontoPago, int SA_POSId, int CanalPago, int? UserId = 1)
        {
            bool result = true;
            try
            {


                using (ERPContext _context = new ERPContext())
                {
                    var Credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId && a.Activo);
                    if (Credito == null)
                        return false;


                    CrePagos TablaPago = new CrePagos();
                    TablaPago.CanalPago = Model.CanalPago.POS;
                    TablaPago.Created_Date = DateTime.Now;
                    TablaPago.Created_User = UserId.Value;
                    TablaPago.CreditoId_FK = CreditoId;
                    TablaPago.FechaPago = DateTime.Now;
                    TablaPago.MontoPago = MontoPago.NoDecimals();

                    _context.CrePagos.Add(TablaPago);
                    _context.SaveChanges();


                    DateTime dt = DateTime.Now;
                    decimal SaldoRemanente = MontoPago.NoDecimals();
                    decimal AmortizacionSaldoPendienteCapital = 0;
                    decimal AmortizacionSaldoPendienteIntereses = 0;
                    CrePagoAmortizacion PagoAmortizacion;

                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _context.CreAmortizacion.Where(a => a.Activo && a.CreditoId_FK == CreditoId && a.SaldoPendienteCapital > 0).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        } else
                        {
                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital.NoDecimals();
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses.NoDecimals();

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;

                            CreDatosPago Pago;

                            //  Pago Interés

                            if (InteresAPagar > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente >= InteresAPagar)
                                {
                                    InteresPagado = InteresAPagar;
                                }
                                else
                                {
                                    InteresPagado = SaldoRemanente;
                                }

                                Pago = new CreDatosPago
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = InteresPagado,
                                    CanalPago = CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 2 // Intereses
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _context.CrePagoAmortizacion.Add(PagoAmortizacion);

                                Credito.InteresPagado = Credito.InteresPagado.NoDecimals() + InteresPagado;
                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses.NoDecimals() - InteresPagado;
                                amortizacion.Modified_User = UserId;
                                amortizacion.Modified_Date = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _context.SaveChanges();

                                SaldoRemanente = (SaldoRemanente - InteresPagado).NoDecimals();

                            }

                            //  Pago Capital

                            if (amortizacion.SaldoPendienteCapital > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente > CapitalAPagar)
                                {
                                    CapitalPagado = CapitalAPagar;
                                }
                                else
                                {
                                    CapitalPagado = SaldoRemanente;
                                }
                                Pago = new CreDatosPago
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = CapitalPagado,
                                    CanalPago = CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 1 // Capital
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _context.CrePagoAmortizacion.Add(PagoAmortizacion);

                                Credito.CapitalPagado = Credito.CapitalPagado.NoDecimals() + CapitalPagado;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId.Value;

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital.NoDecimals() - CapitalPagado;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.Modified_User = UserId.Value;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _context.SaveChanges();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado).NoDecimals();

                            }

                        }

                    }

                    if (SaldoRemanente > 0)
                    {
                        Credito.CapitalPagado = Credito.CapitalPagado.NoDecimals() + SaldoRemanente;
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        _context.SaveChanges();

                    }

                    if (Credito.InteresPagado >= Credito.TotalIntereses && Credito.CapitalPagado >= Credito.TotalCapital)
                    {
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        _context.SaveChanges();
                    }

                    if (Credito.CapitalPagado >= Credito.TotalCapital && Credito.InteresPagado >= Credito.TotalIntereses)
                    {
                        Credito.Activo = false;
                        Credito.Estatus = EstatusCredito.TerminadoCorrecto;
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        _context.SaveChanges();
                    }

                    var CreSAPOSCredito = new Model.CreSA_POS_Credito
                    {
                        SA_POSId = SA_POSId,
                        CreditoId = CreditoId
                    };

                    _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                    _context.SaveChanges();

                }


            }
            catch (Exception ex) { result = false; LogError(ex.Message, UserId.Value, 1); }
            return result;
        }

        public static CreditContratoEquipoVM ContratoCreditoDispositivo(int CreditoId, int CompanyId, Controller controlador, string View)
        {
            string template = string.Empty;
            CreditContratoEquipoVM CreditContratoEquipoVM = new CreditContratoEquipoVM();
            using (ERPContext _context = new ERPContext())
            {
                var Contrato = _context.CreParametros.Where(a => a.Categoria == "Contratos" && a.Nombre == "ContratoEquipo").FirstOrDefault();
                if (Contrato != null)
                {
                    template = Contrato.Valor;


                    var rel = _context.CreSAPOSCredito.FirstOrDefault(a => a.CreditoId == CreditoId);

                    if (rel != null) {

                        DateTime dt = DateTime.Now;

                        var PrimeraAmortizacion = rel.Credito.Amortizaciones.Where(a => a.CreditoId_FK == CreditoId).OrderBy(a => a.FechaVencim).FirstOrDefault();
                        var UltimaAmortizacion = rel.Credito.Amortizaciones.Where(a => a.CreditoId_FK == CreditoId).OrderByDescending(a => a.FechaVencim).FirstOrDefault();
                        var PagoSemanal = (PrimeraAmortizacion.Capital + PrimeraAmortizacion.Intereses);


                        CreditPlantillaContratoEquipoVM vm = new CreditPlantillaContratoEquipoVM();
                        vm.ClienteCorreo = rel.Credito.Cliente.Email;
                        vm.ClienteCURP = rel.Credito.Cliente.CURP;
                        vm.ClienteDireccion = rel.Credito.Cliente.DireccionCompleta;
                        vm.ClienteNombre = rel.Credito.Cliente.NombreCompleto;
                        vm.ClienteTelefono = rel.Credito.Cliente.Telefono;
                        vm.CreditoId = rel.CreditoId.ToString("D8");
                        vm.Enganche = string.Empty;
                        if (rel.Credito.MontoPagoInicial != null)
                        {
                            vm.Enganche = rel.Credito.MontoPagoInicial.Value.ToString("C");
                        }
                        vm.FechaCompra = rel.SA_POS.Created_Date.ToString("dd/MM/yyyy");
                        vm.FechaPrimerPago = PrimeraAmortizacion.FechaVencim.ToString("dd/MM/yyyy");
                        vm.MontoFinanciado = 0.ToString("C");
                        vm.MontoPrimerPago = PrimeraAmortizacion.MontoTotal.ToString("C");
                        vm.Plazos = rel.Credito.Amortizaciones.Count().ToString();

                        vm.PagoSemanal = PagoSemanal.ToString("C");
                        vm.CantidadTotal = rel.SA_POS.Total.ToString("C");
                        vm.CantidadTotalConLetra = NumberToText_ES.Convert(rel.SA_POS.Total, false, "MN", "MXN").ToUpper();
                        vm.PagoSemanalConLetra = NumberToText_ES.Convert(PagoSemanal, false, "MN", "MXN").ToUpper();

                        vm.FechaActual = dt.ToString("dd/MM/yyyy");
                        vm.DiaActual = dt.ToString("dd");
                        vm.MesActual = dt.ToString("MMMM").CapitalizeFirstLetter();
                        vm.AnioActual = dt.ToString("yyyy");
                        vm.DiaFinal = UltimaAmortizacion.FechaVencim.ToString("dd");
                        vm.MesFinal = UltimaAmortizacion.FechaVencim.ToString("MMMM").CapitalizeFirstLetter();
                        vm.AnioFinal = UltimaAmortizacion.FechaVencim.ToString("yyyy");
                        vm.FechaUltimoPago = UltimaAmortizacion.FechaVencim.ToString("dd/MM/yyyy");

                        vm.PagoTotalCredito = (rel.Credito.TotalCapital + rel.Credito.TotalIntereses + rel.Credito.MontoPagoInicial).Value.ToString("C"); // 2025-10-28


                        template = template.ReplacePlaceholders(vm);

                    }


                    CreditContratoEquipoVM.TextoContrato = template;

                    PDFResult Builder;
                    Builder = new PDFResult(controlador, View, CreditContratoEquipoVM);
                    CreditContratoEquipoVM.PDFResult = Builder;


                }
            }
            return CreditContratoEquipoVM;
        }

        public static CreditContratoEquipoVM ContratoCreditoDispositivo(int CreditoId, List<_Amortizacion> Amortizaciones, DatosEquipo DatosEquipo, Controller controlador, string View, DateTime? FechaEmision = null)
        {
            string template = string.Empty;
            CreditContratoEquipoVM CreditContratoEquipoVM = new CreditContratoEquipoVM();
            using (ERPContext _context = new ERPContext())
            {
                var Contrato = _context.CreParametros.Where(a => a.Categoria == "Contratos" && a.Nombre == "ContratoEquipo").FirstOrDefault();
                if (Contrato != null)
                {
                    template = Contrato.Valor;

                    var Credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);

                    decimal TasaImpuestoIva = 0;

                    if (Credito != null) {

                        var ParametroIVA = _context.Parameter.Where(a => a.Category == "Admin" && a.Name == "IVA").FirstOrDefault();
                        if (ParametroIVA != null) {
                            TasaImpuestoIva = (Convert.ToDecimal(ParametroIVA.Value.ToString()) / 100) + 1;
                        }

                        var TotalIncluyendoIVA = DatosEquipo.Subtotal;
                        var TotalSinIVA = TotalIncluyendoIVA / TasaImpuestoIva;
                        var IVA = TotalIncluyendoIVA - TotalSinIVA;

                        var Subtotal = TotalSinIVA.ToString("C");
                        var Total = TotalIncluyendoIVA.ToString("C");

                        DateTime dt = DateTime.Now;
                        if (FechaEmision != null)
                        {
                            dt = FechaEmision.Value;
                        }


                        var PrimeraAmortizacion = Amortizaciones.OrderBy(a => a.FechaVencimiento).FirstOrDefault();
                        var UltimaAmortizacion = Amortizaciones.OrderByDescending(a => a.FechaVencimiento).FirstOrDefault();
                        var PagoSemanal = PrimeraAmortizacion.PagoSemanal;
                        var CantidadTotal = Amortizaciones.Sum(a => a.PagoSemanal);
                        
                        //int semanas = Amortizaciones.Count();
                        //decimal PagoTotalCredito = 0;
                        //var Amortizacion = Credito.Amortizaciones.FirstOrDefault();
                        //if (PrimeraAmortizacion != null)
                        //{
                        //    PagoTotalCredito = (Amortizacion.Capital * semanas) + (Amortizacion.Intereses * semanas) + Convert.ToDecimal(Credito.MontoPagoInicial); // 2025-10-28
                        //}


                        CreditPlantillaContratoEquipoVM vm = new CreditPlantillaContratoEquipoVM();
                        vm.ClienteCorreo = Credito.Cliente.Email;
                        vm.ClienteCURP = Credito.Cliente.CURP;
                        vm.ClienteDireccion = Credito.Cliente.DireccionCompleta;
                        vm.ClienteNombre = Credito.Cliente.NombreCompleto;
                        vm.ClienteTelefono = Credito.Cliente.Telefono;
                        vm.CreditoId = CreditoId.ToString("D8");
                        vm.PagoInicial = DatosEquipo.Enganche.ToString("C");
                        vm.FechaCompra = dt.ToString("dd/MM/yyyy");
                        vm.FechaPrimerPago = PrimeraAmortizacion.FechaVencimiento.ToString("dd/MM/yyyy");
                        vm.MontoFinanciado = 0.ToString("C");
                        vm.MontoPrimerPago = PagoSemanal.ToString("C");
                        vm.Plazos = Amortizaciones.Count().ToString();

                        vm.PagoSemanal = PagoSemanal.ToString("C");
                        vm.CantidadTotal = CantidadTotal.ToString("C");
                        vm.CantidadTotalConLetra = NumberToText_ES.Convert(CantidadTotal, false, "MN", "MXN").ToUpper();
                        vm.PagoSemanalConLetra = NumberToText_ES.Convert(PagoSemanal, false, "MN", "MXN").ToUpper();

                        vm.FechaActual = dt.ToString("dd/MM/yyyy");
                        vm.DiaActual = dt.ToString("dd");
                        vm.MesActual = dt.ToString("MMMM").CapitalizeFirstLetter();
                        vm.AnioActual = dt.ToString("yyyy");
                        vm.DiaFinal = UltimaAmortizacion.FechaVencimiento.ToString("dd");
                        vm.MesFinal = UltimaAmortizacion.FechaVencimiento.ToString("MMMM").CapitalizeFirstLetter();
                        vm.AnioFinal = UltimaAmortizacion.FechaVencimiento.ToString("yyyy");
                        vm.FechaUltimoPago = UltimaAmortizacion.FechaVencimiento.ToString("dd/MM/yyyy");
                        vm.InteresOrdinario = (Convert.ToDecimal(Credito.InteresOrdinarioAnual) / 100).ToString("P");

                        vm.IMEI = DatosEquipo.IMEI;
                        vm.Equipo = DatosEquipo.DescripcionEquipo;
                        vm.PrecioCompra = DatosEquipo.Subtotal.ToString("C");

                        vm.Total = Total;
                        vm.Subtotal = Subtotal;
                        vm.IVA = IVA.ToString("C");
                        var IVAPAgoSemanal = (PagoSemanal - (PagoSemanal / TasaImpuestoIva));
                        vm.PagoSemanalSinIVA = (PagoSemanal - IVAPAgoSemanal).ToString("C");
                        
                        vm.PagoTotalCredito = DatosEquipo.PagoTotalCredito.ToString("C"); // 2025-10-28


                        template = template.ReplacePlaceholders(vm);


                        CreditContratoEquipoVM.TextoContrato = template;

                        PDFResult Builder;
                        Builder = new PDFResult(controlador, View, CreditContratoEquipoVM);
                        CreditContratoEquipoVM.PDFResult = Builder;

                    }


                }
            }
            return CreditContratoEquipoVM;
        }

        public static CreditReciboCompraVM ReciboCompra(int SA_POSId, Controller controlador, string View)
        {
            CreditReciboCompraVM result = new CreditReciboCompraVM();

            using (ERPContext _context = new ERPContext())
            {
                var Contrato = _context.CreParametros.Where(a => a.Categoria == "CreditPOS" && a.Nombre == "ReciboCompraEquipo").FirstOrDefault();
                if (Contrato != null)
                {
                    CreditPlantillaReciboCompraVM vm = new CreditPlantillaReciboCompraVM();
                    var rel = _context.CreSAPOSCredito.Where(a => a.SA_POSId == SA_POSId).FirstOrDefault();
                    if (rel != null)
                    {

                        var credito = rel.Credito;
                        var venta = rel.SA_POS;
                        var MontoFinanciado = venta.Total - Convert.ToDecimal(credito.MontoPagoEnganche);
                        var dispositivo = credito.Dispositivos?.FirstOrDefault();

                        var Equipo = rel.SA_POS.SA_POSItems.FirstOrDefault(a => a.SA_POSId_FK == SA_POSId);

                        var PrimeraAmortizacion = rel.Credito.Amortizaciones.Where(a => a.CreditoId_FK == credito.Id).OrderBy(a => a.FechaVencim).FirstOrDefault();
                        var UltimaAmortizacion = rel.Credito.Amortizaciones.Where(a => a.CreditoId_FK == credito.Id).OrderByDescending(a => a.FechaVencim).FirstOrDefault();
                        var PagoSemanal = (PrimeraAmortizacion.Capital + PrimeraAmortizacion.Intereses);
                        var CantidadTotal = rel.Credito.TotalCredito;

                        if (credito != null)
                        {
                            result.CreditoId = credito.Id.ToString("D8");

                            vm.ClienteNombre = credito.Cliente.NombreCompleto;
                            vm.ClienteTelefono = credito.Cliente.Telefono;
                            vm.CreditoId = credito.Id.ToString("D8");
                            vm.CURP = credito.Cliente.CURP;
                            vm.Enganche = credito.MontoPagoInicial.Value.NoDecimals().ToString("C");
                            vm.MontoPagoInicial = credito.MontoPagoInicial.Value.NoDecimals().ToString("C");

                            vm.VendedorNombre = credito.Vendedor.FullName;

                            vm.FechaPrimerPago = credito.Amortizaciones.OrderBy(a => a.Id).FirstOrDefault().FechaVencim.ToString("dd/MM/yyyy");
                            vm.MontoPrimerPago = credito.Amortizaciones.OrderBy(a => a.Id).FirstOrDefault().MontoTotal.NoDecimals().ToString("C");

                            vm.Plazos = credito.SemanasPlazo.ToString();

                        }
                        vm.Equipo = Equipo == null ? string.Empty : Equipo.Article.GetFullName_POS;
                        vm.FechaCompra = venta.Created_Date.ToString();
                        if (dispositivo != null) {
                            vm.IMEI = dispositivo.IMEI1;
                        }
                        vm.PagoSemanal = PagoSemanal.NoDecimals().ToString("C");
                        vm.PrecioCompra = venta.Total.NoDecimals().ToString("C");
                        vm.TotalCredito = CantidadTotal.NoDecimals().ToString("C");
                        vm.Sucursal = rel.SA_POS.Warehouse.Name;

                        var logoPath = (credito.Company == null ? "" : "/Files/" + credito.Company.Id + "/LoginConfig/" + (credito.Company.LogoUrl ?? ""));

                        if (string.IsNullOrEmpty(logoPath))
                            logoPath = "~/Content/img/logo.png";
                        else
                        {
                            if (!System.IO.File.Exists(HttpContext.Current.Server.MapPath(logoPath)))
                                logoPath = "~/Content/img/logo.png";
                        }

                        var rutaImagen = HttpContext.Current.Server.MapPath(logoPath);

                        vm.Logo = "<img src='" + rutaImagen + "' width='150' height='80' />";

                        var PlantillaReciboCompra = CreditParams.ParamValueString("CreditPOS", "ReciboCompraEquipo");
                        result.HtmlContent = PlantillaReciboCompra.ReplacePlaceholders(vm);

                        PDFResult Builder;
                        Builder = new PDFResult(controlador, View, result, true, 550, 120, 0, 0, 3, 3);
                        result.PDFResult = Builder;

                    }
                }
            }
            return result;
        }

        public static POS_CreditoTotalVM CreditoAsociado(int SA_POSId)
        {
            POS_CreditoTotalVM result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var rel = _context.CreSAPOSCredito.FirstOrDefault(a => a.SA_POSId == SA_POSId);
                    if (rel != null)
                    {
                        result = new POS_CreditoTotalVM
                        {
                            CreditoId = rel.CreditoId
                        };
                    }
                }
            }
            catch { result = null; }
            return result;
        }

        public static bool PuedeDevolverse(int SA_POSId)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var rel = _context.CreSAPOSCredito.FirstOrDefault(a => a.SA_POSId == SA_POSId);
                    if (rel != null)
                    {
                        if (rel.Credito != null)
                        {
                            var folio = _context.CreFoliosAutorizacion.FirstOrDefault(a => a.CancelacionCredito.CreditoId_FK == rel.CreditoId && a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado);
                            if (folio != null)
                            {
                                result = true;
                            }
                        }
                    }
                }
            }
            catch { result = false; }
            return result;

        }

        public static void CopyStream(Stream stream, string destPath)
        {
            using (var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fileStream);
                fileStream.Flush();
                fileStream.Close();
            }
        }

        public static void LogError(string ErrorDescription, int UserId, int CurrentCompanyId, string ControllerName = "")
        {
            using (ERPContext _context = new ERPContext())
            {
                Model.ErrorLog err = new Model.ErrorLog
                {
                    AppName = "ERP",
                    CompanyId = CurrentCompanyId,
                    ErrorDescription = ErrorDescription,
                    Created_Date = DateTime.Now,
                    Created_User = UserId,
                    ControllerName = ControllerName
                };
                _context.ErrorLog.Add(err);
                _context.SaveChanges();
            }
        }

        public static DateTime FechaPrimerAmortizacion(int DiaPago, string FechaActual = "")
        {
            DateTime dt = string.IsNullOrEmpty(FechaActual) ? DateTime.Now : Convert.ToDateTime(FechaActual);
            var _DiaPago = (DayOfWeek)Enum.ToObject(typeof(DayOfWeek), DiaPago);
            DateTime FechaPrimerAmortizacion = dt.NextDayOfWeek(_DiaPago);


            if (FechaPrimerAmortizacion.Month == dt.Month && FechaPrimerAmortizacion.Day == dt.Day && FechaPrimerAmortizacion.Year == dt.Year)
            {
                FechaPrimerAmortizacion = FechaPrimerAmortizacion.AddDays(7);
            } else
            {
                int DiasDiferencia = CreditParams.ParamValueInteger("ParametrosGenerales", "DiasDiferenciaCompraPrimerPago");

                long dias = Math.Abs(FechaPrimerAmortizacion.DateDiff("day", dt));
                if (dias < DiasDiferencia)
                {
                    FechaPrimerAmortizacion = FechaPrimerAmortizacion.AddDays(DiasDiferencia);
                    FechaPrimerAmortizacion = FechaPrimerAmortizacion.NextDayOfWeek(_DiaPago);
                }
            }
            return FechaPrimerAmortizacion;

        }

        public static DateTime FechaProximaDelDia(int DiaSemana, string FechaActual = "")
        {
            DateTime fechaBase = string.IsNullOrEmpty(FechaActual) ? DateTime.Now.Date : Convert.ToDateTime(FechaActual).Date;
            DayOfWeek diaObjetivo = (DayOfWeek)Enum.ToObject(typeof(DayOfWeek), DiaSemana);

            int diasParaSumar = ((int)diaObjetivo - (int)fechaBase.DayOfWeek + 7) % 7;
            diasParaSumar = diasParaSumar == 0 ? 7 : diasParaSumar; 

            return fechaBase.AddDays(diasParaSumar);
        }

        public static string NombreClienteCredito(int CreditoId)
        {
            string result = string.Empty;
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    result = credito.Cliente.NombreCompleto;
                }
            }
            return result;
        }

        public static string CLABE_STP(int CreditoId)
        {
            string result = string.Empty;
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    result = credito.stpClabe;
                }
            }
            return result;
        }

        public static int? TipoDeVenta(int CreditoId)
        {
            int? result = 0;
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    //result = CreditParams.ParamValueInteger("TipoVenta", credito.Tipo.ToString());
                    result = credito.RetailTypeSaleId_FK;//  CreditParams.ParamValueInteger("TipoVenta", credito.Tipo.ToString());
                }
            }
            return result;
        }

        public static int IdClienteCredito(int CreditoId, int WarehouseId)
        {
            int result = 0;
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.Where(a => a.Id == CreditoId && a.WarehouseId_FK == WarehouseId).FirstOrDefault();
                if (credito != null)
                {
                    result = credito.Cliente.Id;
                }
            }
            return result;
        }

        public static int IdClienteCredito(int CreditoId)
        {
            int result = 0;
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    result = credito.Cliente.Id;
                }
            }
            return result;
        }

        public static CreCliente_MetaMap MetaMap(int ClienteId)
        {
            CreCliente_MetaMap result = null;
            using (ERPContext _context = new ERPContext())
            {
                var metamap = _context.CreClienteMetaMap.Where(a => a.ClienteId == ClienteId).FirstOrDefault();
                if (metamap != null)
                {
                    result = new CreCliente_MetaMap
                    {
                        ClienteId = ClienteId,
                        MetaMapReferencia = metamap.MetaMapReferencia,
                        MetaMapReferenciaId = metamap.MetaMapReferenciaId
                    };
                }
            }
            return result;
        }

        public static async Task<bool> DesbloquearEquipo(int SA_POS_Id, int UserId, int CompanyId)
        {
            bool result = false;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);
                var imei = CreditInfo.IMEIBySale(SA_POS_Id);
                if (!string.IsNullOrEmpty(imei))
                {
                    //ISafeUEMService SafeUEM = new SafeUEMService();
                    IMultiCandadoService multiCandadoService = new MultiCandadoService();
                    //HttpResponseMessage response = await SafeUEM.OnlineUnLock(imei, UserId);

                    using (ERPContext _context = new ERPContext())
                    {
                        HttpResponseMessage response = await multiCandadoService.Unlock(_context, imei, CreditoId, UserId);
                        if (response != null)
                        {
                            result = (response.StatusCode == System.Net.HttpStatusCode.OK);
                        }
                    }

                }
            }
            catch (Exception ex) { CreditPOSHelper.LogError(ex.Message, UserId, CompanyId); result = false; }
            return result;
        }

        public static async Task<bool> DesvincularEquipo(int SA_POS_Id, int UserId, int CompanyId)
        {
            bool result = false;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var imei = CreditInfo.IMEIBySale(SA_POS_Id);
                var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);
                if (!string.IsNullOrEmpty(imei))
                {
                    //ISafeUEMService SafeUEM = new SafeUEMService();
                    IMultiCandadoService multiCandadoService = new MultiCandadoService();
                    //HttpResponseMessage response = await SafeUEM.Unenroll(imei, UserId);

                    using (ERPContext _context = new ERPContext())
                    {
                        HttpResponseMessage response = await multiCandadoService.Unenroll(_context, imei, CreditoId, UserId);
                        if (response != null)
                        {
                            result = (response.StatusCode == System.Net.HttpStatusCode.OK);
                        }
                    }

                }
            }
            catch (Exception ex) { CreditPOSHelper.LogError(ex.Message, UserId, CompanyId); result = false; }
            return result;
        }

        public static POS_CreditoTotalVM GetCreditoTotal(int CreditoId, int CurrentUserWarehouseId)
        {
            POS_CreditoTotalVM result = null;
            var ClienteId = Helpers.Credit.CreditPOSHelper.IdClienteCredito(CreditoId);
            if (ClienteId != 0)
            {
                result = new POS_CreditoTotalVM
                {
                    CreditoId = CreditoId,
                    ClienteId = ClienteId,
                    ClienteNombreCompleto = Helpers.Credit.CreditPOSHelper.NombreClienteCredito(CreditoId).ToUpper(),
                    MetaMap = Helpers.Credit.CreditPOSHelper.MetaMap(ClienteId)
                };
            }
            return result;
        }

        public static POS_CreditoTotalVM GetCreditoTotal(int CreditoId)
        {
            POS_CreditoTotalVM result = null;
            var ClienteId = Helpers.Credit.CreditPOSHelper.IdClienteCredito(CreditoId);
            if (ClienteId != 0)
            {
                result = new POS_CreditoTotalVM
                {
                    CreditoId = CreditoId,
                    ClienteId = ClienteId,
                    ClienteNombreCompleto = Helpers.Credit.CreditPOSHelper.NombreClienteCredito(CreditoId).ToUpper(),
                    MetaMap = Helpers.Credit.CreditPOSHelper.MetaMap(ClienteId),   
                };
            }
            return result;
        }

        public static string DescripcionEquipoCredito(int CreditoId, bool Swap = false)
        {
            string result = null;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                result = CreditInfo.DescripcionEquipoCredito(CreditoId, Swap);
            }
            catch { result = null; }
            return result;
        }

        public static POS_CreditoTotalVM CheckForVideoAgreementA(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        {

            POS_CreditoTotalVM result = null;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);

            using (ERPContext _context = new ERPContext()) {
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                if (credito != null)
                {
                    result = GetCreditoTotal(CreditoId, CurrentUserWarehouseId);
                    if (result != null)
                    {
                        var CreClienteMetaMap = _context.CreClienteMetaMap.FirstOrDefault(a => a.ClienteId == credito.ClienteId_FK);
                        if (CreClienteMetaMap != null)
                        {
                            result.VideoAgreementConfigurationId = string.Empty;
                            result.MetaMapVerificationId = CreClienteMetaMap.MetaMap.MetaMapVerification_Id;
                            int TipoVenta = Helpers.Credit.CreditParams.ParamValueInteger("TipoVenta", TipoAdquisicion.EquipoPropio.ToString());
                            if (RetailTypeSaleId == TipoVenta)
                            {
                                IMetaMapService MetaMap = new MetaMapService();
                                var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
                                {
                                    Monto = Monto,
                                    Nombre = result.ClienteNombreCompleto,
                                    NumeroCredito = result.CreditoId.ToString()
                                };
                                result.CreditStep = 4;
                                result.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
                                result.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");
                            }
                            else
                            {
                                result.MetaMap = null;
                            }
                        }
                    }

                }
            }

            return result;

        }

        public static POS_CreditoTotalVM SalesConfirmationProcess(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        {

            POS_CreditoTotalVM result = null;

            switch(CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider"))
            {
                case 0: // MetaMap

                    result = SalesConfirmationMetaMap(SA_POS_Id, RetailTypeSaleId, Monto, CurrentUserWarehouseId);
                    break;

                case 1: // Truora

                    result = SalesConfirmationTruora(SA_POS_Id, RetailTypeSaleId, Monto, CurrentUserWarehouseId);
                    break;

                default:
                    break;
            }

            return result;

        }

        public static POS_CreditoTotalVM SalesConfirmationMetaMap(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        {

            POS_CreditoTotalVM result = null;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);

            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                if (credito != null)
                {
                    result = GetCreditoTotal(CreditoId, CurrentUserWarehouseId);
                    if (result != null)
                    {

                        result.MetaMapVerificationId = string.Empty;
                        result.VideoAgreementConfigurationId = string.Empty;
                        //int TipoVenta = Helpers.Credit.CreditParams.ParamValueInteger("TipoVenta", TipoAdquisicion.EquipoPropio.ToString());

                        IMetaMapService MetaMap = new MetaMapService();

                        var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, 1, null);
                        result.MetaMapReferenciaId = referencia.Id;
                        result.MetaMapReferencia = referencia.Referencia;
                        var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
                        {
                            Monto = Monto,
                            Nombre = result.ClienteNombreCompleto,
                            NumeroCredito = result.CreditoId.ToString()
                        };
                        result.CreditStep = 4;
                        result.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
                        result.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");

                    }

                }
            }

            return result;

        }

        //public static POS_CreditoTotalVM SalesConfirmationMetaMapSoriana(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId)
        //{

        //    POS_CreditoTotalVM result = null;
        //    ICreditInfoService CreditInfo = new CreditInfoService();
        //    var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);

        //    using (ERPContext _context = new ERPContext())
        //    {
        //        var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
        //        if (credito != null)
        //        {
        //            result = GetCreditoTotal(CreditoId);
        //            if (result != null)
        //            {

        //                result.MetaMapVerificationId = string.Empty;
        //                result.VideoAgreementConfigurationId = string.Empty;
        //                //int TipoVenta = Convert.ToInt32(credito.RetailTypeSaleId_FK);// Helpers.Credit.CreditParams.ParamValueInteger("TipoVenta", TipoAdquisicion.EquipoPropio.ToString());

        //                IMetaMapService MetaMap = new MetaMapService();

        //                var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, 1, null);
        //                result.MetaMapReferenciaId = referencia.Id;
        //                result.MetaMapReferencia = referencia.Referencia;
        //                var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
        //                {
        //                    Monto = Monto,
        //                    Nombre = result.ClienteNombreCompleto,
        //                    NumeroCredito = result.CreditoId.ToString()
        //                };
        //                result.CreditStep = 4;
        //                result.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
        //                result.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");
        //                result.MetaMapVideoInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
        //                result.MetaMapVideoAttempts = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");

        //            }

        //        }
        //    }

        //    return result;

        //}

        public static POS_CreditoTotalVM SalesConfirmationTruora(int SA_POS_Id, int RetailTypeSaleId, decimal Monto, int CurrentUserWarehouseId, bool Soriana = false)
        {
            POS_CreditoTotalVM result = null;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var CreditoId = CreditInfo.CreditoIdPorVentaId(SA_POS_Id);
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == CreditoId);
                if (credito != null)
                {
                    result = GetCreditoTotal(CreditoId, CurrentUserWarehouseId);
                    if (result != null)
                    {

                        result.MetaMapVerificationId = string.Empty;
                        result.VideoAgreementConfigurationId = string.Empty;

                        IMetaMapService MetaMap = new MetaMapService();

                        var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, 1, null);
                        result.MetaMapReferenciaId = referencia.Id;
                        result.MetaMapReferencia = referencia.Referencia;
                        var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
                        {
                            Monto = Monto,
                            Nombre = result.ClienteNombreCompleto,
                            NumeroCredito = result.CreditoId.ToString()
                        };
                        result.CreditStep = 4;
                        result.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
                        result.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");

                    }

                }
            }
            return result;
        }

        public static bool CancelarCredito(int CreditoId, int? SA_POSId = null)
        {
            bool result = false;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        if (!string.IsNullOrEmpty(credito.ClubPagoReferencia))
                        {
                            ICreditInfoService CreditInfo = new CreditInfoService();
                            var IMEI = CreditInfo.IMEIByCredit(CreditoId);
                            //ISafeUEMService SafeUEM = new SafeUEMService();
                            IMultiCandadoService multiCandadoService = new MultiCandadoService();
                            //  Desbloquear equipo
                            //SafeUEM.OnlineUnLock(IMEI);
                            multiCandadoService.Unlock(_context, IMEI, credito.Id);
                            credito.Estatus = EstatusCredito.TerminadoCancelado;
                            credito.Activo = false;

                            var dispositivos = _context.CreDispositivo.Where(a => a.CreditoId_FK == CreditoId);
                            if (dispositivos != null)
                            {
                                foreach(var dispositivo in dispositivos)
                                {
                                    dispositivo.Estatus = EstatusDispositivo.Inactivo;
                                    dispositivo.Modified_User = 1;
                                    dispositivo.Modified_Date = DateTime.Now;
                                }
                            }
                            _context.SaveChanges();
                            result = true;
                        }
                        else
                        {
                            var folio = _context.CreFoliosAutorizacion.Where(a => a.CancelacionCredito.CreditoId_FK == CreditoId && a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado).FirstOrDefault();
                            if (folio != null)
                            {
                                ICreditInfoService CreditInfo = new CreditInfoService();
                                var IMEI = CreditInfo.IMEIByCredit(CreditoId);
                                //ISafeUEMService SafeUEM = new SafeUEMService();
                                IMultiCandadoService multiCandadoService = new MultiCandadoService();
                                //  Desbloquear equipo
                                //SafeUEM.OnlineUnLock(IMEI);
                                multiCandadoService.Unlock(_context, IMEI, credito.Id);
                                folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                switch (folio.Tipo)
                                {
                                    case TipoFolioAutorizacion.CancelacionCredito:
                                        credito.Estatus = EstatusCredito.TerminadoCancelado;
                                        break;
                                    case TipoFolioAutorizacion.DevolucionCredito:
                                        credito.Estatus = EstatusCredito.TerminadoDevolucion;
                                        break;
                                    default:
                                        break;
                                }
                                credito.Activo = false;
                                _context.SaveChanges();
                                result = true;
                            }

                        }

                        // 2026-02-25
                        // Almacenar el Id de la transacción generada en POS
                        if (SA_POSId != null)
                        {
                            var CreSAPOSCredito = new Model.CreSA_POS_Credito
                            {
                                SA_POSId = SA_POSId.Value,
                                CreditoId = CreditoId
                            };
                            _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                            _context.SaveChanges();

                        }

                    }
                }
            }
            catch { result = false; }
            return result;
        }

        public static bool DevolverCredito(int CreditoId, int? SA_POSId = null)
        {
            bool result = false;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {
                        if (!string.IsNullOrEmpty(credito.ClubPagoReferencia))
                        {
                            ICreditInfoService CreditInfo = new CreditInfoService();
                            var IMEI = CreditInfo.IMEIByCredit(CreditoId);
                            //ISafeUEMService SafeUEM = new SafeUEMService();
                            IMultiCandadoService multiCandadoService = new MultiCandadoService();
                            //  Desbloquear equipo
                            //SafeUEM.OnlineUnLock(IMEI);
                            multiCandadoService.Unlock(_context, IMEI, credito.Id);
                            credito.Estatus = EstatusCredito.TerminadoDevolucion;
                            credito.Activo = false;

                            var dispositivos = _context.CreDispositivo.Where(a => a.CreditoId_FK == CreditoId);
                            if (dispositivos != null)
                            {
                                foreach (var dispositivo in dispositivos)
                                {
                                    dispositivo.Estatus = EstatusDispositivo.Inactivo;
                                    dispositivo.Modified_User = 1;
                                    dispositivo.Modified_Date = DateTime.Now;
                                }
                            }
                            _context.SaveChanges();
                            result = true;
                        }
                        else
                        {
                            var folio = _context.CreFoliosAutorizacion.Where(a => a.CancelacionCredito.CreditoId_FK == CreditoId && a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado).FirstOrDefault();
                            if (folio != null)
                            {
                                ICreditInfoService CreditInfo = new CreditInfoService();
                                var IMEI = CreditInfo.IMEIByCredit(CreditoId);
                                //ISafeUEMService SafeUEM = new SafeUEMService();
                                IMultiCandadoService multiCandadoService = new MultiCandadoService();
                                //  Desbloquear equipo
                                //SafeUEM.OnlineUnLock(IMEI);
                                multiCandadoService.Unlock(_context, IMEI, credito.Id);
                                folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                switch (folio.Tipo)
                                {
                                    case TipoFolioAutorizacion.CancelacionCredito:
                                        credito.Estatus = EstatusCredito.TerminadoCancelado;
                                        break;
                                    case TipoFolioAutorizacion.DevolucionCredito:
                                        credito.Estatus = EstatusCredito.TerminadoDevolucion;
                                        break;
                                    default:
                                        break;
                                }
                                credito.Activo = false;
                                _context.SaveChanges();
                                result = true;
                            }

                        }

                        // 2026-02-25
                        // Almacenar el Id de la transacción generada en POS
                        if (SA_POSId != null)
                        {
                            var CreSAPOSCredito = new Model.CreSA_POS_Credito
                            {
                                SA_POSId = SA_POSId.Value,
                                CreditoId = CreditoId
                            };
                            _context.CreSAPOSCredito.Add(CreSAPOSCredito);
                            _context.SaveChanges();

                        }

                    }
                }
            }
            catch { result = false; }
            return result;
        }

        public static IEnumerable<SelectListItem> Sucursales(int? CompanyId, bool? Active, int? Current, int? PlazaId)
        {

            using (ERPContext _context = new ERPContext())
            {

                var Warehouse = _context.Warehouse
                .Where(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && (Current == null || a.Id == Current)
                    && (PlazaId == null || a.Cat_PlazaId_FK == PlazaId)
                );

                foreach (var item in Warehouse.OrderBy(o => o.Code))
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString(),
                        Selected = Current == item.Id,
                    };
                }
            }

        }

        public static CreClienteCreditosVM BusquedaCliente(string CURP, string Phone, string Credit, int CurrentUserId, int CurrentUserWarehouseId, int CurrentCompanyId, bool Activos = true)
        {

            //ActualizarCreditosCaducados();

            CreClienteCreditosVM vm = null;

            try
            {

                CreCredito _credito = null;
                CreCliente cliente = null;

                using (ERPContext _context = new ERPContext())
                {
                    // Se intenta buscar un crédito
                    if (!string.IsNullOrEmpty(Credit))
                    {
                        int CreditId = Convert.ToInt32(Credit);
                        _credito = _context.CreCredito.Where(a => a.Id == CreditId && a.Activo && a.WarehouseId_FK == CurrentUserWarehouseId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (_credito != null)
                        {
                            // Se encontró el crédito más reciente. Obtener el cliente.
                            cliente = _context.CreCliente.Where(a => a.Id == _credito.ClienteId_FK).FirstOrDefault();
                        }
                    }

                    // Si no se tiene el cliente

                    if (cliente == null)
                    {
                        // Buscar cliente por CURP
                        if (!string.IsNullOrEmpty(CURP))
                        {
                            cliente = _context.CreCliente.Where(
                                a => a.CURP.Trim() == CURP.Trim()).FirstOrDefault();
                        }

                        // Buscar cliente por teléfono registrado
                        if (!string.IsNullOrEmpty(Phone))
                        {
                            cliente = _context.CreCliente.Where(
                               a => a.Telefono.Trim() == Phone.Trim()).FirstOrDefault();
                        }
                    }

                    // Si se tiene el cliente pero no el crédito, buscar el crédito más reciente para el cliente obtenido previamente
                    if (cliente != null && _credito == null)
                    {
                        _credito = _context.CreCredito.Where(a => a.Cliente.CURP == cliente.CURP && a.Activo && a.WarehouseId_FK == CurrentUserWarehouseId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    }

                    // ¿Se tiene cliente y crédito?
                    if (cliente != null && _credito != null)
                    {

                        vm = new CreClienteCreditosVM();
                        vm.CURP = cliente.CURP;
                        vm.Cliente = new CreClienteVM(cliente);

                        ICreditInfoService CreditInfo = new CreditInfoService();

                        CreCreditoVM CreCreditoVM = new CreCreditoVM(_credito);
                        CreCreditoVM.SucursalNombre = _credito.Warehouse.Name;
                        var FolioAutorizacion = CreditInfo.FolioAutorizacion(_credito.Id);
                        if (FolioAutorizacion != null)
                        {
                            CreCreditoVM.FolioAutorizacion = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacionEstatus = FolioAutorizacion.EstatusAprobacion;

                            CreCreditoVM.FolioAutorizacion_Id = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacion_Estatus = FolioAutorizacion.EstatusAprobacion;
                            CreCreditoVM.FolioAutorizacion_Tipo = FolioAutorizacion.Tipo;
                        }
                        CreCreditoVM.PuedeCambiarse = CreditInfo.PuedeCambiarse(_credito.Id);
                        CreCreditoVM.PuedeCancelarse = CreditInfo.PuedeCancelarse(_credito.Id);
                        CreCreditoVM.PuedeDevolverse = CreditInfo.PuedeDevolverse(_credito.Id);
                        CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(_credito.Id);

                        vm.Creditos.Add(CreCreditoVM);


                    }

                }

            }
            catch (Exception ex) { LogError(ex.Message, CurrentUserId, CurrentCompanyId); vm = null; }

            return vm;
        }

        public static CreClienteCreditosVM BusquedaCliente(string CURP, string Phone, string Credit, int CurrentUserId, List<int> WarehouseList, int CurrentCompanyId, bool Activos = true)
        {

            //ActualizarCreditosCaducados();

            CreClienteCreditosVM vm = null;

            try
            {

                CreCredito _credito = null;
                CreCliente cliente = null;

                using (ERPContext _context = new ERPContext())
                {
                    // Se intenta buscar un crédito
                    if (!string.IsNullOrEmpty(Credit))
                    {
                        int CreditId = Convert.ToInt32(Credit);
                        _credito = _context.CreCredito.Where(a => a.Id == CreditId && a.Activo && WarehouseList.Contains(a.WarehouseId_FK) && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (_credito != null)
                        {
                            // Se encontró el crédito más reciente. Obtener el cliente.
                            cliente = _context.CreCliente.Where(a => a.Id == _credito.ClienteId_FK).FirstOrDefault();
                        }
                    }

                    // Si no se tiene el cliente

                    if (cliente == null)
                    {
                        // Buscar cliente por CURP
                        if (!string.IsNullOrEmpty(CURP))
                        {
                            cliente = _context.CreCliente.Where(
                                a => a.CURP.Trim() == CURP.Trim()).FirstOrDefault();
                        }

                        // Buscar cliente por teléfono registrado
                        if (!string.IsNullOrEmpty(Phone))
                        {
                            cliente = _context.CreCliente.Where(
                               a => a.Telefono.Trim() == Phone.Trim()).FirstOrDefault();
                        }
                    }

                    // Si se tiene el cliente pero no el crédito, buscar el crédito más reciente para el cliente obtenido previamente
                    if (cliente != null && _credito == null)
                    {
                        _credito = _context.CreCredito.Where(a => a.Cliente.CURP == cliente.CURP && a.Activo && WarehouseList.Contains(a.WarehouseId_FK) && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    }

                    // ¿Se tiene cliente y crédito?
                    if (cliente != null && _credito != null)
                    {

                        vm = new CreClienteCreditosVM();
                        vm.CURP = cliente.CURP;
                        vm.Cliente = new CreClienteVM(cliente);

                        ICreditInfoService CreditInfo = new CreditInfoService();

                        CreCreditoVM CreCreditoVM = new CreCreditoVM(_credito);
                        CreCreditoVM.SucursalNombre = _credito.Warehouse.Name;
                        var FolioAutorizacion = CreditInfo.FolioAutorizacion(_credito.Id);
                        if (FolioAutorizacion != null)
                        {
                            CreCreditoVM.FolioAutorizacion = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacionEstatus = FolioAutorizacion.EstatusAprobacion;

                            CreCreditoVM.FolioAutorizacion_Id = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacion_Estatus = FolioAutorizacion.EstatusAprobacion;
                            CreCreditoVM.FolioAutorizacion_Tipo = FolioAutorizacion.Tipo;
                        }
                        CreCreditoVM.PuedeCambiarse = CreditInfo.PuedeCambiarse(_credito.Id);
                        CreCreditoVM.PuedeCancelarse = CreditInfo.PuedeCancelarse(_credito.Id);
                        CreCreditoVM.PuedeDevolverse = CreditInfo.PuedeDevolverse(_credito.Id);
                        CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(_credito.Id);

                        vm.Creditos.Add(CreCreditoVM);


                    }

                }

            }
            catch (Exception ex) { LogError(ex.Message, CurrentUserId, CurrentCompanyId); vm = null; }

            return vm;
        }

        public static CreClienteCreditosVM BusquedaCliente(string CURP, string Phone, string Credit, int CurrentUserId, int CurrentCompanyId, bool Activos = true)
        {
            const string ESTATUS_PERMITIDOS = "Esta operación solo se permite en créditos preautorizados o activos. ";
            const string NO_PERMITIDO = "El estatus del crédito {0} es {1}. ";
            const string SUCURSAL_NO_ASIGNADA = "El usuario no tiene asignada la sucursal para el crédito ";
            const string CREDITO_NO_EXISTE= "No se encontró registro en la base de datos para el crédito ";
            const string CLIENTE_NO_EXISTE = "No se encontró registro de un cliente con los datos proporcionados. ";
            const string CREDITO_NO_CUMPLE_CRITERIO = "El cliente no tiene créditos que cumplan con el criterio para esta operación. ";

            string Error = string.Empty;
            CreClienteCreditosVM vm = new CreClienteCreditosVM { 
                Error = Error
            };

            try
            {

                CreCredito _credito = null;
                CreCliente cliente = null;
                bool OperacionPermitida = true;

                List<int> WarehouseList = UserWarehouses(CurrentUserId);

                using (ERPContext _context = new ERPContext())
                {
                    // Se intenta buscar un crédito
                    if (!string.IsNullOrEmpty(Credit))
                    {
                        int CreditId = Convert.ToInt32(Credit);
                        _credito = _context.CreCredito.Where(a => a.Id == CreditId).FirstOrDefault();
                        if (_credito == null)
                        {
                            Error = CREDITO_NO_EXISTE;
                        } else
                        {
                            OperacionPermitida = (_credito.Estatus == EstatusCredito.ActivoEnTiempo || _credito.Estatus == EstatusCredito.ActivoRetraso || _credito.Estatus == EstatusCredito.PreAutorizado);
                            if (!OperacionPermitida)
                            {
                                Error = ESTATUS_PERMITIDOS + NO_PERMITIDO;
                                Error = Error.Replace("{0}", _credito.Id.ToString("D8"));
                                Error = Error.Replace("{1}", _credito.Estatus.ToString());
                            }
                            else
                            {
                                cliente = _context.CreCliente.Where(a => a.Id == _credito.ClienteId_FK).FirstOrDefault();
                                if (!WarehouseList.Contains(_credito.WarehouseId_FK))
                                {
                                    Error = SUCURSAL_NO_ASIGNADA + CreditId.ToString("D8");
                                }

                            }
                        }
                    } else
                    {
                        // Buscar cliente por CURP
                        if (!string.IsNullOrEmpty(CURP))
                        {
                            cliente = _context.CreCliente.Where(
                                a => a.CURP.Trim() == CURP.Trim()).FirstOrDefault();
                        }

                        // Buscar cliente por teléfono registrado
                        if (!string.IsNullOrEmpty(Phone))
                        {
                            cliente = _context.CreCliente.Where(
                               a => a.Telefono.Trim() == Phone.Trim()).FirstOrDefault();
                        }
                    }

                    if (cliente == null && string.IsNullOrEmpty(Error))
                    {
                        Error = CLIENTE_NO_EXISTE;
                    }

                    // Si se tiene el cliente pero no el crédito, buscar el crédito más reciente para el cliente obtenido previamente
                    if (cliente != null && _credito == null)
                    {
                        _credito = _context.CreCredito.Where(a => a.Cliente.CURP == cliente.CURP && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (_credito == null)
                        {
                            Error = CREDITO_NO_CUMPLE_CRITERIO + ESTATUS_PERMITIDOS;
                        } else
                        {
                            if (!WarehouseList.Contains(_credito.WarehouseId_FK))
                            {
                                Error = SUCURSAL_NO_ASIGNADA + _credito.Id.ToString("D8");
                                _credito = null;
                            }
                        }
                    }

                    vm.Error = Error;

                    // ¿Se tiene cliente y crédito?
                    if (cliente != null && _credito != null && string.IsNullOrEmpty(Error))
                    {
                        vm.Error = null;
                        vm = new CreClienteCreditosVM();
                        vm.CURP = cliente.CURP;
                        vm.Cliente = new CreClienteVM(cliente);

                        ICreditInfoService CreditInfo = new CreditInfoService();

                        CreCreditoVM CreCreditoVM = new CreCreditoVM(_credito);
                        CreCreditoVM.SucursalNombre = _credito.Warehouse.Name;
                        var FolioAutorizacion = CreditInfo.FolioAutorizacion(_credito.Id);
                        if (FolioAutorizacion != null)
                        {
                            CreCreditoVM.FolioAutorizacion = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacionEstatus = FolioAutorizacion.EstatusAprobacion;

                            CreCreditoVM.FolioAutorizacion_Id = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacion_Estatus = FolioAutorizacion.EstatusAprobacion;
                            CreCreditoVM.FolioAutorizacion_Tipo = FolioAutorizacion.Tipo;
                        }
                        CreCreditoVM.PuedeCambiarse = CreditInfo.PuedeCambiarse(_credito.Id);
                        CreCreditoVM.PuedeCancelarse = CreditInfo.PuedeCancelarse(_credito.Id);
                        CreCreditoVM.PuedeDevolverse = CreditInfo.PuedeDevolverse(_credito.Id);
                        CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(_credito.Id);

                        vm.Creditos.Add(CreCreditoVM);

                    }


                }

            }
            catch (Exception ex) { LogError(ex.Message, CurrentUserId, CurrentCompanyId); vm.Error = ex.Message; }

            return vm;
        }

        public static CreCreditoVM BusquedaCredito(string CURP, string Phone, string Credit, int CurrentUserId, int CurrentCompanyId)
        {

            //ActualizarCreditosCaducados();

            CreCreditoVM vm = null;

            try
            {

                CreCredito _credito = null;
                CreCliente cliente = null;

                List<int> WarehouseList = UserWarehouses(CurrentUserId);

                using (ERPContext _context = new ERPContext())
                {
                    // Se intenta buscar un crédito
                    if (!string.IsNullOrEmpty(Credit))
                    {
                        int CreditId = Convert.ToInt32(Credit);
                        _credito = _context.CreCredito.Where(a => a.Id == CreditId && a.Activo && WarehouseList.Contains(a.WarehouseId_FK) && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (_credito != null)
                        {
                            // Se encontró el crédito más reciente. Obtener el cliente.
                            cliente = _context.CreCliente.Where(a => a.Id == _credito.ClienteId_FK).FirstOrDefault();
                        }
                    }

                    // Si no se tiene el cliente

                    if (cliente == null)
                    {
                        // Buscar cliente por CURP
                        if (!string.IsNullOrEmpty(CURP))
                        {
                            cliente = _context.CreCliente.Where(
                                a => a.CURP.Trim() == CURP.Trim()).FirstOrDefault();
                        }

                        // Buscar cliente por teléfono registrado
                        if (!string.IsNullOrEmpty(Phone))
                        {
                            cliente = _context.CreCliente.Where(
                               a => a.Telefono.Trim() == Phone.Trim()).FirstOrDefault();
                        }
                    }

                    // Si se tiene el cliente pero no el crédito, buscar el crédito más reciente para el cliente obtenido previamente
                    if (cliente != null && _credito == null)
                    {
                        _credito = _context.CreCredito.Where(a => a.Cliente.CURP == cliente.CURP && a.Activo && WarehouseList.Contains(a.WarehouseId_FK) && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    }

                    // ¿Se tiene cliente y crédito?
                    if (cliente != null && _credito != null)
                    {


                        ICreditInfoService CreditInfo = new CreditInfoService();

                        vm = new CreCreditoVM(_credito);

                    }

                }

            }
            catch (Exception ex) { LogError(ex.Message, CurrentUserId, CurrentCompanyId); vm = null; }

            return vm;
        }

        public static List<int> UserWarehouses(int UserId)
        {
            List<int> sucursales = new List<int>(); sucursales.Add(0);
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var user = _context.User.SingleOrDefault(a => a.Id == UserId);
                    if (user != null)
                    {
                        var Plaza = user.Cat_PlazaId_FK;
                        bool IsSupervisor = true;
                        foreach(var rol in user.UserRole)
                        {
                            if (rol.Role.Name == "CRE_POSVenta")
                            {
                                sucursales = new List<int>(); sucursales.Add(user.Warehouse.Id);
                                IsSupervisor = false;
                            }
                        }
                        if (IsSupervisor)
                        {
                            sucursales = _context.Warehouse.Where(a => a.Id == Plaza).Select(a => a.Id).ToList();
                        }
                    }
                }
            } catch { sucursales = new List<int>(); sucursales.Add(0); }
            return sucursales;
        }


        public bool TelefonoExiste(string CelCreditoTotal)
        {
            bool result = false;
            using (ERPContext _context = new ERPContext())
            {
                var data = _context.CreCliente.FirstOrDefault(a => a.Telefono == CelCreditoTotal);
                result = data != null;
            }

            return result;
        }


        public static int ActualizarCreditosCaducados()
        {
            int result = 0;
            //using (ERPContext _context = new ERPContext())
            //{
            //    var creditos = _context.CreCredito.Where(a=> a.Estatus == EstatusCredito.PreAutorizado);
            //    if (creditos != null)
            //    {
            //        foreach(var credito in creditos)
            //        {
            //            if (DateTime.Now > credito.FehaVigenciaPre)
            //            {
            //                result++;
            //                credito.Estatus = EstatusCredito.Caducado;
            //                credito.Activo = false;
            //            }
            //        }
            //        _context.SaveChanges();
            //    }
            //}
            return result;
        }

        public static bool ExisteFolioAutorizacionPendiente(int CreditoId) {

            bool result = false;

            using (ERPContext _context = new ERPContext())
            {
                CreCancelacionCredito cancelacion = _context.CreCancelacionCredito.Where(a => a.CreditoId_FK == CreditoId).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                if (cancelacion != null)
                {
                    var FolioAutorizacion = _context.CreFoliosAutorizacion.Where(a => a.CancelacionCredito.Id == cancelacion.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    if (FolioAutorizacion != null)
                    {
                        if (FolioAutorizacion.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente)
                        {
                            result = true;
                        }
                    }
                }
            }

            return result;
        }

        public static List<string> DevicesWithOperatingSystem(int WHS_WarehouseLotItemId)
        {
            List<string> result = null;
            using (ERPContext _context = new ERPContext())
            {
                try
                {
                    var items = _context.Warehouse_LotItem.Where(a => a.Id == WHS_WarehouseLotItemId & a.Finished == false);
                    if (items != null)
                    {
                        result = new List<string>();
                        foreach (var item in items)
                        {
                            if (!string.IsNullOrEmpty(item.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name))
                            {
                                result.Add(item.ArticleFullName);
                            }
                        }
                    }
                }
                catch { result = null; }
            }
            return result;
        }

        public static bool VigenciaComprobante(int ClienteId, TipoComprobante? tipoComprobante = null)
        {
            bool result = true;

            using (ERPContext _context = new ERPContext())
            {
                var cliente = _context.CreCliente.FirstOrDefault(a => a.Id == ClienteId);
                if (cliente != null)
                {
                    var ine = cliente.Comprobantes.Where(a => a.Tipo == TipoComprobante.INE).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
                    var domicilio = cliente.Comprobantes.Where(a => a.Tipo != TipoComprobante.INE).FirstOrDefault();

                    if(tipoComprobante == TipoComprobante.INE && ine != null)
                    {
                        DateTime Vigencia = new DateTime(ine.Vigencia.Year, ine.Vigencia.Month, ine.Vigencia.Day, 23, 59, 59);
                        result = Vigencia >= DateTime.Now;
                    } else
                    {
                        if (domicilio != null)
                        {
                            DateTime Vigencia = new DateTime(domicilio.Vigencia.Year, domicilio.Vigencia.Month, domicilio.Vigencia.Day, 23, 59, 59);
                            result = DateTime.Now >= Vigencia;
                        }
                    }
                }
            }
            return result;

        }

        public static CapPlazosVM SimuladorPlazos(int IdCredito, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0)
        {
            using (ERPContext _context = new ERPContext())
            {
                decimal MontoTotalCompra = 0;
                List<string> Errores = new List<string>();
                CapPlazosVM Result = new CapPlazosVM();
                var Credito = _context.CreCredito.FirstOrDefault(s => s.Id == IdCredito && (CurrentCompanyId == 0 || s.CompanyId_FK == CurrentCompanyId));
                //var Credito = _context.CreCredito.Single(s => s.Id == IdCredito && (CurrentCompanyId == 0 || s.CompanyId_FK == CurrentCompanyId));
                //Parametro nuevo general 
                if (Credito == null)
                    return Result;

                decimal CreditoMinimoOtorgado = CreditParams.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");

                ///  validamos si esta disponible o en existencia sino regresamos 0 
                Result.Error = Errores;
                if (Result.Error.Count() == 0)
                {
                    MontoTotalCompra = MontoTotalC;
                    //Busqueda de variables para calculos
                    decimal PorcentajeDeEnganche = Credito.Enagnche;
                    decimal InteresSemanal = (Credito.InteresOrdinarioAnual / 365) * 7;
                    List<int> Plazos = Credito.CrePlazos.Select(s => s.SemanasPlazo).OrderBy(o => o).ToList();
                    var Comisiones = Credito.CreComisiones.Sum(s => s.Costo);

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
                    Result.Enganche = Enganche.NoDecimals();
                    Result.MontoPreAutorizado = Credito.MontoPreAutorizado;
                    Result.MontoPagoComisiones = Comisiones.NoDecimals();
                    Result.MontoPagoDiferencial = EngancheAdicional.NoDecimals();
                    Result.MontoAFinanciar = MontoPreAutorizado.NoDecimals();
                    Result.EngancheTotal = EngancheTotal.NoDecimals();
                    Result.EngancheAdicional = EngancheAd.NoDecimals();
                    Result.MontoTotalCompra = MontoTotalC.NoDecimals();
                    Result.Plazos = new List<CapPlazosSemanasVM>();
                    foreach (var p in Plazos)
                    {
                        var CapitalSemala = MontoPreAutorizado / p;
                        var IntSemanal = (decimal)MontoPreAutorizado * (InteresSemanal / 100);
                        var TotalSemanal = (decimal)CapitalSemala + IntSemanal;
                        var TotalCredito = (decimal)(TotalSemanal * p);

                        CapPlazosSemanasVM model = new CapPlazosSemanasVM();
                        model.SemanasPlazos = p;
                        model.TotalCredito = TotalCredito.NoDecimals();
                        model.TotalSemanal = TotalSemanal.NoDecimals();
                        model.TotalInteresPlazo = IntSemanal.NoDecimals();
                        Result.Plazos.Add(model);
                    }
                }
                ///Regresar el credito disponible, enganche total, lista de plazos {#semanasdel plazo, total semanal y total del credito} 
                return Result;
            }
        }

        public static CapPlazosVM ReCalcularPlazos(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0)
        {
            using (ERPContext _context = new ERPContext())
            {
                decimal MontoTotalCompra = 0;
                List<string> Errores = new List<string>();
                CapPlazosVM Result = new CapPlazosVM();
                var Credito = _context.CreCredito.Single(s => s.Id == IdCredito);
                //Parametro nuevo general 
                decimal CreditoMinimoOtorgado = CreditParams.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");


                var Articulos = _context.Warehouse_LotItem.Where(s => IdArticle.Contains(s.Id) && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
                if (Articulos.Count() == 0)
                    Errores.Add("Los articulos no estan disponibles");

                Result.Error = Errores;
                if (Result.Error.Count() == 0)
                {
                    MontoTotalCompra = MontoTotalC == 0 ? Articulos.Sum(s => s.Warehouse_Lot.UnitCost) : MontoTotalC;
                    //Busqueda de variables para calculos
                    decimal PorcentajeDeEnganche = Credito.Enagnche;
                    decimal InteresSemanal = (Credito.InteresOrdinarioAnual / 365) * 7;
                    List<int> Plazos = Credito.CrePlazos.Select(s => s.SemanasPlazo).OrderBy(o => o).ToList();
                    var Comisiones = Credito.CreComisiones.Sum(s => s.Costo);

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
                    Result.Enganche = Enganche.NoDecimals();
                    Result.MontoPreAutorizado = Credito.MontoPreAutorizado;
                    Result.MontoPagoComisiones = Comisiones.NoDecimals();
                    Result.MontoPagoDiferencial = EngancheAdicional.NoDecimals();
                    Result.MontoAFinanciar = MontoPreAutorizado.NoDecimals();
                    Result.EngancheTotal = EngancheTotal.NoDecimals();
                    Result.EngancheAdicional = EngancheAd.NoDecimals();
                    Result.MontoTotalCompra = MontoTotalC.NoDecimals();
                    Result.Plazos = new List<CapPlazosSemanasVM>();
                    foreach (var p in Plazos)
                    {
                        var CapitalSemala = MontoPreAutorizado / p;
                        var IntSemanal = (decimal)MontoPreAutorizado * (InteresSemanal / 100);
                        var TotalSemanal = (decimal)CapitalSemala + IntSemanal;
                        var TotalCredito = (decimal)(TotalSemanal * p);

                        CapPlazosSemanasVM model = new CapPlazosSemanasVM();
                        model.SemanasPlazos = p;
                        model.TotalCredito = TotalCredito.NoDecimals();
                        model.TotalSemanal = TotalSemanal.NoDecimals();
                        model.TotalInteresPlazo = IntSemanal.NoDecimals();
                        Result.Plazos.Add(model);
                    }
                }
                ///Regresar el credito disponible, enganche total, lista de plazos {#semanasdel plazo, total semanal y total del credito} 
                return Result;
            }
        }

        private static CreDispositivo AgregarCaracteristicas(CreDispositivo m, Warehouse_LotItem warehouse_LotItem, Article ItemData)
        {
            m.CelColor = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_1?.Name;
            m.CelModelo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_2?.Name;
            m.CelPantalla = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_3?.Name;
            m.CelRAM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_4?.Name;
            m.CelCamaraFrontal = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_6?.Name;
            m.CelCamaraTrasera = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_7?.Name;
            m.CelSistemaOperativo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8?.Name;
            m.CelProcesador = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_9?.Name;
            m.CelRed = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_10?.Name;
            m.CelBateria = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_11?.Name;
            m.CelHuella = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_12?.Name;
            m.CelCapacidad = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;

            return m;
        }

        public static List<string> GruposVenta()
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

        public static void ActualizarRegistros(List<string> UUIDs)
        {
            try
            {
                bool Commit = false;
                List<int> Cargas = new List<int>();

                using (ERPContext _context = new ERPContext())
                {
                    foreach (var solicitud in _context.CreFacturacionSolicitud.Where(a => UUIDs.Contains(a.UUID)))
                    {
                        var LesPagoCargaDetalle = _context.CreLesPagoCargaDetalle.Where(a => a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                        if (LesPagoCargaDetalle != null)
                        {
                            LesPagoCargaDetalle.ResultadoProcesoFacturacion = (solicitud.Estatus == CreFacturacionEstatus.Error || solicitud.Estatus == CreFacturacionEstatus.ReferenciaFacturaPendiente) ? solicitud.NombreDocumento : solicitud.Estatus.ToString();
                            LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                            LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                            if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                            {
                                Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                            }
                            Commit = true;
                        }
                    }
                    if (Commit)
                    {
                        _context.Commit();

                        Commit = false;
                        foreach (var id in Cargas)
                        {
                            var carga = _context.CreLesPagoCarga.Single(a => a.Id == id);
                            if (carga != null)
                            {
                                var procesados = _context.CreLesPagoCargaDetalle.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                                if (carga.RegistrosTotales == procesados)
                                {
                                    carga.Estatus = LesPagoEstatus.Procesado;
                                    carga.Modified_Date = DateTime.Now;
                                    carga.Modified_User = 1;
                                    Commit = true;
                                }
                            }
                        }
                        if (Commit)
                        {
                            _context.Commit();
                        }
                    }

                }





            }
            catch (Exception ex) { LogError(ex.Message, 1, 1, "ActualizarRegistros"); }

        }



    }

    public class DetalleCredito
    {
        public decimal MontoAFinanciar { get; set; }
        public int Semanas { get; set; }
        public decimal PagoInicial { get; set; }
        public decimal PagoAdicional { get; set; }
        public decimal PagoSemanal { get; set; }
        public decimal TotalCredito { get; set; }
        public decimal Intereses { get; set; }
        public decimal Capital { get; set; }
        public int DiaPago { get; set; }
        public decimal MontoPagoComisiones { get; set; }
        public decimal MontoPagoDiferencial { get; set; }
        public DateTime FechaPrimerAmortizacion { get; set; }
    }

    public static class CreditStringExtensions
    {
        public static string ReplacePlaceholders<T>(this string template, T obj, string BeginsWith = "{", string EndsWith = "}")
        {
            foreach (var property in typeof(T).GetProperties())
            {
                var stringToReplace = BeginsWith + property.Name + EndsWith;
                var value = property.GetValue(obj);
                if (value == null) value = "";
                template = template.Replace(stringToReplace, value.ToString());
            }

            template = Regex.Replace(template, "{.*?}", string.Empty);

            return template;
        }

        public static string CapitalizeFirstLetter(this String input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return input.Substring(0, 1).ToUpper(CultureInfo.CurrentCulture) +
                input.Substring(1, input.Length - 1);
        }

        public static bool AreStringsEqual(this string first, string second)
        {
            return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
        }
    }

}