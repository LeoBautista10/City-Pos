using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Trustonic
{
    public class Trustonic
    {
        private readonly string DeviceInfoUrl = "/api/v1/query/devices";
        private readonly string NotifyUrl = "/api/v1/device/notify";
        private readonly string LockUrl = "/api/v1/device/lock";
        private readonly string UnlockUrl = "/api/v1/device/unlock";
        private readonly string ReleaseUrl = "/api/v1/device/release";
        private readonly string UploadUrl = "/api/v1/inventory/upload";
        private readonly string ActivateServiceUrl = "/api/v1/service/activate";
        private readonly string UploadStatusUrl = "/api/v1/inventory?uploadID=";
        private readonly string LockMessageUrl = "/api/v1/device/lockMessage";

        private readonly string _ApiToken;
        private readonly string _ApiBase;

        public Trustonic(string ApiToken, string ApiBase)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
        }

        public RestResponse ExecuteRequest(Method method, string apiURL, dynamic requestJson = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);
                request.AddHeader("Authorization", "Bearer " + _ApiToken);

                var json = JsonConvert.SerializeObject(requestJson);
                request.AddParameter("application/json", json, ParameterType.RequestBody);

                var response = client.Execute(request);

                return (RestResponse)response;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }


        public RestResponse DeviceInfo(TrustonicDeviceInfoVM trustonicDeviceInfoVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, DeviceInfoUrl, trustonicDeviceInfoVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Info: " + ex.Message, ex);
            }
        }

        public RestResponse Notify(TrustonicNotifyVM notifyVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, NotifyUrl, notifyVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Notify: " + ex.Message, ex);
            }
        }

        public RestResponse Lock(TrustonicLockVM lockVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, LockUrl, lockVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Lock: " + ex.Message, ex);
            }
        }

        public RestResponse Unlock(TrustonicUnlockVM unlockVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, UnlockUrl, unlockVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Unlock: " + ex.Message, ex);
            }
        }

        public RestResponse Release(TrustonicReleaseVM releaseVM)
        {
            try
            {
                return ExecuteRequest(Method.PUT, ReleaseUrl, releaseVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Release: " + ex.Message, ex);
            }
        }

        public RestResponse UploadDevices(TrustonicUploadDevicesVM uploadDevicesVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, UploadUrl, uploadDevicesVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Upload: " + ex.Message, ex);
            }
        }

        public RestResponse UploadStatus(int uploadID)
        {
            try
            {
                return ExecuteRequest(Method.GET, UploadStatusUrl + uploadID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Upload status: " + ex.Message, ex);
            }
        }

        public RestResponse LockMessage(TrustonicLockMessageVM lockMessageVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, LockMessageUrl, lockMessageVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error LockMessage: " + ex.Message, ex);
            }
        }


    }
}
