using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{

    public class KCSBaseResultVM
    {
        public bool SaveSignedAccessToken { get; set; }
        public string SignedAccessToken { get; set; }
        public string ClientIdentifierTokenExpiry { get; set; }
        public string ResponseApiJsonToken { get; set; }
        public string ErrorMessage { get; set; }
    }

    #region Api
    public class KCSAccessTokenResquestApiVM
    {
        public string base64EncodedStringPublicKey { get; set; }
        public string clientIdentifierJwt { get; set; }
        public int validityForAccessTokenInMinutes { get; set; }

    }

    public class KCSAccessTokenResponseApiVM
    {
        public string accessToken { get; set; }
    }
    #endregion

}
