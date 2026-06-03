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
using ITNS.ERP.Services.Credit.Services;
using Newtonsoft.Json;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DeviceCheckController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CrePagoAmortizacion> _CrePagoAmortizacionRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;

        private readonly IMultiCandadoService _MulticandadoService;
        private readonly ISMSMasivosService _SMSMasivosService;

        INotificationServices _notificationServices;

        public DeviceCheckController(
            IUnitOfWork unitOfWork,
            IEntityBaseRepository<CreCredito> CreCreditoRepository,
            IEntityBaseRepository<CreDispositivo> CreDispositivoRepository,
            IEntityBaseRepository<CrePagos> CrePagosRepository,
            IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository,
            IEntityBaseRepository<CrePagoAmortizacion> CrePagoAmortizacionRepository,
            INotificationServices notificationServices
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IMultiCandadoService MultiCandadoService
            ,ISMSMasivosService SMSMasivosService

        ) : base(unitOfWork)
        {
            _notificationServices = notificationServices;
            _CreCreditoRepository = CreCreditoRepository;
            _CrePagosRepository = CrePagosRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CrePagoAmortizacionRepository = CrePagoAmortizacionRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _MulticandadoService = MultiCandadoService;
            _SMSMasivosService = SMSMasivosService;
        }

        public ActionResult Index() {
            return View();
        }

        public ActionResult Endpoints() {
            ViewBag.Endpoint = "string.Empty";
            ViewBag.StatusCode = "string.Empty";
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> EndPoints(ActionParams ActionParams)
        {
            string result = string.Empty;

            try
            {

                ISafeUEMService safeUEMService;
                safeUEMService = new SafeUEMService();
                HttpResponseMessage response = null;

                switch (ActionParams.action)
                {
                    case "search":

                        //string DeviceType = GetDeviceType(ActionParams.imei);

                        //response = await safeUEMService.Search(ActionParams.imei);

                        CreDispositivo dispositivo = _CreDispositivoRepository.All.Where(a => a.IMEI1 == ActionParams.imei).FirstOrDefault();
                        if (dispositivo != null)
                        {
                            int CreditoId = ActionParams.CreditoId == 0 ? dispositivo.CreditoId_FK : ActionParams.CreditoId;
                           response = await _MulticandadoService.SearchForEnroll(ActionParams.imei, CreditoId, CurrentUserId, dispositivo.CandadoId_FK);
                        }

                        if (response != null)
                        {
                            SearchDeviceMessage message = new SearchDeviceMessage();
                            result = response.StatusCode.ToString() + " => ";
                            var content = await response.Content.ReadAsStringAsync();
                            switch (response.StatusCode)
                            {
                                case System.Net.HttpStatusCode.OK:
                                    break;
                                case System.Net.HttpStatusCode.NotFound:
                                    message = JsonConvert.DeserializeObject<SearchDeviceMessage>(content);
                                    break;
                                case System.Net.HttpStatusCode.BadRequest:
                                    message = JsonConvert.DeserializeObject<SearchDeviceMessage>(content);
                                    break;
                                default:
                                    break;
                            }
                            result += message.Message;
                        }



                        break;
                    case "lock":
                        response = await safeUEMService.OnlineLock(ActionParams.imei);
                        if (response != null)
                        {
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                result = "Bloqueo exitoso.";
                            }
                            else
                            {
                                result = "Bloqueo falló.";
                            }
                        }
                        break;
                    case "unlock":
                        response = await safeUEMService.OnlineUnLock(ActionParams.imei);
                        if (response != null)
                        {
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                result = "Desbloqueo exitoso.";
                            } else
                            {
                                result = "Desbloqueo falló.";
                            }
                        }
                        break;
                    case "unenroll":
                        response = await safeUEMService.Unenroll(ActionParams.imei);
                        if (response != null)
                        {
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                result = "Unenroll exitoso.";
                            } else
                            {
                                result = "Unenroll falló.";
                            }
                        }
                        break;
                    case "push":
                        var RequestMessageVM = new Services.Credit.ViewModels.SafeUEM.RequestMessageVM {
                            imei = ActionParams.imei,
                            param = ActionParams.message
                        };
                        response = await safeUEMService.Message(
                            new Services.Credit.ViewModels.SafeUEM.RequestMessageVM
                            {
                                imei = ActionParams.imei,
                                param = ActionParams.message
                            }
                        );
                        if (response != null)
                        {
                            result = await response.Content.ReadAsStringAsync();
                        }
                        break;
                    case "sms":
                        result = "Envío de mensaje falló";
                        try
                        {
                            if (_SMSMasivosService.SendCustomMessageSMS(ActionParams.imei, ActionParams.message, CurrentUserId, false))
                                result = "Mensaje enviado con éxito.";
                        }
                        catch { result = "Envío de mensaje falló"; }
                        break;
                }
            }
            catch { result = "Error en la comunicación con la API."; }

            return Json(result);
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

        public ActionResult ContratoEquipo()
        {

            int CreditoId = 35;
            ViewBag.Error = string.Empty;

            //var result = CreditPOSHelper.ContratoCreditoDispositivo(CreditoId, CurrentCompanyId, this, "ContratoEquipo");
            //var RutaArchivos = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCredito");
            //RutaArchivos = RutaArchivos.Replace("[CompanyId]", CurrentCompanyId.ToString());
            //RutaArchivos = RutaArchivos.Replace("[CreditId]", CreditoId.ToString());
            //Directory.CreateDirectory(Server.MapPath(RutaArchivos));
            //string fullPath = Server.MapPath(RutaArchivos + "/ContratoEquipo" + CreditoId.ToString("D8") + ".pdf");
            //CopyStream(result.PDFResult.GetPdfStream(), fullPath);


            //List<Attachment> _attachments = new List<Attachment>();
            //_attachments.Add(new Attachment(fullPath));

            //ViewBag.Error = _notificationServices.CreditSendContract("jose.hernandez@itns.com.mx", "Contrato " + CreditoId.ToString("D8") + " para adquisición de equipo", "Texto de prueba", _attachments);

            //ViewBag.Error =  SendEmailtoUsersWithAttachment("jose.hernandez@itns.com.mx", "Contrato", "Texto de prueba", _attachments);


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

        public class ActionParams
        {
            public string imei { get; set; }
            public string action { get; set; }
            public string message { get; set; }
            public int CreditoId { get; set; } = 0;
        }

        public class SearchDeviceMessage
        {
            public string Message { get; set; }
        }

        public string GetDeviceType(string imei)
        {
            return _Warehouse_LotItemRepository.FindBy(x => x.NoSerie.ToUpper().Contains(imei.ToUpper()) && !x.Finished && x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code == "TELEFONIA").Select(x => x.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name).FirstOrDefault();
        }

    }


}