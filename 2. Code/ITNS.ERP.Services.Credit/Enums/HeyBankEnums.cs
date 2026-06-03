using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Enums
{
    public enum TypeSubscription
    {
        ApiKey = 1,
        Credentials = 2
    }

    public enum PageSize
    {
        Small = 10,
        Medium = 100,
        Large = 1000,
    }
    public enum TypeStatusOption
    {
        DefaultFlow = 0,
        MTLSFlowAndDatabaseConnection = 1,
        MainBackend = 2,
        JWE_JWSComponent = 3,
        ComponentTransactionalLogs = 4
    }
    public enum TypeDocument
    {
        PDF = 0,
        XML = 01,
        BOTH = 02,
    }
    public enum TypeMovements
    {
        CurrentMovements = 0,
        CurrentWithSPEI = 1,
        MT940Format = 2,
        ReceivedTEF = 3
    }
    public enum SpeiTransactionType
    {
        Sent = 1,
        Received = 2
    }
    public enum ConsentType
    {
        Accounts = 0,
        CreditCards = 1
    }
    public enum StatusClabe
    {
        A = 1, //Active
        I = 2, //Inactive
    }
    public enum OperationType
    {
        E = 1, //Sending
        R = 2, //Reception
    }
    public enum TransactionStatus
    {
        Liquidated = 1,
        Cancelled = 2,
        Rejected = 3,
        Sent = 4,
        Applied = 5,
    }
    public enum TransactionType
    {
        SPEI = 1,
        TEF =2,
    }
    public enum TypeAccountsValidated
    {
        Interbank = 0,
        Internal = 1,
    }
    public enum VAASTypeAccount
    {
        Cellular = 2,
        CLABE = 3,
        DebitOrCreditCard = 4,
    }
    public enum DAASTypeAccount
    {
        Account =1,
        CellPhone = 2,
        CLABE = 3,
        DebitCard = 4,
        CreditCard = 5
    }
    public enum DAASTypeTransfer
    {
        SPEI = 1,
        TEF = 2,
    }
    public enum SendReminderType
    {
        NA = 0,
        Email = 1
    }
    public enum TransferFrequency
    {
        Daily = 1,         // Diario
        Weekly = 2,        // Semanal
        BiWeekly = 3,      // Cada dos semanas
        SemiMonthly = 4,   // Quincenal
        Monthly = 5        // Mensual
    }
    public enum Period
    {
        // 1 - UNLIMITED = No hay límite establecido para la ejecución de la transferencia
        UNLIMITED = 1,

        // 2 - BY DATE = Permite programar la transferencia para que se realice en una fecha específica
        
        BY_DATE = 2,
        // 3 - BY EXECUTIONS = Permite especificar un número determinado de veces que se realizará la transferencia
        BY_EXECUTIONS = 3
    }

    public enum DAASOperationType
    {
        Transfers,
        Collection,
        Daily_Transactions,
        Commissions,
        Periodic_Charges,
        Taxes_Payments,
        Services_Payments
    }
    public enum FileFormat
    {
        csv, 
        xml
    }
    public enum DAASMassiveOperations
    {
        Direct = 0,
        Scheduled =1,
    }
    public enum DAASMassiveOperationsStatus
    {
        SUCCESSFUL, 
        INVALID
    }
    
    public enum NotificationType
    {
        SMS = 1,
        WHATSAPP = 2,
        EMAIL = 3,
    }
    public enum CAASAccountType
    {
        SAVINGS, 
        DEBIT_CARD, 
        CLABE
    }
    public enum Periodicity
    {
        D, // Dayly
        S, // Weekly
        Q, // Semimonthly
        M // Monthly
    }
    public enum CAASTypeAgreementsCollections
    {
        DATE, CHARGES, UNLIMITED
    }


}
