using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.ViewModels.Credit.ServiceStatus;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ServicesStatusController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly ISTPService _STPService;
        private readonly ICirculoCreditoService _CirculoCreditoService;
        private readonly ISMSMasivosService _SMSMasivosService;
        private readonly IMoffinService _MoffinService;
        private readonly ISuperCreditosService _SuperCreditosService;
        private readonly IMetaMapService _MetaMapService;
        private readonly IConektaService _ConektaService;
        private readonly IBirdService _BirdService;
        private readonly ITrustonicService _TrustonicService;
        private readonly IDataCultrService _DataCultrService;
        private readonly IConektaEfectivoService _ConektaEfectivoService;

        #endregion

        #region Constructor
        public ServicesStatusController(
              IEntityBaseRepository<CreParametros> CreParametrosRepository
            , ISTPService STPService
            , ICirculoCreditoService CirculoCreditoService
            , ISMSMasivosService SMSMasivosServices
            , IMoffinService MoffinServie
            , ISuperCreditosService SuperCreditosService
            , IMetaMapService MetaMapService
            , IConektaService ConektaService
            , IBirdService BirdService
            , ITrustonicService TrustonicService
            , IDataCultrService DataCultrService
            , IConektaEfectivoService ConektaEfectivoService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreParametrosRepository = CreParametrosRepository;
            _STPService = STPService;
            _CirculoCreditoService = CirculoCreditoService;
            _SMSMasivosService = SMSMasivosServices;
            _MoffinService = MoffinServie;
            _SuperCreditosService = SuperCreditosService;
            _ConektaService = ConektaService;
            _MetaMapService = MetaMapService;
            _BirdService = BirdService;
            _TrustonicService = TrustonicService;
            _DataCultrService = DataCultrService;
            _ConektaEfectivoService = ConektaEfectivoService;
        }
        #endregion
        // GET: Credit/ServicesStatus

        #region
        public ActionResult Index()
        {
            var ListService = ListServiceDefault();
            return View(ListService);
        }

        [HttpGet]
        public async Task<JsonResult> GetServiceStatus(string nameService)
        {
            var ListService = ListServiceDefault();
            nameService = Regex.Replace(nameService, @"\([^)]*\)", "");
            var service = ListService.FirstOrDefault(s => s.NameService.ToString() == nameService);

            if (service != null)
            {
                service.EstatusService = EstatusService.NoActiva;
                try
                {
                    switch (service.NameService)
                    {
                        case NameService.Api_Puente_VPN:
                            var ServiceSTPApiPuente = _STPService.StatusServerPuente();
                            if (ServiceSTPApiPuente == true)
                                service.EstatusService = EstatusService.Activa;
                            break;

                        case NameService.STP:
                            var ServiceSTP = _STPService.GetSaldoCuenta(CurrentUserId);
                            service.EstatusService = EstatusService.Activa;
                            break;

                        case NameService.CirculoCredito:
                            var ServiceCirculoCredito = _CirculoCreditoService.SecurityTest();
                            if (ServiceCirculoCredito)
                                service.EstatusService = EstatusService.Activa;
                            break;

                        case NameService.SMS:
                            var ServiceSMS = _SMSMasivosService.CheckCreditsSMS(CurrentUserId);
                            if (ServiceSMS.StatusCode!=HttpStatusCode.OK || ServiceSMS.StatusCode != HttpStatusCode.NotFound)
                                service.EstatusService = EstatusService.Activa;

                            break;

                        case NameService.Moffin:
                            var ServiceMoffin = _MoffinService.ServiceQueriesLimit();
                            if (ServiceMoffin)
                                service.EstatusService = EstatusService.Activa;

                            break;

                        case NameService.Api_ITNS:
                            bool Api = ApiStatus();
                            if (Api)
                                service.EstatusService = EstatusService.Activa;
                            break;

                        case NameService.SuperCreditos:
                            string TestIMEIServiceSuperCreditos = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "TestIMEIService").Valor;
                            if (TestIMEIServiceSuperCreditos != null)
                                TestIMEIServiceSuperCreditos = EncryptionService.Decrypt(TestIMEIServiceSuperCreditos);

                            var ServiceSuperCreditos =await _SuperCreditosService.Search(TestIMEIServiceSuperCreditos, CurrentUserId);
                            if (ServiceSuperCreditos.StatusCode == HttpStatusCode.OK || ServiceSuperCreditos.StatusCode == HttpStatusCode.NotFound)
                                service.EstatusService = EstatusService.Activa;
                            break;
                        case NameService.MetaMap:
                            string TestVerificationIdService = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "TestVerificationIdService").Valor;
                            if (TestVerificationIdService != null)
                                TestVerificationIdService = EncryptionService.Decrypt(TestVerificationIdService);

                            var ServiceMetaMap = _MetaMapService.GetResultVerifications(TestVerificationIdService);
                            if (ServiceMetaMap != null)
                                service.EstatusService = EstatusService.Activa;
                            break;

                        case NameService.Conekta:
                            var ServiceConekta = _ConektaService.GetListOrders(1, CurrentUserId);
                            if (ServiceConekta != null)
                                service.EstatusService = EstatusService.Activa;
                            break;
                        case NameService.Trustonic:
                            string TestIMEIServiceTrustonic = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "TestIMEIService").Valor;
                            if (TestIMEIServiceTrustonic != null)
                                TestIMEIServiceTrustonic = EncryptionService.Decrypt(TestIMEIServiceTrustonic);

                            var ServiceTrustonic = await _TrustonicService.Search(TestIMEIServiceTrustonic);
                            if (ServiceTrustonic.StatusCode == HttpStatusCode.OK || ServiceTrustonic.StatusCode == HttpStatusCode.NotFound)
                                service.EstatusService = EstatusService.Activa;
                            break;
                        case NameService.Bird:
                            var ServiceBird = _BirdService.GetChannelVerify();
                            if (ServiceBird)
                                service.EstatusService = EstatusService.Activa;

                            break;
                        case NameService.DataCultr:
                            string TestIMEIServiceDataCultr = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "TestIMEIService").Valor;
                            if (TestIMEIServiceDataCultr != null)
                                TestIMEIServiceDataCultr = EncryptionService.Decrypt(TestIMEIServiceDataCultr);

                            var ServiceDataCultr = await _DataCultrService.Search(TestIMEIServiceDataCultr);
                            if (ServiceDataCultr.StatusCode == HttpStatusCode.OK || ServiceDataCultr.StatusCode == HttpStatusCode.NotFound)
                                service.EstatusService = EstatusService.Activa;
                            break;

                        //case NameService.ConektaEfectivo:
                        //    var ServiceConektaEfectivo = _ConektaEfectivoService.GetListOrders(1, CurrentUserId);
                        //    if (ServiceConektaEfectivo != null)
                        //        service.EstatusService = EstatusService.Activa;
                        //    break;

                        default:
                            break;
                    }
                }
                catch { }
            }

            var response = new
            {
                success = true,
                nameService = service.NameService.ToString(),
                estatusService = service.EstatusService.ToString()
            };

            return Json(response, JsonRequestBehavior.AllowGet);
        }


        public ActionResult ApiPuenteHealthCheck()
        {

            var HealthCheck = _STPService.HealthCheckApiPuente();

            ViewBag.ActionMenuUrl = "/Credit/ServicesStatus/ApiPuenteHealthCheck";
            ViewBag.ActionMenuOperation = "Detail";

            return View(HealthCheck);
        }


        private bool ApiStatus()
        {
            string BaseApiAddress = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "BaseApiAddress").Valor;
            string StatusApiURL = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "StatusApiURL").Valor;

            var client = new RestClient(BaseApiAddress);
            var request = new RestRequest(StatusApiURL, Method.GET);

            var response = client.Execute(request);
            if (response.StatusCode != HttpStatusCode.OK)
                return false;

            return true;
        }

        private List<CreServicesStatusVM> ListServiceDefault()
        {
            List<CreServicesStatusVM> ListService = new List<CreServicesStatusVM>
            {
                new CreServicesStatusVM{NameService = NameService.Api_Puente_VPN,EstatusService = EstatusService.Pendiente,Descripcion ="(StatusServerPuente)"},
                new CreServicesStatusVM{NameService = NameService.STP,EstatusService = EstatusService.Pendiente,Descripcion="(GetSaldoCuenta)"},
                new CreServicesStatusVM{NameService = NameService.CirculoCredito,EstatusService = EstatusService.Pendiente,Descripcion= "(SecurityTest)"},
                new CreServicesStatusVM{NameService = NameService.SMS,EstatusService = EstatusService.Pendiente,Descripcion = "(CheckCreditsSMS)"},
                new CreServicesStatusVM{NameService = NameService.Moffin,EstatusService = EstatusService.Pendiente,Descripcion ="(ServiceQueriesLimit)"},
                new CreServicesStatusVM{NameService = NameService.Api_ITNS,EstatusService = EstatusService.Pendiente,Descripcion ="(StatusApi)"},
                new CreServicesStatusVM{NameService = NameService.SuperCreditos,EstatusService = EstatusService.Pendiente,Descripcion = "(Search)"},
                new CreServicesStatusVM{NameService = NameService.MetaMap,EstatusService = EstatusService.Pendiente,Descripcion = "(GetResultVerifications)"},
                new CreServicesStatusVM{NameService = NameService.Conekta,EstatusService = EstatusService.Pendiente,Descripcion = "(GetListOrders)"},
                new CreServicesStatusVM{NameService = NameService.Bird,EstatusService = EstatusService.Pendiente,Descripcion = "(GetChannelVerify)"},
                new CreServicesStatusVM{NameService = NameService.Trustonic,EstatusService = EstatusService.Pendiente,Descripcion = "(Search)"},
                new CreServicesStatusVM{NameService = NameService.DataCultr,EstatusService = EstatusService.Pendiente,Descripcion = "(Search)"},
                new CreServicesStatusVM{NameService = NameService.ConektaEfectivo,EstatusService = EstatusService.Pendiente,Descripcion = "(GetListOrders)"},

            };
            return ListService;
        }
        #endregion

        #region Status
        public ActionResult Status()
        {
            var CreParametros = _CreParametrosRepository
                .FindBy(x => x.Categoria == "Servicios")
                .AsNoTracking()
                .ToList()
                .Select(x=> new ServiceStatusParametersVM(x));
           
              return View(CreParametros);
        }
        [HttpPost]
        public ActionResult Status(int id, bool activo)
        {
            try
            {
                var CreParametros = _CreParametrosRepository.GetSingle(x => x.Id == id);
                CreParametros.Activo = activo;
                _CreParametrosRepository.Edit(CreParametros);
                _unitOfWork.Commit();
                return Json(new { success = true });

            }
            catch (Exception)
            {

                throw;
            }



        }
        #endregion

    }
}