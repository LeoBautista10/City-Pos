using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Cincel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/Cincel")]

    public class CincelController : BaseAPIController
    {
        #region Properties
        private static readonly string BaseApi = "https://api.cincel.digital/v3";
        private static readonly string Username = "wodot42200@egela.com";
        private static readonly string Password = "Pacoelchato123";

        #endregion
        #region Constructor
        public CincelController(
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        #endregion
        #region Actions
        [HttpPost]
        [AllowAnonymous]
        [Route("GetIdentityVerification")]
        public HttpResponseMessage GetIdentityVerification(string CURP)
        {
            try
            {
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataIdentityVerification = cincel.IdentityVerification(CURP);
                return Request.CreateResponse(HttpStatusCode.OK,DataIdentityVerification);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("GetRFCbyCURP")]
        public HttpResponseMessage GetRFCbyCURP(string CURP)
        {
            try
            {
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataRFCbyCURP = cincel.SearchRFCbyCURP(CURP);
                dynamic data = JsonConvert.DeserializeObject(DataRFCbyCURP);
                string RFC = data.rfc;
                return Request.CreateResponse(HttpStatusCode.OK, RFC);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("GetBlackList")]
        public HttpResponseMessage GetBlackList(string RFC)
        {
            try
            {
                string DeleteLast3Digist = RFC.Substring(0, RFC.Length - 3);
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataBlackList = cincel.BlackListRFC(DeleteLast3Digist);

                return Request.CreateResponse(HttpStatusCode.OK,DataBlackList);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("GetNSSbyCURP")]
        public HttpResponseMessage GetNSSbyCURP(string CURP)
        {
            try
            {
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataNSSbyCURP = cincel.NSSbyCURP(CURP);
                return Request.CreateResponse(HttpStatusCode.OK,DataNSSbyCURP);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("GetJobHistorybyCURPandNSS")]
        public HttpResponseMessage GetJobHistorybyCURPandNSS(string CURP,string NSS)
        {
            try
            {
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataJobHistorybyCURPandNSS = cincel.JobHistorybyCURPandNSS(CURP,NSS);
                return Request.CreateResponse(HttpStatusCode.OK, DataJobHistorybyCURPandNSS);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("GetLegalRecordsbyCURP")]
        public HttpResponseMessage GetLegalRecordsbyCURP(string CURP)
        {
            try
            {
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataLegalRecordsbyCURP = cincel.LegalRecordsbyCURP(CURP);
                return Request.CreateResponse(HttpStatusCode.OK, DataLegalRecordsbyCURP);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }

       
        [HttpPost]
        [AllowAnonymous]
        [Route("GetValidateINE")]
        public HttpResponseMessage GetValidateINE(string MRZ)
        {
            try
            {
                Cincel cincel = new Cincel(GenerateBearerToken(), BaseApi);
                var DataValidateINE = cincel.ValidateINE(MRZ);
                return Request.CreateResponse(HttpStatusCode.OK, DataValidateINE);
            }
            catch (Exception ex)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
            }
        }
        #endregion
        #region Privates
        private string GenerateBasicAuth()
        {
            var BasicAuth = System.Text.Encoding.UTF8.GetBytes($"{Username}:{Password}");
            string EncodeBasicAuth = System.Convert.ToBase64String(BasicAuth);
            return EncodeBasicAuth;
        }
        private string GenerateBearerToken()
        {
            GenerateTokenCincel Token = new GenerateTokenCincel(GenerateBasicAuth(), BaseApi);
            string TokenCincel = Token.GenerateToken();
            return TokenCincel;
        }
        #endregion
    }
}
