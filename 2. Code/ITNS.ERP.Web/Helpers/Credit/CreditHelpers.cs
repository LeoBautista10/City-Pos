using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNSPDF;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditHelpers
    {

        /// <summary>
        /// Pendiente agregar el enganche y el numero de plazos no existen en la tabla. 
        /// </summary>
        /// <param name="IdCredito">Id Interno del credito </param>
        /// <param name="IdArticle">Lista de ids de articulos (Warehouse_LotItem)</param>
        public static CapPlazosVM CalculaPlazos(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd =0, int CurrentCompanyId=0)
        {
            CapPlazosVM result = new CapPlazosVM();

            try
            {
                if (UsarTemplateCredito())
                {
                    result = CalculaPlazosConTemplateCredito(IdCredito, IdArticle, WarehouseId, MontoTotalC, EngancheAd, CurrentCompanyId);
                }
                else
                {
                    result = CalculaPlazosOriginal(IdCredito, IdArticle, WarehouseId, MontoTotalC, EngancheAd, CurrentCompanyId);
                }
            }
            catch { }

            return result;

        }

        public static CapPlazosVM CalculaPlazosOriginal(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0)
        {

            using (ERPContext _context = new ERPContext())
            {
                decimal MontoTotalCompra = 0;
                List<string> Errores = new List<string>();
                CapPlazosVM Result = new CapPlazosVM();
                var Credito = _context.CreCredito.Single(s => s.Id == IdCredito);
                //Parametro nuevo general 
                decimal CreditoMinimoOtorgado = CreditParams.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");

                ///Validamos si el cliente esta en el buro interno estatus en buro 01 si esta en buro regresamos 0 
                if (_context.CreBuroInternoPersona.Any(a => a.ClienteId_FK == Credito.ClienteId_FK && a.EstatusBuro == Model.TipoEstatusBuroPersona.EnBuro))
                    Errores.Add("El cliente existe en el buro de credito");

                //if (Credito.FehaVigenciaPre.Date <= DateTime.Now.Date) // validamos que aun siga vigente.
                //{
                //    Credito.Estatus = Model.EstatusCredito.Caducado;
                //    _context.SaveChanges();
                //    Errores.Add("El credito ya esta caducado"); 
                //} 

                ///  validamos si esta disponible o en existencia sino regresamos 0 
                string MensajeError = @"
                    <ol>
                    <li>Revisa que tu usuario POS este asignado a la sucursal donde están realizando la venta(evaluación).</li>
                    <li>Solicita a tu Supervisor que asigne tu usuario POS a la sucursal donde están realizando la venta(evaluación).</li>
                    <ol>
                ";

                var Articulos = _context.Warehouse_LotItem.Where(s => IdArticle.Contains(s.Id) && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
                if (Articulos.Count() == 0)
                    Errores.Add(MensajeError);


                Result.Error = Errores;
                if (Result.Error.Count() == 0)
                {
                    MontoTotalCompra = MontoTotalC == 0 ? Articulos.Sum(s => s.Warehouse_Lot.UnitCost) : MontoTotalC;

                    //Busqueda de variables para calculos

                    decimal PorcentajeDeEnganche = Credito.Enagnche;
                    decimal InteresSemanal = ConvierteInteresSemanal(Credito.InteresOrdinarioAnual);// (Credito.InteresOrdinarioAnual / 365) * 7;

                    Result.PorcentajeDeEngancheOrigen = "Credito.Enagnche";
                    Result.InteresSemanalOrigen = "ConvierteInteresSemanal(Credito.InteresOrdinarioAnual)";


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
                        Result.PorcentajeDeEngancheOrigen = "PorcentajeEngancheArticulo";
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
                    Result.Plazos = new List<CapPlazosSemanasVM>();
                    Result.PorcentajeEnganche = PorcentajeDeEnganche;
                    Result.InteresSemanal = InteresSemanal;
                    Result.InteresAnual = Credito.InteresOrdinarioAnual;
                    foreach (var p in Plazos)
                    {
                        var plazo = Credito.CrePlazos.Where(a => a.SemanasPlazo == p).FirstOrDefault();
                        if (plazo.InteresOrdinarioAnual != null)
                        {
                            Result.InteresAnual = plazo.InteresOrdinarioAnual.Value;
                            InteresSemanal = ConvierteInteresSemanal(plazo.InteresOrdinarioAnual.Value);
                            Result.InteresAnualOrigen = "plazo.InteresOrdinarioAnual";
                            Result.InteresSemanalOrigen = "ConvierteInteresSemanal(plazo.InteresOrdinarioAnual.Value)";
                        }
                        var CapitalSemala = Math.Ceiling(MontoPreAutorizado / p);
                        var IntSemanal = Math.Ceiling((decimal)MontoPreAutorizado * (InteresSemanal / 100));
                        var TotalSemanal = Math.Ceiling((decimal)CapitalSemala + IntSemanal);
                        var TotalCredito = (decimal)(TotalSemanal * p);

                        CapPlazosSemanasVM model = new CapPlazosSemanasVM();
                        model.SemanasPlazos = p;
                        model.TotalCredito = TotalCredito;
                        model.TotalSemanal = TotalSemanal;
                        model.TotalInteresPlazo = IntSemanal;
                        Result.Plazos.Add(model);
                    }

                    //var _plazos = new CreditInfoService().VerificarPlazos(IdCredito, Convert.ToDouble(MontoTotalC), Convert.ToDouble(EngancheAd));
                    //if (_plazos != null)
                    //{
                    //    Result.EngancheTotal = Convert.ToDecimal(_plazos.MontoPagoInicialRounded);
                    //    Result.MontoAFinanciar = Convert.ToDecimal(_plazos.CapitalAFinanciarRounded);
                    //}
                }
                ///Regresar el credito disponible, enganche total, lista de plazos {#semanasdel plazo, total semanal y total del credito} 
                return Result;
            }
        }


        public static CapPlazosVM CalculaPlazosV2(int IdCredito, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0)
        {
            using (ERPContext _context = new ERPContext())
            {
                decimal MontoTotalCompra = 0;
                List<string> Errores = new List<string>();
                CapPlazosVM Result = new CapPlazosVM();
                var Credito = _context.CreCredito.Single(s => s.Id == IdCredito);
                //Parametro nuevo general 
                decimal CreditoMinimoOtorgado = CreditParams.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");

                ///Validamos si el cliente esta en el buro interno estatus en buro 01 si esta en buro regresamos 0 
                //if (_context.CreBuroInternoPersona.Any(a => a.ClienteId_FK == Credito.ClienteId_FK && a.EstatusBuro == Model.TipoEstatusBuroPersona.EnBuro))
                //    Errores.Add("El cliente existe en el buro de credito");

                //if (Credito.FehaVigenciaPre.Date <= DateTime.Now.Date) // validamos que aun siga vigente.
                //{
                //    Credito.Estatus = Model.EstatusCredito.Caducado;
                //    _context.SaveChanges();
                //    Errores.Add("El credito ya esta caducado"); 
                //} 

                ///  validamos si esta disponible o en existencia sino regresamos 0 
                //var Articulos = _context.Warehouse_LotItem.Where(s => IdArticle.Contains(s.Id) && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
                //if (Articulos.Count() == 0)
                //    Errores.Add("Los articulos no estan disponibles");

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
                    Result.Enganche = Enganche;
                    Result.MontoPreAutorizado = Credito.MontoPreAutorizado;
                    Result.MontoPagoComisiones = Comisiones;
                    Result.MontoPagoDiferencial = EngancheAdicional;
                    Result.MontoAFinanciar = MontoPreAutorizado;
                    Result.EngancheTotal = EngancheTotal;
                    Result.EngancheAdicional = EngancheAd;
                    Result.MontoTotalCompra = MontoTotalC;
                    Result.Plazos = new List<CapPlazosSemanasVM>();
                    foreach (var p in Plazos)
                    {
                        var CapitalSemala = Math.Ceiling(MontoPreAutorizado / p);
                        var IntSemanal = Math.Ceiling((decimal)MontoPreAutorizado * (InteresSemanal / 100));
                        var TotalSemanal = Math.Ceiling((decimal)CapitalSemala + IntSemanal);
                        var TotalCredito = (decimal)(TotalSemanal * p);

                        CapPlazosSemanasVM model = new CapPlazosSemanasVM();
                        model.SemanasPlazos = p;
                        model.TotalCredito = TotalCredito;
                        model.TotalSemanal = TotalSemanal;
                        model.TotalInteresPlazo = IntSemanal;
                        Result.Plazos.Add(model);
                    }
                }
                ///Regresar el credito disponible, enganche total, lista de plazos {#semanasdel plazo, total semanal y total del credito} 
                return Result;
            }
        }

        public static CapPlazosVM CalculaPlazosConTemplateCredito(int IdCredito, List<int> IdArticle, int WarehouseId, decimal MontoTotalC, decimal EngancheAd = 0, int CurrentCompanyId = 0)
        {

            var TemplateCredito = TemplateCreditoVM(WarehouseId, CurrentCompanyId);

            if (TemplateCredito == null)
            {
                return null;
            }

            decimal MontoTotalCompra = 0;
            CapPlazosVM Result = new CapPlazosVM();
            List<string> Errores = new List<string>();
            decimal CreditoMinimoOtorgado = CreditParams.ParamValueInteger("ParametrosGenerales", "CreditoMinimoOtorgado");

            using (ERPContext _context = new ERPContext())
            {
                var Credito = _context.CreCredito.Single(s => s.Id == IdCredito);

                if (_context.CreBuroInternoPersona.Any(a => a.ClienteId_FK == Credito.ClienteId_FK && a.EstatusBuro == Model.TipoEstatusBuroPersona.EnBuro))
                    Errores.Add("El cliente existe en el buro de credito");

                string MensajeError = @"
                    <ol>
                    <li>Revisa que tu usuario POS este asignado a la sucursal donde están realizando la venta(evaluación).</li>
                    <li>Solicita a tu Supervisor que asigne tu usuario POS a la sucursal donde están realizando la venta(evaluación).</li>
                    <ol>
                ";

                var Articulos = _context.Warehouse_LotItem.Where(s => IdArticle.Contains(s.Id) && s.Quantity != 0 && s.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId && s.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
                if (Articulos.Count() == 0)
                    Errores.Add(MensajeError);


                Result.Error = Errores;
                if (Result.Error.Count() == 0)
                {
                    MontoTotalCompra = MontoTotalC == 0 ? Articulos.Sum(s => s.Warehouse_Lot.UnitCost) : MontoTotalC;

                    decimal PorcentajeDeEnganche = Convert.ToDecimal(TemplateCredito.Enganche);
                    decimal InteresSemanal = ConvierteInteresSemanal(Convert.ToDecimal(TemplateCredito.Interes));// (Credito.InteresOrdinarioAnual / 365) * 7;

                    List<int> Plazos = TemplateCredito.Plazos.Select(s => s.Semanas).OrderBy(o => o).ToList();
                    var Comisiones = Credito.CreComisiones.Sum(s => s.Costo);

                    decimal PorcentajeEngancheArticulo = PorcentajeEngancheArticuloFinanciera(IdArticle[0], CurrentCompanyId);
                    if (PorcentajeEngancheArticulo > 0)
                    {
                        PorcentajeDeEnganche = PorcentajeEngancheArticulo;
                    }

                    PorcentajeDeEnganche = Convert.ToDecimal(TemplateCredito.Enganche); //PorcentajeEngancheTemplateCredito(PorcentajeEngancheActual: PorcentajeDeEnganche, WarehouseId, CurrentCompanyId);

                    InteresSemanal = Convert.ToDecimal(TemplateCredito.Interes);  //InteresTemplateCredito(InteresActual: InteresSemanal, WarehouseId, CurrentCompanyId);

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
                    Result.Plazos = new List<CapPlazosSemanasVM>();
                    Result.PorcentajeEnganche = PorcentajeDeEnganche;
                    foreach (var p in Plazos)
                    {
                        var plazo = TemplateCredito.Plazos.Where(a => a.Semanas == p).FirstOrDefault();
                        InteresSemanal = ConvierteInteresSemanal(plazo.Interes);
                        var CapitalSemala = Math.Ceiling(MontoPreAutorizado / p);
                        var IntSemanal = Math.Ceiling((decimal)MontoPreAutorizado * (InteresSemanal / 100));
                        var TotalSemanal = Math.Ceiling((decimal)CapitalSemala + IntSemanal);
                        var TotalCredito = (decimal)(TotalSemanal * p);

                        CapPlazosSemanasVM model = new CapPlazosSemanasVM();
                        model.SemanasPlazos = p;
                        model.TotalCredito = TotalCredito;
                        model.TotalSemanal = TotalSemanal;
                        model.TotalInteresPlazo = IntSemanal;
                        Result.Plazos.Add(model);
                    }

                    //var _plazos = new CreditInfoService().VerificarPlazos(IdCredito, Convert.ToDouble(MontoTotalC), Convert.ToDouble(EngancheAd));
                    //if (_plazos != null)
                    //{
                    //    Result.EngancheTotal = Convert.ToDecimal(_plazos.MontoPagoInicialRounded);
                    //    Result.MontoAFinanciar = Convert.ToDecimal(_plazos.CapitalAFinanciarRounded);
                    //}
                }
                ///Regresar el credito disponible, enganche total, lista de plazos {#semanasdel plazo, total semanal y total del credito} 
                return Result;
            }
        }


        /// <summary>
        /// Capacidad crediticio
        /// </summary>
        /// <param name="IdCliente"></param>
        /// <param name="IdProducto"></param>
        /// <param name="CalifCelularGarantia"></param>
        /// <returns></returns>
        public static async Task<CapCreditVM> CapCredit(int IdCliente,
                                                        int IdProducto,
                                                        List<decimal> CalifCelularGarantia,
                                                        double CalifCirculoCredito = 0,
                                                        int? IdCirculoCredito = null,
                                                        int? UserId = null,
                                                        int? WarehouseId = null)
        {
            CapCreditVM CapCreditVM = new CapCreditVM();
            CapCreditVM.EvaluacionHistorico_Id = 0;
            double CalifBuro = -1;
            bool BuroInternoPersonas = false;

            using (ERPContext _context = new ERPContext())
            {
                ///Validamos si el cliente esta en el buro interno estatus en buro 01 si esta en buro regresamos 0
                try
                {
                    ICreditInfoService CreditInfo = new CreditInfoService();
                    BuroInternoPersonas = CreditInfo.ClienteEnBuroInterno(IdCliente);
                }
                catch { BuroInternoPersonas = false; }
                ///

                ///Tramos la calificacion del buro 
                try
                {
                    HttpResponseMessage response = null;
                    IMoffinService Moffin = new MoffinService();
                    response = Moffin.ScoreCrediticio(_context,IdCliente, 1);
                    switch(response.StatusCode)
                    {
                        case System.Net.HttpStatusCode.OK:
                            string calif = await response.Content.ReadAsStringAsync();
                            calif = calif.Replace("\"", "");
                            if (string.IsNullOrEmpty(calif))
                            {
                                CalifBuro = 0;
                            }
                            else
                            {
                                CalifBuro = Convert.ToDouble(calif);
                            }
                            break;
                        case System.Net.HttpStatusCode.BadRequest:
                            //CapCreditVM.Error.Add("Buró de crédito no permitió obtener información del cliente. Revisar datos del cliente.");
                            break;
                        default:
                            CalifBuro = 0;
                            break;
                    }
                }
                catch { CalifBuro = 0; }

                CalifBuro = CalifBuro < 0 ? 0 : CalifBuro;

                CapCreditVM.califBuro = Convert.ToDecimal(CalifBuro);

                CalifCirculoCredito = CalifCirculoCredito < 0 ? 0 : CalifCirculoCredito;
                CapCreditVM.CalifCirculoCredito = Convert.ToDecimal(CalifCirculoCredito);

                List<double> Calificaciones = new List<double>();
                Calificaciones.Add(CalifCirculoCredito);
                Calificaciones.Add(CalifBuro);

                var MejorCalificacion = Calificaciones.Max(a=>a);
                //double PromedioCalificacion = MejorCalificacion;

                /*
                 * 2025-05-05
                 * 
                 * Usar solo la calificación de círculo de crédito
                 * 
                 */
                //double PromedioCalificacion = CalifCirculoCredito;
                
                /*
                 * 2025-12-12
                 * 
                 * Usar solo la calificación de Moffin
                 * 
                 */
                double PromedioCalificacion = CalifBuro;


                CapCreditVM.califBuroCredito = Convert.ToDecimal(PromedioCalificacion);

                //var CalificacionCero = Calificaciones.Any(a=>a <=0);
                //if (CalificacionCero)
                //{
                //    PromedioCalificacion = MejorCalificacion;
                //    CapCreditVM.califBuroCredito = Convert.ToDecimal(MejorCalificacion);
                //}
                //else
                //{
                //    CapCreditVM.califBuroCredito = Convert.ToDecimal(PromedioCalificacion);
                //}

                var Producto =   _context.CreProducto.Single(s => s.Id == IdProducto);
                CapCreditVM.CreditoaOtorgar = Producto.MontoMaximoCredito;

                ///Siempre se le va a reducir al monto aunque tenga un excelente calificacion? 
                ///

                foreach (var i in Producto.RangoBuro)
                {
                    if (PromedioCalificacion >= i.CalifMin && PromedioCalificacion <= i.CalifMax)
                    {
                        CapCreditVM.CreditoaOtorgar = CapCreditVM.CreditoaOtorgar * (i.MaxCredito / 100);
                    }
                }

                foreach (var i in CalifCelularGarantia)
                {
                    CapCreditVM.CreditoaOtorgar = CapCreditVM.CreditoaOtorgar - (CapCreditVM.CreditoaOtorgar * (i / 100));
                }

                //  2024-11-26
                //  No otorgar crédito a clientes con bajo rango de calificación
                //
                //if (PromedioCalificacion == 0)
                //{
                //    //var PorcentajeReduccionClienteSinBuroCredito = CreditParams.ParamValueDecimal("ParametrosGenerales", "PorcentajeReduccionClienteSinBuroCredito");
                //    //CapCreditVM.CreditoaOtorgar = CapCreditVM.CreditoaOtorgar - (CapCreditVM.CreditoaOtorgar * ((decimal)PorcentajeReduccionClienteSinBuroCredito / 100));
                //    CapCreditVM.CreditoaOtorgar = 0;
                //}

                var RangoMinimo = Producto.RangoBuro.OrderBy(a => a.CalifMin).FirstOrDefault();

                if (RangoMinimo != null)
                {
                    if (PromedioCalificacion < RangoMinimo.CalifMin)
                    {
                        CapCreditVM.CreditoaOtorgar = 0;
                    }
                }

                var cliente = _context.CreCliente.Where(a => a.Id == IdCliente).FirstOrDefault();

                var ClienteNombre = string.Empty;
                if (!string.IsNullOrEmpty(cliente.Nombre))
                    ClienteNombre += cliente.Nombre + " ";

                if (!string.IsNullOrEmpty(cliente.ApPaterno))
                    ClienteNombre += cliente.ApPaterno + " ";

                if (!string.IsNullOrEmpty(cliente.ApMaterno))
                    ClienteNombre += cliente.ApMaterno;

                int _WarehouseId = 0;
                if (WarehouseId != null)
                {
                    int _w = Convert.ToInt32(WarehouseId);
                    var sucursal = _context.Warehouse.Where(a => a.Id == _w).FirstOrDefault();
                    if (sucursal != null)
                    {
                        _WarehouseId = _w;
                    }
                }

                if (PromedioCalificacion == 0)
                {
                    // *********************************
                    //  2026-03-10
                    //  Otorgar crédito a clientes con calificación 0 
                    // *********************************
                    var PorcentajeReduccionClienteSinBuroCredito = CreditParams.ParamValueDecimal("ParametrosGenerales", "PorcentajeReduccionClienteSinBuroCredito");
                    CapCreditVM.CreditoaOtorgar = Producto.MontoMaximoCredito - (Producto.MontoMaximoCredito * ((decimal)PorcentajeReduccionClienteSinBuroCredito / 100));
                }

                try 
                {
                    CreEvaluacionHistorico evaluacion = new CreEvaluacionHistorico
                    {

                        BuroInternoCelulares = false,
                        BuroInternoPersonas = BuroInternoPersonas,
                        CalificacionBuro = Convert.ToDecimal(PromedioCalificacion),
                        ClienteId_FK = IdCliente,
                        MontoAutorizado = CapCreditVM.CreditoaOtorgar,
                        Created_Date = DateTime.Now,
                        Created_User = UserId == null ? 1 : Convert.ToInt32(UserId),

                        EvalBuro = Convert.ToDecimal(CalifBuro),
                        EvalCirculoCredito = Convert.ToDecimal(CalifCirculoCredito),
                        CirculoCreditoId_FK = IdCirculoCredito,
                        DirCalle = cliente.DirCalle,
                        DirCiudad = cliente.DirCiudad,
                        DirCol = cliente.DirCol,
                        DirEstado = cliente.DirEstado,
                        CodigoPostal = cliente.CodigoPostal.Trim(),
                        CalleReferencia = cliente.CalleReferencia,
                        NumeroExterior = cliente.NumeroExterior,
                        NumeroInterior = cliente.NumeroInterior,
                        ClienteNombre = ClienteNombre,

                    };

                    if (_WarehouseId > 0)
                    {
                        evaluacion.WarehouseId_FK = _WarehouseId;
                    }

                    _context.CreEvaluacionHistorico.Add(evaluacion);
                    _context.SaveChanges();
                    _context.Commit();

                    CapCreditVM.EvaluacionHistorico_Id = evaluacion.Id;
                }
                catch (DbEntityValidationException ee)
                {
                    CreditPOSHelper.LogError("CreditHelper.CalculaPlazos: " + ee.GetEntityValidationErrors(), UserId == null ? 1 : Convert.ToInt32(UserId), cliente.CompanyId_FK, "Credit.CreditHelper.CalculaPlazos");
                }
                catch (Exception ex) { CreditPOSHelper.LogError(ex.Message, UserId == null ? 1 : Convert.ToInt32(UserId), cliente.CompanyId_FK, "Credit.CreditHelper.CalculaPlazos"); }

                // *********************************
                //  2026-03-10
                //  Otorgar crédito a clientes con calificación 0 
                //if (CapCreditVM.califBuroCredito==0)
                //{
                //    CapCreditVM.Error.Add("La calificación obtenida es 0 (cero). No es candidato a crédito.");
                //}
                // *********************************

                //switch (Credito.Tipo)
                //{
                //    case Model.TipoCredito.Simple:
                //        MontoCreditoDisponible = (decimal)Credito.MontoPreAutorizado;
                //        break;
                //    case Model.TipoCredito.Revolvente:

                //        if (Credito.Estatus == Model.EstatusCredito.PreAutorizado ) 
                //        { 
                //            MontoCreditoDisponible = (decimal) Credito.MontoPreAutorizado;
                //        }
                //        if (Credito.Estatus == Model.EstatusCredito.ActivoEnTiempo)
                //        {
                //            var Result = (Credito.CapitalPagado + Credito.InteresPagado)/ (decimal)Credito.TotalCredito; 
                //            if (Result >= Credito.ReactivacionLinea)
                //            {
                //                MontoCreditoDisponible = (decimal)Credito.MontoPreAutorizado - (Credito.TotalCredito + Credito.CapitalPagado + Credito.InteresPagado);
                //            }
                //        }
                //        break;
                //}
            }

            return await Task.FromResult(CapCreditVM);
        }

        /// <summary>
        /// Creacion de estado de cuenta del proveedor 
        /// </summary>
        /// <param name="IdCredito">Id del credito</param>
        /// <param name="PDF">Si necesita el PDF</param>
        /// <param name="controlador">Controllador de donde se llama (this)</param>
        /// <param name="View">Vista del PDF.</param>
        /// <returns></returns>
        public static CreEstadoCuentaVM EstadosCuenta(int IdCredito, bool PDF, Controller controlador, string View)
        {
            using (ERPContext _context = new ERPContext())
            {
                var Credito = _context.CreCredito.Single(s => s.Id == IdCredito);

                CreEstadoCuentaVM Resultado = new CreEstadoCuentaVM();

                Resultado.nombrCliente = Credito.Cliente.NombreCompleto;
                Resultado.montoCredito = Credito.TotalCredito;
                Resultado.pendientePago = Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado);
                Resultado.fechaCredito = Credito.Created_Date;
                Resultado.numCredito = Credito.Id.ToString("D8");
                Resultado.banco = "STP";
                Resultado.clabe = Credito.stpClabe;
                Resultado.Full = false;
                Resultado.amortizaciones = new List<CreECAmortizacionesVM>();
                int index = 1;
                foreach (var am in Credito.Amortizaciones)
                {
                    var PagoAmortizacion = am.PagosAmortizacion.Where(a => a.AmortizacionId_FK == am.Id).FirstOrDefault();

                    CreECAmortizacionesVM item = new CreECAmortizacionesVM();
                    item.Id = am.Id;
                    item.PagoAmortizacionId_FK = 0;
                    item.PagoId_FK = 0;
                    if (PagoAmortizacion != null)
                    {
                        item.PagoAmortizacionId_FK = PagoAmortizacion.Id;
                        item.PagoId_FK = PagoAmortizacion.PagoId_FK;
                    }
                    item.numPago = index;
                    item.fechaVencimiento = am.FechaVencim;
                    item.Pendiente = am.PagosAmortizacion.Count() == 0 ? true : false;
                    //item.Estatus = am.PagosAmortizacion.Count()==0?Resource.Pending2:"Pagado";
                    item.Estatus = (am.SaldoPendienteCapital > 0 || am.SaldoPendienteIntereses > 0) ? Resource.Pending2 : "Pagado";
                    item.montoAPagar = am.MontoTotal;

                    if (item.Pendiente == false)
                    {
                        item.montoPagado = am.PagosAmortizacion.Sum(s=> s.MontoPago);
                        item.fechaPago = am.PagosAmortizacion.Max(s=> s.FechaPago);
                    }
                    item.capitalPagado = (am.Capital - am.SaldoPendienteCapital);
                    item.interesPagado = (am.Intereses - am.SaldoPendienteIntereses);
                    item.saldoPendienteCapital = am.SaldoPendienteCapital;
                    item.saldoPendienteIntereses = am.SaldoPendienteIntereses;
                    Resultado.amortizaciones.Add(item);
                    index++;
                }

                var logoPath = (Credito.Company == null ? "" : "/Files/" + Credito.Company.Id + "/LoginConfig/" + (Credito.Company.LogoUrl ?? ""));

                if (string.IsNullOrEmpty(logoPath))
                    logoPath = "~/Content/img/logo.png";
                else
                {
                    if (!System.IO.File.Exists(HttpContext.Current.Server.MapPath(logoPath)))
                        logoPath = "~/Content/img/logo.png";
                }
                Resultado.FilePath = _context.Parameter.Single(w => w.Name == "ProofOfAddress" && w.Category == "Credit").Value+  "/" + Credito.CompanyId_FK + "/";
                 
                Resultado.logoPath = logoPath;

                if (PDF)
                {
                    PDFResult Builder;
                    Builder = new PDFResult(controlador, View, Resultado); 
                    Resultado.PDFResult = Builder;


                    Resultado.Full = true;
                    PDFResult BuilderFull;
                    BuilderFull = new PDFResult(controlador, View+"FULL", Resultado,true,"");
                    Resultado.PDFResultFull = BuilderFull;
                }

                return Resultado;
            }

        }
        public static CreReciboPagoConektaVM ReciboPagoConekta(int IdCredito,bool PDF, Controller controlador, string View)
        {
            using (ERPContext _context = new ERPContext())
            {
                CreReciboPagoConektaVM Resultado = new CreReciboPagoConektaVM();

                var Credito = _context.CreCredito.Single(s => s.Id == IdCredito);
                Resultado.NumCredito = Credito.Id.ToString("D8");
                Resultado.NombreCliente = Credito.Cliente.NombreCompleto;

                var FirstReference = Credito.CreOXXOPayReferencias.OrderByDescending(x => x.Created_Date).FirstOrDefault();
                var FisttAmortizacion = Credito.Amortizaciones.Where(x => x.SaldoPendienteCapital > 0 && x.SaldoPendienteIntereses > 0)
                .OrderBy(x => x.FechaVencim)
                .FirstOrDefault();

                Resultado.NumReferencia = FirstReference.Referencia;
                Resultado.MontoPagar = FisttAmortizacion.MontoTotal.ToString("C");
                Resultado.FechaVencimiento = FirstReference.Referencia;
                Resultado.Full = false;

                Resultado.FilePath = _context.Parameter.Single(w => w.Name == "ProofOfAddress" && w.Category == "Credit").Value + "/" + Credito.CompanyId_FK + "/";

                IConektaService _ConektaService = new ConektaService();
                var CodigoBarras = _ConektaService.GenerarCodigoBarras(Resultado.NumReferencia);
                Resultado.CodigoBarrasBase64 = CodigoBarras;

                if (PDF)
                {
                    PDFResult Builder;
                    Builder = new PDFResult(controlador, View, Resultado,false,CodigoBarras,210,430);
                    Resultado.PDFResult = Builder;
                }
                return Resultado;
            }
        }

        public static decimal PorcentajeEngancheArticuloFinanciera(int WHS_WarehouseLotItemId, int CurrentCompanyId)
        {
            // Búsqueda de Porcentaje de Enganche en el artículo del catálogo de la financiera
            decimal PorcentajeEnganche = 0;

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    var warehouse_LotItem = _context.Warehouse_LotItem.Where(a => a.Id == WHS_WarehouseLotItemId
                                                                                  && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                    if (warehouse_LotItem != null)
                    {
                        var ItemData = _context.Article.Where(a => a.Code == warehouse_LotItem.ArticleCode && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                        if (ItemData != null)
                        {
                            if (ItemData.Cat_CreArticuloId_Fk != null)
                            {
                                CreArticulo creArticulo = _context.CreArticulo.FirstOrDefault(a => a.Id == ItemData.Cat_CreArticuloId_Fk.Value);
                                if (creArticulo != null)
                                {
                                    PorcentajeEnganche = creArticulo.PorcentajeEnganche.Value;
                                }
                            }
                        }
                    }
                }

            }
            catch { PorcentajeEnganche = 0; }

            return PorcentajeEnganche;
        }

        public static decimal ConvierteInteresSemanal(decimal InteresOrdinarioAnual)
        {
            return (InteresOrdinarioAnual / 365) * 7;
        }

        public static decimal PorcentajeEngancheTemplateCredito(decimal PorcentajeEngancheActual, int WarehouseId, int CurrentCompanyId)
        {
            decimal PorcentajeEnganche = PorcentajeEngancheActual;
            if (UsarTemplateCredito())
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        var wh = _context.Warehouse.Where(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                        if (wh != null)
                        {
                            var template = _context.CreTemplateCredito.Where(a => a.Id == wh.Cre_TemplateCredito_FK && a.CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                            if (template != null)
                            {
                                if (template.Enganche != null)
                                {
                                    PorcentajeEnganche = Convert.ToDecimal(template.Enganche);
                                }
                            }
                        }
                    }

                }
                catch { PorcentajeEnganche = PorcentajeEngancheActual; }
            }
            return PorcentajeEnganche;
        }

        public static decimal InteresTemplateCredito(decimal InteresActual, int WarehouseId, int CurrentCompanyId)
        {
            decimal Interes = InteresActual;
            if (UsarTemplateCredito())
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        var wh = _context.Warehouse.Where(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                        if (wh != null)
                        {
                            var template = _context.CreTemplateCredito.Where(a => a.Id == wh.Cre_TemplateCredito_FK && a.CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                            if (template != null)
                            {
                                if (template.Interes != null)
                                {
                                    Interes = ConvierteInteresSemanal(Convert.ToDecimal(template.Interes));
                                }
                            }
                        }
                    }

                }
                catch { Interes = InteresActual; }
            }
            return Interes;
        }

        public static List<int> PlazosTemplateCredito(List<int> PlazosActuales, int WarehouseId, int CurrentCompanyId)
        {
            List<int> result = PlazosActuales;
            if (UsarTemplateCredito())
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        var wh = _context.Warehouse.Where(a => a.Id == WarehouseId).FirstOrDefault();
                        if (wh != null)
                        {
                            var template = _context.CreTemplateCredito.Where(a => a.Id == wh.Cre_TemplateCredito_FK && a.CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                            if (template != null)
                            {
                                if (template.PlazosTemplate != null)
                                {
                                    if (template.PlazosTemplate.Count > 0)
                                    {
                                        result = template.PlazosTemplate.Select(s => s.Semanas).OrderBy(o => o).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                catch { result = PlazosActuales; }
            }

            return result;
        }

        public static bool UsarTemplateCredito()
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var template = _context.CreParametros.Where(a => a.Categoria == "Operacion" && a.Nombre == "UsarTemplateCredito").FirstOrDefault();
                    if (template != null)
                    {
                        if (template.Valor != null)
                        {
                            result = Convert.ToBoolean(template.Valor.Trim());
                        }
                    }
                }

            }
            catch { result = false; }
            return result;

        }

        public static CreTemplateCreditoVM TemplateCreditoVM(int WarehouseId, int CurrentCompanyId)
        {
            CreTemplateCreditoVM vm = null;
            if (UsarTemplateCredito())
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        var wh = _context.Warehouse.Where(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                        if (wh != null)
                        {
                            var template = _context.CreTemplateCredito.Where(a => a.Id == wh.Cre_TemplateCredito_FK && a.CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                            if (template != null)
                            {
                                if (template.Enganche != null)
                                {
                                    vm = new CreTemplateCreditoVM(template);
                                    if (template.PlazosTemplate != null)
                                    {
                                        foreach(var plazo in template.PlazosTemplate)
                                        {
                                            vm.Plazos.Add(new CreTemplatePlazosVM {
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
                }
                catch { vm = null; }
            }
            return vm;

        }

    }

}