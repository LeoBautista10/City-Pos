using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.HeyBank
{
    public enum HeyBankTransaccionesDATR
    {
        WebHookStatus = 01,
        WebHookEvents = 02,
        WebHookEventsById = 03,
        WebHookNotification = 04,
        WebHookGetAll = 05,
        WebHookGetById = 06,
        WebHookCreate = 07,
        WebHookUpdate = 08,
        WebHookDelete = 09,

        AccountsStatus = 21,
        AccountsGetAll = 22,
        AccountsGetById = 23,
        AccountsGetStatements = 24,
        AccountsGetBalances = 25,
        AccountsGetTransactions = 26,

        ConsentsGetStatus = 41,
        ConsentsGetAll = 42,
        ConsentsGetById = 43,
        ConsentsCreate = 44,
        ConsentsAuthorize = 45,
        ConsentsDelete = 46,


    }
    public enum HeyBankTransaccionesTAAS
    {
        WebHookStatus = 01,
        WebHookEvents = 02,
        WebHookEventsById = 03,
        WebHookNotification = 04,
        WebHookGetAll = 05,
        WebHookGetById = 06,
        WebHookCreate = 07,
        WebHookUpdate = 08,
        WebHookDelete = 09,

        ConfigurationGetAll = 21,
        ConfigurationCreate = 22,
        ConfigurationStatus = 23,
        ConfigurationDelete = 24,
        ConfigurationSummary = 25,

        CatalogsGetAll = 41,
        CatalogsGetById = 42,
        CatalogsStatus = 43,

        AccountsGetAll = 61,
        AccountsCreate = 62,
        AccountsUpdate = 63,
        AccountsDelete = 64,
        AccountsStatus = 65,

        InterbankTransfersGetAll =81,
        InterbankTransfersGetById = 82,
        InterbankTransfersStatus = 83,


        //AccountsStatus = 21,
        //AccountsGetAll = 22,
        //AccountsGetById = 23,
        //AccountsGetStatements = 24,
        //AccountsGetBalances = 25,
        //AccountsGetTransactions = 26,

        //ConsentsGetStatus = 41,
        //ConsentsGetAll = 42,
        //ConsentsGetById = 43,
        //ConsentsCreate = 44,
        //ConsentsAuthorize = 45,
        //ConsentsDelete = 46,


    }
    public enum HeyBankTransaccionesVAAS
    {
        WebHookStatus = 01,
        WebHookEvents = 02,
        WebHookEventsById = 03,
        WebHookNotification = 04,
        WebHookGetAll = 05,
        WebHookGetById = 06,
        WebHookCreate = 07,
        WebHookUpdate = 08,
        WebHookDelete = 09,

        ConfigurationGetAll = 21,
        ConfigurationCreate = 22,
        ConfigurationStatus = 23,
        ConfigurationDelete = 24,
        ConfigurationSummary = 25,

        AccountsValidationGetAll = 41,
        AccountsValidationCreate = 42,
        AccountsValidationStatus = 43,

    }
    public enum HeyBankTransaccionesDAAS
    {
        WebHookStatus = 01,
        WebHookEvents = 02,
        WebHookEventsById = 03,
        WebHookNotification = 04,
        WebHookGetAll = 05,
        WebHookGetById = 06,
        WebHookCreate = 07,
        WebHookUpdate = 08,
        WebHookDelete = 09,

        ConfigurationGetAll = 21,
        ConfigurationCreate = 22,
        ConfigurationStatus = 23,
        ConfigurationDelete = 24,
        ConfigurationSummary = 25,

        RecipientAccountsGetAll = 41,
        RecipientAccountsCreate = 42,
        RecipientAccountsUpdate = 43,
        RecipientAccountsDelete = 44,
        RecipientAccountsStatus = 45,

        InterbankTransfersGetAll = 61,
        InterbankTransfersGetById = 62,
        InterbankTransfersReceipt = 63,
        InterbankTransfersCreate = 64,
        InterbankTransfersStatus = 65,
        InterbankTransfersSchedulesGetAll = 66,
        InterbankTransfersSchedulesCreate = 67,
        InterbankTransfersSchedulesDelete = 68,

        InternalTransfersGetAll = 81,
        InternalTransfersGetById = 82,
        InternalTransfersReceipt = 83,
        InternalTransfersCreate = 84,
        InternalTransfersStatus = 85,
        InternalTransfersSchedulesGetAll = 86,
        InternalTransfersSchedulesCreate = 87,
        InternalTransfersSchedulesDelete = 88,

        MassiveOperationsGetById = 101,
        MassiveOperationsCreate = 102,
        MassiveOperationsStatus = 103,

    }
    public enum HeyBankTransaccionesCAAS
    {
        WebHookStatus = 01,
        WebHookEvents = 02,
        WebHookEventsById = 03,
        WebHookNotification = 04,
        WebHookGetAll = 05,
        WebHookGetById = 06,
        WebHookCreate = 07,
        WebHookUpdate = 08,
        WebHookDelete = 09,

        ConfigurationGetAll = 21,
        ConfigurationCreate = 22,
        ConfigurationStatus = 23,
        ConfigurationDelete = 24,
        ConfigurationSummary = 25,

        CollectionLinksAffiliationsGetAll = 41,
        CollectionLinksCreate = 42,
        //RecipientAccountsUpdate = 43,
        //RecipientAccountsDelete = 44,
        //RecipientAccountsStatus = 45,

        AgreementsGetAll = 61,
        AgreementsTransactionsGetAll = 62,

        AgreementsGetUsersAll = 63,
        AgreementsGetUsersGetById = 64,
        AgreementsUsersCreate = 65,
        AgreementsUsersUpdate = 66,
        AgreementsUsersDelete = 67,

        AgreementsCollectionsGetAll = 68,
        AgreementsCollectionsCreate = 69,
        AgreementsCollectionsDelete = 70,

        AgreementsStatus = 71,

        //InterbankTransfersGetById = 62,
        //InterbankTransfersReceipt = 63,
        //InterbankTransfersCreate = 64,
        //InterbankTransfersStatus = 65,
        //InterbankTransfersSchedulesGetAll = 66,
        //InterbankTransfersSchedulesCreate = 67,
        //InterbankTransfersSchedulesDelete = 68,

        //InternalTransfersGetAll = 81,
        //InternalTransfersGetById = 82,
        //InternalTransfersReceipt = 83,
        //InternalTransfersCreate = 84,
        //InternalTransfersStatus = 85,
        //InternalTransfersSchedulesGetAll = 86,
        //InternalTransfersSchedulesCreate = 87,
        //InternalTransfersSchedulesDelete = 88,

        MassiveOperationsGetById = 101,
        MassiveOperationsCreate = 102,
        MassiveOperationsStatus = 103,

    }

}
