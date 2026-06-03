using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Services.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Synchronizer.Notification.Entities;
using ITNS.ERP.Synchronizer.PosCredit.Entities;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.PosCredit
{
   public class Program
    {
        static void Main(string[] args)
        {
            Task<string> task = Login("Admin", "a1b2c3d4e5");
            //BoxCutGeneration();
            //BoxCutSinDeposito();
            //RecordatorioPago();
            //RevisionDeCredito();
        }

        #region Pos 
        public static void ResetPOS_NextFolioWarhouse()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                    {
                        List<Warehouse> items = e.Warehouse.Where(w => w.Active == true).ToList();
                        foreach (var item in items)
                        {
                            try
                            {
                                string NF = "1" + item.Code + DateTime.Now.ToString("yyMM") + "0001";
                                item.POS_NextFolio = Convert.ToDouble(NF);
                            }
                            catch { }
                        }
                    }

                    _context.SaveChanges();
                }
            }
            catch { }
        }

        public static void BoxCutGeneration()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                    {
                        string timeConf = e.CompanyConfigPOS.BC_Time1;
                        TimeSpan ConfTimer1 = new TimeSpan(Convert.ToInt32(timeConf) - 1, 0, 0);
                        TimeSpan ConfTimer2 = new TimeSpan(Convert.ToInt32(timeConf), 50, 0);

                        TimeSpan timeNow = DateTime.Now.TimeOfDay;
                        if (timeNow >= ConfTimer1 && timeNow <= ConfTimer2)
                        {
                            DateTime time = DateTime.Now.Date;
                            List<Warehouse> items = _context.Warehouse.Where(w => w.Cat_CompanyId_FK == e.Id && w.BranchType.Code == "2" && w.Active == true).ToList();
                            foreach (var item in items)
                            {
                                decimal P = 0, R = 0;
                                try
                                {
                                    #region Validacion y Alta de retiro 
                                    try
                                    {
                                        P = _context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                      && w.Cat_RetailPaymentMethodId_FK == 1
                                      && w.Created_Date >= time).Sum(s => s.Amount);
                                    }
                                    catch
                                    { }
                                    R = item.Withdrawal.Where(w => w.Created_Date >= time).Sum(s => s.Total);

                                    if (P != R)
                                    {

                                        var CurrentFolio = _context.Withdrawal.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                        && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;
                                        //(P - R)
                                        Withdrawal W = new Withdrawal();
                                        W.Folio = CurrentFolio + 1;
                                        W.Total = (P - R);
                                        W.Created_Date = DateTime.Now;
                                        W.Created_User = 1;
                                        W.WHS_WarehouseId_FK = item.Id;

                                        List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
                                        foreach (var b in _context.CurrencyBill.Where(w => w.Cat_CurrencyId_FK == 1))
                                        {
                                            WithdrawalBill WB = new WithdrawalBill();
                                            WB.Total = b.Code == "1" ? (P - R) : 0;
                                            WB.Cat_CurrencyBillId_FK = b.Id;
                                            WB.Created_Date = DateTime.Now;
                                            WB.Created_User = 1;
                                            W.WithdrawalBill.Add(WB);
                                        }
                                        _context.Withdrawal.Add(W);
                                    }

                                    #endregion

                                    #region Alta de Corte de Caja
                                    var CurrentFolioBoxCut = _context.BoxCut.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                    && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;

                                    BoxCut BC = new BoxCut();
                                    BC.Complet = true;
                                    BC.Status = StatusBoxCut.Automatico;
                                    BC.Created_Date = DateTime.Now;
                                    BC.Created_User = 1;
                                    BC.Folio = CurrentFolioBoxCut + 1;
                                    BC.WHS_WarehouseId_FK = item.Id;
                                    BC.Difference = 0;

                                    foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                    {
                                        BoxCutItem BCI = new BoxCutItem();

                                        if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                               && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                               && w.Created_Date >= time))
                                            if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                && w.SA_POS.BoxCutPOS.Count() == 0
                                                && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id))
                                            {
                                                BCI.TotalSystem = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                 && w.SA_POS.BoxCutPOS.Count() == 0
                                                 && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.AmountMXN);
                                                BCI.Total = BCI.TotalSystem;
                                            }
                                            else
                                            {
                                                BCI.TotalSystem = 0;
                                                BCI.Total = 0;
                                            }


                                        BCI.Created_Date = DateTime.Now;
                                        BCI.Created_User = 1;
                                        BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                        BCI.ExchangeRate = b.Currency.ExchangeRate;
                                        BC.BoxCutItem.Add(BCI);
                                    }

                                    #endregion Alta de Corte de Caja
                                    foreach (var w in _context.Warehouse.Single(s => s.Id == item.Id).Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0))
                                    {
                                        BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                                        BCW.POS_WithdrawalId_FK = w.Id;
                                        BC.BoxCutWithdrawal.Add(BCW);
                                    }

                                    foreach (var b in _context.SA_POS.Where(w => w.Cat_BranchOfficeId_FK == item.Id
                                      && w.BoxCutPOS.Count() == 0
                                      && w.Created_Date >= time))
                                    {
                                        BoxCutPOS BCI = new BoxCutPOS();
                                        BCI.SA_POSId_FK = b.Id;
                                        BC.BoxCutPOS.Add(BCI);
                                    }

                                    _context.BoxCut.Add(BC);

                                }
                                catch (Exception es)
                                { }
                            }
                        }
                    }
                    _context.SaveChanges();
                }
            }
            catch (Exception e) { }
        }

        public static void BoxCutSinDeposito()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                    {
                        string timeConf = e.CompanyConfigPOS.BC_Time2;
                        TimeSpan ConfTimer1 = new TimeSpan(Convert.ToInt32(timeConf) - 1, 0, 0);
                        TimeSpan ConfTimer2 = new TimeSpan(Convert.ToInt32(timeConf), 50, 0);

                        TimeSpan timeNow = DateTime.Now.TimeOfDay;
                        if (timeNow >= ConfTimer1 && timeNow <= ConfTimer2)
                        {

                            List<int> Id = new List<int>();

                            foreach (var bc in _context.BoxCut.Where(w => w.Warehouse.Cat_CompanyId_FK == e.Id && (w.Status == StatusBoxCut.Automatico ||
                            w.Status == StatusBoxCut.Incompleto) && w.BoxCutItem.Sum(s => s.TotalSystem) != 0))
                            {
                                bc.Status = StatusBoxCut.SinDeposito;
                                bc.Modified_Date = DateTime.Now;
                                bc.Modified_User = 1;
                                Id.Add(bc.Id);
                            }
                            foreach (var bc in _context.Plaza.Where(w => w.Cat_CompanyId_FK == e.Id && w.Active == true))
                            {
                                Id = new List<int>();
                                Id.AddRange(_context.BoxCut.Where(w => (w.Status == StatusBoxCut.SinDeposito && w.Warehouse.Cat_PlazaId_FK == bc.Id)).Select(s => s.Id));
                                //_NotificationServices.BoxCutSinDeposito(Id);
                            }
                        }
                    }
                    _context.SaveChanges();
                }
            }
            catch (Exception e)
            { }
        }

        #endregion

        #region Pos Credito 
        public static async Task RecordatorioPago()
        {
            using (ERPContext _context = new ERPContext())
            {
                var Creditos = _context.CreCredito.Where(w =>
                 w.Estatus == Model.EstatusCredito.ActivoRetraso || w.Estatus == Model.EstatusCredito.ActivoEnTiempo
                 ).ToList();

                var listaNotificaciones = _context.Cre_Notificaciones.Where(x => x.Active).ToList();
                IMultiCandadoService multiCandadoService = new MultiCandadoService();

                foreach (var c in Creditos)
                {
                    try
                    {
                        
                        ICreditInfoService creditInfoService = new CreditInfoService();
                        decimal montoPagarSemana = c.Amortizaciones.FirstOrDefault().MontoTotal;
                        decimal montoPendienteTotalAPagar = creditInfoService.MontoPendientePago(c.Id);
                        
                        CreAmortizacion fechaMasAntiguaAmortizacion = c.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                        if (fechaMasAntiguaAmortizacion != null)
                        {
                            int diasVencidos = (DateTime.Now.Date - fechaMasAntiguaAmortizacion.FechaVencim.Date).Days;
                            var clienteCredito = c.Cliente;
                            string clabe = c.stpClabe ?? string.Empty;

                            var notificacion = listaNotificaciones.FirstOrDefault(x => x.DiasVencidos == diasVencidos);
                            if (notificacion != null)
                            {

                                IOXXOPayService oXXOPayService = new OXXOPayService();
                                var response = oXXOPayService.GetReferenceOXXO(_context, c.Id,1);
                                string referenciaPago = string.Empty;

                                if (response.Success)
                                {
                                    referenciaPago = response.Value.Referencia;
                                }

                                string numeroCreditoFormateado = c.Id.ToString("D8");

                                if (notificacion.Email && !string.IsNullOrWhiteSpace(clienteCredito.Email))
                                {
                                    string templateEmail = notificacion.TemplateEmail;
                                    ProcesoPagoNotificacion pagoNotificacion = new ProcesoPagoNotificacion();
                                    pagoNotificacion.NumeroCredito = numeroCreditoFormateado;
                                    pagoNotificacion.Nombre = clienteCredito.Nombre;
                                    pagoNotificacion.Cantidad = montoPendienteTotalAPagar.ToString("c2");
                                    pagoNotificacion.Clabe = clabe;
                                    pagoNotificacion.Referencia = referenciaPago;

                                    Notification _Notification = new Notification();
                                    _Notification.SendMailProcesoPago(pagoNotificacion, templateEmail, "Citycell te informa", c.Cliente.Email);
                                }
                                if (notificacion.Push && !string.IsNullOrWhiteSpace(clienteCredito.Telefono))
                                {
                                    string templatePush = notificacion.TemplatePush;
                                    templatePush = templatePush.Replace("[NumeroCredito]", numeroCreditoFormateado);
                                    templatePush = templatePush.Replace("[Nombre]", clienteCredito.Nombre);
                                    templatePush = templatePush.Replace("[Cantidad]", montoPendienteTotalAPagar.ToString("c2"));
                                    templatePush = templatePush.Replace("[Clabe]", clabe);
                                    templatePush = templatePush.Replace("[Referencia]", referenciaPago);

                                    string imei = creditInfoService.IMEIByCredit(c.Id);
                                    EnviarPushDispositivo(multiCandadoService, c.Id, templatePush, imei);
                                }
                                if (notificacion.SMS && !string.IsNullOrWhiteSpace(clienteCredito.Telefono))
                                {
                                    string templateSms = notificacion.TemplateSMS;
                                    templateSms = templateSms.Replace("[NumeroCredito]", numeroCreditoFormateado);
                                    templateSms = templateSms.Replace("[Nombre]", clienteCredito.Nombre);
                                    templateSms = templateSms.Replace("[Cantidad]", montoPendienteTotalAPagar.ToString("c2"));
                                    templateSms = templateSms.Replace("[Clabe]", clabe);
                                    templateSms = templateSms.Replace("[Referencia]", referenciaPago);

                                    ISMSMasivosService sMSMasivosService = new SMSMasivosService();
                                    sMSMasivosService.SendCustomMessageSMS(_context,clienteCredito.Telefono, templateSms, 1, false);
                                }
                                if (notificacion.WhatsApp && !string.IsNullOrWhiteSpace(clienteCredito.Telefono))
                                {
                                    string templateWhatsApp = notificacion.TemplateWhatsApp;
                                    templateWhatsApp = templateWhatsApp.Replace("[NumeroCredito]", numeroCreditoFormateado);
                                    templateWhatsApp = templateWhatsApp.Replace("[Nombre]", clienteCredito.Nombre);
                                    templateWhatsApp = templateWhatsApp.Replace("[Cantidad]", montoPendienteTotalAPagar.ToString("c2"));
                                    templateWhatsApp = templateWhatsApp.Replace("[Clabe]", clabe);
                                    templateWhatsApp = templateWhatsApp.Replace("[Referencia]", referenciaPago);

                                    IBirdService birdService = new BirdService();
                                    birdService.SendMessageCustomInform(_context,clienteCredito.Telefono, templateWhatsApp, 1);
                                }
                            }
                        }
                    } catch { continue; }

                }

            }
        }

        public static void RevisionDeCredito()
        {
            using (ERPContext _context = new ERPContext())
            {
                try
                {
                    ICreditInfoService creditInfoService = new CreditInfoService();
                    IMultiCandadoService multiCandadoService = new MultiCandadoService();
                    foreach (var cre in _context.CreCredito.Where(w => w.Estatus == EstatusCredito.PreAutorizado && w.FehaVigenciaPre <= DateTime.Now).ToList())
                    {
                        cre.Estatus = EstatusCredito.Caducado;
                        cre.Activo = false;
                    }
                    _context.SaveChanges();

                    foreach (var cre in _context.CreCredito.Where(w => w.Estatus == EstatusCredito.ActivoEnTiempo
                    || w.Estatus == EstatusCredito.ActivoRetraso).ToList())
                    {
                        try
                        {
                            string imei = creditInfoService.IMEIByCredit(cre.Id);
                            CreDispositivo creDispositivo = GetCreDispositivo(_context, imei, cre.Id);
                            if (esFraude(cre.Id, cre.Producto.DiasFraude))
                            {
                                if (creDispositivo != null)
                                {
                                    if (creDispositivo.Estatus != EstatusDispositivo.BloqueadoAdmin)
                                    {
                                        creDispositivo.Estatus = EstatusDispositivo.Bloqueado;
                                    }
                                }
                                IngesoPersonaBuroInterno(TipoBloqueoPersona.Administrativo, cre.ClienteId_FK, "Motor: El credito " + cre.Id.ToString("D8") + " esta en estatus de fraude");
                                IngesaCelBuroInterno(TipoBloqueoCelular.Administrativo, cre.Cliente.Telefono, "Motor: El credito " + cre.Id.ToString("D8") + " esta estatus de fraude", imei);
                                cre.Estatus = EstatusCredito.TerminadoFraude;
                                cre.Activo = false;
                                BloquearDispositivo(multiCandadoService, cre.Id, imei);
                            }
                            else if (esPagoVencido(cre.Id))
                            {
                                if (creDispositivo != null)
                                {
                                    if (creDispositivo.Estatus != EstatusDispositivo.BloqueadoAdmin)
                                    {
                                        creDispositivo.Estatus = EstatusDispositivo.Bloqueado;
                                    }
                                }
                                IngesoPersonaBuroInterno(TipoBloqueoPersona.Automatico, cre.ClienteId_FK, "Motor: El credito " + cre.Id.ToString("D8") + " esta con pago retrasado");
                                IngesaCelBuroInterno(TipoBloqueoCelular.Automatico, cre.Cliente.Telefono, "Motor: El credito " + cre.Id.ToString("D8") + " esta con pago retrasado", imei);
                                cre.Estatus = EstatusCredito.ActivoRetraso;
                                IngresaLogEstatusCredito(_context, cre, "Motor: Credito Activo en retraso");
                                BloquearDispositivo(multiCandadoService, cre.Id, imei);
                            }
                            else
                            {
                                /*Aquí entran los créditos que están a tiempo con sus pagos*/
                                if (cre.Estatus == EstatusCredito.ActivoRetraso || cre.Estatus == EstatusCredito.ActivoEnTiempo)
                                {

                                    if (cre.Estatus == EstatusCredito.ActivoRetraso)
                                    {
                                        cre.Estatus = EstatusCredito.ActivoEnTiempo;
                                    }

                                    if (creDispositivo != null)
                                    {
                                        if (creDispositivo.Estatus != EstatusDispositivo.BloqueadoAdmin)
                                        {
                                            creDispositivo.Estatus = EstatusDispositivo.Activo;
                                        }
                                    }

                                    liberaPersonaBuróInterno(TipoBloqueoPersona.Automatico, cre.Cliente.Id, "Motor: El credito " + cre.Id.ToString("D8") + " es liberado sin atraso");
                                    liberaCelBuroInterno(TipoBloqueoCelular.Automatico, cre.Cliente.Telefono, "Motor: El credito " + cre.Id.ToString("D8") + " es liberado sin atraso");

                                    if (creDispositivo != null)
                                    {
                                        if (creDispositivo.Estatus == EstatusDispositivo.Activo)
                                        {
                                            DesbloquearDispositivo(multiCandadoService, cre.Id, imei);
                                        }
                                        else if (creDispositivo.Estatus == EstatusDispositivo.Bloqueado
                                               || creDispositivo.Estatus == EstatusDispositivo.BloqueadoAdmin
                                               || creDispositivo.Estatus == EstatusDispositivo.EnBuro)
                                        {
                                            BloquearDispositivo(multiCandadoService, cre.Id, imei);
                                        }
                                    }

                                }
                            }
                        } catch(Exception ex) { continue; }
                        _context.SaveChanges();
                    }
                    
                }
                catch { }
            }
        }

        #region FuncionesRevisionCredito 
        public static void IngesaCelBuroInterno(TipoBloqueoCelular tipoIngreso, string NumCelular, string causa, string IMEI = "")
        {

            using (ERPContext _context = new ERPContext())
            {

                if (!string.IsNullOrEmpty(IMEI))
                {

                    //  ¿El celular está actualmente en buró? 
                    CreBuroInternoCelular cel = _context.CreBuroInternoCelular.Where(a => a.IMEI1 == IMEI).OrderByDescending(a => a.Created_Date).FirstOrDefault();

                    // El celular no está en el buró
                    if (cel == null)
                    {
                        //  Buscar el dispositivo
                        var dispositivo = _context.CreDispositivo.Where(a => a.IMEI1 == IMEI).FirstOrDefault();
                        if (dispositivo != null)
                        {
                            // Ingresar dispositivo
                            _IngresarDispositivo(dispositivo,tipoIngreso,causa, _context, NumCelular);
                        }
                    }
                    else
                    {
                        if (tipoIngreso == TipoBloqueoCelular.Administrativo)
                        {
                            // Si el celular está en buró con bloqueo Administrativo no hacer nada
                            if (cel.EstatusBuro == TipoEstatusBuroCelular.EnBuro && cel.TipoBloqueo == TipoBloqueoCelular.Administrativo)
                            {
                                //
                            }
                            else
                            {
                                // Si el celular está liberado de bloqueo Administrativo
                                if (cel.EstatusBuro == TipoEstatusBuroCelular.Liberado && cel.TipoBloqueo == TipoBloqueoCelular.Administrativo)
                                {
                                    //  Buscar el dispositivo
                                    var dispositivo = _context.CreDispositivo.Where(a => a.IMEI1 == IMEI).FirstOrDefault();
                                    if (dispositivo != null)
                                    {
                                        // Ingresar dispositivo
                                        _IngresarDispositivo(dispositivo, tipoIngreso, causa, _context, NumCelular);
                                    }
                                } else
                                {
                                    // Si el celular está en buró con bloqueo Aumtomático
                                    if (cel.EstatusBuro == TipoEstatusBuroCelular.EnBuro && cel.TipoBloqueo == TipoBloqueoCelular.Automatico)
                                    {
                                        //  Buscar el dispositivo
                                        var dispositivo = _context.CreDispositivo.Where(a => a.IMEI1 == IMEI).FirstOrDefault();
                                        if (dispositivo != null)
                                        {
                                            // Liberar el celular para cerrar el ciclo previo y despúes ingresarlo con bloqueo Administrativo
                                            cel.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                                            cel.ComentarioLiberacion = "Salida para ingresar a Bloqueo Administrativo";
                                            cel.Modified_Date = DateTime.Now;
                                            cel.Modified_User = 1;
                                            _context.SaveChanges();
                                            // Ingresar dispositivo
                                            _IngresarDispositivo(dispositivo, tipoIngreso, causa, _context, NumCelular);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Si el celular está liberado en buró 
                            if (cel.EstatusBuro == TipoEstatusBuroCelular.Liberado)
                            {
                                var dispositivo = _context.CreDispositivo.Where(a => a.IMEI1 == IMEI).FirstOrDefault();
                                if (dispositivo != null)
                                {
                                    // Ingresar dispositivo
                                    _IngresarDispositivo(dispositivo, tipoIngreso, causa, _context, NumCelular);
                                }
                            }
                        }

                    }
                } else
                {
                    if (_context.CreBuroInternoCelular.Any(a => a.NumCelular == NumCelular && a.EstatusBuro == TipoEstatusBuroCelular.EnBuro))
                    {
                        if (tipoIngreso == TipoBloqueoCelular.Administrativo && _context.CreBuroInternoCelular.Any(a => a.NumCelular == NumCelular && a.TipoBloqueo == TipoBloqueoCelular.Automatico))
                        {
                            var BuroCel = _context.CreBuroInternoCelular.Single(a => a.NumCelular == NumCelular
                        && a.EstatusBuro == TipoEstatusBuroCelular.EnBuro
                        && a.TipoBloqueo == TipoBloqueoCelular.Automatico);

                            // Liberar el celular para cerrar el ciclo previo y despúes ingresarlo con bloqueo Administrativo
                            BuroCel.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                            BuroCel.ComentarioLiberacion = "Salida para ingresar a Bloqueo Administrativo";
                            BuroCel.Modified_Date = DateTime.Now;
                            BuroCel.Modified_User = 1;
                            _context.SaveChanges();

                            // Ingresar número celular
                            CreBuroInternoCelular celular = new CreBuroInternoCelular();
                            var cliente = _context.CreCliente.Single(a => a.Telefono == NumCelular);
                            celular.NumCelular = NumCelular;
                            celular.ComentarioIngreso = causa;
                            celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                            celular.TipoBloqueo = tipoIngreso;
                            celular.IMEI1 = ""; //form["IMEI1"].ToString();
                            celular.IMEI2 = ""; //form["IMEI2"].ToString();
                            celular.Marca = ""; //form["Marca"].ToString();
                            celular.Modelo = ""; // form["Modelo"].ToString();
                            celular.Tipo = ""; // form["TipoCelular"].ToString();
                            celular.ClienteId_FK = cliente.Id;
                            celular.Cliente = cliente;
                            celular.Ingreso = DateTime.Now;
                            celular.UserIngreso = 1;
                            celular.Created_Date = DateTime.Now;
                            celular.Created_User = 1;
                            _context.CreBuroInternoCelular.Add(celular);
                            _context.SaveChanges();

                        }
                    }
                    else
                    {
                        CreBuroInternoCelular celular = new CreBuroInternoCelular();
                        var cliente = _context.CreCliente.Single(a => a.Telefono == NumCelular);
                        celular.NumCelular = NumCelular;
                        celular.ComentarioIngreso = causa;
                        celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                        celular.TipoBloqueo = tipoIngreso;
                        celular.IMEI1 = ""; //form["IMEI1"].ToString();
                        celular.IMEI2 = ""; //form["IMEI2"].ToString();
                        celular.Marca = ""; //form["Marca"].ToString();
                        celular.Modelo = ""; // form["Modelo"].ToString();
                        celular.Tipo = ""; // form["TipoCelular"].ToString();
                        celular.ClienteId_FK = cliente.Id;
                        celular.Cliente = cliente;
                        celular.Ingreso = DateTime.Now;
                        celular.UserIngreso = 1;
                        celular.Created_Date = DateTime.Now;
                        celular.Created_User = 1;
                        _context.CreBuroInternoCelular.Add(celular);

                        _context.SaveChanges();
                    }
                }
            }
        }

        public static void liberaCelBuroInterno(TipoBloqueoCelular tipoIngreso, string NumCelular, string causa)
        {
            using (ERPContext _context = new ERPContext())
            {
                bool Liberar = false;
                var B = _context.CreBuroInternoCelular.FirstOrDefault(s => s.NumCelular == NumCelular && s.EstatusBuro == TipoEstatusBuroCelular.EnBuro);

                if (B != null)
                {
                    if (tipoIngreso == TipoBloqueoCelular.Administrativo)
                    {
                        Liberar = true;
                    }
                    else if (tipoIngreso == TipoBloqueoCelular.Automatico && B.TipoBloqueo == TipoBloqueoCelular.Automatico)
                    {
                        Liberar = true;
                    }
                }

                if (Liberar)
                {
                    B.UserLiberacion = 1;
                    B.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                    B.ComentarioLiberacion = causa;
                    B.Liberacion = DateTime.Now;
                }

                _context.SaveChanges();
            }

        }

        public static void IngesoPersonaBuroInterno(TipoBloqueoPersona tipoIngreso, int IdCliente, string causa)
        {

            using (ERPContext _context = new ERPContext())
            {

                if (_context.CreBuroInternoPersona.Any(a => a.ClienteId_FK == IdCliente
                && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro))
                {
                    if (tipoIngreso == TipoBloqueoPersona.Administrativo)
                    {
                        var BuroCel = _context.CreBuroInternoPersona.Where(a => a.ClienteId_FK == IdCliente
                    && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro
                    ).FirstOrDefault();
                        if (BuroCel!=null) {

                            if (BuroCel.TipoBloqueo == TipoBloqueoPersona.Administrativo)
                            {

                            }
                            else
                            {
                                BuroCel.UserLiberacion = 1;
                                BuroCel.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                                BuroCel.ComentarioLiberacion = "Liberacion para permitir entrada a bloqueo Administrativo";
                                BuroCel.Liberacion = DateTime.Now;
                                BuroCel.Modified_Date = DateTime.Now;
                                BuroCel.Modified_User = 1;
                                _context.SaveChanges();

                                CreBuroInternoPersona celular = new CreBuroInternoPersona();
                                var cliente = _context.CreCliente.Single(a => a.Id == IdCliente);

                                celular.ComentarioIngreso = causa;
                                celular.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                                celular.TipoBloqueo = tipoIngreso;
                                celular.ClienteId_FK = cliente.Id;
                                celular.Cliente = cliente;
                                celular.Ingreso = DateTime.Now;
                                celular.UserIngreso = 1;
                                celular.Created_Date = DateTime.Now;
                                celular.Created_User = 1;
                                _context.CreBuroInternoPersona.Add(celular);


                            }

                        };
                    }
                }
                else
                {
                    CreBuroInternoPersona celular = new CreBuroInternoPersona();
                    var cliente = _context.CreCliente.Single(a => a.Id == IdCliente);

                    celular.ComentarioIngreso = causa;
                    celular.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                    celular.TipoBloqueo = tipoIngreso;
                    celular.ClienteId_FK = cliente.Id;
                    celular.Cliente = cliente;
                    celular.Ingreso = DateTime.Now;
                    celular.UserIngreso = 1;
                    celular.Created_Date = DateTime.Now;
                    celular.Created_User = 1;
                    _context.CreBuroInternoPersona.Add(celular);
                }

                _context.SaveChanges();
            }

        }

        public static void liberaPersonaBuróInterno(TipoBloqueoPersona tipoIngreso, int IdCliente, string causa)
        {
            using (ERPContext _context = new ERPContext())
            {
                bool Liberar = false;
                var B = _context.CreBuroInternoPersona.FirstOrDefault(s => s.ClienteId_FK == IdCliente && s.EstatusBuro == TipoEstatusBuroPersona.EnBuro);

                if (B != null)
                {
                    if (tipoIngreso == TipoBloqueoPersona.Administrativo)
                    {
                        Liberar = true;
                    }
                    else if (tipoIngreso == TipoBloqueoPersona.Automatico && B.TipoBloqueo == TipoBloqueoPersona.Automatico)
                    {
                        Liberar = true;
                    }
                }

                if (Liberar)
                {
                    B.UserLiberacion = 1;
                    B.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                    B.ComentarioLiberacion = causa;
                    B.Liberacion = DateTime.Now;
                }

                _context.SaveChanges();
            }

        }

        public static bool esFraude(int idCredito, int DiasFraude)
        {
            using (ERPContext _context = new ERPContext())
            {
                var Credito = _context.CreCredito.Single(s => s.Id == idCredito);
                DateTime AmortizacionFecha = Credito.Amortizaciones.Where(w => w.Activo).Min(s => s.FechaVencim).AddDays(DiasFraude);
                if (AmortizacionFecha.Date < DateTime.Now.Date)
                    return true;
                else
                    return false;

            }
        }
        public static bool esPagoVencido(int idCredito)
        {
            using (ERPContext _context = new ERPContext())
            {
                var Credito = _context.CreCredito.Single(s => s.Id == idCredito);
                DateTime AmortizacionFecha = Credito.Amortizaciones.Where(w => w.Activo).Min(s => s.FechaVencim);
                if (AmortizacionFecha.Date < DateTime.Now.Date)
                    return true;
                else
                    return false;

            }
        }
        #endregion

        private static void _IngresarDispositivo(CreDispositivo dispositivo, TipoBloqueoCelular tipoIngreso, string causa, ERPContext _context,string numCelular="")
        {
            CreBuroInternoCelular celular = new CreBuroInternoCelular();
            celular.NumCelular = numCelular;
            celular.ComentarioIngreso = causa;
            celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
            celular.TipoBloqueo = tipoIngreso;
            celular.IMEI1 = dispositivo.IMEI1;
            celular.IMEI2 = "";
            celular.Marca = dispositivo.CelMarca;
            celular.Modelo = dispositivo.CelModelo;
            celular.Tipo = dispositivo.TipoCel.ToString();
            celular.ClienteId_FK = dispositivo.Credito.ClienteId_FK;
            celular.Ingreso = DateTime.Now;
            celular.UserIngreso = 1;
            celular.Created_Date = DateTime.Now;
            celular.Created_User = 1;
            _context.CreBuroInternoCelular.Add(celular);

            _context.SaveChanges();

        }


        private static void BloquearDispositivo(IMultiCandadoService multiCandadoService, int creditoId, string IMEI = "")
        {
            if (!string.IsNullOrEmpty(IMEI))
            {
                using (ERPContext _context = new ERPContext())
                {
                    multiCandadoService.Lock(_context, IMEI, creditoId);
                }
            }
        }

        private static void DesbloquearDispositivo(IMultiCandadoService multiCandadoService, int creditoId, string IMEI = "")
        {
            if (!string.IsNullOrEmpty(IMEI))
            {
                using (ERPContext _context = new ERPContext())
                {
                    multiCandadoService.Unlock(_context, IMEI, creditoId);
                }
            }
        }

        private static void EnviarPushDispositivo(IMultiCandadoService multiCandadoService, int creditoId, string mensaje, string IMEI = "")
        {
            if (!string.IsNullOrEmpty(IMEI))
            {
                using (ERPContext _context = new ERPContext())
                {
                    multiCandadoService.Message(_context, IMEI, creditoId, mensaje);
                }
            }
        }

        private static CreDispositivo GetCreDispositivo(ERPContext _context, string imei, int idCredito)
        {
            return _context.CreDispositivo.Where(x=>x.CreditoId_FK == idCredito
                                                      && x.IMEI1.Trim().Contains(imei.Trim()))
                .OrderByDescending(x => x.Created_Date).FirstOrDefault();
        }

        private static void IngresaLogEstatusCredito(ERPContext _context, CreCredito creCredito, string info)
        {
            try
            {
                var fechaVencimiento = creCredito.Amortizaciones.Where(w => w.Activo).Min(s => s.FechaVencim);
                var estatusCreditoLog = _context.Cre_EstatusCreditoLog.FirstOrDefault(x => x.Cre_CreditoId_FK == creCredito.Id && System.Data.Entity.DbFunctions.TruncateTime(x.FechaVencim) == System.Data.Entity.DbFunctions.TruncateTime(fechaVencimiento));
                if (estatusCreditoLog == null)
                {
                    _context.Cre_EstatusCreditoLog.Add(new CreEstatusCreditoLog()
                    {
                        Cre_CreditoId_FK = creCredito.Id,
                        EstatusCredito = (int)creCredito.Estatus,
                        FechaVencim = fechaVencimiento,
                        Info = info,
                        Created_Date = DateTime.Now,
                        Created_User = 1
                    });
                }
            }
            catch (Exception) { }
        }



        #region ConciliacionSTP
        public static void AddConciliacionSTP()
        {
            using (ERPContext _context = new ERPContext())
            {
                ISTPService _STPService = new STPService();
               _STPService.AddHistoricoConciliacion(_context, 1);
            }
        }

        #endregion

        #region MoonFlowProcessCreditos
        public static void SendCreditosandAmortizacionesMoonFlow()
        {
            using (ERPContext _context = new ERPContext())
            {
                IMoonFlowService _MoonFLowService = new MoonFlowService();
                _MoonFLowService.ProccessMoonFlowCreditos(_context);
            }
        }
        #endregion

        #region Auditoria
        public static void SendExcelAuditoria()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    IExecuteScrptSQLService _ExecuteScriptSQL = new ExecuteScrptSQLService();
                    var DataTable = _ExecuteScriptSQL.ProcessExecuteCreScrptSQL(_context);

                    if (DataTable == null)
                        return;

                    var excelFileName = string.Format("AuditoriaResultados_{0}.xlsx", DateTime.Now.ToString("yyyyMMdd"));
                    var fileBytes = Utilities.DataTableToExcel(DataTable, excelFileName, true);

                    using (var stream = new MemoryStream(fileBytes))
                    {
                        var attachment = new Attachment(stream, excelFileName);

                        Notification _Notification = new Notification();

                        var SendEmailsAuditoria = _context.CreParametros.FirstOrDefault(x => x.Nombre == "SendEmailsAuditoria" && x.Categoria == "EmailAuditoria").Valor;
                        if (SendEmailsAuditoria == null)
                            return;

                        List<string> to = new List<string>();

                        if (!string.IsNullOrEmpty(SendEmailsAuditoria))
                        {
                            to = SendEmailsAuditoria.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                            .Select(x => x.Trim())
                                                            .ToList();
                        }
                        var Email = _Notification.SendEmailtoUsersWithAttachment(to, "Resultados de Auditoría", "Adjunto Excel Credito-Auditoría", new List<Attachment> { attachment }, to);
                    }
                }

            }
            catch (Exception){ }
        }
        #endregion

        #region Comisiones
        //public static void SendExcelReconcileCommissionsByDay()
        //{
        //    try
        //    {
        //        using (ERPContext _context = new ERPContext())
        //        {
        //            ICreditDataTableService _CreditDataTableService = new CreditDataTableService(null, null, null);
        //            var DataTables = _CreditDataTableService.GetDataTableReconcileCommissionsByDay(_context);

        //            if (DataTables == null)
        //                return;

        //            var excelFileName = string.Format("Comisión_Diaria_{0}.xlsx", DateTime.Now.ToString("yyyyMMdd"));

        //            foreach (var item in DataTables)
        //            {
        //                var fileBytes = Utilities.DataTableToExcel(item.DataTable, Resource.Commissions, true,
        //                    Resource.DailyCommissionList, DateTime.Now.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("es-MX")), item.LogoPath,item.Info,13, "#92D050");

        //                using (var stream = new MemoryStream(fileBytes))
        //                {
        //                    var attachment = new Attachment(stream, excelFileName);

        //                    Notification _Notification = new Notification();

        //                    var CC_Comisiones = _context.CreParametros.FirstOrDefault(x => x.Nombre == "CC_Comisiones" && x.Categoria == "ParametrosGenerales").Valor;
        //                    if (CC_Comisiones == null)
        //                        return;

        //                    List<string> to = new List<string>();
        //                    List<string> CC = new List<string>();

        //                    to.Add(item.Email);

        //                    if (!string.IsNullOrEmpty(CC_Comisiones))
        //                    {
        //                        CC = CC_Comisiones.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                                                        .Select(x => x.Trim())
        //                                                        .ToList();
        //                    }
        //                    var Email = _Notification.SendEmailtoUsersWithAttachment(to, $"Lista Comisión Diaria {DateTime.Now.ToString("dd/MM/yyyy")}", "Se adjunta Excel Comisión - Diaria", new List<Attachment> { attachment }, CC);
        //                }

        //            }

        //        }

        //    }
        //    catch (Exception) { }
        //}
        //public static void SendExcelReconcileCommissionsByMonthly()
        //{
        //    try
        //    {
        //        using (ERPContext _context = new ERPContext())
        //        {
        //            ICreditDataTableService _CreditDataTableService = new CreditDataTableService(null,null,null);
        //            var DataTables = _CreditDataTableService.GetDataTableReconcileCommissionsByMonthly(_context);

        //            if (DataTables == null)
        //                return;

        //            var excelFileName = string.Format("Comisión_EstadoCuenta_{0}.xlsx", DateTime.Now.ToString("yyyyMMdd"));

        //            foreach (var item in DataTables)
        //            {
        //                var fileBytes = Utilities.DataTableToExcel(item.DataTable, Resource.AccountState, true, 
        //                    $"{Resource.AccountState} - {item.Name}", DateTime.Now.AddMonths(-1).ToString("MMMM/yyyy", CultureInfo.GetCultureInfo("es-MX")), item.LogoPath, item.Info, 13, "#92D050");

        //                using (var stream = new MemoryStream(fileBytes))
        //                {
        //                    var attachment = new Attachment(stream, excelFileName);

        //                    Notification _Notification = new Notification();

        //                    var CC_Comisiones = _context.CreParametros.FirstOrDefault(x => x.Nombre == "CC_Comisiones" && x.Categoria == "ParametrosGenerales").Valor;
        //                    if (CC_Comisiones == null)
        //                        return;

        //                    List<string> to = new List<string>();
        //                    List<string> CC = new List<string>();

        //                    to.Add(item.Email);

        //                    if (!string.IsNullOrEmpty(CC_Comisiones))
        //                    {
        //                        CC = CC_Comisiones.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                                                        .Select(x => x.Trim())
        //                                                        .ToList();
        //                    }
        //                    var Email = _Notification.SendEmailtoUsersWithAttachment(to, $"{Resource.AccountState} {DateTime.Now.ToString("dd/MM/yyyy")}", $"Se adjunta Excel Comisión - {Resource.AccountState}", new List<Attachment> { attachment }, CC);
        //                }

        //            }

        //        }

        //    }
        //    catch (Exception) { }
        //}

        #endregion


        #endregion

        public static async Task<string> Login(string Username, string Password)
        {
            try
            {
                var Client = new RestClient(ConfigurationManager.AppSettings["API_URL"]);
                string API_URL = ConfigurationManager.AppSettings["API_URL"] + "/api/login";

                var request = new RestRequest(API_URL);
                request.AddJsonBody(new { Username = Username, Password = Password });
                var response = await Client.ExecuteTaskAsync(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    return response.Content;
                else
                    return response.ErrorMessage;
            }
            catch
            {
                return "";
            }
        }
    }
}
