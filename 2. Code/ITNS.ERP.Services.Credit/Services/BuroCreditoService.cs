using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers.BuroCredito;
using ITNS.ERP.Services.Credit.ViewModels.BuroCredito;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RfcFacil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IBuroCreditoService
    {
        // Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        Task<HttpResponseMessage> ScoreCrediticio(int ClienteId, int? UserId,int CompanyId);

        // Obtines el informe de crédito de un cliente.
        Task<HttpResponseMessage> ReportCrediticio(int ClienteId, int? UserId, int CompanyId);
    }
    public class BuroCreditoService : ApiController, IBuroCreditoService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Cre_BuroCreditoConfig> _CreBuroCreditoConfigRepository;
        private readonly IEntityBaseRepository<Cre_BuroCreditoLog> _CreBuroCreditoLogRepository;
        private readonly IEntityBaseRepository<Cre_BuroCreditoTransacciones> _CreBuroCreditoTransaccionesRepository;
        private readonly IEntityBaseRepository<CreHstoriaConsultaBuro> _CreHstoriaConsultaBuroRepository;
        protected readonly IUnitOfWork _UnitOfWork;
        private static string Vacio = "NULL";

        #endregion

        #region Constructor
        public BuroCreditoService(
              IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<Cre_BuroCreditoConfig> CreBuroCreditoConfigRepository
            , IEntityBaseRepository<Cre_BuroCreditoLog> CreBuroCreditoLogRepository
            , IEntityBaseRepository<Cre_BuroCreditoTransacciones> CreBuroCreditoTransaccionesRepository
            , IEntityBaseRepository<CreHstoriaConsultaBuro> CreHstoriaConsultaBuroRepository
            , IUnitOfWork unitOfWork)
        {
            _CreClienteRepository = CreClienteRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreBuroCreditoConfigRepository = CreBuroCreditoConfigRepository;
            _CreBuroCreditoLogRepository = CreBuroCreditoLogRepository;
            _CreBuroCreditoTransaccionesRepository = CreBuroCreditoTransaccionesRepository;
            _CreHstoriaConsultaBuroRepository = CreHstoriaConsultaBuroRepository;
            _UnitOfWork = unitOfWork;

            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions
        public async Task<HttpResponseMessage> ScoreCrediticio(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_BuroCreditoLog BuroCreditoResponse = new Cre_BuroCreditoLog();
            Cre_BuroCreditoLog BuroCreditoLogRequest = new Cre_BuroCreditoLog();
            Cre_BuroCreditoTransacciones BuroCreditoTransacciones = new Cre_BuroCreditoTransacciones();
            CreHstoriaConsultaBuro BuroCreditoHistorial = new CreHstoriaConsultaBuro();
            ConsultaCreditoVM ProcessingScore = null;

            string responseBuroCredito = null;
            string requestBuroCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";
            string Score = null;
            bool ValidateScore = false;

            try
            {
                ValidateScore = ProcessingValidateScore(ClienteId, CompanyId);
                if (ValidateScore)
                    return Request.CreateResponse(HttpStatusCode.OK, GetScoreExist(ClienteId, CompanyId));

                string ApiBase = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                string ApiUrlReportCredit = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiUrlReportCredit").Valor;

                BuroCredito BuroDeCredito = new BuroCredito(await GetAccessTokenAsyncPF(), ApiBase, ApiUrlReportCredit);

                ProcessingScore = ProcessingScoreCrediticio(ClienteId, CompanyId);
                var ResultBuroCredito = BuroDeCredito.GetCredit(ProcessingScore);

                responseBuroCredito = ResultBuroCredito.Content;

                if (!ResultBuroCredito.Estatus)
                    throw new Exception("Error Consulta BuroCredito");

                ReponseScoreVM responseContent = JsonConvert.DeserializeObject<ReponseScoreVM>(ResultBuroCredito.Content);

                decimal? valorScore = responseContent?.respuesta?.persona?.scoreBuroCredito?.FirstOrDefault()?.valorScore;
                if (!valorScore.HasValue)
                {
                    throw new Exception("Error Consulta BuroCredito");
                }
                Score = valorScore.ToString();
                try
                {
                    var UpdateScore = _CreClienteRepository.GetSingle(x => x.Id == ClienteId && x.CompanyId_FK == CompanyId);

                    BuroCreditoLogRequest.AddBuroCreditoLog($"Request:{requestBuroCredito ?? Vacio}," +
                    $"ValidateScore:{ValidateScore}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingScore) ?? Vacio}", UserId.Value);

                    BuroCreditoResponse.AddBuroCreditoLog($"Response:{responseBuroCredito ?? Vacio}", UserId.Value);

                    BuroCreditoTransacciones.AddBuroCreditoTransaccion(ClienteId, Score, null, null, true, Cre_TransaccionesBuroCredito.SolicitudScoreCrediticio, UserId.Value);
                    BuroCreditoHistorial.AddBuroCreditoHistorial(valorScore.Value, ClienteId, UserId.Value);

                    UpdateScore.CalificacionBuro = valorScore;
                    UpdateScore.FechaConsultaBuro = DateTime.Now;
                    UpdateScore.Modified_Date = DateTime.Now;
                    UpdateScore.Modified_User = UserId.Value;

                    _CreBuroCreditoLogRepository.Add(BuroCreditoLogRequest);
                    _CreBuroCreditoLogRepository.Add(BuroCreditoResponse);
                    _CreBuroCreditoTransaccionesRepository.Add(BuroCreditoTransacciones);
                    _CreHstoriaConsultaBuroRepository.Add(BuroCreditoHistorial);
                    _UnitOfWork.Commit();

                    return Request.CreateResponse(HttpStatusCode.OK, valorScore.ToString());
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBuroCredito != null)
                    {
                        BuroCreditoLogRequest.AddBuroCreditoLog($"Request: {requestBuroCredito ?? Vacio}," +
                            $"ValidateScore:{ValidateScore}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? Vacio}", UserId.Value);
                        BuroCreditoResponse.AddBuroCreditoLog($"Response:{responseBuroCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BuroCreditoTransacciones.AddBuroCreditoTransaccion(ClienteId,
                            Score, null,
                            null, false, Cre_TransaccionesBuroCredito.SolicitudScoreCrediticio, UserId.Value);

                        _CreBuroCreditoLogRepository.Add(BuroCreditoLogRequest);
                        _CreBuroCreditoLogRepository.Add(BuroCreditoResponse);
                        _CreBuroCreditoTransaccionesRepository.Add(BuroCreditoTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}:{ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}:{ex.Message}");
                }
            }
        }

        public async Task<HttpResponseMessage> ReportCrediticio(int ClienteId, int? UserId,int CompanyId)
        {
            Cre_BuroCreditoLog BuroCreditoResponse = new Cre_BuroCreditoLog();
            Cre_BuroCreditoLog BuroCreditoLogRequest = new Cre_BuroCreditoLog();
            Cre_BuroCreditoTransacciones BuroCreditoTransacciones = new Cre_BuroCreditoTransacciones();
            ConsultaCreditoVM ProcessingReportCrediticio = null;

            string responseBuroCredito = null;
            string requestBuroCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";

            try
            {
                string ApiBase = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                string ApiUrlReportCredit = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiUrlReportCredit").Valor;

                BuroCredito BuroDeCredito = new BuroCredito(await GetAccessTokenAsyncPF(), ApiBase, ApiUrlReportCredit);

                ProcessingReportCrediticio = ProcessingScoreCrediticio(ClienteId, CompanyId);
                var ResultBuroCredito = BuroDeCredito.GetCredit(ProcessingReportCrediticio);
                //dynamic responseContent = JsonConvert.DeserializeObject(ResponseBuroCredito);
                responseBuroCredito = ResultBuroCredito.Content;

                if (!ResultBuroCredito.Estatus)
                    throw new Exception("Error Consulta BuroCredito");

                BuroCreditoLogRequest.AddBuroCreditoLog($"Request:{requestBuroCredito ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingReportCrediticio) ?? Vacio}", UserId.Value);

                BuroCreditoResponse.AddBuroCreditoLog($"Response:{responseBuroCredito ?? Vacio}", UserId.Value);

                BuroCreditoTransacciones.AddBuroCreditoTransaccion(ClienteId, null, null, null, true, Cre_TransaccionesBuroCredito.SolicitudReporteCrediticio, UserId.Value);

                try
                {
                    _CreBuroCreditoLogRepository.Add(BuroCreditoLogRequest);
                    _CreBuroCreditoLogRepository.Add(BuroCreditoResponse);
                    _CreBuroCreditoTransaccionesRepository.Add(BuroCreditoTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, true.ToString());
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }


            }
            catch (HttpRequestException ex)
            {
                try
                {
                    if (requestBuroCredito != null)
                    {
                        BuroCreditoLogRequest.AddBuroCreditoLog($"Request: {requestBuroCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportCrediticio) ?? Vacio}", UserId.Value);
                        BuroCreditoResponse.AddBuroCreditoLog($"Response:{responseBuroCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BuroCreditoTransacciones.AddBuroCreditoTransaccion(ClienteId,
                            null, null,
                            null, false, Cre_TransaccionesBuroCredito.SolicitudReporteCrediticio, UserId.Value);

                        _CreBuroCreditoLogRepository.Add(BuroCreditoLogRequest);
                        _CreBuroCreditoLogRepository.Add(BuroCreditoResponse);
                        _CreBuroCreditoTransaccionesRepository.Add(BuroCreditoTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}:{ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}:{ex.Message}");
                }
            }
        }

        #endregion

        #region Privates
        private async Task<string> GetAccessTokenAsyncPF()
        {
            string ClientId = EncryptionService.Decrypt(_CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ClientId").Valor);
            string ClientSecret = EncryptionService.Decrypt(_CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ClientSecret").Valor);
            string UserName = EncryptionService.Decrypt(_CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "UserName").Valor);
            string Password = EncryptionService.Decrypt(_CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "Password").Valor);
            string Scope = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "Scope").Valor;
            string ApiTokenUrl = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiTokenUrl").Valor;


            var client = new RestClient(ApiTokenUrl);
            var request = new RestRequest(Method.POST);
            request.AddParameter("client_id", ClientId);
            request.AddParameter("client_secret", ClientSecret);
            request.AddParameter("username", UserName);
            request.AddParameter("password", Password);
            request.AddParameter("Scope", Scope);
            request.AddParameter("grant_type", "password");


            var response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseBody = response.Content;
                dynamic data = JObject.Parse(responseBody);
                return data.access_token;
            }
            else
            {
                throw new HttpRequestException($"Error al obtener el token: {response.StatusCode} - {response.ErrorMessage}");
            }
        }
        private bool ProcessingValidateScore(int clienteId, int CompanyId)
        {
            try
            {
                var DataClient = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                var CalifBuro = DataClient.CalificacionBuro;
                var FechaConsulta = DataClient.FechaConsultaBuro;
                var DiasVigenciaBuro = double.Parse(_CreParametrosRepository.GetSingle(x => x.Categoria == "ParametrosGenerales" && x.Nombre == "DiasVigenciaConsultaBuroCredito").Valor);

                if (FechaConsulta != null && CalifBuro != null)
                {
                    DateTime FechaVigencia = FechaConsulta.Value.AddDays(DiasVigenciaBuro);
                    if (FechaVigencia >= DateTime.Now)
                        return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        private string GetScoreExist(int clienteId, int CompanyId)
        {
            try
            {
                var CalificacionBuro = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId).CalificacionBuro;
                return CalificacionBuro.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private ConsultaCreditoVM ProcessingScoreCrediticio(int ClienteId, int CompanyId)
        {
            var ConfigBuro = ConfiguracionBuro();
            var DataClient = GetDataClient(ClienteId, CompanyId);

            ConsultaCreditoVM consultaCredito = new ConsultaCreditoVM
            {
                consulta = new Consulta
                {
                    persona = new Persona
                    {
                        domicilios = new List<Domicilio>
                                {
                                    new Domicilio
                                    {
                                        ciudad = DataClient.Ciudad,//
                                        codPais = ConfigBuro.CodPais,//
                                        coloniaPoblacion = DataClient.DirColonia,//
                                        cp = DataClient.CP,//
                                        delegacionMunicipio = "",
                                        direccion1 = DataClient.Direccion,//
                                        direccion2 = "",
                                        estado = DataClient.DirEstado,//
                                        extension = "",
                                        fax = "",
                                        fechaResidencia = "",
                                        indicadorEspecialDomicilio = "",
                                        numeroTelefono = "",
                                        tipoDomicilio = ""
                                    }
                                },
                        empleos = new List<Empleo>
                                {
                                    new Empleo
                                    {
                                        baseSalarial = "",
                                        cargo = "",
                                        ciudad = "",
                                        claveMonedaSalario = "",
                                        codPais = "",
                                        coloniaPoblacion = "",
                                        cp = "",
                                        delegacionMunicipio = "",
                                        direccion1 = "",
                                        direccion2 = "",
                                        estado = "",
                                        extension = "",
                                        fax = "",
                                        fechaContratacion = "",
                                        fechaUltimoDiaEmpleo = "",
                                        nombreEmpresa = "",
                                        numeroEmpleado = "",
                                        numeroTelefono = "",
                                        salario = ""
                                    }
                                },
                        encabezado = new Encabezado
                        {
                            clavePais = ConfigBuro.ClavePais,//
                            claveUnidadMonetaria = ConfigBuro.ClaveUnidadMonetaria,//
                            identificadorBuro = ConfigBuro.IdentificadorBuro,//
                            idioma = ConfigBuro.Idioma,//
                            importeContrato = ConfigBuro.ImporteContrato,
                            numeroReferenciaOperador = NumReferenciaOperador(),//
                            productoRequerido = ConfigBuro.ProductoRequerido,//
                            tipoConsulta = ConfigBuro.TipoConsulta,//
                            tipoContrato = ConfigBuro.TipoContrato//
                        },
                        nombre = new Nombre
                        {
                            apellidoAdicional = "",
                            apellidoMaterno = DataClient.ApMaterno,//
                            apellidoPaterno = DataClient.ApPaterno,//
                            claveImpuestosOtroPais = "",
                            claveOtroPais = "",
                            edadesDependientes = "",
                            estadoCivil = "",
                            fechaNacimiento = DataClient.FechaNacimiento,
                            nacionalidad = "",
                            numeroCedulaProfesional = "",
                            numeroDependientes = "",
                            numeroLicenciaConducir = "",
                            numeroRegistroElectoral = "",
                            prefijo = "",
                            primerNombre = DataClient.Nombre.Split(' ')[0],//
                            residencia = "",
                            rfc = DataClient.RFC,
                            segundoNombre = "",
                            sexo = "",
                            sufijo = ""
                        }
                    }
                }
            };
            return consultaCredito;
        }

        private ConfigBuro ConfiguracionBuro()
        {
            string CodPais = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "CodPais").Valor;
            string IndicadorEspecialDomicilio = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "IndicadorEspecialDomicilio").Valor;
            string TipoDomicilio = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "TipoDomicilio").Valor;
            string ClavePais = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ClavePais").Valor;
            string ClaveUnidadMonetaria = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ClaveUnidadMonetaria").Valor;
            string IdentificadorBuro = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "IdentificadorBuro").Valor;
            string Idioma = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "Idioma").Valor;
            string ImporteContrato = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ImporteContrato").Valor;
            string ProductoRequerido = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "ProductoRequerido").Valor;
            string TipoConsulta = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "TipoConsulta").Valor;
            string TipoContrato = _CreBuroCreditoConfigRepository.GetSingle(x => x.Nombre == "TipoContrato").Valor;

            ConfigBuro Buro = new ConfigBuro
            {
                CodPais = CodPais,
                IndicadorEspecialDomicilio = IndicadorEspecialDomicilio,
                TipoDomicilio = TipoDomicilio,
                ClavePais = ClavePais,
                ClaveUnidadMonetaria = ClaveUnidadMonetaria,
                IdentificadorBuro = IdentificadorBuro,
                Idioma = Idioma,
                ImporteContrato = ImporteContrato,
                ProductoRequerido = ProductoRequerido,
                TipoConsulta = TipoConsulta,
                TipoContrato = TipoContrato
            };

            return Buro;

        }
        private DataClient GetDataClient(int ClienteId, int CompanyId)
        {
            try
            {
                var ClienteData = _CreClienteRepository.GetSingle(x => x.Id == ClienteId);
                if (ClienteData == null)
                    throw new ArgumentException("El crédito con el ID especificado no se encontró.");

                string Ciudad = ClienteData.DirCiudad.Replace("ñ", "n").Replace("Ñ", "N");
                string DirColonia = ClienteData.DirCol.Replace("ñ", "n").Replace("Ñ", "N");
                string CP = ClienteData.CodigoPostal;
                string Direccion = $"{ClienteData.DirCalle.Replace("ñ", "n").Replace("Ñ", "N")} {ClienteData.NumeroExterior}";
                string Nombre = ClienteData.Nombre.Replace("ñ", "n").Replace("Ñ", "N");
                string ApPaterno = ClienteData.ApPaterno.Replace("ñ", "n").Replace("Ñ", "N");
                string ApMaterno = ClienteData.ApMaterno.Replace("ñ", "n").Replace("Ñ", "N");
                string DirEstado = GetEstadoAbreviatura(ClienteData.DirEstado);
                string FechaNacimiento = ClienteData.FechaNacimiento.ToString("ddMMyyyy");
                DateTime FechaRFC = ClienteData.FechaNacimiento;
                string RFC = ClienteData.RFC;

                if (string.IsNullOrWhiteSpace(RFC))
                {
                    RFC = CreateRFC(ClienteData.Nombre, ClienteData.ApPaterno, ClienteData.ApMaterno, FechaRFC);
                    ClienteData.RFC = RFC;
                    _UnitOfWork.Commit();
                }
                DataClient DataClient = new DataClient
                {
                    Ciudad = Ciudad,
                    DirColonia = DirColonia,
                    CP = CP,
                    Direccion = Direccion,
                    DirEstado = DirEstado,
                    Nombre = Nombre,
                    ApPaterno = ApPaterno,
                    ApMaterno = ApMaterno,
                    FechaNacimiento = FechaNacimiento,
                    RFC = RFC.Substring(0, RFC.Length - 3),
                };
                return DataClient;

            }
            catch (Exception ex)
            {

                throw new ArgumentException($"{ex.Message}");
            }

        }
        private string GetEstadoAbreviatura(string nombreEstado)
        {
            var estados = new Dictionary<string, string>
            {
                { "Aguascalientes", "AGS" },
                { "Baja California", "BCN" },
                { "Baja California Sur", "BCS" },
                { "Campeche", "CAM" },
                { "Chiapas", "CHS" },
                { "Chihuahua", "CHI" },
                { "Ciudad de México", "CDMX" },
                { "Coahuila de Zaragoza", "COA" },
                { "Colima", "COL" },
                { "Durango", "DGO" },
                { "México", "EM" },
                { "Guanajuato", "GTO" },
                { "Guerrero", "GRO" },
                { "Hidalgo", "HGO" },
                { "Jalisco", "JAL" },
                { "Michoacán de Ocampo", "MICH" },
                { "Morelos", "MOR" },
                { "Nayarit", "NAY" },
                { "Nuevo León", "NL" },
                { "Oaxaca", "OAX" },
                { "Puebla", "PUE" },
                { "Querétaro", "QRO" },
                { "Quintana Roo", "QR" },
                { "San Luis Potosí", "SLP" },
                { "Sinaloa", "SIN" },
                { "Sonora", "SON" },
                { "Tabasco", "TAB" },
                { "Tamaulipas", "TAM" },
                { "Tlaxcala", "TLAX" },
                { "Veracruz de Ignacio de la Llave", "VER" },
                { "Yucatán", "YUC" },
                { "Zacatecas", "ZAC" }

            };

            return estados.TryGetValue(nombreEstado, out string abreviatura) ? abreviatura : "Nombre de estado no válido";
        }
        private string NumReferenciaOperador()
        {
            DateTime FechaActual = DateTime.Now;
            return FechaActual.ToString("ITNS dd MM yyyy HH mm ss ");
        }
        private string CreateRFC(string Nombre, string ApPaterno, string ApMaterno, DateTime FechaNacimiento)
        {
            var rfc = RfcBuilder.ForNaturalPerson()
                                .WithName(Nombre)
                                .WithFirstLastName(ApPaterno)
                                .WithSecondLastName(ApMaterno)
                                .WithDate(FechaNacimiento.Year, FechaNacimiento.Month, FechaNacimiento.Day)
                                .Build();
            return rfc.ToString();
        }
        #endregion

        #region PrivateClass
        private class ConfigBuro
        {
            public string CodPais { get; set; }
            public string IndicadorEspecialDomicilio { get; set; }

            public string TipoDomicilio { get; set; }

            public string ClavePais { get; set; }
            public string ClaveUnidadMonetaria { get; set; }
            public string IdentificadorBuro { get; set; }
            public string Idioma { get; set; }

            public string ImporteContrato { get; set; }

            public string ProductoRequerido { get; set; }

            public string TipoConsulta { get; set; }

            public string TipoContrato { get; set; }
        }

        private class DataClient
        {
            public string Ciudad { get; set; }
            public string DirColonia { get; set; }
            public string CP { get; set; }
            public string Direccion { get; set; }
            public string DirEstado { get; set; }
            public string Nombre { get; set; }
            public string ApPaterno { get; set; }
            public string ApMaterno { get; set; }
            public string FechaNacimiento { get; set; }
            public string RFC { get; set; }
        }

        private class ReponseScoreVM
        {
            public RespuestaBuroVM respuesta { get; set; }
        }
        private class RespuestaBuroVM
        {
            public PersonaBuroVM persona { get; set; }
        }
        private class PersonaBuroVM
        {
            public List<ScoreBuroCreditoVM> scoreBuroCredito { get; set; }
        }
        public class ScoreBuroCreditoVM
        {
            public decimal valorScore { get; set; }
        }
        #endregion

    }

}
