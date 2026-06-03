using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.MetaMap;
using ITNS.ERP.Services.Credit.Helpers.MetaMap;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IMetaMapService
    {
        //Realiza la inserción a la tabla Cre_MetaMapReferencia, si el modelo recibido es null genera una nueva referencia, caso contrario se actualiza el Verification_Id de la referencia recibida
        MetaMapReferenciaVM InsertCreMetaMapReferencia(int SucursalId_FK, int Created_User, MetaMapReferenciaVM mapReferenciaVM,bool isBiometricVerificationId = true);

        //Obtiene enum de metamap por el tipo de evento o tipo de id
        Cre_MetaMapEnums GetMetaMapEnum(string EventOrIdType);

        //Obtiene los datos de verificacion de metamap
        ResultVerificationsVM GetResultVerifications(string Verification_Id);

        //Obtiene el configuration id de metamap para generar script dinamico para el workflow de video de consentimiento.
        string GetConfigurationId(MetaMapCreditInfoVM metaMapCreditInfoVM, int? UserId = 1);

        // Realiza la descarga de la media de metamap
        byte[] GetVerificationMedia(string url);
        //Obtiene los datos de las referencias de las verificaciones exitosas
        List<MetaMapReferenceInfoLogVM> GetVerifiedMetamapLogsByDate(DateTime date);
    }
    public class MetaMapService : IMetaMapService
    {

        #region Properties
        private readonly string ApiBase = "https://api.prod.metamap.com";
        private readonly string LoginURL =   "/oauth/";
        private readonly string ApiUserName = "66cd03939ee067001de7447d";
        private readonly string ApiPassword = "E7LPRAWHEOOCVDNFO3TTWIFZQWKSBLPR";

        private const string NATIONAL_ID = "national-id";
        private const string CREDENCIAL_VOTAR = "credencial-para-votar";
        private const string LANGUAGE = "es-MX";
        private const string MEXICAN_CURP_VALIDATION="mexican-curp-validation";

        private readonly Dictionary<string, Cre_MetaMapEnums> keyValueEnum;
        Random rd = new Random();
        #endregion

        #region constructor

        public MetaMapService()
        {
            keyValueEnum = new Dictionary<string, Cre_MetaMapEnums>()
            {
                {"document-reading",Cre_MetaMapEnums.LecturaDocumentos},
                {"verification_inputs_completed",Cre_MetaMapEnums.VerificacionCompletada},
                {"verified",Cre_MetaMapEnums.ClienteVerificado},
                {"reviewNeeded",Cre_MetaMapEnums.ClienteRevisionNecesaria},
                {"rejected",Cre_MetaMapEnums.ClienteRechazado},
                {"running",Cre_MetaMapEnums.ClienteRevisionEnProceso},
                {"pending",Cre_MetaMapEnums.ClienteRevisionPendiente},
                {"deleted",Cre_MetaMapEnums.ClienteVerificacionEliminada},
                {"postponed",Cre_MetaMapEnums.ClienteVerificacionPospuesta},
                {"reviewRunning",Cre_MetaMapEnums.ClienteRevisionVerificacionEnProceso}
            };
        }

        #endregion

        public MetaMapReferenciaVM InsertCreMetaMapReferencia(int SucursalId_FK, int Created_User, MetaMapReferenciaVM mapReferenciaVM, bool isBiometricVerificationId = true)
        {


            using (ERPContext _context = new ERPContext())
            {
                if (mapReferenciaVM == null)
                {
                    Cre_MetaMapReferencia creMetaMapReferencia = new Cre_MetaMapReferencia();
                    MetaMapReferenciaVM metaMapReferenciaVM = new MetaMapReferenciaVM();
                    int maxCreMetaMapReferenciaId = _context.CreMetaMapReferencia.Max(x => (int?)x.Id) ?? 0;
                    int newId = maxCreMetaMapReferenciaId + 1;
                    string randomReferencia = GenerateString(256);

                    creMetaMapReferencia.Id = newId;
                    creMetaMapReferencia.Referencia = randomReferencia;
                    creMetaMapReferencia.SucursalId_FK = SucursalId_FK;
                    creMetaMapReferencia.Created_User = Created_User;
                    creMetaMapReferencia.Created_Date = DateTime.Now;

                    _context.CreMetaMapReferencia.Add(creMetaMapReferencia);
                    _context.SaveChanges();

                    metaMapReferenciaVM.Id = newId;
                    metaMapReferenciaVM.Referencia = randomReferencia;

                    return metaMapReferenciaVM;
                }
                else
                {

                    Cre_MetaMapReferencia creMetaMapReferencia = _context.CreMetaMapReferencia.FirstOrDefault(x => x.Id == mapReferenciaVM.Id && x.Referencia == mapReferenciaVM.Referencia);

                    creMetaMapReferencia.Modified_Date = DateTime.Now;
                    creMetaMapReferencia.Modified_User = Created_User;

                    if(isBiometricVerificationId)
                        creMetaMapReferencia.MetaMapVerification_Id = mapReferenciaVM.VerificationId;
                    else
                        creMetaMapReferencia.MetaMapVerificationVideoAgreement_Id = mapReferenciaVM.VerificationId;

                    _context.SaveChanges();

                    return mapReferenciaVM;
                }
            }

        }

        public ResultMetaMapVM GetDocumentReading(int MetaMapReferencia_Id, string MetaMapReferencia_Referencia)
        {
            using (ERPContext _context = new ERPContext())
            {
                var creMetaMapReferencia = _context.CreMetaMapReferencia.FirstOrDefault(x => x.Id == MetaMapReferencia_Id && x.Referencia == MetaMapReferencia_Referencia);

                if (creMetaMapReferencia == null)
                {
                    throw new ArgumentException(Localization.Resource.NotFound);
                }

                var creMetaMapTransaccion = _context.CreMetaMapTransacciones.FirstOrDefault(x => x.MetaMapReferenciaId_FK == MetaMapReferencia_Id && x.Tipo == (int)Cre_MetaMapEnums.LecturaDocumentos);

                var info = JsonConvert.DeserializeObject<ResultMetaMapVM>(creMetaMapTransaccion.Info);

                return info;
            }
        }


        public ResultVerificationsVM GetResultVerifications(string Verification_Id)
        {
            using (ERPContext _context = new ERPContext())
            {
                Cre_MetaMapTransacciones creMetaMapTransacciones = new Cre_MetaMapTransacciones();
                Cre_MetaMapLog creMetaMapLogRequest = new Cre_MetaMapLog();
                Cre_MetaMapLog creMetaMapLogResponse = new Cre_MetaMapLog();
                try
                {
                    if (string.IsNullOrWhiteSpace(Verification_Id))
                    {
                        return null;
                    }

                    LoginVM loginVM = GetTokenLogin();
                    MetaMap metaMap = new MetaMap(loginVM.access_token, ApiBase);

                    var result = metaMap.GetVerificationData(Verification_Id);
                    ResultVerificationsVM resultVerificationsVM = JsonConvert.DeserializeObject<ResultVerificationsVM>(result);

                    creMetaMapLogResponse.AddMetaMapLog(result, 1,resultVerificationsVM);
                    creMetaMapTransacciones.AddMetaMapTransaccion(1, DateTime.Now, Verification_Id, 0, 0, 1);
                    _context.CreMetaMapLog.Add(creMetaMapLogResponse);
                    _context.CreMetaMapTransacciones.Add(creMetaMapTransacciones);
                    _context.SaveChanges();



                    var infoIne = resultVerificationsVM.documents.FirstOrDefault(x => x.type == NATIONAL_ID && x.subtype == CREDENCIAL_VOTAR && x.fields != null);

                    if (infoIne != null)
                    {
                        resultVerificationsVM.CURP = infoIne.fields?.curp?.value;
                        resultVerificationsVM.Direccion = infoIne.fields?.address?.value;
                        resultVerificationsVM.FechaNacimiento = (infoIne.fields?.dateOfBirth?.value == null)?DateTime.MinValue: DateTime.Parse(infoIne.fields.dateOfBirth.value);
                        resultVerificationsVM.NumeroIne = infoIne.fields?.cde?.value;
                        resultVerificationsVM.FechaEmision = (infoIne.fields?.emissionDate?.value ==null)?DateTime.MinValue:DateTime.Parse(infoIne.fields.emissionDate.value);
                        resultVerificationsVM.FechaExipracion = (infoIne.fields?.expirationDate?.value ==null)?DateTime.MinValue:DateTime.Parse(infoIne.fields.expirationDate.value);
                        resultVerificationsVM.Apellidos = infoIne.fields?.surname?.value;
                        resultVerificationsVM.IneFrente = infoIne.photos?.FirstOrDefault();
                        resultVerificationsVM.IneReverso = infoIne.photos?.LastOrDefault();
                        resultVerificationsVM.Sexo = infoIne.fields?.sex?.value;
                        resultVerificationsVM.CodigoPostal = infoIne.fields?.postalCode?.value;
                    }

                    var curpStep = resultVerificationsVM.steps.FirstOrDefault(x => x.id == MEXICAN_CURP_VALIDATION && x.data != null);

                    if (curpStep != null)
                    {
                        resultVerificationsVM.Nombres = curpStep?.data?.name;
                        resultVerificationsVM.ApellidoPaterno = curpStep?.data?.surname;
                        resultVerificationsVM.ApellidoMaterno = curpStep?.data?.secondSurname;
                    }

                    resultVerificationsVM.EstatusVerificacion = GetMetaMapEnum(resultVerificationsVM.identity.status);

                    return resultVerificationsVM;
                }
                catch (Exception ex)
                {
                    creMetaMapLogResponse.AddMetaMapLog(ex.Message, 1);
                    creMetaMapTransacciones.AddMetaMapTransaccion(1, DateTime.Now, Verification_Id, 0, 0, 1);
                    _context.CreMetaMapLog.Add(creMetaMapLogResponse);
                    _context.CreMetaMapTransacciones.Add(creMetaMapTransacciones);
                    _context.SaveChanges();
                    throw new ArgumentException(ex.Message);
                }
            }
        }

        public string GetConfigurationId(MetaMapCreditInfoVM metaMapCreditInfoVM, int? UserId = 1)
        {
            try
            {
                if (metaMapCreditInfoVM == null)
                {
                    return null;
                }

                LoginVM loginVM = GetTokenLogin();
                MetaMap metaMap = new MetaMap(loginVM.access_token, ApiBase);
                string videoAgreementScript = string.Empty;
                CreParametros creParametros;

                using (ERPContext _context = new ERPContext())
                {
                    creParametros = _context.CreParametros.FirstOrDefault(x => x.Nombre == "ScriptVideoAgreementMetaMap" && x.Activo);
                }
                if (creParametros==null)
                {
                    return null;
                }
                videoAgreementScript = creParametros.Valor;

                videoAgreementScript = videoAgreementScript.Replace("[Nombre]", metaMapCreditInfoVM.Nombre);
                videoAgreementScript = videoAgreementScript.Replace("[NumeroCredito]", metaMapCreditInfoVM.NumeroCredito);
                videoAgreementScript = videoAgreementScript.Replace("[Monto]", metaMapCreditInfoVM.Monto.ToString("n2"));

                MetaMapOnDemandConfigurationVM mapOnDemandConfigurationVM = new MetaMapOnDemandConfigurationVM();
                mapOnDemandConfigurationVM.videoAgreement.script = videoAgreementScript;
                mapOnDemandConfigurationVM.videoAgreement.language = LANGUAGE;

                var result = metaMap.GetConfigurationId(mapOnDemandConfigurationVM);

                ResponseOnDemandConfigurationVM responseOnDemandConfigurationVM = JsonConvert.DeserializeObject<ResponseOnDemandConfigurationVM>(result);

                return responseOnDemandConfigurationVM.configurationId;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public byte[] GetVerificationMedia(string url)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(url))
                {
                    return null;
                }

                MetaMap metaMap = new MetaMap(null, null);

                var response = metaMap.GetVerificationMedia(url);
                return response;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }


        public string GenerateString(int stringLength)
        {
            const string allowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789!@$?_-";
            char[] chars = new char[stringLength];

            for (int i = 0; i < stringLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        public Cre_MetaMapEnums GetMetaMapEnum(string EventOrIdType)
        {
            return keyValueEnum.TryGetValue(EventOrIdType, out Cre_MetaMapEnums metaMapEnum) ? metaMapEnum : throw new ArgumentException();
        }

        public LoginVM GetTokenLogin()
        {
            var client = new RestClient(ApiBase);

            string basicAuth = "Basic " + Convert.ToBase64String(System.Text.Encoding.Default.GetBytes(ApiUserName + ":" + ApiPassword));

            var request = new RestRequest(LoginURL,Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Authorization", basicAuth);
            request.AddParameter("Username", ApiUserName);
            request.AddParameter("Password", ApiPassword);
            request.AddParameter("grant_type", "client_credentials");


            var response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var dataLogin = JsonConvert.DeserializeObject<LoginVM>(response.Content);
                return dataLogin;
            }
            else
            {
                throw new ArgumentException($"Error al obtener el token: {response.StatusCode} - {response.ErrorMessage}");
            }
        }

        public List<MetaMapReferenceInfoLogVM> GetVerifiedMetamapLogsByDate(DateTime date)
        {
            List<MetaMapReferenceInfoLogVM> metmapLista = new List<MetaMapReferenceInfoLogVM>();

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var metmapLogs = _context.CreMetaMapLog.AsNoTracking()
                                                       .Where(x => DbFunctions.TruncateTime(x.Created_Date) == date.Date && x.Info.StartsWith("{"))
                                                       .Select(x => new
                                                       {
                                                           x.Id,
                                                           x.Created_Date,
                                                           x.Info
                                                       }).ToList()
                                                       .Select(x => new
                                                       {
                                                           x.Created_Date,
                                                           jsonInfo = JsonConvert.DeserializeObject<MetaMapLogResponseVM>(x.Info)
                                                       })
                                                       .Where(x => x.jsonInfo?.MetaData?.Id != null && x.jsonInfo.Flow.Id == "66cfa12d2cfa22001c756205") // Customer onboarding
                                                       .GroupBy(x => x.jsonInfo.MetaData.Id)
                                                       .Select(g =>
                                                       {
                                                           var latest = g.OrderByDescending(x => x.Created_Date).First();
                                                           return new
                                                           {
                                                               Id = g.Key,
                                                               Status = latest.jsonInfo.Identity.status,
                                                               LastLogDate = latest.Created_Date
                                                           };
                                                       }).ToList();
                    var metamapReferenciaids = metmapLogs.Select(x => x.Id).ToList();

                    var creMetaMapReferencia = _context.CreMetaMapReferencia
                        .AsNoTracking()
                        .Where(m => metamapReferenciaids.Contains(m.Id))
                        .Select(m => new
                        {
                            m.Id,
                            m.Referencia,
                            m.SucursalId_FK,
                            m.MetaMapVerification_Id
                        }).ToLookup(m => m.Id);

                    var result = metmapLogs
                        .SelectMany(l =>
                        {
                            var referencias = creMetaMapReferencia[l.Id];

                            var metaRef = referencias
                            .GroupBy(m => new { m.Id, m.SucursalId_FK })
                            .Select(g => new
                            {
                                metaMapRefId = g.First()
                            });


                            return metaRef.Select(meta => new MetaMapReferenceInfoLogVM
                            {
                                MetamapReferenceId = meta.metaMapRefId.Id,
                                MetamapReference = meta.metaMapRefId?.Referencia,
                                WarehouseId = meta.metaMapRefId?.SucursalId_FK,
                                VerificationStatus = l?.Status
                            });
                        }).ToList();
                    metmapLista.AddRange(result);
                }
            }
            catch (Exception){ }

            return metmapLista;
        }


    }

    #region enum

    public enum Cre_MetaMapEnums
    {
        LecturaDocumentos = 01,
        VerificacionCompletada = 02,
        ClienteVerificado =03,
        ClienteRevisionNecesaria = 04,
        ClienteRechazado = 05,
        ClienteRevisionEnProceso=06,
        ClienteRevisionPendiente = 07,
        ClienteVerificacionEliminada = 08,
        ClienteVerificacionPospuesta = 09,
        ClienteRevisionVerificacionEnProceso=10
    }

    #endregion
}
