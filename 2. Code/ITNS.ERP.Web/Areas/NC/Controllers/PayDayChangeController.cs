using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{
    public class PayDayChangeController : BaseController
    {
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        public readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        public readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        public readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        public PayDayChangeController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _CreParametrosRepository = CreParametrosRepository;
        }

        // GET: NC/PayDayChange
        public ActionResult Index(string Id)
        {
            ViewBag.Error = string.Empty;
            ViewBag.IMEI = string.Empty;
            ViewBag.CreditoId = Id;
            ViewBag.CreditoConIMEI = false;
            ViewBag.Motivo = string.Empty;
            ViewBag.Cliente = string.Empty;
            ViewBag.FechaSigPago = string.Empty;
            ViewBag.DiasSemana = new List<DiaVM>();
            return View();
        }
        [HttpPost]
        public ActionResult Index(DatosConsulta data)
        {
            CreCreditoVM vm = null;
            ViewBag.IMEI = data.IMEI;
            ViewBag.Action = data.Action;
            ViewBag.Error = string.Empty;
            ViewBag.Motivo = data.Motivo;
            ViewBag.CreditoConIMEI = false;
            ViewBag.CreditoId = data.CreditoId;
            string Cliente = string.Empty;
            string FechaSigPago = string.Empty;
            int Financiera = 0;


            ViewBag.Cliente = Cliente;
            ViewBag.FechaSigPago = FechaSigPago;
            var DiasSemana = new List<DiaVM>();
            var credito = _CreCreditoRepository.FindBy(a => a.Id == data.CreditoId && a.Estatus ==EstatusCredito.ActivoEnTiempo).FirstOrDefault();
            if (credito != null)
            {
                try
                {
                    Cliente = credito.Cliente.NombreCompleto;
                    var amortizacionActiva = credito.Amortizaciones.OrderBy(x => x.Idx).FirstOrDefault(x => x.Activo);
                    DateTime? FechaAmortizacionActiva = amortizacionActiva?.FechaVencim;
                    FechaSigPago = FechaAmortizacionActiva.HasValue
                        ? FechaAmortizacionActiva.Value.ToString("dd 'de' MMMM 'de' yyyy (dddd)", new CultureInfo("es-MX"))
                        : "Sin fecha de pago";
                    Financiera = credito.OrigenCredito == OrigenCredito.Financiero?1:0;
                    if (amortizacionActiva != null)
                    {
                        DiasSemana = new List<DiaVM>
                        {
                            new DiaVM { Nombre = "Lunes", Fecha = CreditPOSHelper.FechaProximaDelDia(1, amortizacionActiva.FechaVencim.ToString()),NumDia =1 },
                            new DiaVM { Nombre = "Martes", Fecha = CreditPOSHelper.FechaProximaDelDia(2, amortizacionActiva.FechaVencim.ToString()),NumDia =2  },
                            new DiaVM { Nombre = "Miercoles", Fecha = CreditPOSHelper.FechaProximaDelDia(3, amortizacionActiva.FechaVencim.ToString()),NumDia =3  },
                            new DiaVM { Nombre = "Jueves", Fecha = CreditPOSHelper.FechaProximaDelDia(4, amortizacionActiva.FechaVencim.ToString()),NumDia =4  },
                            new DiaVM { Nombre = "Viernes", Fecha = CreditPOSHelper.FechaProximaDelDia(5, amortizacionActiva.FechaVencim.ToString()),NumDia =5  },
                            new DiaVM { Nombre = "Sabado", Fecha = CreditPOSHelper.FechaProximaDelDia(6, amortizacionActiva.FechaVencim.ToString()),NumDia =6  },
                            new DiaVM { Nombre = "Domingo", Fecha = CreditPOSHelper.FechaProximaDelDia(0, amortizacionActiva.FechaVencim.ToString()),NumDia =0  },

                            //Martes = CorvertirAFecha(CreditPOSHelper.FechaProximaDelDia(2, amortizacionActiva.FechaVencim.ToString())),
                            //Miercoles = CorvertirAFecha(CreditPOSHelper.FechaProximaDelDia(3, amortizacionActiva.FechaVencim.ToString())),
                            //Jueves = CorvertirAFecha(CreditPOSHelper.FechaProximaDelDia(4, amortizacionActiva.FechaVencim.ToString())),
                            //Viernes = CorvertirAFecha(CreditPOSHelper.FechaProximaDelDia(5, amortizacionActiva.FechaVencim.ToString())),
                            //Sabado = CorvertirAFecha(CreditPOSHelper.FechaProximaDelDia(6, amortizacionActiva.FechaVencim.ToString())),
                            //Domingo = CorvertirAFecha(CreditPOSHelper.FechaProximaDelDia(0, amortizacionActiva.FechaVencim.ToString())),
                        };
                        DiasSemana = DiasSemana.OrderBy(d => d.Fecha).ToList();

                    }
                    else
                    {
                        ViewBag.Error = Resource.TheLoanDoesNotHaveAnyActiveAmortizations;
                    }
                    if (VerificarOperacionSobreCredito(data) && amortizacionActiva !=null) 
                    {
                        vm = new CreCreditoVM(credito);
                    }

                    var VerificarNumCambiosFecha = VerificarNumCambiosFechaPago(credito.Id);
                    if (!VerificarNumCambiosFecha.Estatus)
                    {
                        ViewBag.Error = VerificarNumCambiosFecha.Error;
                        vm = null;
                    }
                }
                catch (Exception)
                {

                    ViewBag.Error = Resource.AnUnexpectedError;
                }


            }
            else
            {
                ViewBag.Error = Resource.TheLoanDoesNotComplyWithThePoliciesForChangingThePaymentDate;
            }
            ViewBag.DiasSemana = DiasSemana;
            ViewBag.Cliente = Cliente;
            ViewBag.FechaSigPago = FechaSigPago;
            ViewBag.Financiera = Financiera;

            return View(vm);
        }

        [HttpPost]
        public ActionResult Folio(FormCollection form, HttpPostedFileBase[] FotoCelular, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, HttpPostedFileBase selfie)
        {
            ViewBag.Error = string.Empty;
            ViewBag.Mensaje = string.Empty;
            ViewBag.FolioAutorizacionId = null;
            CreFoliosAutorizacion folio = null;
            try
            {
                //  http://localhost:59785/Credit/Cancel/CreditA/66
                //  IMEI puede ser nulo. Es el caso de créditos que no se han activado (sin registro relacionado en POS)
                var CreditoId = form["CreditoId"] == null ? 0 : Convert.ToInt32(form["CreditoId"].ToString());
                //var diasSeleccionados = form.GetValues("diaSemana");

                var Financiera = form["Financiera"] == null ? 0 : Convert.ToInt32(form["Financiera"].ToString());

                var diaSemana = 0;
                if (!string.IsNullOrEmpty(form["diaSemana"]) && !int.TryParse(form["diaSemana"], out diaSemana))
                {
                    ViewBag.Error = "El valor de día de la semana no es válido.";
                    return View();
                }

                var MotivoCancelacion = form["motivo_cancelacion"] == null ? string.Empty : form["motivo_cancelacion"].ToString();

                CreCancelacionCredito cancelacion = null;
                var VerificarNumCambiosFecha = VerificarNumCambiosFechaPago(CreditoId);

                if (CreditPOSHelper.ExisteFolioAutorizacionPendiente(CreditoId))
                {
                    ViewBag.Error = "Este crédito ya tiene un folio de autorización en mesa de control.";
                }
                else if (!VerificarNumCambiosFecha.Estatus)
                {
                    ViewBag.Error = VerificarNumCambiosFecha.Error;
                }
                else
                {
                    string Folder = CreditFolderPaths.CreditPayDayChangeFolder(CurrentCompanyId, CreditoId);
                    string FolderINE = Folder + "/INE";
                    string FolderImagenesCelular = Folder + "/ImagenesCelular";

                    string INEFrontFileName = string.Empty;
                    string INEBackFileName = string.Empty;
                    string selfieFileName = string.Empty;


                    if (form["ine_frontBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        INEFrontFileName = GuardarImagenBase64(form["ine_frontBase64"].ToString(), FolderINE);
                    }

                    if (form["ine_backBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        INEBackFileName = GuardarImagenBase64(form["ine_backBase64"].ToString(), FolderINE);
                    }

                    if (form["selfieBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        selfieFileName = GuardarImagenBase64(form["selfieBase64"].ToString(), FolderINE);
                    }

                    cancelacion = new CreCancelacionCredito
                    {
                        IMEI = string.Empty,
                        CreditoId_FK = CreditoId,
                        Selfie = selfieFileName,
                        INEBack = INEBackFileName,
                        Created_Date = DateTime.Now,
                        INEFront = INEFrontFileName,
                        Created_User = CurrentUserId,
                        MotivoCancelacion = MotivoCancelacion,
                        DatosAdicionales = $"diaSemana={diaSemana}",
                    };

                    _CreCancelacionCreditoRepository.Add(cancelacion);
                    _unitOfWork.Commit();


                    folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = Financiera ==1 ? TipoFolioAutorizacion.CambioDiaPagoFinanciera : TipoFolioAutorizacion.CambioDiaPago
                    };

                    _CreFoliosAutorizacionRepository.Add(folio);
                    _unitOfWork.Commit();

                    ViewBag.Mensaje = "Se generó el folio " + folio.Id + " para revisión en mesa de control.";

                }



            }
            catch (Exception ex) { ViewBag.Error = "Se presentó un error inesperado."; CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); }

            if (folio != null)
            {
                ViewBag.FolioAutorizacionId = folio.Id.ToString();
            }


            return View();

        }

        private JsonResultVM VerificarNumCambiosFechaPago(int CreditoId)
        {
            var CantidadCambiosDiadePago = int.Parse(_CreParametrosRepository.GetSingle(x => x.Nombre == "CantidadCambiosDiadePago" && x.Categoria == "ParametrosGenerales").Valor);
            var Credito = _CreCreditoRepository.GetSingle(x=>x.Id == CreditoId);
            if (Credito == null)
            {
                return new JsonResultVM { Estatus = false, Error =  Resource.NonexistentCredit };
            }
            if (Credito.NumCambiosFechaPago >= CantidadCambiosDiadePago)
            {
                return new JsonResultVM { Estatus = false, Error = Resource.TheCreditHasExceededTheAllowedNumberOfPaymentDateChanges };
            }
            return new JsonResultVM { Estatus = true, Error = string.Empty };

        }

        private bool VerificarOperacionSobreCredito(DatosConsulta data)
        {
            bool result = true;
            ICreditInfoService CreditInfo = new CreditInfoService();
            var FolioAutorizacion = CreditInfo.FolioAutorizacion(Convert.ToInt32(data.CreditoId));
            if (FolioAutorizacion != null)
            {
                if (FolioAutorizacion.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente)
                {
                    result = false;
                    ViewBag.Error = "Este crédito está en revisión en mesa de control. Folio " + FolioAutorizacion.Id + ".";
                }
            }
            return result;
        }
        private string GuardarImagenBase64(string ImageSrc, string Folder)
        {
            string NombreArchivo = string.Empty;
            try
            {
                var img = Helpers.Utilities.Base64ToImage(ImageSrc);
                NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = Server.MapPath(FilePath);
                img.Save(fullPath);
            }
            catch  { }
            return NombreArchivo;

        }

        private string CorvertirAFecha(DateTime Fecha) 
        {
            return Fecha.ToString("dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-MX"));
        }

        public class DatosConsulta
        {
            public int CreditoId { get; set; }
            public string IMEI { get; set; }
            public string IMEI2 { get; set; }
            public string Motivo { get; set; }
            public string Action { get; set; }
        }

        public class DiaVM
        {
            public string Nombre { get; set; }
            public int NumDia { get; set; }
            public DateTime Fecha { get; set; }
        }

    }
}