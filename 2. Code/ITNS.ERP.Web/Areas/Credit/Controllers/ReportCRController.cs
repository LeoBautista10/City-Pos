using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.ReportsCredits;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ReportCRController : BaseController
    {



        #region propiedades

        private readonly IComboBox _ComboBoxExtensions;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IReportsCreditsService _ReportsCreditsService;
        private readonly IEntityBaseRepository<Cre_Socio> _CreSocioRepository;

        #endregion



        #region constructores
        public ReportCRController(

            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork
            , IReportsCreditsService ReportsCreditsService
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Cre_Socio> CreSocioRepository
            ) : base(_unitOfWork)
        {
            _WarehouseRepository = WarehouseRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CreSocioRepository = CreSocioRepository;
            _ReportsCreditsService = ReportsCreditsService;
        }
        #endregion

        // GET: Credit/ReportCR
        public ActionResult CreditBranch()
        {

            ICollection<RCreditsWareHouseVM> lista = new List<RCreditsWareHouseVM>();

            try
            {
                // Control de Cambios No. 0022
                // Mostrar solo registros con estatus ActivoEnTiempo, ActivoRetraso, PreAutorizado
                // Ordenados por fecha descendente
                foreach (var item in _ReportsCreditsService.ReportCreditsWareHouse(CurrentUserWarehouseId, CurrentCompanyId))
                    lista.Add(new RCreditsWareHouseVM(item));
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/CreditBranch";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lista);
        }
        [HttpPost]
        public ActionResult CreditBranch(DateTime DateStart, EstatusCredito? StatusId = null)
        {

            ICollection<RCreditsWareHouseVM> lista = new List<RCreditsWareHouseVM>();
            try
            {
                // Mostrar solo registros con estatus ActivoEnTiempo, ActivoRetraso, PreAutorizado
                var dato = _ReportsCreditsService.ReportCreditsWareHouse(CurrentUserWarehouseId, DateStart, CurrentCompanyId, StatusId);

                foreach (var item in dato)
                    lista.Add(new RCreditsWareHouseVM(item));
            }
            catch (Exception)
            {
            }
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/CreditBranch";
            ViewBag.ActionMenuOperation = "Detail";
            //ViewBag.Estatus = CbmStatus;
            return View(lista);
        }



        public ActionResult PortfolioAnalysis()
        {
            //test
            ICollection<IndicadoresCreditoVM> lista = new List<IndicadoresCreditoVM>();
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            IIndicadoresCreditos _Service = new IndicadoresCreditosService();
            var dato = _Service.GetIndicadoresCredito(DateTime.Parse("2024-08-01 11:01:20.190"), DateTime.Parse("2024-08-30 11:01:20.190"));

            foreach (var item in dato)
                lista.Add(new IndicadoresCreditoVM(item));

            ViewBag.ActionMenuUrl = "/Credit/ReportCR/PortfolioAnalysis";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Estatus = CbmStatus;
            ViewBag.DateStart = DateStart;
            return View();
        }
        [HttpPost]

        public ActionResult PortfolioAnalysis(DateTime DateStart, DateTime DateEnd)
        {
            //test



            ICollection<IndicadoresCreditoVM> lista = new List<IndicadoresCreditoVM>();

            IIndicadoresCreditos _Service = new IndicadoresCreditosService();
            try
            {
                var dato = _Service.GetIndicadoresCredito(DateStart, DateEnd);

                foreach (var item in dato)
                    lista.Add(new IndicadoresCreditoVM(item));

            }
            catch (Exception)
            {
            }
            ViewBag.Estatus = CbmStatus;

            ViewBag.ActionMenuUrl = "/Credit/ReportCR/PortfolioAnalysis";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View(lista);
        }


        // Detalle de Cartera Advo

        public ActionResult ReportDetailPortafolio()
        {

            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _ComboBoxExtensions.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _ComboBoxExtensions.GetState(1, true);
            ViewBag.Estatus = CbmStatusCredito;
            ViewBag.Sellers = _ComboBoxExtensions.GetSellersByBranch(CurrentCompanyId, true, null);

            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ICollection<RPortafolioDetailsVM> lista = new List<RPortafolioDetailsVM>();
            //test

            if (User.IsInRole("POS_Vendedor"))
            {
                int? DivisionId = _WarehouseRepository.GetSingle(x => x.Id == CurrentUserWarehouseId).Cat_DivisionId_FK;
                int? ZoneId = _WarehouseRepository.GetSingle(x => x.Id == CurrentUserWarehouseId).Cat_ZoneId_FK;
                ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true).Where(w => w.Value == CurrentUserWarehouseId + "");
                ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                //ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true).Where(w => w.Value == ZoneId + "");
                //ViewBag.Division = _ComboBoxExtensions.GetDivision(CurrentCompanyId, true).Where(w=>w.Value==DivisionId + "");

            }
            if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");


            }
            else
            if (User.IsInRole("POS_Coordinador"))
            {

                ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true, CurrentUserZoneId);
                ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);

            }
            try
            {
                var dato = _ReportsCreditsService.ReportPortafolioDetails(DateTime.Parse("2024-05-20 11:01:20.190"), DateTime.Parse("2024-09-02 11:01:20.190"), CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new RPortafolioDetailsVM(item));
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/ReportDetailPortafolio";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.DateStart = DateStart;
            return View();
        }

        [HttpPost]
        public ActionResult ReportDetailPortafolio(DateTime DateStart, DateTime DateEnd,
            int? DivsionId, int? ZoneId, int? State, int? City, int? PlazaId,
            int? WarehouseId, int? SellerId, List<EstatusCredito> StatusId = null
            )
        {
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _ComboBoxExtensions.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _ComboBoxExtensions.GetState(1, true);
            ViewBag.Estatus = CbmStatusCredito;
            ViewBag.Sellers = _ComboBoxExtensions.GetSellersByBranch(CurrentCompanyId, true, null);

            ICollection<RPortafolioDetailsVM> lista = new List<RPortafolioDetailsVM>();

            try
            {
                var dato = _ReportsCreditsService.ReportPortafolioDetails(DateStart, DateEnd, CurrentCompanyId, DivsionId, ZoneId, State, City, PlazaId, WarehouseId, SellerId, StatusId);
                foreach (var item in dato)
                    lista.Add(new RPortafolioDetailsVM(item));
            }
            catch (Exception)
            {
            }

            ViewBag.ActionMenuUrl = "/Credit/ReportCR/ReportDetailPortafolio";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            ViewBag.StatusId = StatusId;

            return View(lista);
        }





        public ActionResult GetExcelReportDetailPortafolio(DateTime DateStart, DateTime DateEnd,
            int? DivsionId, int? ZoneId, int? State, int? City, int? PlazaId,
            int? WarehouseId, int? SellerId, string[] StatusId)
        {
            List<EstatusCredito> StatusCreditos = StatusId == null || string.IsNullOrEmpty(StatusId.First()) ? null : StatusId.Select(x => (EstatusCredito)Enum.Parse(typeof(EstatusCredito), x)).ToList();
            try
            {

                DataTable dt = new DataTable();
                dt.Columns.Add(string.Format("{0} {1}", Resource.Origin, Resource.Credit), typeof(string));
                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add($"{Resource.Seller} {Resource.Credit}", typeof(string));
                dt.Columns.Add($"{Resource.Seller} {Resource.Credit} {Resource.Active}", typeof(string));
                dt.Columns.Add($"{Resource.Seller} {Resource.Equipment}", typeof(string));
                dt.Columns.Add($"{Resource.Seller} {Resource.Equipment} {Resource.Active}", typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Name, Resource.Client), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.CURP, Resource.Client), typeof(string));
                dt.Columns.Add(Resource.Gender, typeof(string));
                dt.Columns.Add("Edad", typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", "Telefono", Resource.Client), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Address, Resource.Client), typeof(string));
                dt.Columns.Add(Resource.SubmittedProof, typeof(string));
                dt.Columns.Add("Ref1 " + Resource.Name, typeof(string));
                dt.Columns.Add("Ref1 Telefono", typeof(string));
                dt.Columns.Add("Ref1 " + Resource.Address, typeof(string));
                dt.Columns.Add("Ref2 " + Resource.Name, typeof(string));
                dt.Columns.Add("Ref2 Telefono", typeof(string));
                dt.Columns.Add("Ref2 " + Resource.Address, typeof(string));
                dt.Columns.Add(Resource.CustomerRatings, typeof(decimal));
                dt.Columns.Add(Resource.CircleRating, typeof(decimal));
                dt.Columns.Add(Resource.BureauRating, typeof(decimal));
                dt.Columns.Add($"{Resource.Type} Scoring", typeof(string));
                dt.Columns.Add(Resource.TypeCredit, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Product, Resource.Credit), typeof(string));
                dt.Columns.Add("#" + Resource.Credit, typeof(string));
                dt.Columns.Add(Resource.ActivationDate, typeof(string));
                dt.Columns.Add(Resource.PlannedCompletionDate, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.AmountProduct, typeof(decimal));
                dt.Columns.Add("Monto Preautorizado", typeof(decimal));
                dt.Columns.Add(Resource.Term, typeof(string));
                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.RAM, typeof(string));
                dt.Columns.Add(Resource.Processor, typeof(string));
                dt.Columns.Add(Resource.Screen, typeof(string));
                dt.Columns.Add(Resource.IMEI, typeof(string));
                dt.Columns.Add(Resource.IMEI + " 2", typeof(string));
                dt.Columns.Add(Resource.Padlock, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Price, Resource.Sale), typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Payment, Resource.Initial), typeof(decimal));
                dt.Columns.Add("Pago Enganche", typeof(decimal));
                dt.Columns.Add($"% {Resource.Deposit}", typeof(decimal));
                dt.Columns.Add("Pago Comisiones", typeof(decimal));
                dt.Columns.Add("Pago Diferencial", typeof(decimal));
                dt.Columns.Add("Pago Adicional", typeof(decimal));
                dt.Columns.Add("Total Capital", typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.Interest), typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.Credit), typeof(decimal));
                dt.Columns.Add(Resource.AnnualInterest, typeof(decimal));
                dt.Columns.Add(Resource.WeeklyPayment, typeof(decimal));
                dt.Columns.Add("Total Pagado", typeof(decimal));
                dt.Columns.Add("Capital Pagado", typeof(decimal));
                dt.Columns.Add("Intereses Pagados", typeof(decimal));
                dt.Columns.Add("Total Pendiente", typeof(decimal));
                dt.Columns.Add("Capital Pendiente", typeof(decimal));
                dt.Columns.Add("Intereses Pendientes", typeof(decimal));
                dt.Columns.Add("Total Importe Vencido", typeof(decimal));
                dt.Columns.Add("Capital Vencido", typeof(decimal));
                dt.Columns.Add("Intereses Vencidos", typeof(decimal));
                dt.Columns.Add("Total por Vencer", typeof(decimal));
                dt.Columns.Add("Capital por Vencer", typeof(decimal));
                dt.Columns.Add("Intereses por Vencer", typeof(decimal));
                dt.Columns.Add("Plazos Pagados", typeof(int));
                dt.Columns.Add("Plazos Pendientes", typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Deadlines, "Atrasados"), typeof(string));
                dt.Columns.Add("Ultimo Comentario " + @Resource.Collection, typeof(string));
                dt.Columns.Add(string.Format("{0} {1} {2}", Resource.Last2, Resource.Date, Resource.Payment), typeof(string));
                dt.Columns.Add(string.Format("{0} {1} {2} {3}", Resource.Next, Resource.Date, Resource.Of2.ToLower(), Resource.Payment), typeof(string));
                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                //List<int> Status = new List<int>();
                //if (cmbStatus != null)
                //    Status.Add(cmbStatus.Value);

                //if ((User.IsInRole("Ventas") || User.IsInRole("Vendedor")) && _Company.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                //    cmbSeller = CurrentUserId;

                //var Sales = _SaleRepository.GetCustomerRequestForUser(DateStart, DateEnd, cmbApplicant, cmbCustomer, Status, CurrentUserId, cmbCurrency, cmbTypeSale, CurrentCompanyId, cmbSeller, WarehouseId, null);


                var dato = _ReportsCreditsService.ReportPortafolioDetails(DateStart, DateEnd, CurrentCompanyId, DivsionId, ZoneId, State, City, PlazaId, WarehouseId, SellerId, StatusCreditos);
                //foreach (var item in dato)
                //    lista.Add(new RPortafolioDetailsVM(item));

                foreach (var item in dato)
                {
                    var detail = new RPortafolioDetailsVM(
                        item
                        );




                    dt.Rows.Add(
                        detail.OrigenCredito,
                        detail.Division,
                        detail.Zona,
                        detail.Estado,
                        detail.Ciudad,
                        detail.Plaza,
                        detail.Sucursal,
                        detail.NombreVendedor,
                        detail.VendedorCreditoActivo,
                        detail.NombreVendedorVenta,
                        detail.VendedorEquipoActivo,
                        detail.NombreCliente,
                        detail.CURPCliente,
                        detail.GeneroCliente,
                        detail.Edad,
                        detail.TelefonoCliente,
                        detail.DireccionCliente,
                        detail.EntregoComprabante,
                        detail.ClientePrimeraReferenciaNombre,
                        detail.ClientePrimeraReferenciaTelefono,
                        detail.ClientePrimeraReferenciaDireccion,
                        detail.ClienteSegundaReferenciaNombre,
                        detail.ClienteSegundaReferenciaTelefono,
                        detail.ClienteSegundaReferenciaDireccion,
                        detail.CalifBuroCredito == null || detail.CalifBuroCredito == "N/A" ? 0 : decimal.Parse(detail.CalifBuroCredito),
                        detail.CalifCirculoCredito == null || detail.CalifCirculoCredito == "N/A" ? 0 : decimal.Parse(detail.CalifCirculoCredito),
                        detail.CalifBuro == null || detail.CalifBuro == "N/A" ? 0 : decimal.Parse(detail.CalifBuro),
                        detail.TipoScoring,
                        detail.Tipo_Credito,
                        detail.Producto_Credito,
                        detail.NumCredito.ToString("D8"),
                        detail.Fecha_Activacion_Credito,
                        detail.Fecha_Planeada_TerminacionCredito,
                        detail.Estatus_Credito,
                        detail.Monto_Autorizado == null || detail.Monto_Autorizado == "N/A" ? 0 : decimal.Parse(detail.Monto_Autorizado.TrimStart('$')),
                        detail.Monto_PreAutorizado == null || detail.Monto_PreAutorizado == "N/A" ? 0 : decimal.Parse(detail.Monto_PreAutorizado.TrimStart('$')),
                        detail.Plazo,
                        detail.MarcaDispositivo,
                        detail.ModeloDispositivo,
                        detail.ArticuloDispositivo,
                        detail.DispositivoRAM,
                        detail.DispositivoProcesador,
                        detail.DispositivoPantalla,
                        detail.IMEI,
                        detail.IMEI2,
                        detail.CandadoDispositivo,
                        detail.Precio_Venta == null || detail.Precio_Venta == "N/A" ? 0 : decimal.Parse(detail.Precio_Venta.TrimStart('$')),
                        detail.Pago_Inicial == null || detail.Pago_Inicial == "N/A" ? 0 : decimal.Parse(detail.Pago_Inicial.TrimStart('$')),
                        detail.Pago_Enganche == null || detail.Pago_Enganche == "N/A" ? 0 : decimal.Parse(detail.Pago_Enganche.TrimStart('$')),
                        detail.PorcentajeEnganche,
                        detail.Pago_Comisiones == null || detail.Pago_Comisiones == "N/A" ? 0 : decimal.Parse(detail.Pago_Comisiones.TrimStart('$')),
                        detail.Pago_Diferencial == null || detail.Pago_Diferencial == "N/A" ? 0 : decimal.Parse(detail.Pago_Diferencial.TrimStart('$')),
                        detail.Pago_Adicional == null || detail.Pago_Adicional == "N/A" ? 0 : decimal.Parse(detail.Pago_Adicional.TrimStart('$')),
                        detail.Total_Capital == null || detail.Total_Capital == "N/A" ? 0 : decimal.Parse(detail.Total_Capital.TrimStart('$')),
                        detail.Total_Interes == null || detail.Total_Interes == "N/A" ? 0 : decimal.Parse(detail.Total_Interes.TrimStart('$')),
                        detail.TotalCredito == null || detail.TotalCredito == "N/A" ? 0 : decimal.Parse(detail.TotalCredito.TrimStart('$')),
                        detail.Interes_Anual == null ? 0 : decimal.Parse(detail.Interes_Anual.TrimEnd('%')),
                        detail.Pago_Semanal == null || detail.Pago_Semanal == "N/A" ? 0 : decimal.Parse(detail.Pago_Semanal.TrimStart('$')),
                        detail.TotalPagado == null || detail.TotalPagado == "N/A" ? 0 : decimal.Parse(detail.TotalPagado.TrimStart('$')),
                        detail.Capital_Pagado == null || detail.Capital_Pagado == "N/A" ? 0 : decimal.Parse(detail.Capital_Pagado.TrimStart('$')),
                        detail.Intereses_Pagados == null || detail.Intereses_Pagados == "N/A" ? 0 : decimal.Parse(detail.Intereses_Pagados.TrimStart('$')),
                        detail.TotalPendiente,
                        detail.Capital_Pendiente,
                        detail.Intereses_Pendientes,
                        detail.Total_Importe_Vencido == null || detail.Total_Importe_Vencido == "N/A" ? 0 : decimal.Parse(detail.Total_Importe_Vencido.TrimStart('$')),
                        detail.Capital_Vencido == null || detail.Capital_Vencido == "N/A" ? 0 : decimal.Parse(detail.Capital_Vencido.TrimStart('$')),
                        detail.Intereses_Vencidos == null || detail.Intereses_Vencidos == "N/A" ? 0 : decimal.Parse(detail.Intereses_Vencidos.TrimStart('$')),
                        detail.TotalPorVencer,
                        detail.CapitalPorVencer,
                        detail.InteresesPorVencer,
                        detail.PLazos_Pagados,
                        detail.Plazos_Pendientes,
                        detail.PlazosAtrasados,
                        detail.UltimoComentarioCobranza,
                        detail.FechaUltimoPago,
                        detail.FechaSiguentePago
                     );
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.Credit, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }


        public ActionResult GetExcelAmortizationPeriod(DateTime DateStart, DateTime DateEnd)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add(Resource.Credit, typeof(string));
                dt.Columns.Add(Resource.Customer, typeof(string));
                dt.Columns.Add(Resource.Amortization, typeof(string));
                dt.Columns.Add(Resource.DueDate, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Amount, Resource.Amortization), typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", "Capital", Resource.Amortization), typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", "Intereses", Resource.Amortization), typeof(decimal));
                dt.Columns.Add(Resource.DatetoPay, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                var dato = _ReportsCreditsService.ReportAmortizationStatementByPeriod(DateStart, DateEnd);


                foreach (var item in dato)
                {
                    var detail = new RAmortizationStatementByPeriodVM(
                        item
                        );




                    dt.Rows.Add(
                        detail.Division,
                        detail.Zona,
                        detail.Estado,
                        detail.Ciudad,
                        detail.Plaza,
                        detail.Sucursal,
                        detail.NombreVendedor,
                        detail.NumCredito,
                        detail.NombreCliente,
                        detail.NumAmortizacion,
                        detail.Fecha_Vencimiento,
                        detail.Monto_Amortizacion == null || detail.Monto_Amortizacion == "N/A" ? 0 : decimal.Parse(detail.Monto_Amortizacion.TrimStart('$')),
                        detail.Capital_Amortizacion == null || detail.Capital_Amortizacion == "N/A" ? 0 : decimal.Parse(detail.Capital_Amortizacion.TrimStart('$')),
                        detail.Interes_Amortizacion == null || detail.Interes_Amortizacion == "N/A" ? 0 : decimal.Parse(detail.Interes_Amortizacion.TrimStart('$')),
                        detail.Fecha_Pago,
                        detail.Estatus


                     );
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.Amortization, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }

        public ActionResult ReportPaymentRecived()
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime DateEnd = DateTime.Now;
            try
            {

                ICollection<RPaymentReceivedAdminByPeriodVM> lista = new List<RPaymentReceivedAdminByPeriodVM>();


                var dato = _ReportsCreditsService.ReportPaymentReceivedAdminByPeriod(DateStart, DateEnd, null);

                foreach (var item in dato)
                    lista.Add(new RPaymentReceivedAdminByPeriodVM(item));





            }
            catch (Exception)
            {

                throw;
            }

            //ViewBag.ActionMenuUrl = "/Credit/ReportCR/ReportPaymentRecived";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View();
        }


        [HttpPost]

        public ActionResult ReportPaymentRecived(DateTime DateStart, DateTime DateEnd, int? CreditoId)
        {

            ICollection<RPaymentReceivedAdminByPeriodVM> lista = new List<RPaymentReceivedAdminByPeriodVM>();
            try
            {




                var dato = _ReportsCreditsService.ReportPaymentReceivedAdminByPeriod(DateStart, DateEnd, CreditoId);

                foreach (var item in dato)
                    lista.Add(new RPaymentReceivedAdminByPeriodVM(item));






            }
            catch (Exception)
            {

                throw;
            }
            //ViewBag.ActionMenuUrl = "/Credit/ReportCR/ReportPaymentRecived";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View(lista);
        }



        public ActionResult AmortizationPeriod()
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ICollection<RAmortizationStatementByPeriodVM> lista = new List<RAmortizationStatementByPeriodVM>();
            try
            {


                //var dato = _ReportsCreditsService.ReportAmortizationStatementByPeriod(DateTime.Parse("2024-05-01 11:01:20.190"), DateTime.Parse("2024-09-02 11:01:20.190"));

                //foreach (var item in dato)
                //    lista.Add(new RAmortizationStatementByPeriodVM(item));



            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/AmortizationPeriod";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View();
        }
        [HttpPost]
        public ActionResult AmortizationPeriod(DateTime DateStart, DateTime DateEnd)
        {

            ICollection<RAmortizationStatementByPeriodVM> lista = new List<RAmortizationStatementByPeriodVM>();
            try
            {


                var dato = _ReportsCreditsService.ReportAmortizationStatementByPeriod(DateStart, DateEnd);

                foreach (var item in dato)
                    lista.Add(new RAmortizationStatementByPeriodVM(item));



            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/AmortizationPeriod";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View(lista);
        }

        public ActionResult ReportSalesProccessCT()
        {
            DateTime DateStart = DateTime.Now;
            ICollection<RSaleProcessCtVM> lista = new List<RSaleProcessCtVM>();

            //ViewBag.ActionMenuUrl = "/Credit/ReportCR/ReportSalesProccessCT";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View();
        }

        [HttpPost]
        public ActionResult ReportSalesProccessCT(DateTime Date)
        {
            DateTime DateStart = DateTime.Now;
            ICollection<RSaleProcessCtVM> lista = new List<RSaleProcessCtVM>();

            try
            {
                var lstRSaleProcessVt = _ReportsCreditsService.ReportSalesProccessCT(Date);

                foreach (var item in lstRSaleProcessVt)
                {
                    lista.Add(item);
                }
            }
            catch (Exception) { }

            //ViewBag.ActionMenuUrl = "/Credit/ReportCR/ReportSalesProccessCT";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.DateStart = DateStart;
            return View(lista);
        }

        public ActionResult GetExcelReportSalesProccessCT(DateTime Date)
        {
            ICollection<RSaleProcessCtVM> lista = new List<RSaleProcessCtVM>();

            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.Date, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(string.Format("# {0} fotos", Resource.Total), typeof(string));
                dt.Columns.Add("# Fotos exitosas", typeof(int));
                dt.Columns.Add(string.Format("# {0} preautorizados", Resource.Credits), typeof(string));
                dt.Columns.Add("# Créditos otorgados hoy, activados hoy", typeof(string));
                dt.Columns.Add("# Créditos activados hoy, creados otro día", typeof(string));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                var lstRSaleProcessVt = _ReportsCreditsService.ReportSalesProccessCT(Date);

                foreach (var detail in lstRSaleProcessVt)
                {
                    dt.Rows.Add(detail.Fecha,
                                detail.WarehouseName,
                                detail.TotalFotos,
                                detail.FotosExitosas,
                                detail.CreditosPreautorizados,
                                detail.CreditosActivadosMismoDiaCreadosMismoDia,
                                detail.CreditosActivadosMismoDiaCreadosDiferenteDia);
                }

                string fileName = string.Format("{0}_{1}_{2}_{3}", Resource.Process, Resource.Sale, "CT", Date.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception) { return Content("No file name provided"); }
        }

        public ActionResult GetExcelReportPaymentRecivedProccessCT(DateTime DateStart, DateTime DateEnd, int? CreditoId)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add($"# {Resource.Credit}", typeof(int));
                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.IMEI, typeof(string));

                dt.Columns.Add(Resource.Customer, typeof(string));
                dt.Columns.Add(Resource.DatetoPay, typeof(string));
                dt.Columns.Add($"{Resource.Hour} {Resource.Payment}", typeof(string));
                dt.Columns.Add(Resource.PaymentAmount, typeof(decimal));
                dt.Columns.Add(Resource.PaymentChannel, typeof(string));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                var lstRSaleProcessVt = _ReportsCreditsService.ReportPaymentReceivedAdminByPeriod(DateStart, DateEnd, CreditoId);

                foreach (var detail in lstRSaleProcessVt)
                {
                    dt.Rows.Add(detail.Division,
                                detail.Zona,
                                detail.Estado,
                                detail.Ciudad,
                                detail.Plaza,
                                detail.Sucursal,
                                detail.NombreVendedor,
                                detail.NumCredito,
                                detail.Marca,
                                detail.Modelo,
                                detail.IMEI,
                                detail.NombreCliente,
                                detail.Fecha_Pago.HasValue ? detail.Fecha_Pago.Value.ToString("yyyy-MM-dd") : "",
                                detail.Fecha_Pago.HasValue ? detail.Fecha_Pago.Value.ToString("HH:mm:ss") : "",
                                detail.Monto_Pago,
                                detail.Canal_Pago);
                }

                string fileName = $"{Resource.Process}_{Resource.Payments}{Resource.Received}_CT_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception ex) { return Content("No file name provided"); }
        }


        public ActionResult BranchOffice()
        {
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/BranchOffice";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Division = _ComboBoxExtensions.GetDivision(CurrentCompanyId, true);
            ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true);
            ViewBag.State = _ComboBoxExtensions.GetState(1, true);
            ViewBag.City = _ComboBoxExtensions.GetCity(null, true);
            ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _ComboBoxExtensions.GetBranchType(CurrentCompanyId, true).Where(x => x.Value == "8").ToList();
            var convenios = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true).ToList();
            convenios.Insert(0, new SelectListItem
            {
                Value = "0",
                Text = Resource.Emptys
            });
            ViewBag.Convenio = convenios;
            var templatecredit = _ComboBoxExtensions.GetTemplateCredito(CurrentCompanyId, true).ToList();
            templatecredit.Insert(0, new SelectListItem
            {
                Value = "0",
                Text = Resource.Emptys
            });
            ViewBag.TemplateCredit = templatecredit;

            return View();
        }
        [HttpPost]
        public ActionResult BranchOffice(
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? TypeWarehouseId = null,
            int? ConvenioId = null,
            int? SocioId = null,
            int? TemplateCreditId = null)
        {
            ViewBag.Division = _ComboBoxExtensions.GetDivision(CurrentCompanyId, true);
            ViewBag.Zone = _ComboBoxExtensions.GetZone(CurrentCompanyId, true);
            ViewBag.State = _ComboBoxExtensions.GetState(1, true);
            ViewBag.City = _ComboBoxExtensions.GetCity(null, true);
            ViewBag.Plaza = _ComboBoxExtensions.GetPlaza(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _ComboBoxExtensions.GetBranchType(CurrentCompanyId, true).Where(x => x.Value == "8").ToList();
            var convenios = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true).ToList();
            convenios.Insert(0, new SelectListItem
            {
                Value = "0",
                Text = Resource.Emptys
            });
            ViewBag.Convenio = convenios;
            var templatecredit = _ComboBoxExtensions.GetTemplateCredito(CurrentCompanyId, true).ToList();
            templatecredit.Insert(0, new SelectListItem
            {
                Value = "0",
                Text = Resource.Emptys
            });
            ViewBag.TemplateCredit = templatecredit;

            var ReportWarehouse = _ReportsCreditsService.ReportWarehouse(DivisionId, ZoneId, StateId, CityId, PlazaId, TypeWarehouseId, ConvenioId, SocioId, TemplateCreditId);

            ViewBag.ActionMenuUrl = "/Credit/ReportCR/BranchOffice";
            ViewBag.ActionMenuOperation = "Detail";
            return View(ReportWarehouse);
        }
        public ActionResult GetExcelBranchOffice(int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? TypeWarehouseId = null,
            int? ConvenioId = null,
            int? SocioId = null,
            int? TemplateCreditId = null)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add($"{Resource.Code} {Resource.BranchOffice}", typeof(string));
                dt.Columns.Add($"{Resource.Name} {Resource.BranchOffice}", typeof(string));
                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add($"{Resource.Type}{Resource.BranchOffice}", typeof(string));
                dt.Columns.Add(Resource.Active, typeof(string));
                dt.Columns.Add(Resource.Agreement, typeof(string));
                dt.Columns.Add(Resource.Partner, typeof(string));
                dt.Columns.Add($"{Resource.Template} {Resource.Credit}", typeof(string));



                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                var dato = _ReportsCreditsService.ReportWarehouse(DivisionId, ZoneId, StateId, CityId, PlazaId, TypeWarehouseId, ConvenioId, SocioId, TemplateCreditId);


                foreach (var detail in dato)
                {
                    dt.Rows.Add(detail.CodigoSucursal,
                        detail.NombreSucursal,
                        detail.Division,
                        detail.Zona,
                        detail.Estado,
                        detail.Ciudad,
                        detail.Plaza,
                        detail.TipoSucusal,
                        detail.Activo ? Resource.Yes : Resource.No,
                        detail.Convenio,
                        detail.Socio,
                        detail.PlantillaCredito);
                }
                string fileName = $"{Resource.Report}_{Resource.General}_{Resource.BranchOffice}_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }



        #region InvoicedRequests
        public ActionResult InvoicedRequests()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.ActionMenuUrl = "/Credit/ReportCR/InvoicedRequests";
            ViewBag.ActionMenuOperation = "Detail";

            return View();
        }

        [HttpPost]
        public ActionResult InvoicedRequests(DateTime DateStart, DateTime DateEnd,int? Origin,int? Type)
        {
            ViewBag.ActionMenuUrl = "/Credit/ReportCR/InvoicedRequests";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            var InvoicedRequests = _ReportsCreditsService.ReportInvoicedRequests(DateStart, DateEnd, Type,Origin );

            return View(InvoicedRequests);
        }

        #endregion

        #region FinancialPortfolioDashboard
        public ActionResult FinancialPortfolioDashboard()
        {
            DateTime DateStartSale = DateTime.Now;
            DateTime DateEndSale = DateTime.Now;
            DateTime DateStartPayment = DateTime.Now;
            DateTime DateEndPayment = DateTime.Now;

            ViewBag.DateStartSale = DateStartSale;
            ViewBag.DateEndSale = DateEndSale;
            ViewBag.DateStartPayment = DateStartPayment;
            ViewBag.DateEndPayment = DateEndPayment;

            return View();
        }

        [HttpPost]
        public ActionResult FinancialPortfolioDashboard(DateTime DateStartSale, DateTime DateEndSale, DateTime DateStartPayment, DateTime DateEndPayment)
        {
            ViewBag.DateStartSale = DateStartSale;
            ViewBag.DateEndSale = DateEndSale;
            ViewBag.DateStartPayment = DateStartPayment;
            ViewBag.DateEndPayment = DateEndPayment;

            var creditos = _ReportsCreditsService.FinancialPortfolioDashboard(DateStartSale, DateEndSale, DateStartPayment, DateEndPayment);

            return View(creditos);
        }

        #region Excel
        public ActionResult GetExcelInvoicedRequests(DateTime DateStart, DateTime DateEnd, int? Origin, int? Type)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add($"{Resource.Date} {Resource.Request2}", typeof(string));
                dt.Columns.Add($"{Resource.Folio} {Resource.Invoice}", typeof(string));
                dt.Columns.Add("UUID", typeof(string));
                dt.Columns.Add(Resource.Type, typeof(string));
                dt.Columns.Add(Resource.Origin, typeof(string));
                dt.Columns.Add(Resource.Observations, typeof(string));
                dt.Columns.Add(Resource.Subtotal, typeof(string));
                dt.Columns.Add("IVA", typeof(string));
                dt.Columns.Add(Resource.Total, typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                var dato = _ReportsCreditsService.ReportInvoicedRequests(DateStart, DateEnd, Type,Origin);


                foreach (var detail in dato)
                {
                    dt.Rows.Add(detail.DateRequest,
                        detail.Folio,
                        detail.UUID,
                        detail.TypeDocumentId == 1 ? Resource.Sale : Resource.Payment,
                        detail.CargaId == null ? Resource.TotalCredit : "LesPago",
                        detail.Observations,
                        detail.SubTotal,
                        detail.IVA,
                        detail.Total);
                }
                string fileName = $"{Resource.Report}_{Resource.General}_{Resource.Requests}_{Resource.Invoiced2}_{DateStart.ToString("yyyy_MM_dd")}-{DateEnd.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }
        #endregion

        #endregion

        #region

        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_ComboBoxExtensions.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }
        public ActionResult GetSociosForConvenio(int ConvenioId)
        {
            try
            {

                var Socio = _ComboBoxExtensions.GetSocioForConvenio(CurrentCompanyId, true, ConvenioId).ToList();
                Socio.Insert(0, new SelectListItem
                {
                    Value = "",
                    Text = $"{Resource.Select}"
                });
                Socio.Insert(1, new SelectListItem
                {
                    Value = "0",
                    Text = Resource.Emptys
                });

                return Json(Socio);
            }
            catch { return Json(0); }
        }
        private List<SelectListItem> GetSociosSelectList(int CompanyId, bool? Active)
        {
            var socios = _CreSocioRepository
                .FindBy(x => x.Cat_CompanyId_FK == CompanyId &&
                            (Active == null || x.Active == Active))
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList();

            socios.Insert(0, new SelectListItem
            {
                Value = "0",
                Text = Resource.Emptys,
            });

            return socios;
        }


        #endregion


        public ActionResult AccountStatus(int? Id)
        {
            ITNS.ERP.Web.Helpers.Credit.CreEstadoCuentaVM EstadoCuenta = null;
            try
            {
                if (Id != null)
                {
                    EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(Id.Value, false, null, string.Empty);
                }
            }
            catch { EstadoCuenta = null; }
            return View(EstadoCuenta);
        }


        #region private


        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {

                yield return new SelectListItem { Text = "Pre Autorizado", Value = "00" };
                yield return new SelectListItem { Text = "En Tiempo", Value = "01" };
                yield return new SelectListItem { Text = "Con Retraso", Value = "02" };
                yield return new SelectListItem { Text = "En Fraude", Value = "03" };
                yield return new SelectListItem { Text = "Terminado Fraude", Value = "04" };
                yield return new SelectListItem { Text = "Terminado Liquidado", Value = "05" };
                yield return new SelectListItem { Text = "Cancelado", Value = "06" };
                yield return new SelectListItem { Text = "Caducado", Value = "10" };
                yield return new SelectListItem { Text = "Cancelacion Aprobada", Value = "50" };
                yield return new SelectListItem { Text = "Cancelacion Denegada", Value = "51" };
                yield return new SelectListItem { Text = "Devolucion Aprobada", Value = "52" };
                yield return new SelectListItem { Text = "Devolucion Denegada", Value = "53" };
                yield return new SelectListItem { Text = "Terminado Cancelado", Value = "101" };
                yield return new SelectListItem { Text = "Terminado Devolución", Value = "102" };
                yield return new SelectListItem { Text = "Terminado Castigado", Value = "103" };

            }
        }


        private IEnumerable<SelectListItem> CbmStatusCredito
        {
            get
            {

                yield return new SelectListItem { Text = "Pre Autorizado", Value = "0" };
                yield return new SelectListItem { Text = "Activo En Tiempo", Value = "1" };
                yield return new SelectListItem { Text = "Activo Con Retraso", Value = "2" };
                yield return new SelectListItem { Text = "En Fraude", Value = "3" };
                yield return new SelectListItem { Text = "Terminado Fraude", Value = "4" };
                yield return new SelectListItem { Text = "Terminado Correcto", Value = "5" };
                yield return new SelectListItem { Text = "Cancelado", Value = "6" };
                yield return new SelectListItem { Text = "Caducado", Value = "10" };
                yield return new SelectListItem { Text = "Cancelacion Aprobada", Value = "50" };
                yield return new SelectListItem { Text = "Cancelacion Denegada", Value = "51" };
                yield return new SelectListItem { Text = "Devolucion Aprobada", Value = "52" };
                yield return new SelectListItem { Text = "Devolucion Denegada", Value = "53" };
                yield return new SelectListItem { Text = "Terminado Cancelado", Value = "101" };
                yield return new SelectListItem { Text = "Terminado Devolución", Value = "102" };
                yield return new SelectListItem { Text = "Terminado Castigado", Value = "103" };

            }
        }

        #endregion

    }
}