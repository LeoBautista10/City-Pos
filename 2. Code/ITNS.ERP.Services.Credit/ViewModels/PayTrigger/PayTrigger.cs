using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{
    public class PayTrigger
    {
        private readonly string _ApiBase;
        private readonly string _ApiURL;
        private readonly string _ApiSign;

        private readonly string ApiHeaderSign = "Sign";

        public PayTrigger(string apiBase, string apiSign, string apiURL)
        {
            _ApiBase = apiBase;
            _ApiSign = apiSign;
            _ApiURL = apiURL;
        }

        public RestResponse ExecuteRequest(Method method, string apiURL, dynamic json = null)
        {
            RestClient restClient = new RestClient(_ApiBase);
            RestRequest restRequest = new RestRequest(apiURL, method);

            restRequest.AddHeader(ApiHeaderSign, _ApiSign);

            if (json != null)
            {
                string serializedJson = JsonConvert.SerializeObject(json,new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore});
                restRequest.AddParameter("application/json", serializedJson, ParameterType.RequestBody);
            }

            var response = restClient.Execute(restRequest);



            return (RestResponse)response;
        }


        public RestResponse PreEnroll(PayTriggerPreEnrollInputApiRequestVM payTriggerInput)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiURL, payTriggerInput);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorException = ex };
            }
        }

        public RestResponse Unenroll(PayTriggerUnenrollApiRequestVM payTriggerUnenrollRequest)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiURL, payTriggerUnenrollRequest);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorException = ex };
            }
        }

        public RestResponse ChangeRepaymentStatus(PayTriggerChangeRepaymentApiRequestVM payTriggerChangeRepaymentRequest)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiURL, payTriggerChangeRepaymentRequest);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorException = ex };
            }
        }

        public RestResponse RemoveDeviceLock(PayTriggerRemoveDeviceLockApiRequestVM payTriggerRemoveDeviceLockRequest)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiURL, payTriggerRemoveDeviceLockRequest);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorException = ex };
            }
        }

        public RestResponse PushMessage(PayTriggerPushMessageApiRequestVM payTriggerPushMessageRequest)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiURL, payTriggerPushMessageRequest);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorException = ex };
            }
        }

        public RestResponse QueryDeviceLockStatus(PayTriggerQueryDeviceLockStatusApiRequestVM payTriggerQueryDeviceLockStatusRequest)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiURL, payTriggerQueryDeviceLockStatusRequest);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorException = ex };
            }
        }


    }
}
