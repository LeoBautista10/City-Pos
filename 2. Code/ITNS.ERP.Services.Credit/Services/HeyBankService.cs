extern alias BouncyCastle;

using System.Text;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.IO;
using BouncyCastle.Org.BouncyCastle.OpenSsl;
using BouncyCastle.Org.BouncyCastle.Security;
using System.Collections.Generic;
using Jose;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank;
using System;
using ITNS.ERP.Model.HeyBank.DATR;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using Newtonsoft.Json;
using System.Net;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Create;
using ITNS.ERP.Services.Credit.Enums;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Status;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Update;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.HeyBankConfig;
using ITNS.ERP.Model.HeyBank;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Accounts.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Consents.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Consents.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Consents.Update;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Services.Credit.Helpers.HeyBank;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Configuration;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Authentication;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Configuration.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Configuration.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Summary;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Catalogs;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Update;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Delete;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Interbank_Transfers.Queries;
using ITNS.ERP.Model.HeyBank.VAAS;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.VAAS.AccountValidations.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.VAAS.AccountValidations.Queries;
using ITNS.ERP.Model.HeyBank.DAAS;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Update;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Delete;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Queries;
using ITNS.ERP.Model.HeyBank.CAAS;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Collection_Links.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Update;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Delete;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Collection_Links.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Massive_Operations.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Massive_Operations.Create;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IHeyBankService
    {
        #region DATR

        #region Consents
        // GET
        HeyBankListResultVM<DATRGetConsentsVM> DATR_Consents_GetAll(ConsentType ConsentType, int UserId, string B_Transaction = null);
        HeyBankResultVM<DATRGetConsentsVM> DATR_Consents_GetById(string ConsentId, ConsentType ConsentType, int UserId, string B_Transaction = null);
        //OPTIONS
        HeyBankResultVM<HeyBankStatusVM> DATR_Consents_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM DATR_Consents_Create(DATRCreateConsentsAccountNumberVM Consents, ConsentType ConsentType, int UserId, string B_Transaction = null);
        HeyBankResultVM DATR_Consents_Create(DATRCreateConsentsCreditCardNumberVM Consents, ConsentType ConsentType, int UserId, string B_Transaction = null);

        //UPDATE
        HeyBankResultVM DATR_Consents_Authorize(string ConsentId, DATRUpdateConsentsVM Consents, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM DATR_Consents_Delete(string ConsentId, int UserId, string B_Transaction = null);
        #endregion

        #region Accounts
        //GET
        HeyBankResultVM<DATRGetAccountsVM> DATR_Accounts_GetAll(int UserId, string B_Transaction = null);
        HeyBankResultVM<DATRGetAccountVM> DATR_Accounts_GetById(string AccountId, int UserId, string B_Transaction = null);
        HeyBankResultVM<DATRGetAccountsStatementsVM> DATR_Accounts_Statement(string AccountId, TypeDocument TypeDocument, DateTime Fecha, int UserId, string B_Transaction = null);
        //PATCH
        HeyBankResultVM<HeyBankStatusVM> DATR_Accounts_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);

        #region Balances
        HeyBankResultVM<DATRGetAccountBalancesVM> DATR_Accounts_Balances(string AccountId, int UserId, string B_Transaction = null);
        #endregion

        #region Transactions
        HeyBankResultVM<DATRGetAccountTransactionsVM<object>> DATR_Accounts_Transactions(string AccountId, TypeMovements TypeMovements, int UserId,
            DateTime DateStart, DateTime DateEnd, int Page, PageSize PageSize, SpeiTransactionType? Transaction = null, string B_Transaction = null);
        #endregion

        #endregion
        // Operaciones sobre webhooks
        #region WebHooks
        // GET
        HeyBankListResultVM<GetWebHookVM> DATR_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<GetWebHookVM> DATR_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM DATR_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM DATR_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null);

        //PATCH
        HeyBankResultVM DATR_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM DATR_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM DATR_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null);
        #region

        #endregion

        #region Notifications
        HeyBankListResultVM<GetWebHookNotificationVM> DATR_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null);
        #endregion

        #region Events
        HeyBankListResultVM<GetWebHookEventVM> DATR_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);

        HeyBankResultVM<GetWebHookEventVM> DATR_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null);
        #endregion

        #region Status
        // Verificar el estado de la API
        HeyBankResultVM<HeyBankStatusVM> DATR_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #endregion

        #region TAAS

        #region Interbank Transfers
        //GET
        HeyBankListResultVM<TAASGetInterbankTransfersVM> TAAS_InterbankTransfers_GetAll(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            OperationType? OperationType = null,
            TransactionStatus? TransactionStatus = null,
            string IssuerAccountId = null,
            TransactionType? TransactionType = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null);

        HeyBankResultVM<TAASGetInterbankTransfersVM> TAAS_InterbankTransfers_GetById(string TransferId, int UserId, string B_Transaction = null);

        #region Status
        HeyBankResultVM<HeyBankStatusVM> TAAS_InterbankTransfers_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion
        #endregion

        #region Accounts
        //GET
        HeyBankListResultVM<TAASGetClabeVM> TAAS_Accounts_GetAll(int UserId, StatusClabe? Status = null, string ClabeRequestId = null,
            int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        //POST
        HeyBankResultVM TAAS_Accounts_Create(List<TAASCreateClabeVM> Clabe, int UserId, string B_Transaction = null);

        //UPDATE
        HeyBankResultVM TAAS_Accounts_Update(List<TAASUpdateClabeVM> Clabe, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM TAAS_Accounts_Delete(List<TAASDeleteClabeVM> Clabe, int UserId, string B_Transaction = null);

        #region Status
        HeyBankResultVM<HeyBankStatusVM> TAAS_Accounts_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Configuration
        //GET
        HeyBankListResultVM<HeyBankConfigurationsGetAllVM> TAAS_Configuration_GetAll(int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM TAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null);
        //PATCH
        HeyBankResultVM<HeyBankStatusVM> TAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        //DELETE
        HeyBankResultVM TAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null);
        #region Summary
        HeyBankResultVM<HeyBankSummaryVM> TAAS_Configuration_Summary(int UserId, string B_Transaction = null);

        #endregion

        #endregion

        #region WebHooks
        // GET
        HeyBankListResultVM<GetWebHookVM> TAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<GetWebHookVM> TAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM TAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM TAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null);

        //PATCH
        HeyBankResultVM TAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM TAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM TAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null);

        #region

        #endregion

        #region Notifications
        HeyBankListResultVM<GetWebHookNotificationVM> TAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null);
        #endregion

        #region Events
        HeyBankListResultVM<GetWebHookEventVM> TAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);

        HeyBankResultVM<GetWebHookEventVM> TAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null);
        #endregion

        #region Status
        // Verificar el estado de la API
        HeyBankResultVM<HeyBankStatusVM> TAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #endregion

        #region VAAS

        #region Account Holder Validations
        //GET
        HeyBankResultVM<VAASGetAccountValidationsListVM> VAAS_AccountValidations_GetAll(string RequestId, int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        //POST
        HeyBankResultVM VAAS_AccountValidations_Create(VAASCreateAccountValidationsVM AccountValidations, TypeAccountsValidated TypeAccountsValidated, int UserId, string B_Transaction = null);

        #region Status
        HeyBankResultVM<HeyBankStatusVM> VAAS_AccountValidations_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region WebHooks
        // GET
        HeyBankListResultVM<GetWebHookVM> VAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<GetWebHookVM> VAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM VAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM VAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null);

        //PATCH
        HeyBankResultVM VAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM VAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM VAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null);

        #region

        #endregion

        #region Notifications
        HeyBankListResultVM<GetWebHookNotificationVM> VAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null);
        #endregion

        #region Events
        HeyBankListResultVM<GetWebHookEventVM> VAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);

        HeyBankResultVM<GetWebHookEventVM> VAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null);
        #endregion

        #region Status
        // Verificar el estado de la API
        HeyBankResultVM<HeyBankStatusVM> VAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Configuration
        //GET
        HeyBankListResultVM<HeyBankConfigurationsGetAllVM> VAAS_Configuration_GetAll(int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM VAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null);
        //OPTIONS
        HeyBankResultVM<HeyBankStatusVM> VAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        //DELETE
        HeyBankResultVM VAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null);
        #region Summary
        HeyBankResultVM<HeyBankSummaryVM> VAAS_Configuration_Summary(int UserId, string B_Transaction = null);

        #endregion

        #endregion

        #endregion

        #region DAAS

        #region Interbank Transfers
        //GET
        HeyBankResultVM<DAASGetInterbankTransferVM> DAAS_InterbankTransfers_GetAll(
            string AccountID, DAASTypeTransfer TypeTransfer, DateTime DateStart,
             DateTime DateEnd, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<DAASGetInterbankTransferListVM> DAAS_InterbankTransfers_GetById(string TransferId, int UserId, string B_Transaction = null);
        HeyBankResultVM<DAASGetInterbankTransferReceiptVM> DAAS_InterbankTransfers_Receipt(string TransferId, DateTime TransferDate, int UserId, string B_Transaction = null);


        //POST
        HeyBankResultVM DAAS_InterbankTransfers_Create(DAASCreateInterbankTransferVM InterbankTransfer, int UserId, string B_Transaction = null);



        #region Schedules
        //GET
        HeyBankResultVM<DAASGetInterbankTransferSchedulesVM> DAAS_InterbankTransfers_Schedules_GetAll(string AccountId, DAASTypeTransfer TypeTransfer, int UserId, int? Page = null,
            PageSize? PageSize = null, string B_Transaction = null);

        //POST
        HeyBankResultVM DAAS_InterbankTransfers_Schedules_Create(DAASCreateInterbankTransferSchedulesVM InterbankTransfer, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM DAAS_InterbankTransfers_Schedules_Delete(string TransferScheduleId, int UserId, string B_Transaction = null);

        #endregion

        #region Status
        HeyBankResultVM<HeyBankStatusVM> DAAS_InterbankTransfer_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Internal Transfers
        //GET
        HeyBankResultVM<DAASGetInternalTransferVM> DAAS_InternalTransfers_GetAll(
            string AccountID, DateTime DateStart,
             DateTime DateEnd, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<DAASGetInternalTransferTransferList> DAAS_InternalTransfers_GetById(string TransferId, int UserId, string B_Transaction = null);
        HeyBankResultVM<DAASGetInterbankTransferReceiptVM> DAAS_InternalTransfers_Receipt(string TransferId, DateTime TransferDate, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM DAAS_InternalTransfers_Create(DAASCreateInternalTransferVM InternalTransfer, int UserId, string B_Transaction = null);

        #region Schedules
        //GET
        HeyBankResultVM<DAASGetInternalTransferSchedulesVM> DAAS_InternalTransfers_Schedules_GetAll(string AccountId, int UserId, int? Page = null,
            PageSize? PageSize = null, string B_Transaction = null);

        //POST
        HeyBankResultVM DAAS_InternalTransfers_Schedules_Create(DAASCreateInternalTransferSchedulesVM InterbankTransfer, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM DAAS_InternalTransfers_Schedules_Delete(string TransferScheduleId, int UserId, string B_Transaction = null);

        #endregion

        #region Status
        HeyBankResultVM<HeyBankStatusVM> DAAS_InternalTransfer_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Massive Operations
        //GET
        HeyBankResultVM<DAASGetInternalTransferTransferList> DAAS_MassiveOperations_GetById(string MassiveOperationId, DAASMassiveOperationsStatus Status, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null);
        //POST
        HeyBankResultVM DAAS_MassiveOperations_Create(HeyBankCreateMassiveOperationsVM MassiveOperations, DAASMassiveOperations MassiveOperation, int UserId, string B_Transaction = null);

        #region Status
        HeyBankResultVM<HeyBankStatusVM> DAAS_MassiveOperations_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);

        #endregion
        #endregion

        #region  Recipient Accounts

        //GET
        HeyBankListResultVM<DAASGetRecipientAccountsVM> DAAS_RecipientAccounts_GetAll(string OwnerId, int UserId, string RequestId = null, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);

        //POST
        HeyBankResultVM DAAS_RecipientAccounts_Create(DAASCreateRecipientAccountsVM RecipientAccounts, int UserId, string B_Transaction = null);

        // UPDATE
        HeyBankResultVM DAAS_RecipientAccounts_Update(DAASUpdateRecipientAccountsVM RecipientAccounts, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM DAAS_RecipientAccounts_Delete(DAASDeleteRecipientAccountsVM RecipientAccounts, int UserId, string B_Transaction = null);

        #region Status
        HeyBankResultVM<HeyBankStatusVM> DAAS_RecipientAccounts_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region WebHooks
        // GET
        HeyBankListResultVM<GetWebHookVM> DAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<GetWebHookVM> DAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM DAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM DAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null);

        //PATCH
        HeyBankResultVM DAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM DAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM DAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null);

        #region

        #endregion

        #region Notifications
        HeyBankListResultVM<GetWebHookNotificationVM> DAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null);
        #endregion

        #region Events
        HeyBankListResultVM<GetWebHookEventVM> DAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);

        HeyBankResultVM<GetWebHookEventVM> DAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null);
        #endregion

        #region Status
        // Verificar el estado de la API
        HeyBankResultVM<HeyBankStatusVM> DAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Configuration
        //GET
        HeyBankListResultVM<HeyBankConfigurationsGetAllVM> DAAS_Configuration_GetAll(int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM DAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null);
        //OPTIONS
        HeyBankResultVM<HeyBankStatusVM> DAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        //DELETE
        HeyBankResultVM DAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null);

        #region Summary
        HeyBankResultVM<HeyBankSummaryVM> DAAS_Configuration_Summary(int UserId, string B_Transaction = null);

        #endregion

        #endregion

        #endregion

        #region CAAS

        #region Agreements
        //GET
        HeyBankResultVM<CAASGetAgreementsVM> CAAS_Agreements_GetAll(string AccountNumberId, int UserId, string B_Transaction = null);
        HeyBankResultVM<CAASGetAgreementsVM> CAAS_Agreements_Transactions_GetAll(int AgreementId,
                    DateTime DateStart,
                    DateTime DateEnd,
                    int Page,
                    PageSize PageSize,
                    int UserId, string B_Transaction = null);

        #region Collections
        //GET
        HeyBankListResultVM<CAASGetAgreementsCollectionsVM> CAAS_Agreements_Collections_GetAll(int AgreementId, DateTime DateStart,
            DateTime DateEnd,
            int Page,
            PageSize PageSize, int UserId, string Reference = null, string AccountNumber = null, string B_Transaction = null);

        //POST
        HeyBankResultVM CAAS_Agreements_Collections_Create(CAASCreateAgreementsCollectionsVM AgreementsCollections, int AgreementId, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM CAAS_Agreements_Collections_Delete(List<CAASDeleteAgreementsCollectionsVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null);
        #endregion

        #region Users
        //GET
        HeyBankListResultVM<CAASGetAgreementsUsersVM> CAAS_Agreements_Users_GetAll(int AgreementId, int UserId, string B_Transaction = null);
        HeyBankResultVM<CAASGetAgreementsUsersVM> CAAS_Agreements_Users_GetById(int AgreementId, int AgreementUserId, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM CAAS_Agreements_Users_Create(List<CAASCreateAgreementsUsersVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null);

        //UPDATE
        HeyBankResultVM CAAS_Agreements_Users_Update(List<CAASUpdateAgreementsUsersVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM CAAS_Agreements_Users_Delete(List<CAASDeleteAgreementsUsersVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null);

        #endregion

        #region Status
        // Verificar el estado de la API
        HeyBankResultVM<HeyBankStatusVM> CAAS_Agreements_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Collection Links
        //GET
        HeyBankListResultVM<CAASGetCollectionLinkAffiliationsVM> CAAS_CollectionLinksAffiliation_GetAll(int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM CAAS_CollectionLinks_Create(CAASCreateCollectionLinkVM CollectionLinks, int UserId, string B_Transaction = null);
        #endregion

        #region Massive Operations
        //GET
        HeyBankResultVM<HeyBankGetMassiveOperationsVM> CAAS_MassiveOperations_GetById(string MassiveOperationId, DAASMassiveOperationsStatus Status, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null);
        //POST
        HeyBankResultVM CAAS_MassiveOperations_Create(HeyBankCreateMassiveOperationsVM MassiveOperations, DAASMassiveOperations MassiveOperation, int UserId, string B_Transaction = null);

        #region Status
        HeyBankResultVM<HeyBankStatusVM> CAAS_MassiveOperations_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);

        #endregion
        #endregion

        #region WebHooks
        // GET
        HeyBankListResultVM<GetWebHookVM> CAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);
        HeyBankResultVM<GetWebHookVM> CAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM CAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM CAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null);

        //PATCH
        HeyBankResultVM CAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null);
        HeyBankResultVM CAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null);

        //DELETE
        HeyBankResultVM CAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null);

        #region

        #endregion

        #region Notifications
        HeyBankListResultVM<GetWebHookNotificationVM> CAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null);
        #endregion

        #region Events
        HeyBankListResultVM<GetWebHookEventVM> CAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null);

        HeyBankResultVM<GetWebHookEventVM> CAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null);
        #endregion

        #region Status
        // Verificar el estado de la API
        HeyBankResultVM<HeyBankStatusVM> CAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        #endregion

        #endregion

        #region Configuration
        //GET
        HeyBankListResultVM<HeyBankConfigurationsGetAllVM> CAAS_Configuration_GetAll(int UserId, string B_Transaction = null);

        //POST
        HeyBankResultVM CAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null);
        //OPTIONS
        HeyBankResultVM<HeyBankStatusVM> CAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);
        //DELETE
        HeyBankResultVM CAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null);

        #region Summary
        HeyBankResultVM<HeyBankSummaryVM> CAAS_Configuration_Summary(int UserId, string B_Transaction = null);

        #endregion

        #endregion

        #endregion

        #region Catalogs
        //GET
        HeyBankListResultVM<HeyBankCatalogVM> Catalogs_GetAll(int UserId, string B_Transaction = null);
        HeyBankListResultVM<HeyBankCatalogItemsVM> Catalogs_GetById(int CatalogId, int UserId, string B_Transaction = null);

        //STATUS
        HeyBankResultVM<HeyBankStatusVM> Catalogs_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null);

        #endregion
    }
    public class HeyBankService : IHeyBankService
    {
        #region Properties
        private readonly IEntityBaseRepository<HeyBankDATRConfig> _HeyBankDATRConfigRepository;
        private readonly IEntityBaseRepository<HeyBankDATRLog> _HeyBankDATRLogRepository;
        private readonly IEntityBaseRepository<HeyBankDATRTransacciones> _HeyBankDATRTransaccionesRepository;

        private readonly IEntityBaseRepository<HeyBankTAASConfig> _HeyBankTAASConfigRepository;
        private readonly IEntityBaseRepository<HeyBankTAASLog> _HeyBankTAASLogRepository;
        private readonly IEntityBaseRepository<HeyBankTAASTransacciones> _HeyBankTAASTransaccionesRepository;

        private readonly IEntityBaseRepository<HeyBankVAASConfig> _HeyBankVAASConfigRepository;
        private readonly IEntityBaseRepository<HeyBankVAASLog> _HeyBankVAASLogRepository;
        private readonly IEntityBaseRepository<HeyBankVAASTransacciones> _HeyBankVAASTransaccionesRepository;

        private readonly IEntityBaseRepository<HeyBankDAASConfig> _HeyBankDAASConfigRepository;
        private readonly IEntityBaseRepository<HeyBankDAASLog> _HeyBankDAASLogRepository;
        private readonly IEntityBaseRepository<HeyBankDAASTransacciones> _HeyBankDAASTransaccionesRepository;

        private readonly IEntityBaseRepository<HeyBankCAASConfig> _HeyBankCAASConfigRepository;
        private readonly IEntityBaseRepository<HeyBankCAASLog> _HeyBankCAASLogRepository;
        private readonly IEntityBaseRepository<HeyBankCAASTransacciones> _HeyBankCAASTransaccionesRepository;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public HeyBankService(
              IEntityBaseRepository<HeyBankDATRConfig> HeyBankDATRConfigRepository
            , IEntityBaseRepository<HeyBankDATRLog> HeyBankDATRLogRepository
            , IEntityBaseRepository<HeyBankDATRTransacciones> HeyBankDATRTransaccionesRepository

            , IEntityBaseRepository<HeyBankTAASConfig> HeyBankTAASConfigRepository
            , IEntityBaseRepository<HeyBankTAASLog> HeyBankTAASLogRepository
            , IEntityBaseRepository<HeyBankTAASTransacciones> HeyBankTAASTransaccionesRepository

            , IEntityBaseRepository<HeyBankVAASConfig> HeyBankVAASConfigRepository
            , IEntityBaseRepository<HeyBankVAASLog> HeyBankVAASLogRepository
            , IEntityBaseRepository<HeyBankVAASTransacciones> HeyBankVAASTransaccionesRepository

            , IEntityBaseRepository<HeyBankDAASConfig> HeyBankDAASConfigRepository
            , IEntityBaseRepository<HeyBankDAASLog> HeyBankDAASLogRepository
            , IEntityBaseRepository<HeyBankDAASTransacciones> HeyBankDAASTransaccionesRepository

            , IEntityBaseRepository<HeyBankCAASConfig> HeyBankCAASConfigRepository
            , IEntityBaseRepository<HeyBankCAASLog> HeyBankCAASLogRepository
            , IEntityBaseRepository<HeyBankCAASTransacciones> HeyBankCAASTransaccionesRepository

            , IUnitOfWork unitOfWork)
        {
            _HeyBankDATRConfigRepository = HeyBankDATRConfigRepository;
            _HeyBankDATRLogRepository = HeyBankDATRLogRepository;
            _HeyBankDATRTransaccionesRepository = HeyBankDATRTransaccionesRepository;

            _HeyBankTAASConfigRepository = HeyBankTAASConfigRepository;
            _HeyBankTAASLogRepository = HeyBankTAASLogRepository;
            _HeyBankTAASTransaccionesRepository = HeyBankTAASTransaccionesRepository;

            _HeyBankVAASConfigRepository = HeyBankVAASConfigRepository;
            _HeyBankVAASLogRepository = HeyBankVAASLogRepository;
            _HeyBankVAASTransaccionesRepository = HeyBankVAASTransaccionesRepository;

            _HeyBankDAASConfigRepository = HeyBankDAASConfigRepository;
            _HeyBankDAASLogRepository = HeyBankDAASLogRepository;
            _HeyBankDAASTransaccionesRepository = HeyBankDAASTransaccionesRepository;

            _HeyBankCAASConfigRepository = HeyBankCAASConfigRepository;
            _HeyBankCAASLogRepository = HeyBankCAASLogRepository;
            _HeyBankCAASTransaccionesRepository = HeyBankCAASTransaccionesRepository;

            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions

        #region DATR

        #region Consents
        //GET
        public HeyBankListResultVM<DATRGetConsentsVM> DATR_Consents_GetAll(ConsentType ConsentType, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankListResultVM<DATRGetConsentsVM> ConsentGetAll = new HeyBankListResultVM<DATRGetConsentsVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(ConsentType)}:{ConsentType}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsent").Valor);


                var ResultHeyBank = Hey.DATR_Consents_GetAll(Config, ConsentType);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseConsent = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConsentGetAll.data = JsonConvert.DeserializeObject<List<DATRGetConsentsVM>>(decryptAndVerifySignPayload(ResponseConsent.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.ConsentsGetAll, B_Transaction);

                ConsentGetAll.code = ResponseConsent.code;
                ConsentGetAll.message = ResponseConsent.message;
                ConsentGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConsentGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                ConsentGetAll.data = null;
                ConsentGetAll.message = ex.Message;
                ConsentGetAll.code = Resource.InternalServerError;
                ConsentGetAll.Succes = false;
                return ConsentGetAll;
            }

        }
        public HeyBankResultVM<DATRGetConsentsVM> DATR_Consents_GetById(string ConsentId, ConsentType ConsentType, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<DATRGetConsentsVM> ConsentGetById = new HeyBankResultVM<DATRGetConsentsVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(ConsentId)}:{ConsentId}," +
                $"{nameof(ConsentType)}:{ConsentType}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsent").Valor}/{ConsentId}");


                var ResultHeyBank = Hey.DATR_Consents_GetAll(Config, ConsentType);
                ResponseDATR = ResultHeyBank.Content;
                HeyBankResultVM ResponseConsent = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConsentGetById.data = JsonConvert.DeserializeObject<DATRGetConsentsVM>(decryptAndVerifySignPayload(ResponseConsent.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.ConsentsGetById, B_Transaction);

                ConsentGetById.code = ResponseConsent.code;
                ConsentGetById.message = ResponseConsent.message;
                ConsentGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConsentGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsGetById, B_Transaction);
                _UnitOfWork.Commit();

                ConsentGetById.data = null;
                ConsentGetById.message = ex.Message;
                ConsentGetById.code = Resource.InternalServerError;
                ConsentGetById.Succes = false;
                return ConsentGetById;
            }

        }
        //PATCH
        public HeyBankResultVM<HeyBankStatusVM> DATR_Consents_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<HeyBankStatusVM> ConsentsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{ nameof(TypeOption)}:{ TypeOption}{ nameof(B_Transaction)}:{ B_Transaction},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDATR = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                ConsentsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    true, HeyBankTransaccionesDATR.ConsentsGetStatus, B_Transaction);

                _UnitOfWork.Commit();
                ConsentsStatus.Succes = true;
                return ConsentsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsGetStatus, B_Transaction);
                _UnitOfWork.Commit();

                ConsentsStatus.data = null;
                ConsentsStatus.message = ex.Message;
                ConsentsStatus.code = Resource.InternalServerError;
                ConsentsStatus.Succes = false;
                return ConsentsStatus;
            }

        }

        //POST
        public HeyBankResultVM DATR_Consents_Create(DATRCreateConsentsAccountNumberVM Consents, ConsentType ConsentType, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM ConsentsCreate = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(Consents)}:{JsonConvert.SerializeObject(Consents)}" +
                $"{nameof(ConsentType)}:{ConsentType}"+
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                //var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                //if (validationResults.Any())
                //{
                //    var errors = validationResults
                //        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                //        .ToList();
                //    throw new ValidationException(string.Join("; ", errors));
                //}

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsent").Valor);

                var ResultHeyBank = Hey.DATR_Consents_Create(SignAndEncryptPayload<DATRCreateConsentsAccountNumberVM>(Consents, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                ConsentsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location!=null)
                    ConsentsCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDATR.ConsentsCreate, B_Transaction);

                ConsentsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return ConsentsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsCreate, B_Transaction);
                _UnitOfWork.Commit();

                ConsentsCreate.data = null;
                ConsentsCreate.message = ex.Message;
                ConsentsCreate.code = Resource.InternalServerError;
                ConsentsCreate.Succes = false;

                return ConsentsCreate;
            }

        }
        public HeyBankResultVM DATR_Consents_Create(DATRCreateConsentsCreditCardNumberVM Consents, ConsentType ConsentType, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM ConsentsCreate = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(Consents)}:{JsonConvert.SerializeObject(Consents)}" +
                $"{nameof(ConsentType)}:{ConsentType}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                //var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                //if (validationResults.Any())
                //{
                //    var errors = validationResults
                //        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                //        .ToList();
                //    throw new ValidationException(string.Join("; ", errors));
                //}

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsent").Valor);

                var ResultHeyBank = Hey.DATR_Consents_Create(SignAndEncryptPayload<DATRCreateConsentsCreditCardNumberVM>(Consents, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                ConsentsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDATR.ConsentsCreate, B_Transaction);

                ConsentsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return ConsentsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsCreate, B_Transaction);
                _UnitOfWork.Commit();

                ConsentsCreate.data = null;
                ConsentsCreate.message = ex.Message;
                ConsentsCreate.code = Resource.InternalServerError;
                ConsentsCreate.Succes = false;

                return ConsentsCreate;
            }

        }

        //UPDATE
        public HeyBankResultVM DATR_Consents_Authorize(string ConsentId, DATRUpdateConsentsVM Consents, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM ConsentsAuthorize = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(ConsentId)}:{ConsentId}," +
                $"{nameof(Consents)}:{JsonConvert.SerializeObject(Consents)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                //var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                //if (validationResults.Any())
                //{
                //    var errors = validationResults
                //        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                //        .ToList();
                //    throw new ValidationException(string.Join("; ", errors));
                //}
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsent").Valor}/{ConsentId}");



                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<DATRUpdateConsentsVM>(Consents, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                ConsentsAuthorize = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.ConsentsAuthorize, B_Transaction);

                ConsentsAuthorize.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConsentsAuthorize;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsAuthorize, B_Transaction);
                _UnitOfWork.Commit();

                ConsentsAuthorize.data = null;
                ConsentsAuthorize.message = ex.Message;
                ConsentsAuthorize.code = Resource.InternalServerError;
                ConsentsAuthorize.Succes = false;

                return ConsentsAuthorize;
            }
        }

        //DELETE
        public HeyBankResultVM DATR_Consents_Delete(string ConsentId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM ConsentsDelete = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(ConsentId)}:{ConsentId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsent").Valor}/{ConsentId}");

                var ResultHeyBank = Hey.DATR_Consents_Delete(Config);
                ResponseDATR = ResultHeyBank.Content;
                ConsentsDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.ConsentsDelete, B_Transaction);

                ConsentsDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConsentsDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.ConsentsDelete, B_Transaction);
                _UnitOfWork.Commit();

                ConsentsDelete.data = null;
                ConsentsDelete.message = ex.Message;
                ConsentsDelete.code = Resource.InternalServerError;
                ConsentsDelete.Succes = false;
                return ConsentsDelete;
            }
        }

        #endregion

        #region Accounts
        //GET
        public HeyBankResultVM<DATRGetAccountsVM> DATR_Accounts_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<DATRGetAccountsVM> AccountsGetAll = new HeyBankResultVM<DATRGetAccountsVM>();

            string ResponseDATR = null;
            string RequestDATR = 
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor);


                var ResultHeyBank = Hey.DATR_Accounts_GetAll(Config);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAccounts = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AccountsGetAll.data = JsonConvert.DeserializeObject<DATRGetAccountsVM>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.AccountsGetAll, B_Transaction);

                AccountsGetAll.code = ResponseAccounts.code;
                AccountsGetAll.message = ResponseAccounts.message;
                AccountsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.AccountsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                AccountsGetAll.data = null;
                AccountsGetAll.message = ex.Message;
                AccountsGetAll.code = Resource.InternalServerError;
                AccountsGetAll.Succes = false;
                return AccountsGetAll;
            }

        }
        public HeyBankResultVM<DATRGetAccountVM> DATR_Accounts_GetById(string AccountId , int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<DATRGetAccountVM> AccountsGetById = new HeyBankResultVM<DATRGetAccountVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(AccountId)}:{AccountId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor}/{AccountId}");


                var ResultHeyBank = Hey.DATR_Accounts_GetAll(Config);
                ResponseDATR = ResultHeyBank.Content;
                HeyBankResultVM ResponseAccounts = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AccountsGetById.data = JsonConvert.DeserializeObject<DATRGetAccountVM>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.AccountsGetById, B_Transaction);

                AccountsGetById.code = ResponseAccounts.code;
                AccountsGetById.message = ResponseAccounts.message;
                AccountsGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.AccountsGetById, B_Transaction);
                _UnitOfWork.Commit();

                AccountsGetById.data = null;
                AccountsGetById.message = ex.Message;
                AccountsGetById.code = Resource.InternalServerError;
                AccountsGetById.Succes = false;
                return AccountsGetById;
            }

        }
        public HeyBankResultVM<DATRGetAccountsStatementsVM> DATR_Accounts_Statement(string AccountId, TypeDocument TypeDocument ,DateTime Fecha, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<DATRGetAccountsStatementsVM> AccountsGetStatements = new HeyBankResultVM<DATRGetAccountsStatementsVM>();
            string ResponseDATR = null;
            string RequestDATR = $"{nameof(AccountId)}:{AccountId}," +
                $"{nameof(TypeDocument)}:{TypeDocument}," +
                $"{nameof(Fecha)}:{Fecha}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor}/{AccountId}/statements");


                var ResultHeyBank = Hey.DATR_Accounts_Statements(Config,TypeDocument,Fecha);
                ResponseDATR = ResultHeyBank.Content;
                HeyBankResultVM ResponseAccounts = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AccountsGetStatements.data = JsonConvert.DeserializeObject<DATRGetAccountsStatementsVM>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.AccountsGetStatements, B_Transaction);

                AccountsGetStatements.code = ResponseAccounts.code;
                AccountsGetStatements.message = ResponseAccounts.message;
                AccountsGetStatements.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsGetStatements;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.AccountsGetStatements, B_Transaction);
                _UnitOfWork.Commit();

                AccountsGetStatements.data = null;
                AccountsGetStatements.message = ex.Message;
                AccountsGetStatements.code = Resource.InternalServerError;
                AccountsGetStatements.Succes = false;
                return AccountsGetStatements;
            }

        }

        //PATCH
        public HeyBankResultVM<HeyBankStatusVM> DATR_Accounts_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<HeyBankStatusVM> AccountsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{ nameof(TypeOption)}:{ TypeOption}{ nameof(B_Transaction)}:{ B_Transaction},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDATR = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                AccountsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    true, HeyBankTransaccionesDATR.AccountsStatus, B_Transaction);

                _UnitOfWork.Commit();
                AccountsStatus.Succes = true;
                return AccountsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.AccountsStatus, B_Transaction);
                _UnitOfWork.Commit();

                AccountsStatus.data = null;
                AccountsStatus.message = ex.Message;
                AccountsStatus.code = Resource.InternalServerError;
                AccountsStatus.Succes = false;
                return AccountsStatus;
            }

        }

        #region Balances
        public HeyBankResultVM<DATRGetAccountBalancesVM> DATR_Accounts_Balances(string AccountId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<DATRGetAccountBalancesVM> AccountsBalances = new HeyBankResultVM<DATRGetAccountBalancesVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(AccountId)}:{AccountId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor}/{AccountId}/balances");


                var ResultHeyBank = Hey.DATR_Accounts_Balances(Config);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAccounts = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AccountsBalances.data = JsonConvert.DeserializeObject<DATRGetAccountBalancesVM>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.AccountsGetBalances, B_Transaction);

                AccountsBalances.code = ResponseAccounts.code;
                AccountsBalances.message = ResponseAccounts.message;
                AccountsBalances.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsBalances;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.AccountsGetBalances, B_Transaction);
                _UnitOfWork.Commit();

                AccountsBalances.data = null;
                AccountsBalances.message = ex.Message;
                AccountsBalances.code = Resource.InternalServerError;
                AccountsBalances.Succes = false;
                return AccountsBalances;
            }

        }

        #endregion

        #region Transactions
        public HeyBankResultVM<DATRGetAccountTransactionsVM<object>> DATR_Accounts_Transactions(string AccountId, TypeMovements TypeMovements, int UserId, 
            DateTime DateStart, DateTime DateEnd, int Page, PageSize PageSize, SpeiTransactionType? Transaction = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<DATRGetAccountTransactionsVM<object>> AccountsTransactions = new HeyBankResultVM<DATRGetAccountTransactionsVM<object>>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(AccountId)}:{AccountId}," +
                $"{nameof(TypeMovements)}:{TypeMovements}," +
                $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(Transaction)}:{Transaction}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLAccounts").Valor}/{AccountId}/transactions");

                var ResultHeyBank = Hey.DATR_Accounts_Transactions(Config,TypeMovements, DateStart,DateEnd,Page,PageSize,Transaction);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAccounts = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                {
                    switch (TypeMovements)
                    {
                        case TypeMovements.CurrentMovements:
                            JsonConvert.DeserializeObject<DATRGetAccountTransactionsVM<DATRGetAccountTransactionVM>>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));
                            break;
                        case TypeMovements.CurrentWithSPEI:
                            JsonConvert.DeserializeObject<DATRGetAccountTransactionsVM<DATRGetAccountTransactionSPEIVM>>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));
                            break;
                        case TypeMovements.ReceivedTEF:
                            JsonConvert.DeserializeObject<DATRGetAccountTransactionsVM<DATRGetAccountTransactionTEFTVM>>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));
                            break;
                        case TypeMovements.MT940Format:
                            JsonConvert.DeserializeObject<DATRGetAccountTransactionsVM<DATRGetAccountTransactionMT940ReportVM>>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));
                            break;
                        default:
                            break;
                    }
                }

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.AccountsGetTransactions, B_Transaction);

                AccountsTransactions.code = ResponseAccounts.code;
                AccountsTransactions.message = ResponseAccounts.message;
                AccountsTransactions.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsTransactions;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.AccountsGetTransactions, B_Transaction);
                _UnitOfWork.Commit();

                AccountsTransactions.data = null;
                AccountsTransactions.message = ex.Message;
                AccountsTransactions.code = Resource.InternalServerError;
                AccountsTransactions.Succes = false;
                return AccountsTransactions;
            }

        }

        #endregion

        #endregion

        #region WebHooks

        #region WebHook
        //GET
        public HeyBankListResultVM<GetWebHookVM> DATR_WebHooks_GetAll(int UserId,int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankListResultVM<GetWebHookVM> WebHooksGetAll = new HeyBankListResultVM<GetWebHookVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);


                var ResultHeyBank = Hey.WebHooks_GetAll(Config, Page, PageSize);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetAll.data = JsonConvert.DeserializeObject<List<GetWebHookVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookGetAll, B_Transaction);

                WebHooksGetAll.code = ResponseWebHooks.code;
                WebHooksGetAll.message = ResponseWebHooks.message;
                WebHooksGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookGetAll, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetAll.data = null;
                WebHooksGetAll.message = ex.Message;
                WebHooksGetAll.code = Resource.InternalServerError;
                WebHooksGetAll.Succes = false;
                return WebHooksGetAll;
            }

        }
        public HeyBankResultVM<GetWebHookVM> DATR_WebHooks_GetById(int WebhookId,int UserId,string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<GetWebHookVM> WebHooksGetById = new HeyBankResultVM<GetWebHookVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_GetById(Config);
                ResponseDATR = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHook = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetById.data = JsonConvert.DeserializeObject<GetWebHookVM>(decryptAndVerifySignPayload(ResponseWebHook.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookGetById, B_Transaction);

                WebHooksGetById.code = ResponseWebHook.code;
                WebHooksGetById.message = ResponseWebHook.message;
                WebHooksGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return WebHooksGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookGetById, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetById.data = null;
                WebHooksGetById.message = ex.Message;
                WebHooksGetById.code = Resource.InternalServerError;
                WebHooksGetById.Succes = false;
                return WebHooksGetById;
            }

        }

        //POST
        public HeyBankResultVM DATR_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                if (validationResults.Any())
                {
                    var errors = validationResults
                        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                        .ToList();
                    throw new ValidationException(string.Join("; ", errors));
                }

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookOAuth>(WeebHook, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDATR.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = ex.Message;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }

        }
        public HeyBankResultVM DATR_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId,string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                if (validationResults.Any())
                {
                    var errors = validationResults
                        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                        .ToList();
                    throw new ValidationException(string.Join("; ", errors));
                }

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookApiKey>(WeebHook, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDATR.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = ex.Message;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }
        }

        //UPDATE
        public HeyBankResultVM DATR_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                if (validationResults.Any())
                {
                    var errors = validationResults
                        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                        .ToList();
                    throw new ValidationException(string.Join("; ", errors));
                }
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");



                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookApiKeyVM>(WeebHook, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = ex.Message;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }
        public HeyBankResultVM DATR_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}"+
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                if (validationResults.Any())
                {
                    var errors = validationResults
                        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                        .ToList();
                    throw new ValidationException(string.Join("; ", errors));
                }
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookOAuthVM>(WeebHook, Config), Config);
                ResponseDATR = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = ex.Message;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }

        //DELETE
        public HeyBankResultVM DATR_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM WebHookDelete = new HeyBankResultVM();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseDATR = ResultHeyBank.Content;
                WebHookDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookDelete, B_Transaction);

                WebHookDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookDelete, B_Transaction);
                _UnitOfWork.Commit();

                WebHookDelete.data = null;
                WebHookDelete.message = ex.Message;
                WebHookDelete.code = Resource.InternalServerError;
                WebHookDelete.Succes = false;
                return WebHookDelete;
            }
        }

        #endregion

        #region Notification
        public HeyBankListResultVM<GetWebHookNotificationVM> DATR_WebHooks_Notification(
            DateTime DateStart ,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankListResultVM<GetWebHookNotificationVM> WebHooksNotification = new HeyBankListResultVM<GetWebHookNotificationVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(IdEvent)}:{IdEvent}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksNotification").Valor);

                var ResultHeyBank = Hey.WebHooks_Notification(Config, DateStart, DateEnd, IdEvent, Page, PageSize);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksNotification.data = JsonConvert.DeserializeObject<List<GetWebHookNotificationVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookNotification, B_Transaction);

                WebHooksNotification.code = ResponseWebHooks.code;
                WebHooksNotification.message = ResponseWebHooks.message;
                WebHooksNotification.metadata = ResponseWebHooks.metadata;
                WebHooksNotification.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksNotification;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookNotification, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksNotification.data = null;
                WebHooksNotification.message = ex.Message;
                WebHooksNotification.code = Resource.InternalServerError;
                WebHooksNotification.Succes = false;
                return WebHooksNotification;
            }

        }
        #endregion

        #region Events
        // Events
        public HeyBankListResultVM<GetWebHookEventVM> DATR_WebHooks_Events(int UserId,int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankListResultVM<GetWebHookEventVM> WebHooksEvents = new HeyBankListResultVM<GetWebHookEventVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}"; 
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor);


                var ResultHeyBank = Hey.WebHooks_Events(Config, Page, PageSize);
                ResponseDATR = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksEvents.data = JsonConvert.DeserializeObject<List<GetWebHookEventVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookEvents, B_Transaction);

                WebHooksEvents.code = ResponseWebHooks.code;
                WebHooksEvents.message = ResponseWebHooks.message;
                WebHooksEvents.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksEvents;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookEvents, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksEvents.data = null;
                WebHooksEvents.message = ex.Message;
                WebHooksEvents.code = Resource.InternalServerError;
                WebHooksEvents.Succes = false;
                return WebHooksEvents;
            }

        }
        public HeyBankResultVM<GetWebHookEventVM> DATR_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<GetWebHookEventVM> WebHookEvent = new HeyBankResultVM<GetWebHookEventVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{nameof(EventId)}:{EventId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor}/{EventId}");

                var ResultHeyBank = Hey.WebHooks_Event(Config);
                ResponseDATR = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHookEvent.data = JsonConvert.DeserializeObject<GetWebHookEventVM>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDATR.WebHookEventsById, B_Transaction);

                WebHookEvent.code = ResponseWebHooks.code;
                WebHookEvent.message = ResponseWebHooks.message;
                WebHookEvent.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookEvent;
            }
            catch (Exception ex)
            {
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookEventsById, B_Transaction);
                _UnitOfWork.Commit();

                WebHookEvent.data = null;
                WebHookEvent.message = ex.Message;
                WebHookEvent.code = Resource.InternalServerError;
                WebHookEvent.Succes = false;
                return WebHookEvent;
            }

        }
        #endregion

        #region Status

        public HeyBankResultVM<HeyBankStatusVM> DATR_WebHooks_Status(TypeStatusOption TypeOption,int UserId,string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDATRLog DATRLogRequest = new HeyBankDATRLog();
            HeyBankDATRLog DATRLogResponse = new HeyBankDATRLog();
            HeyBankDATRTransacciones DATRTransacciones = new HeyBankDATRTransacciones();
            HeyBankResultVM<HeyBankStatusVM> WebHooksStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDATR = null;
            string RequestDATR = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DATR_Config(B_Transaction);
                var GetToken = DATR_GetToken(Config.Certificate2,Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDATR = ResultHeyBank.Content;

                if(ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                WebHooksStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId, 
                    true, HeyBankTransaccionesDATR.WebHookStatus, B_Transaction);

                _UnitOfWork.Commit();
                WebHooksStatus.Succes = true;
                return WebHooksStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDATR(DATRLogRequest, DATRLogResponse, DATRTransacciones, RequestDATR, ResponseDATR, UserId,
                 false, HeyBankTransaccionesDATR.WebHookStatus, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksStatus.data = null;
                WebHooksStatus.message = ex.Message;
                WebHooksStatus.code = Resource.InternalServerError;
                WebHooksStatus.Succes = false;
                return WebHooksStatus;
            }

        }
        #endregion

        #endregion

        #region Token
        public HeyBankTokenResult DATR_GetToken(X509Certificate2 Certificate, string Cookie)
        {
            HeyBankTokenResult TokenResult = new HeyBankTokenResult();
            try
            {
                var Credentials = DATR_GetCredentials();
                HeyBank Hey = new HeyBank(null, _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "ApiURLToken").Valor);

                var GetToken = Hey.Get_Token(Credentials, Certificate, Cookie);
                if (GetToken.Estatus != HttpStatusCode.OK)
                {
                    TokenResult.Error = JsonConvert.DeserializeObject<HeyBankTokenErrorVM>(GetToken.Content);
                }
                else
                {
                    TokenResult.Token = JsonConvert.DeserializeObject<HeyBankTokenResponseVM>(GetToken.Content);
                }

                return TokenResult;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private HeyBankTokenRequestVM DATR_GetCredentials()
        {
            try
            {
                HeyBankTokenRequestVM HeyBankTokenVM = new HeyBankTokenRequestVM()
                {
                    grant_type = _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "Grant_type").Valor,
                    client_id = EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "Client_id").Valor),
                    client_secret = EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "Client_secret").Valor),
                    scope = _HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "Scope").Valor,
                };
                return HeyBankTokenVM;
            }
            catch (Exception)
            {
                return new HeyBankTokenRequestVM();
            }

        }
        #endregion

        #region Config
        private HeyBankConfigVM DATR_Config(string B_Transaction)
        {
            return new HeyBankConfigVM
            {
                Cookie = EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "Cookie").Valor),
                Certificate2 = new X509Certificate2(EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "RutaClient_KeyStore_mTLS").Valor)
                    , EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "Client_Passwd").Valor)),
                B_Application = EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "B-application").Valor),
                B_Transaction = B_Transaction,
                PathServer_PublicKey_JWE = EncryptionService.Decrypt(_HeyBankDATRConfigRepository.GetSingle(x => x.Nombre == "RutaServer_PublicKey_JWE").Valor),
            };

        }
        #endregion

        #endregion

        #region TAAS

        #region Interbank Transfers
        //GET
        public HeyBankListResultVM<TAASGetInterbankTransfersVM> TAAS_InterbankTransfers_GetAll(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            OperationType? OperationType = null,
            TransactionStatus? TransactionStatus = null,
            string IssuerAccountId = null,
            TransactionType? TransactionType = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<TAASGetInterbankTransfersVM> InterbankTransfersGetAll = new HeyBankListResultVM<TAASGetInterbankTransfersVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(OperationType)}:{OperationType}," +
                $"{nameof(TransactionStatus)}:{TransactionStatus}," +
                $"{nameof(IssuerAccountId)}:{IssuerAccountId}," +
                $"{nameof(TransactionType)}:{TransactionType}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor);

                var ResultHeyBank = Hey.TAAS_InterbankTransfers_GetAll(Config, DateStart, DateEnd, OperationType,
                    TransactionStatus,IssuerAccountId,TransactionType, Page, PageSize);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InterbankTransfersGetAll.data = JsonConvert.DeserializeObject<List<TAASGetInterbankTransfersVM>>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));


                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.InterbankTransfersGetAll, B_Transaction);

                InterbankTransfersGetAll.code = ResponseInterbankTransfers.code;
                InterbankTransfersGetAll.message = ResponseInterbankTransfers.message;
                InterbankTransfersGetAll.metadata = ResponseInterbankTransfers.metadata;
                InterbankTransfersGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return InterbankTransfersGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.InterbankTransfersGetAll, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersGetAll.data = null;
                InterbankTransfersGetAll.message = Resource.InternalServerError;
                InterbankTransfersGetAll.code = Resource.InternalServerError;
                InterbankTransfersGetAll.Succes = false;
                return InterbankTransfersGetAll;
            }

        }

        public HeyBankResultVM<TAASGetInterbankTransfersVM> TAAS_InterbankTransfers_GetById(string TransferId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<TAASGetInterbankTransfersVM> InterbankTransfersGetById = new HeyBankResultVM<TAASGetInterbankTransfersVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(TransferId)}:{TransferId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}/{TransferId}");

                var ResultHeyBank = Hey.TAAS_InterbankTransfers_GetById(Config);
                ResponseTAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHook = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InterbankTransfersGetById.data = JsonConvert.DeserializeObject<TAASGetInterbankTransfersVM>(decryptAndVerifySignPayload(ResponseWebHook.data, Config));

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.InterbankTransfersGetById, B_Transaction);

                InterbankTransfersGetById.code = ResponseWebHook.code;
                InterbankTransfersGetById.message = ResponseWebHook.message;
                InterbankTransfersGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InterbankTransfersGetById;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.InterbankTransfersGetById, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersGetById.data = null;
                InterbankTransfersGetById.message = Resource.InternalServerError;
                InterbankTransfersGetById.code = Resource.InternalServerError;
                InterbankTransfersGetById.Succes = false;
                return InterbankTransfersGetById;
            }

        }


        #region Status
        public HeyBankResultVM<HeyBankStatusVM> TAAS_InterbankTransfers_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> InterbankTransfersStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseTAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                InterbankTransfersStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    true, HeyBankTransaccionesTAAS.InterbankTransfersStatus, B_Transaction);

                _UnitOfWork.Commit();
                InterbankTransfersStatus.Succes = true;
                return InterbankTransfersStatus;
            }
            catch (Exception ex)
            {

                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.InterbankTransfersStatus, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersStatus.data = null;
                InterbankTransfersStatus.message = Resource.InternalServerError;
                InterbankTransfersStatus.code = Resource.InternalServerError;
                InterbankTransfersStatus.Succes = false;
                return InterbankTransfersStatus;
            }

        }
        #endregion

        #endregion

        #region Accounts
        //GET
        public HeyBankListResultVM<TAASGetClabeVM> TAAS_Accounts_GetAll(int UserId, StatusClabe? Status = null, string ClabeRequestId = null, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<TAASGetClabeVM> AccountsGetAll = new HeyBankListResultVM<TAASGetClabeVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Status)}:{Status}," +
                $"{nameof(ClabeRequestId)}:{ClabeRequestId}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccounts").Valor);


                var ResultHeyBank = Hey.Accounts_GetAll(Config,Status,ClabeRequestId, Page, PageSize);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAccounts = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AccountsGetAll.data = JsonConvert.DeserializeObject<List<TAASGetClabeVM>>(decryptAndVerifySignPayload(ResponseAccounts.data, Config));

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.AccountsGetAll, B_Transaction);

                AccountsGetAll.code = ResponseAccounts.code;
                AccountsGetAll.message = ResponseAccounts.message;
                AccountsGetAll.metadata = ResponseAccounts.metadata;
                AccountsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.AccountsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                AccountsGetAll.data = null;
                AccountsGetAll.message = Resource.InternalServerError;
                AccountsGetAll.code = Resource.InternalServerError;
                AccountsGetAll.Succes = false;
                return AccountsGetAll;
            }

        }

        //POST
        public HeyBankResultVM TAAS_Accounts_Create(List<TAASCreateClabeVM> Clabe, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM AccountsCreate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Clabe)}:{JsonConvert.SerializeObject(Clabe)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccounts").Valor);

                var ResultHeyBank = Hey.Accounts_Create(SignAndEncryptPayload<List<TAASCreateClabeVM>>(Clabe, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                AccountsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    AccountsCreate.data = ResultHeyBank.Location.Split('=').Last();

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesTAAS.AccountsCreate, B_Transaction);

                AccountsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return AccountsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.AccountsCreate, B_Transaction);
                _UnitOfWork.Commit();

                AccountsCreate.data = null;
                AccountsCreate.message = Resource.InternalServerError;
                AccountsCreate.code = Resource.InternalServerError;
                AccountsCreate.Succes = false;

                return AccountsCreate;
            }

        }

        //UPDATE
        public HeyBankResultVM TAAS_Accounts_Update(List<TAASUpdateClabeVM> Clabe, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM AccountsUpdate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Clabe)}:{JsonConvert.SerializeObject(Clabe)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccounts").Valor);

                var ResultHeyBank = Hey.Accounts_Update(SignAndEncryptPayload<List<TAASUpdateClabeVM>>(Clabe, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                AccountsUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    AccountsUpdate.data = ResultHeyBank.Location.Split('=').Last();

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.AccountsUpdate, B_Transaction);

                AccountsUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.AccountsUpdate, B_Transaction);
                _UnitOfWork.Commit();

                AccountsUpdate.data = null;
                AccountsUpdate.message = Resource.InternalServerError;
                AccountsUpdate.code = Resource.InternalServerError;
                AccountsUpdate.Succes = false;

                return AccountsUpdate;
            }

        }

        //DELETE
        public HeyBankResultVM TAAS_Accounts_Delete(List<TAASDeleteClabeVM> Clabe, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM AccountsDelete = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Clabe)}:{JsonConvert.SerializeObject(Clabe)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccounts").Valor);

                var ResultHeyBank = Hey.Accounts_Delete(SignAndEncryptPayload<List<TAASDeleteClabeVM>>(Clabe, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                AccountsDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    AccountsDelete.data = ResultHeyBank.Location.Split('=').Last();

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.AccountsDelete, B_Transaction);

                AccountsDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountsDelete;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.AccountsDelete, B_Transaction);
                _UnitOfWork.Commit();

                AccountsDelete.data = null;
                AccountsDelete.message = Resource.InternalServerError;
                AccountsDelete.code = Resource.InternalServerError;
                AccountsDelete.Succes = false;

                return AccountsDelete;
            }

        }

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> TAAS_Accounts_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> AccountsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccounts").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseTAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                AccountsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    true, HeyBankTransaccionesTAAS.AccountsStatus, B_Transaction);

                _UnitOfWork.Commit();
                AccountsStatus.Succes = true;
                return AccountsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.AccountsStatus, B_Transaction);
                _UnitOfWork.Commit();

                AccountsStatus.data = null;
                AccountsStatus.message = Resource.InternalServerError;
                AccountsStatus.code = Resource.InternalServerError;
                AccountsStatus.Succes = false;
                return AccountsStatus;
            }

        }
        #endregion


        #endregion

        #region Configuration
        //GET
        public HeyBankListResultVM<HeyBankConfigurationsGetAllVM> TAAS_Configuration_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<HeyBankConfigurationsGetAllVM> ConfigurationGetAll = new HeyBankListResultVM<HeyBankConfigurationsGetAllVM>();

            string ResponseTAAS = null;
            string RequestTAAS = 
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails");


                var ResultHeyBank = Hey.Configuration_GetAll(Config);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationGetAll.data = JsonConvert.DeserializeObject<List<HeyBankConfigurationsGetAllVM>>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.ConfigurationGetAll, B_Transaction);

                ConfigurationGetAll.code = ResponseConfigurations.code;
                ConfigurationGetAll.message = ResponseConfigurations.message;
                ConfigurationGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.ConfigurationGetAll, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationGetAll.data = null;
                ConfigurationGetAll.message = Resource.InternalServerError;
                ConfigurationGetAll.code = Resource.InternalServerError;
                ConfigurationGetAll.Succes = false;
                return ConfigurationGetAll;
            }

        }
        //POST
        public HeyBankResultVM TAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM ConfigurationCreate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Configuration)}:{JsonConvert.SerializeObject(Configuration)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails"
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.Configuration_Create(SignAndEncryptPayload<HeyBankConfigurationsCreateVM>(Configuration, Config), Config,OTP.authenticationcode);
                ResponseTAAS = ResultHeyBank.Content;
                ConfigurationCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesTAAS.ConfigurationCreate, B_Transaction);

                ConfigurationCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return ConfigurationCreate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.ConfigurationCreate, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationCreate.data = null;
                ConfigurationCreate.message = Resource.InternalServerError;
                ConfigurationCreate.code = Resource.InternalServerError;
                ConfigurationCreate.Succes = false;

                return ConfigurationCreate;
            }

        }
        //PATCH
        public HeyBankResultVM<HeyBankStatusVM> TAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> ConfigurationStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseTAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                ConfigurationStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    true, HeyBankTransaccionesTAAS.ConfigurationStatus, B_Transaction);

                _UnitOfWork.Commit();
                ConfigurationStatus.Succes = true;
                return ConfigurationStatus;
            }
            catch (Exception ex)
            {

                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.ConfigurationStatus, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationStatus.data = null;
                ConfigurationStatus.message = Resource.InternalServerError;
                ConfigurationStatus.code = Resource.InternalServerError;
                ConfigurationStatus.Succes = false;
                return ConfigurationStatus;
            }

        }
        //DELETE
        public HeyBankResultVM TAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM ConfigurationDelete = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(EmailId)}:{EmailId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails/{EmailId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseTAAS = ResultHeyBank.Content;
                ConfigurationDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.ConfigurationDelete, B_Transaction);

                ConfigurationDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationDelete;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.ConfigurationDelete, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationDelete.data = null;
                ConfigurationDelete.message = Resource.InternalServerError;
                ConfigurationDelete.code = Resource.InternalServerError;
                ConfigurationDelete.Succes = false;
                return ConfigurationDelete;
            }
        }
        #region Summary
        public HeyBankResultVM<HeyBankSummaryVM> TAAS_Configuration_Summary(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<HeyBankSummaryVM> ConfigurationSummary = new HeyBankResultVM<HeyBankSummaryVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{ nameof(B_Transaction)}:{ B_Transaction},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/account-holder-validation/summary");

                var ResultHeyBank = Hey.Summary(Config);
                ResponseTAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationSummary.data = JsonConvert.DeserializeObject<HeyBankSummaryVM>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    true, HeyBankTransaccionesTAAS.ConfigurationSummary, B_Transaction);

                _UnitOfWork.Commit();

                ConfigurationSummary.code = ResponseConfigurations.code;
                ConfigurationSummary.message = ResponseConfigurations.message;
                ConfigurationSummary.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                return ConfigurationSummary;
            }
            catch (Exception ex)
            {

                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.ConfigurationSummary, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationSummary.data = null;
                ConfigurationSummary.message = Resource.InternalServerError;
                ConfigurationSummary.code = Resource.InternalServerError;
                ConfigurationSummary.Succes = false;
                return ConfigurationSummary;
            }

        }

        #endregion
        #endregion

        #region WebHooks

        #region WebHook
        //GET
        public HeyBankListResultVM<GetWebHookVM> TAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<GetWebHookVM> WebHooksGetAll = new HeyBankListResultVM<GetWebHookVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);


                var ResultHeyBank = Hey.WebHooks_GetAll(Config, Page, PageSize);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetAll.data = JsonConvert.DeserializeObject<List<GetWebHookVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookGetAll, B_Transaction);

                WebHooksGetAll.code = ResponseWebHooks.code;
                WebHooksGetAll.message = ResponseWebHooks.message;
                WebHooksGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookGetAll, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetAll.data = null;
                WebHooksGetAll.message = Resource.InternalServerError;
                WebHooksGetAll.code = Resource.InternalServerError;
                WebHooksGetAll.Succes = false;
                return WebHooksGetAll;
            }

        }
        public HeyBankResultVM<GetWebHookVM> TAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<GetWebHookVM> WebHooksGetById = new HeyBankResultVM<GetWebHookVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_GetById(Config);
                ResponseTAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHook = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetById.data = JsonConvert.DeserializeObject<GetWebHookVM>(decryptAndVerifySignPayload(ResponseWebHook.data, Config));

                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookGetById, B_Transaction);

                WebHooksGetById.code = ResponseWebHook.code;
                WebHooksGetById.message = ResponseWebHook.message;
                WebHooksGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return WebHooksGetById;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookGetById, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetById.data = null;
                WebHooksGetById.message = Resource.InternalServerError;
                WebHooksGetById.code = Resource.InternalServerError;
                WebHooksGetById.Succes = false;
                return WebHooksGetById;
            }

        }

        //POST
        public HeyBankResultVM TAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                if (validationResults.Any())
                {
                    var errors = validationResults
                        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                        .ToList();
                    throw new ValidationException(string.Join("; ", errors));
                }

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookOAuth>(WeebHook, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesTAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }

        }
        public HeyBankResultVM TAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                //var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                //if (validationResults.Any())
                //{
                //    var errors = validationResults
                //        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                //        .ToList();
                //    throw new ValidationException(string.Join("; ", errors));
                //}

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookApiKey>(WeebHook, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesTAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }
        }

        //UPDATE
        public HeyBankResultVM TAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                //var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                //if (validationResults.Any())
                //{
                //    var errors = validationResults
                //        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                //        .ToList();
                //    throw new ValidationException(string.Join("; ", errors));
                //}
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");



                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookApiKeyVM>(WeebHook, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }
        public HeyBankResultVM TAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var validationResults = WeebHook.Validate(new ValidationContext(WeebHook)).ToList();
                if (validationResults.Any())
                {
                    var errors = validationResults
                        .SelectMany(vr => vr.MemberNames.Select(m => new { Field = m, Message = vr.ErrorMessage }))
                        .ToList();
                    throw new ValidationException(string.Join("; ", errors));
                }
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookOAuthVM>(WeebHook, Config), Config);
                ResponseTAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }

        //DELETE
        public HeyBankResultVM TAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM WebHookDelete = new HeyBankResultVM();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseTAAS = ResultHeyBank.Content;
                WebHookDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookDelete, B_Transaction);

                WebHookDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookDelete;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookDelete, B_Transaction);
                _UnitOfWork.Commit();

                WebHookDelete.data = null;
                WebHookDelete.message = Resource.InternalServerError;
                WebHookDelete.code = Resource.InternalServerError;
                WebHookDelete.Succes = false;
                return WebHookDelete;
            }
        }

        #endregion

        #region Notification
        public HeyBankListResultVM<GetWebHookNotificationVM> TAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<GetWebHookNotificationVM> WebHooksNotification = new HeyBankListResultVM<GetWebHookNotificationVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(IdEvent)}:{IdEvent}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksNotification").Valor);

                var ResultHeyBank = Hey.WebHooks_Notification(Config, DateStart, DateEnd, IdEvent, Page, PageSize);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksNotification.data = JsonConvert.DeserializeObject<List<GetWebHookNotificationVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookNotification, B_Transaction);

                WebHooksNotification.code = ResponseWebHooks.code;
                WebHooksNotification.message = ResponseWebHooks.message;
                WebHooksNotification.metadata = ResponseWebHooks.metadata;
                WebHooksNotification.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksNotification;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookNotification, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksNotification.data = null;
                WebHooksNotification.message = Resource.InternalServerError;
                WebHooksNotification.code = Resource.InternalServerError;
                WebHooksNotification.Succes = false;
                return WebHooksNotification;
            }

        }
        #endregion

        #region Events
        // Events
        public HeyBankListResultVM<GetWebHookEventVM> TAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<GetWebHookEventVM> WebHooksEvents = new HeyBankListResultVM<GetWebHookEventVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor);


                var ResultHeyBank = Hey.WebHooks_Events(Config, Page, PageSize);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksEvents.data = JsonConvert.DeserializeObject<List<GetWebHookEventVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookEvents, B_Transaction);

                WebHooksEvents.code = ResponseWebHooks.code;
                WebHooksEvents.message = ResponseWebHooks.message;
                WebHooksEvents.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksEvents;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookEvents, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksEvents.data = null;
                WebHooksEvents.message = Resource.InternalServerError;
                WebHooksEvents.code = Resource.InternalServerError;
                WebHooksEvents.Succes = false;
                return WebHooksEvents;
            }

        }
        public HeyBankResultVM<GetWebHookEventVM> TAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<GetWebHookEventVM> WebHookEvent = new HeyBankResultVM<GetWebHookEventVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(EventId)}:{EventId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor}/{EventId}");

                var ResultHeyBank = Hey.WebHooks_Event(Config);
                ResponseTAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHookEvent.data = JsonConvert.DeserializeObject<GetWebHookEventVM>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.WebHookEventsById, B_Transaction);

                WebHookEvent.code = ResponseWebHooks.code;
                WebHookEvent.message = ResponseWebHooks.message;
                WebHookEvent.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookEvent;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookEventsById, B_Transaction);
                _UnitOfWork.Commit();

                WebHookEvent.data = null;
                WebHookEvent.message = Resource.InternalServerError;
                WebHookEvent.code = Resource.InternalServerError;
                WebHookEvent.Succes = false;
                return WebHookEvent;
            }

        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> TAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> WebHooksStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token,_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseTAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                WebHooksStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsTAAS(null,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    true, HeyBankTransaccionesTAAS.WebHookStatus, B_Transaction);

                _UnitOfWork.Commit();
                WebHooksStatus.Succes = true;
                return WebHooksStatus;
            }
            catch (Exception ex)
            {

                SaveLogsTAAS(ex.Message,TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.WebHookStatus, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksStatus.data = null;
                WebHooksStatus.message = Resource.InternalServerError;
                WebHooksStatus.code = Resource.InternalServerError;
                WebHooksStatus.Succes = false;
                return WebHooksStatus;
            }

        }
        #endregion

        #endregion

        #region Token
        public HeyBankTokenResult TAAS_GetToken(X509Certificate2 Certificate, string Cookie)
        {
            HeyBankTokenResult TokenResult = new HeyBankTokenResult();
            try
            {
                var Credentials = TAAS_GetCredentials();
                HeyBank Hey = new HeyBank(null, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLToken").Valor);

                var GetToken = Hey.Get_Token(Credentials, Certificate, Cookie);
                if (GetToken.Estatus != HttpStatusCode.OK)
                {
                    TokenResult.Error = JsonConvert.DeserializeObject<HeyBankTokenErrorVM>(GetToken.Content);
                }
                else
                {
                    TokenResult.Token = JsonConvert.DeserializeObject<HeyBankTokenResponseVM>(GetToken.Content);
                }

                return TokenResult;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private HeyBankTokenRequestVM TAAS_GetCredentials()
        {
            try
            {
                HeyBankTokenRequestVM HeyBankTokenVM = new HeyBankTokenRequestVM()
                {
                    grant_type = _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "Grant_type").Valor,
                    client_id = EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "Client_id").Valor),
                    client_secret = EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "Client_secret").Valor),
                    scope = _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "Scope").Valor,
                };
                return HeyBankTokenVM;
            }
            catch (Exception)
            {
                return new HeyBankTokenRequestVM();
            }

        }
        #endregion

        #region Config
        private HeyBankConfigVM TAAS_Config(string B_Transaction)
        {
            return new HeyBankConfigVM
            {
                Cookie = EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "Cookie").Valor),
                Certificate2 = new X509Certificate2(EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "RutaClient_KeyStore_mTLS").Valor)
                    , EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "Client_Passwd").Valor)),
                B_Application = EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "B-application").Valor),
                B_Transaction = B_Transaction,
                PathServer_PublicKey_JWE = EncryptionService.Decrypt(_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "RutaServer_PublicKey_JWE").Valor),
            };
        }
        #endregion

        #endregion

        #region VAAS

        #region Account Holder Validations
        //GET
        public HeyBankResultVM<VAASGetAccountValidationsListVM> VAAS_AccountValidations_GetAll(string RequestId,int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<VAASGetAccountValidationsListVM> AccountValidationsGetAll = new HeyBankResultVM<VAASGetAccountValidationsListVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(RequestId)}:{RequestId}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccountValidations").Valor}/{RequestId}");


                var ResultHeyBank = Hey.VAAS_AccountValidations_GetAll(Config, Page, PageSize);
                ResponseVAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAccountValidations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AccountValidationsGetAll.data = JsonConvert.DeserializeObject<VAASGetAccountValidationsListVM>(decryptAndVerifySignPayload(ResponseAccountValidations.data, Config));

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.AccountsValidationGetAll, B_Transaction);

                AccountValidationsGetAll.code = ResponseAccountValidations.code;
                AccountValidationsGetAll.message = ResponseAccountValidations.message;
                AccountValidationsGetAll.metadata = ResponseAccountValidations.metadata;
                AccountValidationsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AccountValidationsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.AccountsValidationGetAll, B_Transaction);
                _UnitOfWork.Commit();

                AccountValidationsGetAll.metadata = null;
                AccountValidationsGetAll.data = null;
                AccountValidationsGetAll.message = Resource.InternalServerError;
                AccountValidationsGetAll.code = Resource.InternalServerError;
                AccountValidationsGetAll.Succes = false;
                return AccountValidationsGetAll;
            }

        }
        //POST
        public HeyBankResultVM VAAS_AccountValidations_Create(VAASCreateAccountValidationsVM AccountValidations, TypeAccountsValidated TypeAccountsValidated, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM AccountValidationsCreate = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(AccountValidations)}:{JsonConvert.SerializeObject(AccountValidations)}" +
                $"{nameof(TypeAccountsValidated)}:{TypeAccountsValidated}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccountValidations").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.VAAS_AccountValidations_Create(SignAndEncryptPayload<VAASCreateAccountValidationsVM>(AccountValidations, Config)
                    , Config, OTP.authenticationcode, TypeAccountsValidated);
                ResponseVAAS = ResultHeyBank.Content;
                AccountValidationsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    AccountValidationsCreate.data = ResultHeyBank.Location.Substring("/account-holder-validations/".Length);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesVAAS.AccountsValidationCreate, B_Transaction);

                AccountValidationsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return AccountValidationsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.AccountsValidationCreate, B_Transaction);
                _UnitOfWork.Commit();

                AccountValidationsCreate.data = null;
                AccountValidationsCreate.message = Resource.InternalServerError;
                AccountValidationsCreate.code = Resource.InternalServerError;
                AccountValidationsCreate.Succes = false;

                return AccountValidationsCreate;
            }

        }

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> VAAS_AccountValidations_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> AccountValidationsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAccountValidations").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseVAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                AccountValidationsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    true, HeyBankTransaccionesVAAS.AccountsValidationStatus, B_Transaction);

                _UnitOfWork.Commit();
                AccountValidationsStatus.Succes = true;
                return AccountValidationsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.AccountsValidationStatus, B_Transaction);
                _UnitOfWork.Commit();

                AccountValidationsStatus.data = null;
                AccountValidationsStatus.message = Resource.InternalServerError;
                AccountValidationsStatus.code = Resource.InternalServerError;
                AccountValidationsStatus.Succes = false;
                return AccountValidationsStatus;
            }

        }
        #endregion
        #endregion

        #region WebHooks

        #region WebHook
        //GET
        public HeyBankListResultVM<GetWebHookVM> VAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankListResultVM<GetWebHookVM> WebHooksGetAll = new HeyBankListResultVM<GetWebHookVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);


                var ResultHeyBank = Hey.WebHooks_GetAll(Config, Page, PageSize);
                ResponseVAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetAll.data = JsonConvert.DeserializeObject<List<GetWebHookVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookGetAll, B_Transaction);

                WebHooksGetAll.code = ResponseWebHooks.code;
                WebHooksGetAll.message = ResponseWebHooks.message;
                WebHooksGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookGetAll, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetAll.data = null;
                WebHooksGetAll.message = Resource.InternalServerError;
                WebHooksGetAll.code = Resource.InternalServerError;
                WebHooksGetAll.Succes = false;
                return WebHooksGetAll;
            }

        }
        public HeyBankResultVM<GetWebHookVM> VAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<GetWebHookVM> WebHooksGetById = new HeyBankResultVM<GetWebHookVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_GetById(Config);
                ResponseVAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHook = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetById.data = JsonConvert.DeserializeObject<GetWebHookVM>(decryptAndVerifySignPayload(ResponseWebHook.data, Config));

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookGetById, B_Transaction);

                WebHooksGetById.code = ResponseWebHook.code;
                WebHooksGetById.message = ResponseWebHook.message;
                WebHooksGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return WebHooksGetById;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookGetById, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetById.data = null;
                WebHooksGetById.message = Resource.InternalServerError;
                WebHooksGetById.code = Resource.InternalServerError;
                WebHooksGetById.Succes = false;
                return WebHooksGetById;
            }

        }

        //POST
        public HeyBankResultVM VAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookOAuth>(WeebHook, Config), Config);
                ResponseVAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesVAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }

        }
        public HeyBankResultVM VAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookApiKey>(WeebHook, Config), Config);
                ResponseVAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesVAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }
        }

        //UPDATE
        public HeyBankResultVM VAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");



                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookApiKeyVM>(WeebHook, Config), Config);
                ResponseVAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }
        public HeyBankResultVM VAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookOAuthVM>(WeebHook, Config), Config);
                ResponseVAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }

        //DELETE
        public HeyBankResultVM VAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM WebHookDelete = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseVAAS = ResultHeyBank.Content;
                WebHookDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookDelete, B_Transaction);

                WebHookDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookDelete;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookDelete, B_Transaction);
                _UnitOfWork.Commit();

                WebHookDelete.data = null;
                WebHookDelete.message = Resource.InternalServerError;
                WebHookDelete.code = Resource.InternalServerError;
                WebHookDelete.Succes = false;
                return WebHookDelete;
            }
        }

        #endregion

        #region Notification
        public HeyBankListResultVM<GetWebHookNotificationVM> VAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankListResultVM<GetWebHookNotificationVM> WebHooksNotification = new HeyBankListResultVM<GetWebHookNotificationVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(IdEvent)}:{IdEvent}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksNotification").Valor);

                var ResultHeyBank = Hey.WebHooks_Notification(Config, DateStart, DateEnd, IdEvent, Page, PageSize);
                ResponseVAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksNotification.data = JsonConvert.DeserializeObject<List<GetWebHookNotificationVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookNotification, B_Transaction);

                WebHooksNotification.code = ResponseWebHooks.code;
                WebHooksNotification.message = ResponseWebHooks.message;
                WebHooksNotification.metadata = ResponseWebHooks.metadata;
                WebHooksNotification.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksNotification;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookNotification, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksNotification.data = null;
                WebHooksNotification.message = Resource.InternalServerError;
                WebHooksNotification.code = Resource.InternalServerError;
                WebHooksNotification.Succes = false;
                return WebHooksNotification;
            }

        }
        #endregion

        #region Events
        // Events
        public HeyBankListResultVM<GetWebHookEventVM> VAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankListResultVM<GetWebHookEventVM> WebHooksEvents = new HeyBankListResultVM<GetWebHookEventVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor);


                var ResultHeyBank = Hey.WebHooks_Events(Config, Page, PageSize);
                ResponseVAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksEvents.data = JsonConvert.DeserializeObject<List<GetWebHookEventVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookEvents, B_Transaction);

                WebHooksEvents.code = ResponseWebHooks.code;
                WebHooksEvents.message = ResponseWebHooks.message;
                WebHooksEvents.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksEvents;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookEvents, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksEvents.data = null;
                WebHooksEvents.message = Resource.InternalServerError;
                WebHooksEvents.code = Resource.InternalServerError;
                WebHooksEvents.Succes = false;
                return WebHooksEvents;
            }

        }
        public HeyBankResultVM<GetWebHookEventVM> VAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<GetWebHookEventVM> WebHookEvent = new HeyBankResultVM<GetWebHookEventVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(EventId)}:{EventId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor}/{EventId}");

                var ResultHeyBank = Hey.WebHooks_Event(Config);
                ResponseVAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHookEvent.data = JsonConvert.DeserializeObject<GetWebHookEventVM>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.WebHookEventsById, B_Transaction);

                WebHookEvent.code = ResponseWebHooks.code;
                WebHookEvent.message = ResponseWebHooks.message;
                WebHookEvent.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookEvent;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookEventsById, B_Transaction);
                _UnitOfWork.Commit();

                WebHookEvent.data = null;
                WebHookEvent.message = Resource.InternalServerError;
                WebHookEvent.code = Resource.InternalServerError;
                WebHookEvent.Succes = false;
                return WebHookEvent;
            }

        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> VAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> WebHooksStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseVAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                WebHooksStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    true, HeyBankTransaccionesVAAS.WebHookStatus, B_Transaction);

                _UnitOfWork.Commit();
                WebHooksStatus.Succes = true;
                return WebHooksStatus;
            }
            catch (Exception ex)
            {

                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.WebHookStatus, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksStatus.data = null;
                WebHooksStatus.message = Resource.InternalServerError;
                WebHooksStatus.code = Resource.InternalServerError;
                WebHooksStatus.Succes = false;
                return WebHooksStatus;
            }

        }
        #endregion

        #endregion

        #region Configuration
        //GET
        public HeyBankListResultVM<HeyBankConfigurationsGetAllVM> VAAS_Configuration_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankListResultVM<HeyBankConfigurationsGetAllVM> ConfigurationGetAll = new HeyBankListResultVM<HeyBankConfigurationsGetAllVM>();

            string ResponseVAAS = null;
            string RequestVAAS =
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails");


                var ResultHeyBank = Hey.Configuration_GetAll(Config);
                ResponseVAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationGetAll.data = JsonConvert.DeserializeObject<List<HeyBankConfigurationsGetAllVM>>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.ConfigurationGetAll, B_Transaction);

                ConfigurationGetAll.code = ResponseConfigurations.code;
                ConfigurationGetAll.message = ResponseConfigurations.message;
                ConfigurationGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.ConfigurationGetAll, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationGetAll.data = null;
                ConfigurationGetAll.message = Resource.InternalServerError;
                ConfigurationGetAll.code = Resource.InternalServerError;
                ConfigurationGetAll.Succes = false;
                return ConfigurationGetAll;
            }

        }
        //POST
        public HeyBankResultVM VAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM ConfigurationCreate = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(Configuration)}:{JsonConvert.SerializeObject(Configuration)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails"
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.Configuration_Create(SignAndEncryptPayload<HeyBankConfigurationsCreateVM>(Configuration, Config), Config, OTP.authenticationcode);
                ResponseVAAS = ResultHeyBank.Content;
                ConfigurationCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesVAAS.ConfigurationCreate, B_Transaction);

                ConfigurationCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return ConfigurationCreate;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.ConfigurationCreate, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationCreate.data = null;
                ConfigurationCreate.message = Resource.InternalServerError;
                ConfigurationCreate.code = Resource.InternalServerError;
                ConfigurationCreate.Succes = false;

                return ConfigurationCreate;
            }

        }
        //OPTIONS
        public HeyBankResultVM<HeyBankStatusVM> VAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> ConfigurationStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseVAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                ConfigurationStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    true, HeyBankTransaccionesVAAS.ConfigurationStatus, B_Transaction);

                _UnitOfWork.Commit();
                ConfigurationStatus.Succes = true;
                return ConfigurationStatus;
            }
            catch (Exception ex)
            {

                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.ConfigurationStatus, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationStatus.data = null;
                ConfigurationStatus.message = Resource.InternalServerError;
                ConfigurationStatus.code = Resource.InternalServerError;
                ConfigurationStatus.Succes = false;
                return ConfigurationStatus;
            }

        }
        //DELETE
        public HeyBankResultVM VAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM ConfigurationDelete = new HeyBankResultVM();

            string ResponseVAAS = null;
            string RequestVAAS = $"{nameof(EmailId)}:{EmailId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails/{EmailId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseVAAS = ResultHeyBank.Content;
                ConfigurationDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesVAAS.ConfigurationDelete, B_Transaction);

                ConfigurationDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationDelete;
            }
            catch (Exception ex)
            {
                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.ConfigurationDelete, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationDelete.data = null;
                ConfigurationDelete.message = Resource.InternalServerError;
                ConfigurationDelete.code = Resource.InternalServerError;
                ConfigurationDelete.Succes = false;
                return ConfigurationDelete;
            }
        }

        #region Summary
        public HeyBankResultVM<HeyBankSummaryVM> VAAS_Configuration_Summary(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankVAASLog VAASLogRequest = new HeyBankVAASLog();
            HeyBankVAASLog VAASLogResponse = new HeyBankVAASLog();
            HeyBankVAASTransacciones VAASTransacciones = new HeyBankVAASTransacciones();
            HeyBankResultVM<HeyBankSummaryVM> ConfigurationSummary = new HeyBankResultVM<HeyBankSummaryVM>();

            string ResponseVAAS = null;
            string RequestVAAS = $"{ nameof(B_Transaction)}:{ B_Transaction},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = VAAS_Config(B_Transaction);
                var GetToken = VAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/account-holder-validation/summary");

                var ResultHeyBank = Hey.Summary(Config);
                ResponseVAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationSummary.data = JsonConvert.DeserializeObject<HeyBankSummaryVM>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsVAAS(null, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                    true, HeyBankTransaccionesVAAS.ConfigurationSummary, B_Transaction);

                _UnitOfWork.Commit();

                ConfigurationSummary.code = ResponseConfigurations.code;
                ConfigurationSummary.message = ResponseConfigurations.message;
                ConfigurationSummary.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                return ConfigurationSummary;
            }
            catch (Exception ex)
            {

                SaveLogsVAAS(ex.Message, VAASLogRequest, VAASLogResponse, VAASTransacciones, RequestVAAS, ResponseVAAS, UserId,
                 false, HeyBankTransaccionesVAAS.ConfigurationSummary, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationSummary.data = null;
                ConfigurationSummary.message = Resource.InternalServerError;
                ConfigurationSummary.code = Resource.InternalServerError;
                ConfigurationSummary.Succes = false;
                return ConfigurationSummary;
            }

        }

        #endregion

        #endregion

        #region Token
        public HeyBankTokenResult VAAS_GetToken(X509Certificate2 Certificate, string Cookie)
        {
            HeyBankTokenResult TokenResult = new HeyBankTokenResult();
            try
            {
                var Credentials = VAAS_GetCredentials();
                HeyBank Hey = new HeyBank(null, _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLToken").Valor);

                var GetToken = Hey.Get_Token(Credentials, Certificate, Cookie);
                if (GetToken.Estatus != HttpStatusCode.OK)
                {
                    TokenResult.Error = JsonConvert.DeserializeObject<HeyBankTokenErrorVM>(GetToken.Content);
                }
                else
                {
                    TokenResult.Token = JsonConvert.DeserializeObject<HeyBankTokenResponseVM>(GetToken.Content);
                }

                return TokenResult;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private HeyBankTokenRequestVM VAAS_GetCredentials()
        {
            try
            {
                HeyBankTokenRequestVM HeyBankTokenVM = new HeyBankTokenRequestVM()
                {
                    grant_type = _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "Grant_type").Valor,
                    client_id = EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "Client_id").Valor),
                    client_secret = EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "Client_secret").Valor),
                    scope = _HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "Scope").Valor,
                };
                return HeyBankTokenVM;
            }
            catch (Exception)
            {
                return new HeyBankTokenRequestVM();
            }

        }
        #endregion

        #region Config

        private HeyBankConfigVM VAAS_Config(string B_Transaction)
        {
            return new HeyBankConfigVM
            {
                Cookie = EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "Cookie").Valor),
                Certificate2 = new X509Certificate2(EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "RutaClient_KeyStore_mTLS").Valor)
                    , EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "Client_Passwd").Valor)),
                B_Application = EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "B-application").Valor),
                B_Transaction = B_Transaction,
                PathServer_PublicKey_JWE = EncryptionService.Decrypt(_HeyBankVAASConfigRepository.GetSingle(x => x.Nombre == "RutaServer_PublicKey_JWE").Valor),
            };
        }

        #endregion

        #endregion

        #region DAAS

        #region Interbank Transfers


        //GET
        public HeyBankResultVM<DAASGetInterbankTransferVM> DAAS_InterbankTransfers_GetAll(
            string AccountID, DAASTypeTransfer TypeTransfer,DateTime DateStart,
             DateTime DateEnd, int UserId, int? Page = null, 
             PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInterbankTransferVM> InterbankTransfersGetAll = new HeyBankResultVM<DAASGetInterbankTransferVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(AccountID)}:{AccountID}," +
                $"{nameof(TypeTransfer)}:{TypeTransfer}," +
                $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor);


                var ResultHeyBank = Hey.DAAS_InterbankTransfers_GetAll(Config,AccountID,TypeTransfer,DateStart,DateEnd, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InterbankTransfersGetAll.data = JsonConvert.DeserializeObject<DAASGetInterbankTransferVM>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InterbankTransfersGetAll, B_Transaction);

                InterbankTransfersGetAll.code = ResponseInterbankTransfers.code;
                InterbankTransfersGetAll.message = ResponseInterbankTransfers.message;
                InterbankTransfersGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return InterbankTransfersGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersGetAll, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersGetAll.data = null;
                InterbankTransfersGetAll.message = Resource.InternalServerError;
                InterbankTransfersGetAll.code = Resource.InternalServerError;
                InterbankTransfersGetAll.Succes = false;
                return InterbankTransfersGetAll;
            }

        }

        public HeyBankResultVM<DAASGetInterbankTransferListVM> DAAS_InterbankTransfers_GetById(string TransferId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInterbankTransferListVM> InterbankTransfersGetById = new HeyBankResultVM<DAASGetInterbankTransferListVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(TransferId)}:{TransferId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}/{TransferId}");

                var ResultHeyBank = Hey.DAAS_InterbankTransfers_GetById(Config);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InterbankTransfersGetById.data = JsonConvert.DeserializeObject<DAASGetInterbankTransferListVM>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InterbankTransfersGetById, B_Transaction);

                InterbankTransfersGetById.code = ResponseInterbankTransfers.code;
                InterbankTransfersGetById.message = ResponseInterbankTransfers.message;
                InterbankTransfersGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InterbankTransfersGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersGetById, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersGetById.data = null;
                InterbankTransfersGetById.message = Resource.InternalServerError;
                InterbankTransfersGetById.code = Resource.InternalServerError;
                InterbankTransfersGetById.Succes = false;
                return InterbankTransfersGetById;
            }

        }

        public HeyBankResultVM<DAASGetInterbankTransferReceiptVM> DAAS_InterbankTransfers_Receipt(string TransferId,DateTime TransferDate, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInterbankTransferReceiptVM> InterbankTransfersReceipt = new HeyBankResultVM<DAASGetInterbankTransferReceiptVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(TransferId)}:{TransferId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}/{TransferId}/receipt");

                var ResultHeyBank = Hey.DAAS_InterbankTransfers_Receipt(Config,TransferDate);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InterbankTransfersReceipt.data = JsonConvert.DeserializeObject<DAASGetInterbankTransferReceiptVM>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InterbankTransfersReceipt, B_Transaction);

                InterbankTransfersReceipt.code = ResponseInterbankTransfers.code;
                InterbankTransfersReceipt.message = ResponseInterbankTransfers.message;
                InterbankTransfersReceipt.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InterbankTransfersReceipt;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersReceipt, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersReceipt.data = null;
                InterbankTransfersReceipt.message = Resource.InternalServerError;
                InterbankTransfersReceipt.code = Resource.InternalServerError;
                InterbankTransfersReceipt.Succes = false;
                return InterbankTransfersReceipt;
            }

        }

        //POST
        public HeyBankResultVM DAAS_InterbankTransfers_Create(DAASCreateInterbankTransferVM InterbankTransfer, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM InterbankTransferCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(InterbankTransfer)}:{JsonConvert.SerializeObject(InterbankTransfer)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.DAAS_InterbankTransfers_Create(SignAndEncryptPayload<DAASCreateInterbankTransferVM>(InterbankTransfer, Config), Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                InterbankTransferCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    InterbankTransferCreate.data = ResultHeyBank.Location.Split('=').Last();

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.InterbankTransfersCreate, B_Transaction);

                InterbankTransferCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return InterbankTransferCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersCreate, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransferCreate.data = null;
                InterbankTransferCreate.message = Resource.InternalServerError;
                InterbankTransferCreate.code = Resource.InternalServerError;
                InterbankTransferCreate.Succes = false;

                return InterbankTransferCreate;
            }

        }


        #region Schedules
        //GET
        public HeyBankResultVM<DAASGetInterbankTransferSchedulesVM> DAAS_InterbankTransfers_Schedules_GetAll(string AccountId, DAASTypeTransfer TypeTransfer, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInterbankTransferSchedulesVM> InterbankTransfersSchedules = new HeyBankResultVM<DAASGetInterbankTransferSchedulesVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(AccountId)}:{AccountId}," +
                $"{nameof(TypeTransfer)}:{TypeTransfer}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}/schedules");

                var ResultHeyBank = Hey.DAAS_InterbankTransfers_Schedules_GetAll(Config, AccountId, TypeTransfer, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InterbankTransfersSchedules.data = JsonConvert.DeserializeObject<DAASGetInterbankTransferSchedulesVM>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InterbankTransfersSchedulesGetAll, B_Transaction);

                InterbankTransfersSchedules.code = ResponseInterbankTransfers.code;
                InterbankTransfersSchedules.message = ResponseInterbankTransfers.message;
                InterbankTransfersSchedules.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InterbankTransfersSchedules;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersSchedulesGetAll, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransfersSchedules.data = null;
                InterbankTransfersSchedules.message = Resource.InternalServerError;
                InterbankTransfersSchedules.code = Resource.InternalServerError;
                InterbankTransfersSchedules.Succes = false;
                return InterbankTransfersSchedules;
            }

        }
        //POST
        public HeyBankResultVM DAAS_InterbankTransfers_Schedules_Create(DAASCreateInterbankTransferSchedulesVM InterbankTransfer, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM InterbankTransferCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(InterbankTransfer)}:{JsonConvert.SerializeObject(InterbankTransfer)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}/schedules"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.DAAS_InterbankTransfers_Schedules_Create(SignAndEncryptPayload<DAASCreateInterbankTransferSchedulesVM>(InterbankTransfer, Config), Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                InterbankTransferCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    InterbankTransferCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.InterbankTransfersSchedulesCreate, B_Transaction);

                InterbankTransferCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return InterbankTransferCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersSchedulesCreate, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransferCreate.data = null;
                InterbankTransferCreate.message = Resource.InternalServerError;
                InterbankTransferCreate.code = Resource.InternalServerError;
                InterbankTransferCreate.Succes = false;

                return InterbankTransferCreate;
            }

        }

        //DELETE
        public HeyBankResultVM DAAS_InterbankTransfers_Schedules_Delete(string TransferScheduleId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM DAAS_InterbankTransfers_SchedulesDelete = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(TransferScheduleId)}:{TransferScheduleId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor}/schedules/{TransferScheduleId}");

                var ResultHeyBank = Hey.DAAS_InterbankTransfers_Schedules_Delete(Config);
                ResponseDAAS = ResultHeyBank.Content;
                DAAS_InterbankTransfers_SchedulesDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InterbankTransfersSchedulesDelete, B_Transaction);

                DAAS_InterbankTransfers_SchedulesDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return DAAS_InterbankTransfers_SchedulesDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersSchedulesDelete, B_Transaction);
                _UnitOfWork.Commit();

                DAAS_InterbankTransfers_SchedulesDelete.data = null;
                DAAS_InterbankTransfers_SchedulesDelete.message = Resource.InternalServerError;
                DAAS_InterbankTransfers_SchedulesDelete.code = Resource.InternalServerError;
                DAAS_InterbankTransfers_SchedulesDelete.Succes = false;
                return DAAS_InterbankTransfers_SchedulesDelete;
            }
        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> DAAS_InterbankTransfer_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> InterbankTransferStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInterbankTransfers").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                InterbankTransferStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.InterbankTransfersStatus, B_Transaction);

                _UnitOfWork.Commit();
                InterbankTransferStatus.Succes = true;
                return InterbankTransferStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InterbankTransfersStatus, B_Transaction);
                _UnitOfWork.Commit();

                InterbankTransferStatus.data = null;
                InterbankTransferStatus.message = Resource.InternalServerError;
                InterbankTransferStatus.code = Resource.InternalServerError;
                InterbankTransferStatus.Succes = false;
                return InterbankTransferStatus;
            }

        }
        #endregion

        #endregion

        #region Internal Transfers
        //GET
        public HeyBankResultVM<DAASGetInternalTransferVM> DAAS_InternalTransfers_GetAll(
            string AccountID, DateTime DateStart,
             DateTime DateEnd, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInternalTransferVM> InternalTransfersGetAll = new HeyBankResultVM<DAASGetInternalTransferVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(AccountID)}:{AccountID}," +
                $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor);


                var ResultHeyBank = Hey.DAAS_InternalTransfers_GetAll(Config, AccountID, DateStart, DateEnd, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseInternalTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InternalTransfersGetAll.data = JsonConvert.DeserializeObject<DAASGetInternalTransferVM>(decryptAndVerifySignPayload(ResponseInternalTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InternalTransfersGetAll, B_Transaction);

                InternalTransfersGetAll.code = ResponseInternalTransfers.code;
                InternalTransfersGetAll.message = ResponseInternalTransfers.message;
                InternalTransfersGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return InternalTransfersGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersGetAll, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransfersGetAll.data = null;
                InternalTransfersGetAll.message = Resource.InternalServerError;
                InternalTransfersGetAll.code = Resource.InternalServerError;
                InternalTransfersGetAll.Succes = false;
                return InternalTransfersGetAll;
            }

        }

        public HeyBankResultVM<DAASGetInternalTransferTransferList> DAAS_InternalTransfers_GetById(string TransferId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInternalTransferTransferList> InternalTransfersGetById = new HeyBankResultVM<DAASGetInternalTransferTransferList>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(TransferId)}:{TransferId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor}/{TransferId}");

                var ResultHeyBank = Hey.DAAS_InternalTransfers_GetById(Config);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InternalTransfersGetById.data = JsonConvert.DeserializeObject<DAASGetInternalTransferTransferList>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InternalTransfersGetById, B_Transaction);

                InternalTransfersGetById.code = ResponseInterbankTransfers.code;
                InternalTransfersGetById.message = ResponseInterbankTransfers.message;
                InternalTransfersGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InternalTransfersGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersGetById, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransfersGetById.data = null;
                InternalTransfersGetById.message = Resource.InternalServerError;
                InternalTransfersGetById.code = Resource.InternalServerError;
                InternalTransfersGetById.Succes = false;
                return InternalTransfersGetById;
            }

        }

        public HeyBankResultVM<DAASGetInterbankTransferReceiptVM> DAAS_InternalTransfers_Receipt(string TransferId, DateTime TransferDate, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInterbankTransferReceiptVM> InternalTransfersReceipt = new HeyBankResultVM<DAASGetInterbankTransferReceiptVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(TransferId)}:{TransferId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor}/{TransferId}/receipt");

                var ResultHeyBank = Hey.DAAS_IntenalkTransfers_Receipt(Config, TransferDate);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseInterbankTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InternalTransfersReceipt.data = JsonConvert.DeserializeObject<DAASGetInterbankTransferReceiptVM>(decryptAndVerifySignPayload(ResponseInterbankTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InternalTransfersReceipt, B_Transaction);

                InternalTransfersReceipt.code = ResponseInterbankTransfers.code;
                InternalTransfersReceipt.message = ResponseInterbankTransfers.message;
                InternalTransfersReceipt.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InternalTransfersReceipt;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersReceipt, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransfersReceipt.data = null;
                InternalTransfersReceipt.message = Resource.InternalServerError;
                InternalTransfersReceipt.code = Resource.InternalServerError;
                InternalTransfersReceipt.Succes = false;
                return InternalTransfersReceipt;
            }

        }

        //POST
        public HeyBankResultVM DAAS_InternalTransfers_Create(DAASCreateInternalTransferVM InternalTransfer, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM InternalTransferCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(InternalTransfer)}:{JsonConvert.SerializeObject(InternalTransfer)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor}"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.DAAS_InternalTransfers_Create(SignAndEncryptPayload<DAASCreateInternalTransferVM>(InternalTransfer, Config), Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                InternalTransferCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    InternalTransferCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.InternalTransfersCreate, B_Transaction);

                InternalTransferCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return InternalTransferCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersCreate, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransferCreate.data = null;
                InternalTransferCreate.message = Resource.InternalServerError;
                InternalTransferCreate.code = Resource.InternalServerError;
                InternalTransferCreate.Succes = false;

                return InternalTransferCreate;
            }

        }

        #region Schedules
        //GET
        public HeyBankResultVM<DAASGetInternalTransferSchedulesVM> DAAS_InternalTransfers_Schedules_GetAll(string AccountId, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInternalTransferSchedulesVM> InternalTransfersSchedules = new HeyBankResultVM<DAASGetInternalTransferSchedulesVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(AccountId)}:{AccountId}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor}/schedules");

                var ResultHeyBank = Hey.DAAS_InternalTransfers_Schedules_GetAll(Config, AccountId, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseInternalTransfers = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    InternalTransfersSchedules.data = JsonConvert.DeserializeObject<DAASGetInternalTransferSchedulesVM>(decryptAndVerifySignPayload(ResponseInternalTransfers.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InternalTransfersSchedulesGetAll, B_Transaction);

                InternalTransfersSchedules.code = ResponseInternalTransfers.code;
                InternalTransfersSchedules.message = ResponseInternalTransfers.message;
                InternalTransfersSchedules.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return InternalTransfersSchedules;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersSchedulesGetAll, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransfersSchedules.data = null;
                InternalTransfersSchedules.message = Resource.InternalServerError;
                InternalTransfersSchedules.code = Resource.InternalServerError;
                InternalTransfersSchedules.Succes = false;
                return InternalTransfersSchedules;
            }

        }
        //POST
        public HeyBankResultVM DAAS_InternalTransfers_Schedules_Create(DAASCreateInternalTransferSchedulesVM InternalTransfer, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM InternalTransferCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(InternalTransfer)}:{JsonConvert.SerializeObject(InternalTransfer)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor}/schedules"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.DAAS_InternalTransfers_Schedules_Create(SignAndEncryptPayload<DAASCreateInternalTransferSchedulesVM>(InternalTransfer, Config), Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                InternalTransferCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    InternalTransferCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.InternalTransfersSchedulesCreate, B_Transaction);

                InternalTransferCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return InternalTransferCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersSchedulesCreate, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransferCreate.data = null;
                InternalTransferCreate.message = Resource.InternalServerError;
                InternalTransferCreate.code = Resource.InternalServerError;
                InternalTransferCreate.Succes = false;

                return InternalTransferCreate;
            }

        }

        //DELETE
        public HeyBankResultVM DAAS_InternalTransfers_Schedules_Delete(string TransferScheduleId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM DAAS_InternalTransfers_SchedulesDelete = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(TransferScheduleId)}:{TransferScheduleId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor}/schedules/{TransferScheduleId}");

                var ResultHeyBank = Hey.DAAS_InternalTransfers_Schedules_Delete(Config);
                ResponseDAAS = ResultHeyBank.Content;
                DAAS_InternalTransfers_SchedulesDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.InternalTransfersSchedulesDelete, B_Transaction);

                DAAS_InternalTransfers_SchedulesDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return DAAS_InternalTransfers_SchedulesDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersSchedulesDelete, B_Transaction);
                _UnitOfWork.Commit();

                DAAS_InternalTransfers_SchedulesDelete.data = null;
                DAAS_InternalTransfers_SchedulesDelete.message = Resource.InternalServerError;
                DAAS_InternalTransfers_SchedulesDelete.code = Resource.InternalServerError;
                DAAS_InternalTransfers_SchedulesDelete.Succes = false;
                return DAAS_InternalTransfers_SchedulesDelete;
            }
        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> DAAS_InternalTransfer_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> InternalTransferStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlInternalTransfers").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                InternalTransferStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.InternalTransfersStatus, B_Transaction);

                _UnitOfWork.Commit();
                InternalTransferStatus.Succes = true;
                return InternalTransferStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.InternalTransfersStatus, B_Transaction);
                _UnitOfWork.Commit();

                InternalTransferStatus.data = null;
                InternalTransferStatus.message = Resource.InternalServerError;
                InternalTransferStatus.code = Resource.InternalServerError;
                InternalTransferStatus.Succes = false;
                return InternalTransferStatus;
            }

        }
        #endregion

        #endregion

        #region Massive Operations
        //GET
        public HeyBankResultVM<DAASGetInternalTransferTransferList> DAAS_MassiveOperations_GetById(string MassiveOperationId, DAASMassiveOperationsStatus Status, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<DAASGetInternalTransferTransferList> MassiveOperationsGetById = new HeyBankResultVM<DAASGetInternalTransferTransferList>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(MassiveOperationId)}:{MassiveOperationId}," +
                $"{nameof(Status)}:{Status}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMassiveOperations").Valor}/{MassiveOperationId}");

                var ResultHeyBank = Hey.DAAS_MassiveOperations_GetById(Config,Status,Page,PageSize);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseMassiveOperations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    MassiveOperationsGetById.data = JsonConvert.DeserializeObject<DAASGetInternalTransferTransferList>(decryptAndVerifySignPayload(ResponseMassiveOperations.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.MassiveOperationsGetById, B_Transaction);

                MassiveOperationsGetById.code = ResponseMassiveOperations.code;
                MassiveOperationsGetById.message = ResponseMassiveOperations.message;
                MassiveOperationsGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return MassiveOperationsGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.MassiveOperationsGetById, B_Transaction);
                _UnitOfWork.Commit();

                MassiveOperationsGetById.data = null;
                MassiveOperationsGetById.message = Resource.InternalServerError;
                MassiveOperationsGetById.code = Resource.InternalServerError;
                MassiveOperationsGetById.Succes = false;
                return MassiveOperationsGetById;
            }

        }

        //POST
        public HeyBankResultVM DAAS_MassiveOperations_Create(HeyBankCreateMassiveOperationsVM MassiveOperations, DAASMassiveOperations MassiveOperation, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM MassiveOperationsCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(MassiveOperations)}:{JsonConvert.SerializeObject(MassiveOperations)}" +
                $"{nameof(MassiveOperation)}:{MassiveOperation}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMassiveOperations").Valor}"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.DAAS_MassiveOperations_Create(SignAndEncryptPayload<HeyBankCreateMassiveOperationsVM>(MassiveOperations, Config), MassiveOperation, Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                MassiveOperationsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    MassiveOperationsCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.MassiveOperationsCreate, B_Transaction);

                MassiveOperationsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return MassiveOperationsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.MassiveOperationsCreate, B_Transaction);
                _UnitOfWork.Commit();

                MassiveOperationsCreate.data = null;
                MassiveOperationsCreate.message = Resource.InternalServerError;
                MassiveOperationsCreate.code = Resource.InternalServerError;
                MassiveOperationsCreate.Succes = false;

                return MassiveOperationsCreate;
            }

        }

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> DAAS_MassiveOperations_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> MassiveOperationsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMassiveOperations").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                MassiveOperationsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.MassiveOperationsStatus, B_Transaction);

                _UnitOfWork.Commit();
                MassiveOperationsStatus.Succes = true;
                return MassiveOperationsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.MassiveOperationsStatus, B_Transaction);
                _UnitOfWork.Commit();

                MassiveOperationsStatus.data = null;
                MassiveOperationsStatus.message = Resource.InternalServerError;
                MassiveOperationsStatus.code = Resource.InternalServerError;
                MassiveOperationsStatus.Succes = false;
                return MassiveOperationsStatus;
            }

        }
        #endregion
        #endregion

        #region  Recipient Accounts

        //GET
        public HeyBankListResultVM<DAASGetRecipientAccountsVM> DAAS_RecipientAccounts_GetAll(string OwnerId, int UserId,string RequestId = null, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankListResultVM<DAASGetRecipientAccountsVM> RecipientAccountsGetAll = new HeyBankListResultVM<DAASGetRecipientAccountsVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(OwnerId)}:{OwnerId}," +
                $"{nameof(RequestId)}:{RequestId}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRecipientAccounts").Valor);


                var ResultHeyBank = Hey.DAAS_RecipientAccounts_GetAll(Config,OwnerId,RequestId, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    RecipientAccountsGetAll.data = JsonConvert.DeserializeObject<List<DAASGetRecipientAccountsVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.RecipientAccountsGetAll, B_Transaction);

                RecipientAccountsGetAll.code = ResponseWebHooks.code;
                RecipientAccountsGetAll.message = ResponseWebHooks.message;
                RecipientAccountsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return RecipientAccountsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.RecipientAccountsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                RecipientAccountsGetAll.data = null;
                RecipientAccountsGetAll.message = Resource.InternalServerError;
                RecipientAccountsGetAll.code = Resource.InternalServerError;
                RecipientAccountsGetAll.Succes = false;
                return RecipientAccountsGetAll;
            }

        }

        //POST
        public HeyBankResultVM DAAS_RecipientAccounts_Create(DAASCreateRecipientAccountsVM RecipientAccounts, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM RecipientAccountsCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(RecipientAccounts)}:{JsonConvert.SerializeObject(RecipientAccounts)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRecipientAccounts").Valor}"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.DAAS_RecipientAccounts_Create(SignAndEncryptPayload<DAASCreateRecipientAccountsVM>(RecipientAccounts, Config), Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                RecipientAccountsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    RecipientAccountsCreate.data = ResultHeyBank.Location.Split('=').Last();

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.RecipientAccountsCreate, B_Transaction);

                RecipientAccountsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return RecipientAccountsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.RecipientAccountsCreate, B_Transaction);
                _UnitOfWork.Commit();

                RecipientAccountsCreate.data = null;
                RecipientAccountsCreate.message = Resource.InternalServerError;
                RecipientAccountsCreate.code = Resource.InternalServerError;
                RecipientAccountsCreate.Succes = false;

                return RecipientAccountsCreate;
            }

        }

        //UPDATE
        public HeyBankResultVM DAAS_RecipientAccounts_Update(DAASUpdateRecipientAccountsVM RecipientAccounts, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM RecipientAccountsUpdate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = 
                $"{nameof(RecipientAccounts)}:{JsonConvert.SerializeObject(RecipientAccounts)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRecipientAccounts").Valor}");



                var ResultHeyBank = Hey.DAAS_RecipientAccounts_Update(SignAndEncryptPayload<DAASUpdateRecipientAccountsVM>(RecipientAccounts, Config), Config);
                ResponseDAAS = ResultHeyBank.Content;
                RecipientAccountsUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.RecipientAccountsUpdate, B_Transaction);

                RecipientAccountsUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return RecipientAccountsUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.RecipientAccountsUpdate, B_Transaction);
                _UnitOfWork.Commit();

                RecipientAccountsUpdate.data = null;
                RecipientAccountsUpdate.message = Resource.InternalServerError;
                RecipientAccountsUpdate.code = Resource.InternalServerError;
                RecipientAccountsUpdate.Succes = false;

                return RecipientAccountsUpdate;
            }
        }

        //DELETE
        public HeyBankResultVM DAAS_RecipientAccounts_Delete(DAASDeleteRecipientAccountsVM RecipientAccounts, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM RecipientAccountsDelete = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS =
                $"{nameof(RecipientAccounts)}:{JsonConvert.SerializeObject(RecipientAccounts)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRecipientAccounts").Valor}");



                var ResultHeyBank = Hey.DAAS_RecipientAccounts_Delete(SignAndEncryptPayload<DAASDeleteRecipientAccountsVM>(RecipientAccounts, Config), Config);
                ResponseDAAS = ResultHeyBank.Content;
                RecipientAccountsDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.RecipientAccountsDelete, B_Transaction);

                RecipientAccountsDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return RecipientAccountsDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.RecipientAccountsDelete, B_Transaction);
                _UnitOfWork.Commit();

                RecipientAccountsDelete.data = null;
                RecipientAccountsDelete.message = Resource.InternalServerError;
                RecipientAccountsDelete.code = Resource.InternalServerError;
                RecipientAccountsDelete.Succes = false;

                return RecipientAccountsDelete;
            }
        }

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> DAAS_RecipientAccounts_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> RecipientAccountsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRecipientAccounts").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                RecipientAccountsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.RecipientAccountsStatus, B_Transaction);

                _UnitOfWork.Commit();
                RecipientAccountsStatus.Succes = true;
                return RecipientAccountsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.RecipientAccountsStatus, B_Transaction);
                _UnitOfWork.Commit();

                RecipientAccountsStatus.data = null;
                RecipientAccountsStatus.message = Resource.InternalServerError;
                RecipientAccountsStatus.code = Resource.InternalServerError;
                RecipientAccountsStatus.Succes = false;
                return RecipientAccountsStatus;
            }

        }
        #endregion

        #endregion

        #region WebHooks

        #region WebHook
        //GET
        public HeyBankListResultVM<GetWebHookVM> DAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankListResultVM<GetWebHookVM> WebHooksGetAll = new HeyBankListResultVM<GetWebHookVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);


                var ResultHeyBank = Hey.WebHooks_GetAll(Config, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetAll.data = JsonConvert.DeserializeObject<List<GetWebHookVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookGetAll, B_Transaction);

                WebHooksGetAll.code = ResponseWebHooks.code;
                WebHooksGetAll.message = ResponseWebHooks.message;
                WebHooksGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookGetAll, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetAll.data = null;
                WebHooksGetAll.message = Resource.InternalServerError;
                WebHooksGetAll.code = Resource.InternalServerError;
                WebHooksGetAll.Succes = false;
                return WebHooksGetAll;
            }

        }
        public HeyBankResultVM<GetWebHookVM> DAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<GetWebHookVM> WebHooksGetById = new HeyBankResultVM<GetWebHookVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_GetById(Config);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHook = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetById.data = JsonConvert.DeserializeObject<GetWebHookVM>(decryptAndVerifySignPayload(ResponseWebHook.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookGetById, B_Transaction);

                WebHooksGetById.code = ResponseWebHook.code;
                WebHooksGetById.message = ResponseWebHook.message;
                WebHooksGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return WebHooksGetById;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookGetById, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetById.data = null;
                WebHooksGetById.message = Resource.InternalServerError;
                WebHooksGetById.code = Resource.InternalServerError;
                WebHooksGetById.Succes = false;
                return WebHooksGetById;
            }

        }

        //POST
        public HeyBankResultVM DAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookOAuth>(WeebHook, Config), Config);
                ResponseDAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }

        }
        public HeyBankResultVM DAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookApiKey>(WeebHook, Config), Config);
                ResponseDAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }
        }

        //UPDATE
        public HeyBankResultVM DAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");



                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookApiKeyVM>(WeebHook, Config), Config);
                ResponseDAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }
        public HeyBankResultVM DAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookOAuthVM>(WeebHook, Config), Config);
                ResponseDAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }

        //DELETE
        public HeyBankResultVM DAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM WebHookDelete = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseDAAS = ResultHeyBank.Content;
                WebHookDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookDelete, B_Transaction);

                WebHookDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookDelete, B_Transaction);
                _UnitOfWork.Commit();

                WebHookDelete.data = null;
                WebHookDelete.message = Resource.InternalServerError;
                WebHookDelete.code = Resource.InternalServerError;
                WebHookDelete.Succes = false;
                return WebHookDelete;
            }
        }

        #endregion

        #region Notification
        public HeyBankListResultVM<GetWebHookNotificationVM> DAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankListResultVM<GetWebHookNotificationVM> WebHooksNotification = new HeyBankListResultVM<GetWebHookNotificationVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(IdEvent)}:{IdEvent}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksNotification").Valor);

                var ResultHeyBank = Hey.WebHooks_Notification(Config, DateStart, DateEnd, IdEvent, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksNotification.data = JsonConvert.DeserializeObject<List<GetWebHookNotificationVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookNotification, B_Transaction);

                WebHooksNotification.code = ResponseWebHooks.code;
                WebHooksNotification.message = ResponseWebHooks.message;
                WebHooksNotification.metadata = ResponseWebHooks.metadata;
                WebHooksNotification.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksNotification;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookNotification, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksNotification.data = null;
                WebHooksNotification.message = Resource.InternalServerError;
                WebHooksNotification.code = Resource.InternalServerError;
                WebHooksNotification.Succes = false;
                return WebHooksNotification;
            }

        }
        #endregion

        #region Events
        // Events
        public HeyBankListResultVM<GetWebHookEventVM> DAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankListResultVM<GetWebHookEventVM> WebHooksEvents = new HeyBankListResultVM<GetWebHookEventVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor);


                var ResultHeyBank = Hey.WebHooks_Events(Config, Page, PageSize);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksEvents.data = JsonConvert.DeserializeObject<List<GetWebHookEventVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookEvents, B_Transaction);

                WebHooksEvents.code = ResponseWebHooks.code;
                WebHooksEvents.message = ResponseWebHooks.message;
                WebHooksEvents.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksEvents;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookEvents, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksEvents.data = null;
                WebHooksEvents.message = Resource.InternalServerError;
                WebHooksEvents.code = Resource.InternalServerError;
                WebHooksEvents.Succes = false;
                return WebHooksEvents;
            }

        }
        public HeyBankResultVM<GetWebHookEventVM> DAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<GetWebHookEventVM> WebHookEvent = new HeyBankResultVM<GetWebHookEventVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(EventId)}:{EventId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor}/{EventId}");

                var ResultHeyBank = Hey.WebHooks_Event(Config);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHookEvent.data = JsonConvert.DeserializeObject<GetWebHookEventVM>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.WebHookEventsById, B_Transaction);

                WebHookEvent.code = ResponseWebHooks.code;
                WebHookEvent.message = ResponseWebHooks.message;
                WebHookEvent.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookEvent;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookEventsById, B_Transaction);
                _UnitOfWork.Commit();

                WebHookEvent.data = null;
                WebHookEvent.message = Resource.InternalServerError;
                WebHookEvent.code = Resource.InternalServerError;
                WebHookEvent.Succes = false;
                return WebHookEvent;
            }

        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> DAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> WebHooksStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                WebHooksStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.WebHookStatus, B_Transaction);

                _UnitOfWork.Commit();
                WebHooksStatus.Succes = true;
                return WebHooksStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.WebHookStatus, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksStatus.data = null;
                WebHooksStatus.message = Resource.InternalServerError;
                WebHooksStatus.code = Resource.InternalServerError;
                WebHooksStatus.Succes = false;
                return WebHooksStatus;
            }

        }
        #endregion

        #endregion

        #region Configuration
        //GET
        public HeyBankListResultVM<HeyBankConfigurationsGetAllVM> DAAS_Configuration_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankListResultVM<HeyBankConfigurationsGetAllVM> ConfigurationGetAll = new HeyBankListResultVM<HeyBankConfigurationsGetAllVM>();

            string ResponseDAAS = null;
            string RequestDAAS =
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails");


                var ResultHeyBank = Hey.Configuration_GetAll(Config);
                ResponseDAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationGetAll.data = JsonConvert.DeserializeObject<List<HeyBankConfigurationsGetAllVM>>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.ConfigurationGetAll, B_Transaction);

                ConfigurationGetAll.code = ResponseConfigurations.code;
                ConfigurationGetAll.message = ResponseConfigurations.message;
                ConfigurationGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.ConfigurationGetAll, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationGetAll.data = null;
                ConfigurationGetAll.message = Resource.InternalServerError;
                ConfigurationGetAll.code = Resource.InternalServerError;
                ConfigurationGetAll.Succes = false;
                return ConfigurationGetAll;
            }

        }
        //POST
        public HeyBankResultVM DAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM ConfigurationCreate = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(Configuration)}:{JsonConvert.SerializeObject(Configuration)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails"
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.Configuration_Create(SignAndEncryptPayload<HeyBankConfigurationsCreateVM>(Configuration, Config), Config, OTP.authenticationcode);
                ResponseDAAS = ResultHeyBank.Content;
                ConfigurationCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesDAAS.ConfigurationCreate, B_Transaction);

                ConfigurationCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return ConfigurationCreate;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.ConfigurationCreate, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationCreate.data = null;
                ConfigurationCreate.message = Resource.InternalServerError;
                ConfigurationCreate.code = Resource.InternalServerError;
                ConfigurationCreate.Succes = false;

                return ConfigurationCreate;
            }

        }
        //OPTIONS
        public HeyBankResultVM<HeyBankStatusVM> DAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> ConfigurationStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseDAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                ConfigurationStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.ConfigurationStatus, B_Transaction);

                _UnitOfWork.Commit();
                ConfigurationStatus.Succes = true;
                return ConfigurationStatus;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.ConfigurationStatus, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationStatus.data = null;
                ConfigurationStatus.message = Resource.InternalServerError;
                ConfigurationStatus.code = Resource.InternalServerError;
                ConfigurationStatus.Succes = false;
                return ConfigurationStatus;
            }

        }
        //DELETE
        public HeyBankResultVM DAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM ConfigurationDelete = new HeyBankResultVM();

            string ResponseDAAS = null;
            string RequestDAAS = $"{nameof(EmailId)}:{EmailId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails/{EmailId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseDAAS = ResultHeyBank.Content;
                ConfigurationDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesDAAS.ConfigurationDelete, B_Transaction);

                ConfigurationDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationDelete;
            }
            catch (Exception ex)
            {
                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.ConfigurationDelete, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationDelete.data = null;
                ConfigurationDelete.message = Resource.InternalServerError;
                ConfigurationDelete.code = Resource.InternalServerError;
                ConfigurationDelete.Succes = false;
                return ConfigurationDelete;
            }
        }

        #region Summary
        public HeyBankResultVM<HeyBankSummaryVM> DAAS_Configuration_Summary(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankDAASLog DAASLogRequest = new HeyBankDAASLog();
            HeyBankDAASLog DAASLogResponse = new HeyBankDAASLog();
            HeyBankDAASTransacciones DAASTransacciones = new HeyBankDAASTransacciones();
            HeyBankResultVM<HeyBankSummaryVM> ConfigurationSummary = new HeyBankResultVM<HeyBankSummaryVM>();

            string ResponseDAAS = null;
            string RequestDAAS = $"{ nameof(B_Transaction)}:{ B_Transaction},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = DAAS_Config(B_Transaction);
                var GetToken = DAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/account-holder-validation/summary");

                var ResultHeyBank = Hey.Summary(Config);
                ResponseDAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationSummary.data = JsonConvert.DeserializeObject<HeyBankSummaryVM>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsDAAS(null, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                    true, HeyBankTransaccionesDAAS.ConfigurationSummary, B_Transaction);

                _UnitOfWork.Commit();

                ConfigurationSummary.code = ResponseConfigurations.code;
                ConfigurationSummary.message = ResponseConfigurations.message;
                ConfigurationSummary.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                return ConfigurationSummary;
            }
            catch (Exception ex)
            {

                SaveLogsDAAS(ex.Message, DAASLogRequest, DAASLogResponse, DAASTransacciones, RequestDAAS, ResponseDAAS, UserId,
                 false, HeyBankTransaccionesDAAS.ConfigurationSummary, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationSummary.data = null;
                ConfigurationSummary.message = Resource.InternalServerError;
                ConfigurationSummary.code = Resource.InternalServerError;
                ConfigurationSummary.Succes = false;
                return ConfigurationSummary;
            }

        }

        #endregion

        #endregion

        #region Token
        public HeyBankTokenResult DAAS_GetToken(X509Certificate2 Certificate, string Cookie)
        {
            HeyBankTokenResult TokenResult = new HeyBankTokenResult();
            try
            {
                var Credentials = DAAS_GetCredentials();
                HeyBank Hey = new HeyBank(null, _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLToken").Valor);

                var GetToken = Hey.Get_Token(Credentials, Certificate, Cookie);
                if (GetToken.Estatus != HttpStatusCode.OK)
                {
                    TokenResult.Error = JsonConvert.DeserializeObject<HeyBankTokenErrorVM>(GetToken.Content);
                }
                else
                {
                    TokenResult.Token = JsonConvert.DeserializeObject<HeyBankTokenResponseVM>(GetToken.Content);
                }

                return TokenResult;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private HeyBankTokenRequestVM DAAS_GetCredentials()
        {
            try
            {
                HeyBankTokenRequestVM HeyBankTokenVM = new HeyBankTokenRequestVM()
                {
                    grant_type = _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "Grant_type").Valor,
                    client_id = EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "Client_id").Valor),
                    client_secret = EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "Client_secret").Valor),
                    scope = _HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "Scope").Valor,
                };
                return HeyBankTokenVM;
            }
            catch (Exception)
            {
                return new HeyBankTokenRequestVM();
            }

        }
        #endregion

        #region Config
        private HeyBankConfigVM DAAS_Config(string B_Transaction)
        {
            return new HeyBankConfigVM
            {
                Cookie = EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "Cookie").Valor),
                Certificate2 = new X509Certificate2(EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "RutaClient_KeyStore_mTLS").Valor)
                    , EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "Client_Passwd").Valor)),
                B_Application = EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "B-application").Valor),
                B_Transaction = B_Transaction,
                PathServer_PublicKey_JWE = EncryptionService.Decrypt(_HeyBankDAASConfigRepository.GetSingle(x => x.Nombre == "RutaServer_PublicKey_JWE").Valor),
            };
        }

        #endregion

        #endregion

        #region CAAS

        #region Agreements
        //GET
        public HeyBankResultVM<CAASGetAgreementsVM> CAAS_Agreements_GetAll(string AccountNumberId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<CAASGetAgreementsVM> AgreementsGetAll = new HeyBankResultVM<CAASGetAgreementsVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AccountNumberId)}:{AccountNumberId},"+
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}");


                var ResultHeyBank = Hey.CAAS_Agreements_GetAll(Config, AccountNumberId);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAgreements = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AgreementsGetAll.data = JsonConvert.DeserializeObject<CAASGetAgreementsVM>(decryptAndVerifySignPayload(ResponseAgreements.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsGetAll, B_Transaction);

                AgreementsGetAll.code = ResponseAgreements.code;
                AgreementsGetAll.message = ResponseAgreements.message;
                AgreementsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AgreementsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsGetAll.data = null;
                AgreementsGetAll.message = Resource.InternalServerError;
                AgreementsGetAll.code = Resource.InternalServerError;
                AgreementsGetAll.Succes = false;
                return AgreementsGetAll;
            }

        }
        public HeyBankResultVM<CAASGetAgreementsVM> CAAS_Agreements_Transactions_GetAll(int AgreementId, 
            DateTime DateStart,
            DateTime DateEnd,
            int Page,
            PageSize PageSize, 
            int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<CAASGetAgreementsVM> AgreementTransactions = new HeyBankResultVM<CAASGetAgreementsVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/transactions");


                var ResultHeyBank = Hey.CAAS_Agreements_Transactions_GetAll(Config,DateStart,DateEnd,Page,PageSize.Small);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAgreements = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AgreementTransactions.data = JsonConvert.DeserializeObject<CAASGetAgreementsVM>(decryptAndVerifySignPayload(ResponseAgreements.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsTransactionsGetAll, B_Transaction);

                AgreementTransactions.code = ResponseAgreements.code;
                AgreementTransactions.message = ResponseAgreements.message;
                AgreementTransactions.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AgreementTransactions;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsTransactionsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                AgreementTransactions.data = null;
                AgreementTransactions.message = Resource.InternalServerError;
                AgreementTransactions.code = Resource.InternalServerError;
                AgreementTransactions.Succes = false;
                return AgreementTransactions;
            }

        }
        
        #region Users
        //GET
        public HeyBankListResultVM<CAASGetAgreementsUsersVM> CAAS_Agreements_Users_GetAll(int AgreementId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<CAASGetAgreementsUsersVM> AgreementsUsersGetAll = new HeyBankListResultVM<CAASGetAgreementsUsersVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/users");


                var ResultHeyBank = Hey.CAAS_Agreements_Users_GetAll(Config);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAgreements = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AgreementsUsersGetAll.data = JsonConvert.DeserializeObject<List<CAASGetAgreementsUsersVM>>(decryptAndVerifySignPayload(ResponseAgreements.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsGetUsersAll, B_Transaction);

                AgreementsUsersGetAll.code = ResponseAgreements.code;
                AgreementsUsersGetAll.message = ResponseAgreements.message;
                AgreementsUsersGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AgreementsUsersGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsGetUsersAll, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsUsersGetAll.data = null;
                AgreementsUsersGetAll.message = Resource.InternalServerError;
                AgreementsUsersGetAll.code = Resource.InternalServerError;
                AgreementsUsersGetAll.Succes = false;
                return AgreementsUsersGetAll;
            }

        }
        public HeyBankResultVM<CAASGetAgreementsUsersVM> CAAS_Agreements_Users_GetById(int AgreementId,int AgreementUserId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<CAASGetAgreementsUsersVM> AgreementsUsersGetById = new HeyBankResultVM<CAASGetAgreementsUsersVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(AgreementUserId)}:{AgreementUserId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/users/{AgreementUserId}");


                var ResultHeyBank = Hey.CAAS_Agreements_Users_GetAll(Config);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAgreements = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AgreementsUsersGetById.data = JsonConvert.DeserializeObject<CAASGetAgreementsUsersVM>(decryptAndVerifySignPayload(ResponseAgreements.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsGetUsersGetById, B_Transaction);

                AgreementsUsersGetById.code = ResponseAgreements.code;
                AgreementsUsersGetById.message = ResponseAgreements.message;
                AgreementsUsersGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AgreementsUsersGetById;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsGetUsersGetById, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsUsersGetById.data = null;
                AgreementsUsersGetById.message = Resource.InternalServerError;
                AgreementsUsersGetById.code = Resource.InternalServerError;
                AgreementsUsersGetById.Succes = false;
                return AgreementsUsersGetById;
            }

        }

        //POST
        public HeyBankResultVM CAAS_Agreements_Users_Create(List<CAASCreateAgreementsUsersVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM AgreementsCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementsUsers)}:{JsonConvert.SerializeObject(AgreementsUsers)}" +
                $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/users"
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));

                var ResultHeyBank = Hey.CAAS_Agreements_Users_Create(SignAndEncryptPayload<List<CAASCreateAgreementsUsersVM>>(AgreementsUsers, Config), Config,OTP.authenticationcode);
                ResponseCAAS = ResultHeyBank.Content;
                AgreementsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    AgreementsCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.AgreementsUsersCreate, B_Transaction);

                AgreementsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return AgreementsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsUsersCreate, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsCreate.data = null;
                AgreementsCreate.message = Resource.InternalServerError;
                AgreementsCreate.code = Resource.InternalServerError;
                AgreementsCreate.Succes = false;

                return AgreementsCreate;
            }

        }

        //UPDATE
        public HeyBankResultVM CAAS_Agreements_Users_Update(List<CAASUpdateAgreementsUsersVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM AgreementsUpdate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementsUsers)}:{JsonConvert.SerializeObject(AgreementsUsers)}" +
                $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/users");

                var ResultHeyBank = Hey.CAAS_Agreements_Users_Update(SignAndEncryptPayload<List<CAASUpdateAgreementsUsersVM>>(AgreementsUsers, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                AgreementsUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsUsersUpdate, B_Transaction);

                AgreementsUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AgreementsUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsUsersUpdate, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsUpdate.data = null;
                AgreementsUpdate.message = Resource.InternalServerError;
                AgreementsUpdate.code = Resource.InternalServerError;
                AgreementsUpdate.Succes = false;

                return AgreementsUpdate;
            }

        }

        //DELETE
        public HeyBankResultVM CAAS_Agreements_Users_Delete(List<CAASDeleteAgreementsUsersVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM AgreementsDelete = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementsUsers)}:{JsonConvert.SerializeObject(AgreementsUsers)}" +
                $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/users");

                var ResultHeyBank = Hey.CAAS_Agreements_Users_Delete(SignAndEncryptPayload<List<CAASDeleteAgreementsUsersVM>>(AgreementsUsers, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                AgreementsDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsUsersDelete, B_Transaction);

                AgreementsDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AgreementsDelete;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsUsersDelete, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsDelete.data = null;
                AgreementsDelete.message = Resource.InternalServerError;
                AgreementsDelete.code = Resource.InternalServerError;
                AgreementsDelete.Succes = false;

                return AgreementsDelete;
            }

        }

        #endregion

        #region Collections
        //GET
        public HeyBankListResultVM<CAASGetAgreementsCollectionsVM> CAAS_Agreements_Collections_GetAll(int AgreementId,DateTime DateStart,
            DateTime DateEnd,
            int Page,
            PageSize PageSize, int UserId, string Reference = null, string AccountNumber = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<CAASGetAgreementsCollectionsVM> CollectionsGetAll = new HeyBankListResultVM<CAASGetAgreementsCollectionsVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(Reference)}:{Reference}," +
                $"{nameof(AccountNumber)}:{AccountNumber}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/collections");


                var ResultHeyBank = Hey.CAAS_Agreements_Collections_GetAll(Config,DateStart,DateEnd,Page,PageSize,Reference,AccountNumber);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseAgreements = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    CollectionsGetAll.data = JsonConvert.DeserializeObject<List<CAASGetAgreementsCollectionsVM>>(decryptAndVerifySignPayload(ResponseAgreements.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsCollectionsGetAll, B_Transaction);

                CollectionsGetAll.code = ResponseAgreements.code;
                CollectionsGetAll.message = ResponseAgreements.message;
                CollectionsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return CollectionsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsCollectionsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                CollectionsGetAll.data = null;
                CollectionsGetAll.message = Resource.InternalServerError;
                CollectionsGetAll.code = Resource.InternalServerError;
                CollectionsGetAll.Succes = false;
                return CollectionsGetAll;
            }

        }

        //POST
        public HeyBankResultVM CAAS_Agreements_Collections_Create(CAASCreateAgreementsCollectionsVM AgreementsCollections, int AgreementId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM CollectionsCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementsCollections)}:{JsonConvert.SerializeObject(AgreementsCollections)}" +
                $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/collections"
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));

                var ResultHeyBank = Hey.CAAS_Agreements_Collections_Create(SignAndEncryptPayload<CAASCreateAgreementsCollectionsVM>(AgreementsCollections, Config), Config, OTP.authenticationcode);
                ResponseCAAS = ResultHeyBank.Content;
                CollectionsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    CollectionsCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.AgreementsCollectionsCreate, B_Transaction);

                CollectionsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return CollectionsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsCollectionsCreate, B_Transaction);
                _UnitOfWork.Commit();

                CollectionsCreate.data = null;
                CollectionsCreate.message = Resource.InternalServerError;
                CollectionsCreate.code = Resource.InternalServerError;
                CollectionsCreate.Succes = false;

                return CollectionsCreate;
            }

        }

        //DELETE
        public HeyBankResultVM CAAS_Agreements_Collections_Delete(List<CAASDeleteAgreementsCollectionsVM> AgreementsUsers, int AgreementId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM CollectionsDelete = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(AgreementsUsers)}:{JsonConvert.SerializeObject(AgreementsUsers)}" +
                $"{nameof(AgreementId)}:{AgreementId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor}/{AgreementId}/collections");

                var ResultHeyBank = Hey.CAAS_Agreements_Users_Delete(SignAndEncryptPayload<List<CAASDeleteAgreementsCollectionsVM>>(AgreementsUsers, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                CollectionsDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.AgreementsCollectionsDelete, B_Transaction);

                CollectionsDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return CollectionsDelete;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsCollectionsDelete, B_Transaction);
                _UnitOfWork.Commit();

                CollectionsDelete.data = null;
                CollectionsDelete.message = Resource.InternalServerError;
                CollectionsDelete.code = Resource.InternalServerError;
                CollectionsDelete.Succes = false;

                return CollectionsDelete;
            }

        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> CAAS_Agreements_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> AgreementsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAgreements").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseCAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                AgreementsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    true, HeyBankTransaccionesCAAS.AgreementsStatus, B_Transaction);

                _UnitOfWork.Commit();
                AgreementsStatus.Succes = true;
                return AgreementsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.AgreementsStatus, B_Transaction);
                _UnitOfWork.Commit();

                AgreementsStatus.data = null;
                AgreementsStatus.message = Resource.InternalServerError;
                AgreementsStatus.code = Resource.InternalServerError;
                AgreementsStatus.Succes = false;
                return AgreementsStatus;
            }

        }
        #endregion

        #endregion

        #region Collection Links
        //GET
        public HeyBankListResultVM<CAASGetCollectionLinkAffiliationsVM> CAAS_CollectionLinksAffiliation_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<CAASGetCollectionLinkAffiliationsVM> AffiliationGetAll = new HeyBankListResultVM<CAASGetCollectionLinkAffiliationsVM>();

            string ResponseCAAS = null;
            string RequestCAAS = 
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrCollectionLinks").Valor}/affiliations");


                var ResultHeyBank = Hey.CAAS_CollectionLinks_GetAll(Config);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseLinks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    AffiliationGetAll.data = JsonConvert.DeserializeObject<List<CAASGetCollectionLinkAffiliationsVM>>(decryptAndVerifySignPayload(ResponseLinks.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.CollectionLinksAffiliationsGetAll, B_Transaction);

                AffiliationGetAll.code = ResponseLinks.code;
                AffiliationGetAll.message = ResponseLinks.message;
                AffiliationGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return AffiliationGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.CollectionLinksAffiliationsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                AffiliationGetAll.data = null;
                AffiliationGetAll.message = Resource.InternalServerError;
                AffiliationGetAll.code = Resource.InternalServerError;
                AffiliationGetAll.Succes = false;
                return AffiliationGetAll;
            }

        }


        //POST
        public HeyBankResultVM CAAS_CollectionLinks_Create(CAASCreateCollectionLinkVM CollectionLinks, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM LinksCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(CollectionLinks)}:{JsonConvert.SerializeObject(CollectionLinks)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrCollectionLinks").Valor);

                var ResultHeyBank = Hey.CAAS_CollectionLinks_Create(SignAndEncryptPayload<CAASCreateCollectionLinkVM>(CollectionLinks, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                LinksCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.CollectionLinksCreate, B_Transaction);

                LinksCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return LinksCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.CollectionLinksCreate, B_Transaction);
                _UnitOfWork.Commit();

                LinksCreate.data = null;
                LinksCreate.message = Resource.InternalServerError;
                LinksCreate.code = Resource.InternalServerError;
                LinksCreate.Succes = false;

                return LinksCreate;
            }

        }

        #endregion

        #region Massive Operations
        //GET
        public HeyBankResultVM<HeyBankGetMassiveOperationsVM> CAAS_MassiveOperations_GetById(string MassiveOperationId, DAASMassiveOperationsStatus Status, int UserId, int? Page = null,
             PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<HeyBankGetMassiveOperationsVM> MassiveOperationsGetById = new HeyBankResultVM<HeyBankGetMassiveOperationsVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(MassiveOperationId)}:{MassiveOperationId}," +
                $"{nameof(Status)}:{Status}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMassiveOperations").Valor}/{MassiveOperationId}");

                var ResultHeyBank = Hey.CAAS_MassiveOperations_GetById(Config, Status, Page, PageSize);
                ResponseCAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseMassiveOperations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    MassiveOperationsGetById.data = JsonConvert.DeserializeObject<HeyBankGetMassiveOperationsVM>(decryptAndVerifySignPayload(ResponseMassiveOperations.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.MassiveOperationsGetById, B_Transaction);

                MassiveOperationsGetById.code = ResponseMassiveOperations.code;
                MassiveOperationsGetById.message = ResponseMassiveOperations.message;
                MassiveOperationsGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return MassiveOperationsGetById;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.MassiveOperationsGetById, B_Transaction);
                _UnitOfWork.Commit();

                MassiveOperationsGetById.data = null;
                MassiveOperationsGetById.message = Resource.InternalServerError;
                MassiveOperationsGetById.code = Resource.InternalServerError;
                MassiveOperationsGetById.Succes = false;
                return MassiveOperationsGetById;
            }

        }

        //POST
        public HeyBankResultVM CAAS_MassiveOperations_Create(HeyBankCreateMassiveOperationsVM MassiveOperations, DAASMassiveOperations MassiveOperation, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM MassiveOperationsCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(MassiveOperations)}:{JsonConvert.SerializeObject(MassiveOperations)}" +
                $"{nameof(MassiveOperation)}:{MassiveOperation}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMassiveOperations").Valor}"
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.CAAS_MassiveOperations_Create(SignAndEncryptPayload<HeyBankCreateMassiveOperationsVM>(MassiveOperations, Config), MassiveOperation, Config, OTP.authenticationcode);
                ResponseCAAS = ResultHeyBank.Content;
                MassiveOperationsCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Location != null)
                    MassiveOperationsCreate.data = ResultHeyBank.Location.Split('/').Last();

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.MassiveOperationsCreate, B_Transaction);

                MassiveOperationsCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return MassiveOperationsCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.MassiveOperationsCreate, B_Transaction);
                _UnitOfWork.Commit();

                MassiveOperationsCreate.data = null;
                MassiveOperationsCreate.message = Resource.InternalServerError;
                MassiveOperationsCreate.code = Resource.InternalServerError;
                MassiveOperationsCreate.Succes = false;

                return MassiveOperationsCreate;
            }

        }

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> CAAS_MassiveOperations_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> MassiveOperationsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMassiveOperations").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseCAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                MassiveOperationsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    true, HeyBankTransaccionesCAAS.MassiveOperationsStatus, B_Transaction);

                _UnitOfWork.Commit();
                MassiveOperationsStatus.Succes = true;
                return MassiveOperationsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.MassiveOperationsStatus, B_Transaction);
                _UnitOfWork.Commit();

                MassiveOperationsStatus.data = null;
                MassiveOperationsStatus.message = Resource.InternalServerError;
                MassiveOperationsStatus.code = Resource.InternalServerError;
                MassiveOperationsStatus.Succes = false;
                return MassiveOperationsStatus;
            }

        }
        #endregion
        #endregion

        #region WebHooks

        #region WebHook
        //GET
        public HeyBankListResultVM<GetWebHookVM> CAAS_WebHooks_GetAll(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<GetWebHookVM> WebHooksGetAll = new HeyBankListResultVM<GetWebHookVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);


                var ResultHeyBank = Hey.WebHooks_GetAll(Config, Page, PageSize);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetAll.data = JsonConvert.DeserializeObject<List<GetWebHookVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookGetAll, B_Transaction);

                WebHooksGetAll.code = ResponseWebHooks.code;
                WebHooksGetAll.message = ResponseWebHooks.message;
                WebHooksGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookGetAll, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetAll.data = null;
                WebHooksGetAll.message = Resource.InternalServerError;
                WebHooksGetAll.code = Resource.InternalServerError;
                WebHooksGetAll.Succes = false;
                return WebHooksGetAll;
            }

        }
        public HeyBankResultVM<GetWebHookVM> CAAS_WebHooks_GetById(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<GetWebHookVM> WebHooksGetById = new HeyBankResultVM<GetWebHookVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_GetById(Config);
                ResponseCAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHook = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksGetById.data = JsonConvert.DeserializeObject<GetWebHookVM>(decryptAndVerifySignPayload(ResponseWebHook.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookGetById, B_Transaction);

                WebHooksGetById.code = ResponseWebHook.code;
                WebHooksGetById.message = ResponseWebHook.message;
                WebHooksGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return WebHooksGetById;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookGetById, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksGetById.data = null;
                WebHooksGetById.message = Resource.InternalServerError;
                WebHooksGetById.code = Resource.InternalServerError;
                WebHooksGetById.Succes = false;
                return WebHooksGetById;
            }

        }

        //POST
        public HeyBankResultVM CAAS_Webhook_Create(CreateWebHookOAuth WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookOAuth>(WeebHook, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }

        }
        public HeyBankResultVM CAAS_Webhook_Create(CreateWebHookApiKey WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM WebHookCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.RegistersWebhook(SignAndEncryptPayload<CreateWebHookApiKey>(WeebHook, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                WebHookCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.WebHookCreate, B_Transaction);

                WebHookCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return WebHookCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookCreate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookCreate.data = null;
                WebHookCreate.message = Resource.InternalServerError;
                WebHookCreate.code = Resource.InternalServerError;
                WebHookCreate.Succes = false;

                return WebHookCreate;
            }
        }

        //UPDATE
        public HeyBankResultVM CAAS_Webhook_Update(int WebhookId, UpdateWebHookApiKeyVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");



                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookApiKeyVM>(WeebHook, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }
        public HeyBankResultVM CAAS_Webhook_Update(int WebhookId, UpdateWebHookOAuthVM WeebHook, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM WebHookUpdate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(WeebHook)}:{JsonConvert.SerializeObject(WeebHook)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";

            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.Webhook_Update(SignAndEncryptPayload<UpdateWebHookOAuthVM>(WeebHook, Config), Config);
                ResponseCAAS = ResultHeyBank.Content;
                WebHookUpdate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookUpdate, B_Transaction);

                WebHookUpdate.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookUpdate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookUpdate, B_Transaction);
                _UnitOfWork.Commit();

                WebHookUpdate.data = null;
                WebHookUpdate.message = Resource.InternalServerError;
                WebHookUpdate.code = Resource.InternalServerError;
                WebHookUpdate.Succes = false;

                return WebHookUpdate;
            }
        }

        //DELETE
        public HeyBankResultVM CAAS_Webhook_Delete(int WebhookId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM WebHookDelete = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(WebhookId)}:{WebhookId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor}/{WebhookId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseCAAS = ResultHeyBank.Content;
                WebHookDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookDelete, B_Transaction);

                WebHookDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookDelete;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookDelete, B_Transaction);
                _UnitOfWork.Commit();

                WebHookDelete.data = null;
                WebHookDelete.message = Resource.InternalServerError;
                WebHookDelete.code = Resource.InternalServerError;
                WebHookDelete.Succes = false;
                return WebHookDelete;
            }
        }

        #endregion

        #region Notification
        public HeyBankListResultVM<GetWebHookNotificationVM> CAAS_WebHooks_Notification(
            DateTime DateStart,
            DateTime DateEnd,
            int UserId,
            int? IdEvent = null,
            int? Page = null,
            PageSize? PageSize = null,
            string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<GetWebHookNotificationVM> WebHooksNotification = new HeyBankListResultVM<GetWebHookNotificationVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(DateStart)}:{DateStart}," +
                $"{nameof(DateEnd)}:{DateEnd}," +
                $"{nameof(IdEvent)}:{IdEvent}," +
                $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksNotification").Valor);

                var ResultHeyBank = Hey.WebHooks_Notification(Config, DateStart, DateEnd, IdEvent, Page, PageSize);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksNotification.data = JsonConvert.DeserializeObject<List<GetWebHookNotificationVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookNotification, B_Transaction);

                WebHooksNotification.code = ResponseWebHooks.code;
                WebHooksNotification.message = ResponseWebHooks.message;
                WebHooksNotification.metadata = ResponseWebHooks.metadata;
                WebHooksNotification.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksNotification;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookNotification, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksNotification.data = null;
                WebHooksNotification.message = Resource.InternalServerError;
                WebHooksNotification.code = Resource.InternalServerError;
                WebHooksNotification.Succes = false;
                return WebHooksNotification;
            }

        }
        #endregion

        #region Events
        // Events
        public HeyBankListResultVM<GetWebHookEventVM> CAAS_WebHooks_Events(int UserId, int? Page = null, PageSize? PageSize = null, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<GetWebHookEventVM> WebHooksEvents = new HeyBankListResultVM<GetWebHookEventVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(Page)}:{Page}," +
                $"{nameof(PageSize)}:{PageSize}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor);


                var ResultHeyBank = Hey.WebHooks_Events(Config, Page, PageSize);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHooksEvents.data = JsonConvert.DeserializeObject<List<GetWebHookEventVM>>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookEvents, B_Transaction);

                WebHooksEvents.code = ResponseWebHooks.code;
                WebHooksEvents.message = ResponseWebHooks.message;
                WebHooksEvents.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHooksEvents;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookEvents, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksEvents.data = null;
                WebHooksEvents.message = Resource.InternalServerError;
                WebHooksEvents.code = Resource.InternalServerError;
                WebHooksEvents.Succes = false;
                return WebHooksEvents;
            }

        }
        public HeyBankResultVM<GetWebHookEventVM> CAAS_WebHooks_EventsById(int EventId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<GetWebHookEventVM> WebHookEvent = new HeyBankResultVM<GetWebHookEventVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(EventId)}:{EventId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooksEvents").Valor}/{EventId}");

                var ResultHeyBank = Hey.WebHooks_Event(Config);
                ResponseCAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseWebHooks = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    WebHookEvent.data = JsonConvert.DeserializeObject<GetWebHookEventVM>(decryptAndVerifySignPayload(ResponseWebHooks.data, Config));


                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.WebHookEventsById, B_Transaction);

                WebHookEvent.code = ResponseWebHooks.code;
                WebHookEvent.message = ResponseWebHooks.message;
                WebHookEvent.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return WebHookEvent;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookEventsById, B_Transaction);
                _UnitOfWork.Commit();

                WebHookEvent.data = null;
                WebHookEvent.message = Resource.InternalServerError;
                WebHookEvent.code = Resource.InternalServerError;
                WebHookEvent.Succes = false;
                return WebHookEvent;
            }

        }
        #endregion

        #region Status
        public HeyBankResultVM<HeyBankStatusVM> CAAS_WebHooks_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> WebHooksStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLWebHooks").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseCAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                WebHooksStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    true, HeyBankTransaccionesCAAS.WebHookStatus, B_Transaction);

                _UnitOfWork.Commit();
                WebHooksStatus.Succes = true;
                return WebHooksStatus;
            }
            catch (Exception ex)
            {

                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.WebHookStatus, B_Transaction);
                _UnitOfWork.Commit();

                WebHooksStatus.data = null;
                WebHooksStatus.message = Resource.InternalServerError;
                WebHooksStatus.code = Resource.InternalServerError;
                WebHooksStatus.Succes = false;
                return WebHooksStatus;
            }

        }
        #endregion

        #endregion

        #region Configuration
        //GET
        public HeyBankListResultVM<HeyBankConfigurationsGetAllVM> CAAS_Configuration_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankListResultVM<HeyBankConfigurationsGetAllVM> ConfigurationGetAll = new HeyBankListResultVM<HeyBankConfigurationsGetAllVM>();

            string ResponseCAAS = null;
            string RequestCAAS =
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails");


                var ResultHeyBank = Hey.Configuration_GetAll(Config);
                ResponseCAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationGetAll.data = JsonConvert.DeserializeObject<List<HeyBankConfigurationsGetAllVM>>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.ConfigurationGetAll, B_Transaction);

                ConfigurationGetAll.code = ResponseConfigurations.code;
                ConfigurationGetAll.message = ResponseConfigurations.message;
                ConfigurationGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.ConfigurationGetAll, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationGetAll.data = null;
                ConfigurationGetAll.message = Resource.InternalServerError;
                ConfigurationGetAll.code = Resource.InternalServerError;
                ConfigurationGetAll.Succes = false;
                return ConfigurationGetAll;
            }

        }
        //POST
        public HeyBankResultVM CAAS_Configuration_Create(HeyBankConfigurationsCreateVM Configuration, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM ConfigurationCreate = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(Configuration)}:{JsonConvert.SerializeObject(Configuration)}" +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails"
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlAuthentication").Valor);

                var ResultHeyBankAuthentication = Hey.Get_CodeOTP(Config);
                var ResponseHeyBankAuthentication = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBankAuthentication.Content);
                var OTP = JsonConvert.DeserializeObject<HeyBankAuthenticationVM>(decryptAndVerifySignPayload(ResponseHeyBankAuthentication.data, Config));


                var ResultHeyBank = Hey.Configuration_Create(SignAndEncryptPayload<HeyBankConfigurationsCreateVM>(Configuration, Config), Config, OTP.authenticationcode);
                ResponseCAAS = ResultHeyBank.Content;
                ConfigurationCreate = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.Created, HeyBankTransaccionesCAAS.ConfigurationCreate, B_Transaction);

                ConfigurationCreate.Succes = ResultHeyBank.Estatus == HttpStatusCode.Created;
                _UnitOfWork.Commit();
                return ConfigurationCreate;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.ConfigurationCreate, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationCreate.data = null;
                ConfigurationCreate.message = Resource.InternalServerError;
                ConfigurationCreate.code = Resource.InternalServerError;
                ConfigurationCreate.Succes = false;

                return ConfigurationCreate;
            }

        }
        //OPTIONS
        public HeyBankResultVM<HeyBankStatusVM> CAAS_Configuration_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> ConfigurationStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseCAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                ConfigurationStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    true, HeyBankTransaccionesCAAS.ConfigurationStatus, B_Transaction);

                _UnitOfWork.Commit();
                ConfigurationStatus.Succes = true;
                return ConfigurationStatus;
            }
            catch (Exception ex)
            {

                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.ConfigurationStatus, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationStatus.data = null;
                ConfigurationStatus.message = Resource.InternalServerError;
                ConfigurationStatus.code = Resource.InternalServerError;
                ConfigurationStatus.Succes = false;
                return ConfigurationStatus;
            }

        }
        //DELETE
        public HeyBankResultVM CAAS_Configuration_Delete(int EmailId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM ConfigurationDelete = new HeyBankResultVM();

            string ResponseCAAS = null;
            string RequestCAAS = $"{nameof(EmailId)}:{EmailId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/emails/{EmailId}");

                var ResultHeyBank = Hey.WebHooks_Delete(Config);
                ResponseCAAS = ResultHeyBank.Content;
                ConfigurationDelete = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesCAAS.ConfigurationDelete, B_Transaction);

                ConfigurationDelete.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return ConfigurationDelete;
            }
            catch (Exception ex)
            {
                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.ConfigurationDelete, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationDelete.data = null;
                ConfigurationDelete.message = Resource.InternalServerError;
                ConfigurationDelete.code = Resource.InternalServerError;
                ConfigurationDelete.Succes = false;
                return ConfigurationDelete;
            }
        }

        #region Summary
        public HeyBankResultVM<HeyBankSummaryVM> CAAS_Configuration_Summary(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankCAASLog CAASLogRequest = new HeyBankCAASLog();
            HeyBankCAASLog CAASLogResponse = new HeyBankCAASLog();
            HeyBankCAASTransacciones CAASTransacciones = new HeyBankCAASTransacciones();
            HeyBankResultVM<HeyBankSummaryVM> ConfigurationSummary = new HeyBankResultVM<HeyBankSummaryVM>();

            string ResponseCAAS = null;
            string RequestCAAS = $"{ nameof(B_Transaction)}:{ B_Transaction},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = CAAS_Config(B_Transaction);
                var GetToken = CAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConfiguration").Valor}/account-holder-validation/summary");

                var ResultHeyBank = Hey.Summary(Config);
                ResponseCAAS = ResultHeyBank.Content;
                HeyBankResultVM ResponseConfigurations = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    ConfigurationSummary.data = JsonConvert.DeserializeObject<HeyBankSummaryVM>(decryptAndVerifySignPayload(ResponseConfigurations.data, Config));

                SaveLogsCAAS(null, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                    true, HeyBankTransaccionesCAAS.ConfigurationSummary, B_Transaction);

                _UnitOfWork.Commit();

                ConfigurationSummary.code = ResponseConfigurations.code;
                ConfigurationSummary.message = ResponseConfigurations.message;
                ConfigurationSummary.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                return ConfigurationSummary;
            }
            catch (Exception ex)
            {

                SaveLogsCAAS(ex.Message, CAASLogRequest, CAASLogResponse, CAASTransacciones, RequestCAAS, ResponseCAAS, UserId,
                 false, HeyBankTransaccionesCAAS.ConfigurationSummary, B_Transaction);
                _UnitOfWork.Commit();

                ConfigurationSummary.data = null;
                ConfigurationSummary.message = Resource.InternalServerError;
                ConfigurationSummary.code = Resource.InternalServerError;
                ConfigurationSummary.Succes = false;
                return ConfigurationSummary;
            }

        }

        #endregion

        #endregion

        #region Token
        public HeyBankTokenResult CAAS_GetToken(X509Certificate2 Certificate, string Cookie)
        {
            HeyBankTokenResult TokenResult = new HeyBankTokenResult();
            try
            {
                var Credentials = CAAS_GetCredentials();
                HeyBank Hey = new HeyBank(null, _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "ApiURLToken").Valor);

                var GetToken = Hey.Get_Token(Credentials, Certificate, Cookie);
                if (GetToken.Estatus != HttpStatusCode.OK)
                {
                    TokenResult.Error = JsonConvert.DeserializeObject<HeyBankTokenErrorVM>(GetToken.Content);
                }
                else
                {
                    TokenResult.Token = JsonConvert.DeserializeObject<HeyBankTokenResponseVM>(GetToken.Content);
                }

                return TokenResult;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private HeyBankTokenRequestVM CAAS_GetCredentials()
        {
            try
            {
                HeyBankTokenRequestVM HeyBankTokenVM = new HeyBankTokenRequestVM()
                {
                    grant_type = _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "Grant_type").Valor,
                    client_id = EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "Client_id").Valor),
                    client_secret = EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "Client_secret").Valor),
                    scope = _HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "Scope").Valor,
                };
                return HeyBankTokenVM;
            }
            catch (Exception)
            {
                return new HeyBankTokenRequestVM();
            }

        }
        #endregion

        #region Config
        private HeyBankConfigVM CAAS_Config(string B_Transaction)
        {
            return new HeyBankConfigVM
            {
                Cookie = EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "Cookie").Valor),
                Certificate2 = new X509Certificate2(EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "RutaClient_KeyStore_mTLS").Valor)
                    , EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "Client_Passwd").Valor)),
                B_Application = EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "B-application").Valor),
                B_Transaction = B_Transaction,
                PathServer_PublicKey_JWE = EncryptionService.Decrypt(_HeyBankCAASConfigRepository.GetSingle(x => x.Nombre == "RutaServer_PublicKey_JWE").Valor),
            };
        }

        #endregion
        
        #endregion

        #region Catalogs
        //GET
        public HeyBankListResultVM<HeyBankCatalogVM> Catalogs_GetAll(int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<HeyBankCatalogVM> CatalogsGetAll = new HeyBankListResultVM<HeyBankCatalogVM>();

            string ResponseTAAS = null;
            string RequestTAAS = 
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCatalogs").Valor);


                var ResultHeyBank = Hey.Catalogs_GetAll(Config);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseCatalogs = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);
                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    CatalogsGetAll.data = JsonConvert.DeserializeObject<List<HeyBankCatalogVM>>(decryptAndVerifySignPayload(ResponseCatalogs.data, Config));

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.CatalogsGetAll, B_Transaction);

                CatalogsGetAll.code = ResponseCatalogs.code;
                CatalogsGetAll.message = ResponseCatalogs.message;
                CatalogsGetAll.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();
                return CatalogsGetAll;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.CatalogsGetAll, B_Transaction);
                _UnitOfWork.Commit();

                CatalogsGetAll.data = null;
                CatalogsGetAll.message = Resource.InternalServerError;
                CatalogsGetAll.code = Resource.InternalServerError;
                CatalogsGetAll.Succes = false;
                return CatalogsGetAll;
            }

        }
        public HeyBankListResultVM<HeyBankCatalogItemsVM> Catalogs_GetById(int CatalogId, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankListResultVM<HeyBankCatalogItemsVM> CatalogsGetById = new HeyBankListResultVM<HeyBankCatalogItemsVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{nameof(CatalogId)}:{CatalogId}," +
                $"{nameof(B_Transaction)}:{B_Transaction}," +
                $"{nameof(UserId)}:{UserId}";
            try
            {

                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);
                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , $"{_HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCatalogs").Valor}/{CatalogId}");

                var ResultHeyBank = Hey.Catalogs_GetById(Config);
                ResponseTAAS = ResultHeyBank.Estatus.ToString();
                HeyBankResultVM ResponseCatalog = JsonConvert.DeserializeObject<HeyBankResultVM>(ResultHeyBank.Content);

                if (ResultHeyBank.Estatus == HttpStatusCode.OK)
                    CatalogsGetById.data = JsonConvert.DeserializeObject<List<HeyBankCatalogItemsVM>>(decryptAndVerifySignPayload(ResponseCatalog.data, Config));

                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                     ResultHeyBank.Estatus == HttpStatusCode.OK, HeyBankTransaccionesTAAS.CatalogsGetById, B_Transaction);

                CatalogsGetById.code = ResponseCatalog.code;
                CatalogsGetById.message = ResponseCatalog.message;
                CatalogsGetById.Succes = ResultHeyBank.Estatus == HttpStatusCode.OK;
                _UnitOfWork.Commit();

                return CatalogsGetById;
            }
            catch (Exception ex)
            {
                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.CatalogsGetById, B_Transaction);
                _UnitOfWork.Commit();

                CatalogsGetById.data = null;
                CatalogsGetById.message = Resource.InternalServerError;
                CatalogsGetById.code = Resource.InternalServerError;
                CatalogsGetById.Succes = false;
                return CatalogsGetById;
            }

        }
        #region Status
        public HeyBankResultVM<HeyBankStatusVM> Catalogs_Status(TypeStatusOption TypeOption, int UserId, string B_Transaction = null)
        {
            B_Transaction = B_Transaction ?? GenerateTransactionNumber();
            HeyBankTAASLog TAASLogRequest = new HeyBankTAASLog();
            HeyBankTAASLog TAASLogResponse = new HeyBankTAASLog();
            HeyBankTAASTransacciones TAASTransacciones = new HeyBankTAASTransacciones();
            HeyBankResultVM<HeyBankStatusVM> CatalogsStatus = new HeyBankResultVM<HeyBankStatusVM>();

            string ResponseTAAS = null;
            string RequestTAAS = $"{ nameof(TypeOption)}:{ TypeOption},{ nameof(UserId)}:{ UserId}";
            try
            {
                var Config = TAAS_Config(B_Transaction);
                var GetToken = TAAS_GetToken(Config.Certificate2, Config.Cookie);

                HeyBank Hey = new HeyBank(GetToken.Token.access_token, _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor
                    , _HeyBankTAASConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCatalogs").Valor);

                var ResultHeyBank = Hey.Status(Config, TypeOption);
                ResponseTAAS = ResultHeyBank.Content;

                if (ResultHeyBank.Estatus != HttpStatusCode.OK)
                    throw new Exception(ResultHeyBank.Content);

                CatalogsStatus = JsonConvert.DeserializeObject<HeyBankResultVM<HeyBankStatusVM>>(ResultHeyBank.Content);
                SaveLogsTAAS(null, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                    true, HeyBankTransaccionesTAAS.CatalogsStatus, B_Transaction);

                _UnitOfWork.Commit();
                CatalogsStatus.Succes = true;
                return CatalogsStatus;
            }
            catch (Exception ex)
            {

                SaveLogsTAAS(ex.Message, TAASLogRequest, TAASLogResponse, TAASTransacciones, RequestTAAS, ResponseTAAS, UserId,
                 false, HeyBankTransaccionesTAAS.CatalogsStatus, B_Transaction);
                _UnitOfWork.Commit();

                CatalogsStatus.data = null;
                CatalogsStatus.message = Resource.InternalServerError;
                CatalogsStatus.code = Resource.InternalServerError;
                CatalogsStatus.Succes = false;
                return CatalogsStatus;
            }

        }
        #endregion

        #endregion

        #endregion

        #region  SecurityManager
        /**
 * Signs and encrypts the payload using RSA 256 algorithm.
 *
 * @param requestPayload the payload to be signed and encrypted
 * @return the signed and encrypted payload as a string
 */
        //public string SignAndEncryptPayload(string requestPayload, HeyBankSecurityManagerVM SignAndEncryptPayloadVM)
        //{
        //    HeyBankRequest signedEncryptedPayload = new HeyBankRequest();
        //    var rsaPrivate = new X509Certificate2(
        //     SignAndEncryptPayloadVM.PathClient_KeyStore_mTLS,
        //     SignAndEncryptPayloadVM.Client_Passwd
        // ).GetRSAPrivateKey();
        //    var publicKey = File.ReadAllText(SignAndEncryptPayloadVM.PathServer_PublicKey_JWE, Encoding.UTF8);
        //    RSA rsaPublic = LoadRsaPublicKey(publicKey);
        //    var headers = new Dictionary<string, object>() { { "kid", SignAndEncryptPayloadVM.B_application } };
        //    string signedPayload = Jose.JWT.Encode(requestPayload, rsaPrivate, JwsAlgorithm.RS256);
        //    signedEncryptedPayload.data = Jose.JWT.Encode(
        //        signedPayload,
        //        rsaPublic,
        //        JweAlgorithm.RSA_OAEP_256,
        //        JweEncryption.A256GCM,
        //        extraHeaders: headers
        //    );
        //    return JsonConvert.SerializeObject(signedEncryptedPayload);
        //}
        public string SignAndEncryptPayload<T>(T requestModel, HeyBankConfigVM Config)
        {
            HeyBankRequest signedEncryptedPayload = new HeyBankRequest();
            var publicKey = File.ReadAllText(Config.PathServer_PublicKey_JWE, Encoding.UTF8);
            RSA rsaPublic = LoadRsaPublicKey(publicKey);
            var headers = new Dictionary<string, object>() { { "kid", Config.B_Application } };
            var xd = JsonConvert.SerializeObject(requestModel);
            string signedPayload = Jose.JWT.Encode(JsonConvert.SerializeObject(requestModel), Config.Certificate2.GetRSAPrivateKey(), JwsAlgorithm.RS256);
            signedEncryptedPayload.data = Jose.JWT.Encode(
                signedPayload,
                rsaPublic,
                JweAlgorithm.RSA_OAEP_256,
                JweEncryption.A256GCM,
                extraHeaders: headers
            );
            return JsonConvert.SerializeObject(signedEncryptedPayload);
        }

        /**
         * decrypts and verifies the signature of a JWE/JWS payload.
         *
         * @param encryptedPayload the JWE/JWS payload to be decrypted and verified
         * @return the decrypted and verified payload
         */
        public string decryptAndVerifySignPayload(string encryptedPayload, HeyBankConfigVM Config )
        {
            var payloadValidate = Jose.JWT.Decode(encryptedPayload, Config.Certificate2.GetRSAPrivateKey());
            var decryptedPayload = Jose.JWT.Payload(payloadValidate);
            return decryptedPayload;
        }


        /**
          Loads an RSA key from a PEM string.
          @param pemKey the PEM string containing the RSA key.
          @return an RSA object containing the loaded key.
        */
        private RSA LoadRsaPublicKey(string pemContent)
        {
            TextReader textReader = new StringReader(pemContent);
            PemReader pemReader = new PemReader(textReader);
            var keyObject = pemReader.ReadObject();

            var keyParameters = (BouncyCastle.Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters)keyObject;
            RSAParameters rsaParams = DotNetUtilities.ToRSAParameters(keyParameters);

            var rsa = RSA.Create();
            rsa.ImportParameters(rsaParams);

            return rsa;
        }

        public string Encrypt(string Encrypt)
        {
            return EncryptionService.Encrypt(Encrypt);
        }


        #endregion

        #region Logs
        private void SaveLogsDATR(HeyBankDATRLog DATRLogRequest, HeyBankDATRLog DATRLogResponse, HeyBankDATRTransacciones DATRTransacciones, string Request,string Response,int UserId,
            bool Successful, HeyBankTransaccionesDATR Type, string Referencia1 = null, string Referencia2=null, string Referencia3 = null, string Referencia4 = null)
        {
            DATRLogRequest.AddDATRLog($"Request:{Request}", UserId);
            DATRLogResponse.AddDATRLog($"Response:{Response}", UserId);

            DATRTransacciones.AddDATRTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, UserId, Type);

            _HeyBankDATRLogRepository.Add(DATRLogRequest);
            _HeyBankDATRLogRepository.Add(DATRLogResponse);
            _HeyBankDATRTransaccionesRepository.Add(DATRTransacciones);
        }

        private void SaveLogsTAAS(string Error,HeyBankTAASLog TAASLogRequest, HeyBankTAASLog TAASLogResponse, HeyBankTAASTransacciones TAASTransacciones, string Request, string Response, int UserId,
          bool Successful, HeyBankTransaccionesTAAS Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            TAASLogRequest.AddTAASLog($"Request:{Request}", UserId);
            TAASLogResponse.AddTAASLog($"Response:{Response},Error:{Error}", UserId);

            TAASTransacciones.AddTAASTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, UserId, Type);

            _HeyBankTAASLogRepository.Add(TAASLogRequest);
            _HeyBankTAASLogRepository.Add(TAASLogResponse);
            _HeyBankTAASTransaccionesRepository.Add(TAASTransacciones);
        }

        private void SaveLogsVAAS(string Error, HeyBankVAASLog VAASLogRequest, HeyBankVAASLog VAASLogResponse, HeyBankVAASTransacciones VAASTransacciones, string Request, string Response, int UserId,
          bool Successful, HeyBankTransaccionesVAAS Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            VAASLogRequest.AddVAASLog($"Request:{Request}", UserId);
            VAASLogResponse.AddVAASLog($"Response:{Response},Error:{Error}", UserId);

            VAASTransacciones.AddVAASTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, UserId, Type);

            _HeyBankVAASLogRepository.Add(VAASLogRequest);
            _HeyBankVAASLogRepository.Add(VAASLogResponse);
            _HeyBankVAASTransaccionesRepository.Add(VAASTransacciones);
        }


        private void SaveLogsDAAS(string Error, HeyBankDAASLog DAASLogRequest, HeyBankDAASLog DAASLogResponse, HeyBankDAASTransacciones DAASTransacciones, string Request, string Response, int UserId,
          bool Successful, HeyBankTransaccionesDAAS Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            DAASLogRequest.AddDAASLog($"Request:{Request}", UserId);
            DAASLogResponse.AddDAASLog($"Response:{Response},Error:{Error}", UserId);

            DAASTransacciones.AddDAASTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, UserId, Type);

            _HeyBankDAASLogRepository.Add(DAASLogRequest);
            _HeyBankDAASLogRepository.Add(DAASLogResponse);
            _HeyBankDAASTransaccionesRepository.Add(DAASTransacciones);
        }

        private void SaveLogsCAAS(string Error, HeyBankCAASLog CAASLogRequest, HeyBankCAASLog CAASLogResponse, HeyBankCAASTransacciones CAASTransacciones, string Request, string Response, int UserId,
          bool Successful, HeyBankTransaccionesCAAS Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            CAASLogRequest.AddCAASLog($"Request:{Request}", UserId);
            CAASLogResponse.AddCAASLog($"Response:{Response},Error:{Error}", UserId);

            CAASTransacciones.AddCAASTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, UserId, Type);

            _HeyBankCAASLogRepository.Add(CAASLogRequest);
            _HeyBankCAASLogRepository.Add(CAASLogResponse);
            _HeyBankCAASTransaccionesRepository.Add(CAASTransacciones);
        }

        #endregion

        #region MethodsPrivates
        private string GenerateTransactionNumber()
        {
            DateTime now = DateTime.Now;

            string transactionNumber = now.ToString("yyyyMMddHHmmssfff") + now.Ticks.ToString().Substring(15);

            return transactionNumber;
        }
        #endregion
    }

}
