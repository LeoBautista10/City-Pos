using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Web.Helpers.Credit;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http;
using ITNS.ERP.Data;
using System.Net;
using System.Net.Mail;
using iTextSharp.text.pdf;
using System.Text;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Credit.ViewModels.STP;
using ITNS.ERP.Services.Credit.ViewModels.CreditInfo;
using System.Data;
using System.Data.SqlClient;
using ITNS.ERP.Localization;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Web.Helpers;
using System.Threading;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class TestController : BaseController
    {
        #region Propierties
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Plaza> _PlazaRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _DispositivoRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CrePagoAmortizacion> _CrePagoAmortizacionRepository;
        private readonly Sqids.SqidsEncoder _sqids;

        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;

        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;

        private readonly IEntityBaseRepository<Menu> _MenuRepository;
        private readonly IEntityBaseRepository<RoleMenu> _RoleMenuRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;

        private readonly ICirculoCreditoService _CirculoCreditoService;
        private readonly IMoffinService _MoffinService;
        private readonly ICodigoPostalService _CodigoPostalService;
        private readonly ISTPService _STPService;

        private readonly ICreditInfoService _CreditInfo;
        private readonly ICreditoService _CreditoService; 
        private readonly IHeyBankService _HeyBankService;
        private readonly IConektaEfectivoService _ConektaEfectivoService;
        private readonly IConektaTarjetaService _ConektaTarjetaService;
        private readonly IConektaService _ConektaService;
        private readonly IOXXOPayService _OXXOPayService;

        private readonly IConvenioComisionesService _ConvenioComisionesService;
        private readonly ICalificacionService _CalificacionService;
        private readonly IPonderacionService _PonderacionService;
        private readonly ICreditPOSService _CreditPOSService;

        private readonly IReportsCreditsService _IReportsCreditsService;

        private readonly ICreditInvoiceService _CreditInvoiceService;

        private readonly ICreditEvalService _CreditEvalService;

        private readonly IWorkFlowTracker _WorkFlowTracker;

        private readonly IWorkFlowService _WorkFlowService;

        INotificationServices _notificationServices;


        #endregion

        #region Constructor
        public TestController(
            IUnitOfWork unitOfWork,
            IEntityBaseRepository<Plaza> PlazaRepository,
            IEntityBaseRepository<CreProducto> CreProductoRepository,
            IEntityBaseRepository<CreDispositivo> DispositivoRepository,
            IEntityBaseRepository<Article> ArticleRepository,
            IEntityBaseRepository<CreCredito> CreCreditoRepository,
            IEntityBaseRepository<CreDispositivo> CreDispositivoRepository,
            IEntityBaseRepository<CrePagos> CrePagosRepository,
            IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository,
            IEntityBaseRepository<CrePagoAmortizacion> CrePagoAmortizacionRepository,
            INotificationServices notificationServices

            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository

            , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository

            , IEntityBaseRepository<Menu> MenuRepository
            , IEntityBaseRepository<RoleMenu> RoleMenuRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , ICirculoCreditoService CirculoCreditoService
            , IMoffinService MoffinService
            , ICodigoPostalService CodigoPostalService
            , ISTPService STPService
            , Sqids.SqidsEncoder sqids
            , ICreditInfoService CreditInfo
            , IHeyBankService HeyBankService
            , ICreditoService CreditoService
            , IConektaEfectivoService ConektaEfectivoService
            , IConektaTarjetaService ConektaTarjetaService
            , IConektaService ConektaService
            , IOXXOPayService OXXOPayService
            , IConvenioComisionesService ConvenioComisionesService
            , ICalificacionService CalificacionService
            , IPonderacionService PonderacionService
            , ICreditPOSService CreditPOSService
            , ICreditInvoiceService CreditInvoiceService
            , IReportsCreditsService IReportsCreditsService
            , ICreditEvalService CreditEvalService
            , IWorkFlowTracker WorkFlowTracker
            , IWorkFlowService WorkFlowService
        ) : base(unitOfWork)
        {
            _ArticleRepository = ArticleRepository;
            _notificationServices = notificationServices;
            _CreCreditoRepository = CreCreditoRepository;
            _CrePagosRepository = CrePagosRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CrePagoAmortizacionRepository = CrePagoAmortizacionRepository;

            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;

            _RetailTypeSaleRepository = RetailTypeSaleRepository;

            _MenuRepository = MenuRepository;
            _RoleMenuRepository = RoleMenuRepository;
            _UserRoleRepository = UserRoleRepository;

            _DispositivoRepository = DispositivoRepository;

            _CreProductoRepository = CreProductoRepository;

            _PlazaRepository = PlazaRepository;

            _CreClienteRepository = CreClienteRepository;
            _sqids = sqids;
            _CirculoCreditoService = CirculoCreditoService;
            _MoffinService = MoffinService;
            _CodigoPostalService = CodigoPostalService;
            _CreDispositivoRepository = CreDispositivoRepository;
            _STPService = STPService;

            _CreditInfo = CreditInfo;
            _CreditoService = CreditoService;
            _HeyBankService = HeyBankService;
            _ConektaEfectivoService = ConektaEfectivoService;
            _ConektaTarjetaService = ConektaTarjetaService;
            _ConektaService = ConektaService;
            _OXXOPayService = OXXOPayService;
            _ConvenioComisionesService = ConvenioComisionesService;

            _CalificacionService = CalificacionService;

            _PonderacionService = PonderacionService;

            _CreditPOSService = CreditPOSService;

            _CreditInvoiceService = CreditInvoiceService;
            _IReportsCreditsService = IReportsCreditsService;

            _CreditEvalService = CreditEvalService;

            _WorkFlowTracker = WorkFlowTracker;

            _WorkFlowService = WorkFlowService;

        }

        #endregion

        #region TestActionsPepe

        public ActionResult PruebaCorreoTelefono()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PruebaCorreoTelefono(string Id)
        {
            ViewBag.Id = Id;
            ViewBag.DatoValido = Id.IsMail();
            return View();
        }

        public bool IsPhoneNumberValid(string PhoneNumber)
        {
            try
            {
                PhoneNumber = PhoneNumber.Trim();

                if (!PhoneNumber.All(char.IsDigit))
                    return false;

                if (string.IsNullOrEmpty(PhoneNumber))
                    return false;

                if (PhoneNumber.Contains(" "))
                    return false;

                if (PhoneNumber.Length < 10)
                    return false;

                return true;
            }
            catch { return false; }
        }

        public bool IsMailValid(string emailaddress)
        {
            try
            {
                var addr = new MailAddress(emailaddress);
                return true; // emailaddress.IsMail();
            }
            catch { }
            {
                return false;
            }
        }

        public ActionResult Wf()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Wf(string X)
        {
            ViewBag.X = X;
            
            _WorkFlowTracker.RegistrarProceso(CurrentUserId: CurrentUserId, WorkFlowCode: "WF001", EventCode: "EVT002");

            _CreditEvalService.RangoPorScore(385, 1, null);

            _WorkFlowTracker.TerminarProceso(CurrentUserId: CurrentUserId,
                                             WorkFlowEventMeasurementId: _WorkFlowTracker.EventId,
                                             WorkFlowMeasurementId: null);

            //_WorkFlowTracker.RegistrarEvento(CurrentUserId, _WorkFlowTracker.GetEventIdByCode("EVT003").Value, _WorkFlowTracker.WorkFlowId.Value);

            //_CreditEvalService.RangoPorScore(385, 1, null);

            //_WorkFlowTracker.TerminarEvento(CurrentUserId, _WorkFlowTracker.EventId.Value);

            //_WorkFlowTracker.TerminarProceso(CurrentUserId, _WorkFlowTracker.WorkFlowId.Value);

            ViewBag.Wrk = _WorkFlowTracker.WorkFlowId;

            ViewBag.Evt = _WorkFlowTracker.EventId;

            Response.Cookies.Add(new HttpCookie("Wrk", _WorkFlowTracker.WorkFlowId.ToString())
            {
                HttpOnly = false
            });
            Response.Cookies.Add(new HttpCookie("Evt", _WorkFlowTracker.EventId.ToString())
            {
                HttpOnly = false
            });
            Response.Cookies.Add(new HttpCookie("EvtType", _WorkFlowTracker.EventType.ToString())
            {
                HttpOnly = false
            });

            return View();
        }

        public ActionResult Wf2()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Wf3()
        {

            dynamic Wrk = Request.Headers["X-Wrk-Id"] ?? Request.Cookies["Wrk"]?.Value;
            dynamic Evt = Request.Headers["X-Evt-Id"] ?? Request.Cookies["Evt"]?.Value;
            dynamic EvtType = Request.Headers["X-EvtType-Id"] ?? Request.Cookies["EvtType"]?.Value;

            Wrk = Convert.ToInt32(Wrk);
            Evt = Convert.ToInt32(Evt);
            EvtType = Convert.ToInt32(EvtType);

            _WorkFlowTracker.RegistrarEvento(CurrentUserId, EvtType, Wrk);

            _CreditEvalService.RangoPorScore(385, 1, null);

            _WorkFlowTracker.TerminarEvento(CurrentUserId, Evt);

            Response.Cookies.Add(new HttpCookie("Wrk", _WorkFlowTracker.WorkFlowId.ToString())
            {
                HttpOnly = false
            });
            Response.Cookies.Add(new HttpCookie("Evt", _WorkFlowTracker.EventId.ToString())
            {
                HttpOnly = false
            });
            Response.Cookies.Add(new HttpCookie("EvtType", _WorkFlowTracker.EventType.ToString())
            {
                HttpOnly = false
            });

            return Json(new { Wrk = _WorkFlowTracker.WorkFlowId.ToString(), Evt = _WorkFlowTracker.EventId.ToString(), EvtType = _WorkFlowTracker.EventType.ToString() });
        }

        public ActionResult RangoPorScore()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RangoPorScore(double Score, int ProductoId, int? Rango)
        {
            return Json(_CreditEvalService.RangoPorScore(Score, ProductoId, Rango));            
        }

        public ActionResult DeviceEnrollment()
        {
            return View();
        }

        public ActionResult TestRedirect()
        {
            return View();
        }

        public ActionResult SendRedirect()
        {

            string cookieToken;
            string formToken;

            AntiForgery.GetTokens(null, out cookieToken, out formToken);

            Response.Cookies.Add(new HttpCookie("__RequestVerificationToken", cookieToken));

            var data = new Dictionary<string, string> 
            {
                { "CURP", "MAOP920628MTSRYL01" },
                { "__RequestVerificationToken", formToken }
            };

            var url = string.Empty;
            url = "/Credit/Test/RedirectReceived";
            url = "/Credit/Eval/Customer";

            var html = Utilities.RedirectPostForm(url, data);

            return Content(html, "text/html");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RedirectReceived(FormCollection form)
        {
            ViewBag.Token = form["__RequestVerificationToken"].ToString();
            return View();
        }


        public ActionResult TruoraCustomer()
        {
            return View();
        }

        public ActionResult GetInvoiceId()
        {
            return View();
        }

        public ActionResult Truora()
        {
            return View();
        }

        public ActionResult InvoiceUpdate()
        {
            List<string> ListaDeUUIDs = new List<string>();
            //ListaDeUUIDs.Add("59CDE547-072D-41E9-AD04-2229BF9568EB");
            ListaDeUUIDs.Add("2E5D2790-A6EB-4B4D-8DB3-7F3CA0795631");
            //ListaDeUUIDs.Add("BD54A756-AC63-48FE-915C-52513BF6931E");
            //8D4E2E17-CDF2-44CF-841C-CBEB352B171C
            //BD54A756-AC63-48FE-915C-52513BF6931E

            _CreditInvoiceService.ActualizarRegistros();

            //_CreditInvoiceService.ActualizarRegistros(UUIDs: ListaDeUUIDs);
            return View("_Blank");
        }

        public ActionResult TransaccionCT()
        {
            var ServiceResponse = _CreditInvoiceService.GenerarTransaccionCancelacionCTSinVentaAsociada(1, CurrentUserId);
            return View(ServiceResponse.Message);
        }

        public ActionResult LeerArchivoExcel(string Id = "")
        {
            ViewBag.ExcelData = ReadExcel(Id);
            return View();
        }

        public string ReadExcel(string xlFile)
        {

            if (string.IsNullOrEmpty(xlFile))
                return string.Empty;

            DataTable dtTable = new DataTable();
            List<string> rowList = new List<string>();
            ISheet sheet;
            using (var stream = new FileStream(xlFile, FileMode.Open))
            {
                stream.Position = 0;
                XSSFWorkbook xssWorkbook = new XSSFWorkbook(stream);
                sheet = xssWorkbook.GetSheetAt(0);
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int j = 0; j < cellCount; j++)
                {
                    ICell cell = headerRow.GetCell(j);
                    if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                    {
                        dtTable.Columns.Add(cell.ToString());
                    }
                }
                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;
                    if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        if (row.GetCell(j) != null)
                        {
                            if (!string.IsNullOrEmpty(row.GetCell(j).ToString()) && !string.IsNullOrWhiteSpace(row.GetCell(j).ToString()))
                            {
                                rowList.Add(row.GetCell(j).ToString());
                            }
                        }
                    }
                    if (rowList.Count > 0)
                        dtTable.Rows.Add(rowList.ToArray());
                    rowList.Clear();
                }
            }
            return JsonConvert.SerializeObject(dtTable);
        }

        public ActionResult PonderacionCliente()
        {
            ViewBag.Points = 0;
            ViewBag.Dictionary = null;
            ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();
            return View();
        }

        [HttpPost]
        public ActionResult PonderacionCliente(FormCollection form)
        {
            ViewBag.Dictionary = null;
            var cliente = _CreClienteRepository.GetSingle(a => a.Id == 1);
            Dictionary<int, string> SelectedPoints = new Dictionary<int, string>();
            Dictionary<string, string> Ponderaciones = new Dictionary<string, string>();
            foreach (var ponderacion in _PonderacionService.GetClientPointsByCriteria())
            {
                string data = "Not set.";
                if (form["Ponderacion_" + ponderacion.CriterioId] != null)
                {
                    data = form["Ponderacion_" + ponderacion.CriterioId].ToString();
                    switch (ponderacion.CriterioId)
                    {
                        case (int)CriterioEvaluacionCliente.Edad:
                            cliente.DinamicoEdadValor = Convert.ToInt32(data);
                            break;
                        case (int)CriterioEvaluacionCliente.IngresosSemanal:
                            cliente.DinamicoIngresoSemanalValor = Convert.ToInt32(data);
                            break;
                        case (int)CriterioEvaluacionCliente.AntiguedadLaboral:
                            cliente.DinamicoAntiguedadLaboralValor = Convert.ToInt32(data);
                            break;
                        case (int)CriterioEvaluacionCliente.DependientesEconomicos:
                            cliente.DinamicoDependientesEconomicosValor = Convert.ToInt32(data);
                            break;


                        case (int)CriterioEvaluacionCliente.Ocupacion:
                            cliente.DinamicoOcupacionDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoOcupacionValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.NivelEducativo:
                            cliente.DinamicoNivelEducativoDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoNivelEducativoValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.EstadoCivil:
                            cliente.DinamicoEstadoCivilDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoEstadoCivilValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.TipoVivienda:
                            cliente.DinamicoTipoViviendaDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoTipoViviendaValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.ContratoLaboral:
                            cliente.DinamicoContratoLaboralDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoContratoLaboralValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.SegundaIdentificacion:
                            cliente.DinamicoSegundaIdentificacionDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoSegundaIdentificacionValor = Convert.ToInt32(data);
                            break;


                        default:
                            break;
                    }
                }
                SelectedPoints.Add(ponderacion.CriterioId, data);
                Ponderaciones.Add(ponderacion.CriterioId.ToString() + " | " + ponderacion.CriterioNombre, data);
            }
            _unitOfWork.Commit();
            ViewBag.Dictionary = Ponderaciones;
            //ViewBag.Points = _PonderacionService.CalculateClientPoints(SelectedPoints);
            ViewBag.Points = 10;

            return View();
        }

        public ActionResult CalificacionCredito(int? Id)
        {
            ViewBag.Id = Id;
            ViewBag.Calificacion = "Ninguna";
            if (Id != null)
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == Id.Value);
                _CalificacionService.EvaluateCredit(credito.SocioId.Value, credito.ConvenioId.Value, credito.Id);
                credito = _CreCreditoRepository.GetSingle(a => a.Id == Id.Value);
                ViewBag.Calificacion = credito.Calificacion.ToString();
            }

            return View();
        }

        public ActionResult PagosRegistradosA(string id = "", string dt= "")
        {

            var Pagos = GetData(QueryPagosRegistrados("", ""));


            ViewBag.PagosRegistrados = TablaPagosRegistrados(Pagos, "PagosRegistrados", id, dt);
            if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(dt))
            {
                var transaccionesPOS = GetData(QueryTransaccionesPOS(id, dt));

                ViewBag.TiempoTranscurrido = TablaTiempoTranscurrido(GetData(QueryTiempoTranscurrido(id, dt)), "TiempoTranscurrido");
                ViewBag.TransaccionesPOS = TablaTransaccionesPOS(transaccionesPOS, "TransaccionesPOS");
                ViewBag.Tb_Cre_Pagos = TablaPagos(GetData(QueryPagos(id, dt)), "Tb_Cre_Pagos");
                //ViewBag.TransaccionesPOSData = DataTableToJavascriptArrayWithStringBuilder(transaccionesPOS);
            }
            ViewBag.TransaccionesPOSData = ObtenerTransaccionesPOS(Pagos);

            return View();
        }

        public ActionResult PagosRegistrados(string fi = "", string ff = "")
        {
            if (string.IsNullOrEmpty(fi)) fi = DateTime.Now.ToString("yyyy-MM-dd");
            if (string.IsNullOrEmpty(ff)) ff = DateTime.Now.ToString("yyyy-MM-dd");

            var Pagos = GetData(QueryPagosRegistrados(fi, ff));
            ViewBag.PagosRegistrados = TablaPagosRegistrados(Pagos, "PagosRegistrados");
            ViewBag.TransaccionesPOSData = ObtenerTransaccionesPOS(Pagos);
            ViewBag.fi = fi;
            ViewBag.ff = ff;



            return View();
        }

        private string ObtenerTransaccionesPOS(DataTable table)
        {
            string TransaccionesPOSData = "[";
            if (table.Rows.Count > 0)
            {
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    var Credito = table.Rows[i][0].ToString().Trim();
                    var dt = Convert.ToDateTime( table.Rows[i][1].ToString());
                    var query = QueryTransaccionesPOS(Credito, dt.ToString("yyyy-MM-dd"));
                    var transaccionesPOS = GetData(query);
                    TransaccionesPOSData += DataTableToJavascriptArrayWithStringBuilderV2(transaccionesPOS);
                }
            }
            TransaccionesPOSData += "]";
            return TransaccionesPOSData;
        }

        private string DataTableToJavascriptArrayWithStringBuilderV2(DataTable table)
        {
            var JSONString = new StringBuilder();
            if (table.Rows.Count > 0)
            {
                //JSONString.Append("[");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    JSONString.Append("[");
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        if (j < table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Rows[i][j].ToString() + "\",");
                        }
                        else if (j == table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Rows[i][j].ToString() + "\"");
                        }
                    }
                    JSONString.Append("],");
                }
                //JSONString.Append("]");
            }
            return JSONString.ToString();
        }

        private string DataTableToJSONWithStringBuilder(DataTable table)
        {
            var JSONString = new StringBuilder();
            if (table.Rows.Count > 0)
            {
                JSONString.Append("[");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        if (j < table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\",");
                        }
                        else if (j == table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\"");
                        }
                    }
                    if (i == table.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }
            return JSONString.ToString();
        }

        private string DataTableToJavascriptArrayWithStringBuilder(DataTable table)
        {
            var JSONString = new StringBuilder();
            if (table.Rows.Count > 0)
            {
                JSONString.Append("[");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    JSONString.Append("[");
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        if (j < table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Rows[i][j].ToString() + "\",");
                        }
                        else if (j == table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Rows[i][j].ToString() + "\"");
                        }
                    }
                    if (i == table.Rows.Count - 1)
                    {
                        JSONString.Append("]");
                    }
                    else
                    {
                        JSONString.Append("],");
                    }
                }
                JSONString.Append("]");
            }
            return JSONString.ToString();
        }

        private string QueryPagosRegistradosA()
        {
            return @"SELECT DISTINCT
	CreditoId_FK Credito,
    FORMAT(FechaPago, 'dd/MM/yyyy') AS FechaPago,
	--CAST(FechaPago AS DATE) AS FechaPago,
	COUNT(CreditoId_FK) AS Pagos
FROM 
	Tb_Cre_Pagos
WHERE
	(CanalPago = 6)
	AND FechaPago BETWEEN '2025-07-01' AND '2025-07-31'

GROUP BY 
	CreditoId_FK,
	FORMAT(FechaPago, 'dd/MM/yyyy')
	HAVING COUNT(CreditoId_FK) > 1 
ORDER BY 
	CreditoId_FK DESC, FechaPago DESC;
";

        }

        private string QueryPagosRegistrados(string fi, string ff)
        {
            return $@"SELECT DISTINCT
	CreditoId_FK Credito,
    FORMAT(FechaPago, 'dd/MM/yyyy') AS FechaPago,
	--CAST(FechaPago AS DATE) AS FechaPago,
	COUNT(CreditoId_FK) AS Pagos
FROM 
	Tb_Cre_Pagos
WHERE
	(CanalPago = 6)
	AND FechaPago BETWEEN '{fi}' AND '{ff}'

GROUP BY 
	CreditoId_FK,
	FORMAT(FechaPago, 'dd/MM/yyyy')
	HAVING COUNT(CreditoId_FK) > 1 
ORDER BY 
	CreditoId_FK DESC, FechaPago DESC;
";

        }


        private string QueryTiempoTranscurrido(string Credito, string Fecha)
        {
            return $@"WITH RegistrosConFechaCreacion AS (
  SELECT
    CreditoId_FK,
    Id AS PagoId,
    Created_Date,
    LAG(Created_Date) OVER(PARTITION BY CAST(Created_Date AS DATE) ORDER BY Created_Date) AS FechaCreacionAnterior
  FROM
    Tb_Cre_Pagos

    WHERE CAST(Created_Date AS DATE) = '{Fecha}'
            AND(CreditoId_FK = {Credito})
	AND(CanalPago = 6)
)
SELECT
    CreditoId_FK,
    PagoId,
    Created_Date,
    FechaCreacionAnterior,

    DATEDIFF(second, FechaCreacionAnterior, Created_Date) AS TiempoTranscurridoSegundos,
    DATEDIFF(minute, FechaCreacionAnterior, Created_Date) AS TiempoTranscurridoMinutos
FROM
    RegistrosConFechaCreacion
--WHERE DATEDIFF(second, FechaCreacionAnterior, Created_Date) < 60
ORDER BY CreditoId_FK DESC, Created_Date DESC;
            ";
        }

        private string QueryTransaccionesPOS(string Credito, string Fecha)
        {
            return $@"SELECT {Credito} Credito, Created_Date, Id, Cat_CompanyId_FK, Folio, RetailTypeSaleId_FK, Cat_BranchOfficeId_FK, Cat_CustomerId_FK, Subtotal, Total, Created_User, Status FROM Tb_SA_POS WHERE RetailTypeSaleId_FK = 6 AND Id IN (
	SELECT SA_POSId FROM Tb_Cre_SA_POS_Credito WHERE CreditoId = {Credito}
) AND CAST(Created_Date AS date) = '{Fecha}' ORDER BY Created_Date DESC;
";
        }

        private string QueryPagos(string Credito, string Fecha)
        {
            return $@"SELECT * FROM Tb_Cre_Pagos WHERE CreditoId_FK = {Credito} 
AND CAST(FechaPago AS date) = '{Fecha}' ORDER BY FechaPago DESC;
";
        }

        private string TablaPagosRegistrados(DataTable dt, string tableId = "", string Credito = "", string Fecha = "")
        {
            if (dt == null) return string.Empty;

            StringBuilder strHTMLBuilder = new StringBuilder();
            strHTMLBuilder.Append($"<table id='{tableId}'>");
            strHTMLBuilder.Append("<thead>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<th data-sortable=\"true\">");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</th>");
            }
            strHTMLBuilder.Append("</tr>");
            strHTMLBuilder.Append("</thead>");
            strHTMLBuilder.Append("<tbody>");
            foreach (DataRow myRow in dt.Rows)
            {

                DateTime d = Convert.ToDateTime(myRow["FechaPago"]);
                string f = d.ToString("yyyy-MM-dd");
                string link = "?id=" + myRow["Credito"] + "&dt=" + f;

                string selected = "";
                if (myRow["Credito"].ToString() == Credito && d.ToString("yyyy-MM-dd") == Fecha)
                {
                    selected = "bg-info text-white";
                }

                strHTMLBuilder.Append($"<tr class='{selected}' >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append($"<td onclick='VerDetalle(`{myRow["Credito"]}`, `{f}`)' >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }

                //strHTMLBuilder.Append("<td class='text-center'>");
                //strHTMLBuilder.Append($"<a class='link-detalle' href='/Credit/Test/PagosRegistrados/{link}'>&#128269;<a>");
                //strHTMLBuilder.Append("</td>");

                strHTMLBuilder.Append("</tr>");
            }
            strHTMLBuilder.Append("</tbody>");
            //Close tags.
            strHTMLBuilder.Append("</table>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        private string TablaTiempoTranscurrido(DataTable dt, string tableId = "")
        {
            if (dt == null) return string.Empty;

            StringBuilder strHTMLBuilder = new StringBuilder();
            strHTMLBuilder.Append($"<table id='{tableId}'>");
            strHTMLBuilder.Append("<thead>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<th data-sortable=\"true\">");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</th>");
            }
            strHTMLBuilder.Append("</tr>");
            strHTMLBuilder.Append("</thead>");
            strHTMLBuilder.Append("<tbody>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }

                //DateTime d = Convert.ToDateTime(myRow["FechaPago"]);
                //string link = "?id=" + myRow["Credito"] + "&dt=" + d.ToString("yyyy-MM-dd");
                //strHTMLBuilder.Append("<td >");
                //strHTMLBuilder.Append($"<a class='btn btn-sm btn-primary' href='/Credit/Test/PagosRegistrados/{link}'>&#128269;<a>");
                //strHTMLBuilder.Append("</td>");

                strHTMLBuilder.Append("</tr>");
            }
            strHTMLBuilder.Append("</tbody>");
            //Close tags.
            strHTMLBuilder.Append("</table>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        private string TablaTransaccionesPOS(DataTable dt, string tableId = "")
        {
            if (dt == null) return string.Empty;

            StringBuilder strHTMLBuilder = new StringBuilder();
            strHTMLBuilder.Append($"<table id='{tableId}'>");
            strHTMLBuilder.Append("<thead>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<th data-sortable=\"true\">");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</th>");
            }
            strHTMLBuilder.Append("</tr>");
            strHTMLBuilder.Append("</thead>");
            strHTMLBuilder.Append("<tbody>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }

                //DateTime d = Convert.ToDateTime(myRow["FechaPago"]);
                //string link = "?id=" + myRow["Credito"] + "&dt=" + d.ToString("yyyy-MM-dd");
                //strHTMLBuilder.Append("<td >");
                //strHTMLBuilder.Append($"<a class='btn btn-sm btn-primary' href='/Credit/Test/PagosRegistrados/{link}'>&#128269;<a>");
                //strHTMLBuilder.Append("</td>");

                strHTMLBuilder.Append("</tr>");
            }
            strHTMLBuilder.Append("</tbody>");
            //Close tags.
            strHTMLBuilder.Append("</table>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        private string TablaPagos(DataTable dt, string tableId = "")
        {
            if (dt == null) return string.Empty;

            StringBuilder strHTMLBuilder = new StringBuilder();
            strHTMLBuilder.Append($"<table id='{tableId}'>");
            strHTMLBuilder.Append("<thead>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<th data-sortable=\"true\">");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</th>");
            }
            strHTMLBuilder.Append("</tr>");
            strHTMLBuilder.Append("</thead>");
            strHTMLBuilder.Append("<tbody>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }

                //DateTime d = Convert.ToDateTime(myRow["FechaPago"]);
                //string link = "?id=" + myRow["Credito"] + "&dt=" + d.ToString("yyyy-MM-dd");
                //strHTMLBuilder.Append("<td >");
                //strHTMLBuilder.Append($"<a class='btn btn-sm btn-primary' href='/Credit/Test/PagosRegistrados/{link}'>&#128269;<a>");
                //strHTMLBuilder.Append("</td>");

                strHTMLBuilder.Append("</tr>");
            }
            strHTMLBuilder.Append("</tbody>");
            //Close tags.
            strHTMLBuilder.Append("</table>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }


        public ActionResult CrearDirectorio()
        {
            var BasePath = Server.MapPath("/");
            string Folder = _CreditInfo.CreditCancelFolder(CurrentCompanyId, 8000);
            string FolderINE = RutaCompleta(BasePath, Folder + "/INE");
            Directory.CreateDirectory(FolderINE);

            //var result = _CreditoService.CrearDirectorio();
            var x = 0;
            return View();
        }

        public ActionResult Index() {
            return View();
        }

        public ActionResult Endpoints() {
            ViewBag.Endpoint = "string.Empty";
            ViewBag.StatusCode = "string.Empty";
            return View();
        }

        public async Task<ActionResult> cc()
        {

            var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(4, CurrentUserId, CurrentCompanyId);
            var contentString = await response.Content.ReadAsStringAsync();
            var value = contentString.Trim('"');

            if (response.StatusCode == HttpStatusCode.OK)
            {
                dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);
                var Score = (string)scoreResponse.Score;
                var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
            }

            return View();

        }

        [HttpPost]
        public async Task<ActionResult> EndPoints(FormCollection form) {

            ViewBag.StatusCode = "string.Empty";
            ViewBag.Endpoint = form["Id"].ToString();

            HttpResponseMessage response = null;

            switch (form["Id"].ToString()) {

                case "OnlineLock":
                    response = await new CreditApiHelper().OnlineLock
                    (
                        new CreditApiHelper.OnlineLockData { imei = form["IMEI"].ToString() }
                    );
                    ViewBag.StatusCode = await response.Content.ReadAsStringAsync();
                    break;

                case "OnlineUnLock":
                    response = await new CreditApiHelper().OnlineUnLock
                    (
                        new CreditApiHelper.OnlineLockData { imei = form["IMEI"].ToString() }
                    );
                    ViewBag.StatusCode = await response.Content.ReadAsStringAsync();
                    break;

                case "SendCodeSMS":
                    response = await new CreditApiHelper().SendCodeSMS
                    (
                        new CreditApiHelper.SendCodeSMSData
                        {
                            TelCliente = form["TelCliente"].ToString(),
                            CreditoId = form["CreditoId"].ToString()
                        }
                    );
                    ViewBag.StatusCode = await response.Content.ReadAsStringAsync();
                    break;

                case "ValidateCodeSMS":
                    response = await new CreditApiHelper().ValidateCodeSMS
                    (
                        new CreditApiHelper.ValidateCodeSMSData
                        {
                            CreditoId = form["CreditoId"].ToString(),
                            CodeSMS = form["CodeSMS"].ToString()
                        }
                    );
                    ViewBag.StatusCode = await response.Content.ReadAsStringAsync();
                    break;

                case "GetScoreCrediticioPruebas":
                    response = await new CreditApiHelper().GetScoreCrediticioPruebas
                    (
                        new CreditApiHelper.ScoreCrediticioNuevoData
                        {
                            ClienteId = form["ClienteId"].ToString(),
                        }

                    );
                    ViewBag.StatusCode = await response.Content.ReadAsStringAsync();
                    break;

                case "ScoreCrediticioNuevo":
                    response = await new CreditApiHelper().ScoreCrediticioNuevo
                    (
                        new CreditApiHelper.ScoreCrediticioNuevoData
                        {
                            ClienteId = form["ClienteId"].ToString(),
                        }
                    );
                    ViewBag.StatusCode = await response.Content.ReadAsStringAsync();
                    break;
            }
            return View();
        }

        public ActionResult PDF()
        {
            string src = "C:\\Datos\\Lorem-ipsum.pdf";
            string dest = "C:\\Datos\\Lorem-ipsum-modificado.pdf";

            PdfReader reader = new PdfReader(src);
            PdfDictionary dict = reader.GetPageN(1);
            PdfObject obj = dict.GetDirectObject(PdfName.CONTENTS);

            if (obj != null)
            {
                PRStream stream = (PRStream)obj;
                byte[] data = PdfReader.GetStreamBytes(stream);

                //var dd = new string(data);
                var dd = BytesToStringConverted(data); //Encoding.UTF8.GetString(data); //BytesToStringConverted(data);
                dd = dd.Replace("Lorem ipsum", "Esta es una prueba");
                dd = dd.Replace("Donec sit amet placerat enim", "José Hernández Espinosa");
                byte[] byteArray = Encoding.UTF8.GetBytes(dd);

                stream.SetData(byteArray);
            }

            PdfStamper stamper = new PdfStamper(reader, new FileStream(dest, FileMode.Create));
            stamper.Close();
            reader.Close();
            return View();
        }

        public ActionResult SearchDevice()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Index(HttpPostedFileBase Archivo)
        {

            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosClienteDireccion");
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CustomerId]", "2");
            Folder = Folder.Replace("~", "");
            Directory.CreateDirectory(Server.MapPath(Folder));

            string FilePath = Folder + "/" + Archivo.FileName;
            string fullPath = Server.MapPath(FilePath);
            Archivo.SaveAs(fullPath);
            ViewBag.ImagePath = FilePath;

            //string Folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, 2);
            //Directory.CreateDirectory(Server.MapPath(Folder));
            return View();
        }

        public ActionResult ReciboCompra()
        {
            return View();
        }

        public ActionResult ContratoEquipo(string Id)
        {

            ViewBag.Id = Id;
            ViewBag.Error = string.Empty;
            ViewBag.ContratoCreado = false;
            ViewBag.FechaEmision = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(Id))
                {
                    int CreditoId = Convert.ToInt32(Id);

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                    var dispositivo = _CreDispositivoRepository.All.Where(a => a.CreditoId_FK == CreditoId).FirstOrDefault();
                    var amortizaciones = _CreAmortizacionRepository.All.Where(a => a.CreditoId_FK == CreditoId);
                    var amortizacion = amortizaciones.OrderBy(a=>a.Idx).FirstOrDefault();
                    int semanas = amortizaciones.Count();

                    var DatosEquipo = new DatosEquipo
                    {

                        DescripcionEquipo = dispositivo.DescripcionPOS,
                        IMEI = dispositivo.IMEI1,
                        ItemId = 0,
                        Subtotal = dispositivo.PrecioOriginal,
                        WHS_WarehouseLotItemId = 0,

                        MontoAFinanciar = 0,
                        Semanas = amortizaciones.Count(),
                        Enganche = Convert.ToDecimal(credito.MontoPagoEnganche),
                        PagoAdicional = Convert.ToDecimal(credito.MontoPagoInicial),
                        PagoSemanal = amortizacion.MontoTotal,
                        TotalAPagar = (amortizacion.MontoTotal * semanas),
                        Intereses = (amortizacion.Intereses * semanas),
                        Capital = (amortizacion.Capital * semanas),

                        DiaPago = (int)amortizacion.FechaVencim.DayOfWeek,

                        MontoPagoDiferencial = Convert.ToDecimal(credito.MontoPagoDiferencial),
                        MontoPagoComisiones = Convert.ToDecimal(credito.MontoPagoComisiones),

                        PagoTotalCredito = (amortizacion.Capital * semanas) + (amortizacion.Intereses * semanas) + Convert.ToDecimal(credito.MontoPagoInicial), // 2025-10-28

                    };


                    DateTime FechaEmision = amortizacion.Created_Date;
                    ViewBag.FechaEmision = FechaEmision;

                    ViewBag.ContratoCreado = CreateCreditAgreement(CreditoId, DatosEquipo, FechaEmision);

                }
            }
            catch(Exception ex) { ViewBag.Error = ex.Message; }

            return View();
        }

        public ActionResult Pagos()
        {
            using (ERPContext _context = new ERPContext())
            {
                var credito = _context.CreCredito.FirstOrDefault(a => a.Id == 35);
                if (credito != null) {
                    var Amortizaciones = CreditAmortizacion.Amortizaciones(Convert.ToDecimal(30287.67), 70, 6, credito.InteresOrdinarioAnual);
                }
            }

            return View();
        }

        public ActionResult GetRegistroPago(int CreditoId, decimal MontoPago, int CanalPago, int? UserId=1)
        {
            try
            {

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (Credito == null)
                    return null;

                decimal MontoRecibido = MontoPago;
                DateTime dt = DateTime.Now;
                decimal SaldoRemanente = 0;
                foreach (var amortizacion in Credito.Amortizaciones.Where(x => x.Activo && x.SaldoPendienteCapital != 0).OrderBy(x => x.FechaVencim))
                {
                    if (MontoRecibido <= 0)
                        break;

                    SaldoRemanente = MontoPago;
                    decimal InteresAPagar = amortizacion.SaldoPendienteIntereses;
                    decimal CapitalAPagar = amortizacion.SaldoPendienteCapital;
                    decimal InteresPagado = 0;
                    decimal CapitalPagado = 0;
                    if(InteresAPagar>0 && SaldoRemanente >0)
                    {
                        if(SaldoRemanente>=InteresAPagar)
                        {
                            InteresPagado = InteresAPagar;
                        }
                        else
                        {
                            InteresPagado = SaldoRemanente;
                        }
                    }

                    CreDatosPago Pago = new CreDatosPago
                    {
                        AmortizacionId = amortizacion.Id,
                        FechaPago = dt,
                        MontoPago = InteresPagado,
                        CanalPago = CanalPago,
                        UserId = UserId.Value,
                        CoberturaPago = 2 // Intereses
                    };

                    CrePagoAmortizacion PagoAmortizacion = new CrePagoAmortizacion();
                    PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                    _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                    Credito.InteresPagado = Credito.InteresPagado + InteresPagado;
                    amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;

                    if(amortizacion.SaldoPendienteCapital>0 && SaldoRemanente>0)
                    {
                        if(SaldoRemanente>CapitalAPagar)
                        {
                            CapitalPagado = CapitalAPagar;
                        } else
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
                            CoberturaPago = 1 // Capital
                        };

                        PagoAmortizacion = new CrePagoAmortizacion();
                        PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                        _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                        Credito.CapitalPagado = Credito.CapitalPagado + CapitalPagado;
                        amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                    }
                }
                

                if(SaldoRemanente>0)
                {
                    Credito.CapitalPagado = Credito.CapitalPagado + SaldoRemanente;
                }
                if (Credito.InteresPagado >= Credito.TotalIntereses && Credito.CapitalPagado >= Credito.TotalCapital)
                {
                    Credito.Estatus = EstatusCredito.TerminadoCorrecto;
                    Credito.Activo = false;
                }

                _unitOfWork.Commit();

            }
            catch { }
            return View();
        }

        public void CopyStream(Stream stream, string destPath)
        {
            using (var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fileStream);
                fileStream.Flush();
                fileStream.Close();
            }
        }

        public ActionResult Pago()
        {
            ViewBag.Pago = 402;
            ViewBag.CreditoId = 38;
            ViewBag.Amortizaciones = null;
            ViewBag.Pagos = null;
            ViewBag.PagosAmortizaciones = null;
            return View();
        }

        public ActionResult EquipoCredito(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.Equipo = string.Empty;
            if (!string.IsNullOrEmpty(Id))
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                ViewBag.Equipo = CreditInfo.DescripcionEquipoCredito(Convert.ToInt32(Id));
            }
            return View();
        }

        public ActionResult EquipoAdquirido(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.IMEI = string.Empty;
            if (!string.IsNullOrEmpty(Id))
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var Equipo = CreditInfo.IMEIByCredit(Convert.ToInt32(Id));
                if (Equipo != null)
                {
                    ViewBag.IMEI = Equipo;
                }
            }
            return View();

        }

        [HttpPost]
        public ActionResult Pago(decimal Pago, int CreditoId)
        {
            CreditPOSHelper.RegistrarPago(CreditoId, Pago, (int)CanalPago.POS, CurrentUserId);

            var amortizaciones = _CreAmortizacionRepository.FindBy(a => a.SaldoPendienteCapital != a.Capital && a.CreditoId_FK == CreditoId).ToList();
            var pagos = _CrePagosRepository.FindBy(a => a.CreditoId_FK == CreditoId).OrderBy(a => a.Created_Date).ToList();
            var pagosAmortizaciones = _CrePagoAmortizacionRepository.FindBy(a => a.Pago.CreditoId_FK == CreditoId).OrderByDescending(a => a.Created_Date).ToList();

            ViewBag.Pago = Pago;
            ViewBag.CreditoId = CreditoId;
            ViewBag.Amortizaciones = amortizaciones;
            ViewBag.Pagos = pagos;
            ViewBag.PagosAmortizaciones = pagosAmortizaciones;

            return View();
        }

        public ActionResult IMEI(string Id)
        {
            ViewBag.IMEI = "No encontrado.";
            if (!string.IsNullOrEmpty(Id))
            {

                ICreditInfoService CreditInfo = new CreditInfoService();
                bool r = CreditInfo.VerificarSiIMEIYaEstaAsignado(Id);


                int CreditoId = Convert.ToInt32(Id);
                //ICreditInfoService CreditInfo = new CreditInfoService();
                //ViewBag.IMEI = CreditInfo.IMEIByCredit(CreditoId);
            }
            return View();
        }

        public async Task<ActionResult> iOS(string Id)
        {
            HttpResponseMessage response = null;

            var result = new
            {
                Found = false,
                EnrollTime = new DateTime(1970, 1, 1),
                PeriodoIncubacionCompleto = false,
                DeviceType = string.Empty,
                LastOffline = new DateTime(1970, 1, 1),
                LastOnline = new DateTime(1970, 1, 1),
            };

            ViewBag.Id = Id;

            ISafeUEMService SafeUEM = new SafeUEMService();
            response = await SafeUEM.Search(Id, CurrentUserId);
            if (response != null)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var content = response.Content.ReadAsStringAsync();
                    var device = JsonConvert.DeserializeObject<DeviceInfo>(content.Result);
                    var PeriodoIncubacion = CreditParams.ParamValueInteger("ParametrosGenerales", "PeriodoIncubacionApple");
                    DateTime dt = device.EnrollTime.AddDays(PeriodoIncubacion);
                    dt = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                    bool PeriodoIncubacionCompleto = DateTime.Now > dt;
                    //string deviceType = _Warehouse_LotItemRepository.GetSingle(x => x.NoSerie == IMEI && !x.Finished && x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code == "TELEFONIA")?.Warehouse_Lot?.WarehouseItem?.Article?.Classification_8?.Name;
                    result = new
                    {
                        Found = true,
                        EnrollTime = device.EnrollTime,
                        PeriodoIncubacionCompleto = PeriodoIncubacionCompleto,
                        DeviceType = device.DeviceType,
                        LastOffline = device.LastOffline,
                        LastOnline = device.LastOnline
                    };
                }
            }

            var json = result.ToString();

            ViewBag.Json = json;

            return View();
        }

        public ActionResult sqid(string Id = "")
        {
            ViewBag.Id = Id;
            if (!string.IsNullOrEmpty(Id))
            {
                ViewBag.sqid = _sqids.Encode(Convert.ToInt32(Id));
            }
            return View();
        }

        public ActionResult FolioAutorizacion(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.FolioAutorizacion = string.Empty;
            if (!string.IsNullOrEmpty(Id))
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var FolioAutorizacion = CreditInfo.FolioAutorizacion(Convert.ToInt32(Id));
                if (FolioAutorizacion != null)
                {
                    ViewBag.FolioAutorizacion = FolioAutorizacion.EstatusAprobacion.ToString();
                }
            }
            return View();

        }

        public ActionResult Total()
        {

            decimal Subtotal = 12800;

            using (ERPContext _context = new ERPContext())
            {
                var ParametroIVA = _context.Parameter.Where(a => a.Category == "Admin" && a.Name == "IVA").FirstOrDefault();
                var ImpuestoIva = (Convert.ToDecimal(ParametroIVA.Value) / 100) + 1;
                var SubtotalSinIVA = Subtotal / ImpuestoIva;
                var x = 0;

            }

            return View();

        }

        //public ActionResult Estatus_Credito(string Id = "")
        //{
        //    ViewBag.Id = Id;
        //    List<CreCredito> creditos = null;
        //    if (!string.IsNullOrEmpty(Id))
        //    {
        //        ICreditInfoService CreditInfo = new CreditInfoService();
        //        var list = CreditInfo.FiltroPorStatus(Id);
        //        creditos = _CreCreditoRepository.FindBy(a => list.Contains((int)a.Estatus)).ToList();
        //    }
        //    return View(creditos);
        //}

        public ActionResult Estatus_Credito(int[] Id)
        {
            List<CreCredito> creditos = null;
            if (Id != null) {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var list = CreditInfo.FiltroPorStatus(Id);
                creditos = _CreCreditoRepository.FindBy(a => list.Contains((int)a.Estatus)).ToList();
            }
            return View(creditos);
        }

        public ActionResult Amortizacion()
        {
            ViewBag.Id = string.Empty;
            CreAmortizacionVM vm = null;
            return View(vm);
        }

        [HttpPost]
        public ActionResult Amortizacion(string Id = "")
        {
            ViewBag.Id = Id;
            CreAmortizacionVM vm = null;
            if (!string.IsNullOrEmpty(Id))
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                var amortizacion = CreditInfo.SiguienteAmortizacionPendiente(Convert.ToInt32(Id));
                if (amortizacion != null)
                {
                    vm = new CreAmortizacionVM(_CreAmortizacionRepository.GetSingle(a => a.Id == amortizacion.Id));
                }
            }
            return View(vm);
        }


        public ActionResult MetaMap()
        {

            IMetaMapService MetaMap = new MetaMapService();
            var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, CurrentUserId, null);
            ViewBag.MetaMapReferenciaId = referencia.Id;
            ViewBag.MetaMapReferencia = referencia.Referencia;
            return View();
        }

        public ActionResult VA()
        {

            IMetaMapService MetaMap = new MetaMapService();
            MetaMapCreditInfoVM data = new MetaMapCreditInfoVM { 
                Monto = 10000,
                Nombre = "Prueba",
                NumeroCredito = 34.ToString()
            };
            ViewBag.MetaMapReferenciaId = 21;
            ViewBag.ConfigurationId = MetaMap.GetConfigurationId(data, CurrentUserId);
            ViewBag.MetaMapReferencia = "e4P@ftwNe6-m99Iu9?qpJT_Tjv7sR5DiF7FVCW3sPbmoiYhPU8-GtfWL6$a01D$p3ffB43rnK?YyxZ1LMrXZ5?5qj!fG@C7Lf?1C8fbgRc@wGpefKPnJwnz5r6h9XjrHGMSzpzSwP6HcBJi@e-$vexf8N@bC_hJy13p9Wv6b$6!5eW3gWneXo$sZxZmtXQyxwZrNkqp0Ijyo2rd6I!vbD2J5LOL$JNEvINIEvp$w_uODNEoG$vkcmVt!P2CVdsr@";
            return View();
        }

        public ActionResult m()
        {
            return View();
        }


        public ActionResult EstatusVerificacion()
        {
            return View();
        }


        [HttpPost]
        public ActionResult GetMetaMapResult(string Id)
        {
            ResultVerificationsVM ResultVerificationsVM = new ResultVerificationsVM();

            if (!string.IsNullOrEmpty(Id))
            {
                IMetaMapService MetaMap = new MetaMapService();
                ResultVerificationsVM = MetaMap.GetResultVerifications(Id);
            }

            //string fileContents = "0";
            //string mpFile = System.Web.HttpContext.Current.Server.MapPath("/Files/mp.txt");
            //if (System.IO.File.Exists(mpFile))
            //{
            //    fileContents = System.IO.File.ReadAllText(mpFile);
            //}

            //fileContents = fileContents.Trim();

            //int Estatus = Convert.ToInt32(fileContents);

            //ResultVerificationsVM.EstatusVerificacion = (Cre_MetaMapEnums)Enum.ToObject(typeof(Cre_MetaMapEnums), Estatus);

            return Json(ResultVerificationsVM);
        }

        public ActionResult Articulos()
        {
            return View();
        }

        public ActionResult ListaArticulos(decimal inicio, decimal fin, int? precio)
        {
            List<ArticleInfo> vm = new List<ArticleInfo>();
            try
            {
                var data = _ArticleRepository.FindBy(a => a.AverageCost >= inicio && a.AverageCost <= fin && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (data != null)
                {
                    foreach (var article in data)
                    {
                        vm.Add(new ArticleInfo
                        {
                            Descripcion = article?.GetFullName_POS,
                            Codigo = article.Code,
                            Id = article.Id,
                            Precio = article.AverageCost,
                            Marca = article.Cat_Brand.Name
                        });
                    }
                }
            }
            catch { }

            var json = JsonConvert.SerializeObject(vm.OrderBy(a => a.Marca));

            if (precio!=null)
            {
                switch((int)precio)
                {
                    case 1:
                        json = JsonConvert.SerializeObject(vm.OrderBy(a => a.Precio));
                        break;
                    case -1:
                        json = JsonConvert.SerializeObject(vm.OrderByDescending(a => a.Precio));
                        break;
                    default:
                        break;
                }
            }


            return Json(json);
        }


        public ActionResult BuscarArticulos(decimal PrecioInicial,  decimal PrecioFinal)
        {
            List<object> Lst_Items = new List<object>();
            try
            {

                int BranchId = 20;
                var GetTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == 5 && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
                var GrougIdDown = GetTypeSale.RetailTypeSaleSubGroupTwoDown.Select(a => a.Cat_ThirdGroupId_FK).ToList();

                if (GetTypeSale == null || BranchData == null)
                    return Json(Lst_Items);

                if (BranchData.Cat_PriceListId_FK == null)
                    return Json(1);



                List<int> TypeProductIds = new List<int>();
                bool? Serial = null, SpecificItems = null;

                if (GetTypeSale.RetailTypeSaleTypeItems != null)
                {
                    foreach (var TypeItem in GetTypeSale.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList())
                    {
                        switch (TypeItem)
                        {
                            case TypeItems.AllProducts:
                                TypeProductIds.Add(2);
                                TypeProductIds.Add(4);
                                break;
                            case TypeItems.ProductLot:
                                TypeProductIds.Add(2);
                                Serial = false;
                                break;
                            case TypeItems.ProductSerial:
                                TypeProductIds.Add(2);
                                Serial = true;
                                break;
                            case TypeItems.Services:
                                TypeProductIds.Add(4);
                                Serial = false;
                                break;
                        }
                    }
                    TypeProductIds = TypeProductIds.Distinct().ToList();
                }


                List<WarehouseItem> WarehouseItems = new List<WarehouseItem>();
                IEnumerable<int> SpecificItemsId = new List<int>();

                SpecificItems = GetTypeSale.RetailTypeSaleSpecificItems.Any();

                if (SpecificItems == true)
                    SpecificItemsId = GetTypeSale.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();


                List<int> Group1 = new List<int>(), Group2 = new List<int>(), Group3 = new List<int>();

                if (GetTypeSale.RetailTypeSaleSubGroupTwoDown != null && GetTypeSale.RetailTypeSaleSubGroupTwoDown.Count > 0)
                    Group3 = GetTypeSale.RetailTypeSaleSubGroupTwoDown.Select(a => a.Cat_ThirdGroupId_FK).ToList();
                else
                {
                    if (GetTypeSale.RetailTypeSaleSubGroupDown != null && GetTypeSale.RetailTypeSaleSubGroupDown.Count > 0)
                        Group2 = GetTypeSale.RetailTypeSaleSubGroupDown.Select(a => a.Cat_SubGroupId_FK).ToList();
                    else
                        Group1 = GetTypeSale.RetailTypeSaleGroupOneDown?.Select(a => a.Cat_GroupId_FK).ToList();
                }


                if (GetTypeSale.RetailTypeSaleTypeItems.Count() == 1 && GetTypeSale.RetailTypeSaleTypeItems.Any(a => a.RetailTypeItems == TypeItems.ProductSerial))
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.Active &&
                                                                       a.WHS_WarehouseId_FK == BranchId &&
                                                                       a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                        a.Article.AverageCost >= PrecioInicial && a.Article.AverageCost <= PrecioFinal &&
                                                                       (Serial == null || a.Article.Serialized == Serial) &&
                                                                       (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                       (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                       (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                       (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))
                                                                       ).ToList();
                }
                else
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Active &&
                                                                        a.WHS_WarehouseId_FK == BranchId &&
                                                                        a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                        a.Article.AverageCost >= PrecioInicial && a.Article.AverageCost <= PrecioFinal &&
                                                                        //(Serial == null || a.Article.Serialized == Serial) &&
                                                                        (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                        (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                        (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                        (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))
                                                                        ).ToList();
                }






                if (Serial == true)
                {
                    WarehouseItems.Where(a => a.Article.Serialized)
                        .ToList()
                        .ForEach(item =>
                        {
                            item.Warehouse_Lot.
                        Where(a => a.Warehouse_LotItem.Any(b => b.Quantity > 0 && b.Finished == false))
                        .ToList()
                        .ForEach(serieLot =>
                        {

                            serieLot.Warehouse_LotItem.Where(a => a.Quantity > 0 && !a.Finished)
                                    .ToList()
                                    .ForEach(serie => Lst_Items.Add(new
                                    {
                                        Name = serie.ArticleFullName,
                                        Existence = serie.CurrentQuantity,
                                        Serie = serie.Id,
                                        ItemId = item.Cat_ArticleId_FK,
                                        Price = item.Article.AverageCost,
                                        Group = "Series",
                                        Series = serie.NoSerie.Trim(),
                                        IsSerie = true,
                                        warehouselotitemid = serie.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                        warehouseitemid = serie.Id,
                                        DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage,
                                        Descripcion = item.Article.Description,
                                        Codigo = item.Article.Code,
                                        Id = item.Article.Id,
                                        Precio = item.Article.AverageCost,
                                        Marca = item.Article.Cat_Brand.Name,
                                        Imagenes = item.Article.ArticleImage
                                    }));

                            });

                        });

                }


            }
            catch (Exception e)
            {
                CreditPOSHelper.LogError("BuscarArticulos: " + e.Message, CurrentUserId, CurrentCompanyId);
            }

            return Json(Lst_Items);

        }

        //[Authorize(Roles = "Admin")]
        public ActionResult Tienda()
        {
            ViewBag.Breadcrumbs  = "Tienda";

            int Language = 1;
            HttpCookie CookieLanguage = HttpContext.Request.Cookies["Language"];
            if (CookieLanguage != null && CookieLanguage.Value != null)
            {
                switch (CookieLanguage.Value)
                {
                    case "es-mx":
                        Language = 1;
                        break;
                    case "en-us":
                        Language = 2;
                        break;
                }
            }
            // 16 - jari, 5 -pos2
            ViewBag.Menu = _GetMenuForUser(16, Language).ToList();
            return View();
        }

        public ActionResult i()
        {
            ViewBag.imgSrc = string.Empty;
            var folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, 7);
            var img = "https://media-cdn.prod.metamap.com/documents/production/edd33879-4bc5-4716-ab94-2605e87c1b3a.jpeg?Expires=1725751388&Policy=eyJTdGF0ZW1lbnQiOlt7IlJlc291cmNlIjoiaHR0cHM6Ly9tZWRpYS1jZG4ucHJvZC5tZXRhbWFwLmNvbS9kb2N1bWVudHMvcHJvZHVjdGlvbi9lZGQzMzg3OS00YmM1LTQ3MTYtYWI5NC0yNjA1ZTg3YzFiM2EuanBlZyIsIkNvbmRpdGlvbiI6eyJEYXRlTGVzc1RoYW4iOnsiQVdTOkVwb2NoVGltZSI6MTcyNTc1MTM4OH19fV19&Signature=H0wCo8AcF6sTt9lHfY6fN4BGs2fVhb92GQX2qe9EpazC0tus5G-vPgMSNvKgpa7HxqUIpPfqQ2Ysh23s9cYJ~F0cc35h1B1xz1V4ZvXXJWxzv0Sz-RoNUsDfI2VPAXKsE5uLBnFlQ0kt2atgAzSIPdIxPjnL-ed~0gVPY~V0I2UOpTVj~mc~U2h1sCXBeSTn1G7UP8TtEkfakQylP94w0QxCk~NZF8xBDC4Gj90fshMiSng-7ot5NgDaorYWiJjXbmkHUThbAbLqIdsQ8waA3cjrLHN65Zx1QpqN8SpkLzgYxRkt0pPJS4DHc~4~-Chnhv1QJ-h3y7f8He7kU9e37w__&Key-Pair-Id=K3UFJ5LH7J6562";

            var imgSrc = GetSaveImage(img, folder);
            if (!string.IsNullOrEmpty(imgSrc))
            {
                ViewBag.imgSrc = imgSrc;
            }

            return View();
        }

        public ActionResult img()
        {
            return View();
        }

        public ActionResult GuardarImagen(string INEFrontBase64)
        {
            var img = Helpers.Utilities.Base64ToImage(INEFrontBase64);
            string NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
            ViewBag.ImageSrc = GuardarArchivoCliente(img, NombreArchivo, 3, "Direccion");
            return View();

        }

        public ActionResult DisplayMetaMapCustomer()
        {
            return View();
        }

        public ActionResult Fecha()
        {
            ViewBag.FechaCalculada = string.Empty;
            ViewBag.FechaActual = DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.DiasSemana = Utilities.WeekDays((int)DateTime.Now.DayOfWeek);  // Créditos

            return View();
        }

        [HttpPost]
        public ActionResult Fecha(string FechaActual, int DiaPago)
        {
            ViewBag.FechaActual = FechaActual;
            ViewBag.DiasSemana = Utilities.WeekDays((int)DateTime.Now.DayOfWeek);  // Créditos
            var FechaCalculada = CreditPOSHelper.FechaPrimerAmortizacion(DiaPago, FechaActual);

            ViewBag.FechaCalculada = FechaCalculada.ToString("dd/MM/yyyy") + " (" + FechaCalculada.DayOfWeek.ToString()  + ")";

            return View();
        }

        public ActionResult Score()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Score(string Id)
        {
            int IdCliente = Convert.ToInt32(Id);
            double CalifBuro = 0;
            try
            {
                HttpResponseMessage response = null;
                response = _MoffinService.ScoreCrediticio(IdCliente, 1);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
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
                }
            }
            catch { CalifBuro = 0; }
            ViewBag.Score = CalifBuro.ToString();
            return View();
        }

        public ActionResult CapCred()
        {
            return View();
            //71203
        }

        [HttpPost]
        public async Task<ActionResult> CapCred(int ClienteId, int ProductoId, int? cc)
        {
            ViewBag.ClienteId = ClienteId.ToString();
            ViewBag.ProductoId = ProductoId.ToString();

            //double EvalCirculoCredito = await CirculoCredito(ClienteId);
            //if (cc != null)
            //{
            //    EvalCirculoCredito = 0;
            //}

            //var result = await ITNS.ERP.Web.Helpers.Credit.CreditHelpers.CapCredit(ClienteId, ProductoId, new List<decimal>(), EvalCirculoCredito);


            //  Calificación Círculo de crédito
            int? CirculoCreditoId = null;
            double CalifCirculoCredito = 0;

            var CirculoCredito = await ConsultaCirculoCredito(ClienteId);

            if (CirculoCredito != null)
            {
                CirculoCreditoId = CirculoCredito.Id;
                CalifCirculoCredito = CirculoCredito.Score;
            }

            //var Respuesta = await CreditHelpers.CapCredit(ClienteId, ProductoId, new List<decimal>(), CalifCirculoCredito, CirculoCreditoId);
            var Respuesta = await _CreditEvalService.CapacidadCrediticia(ClienteId, ProductoId, CurrentCompanyId, new List<decimal>(), CalifCirculoCredito, CirculoCreditoId, CurrentUserId);

            return View(Respuesta);
            //71203
        }

        public ActionResult FormaPago(string Id = "")
        {
            ViewBag.Id = Id; 
            return View(ListaFormaPago(Id));
        }

        [HttpPost]
        public ActionResult RegistrarFormaPago(string Id = "", string Cantidad = "")
        {
            if (!string.IsNullOrEmpty(Id) && !string.IsNullOrEmpty(Cantidad))
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        SA_POSPaymentsMethod item = new SA_POSPaymentsMethod
                        {
                            SA_POSId_FK = Convert.ToInt32(Id),
                            Amount = Convert.ToDecimal(Cantidad),
                            Cat_RetailPaymentMethodId_FK = 1,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,
                            Cat_CurrencyId_FK = 1,
                            ExchangeRate = 1,
                            AmountMXN = Convert.ToDecimal(Cantidad),

                        };

                        _context.SA_POSPaymentsMethod.Add(item);
                        _context.SaveChanges();
                    }
                }
                catch { }
            }

            return View(ListaFormaPago(Id));
        }

        public ActionResult IdxAmortizaciones()
        {
            List<CreAmortizacionVM> vm = new List<CreAmortizacionVM>();
            foreach (var credito in _CreCreditoRepository.GetAll())
            {
                int i = 0;
                int CreditoId = credito.Id;
                foreach (var amortizacion in _CreAmortizacionRepository.FindBy(a => a.CreditoId_FK == CreditoId).OrderBy(a=>a.FechaVencim))
                {
                    i++;
                    amortizacion.Idx = i;
                    amortizacion.FechaVencimientoOriginal = amortizacion.FechaVencim;
                    _CreAmortizacionRepository.Edit(amortizacion);
                }
            }
            _unitOfWork.Commit();
            return RedirectToAction("Amortizaciones");
        }

        public ActionResult Amortizaciones()
        {
            ViewBag.Id = string.Empty;
            List<CreAmortizacionVM> vm = new List<CreAmortizacionVM>();
            return View(vm);
        }

        public ActionResult PrecioVentaEquipo()
        {
            foreach(var d in _DispositivoRepository.GetAll())
            {
                d.PrecioOriginal = d.CostoOriginal;
                _DispositivoRepository.Edit(d);
            }
            _unitOfWork.Commit();
            return View();
        }

        [HttpPost]
        public ActionResult Amortizaciones(string Id)
        {
            ViewBag.Id = Id;
            List<CreAmortizacionVM> vm = new List<CreAmortizacionVM>();
            if (!string.IsNullOrEmpty(Id))
            {
                int CreditoId = Convert.ToInt32(Id);
                foreach (var amortizacion in _CreAmortizacionRepository.FindBy(a => a.CreditoId_FK == CreditoId).OrderBy(a=>a.Idx))
                {
                    vm.Add(new CreAmortizacionVM(_CreAmortizacionRepository.GetSingle(a => a.Id == amortizacion.Id)));
                }
            }
            return View(vm);
        }


        #region Reestructuración de pagos

        public ActionResult rc()
        {
            ViewBag.Creditos = Creditos();
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");
            var vm = AmortizacionesCredito();
            return View(vm);
        }

        [HttpPost]
        public ActionResult rc(string Id, string Vencimiento = "")
        {

            ViewBag.Id = Id;
            int CreditoId = 0;
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");

            if (!string.IsNullOrEmpty(Id) && !string.IsNullOrEmpty(Vencimiento))
            {
                CreditoId = Convert.ToInt32(Id);
                if (!string.IsNullOrEmpty(Vencimiento))
                {
                    var dtFechaVencimiento = Convert.ToDateTime(Vencimiento);
                    ViewBag.Vencimiento = dtFechaVencimiento.ToString("yyyy-MM-dd");

                    using (ERPContext _context = new ERPContext())
                    {
                        var credito = _context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                        var dispositivo = _context.CreDispositivo.Where(a => a.CreditoId_FK == CreditoId).FirstOrDefault();
                        var amortizacion = _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Activo).FirstOrDefault();

                        if (credito != null && dispositivo != null & amortizacion != null)
                        {
                            var FechaVencimiento = new DateTime(amortizacion.FechaVencim.Year, amortizacion.FechaVencim.Month, amortizacion.FechaVencim.Day, 23, 59, 59);
                            var dt = new DateTime(dtFechaVencimiento.Year, dtFechaVencimiento.Month, dtFechaVencimiento.Day, 23, 59, 59);
                            ReestructurarPagosV2(CreditoId, Convert.ToInt32(amortizacion.Idx), (dt > FechaVencimiento), dtFechaVencimiento);
                        }
                    }
                }
            }
            ViewBag.Creditos = Creditos(CreditoId);
            var vm = AmortizacionesCredito(Id);
            return View(vm);
        }

        [HttpPost]
        public ActionResult FechasVencimiento(string Id)
        {
            ViewBag.Id = Id;
            int CreditoId = 0;

            if (!string.IsNullOrEmpty(Id))
            {
                CreditoId = Convert.ToInt32(Id);
                using (ERPContext _context = new ERPContext())
                {
                    foreach (var am in _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId))
                    {
                        am.FechaVencim = Convert.ToDateTime(am.FechaVencimientoOriginal);
                    }
                    _context.SaveChanges();
                }
            }
            var vm = AmortizacionesCredito(Id);
            ViewBag.Creditos = Creditos(CreditoId);
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");

            return View("rc", vm);
        }

        [HttpPost]
        public ActionResult RestablecerDatos(string Id)
        {
            ViewBag.Id = Id;
            int CreditoId = 0;

            if (!string.IsNullOrEmpty(Id))
            {
                CreditoId = Convert.ToInt32(Id);
                using (ERPContext _context = new ERPContext())
                {
                    foreach (var amortizacion in _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId))
                    {
                        amortizacion.FechaVencim = Convert.ToDateTime(amortizacion.FechaVencimientoOriginal);
                        amortizacion.SaldoPendienteCapital = amortizacion.Capital;
                        amortizacion.SaldoPendienteIntereses = amortizacion.Intereses;
                        amortizacion.Activo = true;
                    }
                    _context.SaveChanges();
                }
            }
            var vm = AmortizacionesCredito(Id);
            ViewBag.Creditos = Creditos(CreditoId);
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");

            return View("rc", vm);
        }

        [HttpPost]
        public ActionResult SimularPagoA(string CreditoId = "", string AmortizacionId = "", string MontoPago = "", string FechaVencimiento = "", string FechaPago = "")
        {

            if (string.IsNullOrEmpty(CreditoId))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(AmortizacionId))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(MontoPago))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(FechaPago))
                return RedirectToAction("rc");

            //DateTime dtFechaVencimiento = Convert.ToDateTime(FechaVencimiento);

            DateTime dtFechaPago = DateTime.Now;
            if (!string.IsNullOrEmpty(MontoPago))
                dtFechaPago = Convert.ToDateTime(FechaPago);

            int _creditoId = Convert.ToInt32(CreditoId);
            int _amortizacionId = Convert.ToInt32(AmortizacionId);
            decimal _montoPago = Convert.ToDecimal(MontoPago);
            using (ERPContext _context = new ERPContext())
            {
                //  Encontrar primer amortización pendiente de pago 
                var amortizacion = _context.CreAmortizacion.OrderBy(a=>a.Idx).Where(a => a.CreditoId_FK == _creditoId && a.Activo).FirstOrDefault();
                if (amortizacion != null)
                {

                    bool AmortizacionVencida = dtFechaPago > amortizacion.FechaVencim;

                    decimal SaldoRemanente = _montoPago;
                    decimal AmortizacionSaldoPendienteCapital = 0;
                    decimal AmortizacionSaldoPendienteIntereses = 0;


                    AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                    AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                    decimal InteresPagado = 0;
                    decimal CapitalPagado = 0;
                    decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                    decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;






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

                        amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;

                        if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                        {
                            amortizacion.Activo = false;
                        }

                        _context.SaveChanges();

                        SaldoRemanente = (SaldoRemanente - InteresPagado);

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

                        amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;

                        if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                        {
                            amortizacion.Activo = false;
                        }

                        _context.SaveChanges();

                        SaldoRemanente = (SaldoRemanente - CapitalPagado);

                    }


                    if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                    {
                        amortizacion.Activo = false;
                    }

                    _context.SaveChanges();

                    ReestructurarPagos(_creditoId, Convert.ToInt32(amortizacion.Idx), AmortizacionVencida, dtFechaPago);

                }
            }

            ViewBag.Id = CreditoId;

            var vm = AmortizacionesCredito(CreditoId);
            ViewBag.Creditos = Creditos(_creditoId);
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");

            return View("rc", vm);
        }

        [HttpPost]
        public ActionResult SimularPagoB(string CreditoId = "", string AmortizacionId = "", string MontoPago = "", string FechaVencimiento = "", string FechaPago = "")
        {

            if (string.IsNullOrEmpty(CreditoId))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(AmortizacionId))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(MontoPago))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(FechaPago))
                return RedirectToAction("rc");

            //DateTime dtFechaVencimiento = Convert.ToDateTime(FechaVencimiento);

            DateTime dtFechaPago = DateTime.Now;
            if (!string.IsNullOrEmpty(MontoPago))
                dtFechaPago = Convert.ToDateTime(FechaPago);

            int _creditoId = Convert.ToInt32(CreditoId);
            int _amortizacionId = Convert.ToInt32(AmortizacionId);
            decimal _montoPago = Convert.ToDecimal(MontoPago);


            using (ERPContext _context = new ERPContext())
            {

                int AmortizacionIdx = 0;
                bool AmortizacionVencida = false;

                decimal SaldoRemanente = Convert.ToDecimal(MontoPago);
                decimal AmortizacionSaldoPendienteCapital = 0;
                decimal AmortizacionSaldoPendienteIntereses = 0;


                var PrimeraAmortizacionPendiente = _context.CreAmortizacion.Where(a => a.Activo && a.CreditoId_FK == _creditoId && a.SaldoPendienteCapital > 0).OrderBy(a => a.FechaVencim).FirstOrDefault();
                if (PrimeraAmortizacionPendiente != null)
                {
                    AmortizacionIdx = Convert.ToInt32(PrimeraAmortizacionPendiente.Idx);
                    AmortizacionVencida = dtFechaPago > PrimeraAmortizacionPendiente.FechaVencim;

                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _context.CreAmortizacion.Where(a => a.Activo && a.CreditoId_FK == _creditoId && a.SaldoPendienteCapital > 0).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        }
                        else
                        {


                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;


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


                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;
                                amortizacion.FechaPago = dtFechaPago;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                }

                                _context.SaveChanges();

                                SaldoRemanente = (SaldoRemanente - InteresPagado);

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

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                                amortizacion.FechaPago = dtFechaPago;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                }

                                _context.SaveChanges();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado);


                            }

                        }

                    }

                    _context.SaveChanges();

                    ReestructurarPagos(_creditoId, AmortizacionIdx, AmortizacionVencida, dtFechaPago);

                }




            }

            ViewBag.Id = CreditoId;

            var vm = AmortizacionesCredito(CreditoId);
            ViewBag.Creditos = Creditos(_creditoId);
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");

            return View("rc", vm);
        }

        [HttpPost]
        public ActionResult SimularPago(string Id = "", string MontoPago = "", string FechaPago = "")
        {

            if (string.IsNullOrEmpty(Id))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(MontoPago))
                return RedirectToAction("rc");

            if (string.IsNullOrEmpty(FechaPago))
                return RedirectToAction("rc");

            //DateTime dtFechaVencimiento = Convert.ToDateTime(FechaVencimiento);

            DateTime dtFechaPago = DateTime.Now;
            if (!string.IsNullOrEmpty(MontoPago))
                dtFechaPago = Convert.ToDateTime(FechaPago);

            int _creditoId = Convert.ToInt32(Id);
            decimal _montoPago = Convert.ToDecimal(MontoPago);


            using (ERPContext _context = new ERPContext())
            {

                int AmortizacionIdx = 0;
                bool AmortizacionVencida = false;

                decimal SaldoRemanente = Convert.ToDecimal(MontoPago);
                decimal AmortizacionSaldoPendienteCapital = 0;
                decimal AmortizacionSaldoPendienteIntereses = 0;


                var PrimeraAmortizacionPendiente = _context.CreAmortizacion.Where(a => a.Activo && a.CreditoId_FK == _creditoId && a.SaldoPendienteCapital > 0).OrderBy(a => a.FechaVencim).FirstOrDefault();
                if (PrimeraAmortizacionPendiente != null)
                {
                    AmortizacionIdx = Convert.ToInt32(PrimeraAmortizacionPendiente.Idx);
                    AmortizacionVencida = dtFechaPago > PrimeraAmortizacionPendiente.FechaVencim;

                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _context.CreAmortizacion.Where(a => a.Activo && a.CreditoId_FK == _creditoId && a.SaldoPendienteCapital > 0).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        }
                        else
                        {


                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;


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


                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;
                                amortizacion.FechaPago = dtFechaPago;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                }

                                _context.SaveChanges();

                                SaldoRemanente = (SaldoRemanente - InteresPagado);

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

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                                amortizacion.FechaPago = dtFechaPago;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                }

                                _context.SaveChanges();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado);


                            }

                        }

                    }

                    _context.SaveChanges();

                    ReestructurarPagosV2(_creditoId, AmortizacionIdx, AmortizacionVencida, dtFechaPago);

                }




            }

            ViewBag.Id = Id;

            var vm = AmortizacionesCredito(Id);
            ViewBag.Creditos = Creditos(_creditoId);
            ViewBag.Vencimiento = DateTime.Now.ToString("yyyy-MM-dd");

            return View("rc", vm);
        }

        public ActionResult RevertirPagos(string CreditoId)
        {

            if (string.IsNullOrEmpty(CreditoId))
                return RedirectToAction("rc");

            int _creditoId = Convert.ToInt32(CreditoId);
            using (ERPContext _context = new ERPContext())
            {
                foreach(var amortizacion in _context.CreAmortizacion.Where(a => a.CreditoId_FK == _creditoId ))
                {
                    amortizacion.SaldoPendienteCapital = amortizacion.Capital;
                    amortizacion.SaldoPendienteIntereses = amortizacion.Intereses;
                    amortizacion.Activo = true;
                    _context.SaveChanges();

                }
            }

            return View("rc", new { Id = CreditoId });
        }

        public ActionResult TiposProducto()
        {
            ViewBag.ComboTipoProducto = _TiposProducto(1, 0);
            return View();
        }

        public ActionResult CambioEquipo()
        {
            POSItemsVM item = null;
            POS_CreditoTotalVM vm = new POS_CreditoTotalVM();
            List<POSItemsVM> POSItems = new List<POSItemsVM>();

            vm.Folio = "61";
            vm.CurrentCompanyId = CurrentCompanyId;

            // Equipo anterior
            item = new POSItemsVM
            {
                ItemId = 47,
                WHS_WarehouseLotItemId = 25700,
                Price = Convert.ToDecimal(10540.09),
            };
            item.Series = new List<string>();
            item.Series.Add("351574184169059");
            POSItems.Add(item);

            // Equipo nuevo
            item = new POSItemsVM
            {
                ItemId = 47,
                WHS_WarehouseLotItemId = 25700,
                Price = Convert.ToDecimal(10540.09),
            };
            item.Series = new List<string>();
            item.Series.Add("351055800888066");
            POSItems.Add(item);

            vm.PosItems = POSItems;

            CreditPOSHelper.RegistrarCambioEquipo(vm, CurrentUserId);

            return View();
        }

        public ActionResult TelefonoExiste(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.TelefonoExiste = "";
            if (!string.IsNullOrEmpty(Id))
            {
                var data = _CreClienteRepository.FindBy(a => a.Telefono == Id).Select(a=>a.Telefono).FirstOrDefault();
                ViewBag.TelefonoExiste = data == null ? "NO" : "SI";
            }
            return View();
        }

        public ActionResult Plazos()
        {
            return View(new DatosCotizador());
        }

        [HttpPost]
        public ActionResult Plazos(DatosCotizador data)
        {

            var credito = _CreCreditoRepository.GetSingle(a => a.Id == data.Credito);
            var equipo = credito.Dispositivos.FirstOrDefault(a => a.Estatus != EstatusDispositivo.Inactivo);
            List<int> Articulos = new List<int>();
            Articulos.Add(equipo.InventarioId_FK);
            data.Articulo = equipo.InventarioId_FK;
            var x = CreditHelpers.CalculaPlazos(data.Credito, Articulos, credito.WarehouseId_FK, Convert.ToDecimal(data.Precio), data.PagoAdicional, credito.CompanyId_FK);

            //plazos.PorcentajeEnganche = Convert.ToDouble(x.PorcentajeEnganche);
            //plazos.MontoPagoEnganche = Convert.ToDouble(x.Enganche);


            ViewBag.PlazosO = x;

            //List<int> Articulos = new List<int>();
            //Articulos.Add(data.Articulo);
            //EstructuraCreditoVM plazos = null;
            //if (data.Articulo == 0)
            //{
            //    plazos = _CreditInfo.VerificarPlazos(data.Credito, Convert.ToDouble(data.Precio), Convert.ToDouble(data.PagoAdicional));

            //    //var plazosB = _CreditPOSService.CalculaPlazos(data.Credito, Articulos, CurrentUserWarehouseId, data.Precio, data.PagoAdicional, CurrentCompanyId);

            //    //var x = CreditHelpers.CalculaPlazosV2(data.Credito, data.Precio, data.PagoAdicional, CurrentCompanyId);

            //    var credito = _CreCreditoRepository.GetSingle(a => a.Id == data.Credito);
            //    var equipo = credito.Dispositivos.FirstOrDefault(a => a.Estatus != EstatusDispositivo.Inactivo);
            //    Articulos = new List<int>();
            //    Articulos.Add(equipo.InventarioId_FK);
            //    data.Articulo = equipo.InventarioId_FK;
            //    var x = CreditHelpers.CalculaPlazos(data.Credito, Articulos, credito.WarehouseId_FK, Convert.ToDecimal(data.Precio), data.PagoAdicional, credito.CompanyId_FK);

            //    //plazos.PorcentajeEnganche = Convert.ToDouble(x.PorcentajeEnganche);
            //    //plazos.MontoPagoEnganche = Convert.ToDouble(x.Enganche);

            //    plazos = EstructuraCredito(plazos, x);

            //    ViewBag.Plazos = plazos;
            //    ViewBag.PlazosO = x;
            //}
            return View(data);
        }

        private EstructuraCreditoVM EstructuraCredito(EstructuraCreditoVM data, CapPlazosVM plazos)
        {
            //CapPlazosVM
            //Result.Enganche = Enganche; ;
            //Result.MontoPreAutorizado = Credito.MontoPreAutorizado;
            //Result.MontoPagoComisiones = Comisiones;
            //Result.MontoPagoDiferencial = EngancheAdicional;
            //Result.MontoAFinanciar = Math.Round(MontoPreAutorizado, 0, MidpointRounding.AwayFromZero);
            //Result.EngancheTotal = Math.Round(EngancheTotal, 0, MidpointRounding.AwayFromZero);
            //Result.EngancheAdicional = EngancheAd;
            //Result.MontoTotalCompra = MontoTotalC;
            //Result.Plazos = new List<CapPlazosSemanasVM>();
            //Result.PorcentajeEnganche = PorcentajeDeEnganche;

            data.CapitalAFinanciar = Convert.ToDouble(plazos.MontoAFinanciar);
            data.MontoPreAutorizado = Convert.ToDouble(plazos.MontoPreAutorizado);
            data.MontoTotalCompra = Convert.ToDouble(plazos.MontoTotalCompra);
            data.MontoPagoEnganche = Convert.ToDouble(plazos.Enganche);
            data.PorcentajeEnganche = Convert.ToDouble(plazos.PorcentajeEnganche) * .01;
            data.MontoPagoDiferencial = Convert.ToDouble(plazos.MontoPagoDiferencial);
            data.PagoAdicional = Convert.ToDouble(plazos.EngancheAdicional);
            data.MontoPagoInicial = Convert.ToDouble(plazos.EngancheTotal);
            return data;

        }

        public ActionResult Cotizador(string CreditId, int Warehouse_LotItem, decimal Subtotal, decimal PagoAdicional = 0)
        {
            List<int> Articulos = new List<int>();
            Articulos.Add(Warehouse_LotItem);
            var plazos = CreditPOSHelper.ReCalcularPlazos(Convert.ToInt32(CreditId), Articulos, CurrentUserWarehouseId, Subtotal, PagoAdicional, CurrentCompanyId);
            foreach (var plazo in plazos.Plazos)
            {
                plazo.TotalCredito = plazo.TotalCredito.NoDecimals();
                plazo.TotalSemanal = plazo.TotalSemanal.NoDecimals();
            }
            return Json(plazos);
        }

        public ActionResult Dev()
        {
            return View();
        }

        public ActionResult CodigoPostal(int? CodigoPostal)
        {
            List<UbicacionVM> result = null;
            ViewBag.CodigoPostal = CodigoPostal;
            if (CodigoPostal != null)
            {
                //result = _CodigoPostalService.Ubicaciones(CodigoPostal.Value);
            }
            return View(result);
        }

        public ActionResult ClubPago(int? Id)
        {
            string result = string.Empty;
            if (Id != null)
                result = ITNS.ERP.Web.Helpers.Credit.CreditPOSHelper.GetClubPagoReference(Id.Value, CurrentCompanyId);

            ViewBag.Referencia = result;

            return View();
        }

        public ActionResult BuscarIMEI() {

            string IMEI = "350290616123587";
            ICreditInfoService CreditInfo = new CreditInfoService();
            return Json(CreditInfo.VerificarSiIMEIYaEstaAsignado(IMEI));

        }

        private IEnumerable<SelectListItem> _TiposProducto(int TipoCredito, int ProductoId = 0)
        {

           var items = _CreProductoRepository.FindBy(a => (a.Activo == true) && (a.Plazos.Count() > 0)
                                                  && ((int)a.TipoCredito == TipoCredito && a.CompanyId_FK == CurrentCompanyId));

            foreach (var item in items)
            {
                if (item.Plazos.Where(a => a.Activo).Any())
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}-{1}", item.Id.ToString(), item.NombreProducto)
                        ,
                        Value = item.Id.ToString()
                        ,
                        Selected = ProductoId == item.Id
                    };
                }
            }


        }

        private void ReestructurarPagos(int CreditoId, int AmortizacionIdx, DateTime dtFechaVencimiento)
        {

            /*
                - Obtener la siguiente amortización pendiente.
                - Si hay_amotizacion pendiente ( puede ser que ya no haya amortizaciones  y ya esté pagado el credito ).
                          - Si amortizaciónPendiente esta vencida
                                   If  amortization_ pendiente > a la #amortizaciónPagada
                                          HACER reestrucura       
                                                newFechaVenciminto= hoy + 7 dias.
                                                #AmortizaiconUpdate=amortizacion_Pendiente
                                                Ciclo hasta que terminen las amortizaciones
                                                Credito.#amortizaiconUpdate.fechaVencimi= newFecha

            */

            using (ERPContext _context = new ERPContext())
            {
                var amortizacion = _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Activo && a.Idx > AmortizacionIdx).FirstOrDefault();
                if (amortizacion != null)
                {
                    var FechaVencimiento = new DateTime(amortizacion.FechaVencim.Year, amortizacion.FechaVencim.Month, amortizacion.FechaVencim.Day, 23, 59, 59);
                    if (FechaVencimiento > dtFechaVencimiento)
                    {
                        if (amortizacion.Idx > AmortizacionIdx)
                        {
                            amortizacion.FechaVencim = amortizacion.FechaVencim.AddDays(7);
                            foreach (var am in _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacion.Idx))
                            {
                                am.FechaVencim = am.FechaVencim.AddDays(7);
                            }
                        }
                        _context.SaveChanges();
                    }
                }
            }




        }

        private void ReestructurarPagos(int CreditoId, int AmortizacionIdx, bool ConRetraso, DateTime dtFechaPago)
        {

            if (!ConRetraso) return;


            //DateTime dtFechaPago = DateTime.Now;


            /*
             * Si ConRetraso
            */



            using (ERPContext _context = new ERPContext())
            {

                //  Amortización que invoca el proceso de reestructuración
                var amortizacionOrigen = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId && a.Idx == AmortizacionIdx).FirstOrDefault();

                if (amortizacionOrigen != null)
                {
                    // Si amortización está pagada
                    if (amortizacionOrigen.Activo == false)
                    {
                        // Obtener siguiente amortización pendiente de pago
                        var amortizacion = _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Activo && a.Idx > AmortizacionIdx).FirstOrDefault();
                        if (amortizacion != null)
                        {
                            //Si esta siguiente amortización está vencida
                            if (dtFechaPago > amortizacion.FechaVencim)
                            {
                                int idx = 1;
                                // Reestructurar las fechas de vencimiento de esta amortización y de las amortizaciones restantes
                                var dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                amortizacion.FechaVencim = dtNuevaFechaVencimiento;
                                foreach (var am in _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacion.Idx))
                                {
                                    idx++;
                                    dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                    am.FechaVencim = dtNuevaFechaVencimiento;
                                }
                            }
                            _context.SaveChanges();
                        }
                    }
                }
            }
        }

        private void ReestructurarPagos(int CreditoId, int AmortizacionIdx, DateTime dtFechaVencimiento, bool ConRetraso, DateTime dtDiaPago)
        {

            if (!ConRetraso) return;


            /*
             * Si ConRetraso
            */



            using (ERPContext _context = new ERPContext())
            {
                var amortizacion = _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Activo && a.Idx > AmortizacionIdx).FirstOrDefault();
                if (amortizacion != null)
                {
                    // Si amortización está pagada
                    if (amortizacion.SaldoPendienteIntereses == 0 || amortizacion.SaldoPendienteCapital == 0)
                    {
                        // Si amortización está vencida
                        var item = _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Activo && a.Idx > amortizacion.Id).FirstOrDefault();
                        if (item.FechaVencim > dtFechaVencimiento)
                        {
                            // reestructurar fechas solo en los casos en que la fecha de vencimiento
                            // no exceda una semana a partir de la fecha en que se realizó el pago
                            var dt = dtDiaPago.AddDays(7);
                            foreach (var am in _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > item.Idx && a.FechaVencim < dt))
                            {
                                am.FechaVencim = am.FechaVencim.AddDays(7);
                            }

                        }

                    }

                    var FechaVencimiento = new DateTime(amortizacion.FechaVencim.Year, amortizacion.FechaVencim.Month, amortizacion.FechaVencim.Day, 23, 59, 59);
                    if (FechaVencimiento > dtFechaVencimiento)
                    {
                        if (amortizacion.Idx > AmortizacionIdx)
                        {
                            amortizacion.FechaVencim = amortizacion.FechaVencim.AddDays(7);
                            foreach (var am in _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacion.Idx))
                            {
                                am.FechaVencim = am.FechaVencim.AddDays(7);
                            }
                        }
                        _context.SaveChanges();
                    }
                }
            }




        }

        private void ReestructurarPagosV2(int CreditoId, int AmortizacionIdx, bool ConRetraso, DateTime dtFechaPago)
        {

            if (!ConRetraso) return;

            using (ERPContext _context = new ERPContext())
            {

                try
                {
                    //  Amortización que invoca el proceso de reestructuración
                    var amortizacionOrigen = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId && a.Idx == AmortizacionIdx).FirstOrDefault();

                    if (amortizacionOrigen != null)
                    {
                        // Si amortización está pagada
                        if (amortizacionOrigen.Activo == false)
                        {

                            int idx = 0;
                            foreach (var am in _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacionOrigen.Idx))
                            {
                                idx++;
                                var dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                am.FechaVencim = dtNuevaFechaVencimiento;
                            }
                            _context.SaveChanges();
                        }
                    }

                }
                catch { }
            }
        }


        #endregion

        #region BuroCelulares

        public ActionResult IngresarCelular()
        {
            ViewBag.IMEI = string.Empty;
            ViewBag.TipoBloqueoCelular = 1;
            return View();
        }

        [HttpPost]
        public ActionResult IngresarCelular(string IMEI, int TipoBloqueoCelular=1)
        {
            ViewBag.IMEI = IMEI;
            ViewBag.TipoBloqueoCelular = TipoBloqueoCelular;
            try
            {
                ITNS.ERP.Synchronizer.PosCredit.Program.IngesaCelBuroInterno((TipoBloqueoCelular)Enum.ToObject(typeof(TipoBloqueoCelular), TipoBloqueoCelular), "", "Prueba", IMEI);
            }
            catch(Exception ex) { CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); }
            return View();
        }

        public ActionResult TareasPendientes(int SucursalId=0)
        {
            ICreditInfoService CreditInfo = new CreditInfoService();
            ViewBag.SucursalId = SucursalId;
            ViewBag.TransaccionesCreditoPendientes = CreditInfo.FoliosAutorizacionPendientes(SucursalId);
            return View();
        }

        #endregion

        public ActionResult CreateEx()
        {
            return View();
        }

        public ActionResult qr()
        {
            return View();
        }

        public ActionResult v()
        {
            return View();
        }

        public ActionResult DevicesWithOperatingSystem()
        {
            ViewBag.Id = string.Empty;
            return View();
        }

        [HttpPost]
        public ActionResult DevicesWithOperatingSystem(string Id)
        {
            ViewBag.Id = Id;
            List<string> items = new List<string>();
            if (!string.IsNullOrEmpty(Id))
            {
                try
                {
                    int CurrentUserWarehouseId;
                    if (Int32.TryParse(Id, out CurrentUserWarehouseId))
                    {
                        items = CreditPOSHelper.DevicesWithOperatingSystem(CurrentUserWarehouseId);
                    }
                }
                catch { items = new List<string>(); }
            }

            return View(items);
        }

        public ActionResult Sucursales()
        {
            var data = _WarehouseRepository.FindBy(a => a.Id == CurrentUserPlazaId).Select(a=>a.Id);
            
            return View();
        }

        public ActionResult Correo(string Id)
        {
            ViewBag.Id = Id;
            ViewBag.EsCorreoValido = Id.IsMail();
            return View();
        }

        private IEnumerable<MenuVM> _GetMenuForUser(int UserId, int Language)
        {

            ICollection<MenuVM> Menu = new List<MenuVM>();
            try
            {
                var UserRoleIds = _UserRoleRepository.FindBy(a => a.Admin_UserId_FK == UserId).Select(a => a.Admin_RoleId_FK);
                var UserMenuIds = _RoleMenuRepository.FindBy(a => UserRoleIds.Contains(a.Admin_RoleId_FK)).Select(a => a.Admin_MenuId_FK).Distinct();
                var MenuParents = _MenuRepository.FindBy(a => UserMenuIds.Contains(a.Id) && a.ParentId == null && a.Active);

                foreach (var item in MenuParents.OrderBy(a => a.Order))
                    Menu.Add(new MenuVM(item, Language, UserMenuIds));

            }
            catch { }



            return Menu;
        }

        private string SendEmailtoUsersWithAttachment(string _to, string subject, string body, List<Attachment> attachments)
        {
            string result = string.Empty;

            try
            {
                using (var _context = new ERPContext())
                {
                    string Server = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationServer").FirstOrDefault().Value;
                    string Email = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationUser").FirstOrDefault().Value;
                    string AliasEmailSend = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationAlias").FirstOrDefault().Value;
                    string Pass = EncryptionService.Decrypt(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPassword").FirstOrDefault().Value);
                    int Port = Convert.ToInt32(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPort").FirstOrDefault().Value);
                    bool UseSSL = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationSSL").FirstOrDefault().Value);
                    bool SMTPAuthorization = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationExitSMTPAuthorization").FirstOrDefault().Value);

                    if (!SMTPAuthorization)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    }
                    var SmptClient = new SmtpClient(Server, Port)
                    {
                        EnableSsl = UseSSL
                    };

                    if (SMTPAuthorization)
                    {
                        SmptClient.UseDefaultCredentials = false;
                        SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    }
                    SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);

                    MailMessage Message = new MailMessage()
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    Message.From = new MailAddress(Email, AliasEmailSend);

                    //enviar a
                    Message.To.Add(_to);


                    //archivos adjuntos
                    if (attachments != null)
                    {
                        if (attachments.Count > 0)
                        {
                            foreach (var item in attachments)
                                Message.Attachments.Add(item);
                        }
                    }


                    SmptClient.Send(Message);
                }
            }
            catch (Exception ex) { result = ex.Message; }

            return result;
        }

        private string BytesToStringConverted(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                using (var streamReader = new StreamReader(stream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        private string GetSaveImage(string imgSrc, string folder)
        {
            string result = string.Empty;
            ViewBag.Error = string.Empty;

            // https://media-cdn.prod.metamap.com/documents/production/edd33879-4bc5-4716-ab94-2605e87c1b3a.jpeg?Expires=1725751388&Policy=eyJTdGF0ZW1lbnQiOlt7IlJlc291cmNlIjoiaHR0cHM6Ly9tZWRpYS1jZG4ucHJvZC5tZXRhbWFwLmNvbS9kb2N1bWVudHMvcHJvZHVjdGlvbi9lZGQzMzg3OS00YmM1LTQ3MTYtYWI5NC0yNjA1ZTg3YzFiM2EuanBlZyIsIkNvbmRpdGlvbiI6eyJEYXRlTGVzc1RoYW4iOnsiQVdTOkVwb2NoVGltZSI6MTcyNTc1MTM4OH19fV19&Signature=H0wCo8AcF6sTt9lHfY6fN4BGs2fVhb92GQX2qe9EpazC0tus5G-vPgMSNvKgpa7HxqUIpPfqQ2Ysh23s9cYJ~F0cc35h1B1xz1V4ZvXXJWxzv0Sz-RoNUsDfI2VPAXKsE5uLBnFlQ0kt2atgAzSIPdIxPjnL-ed~0gVPY~V0I2UOpTVj~mc~U2h1sCXBeSTn1G7UP8TtEkfakQylP94w0QxCk~NZF8xBDC4Gj90fshMiSng-7ot5NgDaorYWiJjXbmkHUThbAbLqIdsQ8waA3cjrLHN65Zx1QpqN8SpkLzgYxRkt0pPJS4DHc~4~-Chnhv1QJ-h3y7f8He7kU9e37w__&Key-Pair-Id=K3UFJ5LH7J6562
            try
            {
                var n = string.Empty; // nombre de archivo
                var e = string.Empty; // extensión de archivo

                var f = imgSrc.IndexOf('?');
                if (f != -1)
                {
                    var g = imgSrc.Substring(0, f);

                    // nombre de archivo
                    var h = g.LastIndexOf('/');
                    if (h != -1)
                    {
                        n = g.Substring(h, g.Length - h);
                    }

                    if (!string.IsNullOrEmpty(n))
                    {
                        // extensión de archivo
                        var p = n.LastIndexOf('.');
                        if (p != -1)
                        {
                            e = n.Substring(p, n.Length - p);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(n))
                {
                    string FilePath = folder + n;
                    IMetaMapService MetaMap = new MetaMapService();
                    var data = MetaMap.GetVerificationMedia(imgSrc);
                    Directory.CreateDirectory(Server.MapPath(folder));
                    string fullPath = Server.MapPath(FilePath);


                    System.IO.File.WriteAllBytes(fullPath, data);


                   //http://localhost:59785/Credit/Test/i



                   result = folder + n;
                }

            }
            catch(Exception ex) { result = string.Empty; ViewBag.Error = ex.Message; }

            return result;

        }

        private string GuardarArchivoCliente(System.Drawing.Image Archivo, string NombreArchivo, int ClienteId, string Tipo)
        {
            string result = string.Empty;
            try
            {
                string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
                Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
                Folder = Folder.Replace("~", "");
                Directory.CreateDirectory(Server.MapPath(Folder));
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = Server.MapPath(FilePath);
                Archivo.Save(fullPath);
                result = FilePath;
            }
            catch { result = string.Empty; }

            return result;
        }


        private List<FormaPagoItem> ListaFormaPago(string Id)
        {
            List<FormaPagoItem> vm = new List<FormaPagoItem>();
            if (!string.IsNullOrEmpty(Id))
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        int SA_POSId_FK = Convert.ToInt32(Id);
                        foreach (var item in _context.SA_POSPaymentsMethod.Where(a => a.SA_POSId_FK == SA_POSId_FK))
                        {
                            vm.Add(new FormaPagoItem
                            {
                                Amount = item.Amount,
                                Cat_RetailPaymentMethodId_FK = item.Cat_RetailPaymentMethodId_FK,
                                Created_Date = item.Created_Date,
                                Id = item.Id,
                                SA_POSId_FK = item.SA_POSId_FK
                            });
                        }

                    }

                }
                catch { }
            }
            return vm;
        }

        private IEnumerable<SelectListItem> Creditos(int CreditoId = 0)
        {
            foreach (var item in _CreCreditoRepository.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = item.Id.ToString()
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == CreditoId
                };
            }
        }

        private List<CreAmortizacionVM> AmortizacionesCredito(string Id = "")
        {
            List<CreAmortizacionVM> vm = new List<CreAmortizacionVM>();
            if (!string.IsNullOrEmpty(Id))
            {
                int CreditoId = Convert.ToInt32(Id);
                foreach (var amortizacion in _CreAmortizacionRepository.FindBy(a => a.CreditoId_FK == CreditoId).OrderBy(a => a.Idx))
                {
                    vm.Add(new CreAmortizacionVM(_CreAmortizacionRepository.GetSingle(a => a.Id == amortizacion.Id)));
                }
            }
            return vm;
        }

        private async Task<double> CirculoCredito(int ClienteId)
        {
            double result = 0;
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(ClienteId, CurrentUserId, CurrentCompanyId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);
                    var Score = (string)scoreResponse.Score;
                    var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
                    result = Convert.ToDouble(Score);
                }
            }
            catch { result = 0; }
            return result;
        }

        private async Task<DatosCirculoCredito> ConsultaCirculoCredito(int ClienteId)
        {
            DatosCirculoCredito result = null;
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(ClienteId, CurrentUserId, CurrentCompanyId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);
                    var Score = (string)scoreResponse.Score;
                    var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
                    result = new DatosCirculoCredito
                    {
                        Id = Convert.ToInt32(CirculoCreditoId),
                        Score = Convert.ToDouble(Score)
                    };
                }
                else
                {
                    CreditPOSHelper.LogError("_CirculoCreditoService.HttpStatusCode: " + response.StatusCode.ToString(), CurrentUserId, CurrentCompanyId);
                }
            }
            catch (Exception ex) { result = null; CreditPOSHelper.LogError("_CirculoCreditoService.Exception: " + ex.Message, CurrentUserId, CurrentCompanyId); }
            return result;
        }

        private bool CreateCreditAgreement(int CreditoId, DatosEquipo DatosEquipo, DateTime? FechaEmision = null)
        {
            bool result = true;
            try
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                if (credito != null)
                {
                    // Crear amortizaciones
                    var Amortizaciones = PrepararAmortizaciones(DatosEquipo, FechaEmision);
                    // Crear contrato
                    var Contrato = CreditPOSHelper.ContratoCreditoDispositivo(CreditoId, Amortizaciones, DatosEquipo, this, "/Areas/Credit/Views/Shared/ContratoEquipo.cshtml", FechaEmision);
                    var RutaArchivos = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCredito");
                    RutaArchivos = RutaArchivos.Replace("[CompanyId]", CurrentCompanyId.ToString());
                    RutaArchivos = RutaArchivos.Replace("[CreditId]", CreditoId.ToString());
                    Directory.CreateDirectory(Server.MapPath(RutaArchivos));
                    string fullPath = Server.MapPath(RutaArchivos + "/ContratoEquipo" + CreditoId.ToString("D8") + ".pdf");
                    //  Guardar contrato
                    CreditPOSHelper.CopyStream(Contrato.PDFResult.GetPdfStream(), fullPath);
                }
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; result = false; }
            return result;

        }

        private List<_Amortizacion> PrepararAmortizaciones(DatosEquipo DatosEquipo, DateTime? FechaEmisionContrato = null)
        {
            List<_Amortizacion> Pagos = new List<_Amortizacion>();
            DateTime dt = DateTime.Now;
            if (FechaEmisionContrato != null)
            {
                dt = FechaEmisionContrato.Value;
            }
            DateTime FechaPrimerAmortizacion = CreditPOSHelper.FechaPrimerAmortizacion(DatosEquipo.DiaPago, dt.ToString("yyyy-MM-dd"));
            _Amortizacion pago = new _Amortizacion
            {
                Id = 1,
                FechaVencimiento = FechaPrimerAmortizacion,
                PagoSemanal = DatosEquipo.PagoSemanal.NoDecimals()
            };
            Pagos.Add(pago);
            for (int i = 2; i <= DatosEquipo.Semanas; i++)
            {
                FechaPrimerAmortizacion = FechaPrimerAmortizacion.AddDays(7);
                pago = new _Amortizacion
                {
                    Id = i,
                    FechaVencimiento = FechaPrimerAmortizacion,
                    PagoSemanal = DatosEquipo.PagoSemanal.NoDecimals()
                };
                Pagos.Add(pago);
            }
            return Pagos;
        }

        private string RutaCompleta(string BasePath, string FolderPath)
        {
            return BasePath + FolderPath;
        }




        #endregion

        #region Plazos

        public bool VerificarPlazos()
        {

            double Plazos = 22;
            double InteresAnual = 200;
            double InteresSemanal = ((InteresAnual / 365) * 7) * .01; // 3.835616438
            double MontoMinimoCredito = 1600;
            double Precio = 4200;
            double EngancheCredito = 15;
            double PorcentajeEnganche = (EngancheCredito * .01);
            double Enganche = 630;
            double MontoPendientedeCapital = (Precio - Enganche); // 3570
            double CreditoAutorizado = 5600;
            double DiferencialTemporal = (MontoPendientedeCapital - CreditoAutorizado);
            double Diferencial = 0;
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


            double Comisiones = 0;
            double MontoMinimoAPagar = Enganche + Diferencial + Comisiones;

            // Si CalculoMontoMinimo<0,0,CalculoMontoMinimo)
            if (MontoMinimoAPagar < 0)
            {
                MontoMinimoAPagar = 0;
            }
            double MontoPagadoPorElCliente = 840;

            double AdicionalTemporal = (MontoPagadoPorElCliente - MontoMinimoAPagar);
            ;
            double Adicional = 0;
            // Si AdicionalTemporal <0, 0, AdicionalTemporal
            if (AdicionalTemporal > 0)
            {
                Adicional = AdicionalTemporal;
            }

            double MontoPagoinicial = MontoPagadoPorElCliente;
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


            return true;
        }

        public ActionResult PlazosPOS()
        {
            ViewBag.DiasSemana = Utilities.WeekDays((int)DateTime.Now.DayOfWeek);  // Créditos

            return View();
        }

        #endregion

        /// <summary>
        /// test
        /// </summary>
        /// <returns></returns>
        #region TestActionsCarlos
        public ActionResult CheckConcialiacionSTP()
        {
            ViewBag.OperationDate = DateTime.Now;
            try
            {
                var ConciliacionSTP = _STPService.GetConciliacion(CurrentUserId, STPService.STPTipoOrden.R, 0, DateTime.Now);
                return View(ConciliacionSTP);

            }
            catch (Exception ex)
            {

                return View(new STPResponseConciliacionVM());
            }

        }
        [HttpPost]
        public ActionResult CheckConcialiacionSTP(DateTime OperationDate)
        {
            ViewBag.OperationDate = OperationDate;
            var ConciliacionSTP = _STPService.GetConciliacion(CurrentUserId, STPService.STPTipoOrden.R, 0, OperationDate);
            return View(ConciliacionSTP);
        }

        public ActionResult TestCarlosHey()
       {
            //DateTime xd2 = ITNS.ERP.Services.Credit.Helpers.Utilities.UnixTimeStampToDateTime(1755928799);

            var xd = _OXXOPayService.GetReferenceOXXO(4, 1);

            //var xd = _ConektaEfectivoService.CreateOrderPayment(4, 10, 1);
            //var Links = _HeyBankService.CAAS_CollectionLinksAffiliation_GetAll(1);
            //var request = new CAASCreateCollectionLinkVM
            //{
            //    concept = "Payment service.",
            //    amount = 1,
            //    notificationType = NotificationType.EMAIL,
            //    affiliationId = 189,
            //    email = "gallegoscarlos616@gmail.com"

            //};
            //var Create = _HeyBankService.CAAS_CollectionLinks_Create(request, 1);

            #region Collections
            //var GetAll = _HeyBankService.CAAS_Agreements_Collections_GetAll(73, DateTime.Now.AddDays(-2), DateTime.Now, 1, PageSize.Medium, 1);
            //var requestCollection = new CAASCreateAgreementsCollectionsVM
            //{
            //    userId = 126,
            //    reference = "160000210349255",
            //    amount = 10.00m,
            //    periodicityId = Periodicity.Q,
            //    firstCollectionDate = DateTime.Now.AddDays(1),
            //    collectionValidity = new CAASCreateAgreementsCollectionValidityVM
            //    {
            //        type = CAASTypeAgreementsCollections.CHARGES,
            //        validUntil ="20",
            //    }

            //};
            ////var Collection = _HeyBankService.CAAS_Agreements_Collections_Create(requestCollection, 73, 1);
            #endregion

            #region Users
            //var request2r = new List<CAASDeleteAgreementsUsersVM>
            //{
            //    new CAASDeleteAgreementsUsersVM
            //    {
            //                            userId = 125,
            //    }
            //};
            //var request2 = new List<CAASUpdateAgreementsUsersVM>
            //{
            //    new CAASUpdateAgreementsUsersVM
            //    {
            //        userId = 125,
            //        alias ="pago test",
            //        email = "gallegoscarlos616@gmail.com",
            //    }
            //};
            //var asda = _HeyBankService.CAAS_Agreements_Users_GetAll(73, 1);

            ////var request22 = _HeyBankService.CAAS_Agreements_Users_Delete(request2r, 73, 1);

            ////var request22 = _HeyBankService.CAAS_Agreements_Users_Update(request2, 73, 1);
            //var asdaw = _HeyBankService.CAAS_Agreements_Users_GetById(73, 125, 1);


            //var request = new List<CAASCreateAgreementsUsersVM>
            //{
            //    new CAASCreateAgreementsUsersVM
            //    {
            //        fullName ="Jorge Romulo Santos",
            //        alias ="pago tel",
            //        accountNumber = "994800600010",
            //        rfc = "LECT9311262C1",
            //        accountType = CAASAccountType.SAVINGS,
            //        email = "gallegoscarlos616@gmail.com",
            //        minimumAmount = 2.00m,
            //        maximumAmount = 10.00m,

            //    }
            //};
            //var domiciliado = _HeyBankService.CAAS_Agreements_Users_Create(request, 73, 1);
            #endregion


            return View();
        }
        public ActionResult GetExcelConciliacionSTP(DateTime OperationDate)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Id + " EF", typeof(string));
                dt.Columns.Add(Resource.TrackingKey, typeof(string));
                dt.Columns.Add($"{Resource.TrackingKey} {Resource.Return1}", typeof(string));
                dt.Columns.Add(Resource.PaymentConcept, typeof(string));
                dt.Columns.Add(Resource.BeneficiaryAccount, typeof(string));
                dt.Columns.Add(Resource.OriginatingAccount, typeof(string));
                dt.Columns.Add(Resource.Priority, typeof(int));
                dt.Columns.Add(Resource.Company1, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.OperationDate, typeof(string));
                dt.Columns.Add(Resource.CounterpartyInstitution, typeof(int));
                dt.Columns.Add(Resource.OperatingInstitution, typeof(int));

                dt.Columns.Add(Resource.DeliveryMethod, typeof(int));
                dt.Columns.Add(Resource.Amount, typeof(decimal));
                dt.Columns.Add(Resource.BeneficiaryName, typeof(string));
                dt.Columns.Add(Resource.OrderingCustomer, typeof(string));

                dt.Columns.Add($"{Resource.Name} {Resource.CEP}", typeof(string));
                dt.Columns.Add($"{Resource.RFC} {Resource.CEP}", typeof(string));

                dt.Columns.Add(Resource.Seal, typeof(string));
                dt.Columns.Add($"{Resource.RFC_CURP} {Resource.Beneficiary}", typeof(string));
                dt.Columns.Add(Resource.ReferenceNumber, typeof(int));
                dt.Columns.Add($"{Resource.RFC_CURP} {Resource.Originator}", typeof(string));
                dt.Columns.Add($"{Resource.Type} {Resource.Account} {Resource.Beneficiary}", typeof(int));
                dt.Columns.Add($"{Resource.Type} {Resource.Account} {Resource.Originator}", typeof(int));
                dt.Columns.Add(Resource.PaymentType, typeof(string));
                dt.Columns.Add(Resource.CaptureDate, typeof(string));
                dt.Columns.Add(Resource.SettlementDate, typeof(string));
                dt.Columns.Add(Resource.ReturnReason, typeof(string));
                dt.Columns.Add(Resource.URLCEP, typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                var ConciliacionSTP = _STPService.GetConciliacion(CurrentUserId, STPService.STPTipoOrden.R, 0, OperationDate);

                ICollection<STPDatoVM> lista = new List<STPDatoVM>();

                foreach (var item in ConciliacionSTP.datos)
                {
                    var detail = new STPDatoVM(item);


                    dt.Rows.Add(
                        detail.idEF,
                        detail.claveRastreo,
                        detail.claveRastreoDevolucion,
                        detail.conceptoPago,
                        detail.cuentaBeneficiario,
                        detail.cuentaOrdenante,
                        detail.Prioridad,
                        detail.empresa,
                        detail.estado,
                        detail.fechaOperacion,
                        detail.institucionContraparte,
                        detail.institucionOperante,
                        detail.medioEntrega ,
                        detail.monto ,
                        detail.nombreBeneficiario,
                        detail.nombreOrdenante,
                        detail.nombreCep,
                        detail.rfcCep,
                        detail.sello,
                        detail.rfcCurpBeneficiario,
                        detail.referenciaNumerica,
                        detail.rfcCurpOrdenante,
                        detail.tipoCuentaBeneficiario,
                        detail.tipoCuentaOrdenante,
                        detail.tipoPago,
                        detail.tsCaptura,                        
                        detail.tsLiquidacion,
                        detail.causaDevolucion,
                        detail.urlCEP
                     );
                }

                string fileName = string.Format($"{Resource.Concilation}_STP_{OperationDate.ToString("yyyy_MM_dd")}");

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }
        public ActionResult ConektaPay()
        {
            return View();
        }
        public ActionResult TestComsiones()
        {
            _ConvenioComisionesService.ApplyCommissionAgreementMonthlyCharge();
            return View();
        }

        public ActionResult TestCirculoReport()
        {
            var Circulo = _IReportsCreditsService.ReportCirculoCreditoClients();
            return View(Circulo);
        }

        public ActionResult GetAllInvoices()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;
            ViewBag.Company = Utilities.GetEnumSelectList<ITNS.ERP.Services.Credit.Services.CreCompanyInvoice>(); ;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            var Invoices = _CreditInvoiceService.GetInvoices(DateStart, DateEnd);
            return View(Invoices);
        }

        [HttpPost]
        public ActionResult GetAllInvoices(DateTime? DateStart,DateTime? DateEnd, ITNS.ERP.Services.Credit.Services.CreCompanyInvoice? Company,string CreditoId)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Company = Utilities.GetEnumSelectList<ITNS.ERP.Services.Credit.Services.CreCompanyInvoice>(); 

            if (string.IsNullOrWhiteSpace(CreditoId))
                CreditoId = null;

            var Invoices = _CreditInvoiceService.GetInvoices(DateStart.Value, DateEnd.Value, Company, CreditoId);
            return View(Invoices);
        }

        public ActionResult GetPaymentComplement(string UUID)
        {
            var PaymentComplement = _CreditInvoiceService.GetPaymentComplement(UUID);
            return View(PaymentComplement);
        }

        #region Privates


        private DataTable GetData(string sql)
        {
            DataTable table = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString()))
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            catch { }
            return table;
        }

        private string ExportDatatableToHtml(DataTable dt, string tableId = "")
        {
            if (dt == null) return string.Empty;

            StringBuilder strHTMLBuilder = new StringBuilder();
            strHTMLBuilder.Append($"<table ${tableId}>");
            strHTMLBuilder.Append("<thead>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<th data-sortable=\"true\">");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</th>");
            }
            strHTMLBuilder.Append("</tr>");
            strHTMLBuilder.Append("</thead>");
            strHTMLBuilder.Append("<tbody>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            strHTMLBuilder.Append("</tbody>");
            //Close tags.
            strHTMLBuilder.Append("</table>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }
        
        private string ConnectionString()
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings["ERPConnection"].ConnectionString;
        }



        #endregion

        #endregion

    }

    #region TestClassPepe
    internal class DeviceInfo
    {
        public DateTime EnrollTime { get; set; }
        public string DeviceType { get; set; }
        public DateTime LastOffline { get; set; }
        public DateTime LastOnline { get; set; }
    }

    internal class ArticleInfo
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Marca { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
    }

    public class FormaPagoItem
    {
        public int Id { get; set; }
        public int SA_POSId_FK { get; set; }
        public decimal Amount { get; set; }
        public DateTime Created_Date { get; set; }
        public int Cat_RetailPaymentMethodId_FK { get; set; }
    }

    public class DatosCotizador
    {
        public int Credito { get; set; }
        public int Articulo { get; set; } = 0;
        public decimal Precio { get; set; } = 0;
        public decimal PagoAdicional { get; set; } = 0;
    }
    #endregion
    




}