using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.HeyBankConfig;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Create;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank
{
    public class HeyBank
    {
        private readonly string _ApiKey;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        private readonly string _ApiUrlAuthentication;


        public HeyBank(string ApiKey, string ApiBase, string ApiUrl,string ApiUrlAuthentication = null)
        {
            _ApiKey = ApiKey;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
            _ApiUrlAuthentication = ApiUrlAuthentication;
        }
        #region SendRequests
        private HeyApiResultVM SendRequestToken<T>(T Request, X509Certificate2 Certificate, string Cookie)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {

                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { Certificate }
                };

                var request = new RestRequest(_ApiUrl, Method.POST);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddHeader("Cookie", Cookie);

                foreach (var prop in typeof(T).GetProperties())
                {
                    var value = prop.GetValue(Request)?.ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        request.AddParameter(prop.Name, value);
                    }
                }

                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }

        private HeyApiResultVM SendRequestQueries(HeyBankConfigVM ConfigStatus, object parameters = null, int? B_Option = null)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {

                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { ConfigStatus.Certificate2 }
                };

                var request = new RestRequest(_ApiUrl, Method.GET);
                if (parameters != null)
                {
                    foreach (var prop in parameters.GetType().GetProperties())
                    {
                        var value = prop.GetValue(parameters);
                        if (value != null)
                        {
                            request.AddQueryParameter(prop.Name, value.ToString());
                        }
                    }
                }
                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", ConfigStatus.B_Application);
                request.AddHeader("b-transaction", ConfigStatus.B_Transaction);
                request.AddHeader("Cookie", ConfigStatus.Cookie);
                if (B_Option.HasValue)
                    request.AddHeader("B-Option", B_Option.ToString());


                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }
        private HeyApiResultVM SendRequestCreate(string Request, HeyBankConfigVM Config,string B_Authentication_Code = null, int? B_Option = null)
        {
            HeyApiResultVM result = new HeyApiResultVM();
            try
            {
                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { Config.Certificate2 }
                };

                var request = new RestRequest(_ApiUrl, Method.POST);

                var requestHeadersList = new List<string>
                {
                    $"Authorization: Bearer {_ApiKey}",
                    $"Accept: application/json",
                    $"Content-Type: application/json",
                    $"Accept-Charset: UTF-8",
                    $"B-Application: {Config.B_Application}",
                    $"b-transaction: {Config.B_Transaction}",
                    $"Cookie: {Config.Cookie}"
                };
                string requestHeaders = string.Join("\n", requestHeadersList);

                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", Config.B_Application);
                request.AddHeader("b-transaction", Config.B_Transaction);
                request.AddHeader("Cookie", Config.Cookie);
                if (B_Authentication_Code != null)
                    request.AddHeader("B-Authentication-Code", B_Authentication_Code);

                if (B_Option.HasValue)
                    request.AddHeader("B-Option", B_Option.ToString());

                request.AddParameter("application/json", Request, ParameterType.RequestBody);

                var response = client.Execute(request);

                var responseHeaders2 = string.Join("\n", response.Headers.Select(h => $"{h.Name}: {h.Value}"));

                var locationHeader = response.Headers
                    .FirstOrDefault(h => h.Name.Equals("Location", StringComparison.OrdinalIgnoreCase));

                if (locationHeader != null)
                {
                    result.Location = locationHeader.Value?.ToString();
                }
                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }

        private HeyApiResultVM SendRequestUpdate(string Request, HeyBankConfigVM Config)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {

                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { Config.Certificate2 }
                };

                var request = new RestRequest(_ApiUrl, Method.PATCH);

                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", Config.B_Application);
                request.AddHeader("b-transaction", Config.B_Transaction);
                request.AddHeader("Cookie", Config.Cookie);


                request.AddParameter("application/json", Request, ParameterType.RequestBody);

                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }
        private HeyApiResultVM SendRequestDelete(HeyBankConfigVM Config,string Request = null)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {

                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { Config.Certificate2 }
                };

                var request = new RestRequest(_ApiUrl, Method.DELETE);

                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", Config.B_Application);
                request.AddHeader("b-transaction", Config.B_Transaction);
                request.AddHeader("Cookie", Config.Cookie);

                if (Request!=null)
                    request.AddParameter("application/json", Request, ParameterType.RequestBody);


                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }
        private HeyApiResultVM SendRequestStatus(HeyBankConfigVM ConfigStatus, TypeStatusOption typeStatusOption)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {
                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { ConfigStatus.Certificate2 }
                };

                var request = new RestRequest(_ApiUrl, Method.OPTIONS);
                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", ConfigStatus.B_Application);
                request.AddHeader("b-transaction", ConfigStatus.B_Transaction);
                request.AddHeader("B-Option", ((int)typeStatusOption).ToString());
                request.AddHeader("Cookie", ConfigStatus.Cookie);

                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }
        private HeyApiResultVM SendRequestAuthentication(HeyBankConfigVM ConfigStatus)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {

                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { ConfigStatus.Certificate2 }
                };

                var request = new RestRequest(_ApiUrlAuthentication, Method.GET);

                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", ConfigStatus.B_Application);
                request.AddHeader("b-transaction", ConfigStatus.B_Transaction);
                request.AddHeader("Cookie", ConfigStatus.Cookie);

                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }
        private HeyApiResultVM SendRequestSummary(HeyBankConfigVM ConfigStatus)
        {
            HeyApiResultVM result = new HeyApiResultVM();

            try
            {

                var client = new RestClient(_ApiBase)
                {
                    ClientCertificates = new X509CertificateCollection { ConfigStatus.Certificate2 }
                };

                var request = new RestRequest(_ApiUrl, Method.GET);

                request.AddHeader("Authorization", $"Bearer {_ApiKey}");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Accept-Charset", "UTF-8");
                request.AddHeader("B-Application", ConfigStatus.B_Application);
                request.AddHeader("b-transaction", ConfigStatus.B_Transaction);
                request.AddHeader("Cookie", ConfigStatus.Cookie);

                var response = client.Execute(request);

                result.Content = response.Content;
                result.Estatus = response.StatusCode;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Hey Banco Api Error: " + ex.Message, ex);
            }
        }

        #endregion

        #region Token
        public HeyApiResultVM Get_Token(HeyBankTokenRequestVM HeyBankToken, X509Certificate2 Certificate, string Cookie)
        {
            return SendRequestToken(HeyBankToken, Certificate, Cookie);
        }

        #endregion

        #region Authentication
        public HeyApiResultVM Get_CodeOTP(HeyBankConfigVM Config)
        {
            return SendRequestAuthentication(Config);
        }
        #endregion

        #region DATR

        #region Accounts
        public HeyApiResultVM DATR_Accounts_GetAll(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM DATR_Accounts_Statements(HeyBankConfigVM Config, TypeDocument TypeDocument, DateTime Fecha)
        {
            return SendRequestQueries(Config, new { month = (int)Fecha.Month, year = FormatDateOnly(Fecha) }, (int)TypeDocument);
        }
        public HeyApiResultVM DATR_Accounts_Balances(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM DATR_Accounts_Transactions(HeyBankConfigVM Config, TypeMovements TypeMovements,
            DateTime DateStart, DateTime DateEnd, int Page, PageSize PageSize, SpeiTransactionType? Transaction)
        {
            int? safeTransaction = Transaction.HasValue ? (int?)Transaction.Value : null;

            return SendRequestQueries(Config, new
            {
                from = FormatDateTime(DateStart),
                to = FormatDateTime(DateEnd),
                NatureId = safeTransaction,
                size = (int)PageSize,
                page = Page
            }, (int)TypeMovements);
        }
        #endregion

        #region Consents
        public HeyApiResultVM DATR_Consents_GetAll(HeyBankConfigVM Config, ConsentType ConsentType)
        {
            return SendRequestQueries(Config,null, (int)ConsentType);

        }
        public HeyApiResultVM DATR_Consents_Create(string ConsentsCreate, HeyBankConfigVM Config)
        {
            return SendRequestCreate(ConsentsCreate, Config);
        }
        public HeyApiResultVM DATR_Consents_Delete(HeyBankConfigVM Config)
        {
            return SendRequestDelete(Config);

        }

        #endregion

        #endregion

        #region TAAS

        #region Accounts
        public HeyApiResultVM Accounts_GetAll(HeyBankConfigVM Config, StatusClabe? Status,string ClabeRequestId, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                statusId = Status,
                requestId = ClabeRequestId,
                page = safePage,
                size = safePageSize,
            });
        }
        public HeyApiResultVM Accounts_Create(string AccountsCreate, HeyBankConfigVM Config)
        {
            return SendRequestCreate(AccountsCreate, Config);
        }
        public HeyApiResultVM Accounts_Update(string AccountsUpdate, HeyBankConfigVM Config)
        {
            return SendRequestUpdate(AccountsUpdate, Config);
        }
        public HeyApiResultVM Accounts_Delete(string AccountsDelete, HeyBankConfigVM Config)
        {
            return SendRequestDelete(Config, AccountsDelete);
        }
        #endregion

        #region  Interbank Transfers
        public HeyApiResultVM TAAS_InterbankTransfers_GetAll(HeyBankConfigVM Config, DateTime from, DateTime to, OperationType? OperationType,
            TransactionStatus? TransactionStatus, string IssuerAccountId, TransactionType? TransactionType, int? page, PageSize? size)
        {
            int? safeTransactionStatus = TransactionStatus.HasValue ? (int?)TransactionStatus.Value : null;
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = size.HasValue ? (int?)size.Value : null;

            return SendRequestQueries(Config, new
            {
                from = FormatDateTime(from),
                to = FormatDateTime(to),
                operationTypeId = OperationType,
                statusId = safeTransactionStatus,
                issuerAccountId = IssuerAccountId,
                type = TransactionType,
                page = safePage,
                size = safePageSize
            });
        }

        public HeyApiResultVM TAAS_InterbankTransfers_GetById(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        #endregion

        #endregion

        #region VAAS

        #region Account Holder Validations
        public HeyApiResultVM VAAS_AccountValidations_Create(string ConfigurationCreate, HeyBankConfigVM Config, string OTP, TypeAccountsValidated TypeAccountsValidated)
        {
            return SendRequestCreate(ConfigurationCreate, Config, OTP, (int)TypeAccountsValidated);
        }
        public HeyApiResultVM VAAS_AccountValidations_GetAll(HeyBankConfigVM Config, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                page = safePage,
                size = safePageSize,
            });
        }
        #endregion

        #endregion

        #region DAAS

        #region Recipient Accounts
        public HeyApiResultVM DAAS_RecipientAccounts_GetAll(HeyBankConfigVM Config, string OwnerId, string RequestId, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                page = safePage,
                size = safePageSize,
                ownerId = OwnerId,
                requestId = RequestId,
            });
        }

        public HeyApiResultVM DAAS_RecipientAccounts_Create(string RecipientAccountsCreate, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(RecipientAccountsCreate, Config, OTP);
        }
        public HeyApiResultVM DAAS_RecipientAccounts_Update(string RecipientAccountsUpdate, HeyBankConfigVM Config)
        {
            return SendRequestUpdate(RecipientAccountsUpdate, Config);
        }
        public HeyApiResultVM DAAS_RecipientAccounts_Delete(string RecipientAccountsDelete, HeyBankConfigVM Config)
        {
            return SendRequestDelete( Config, RecipientAccountsDelete);
        }
        #endregion

        #region Interbank Transfers
        public HeyApiResultVM DAAS_InterbankTransfers_GetAll(HeyBankConfigVM Config, string AccountID, DAASTypeTransfer TypeTransfer, DateTime DateStart,
             DateTime DateEnd, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                accountID = AccountID,
                type = TypeTransfer,
                from = FormatDateTime(DateStart),
                to = FormatDateTime(DateEnd),
                page = safePage,
                size = safePageSize,
            });
        }

        public HeyApiResultVM DAAS_InterbankTransfers_Schedules_GetAll(HeyBankConfigVM Config, string AccountID, DAASTypeTransfer TypeTransfer, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                accountID = AccountID,
                type = TypeTransfer,
                page = safePage,
                size = safePageSize,
            });
        }
        public HeyApiResultVM DAAS_InterbankTransfers_GetById(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM DAAS_InterbankTransfers_Receipt(HeyBankConfigVM Config, DateTime TransferDate)
        {
            return SendRequestQueries(Config,new { transferDate = FormatDateTime(TransferDate) } );
        }

        public HeyApiResultVM DAAS_InterbankTransfers_Create(string InterbankTransfersCreate, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(InterbankTransfersCreate, Config, OTP);
        }
        public HeyApiResultVM DAAS_InterbankTransfers_Schedules_Create(string InterbankTransfersSchedulesCreate, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(InterbankTransfersSchedulesCreate, Config, OTP);

        }
        public HeyApiResultVM DAAS_InterbankTransfers_Schedules_Delete(HeyBankConfigVM Config)
        {
            return SendRequestDelete(Config);
        }
        #endregion

        #region Internal Transfers
        public HeyApiResultVM DAAS_InternalTransfers_GetAll(HeyBankConfigVM Config, string AccountID, DateTime DateStart,
            DateTime DateEnd, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                accountID = AccountID,
                from = FormatDateTime(DateStart),
                to = FormatDateTime(DateEnd),
                page = safePage,
                size = safePageSize,
            });
        }

        public HeyApiResultVM DAAS_InternalTransfers_GetById(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM DAAS_IntenalkTransfers_Receipt(HeyBankConfigVM Config, DateTime TransferDate)
        {
            return SendRequestQueries(Config, new { transferDate = FormatDateTime(TransferDate) });
        }

        public HeyApiResultVM DAAS_InternalTransfers_Create(string InternalTransfersCreate, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(InternalTransfersCreate, Config, OTP);
        }

        public HeyApiResultVM DAAS_InternalTransfers_Schedules_GetAll(HeyBankConfigVM Config, string AccountID, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                accountID = AccountID,
                page = safePage,
                size = safePageSize,
            });
        }

        public HeyApiResultVM DAAS_InternalTransfers_Schedules_Create(string InterbankTransfersSchedulesCreate, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(InterbankTransfersSchedulesCreate, Config, OTP);

        }
        public HeyApiResultVM DAAS_InternalTransfers_Schedules_Delete(HeyBankConfigVM Config)
        {
            return SendRequestDelete(Config);
        }



        #endregion

        #region Massive Operations
        public HeyApiResultVM DAAS_MassiveOperations_GetById(HeyBankConfigVM Config, DAASMassiveOperationsStatus Status, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                page = safePage,
                size = safePageSize,
                status = Status,

            });
        }
        public HeyApiResultVM DAAS_MassiveOperations_Create(string InternalTransfersCreate,DAASMassiveOperations MassiveOperation, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(InternalTransfersCreate, Config, OTP, (int)MassiveOperation);
        }
        #endregion
        #endregion

        #region CAAS


        #region Agreements

        public HeyApiResultVM CAAS_Agreements_GetAll(HeyBankConfigVM Config,string AccountNumberId)
        {
            return SendRequestQueries(Config, new { accountNumber = AccountNumberId});
        }
        public HeyApiResultVM CAAS_Agreements_Transactions_GetAll(HeyBankConfigVM Config, DateTime DateStart,
            DateTime DateEnd,
            int Page,
            PageSize PageSize)
        {
            if (Page <= 0) Page = 1;

            return SendRequestQueries(Config, new 
            {
                from = FormatDateTime(DateStart),
                to = FormatDateTime(DateEnd),
                page = Page,
                size = (int)PageSize
            });
        }

        #region Users
        public HeyApiResultVM CAAS_Agreements_Users_GetAll(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM CAAS_Agreements_Users_Create(string UsersCreate, HeyBankConfigVM Config,string CodeOTP)
        {
            return SendRequestCreate(UsersCreate, Config, CodeOTP);
        }
        public HeyApiResultVM CAAS_Agreements_Users_Update(string UsersUpdate, HeyBankConfigVM Config)
        {
            return SendRequestUpdate(UsersUpdate, Config);
        }
        public HeyApiResultVM CAAS_Agreements_Users_Delete(string UsersDelete, HeyBankConfigVM Config)
        {
            return SendRequestDelete(Config, UsersDelete);
        }
        #endregion

        #region Collections
        public HeyApiResultVM CAAS_Agreements_Collections_GetAll(HeyBankConfigVM Config, DateTime DateStart,
            DateTime DateEnd,
            int Page,
            PageSize PageSize,string Reference,string AccountNumber)
        {
            if (Page <= 0) Page = 1;

            return SendRequestQueries(Config, new
            {
                from = FormatDateTime(DateStart),
                to = FormatDateTime(DateEnd),
                page = Page,
                size = (int)PageSize,
                reference = Reference,
                accountNumber = AccountNumber,
            });
        }
        public HeyApiResultVM CAAS_Agreements_Collections_Create(string UsersCreate, HeyBankConfigVM Config, string CodeOTP)
        {
            return SendRequestCreate(UsersCreate, Config, CodeOTP);
        }
        #endregion

        #endregion

        #region Collection Links
        public HeyApiResultVM CAAS_CollectionLinks_GetAll(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM CAAS_CollectionLinks_Create(string CollectionLinks, HeyBankConfigVM Config)
        {
            return SendRequestCreate(CollectionLinks, Config);
        }
        #endregion

        #region Massive Operations
        public HeyApiResultVM CAAS_MassiveOperations_GetById(HeyBankConfigVM Config, DAASMassiveOperationsStatus Status, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                page = safePage,
                size = safePageSize,
                status = Status,

            });
        }
        public HeyApiResultVM CAAS_MassiveOperations_Create(string InternalTransfersCreate, DAASMassiveOperations MassiveOperation, HeyBankConfigVM Config, string OTP)
        {
            return SendRequestCreate(InternalTransfersCreate, Config, OTP, (int)MassiveOperation);
        }
        #endregion

        #endregion

        #region Configuration
        public HeyApiResultVM Configuration_GetAll(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }

        public HeyApiResultVM Configuration_Create(string ConfigurationCreate, HeyBankConfigVM Config,string OTP)
        {
            return SendRequestCreate(ConfigurationCreate, Config, OTP);
        }


        #endregion

        #region WebHooks
        public HeyApiResultVM WebHooks_Delete(HeyBankConfigVM Config)
        {
            return SendRequestDelete(Config);
        }

        public HeyApiResultVM RegistersWebhook(string RegistersWebhook, HeyBankConfigVM Config)
        {
            return SendRequestCreate(RegistersWebhook, Config);
        }
        public HeyApiResultVM Webhook_Update(string UpdateWebhook, HeyBankConfigVM Config)
        {
            return SendRequestUpdate(UpdateWebhook, Config);
        }
        public HeyApiResultVM WebHooks_GetAll(HeyBankConfigVM Config, int? page, PageSize? pageSize)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = pageSize.HasValue ? (int?)pageSize.Value : null;

            return SendRequestQueries(Config, new
            {
                page = safePage,
                size = safePageSize,
            });
        }

        public HeyApiResultVM WebHooks_GetById(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM WebHooks_Notification(HeyBankConfigVM Config, DateTime from, DateTime to, int? idEvent, int? page, PageSize? size)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = size.HasValue ? (int?)size.Value : null;

            return SendRequestQueries(Config, new
            {
                idEvent,
                from = FormatDateTime(from),
                to = FormatDateTime(to),
                page = safePage,
                size = safePageSize
            });
        }
        public HeyApiResultVM WebHooks_Events(HeyBankConfigVM Config, int? page, PageSize? size)
        {
            int safePage = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int? safePageSize = size.HasValue ? (int?)size.Value : null;

            return SendRequestQueries(Config, new
            {
                page = safePage,
                size = safePageSize
            });
        }
        public HeyApiResultVM WebHooks_Event(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }

        #endregion

        #region Catalogs
        public HeyApiResultVM Catalogs_GetAll(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        public HeyApiResultVM Catalogs_GetById(HeyBankConfigVM Config)
        {
            return SendRequestQueries(Config);
        }
        #endregion

        #region Status
        public HeyApiResultVM Status(HeyBankConfigVM ConfigStatus, TypeStatusOption B_Option)
        {
            return SendRequestStatus(ConfigStatus, B_Option);
        }
        #endregion

        #region Status
        public HeyApiResultVM Summary(HeyBankConfigVM ConfigStatus)
        {
            return SendRequestSummary(ConfigStatus);
        }
        #endregion


        #region Privates
        public static string FormatDateTime(DateTime? Fecha)
        {
            if (Fecha != null)
                return Fecha.Value.ToString("yyyy-MM-dd");

            return null;
        }
        public static string FormatDateOnly(DateTime? date)
        {
            if (date != null)
                return date.Value.ToString("yyyy");

            return null;
        }

        #endregion
    }
}
