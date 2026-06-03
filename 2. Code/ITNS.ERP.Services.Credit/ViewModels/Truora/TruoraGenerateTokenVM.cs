using ITNS.ERP.Services.Credit.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{

    public class TruoraTokenResponseVM
    {
        public string ApiKey { get; set; }
        public string ProcessId { get; set; }

    }

    public class TruoraGenerateProcessResponseVM
    {
        public string UrlProcess { get; set; }
        public string Base64QrProcess { get; set; }
        public string ProcessId { get; set; }

    }

    public class TruoraGenerateProcessParamsVM
    {
        public TruoraGenerateProcessType TruoraGenerateProcessType { get; set; }
        public int WareHouseId { get; set; } = 1;
        public int CreatedUser { get; set; } = 1;
    }

    #region API
    public class TruoraGenerateTokenApiRequestVM
    {
        public string key_type { get; set; }
        public string api_key_version { get; set; }
        public string country { get; set; }
        public string grant { get; set; }
        public string redirect_url { get; set; }
        public string flow_id { get; set; }
        public string account_id { get; set; }
        public string key_name { get; set; }
        public string phone { get; set; }
        public string emails { get; set; }
    }

    public class TruoraGenerateTokenApiResponseVM
    {
        public string api_key { get; set; }
        public string message { get; set; }
    }

    public class TruoraPayloadTokenApiResponseVM
    {
        public string account_id { get; set; }
        public string additional_data { get; set; }
        public string client_id { get; set; }
    }

    public class TruoraPayloadTokenAdditionalDataApiResponseVM
    {
        public string country { get; set; }
        public string flow_id { get; set; }
        public string redirect_url { get; set; }
        public string process_id { get; set; }
    }
    #endregion

}
