using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Provider : CommonTableTrackingWithId
    {
        public Provider()
        {
            this.ProviderGroup = new HashSet<ProviderGroup>();
            this.ArticleProviderAgreement = new HashSet<ArticleProviderAgreement>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.ProductionDataArticle = new HashSet<ProductionDataArticle>();
            this.ProductionData_HistoryArticle = new HashSet<ProductionData_HistoryArticle>();
            this.RQ_PurchasesItems = new HashSet<RequestQuotationPurchasesItems>();
            this.PurchaseOrders_CB = new HashSet<PurchaseOrder>();
            this.Assets = new HashSet<Assets>();
            this.ProviderLogistic = new HashSet<ProviderLogistic>();
            this.Logistic = new HashSet<Logistic>();
            this.Warehouse = new HashSet<Warehouse>();
            this.ProviderItems = new HashSet<ProviderItems>();
            this.BankTransaction = new HashSet<BankTransaction>();
            this.PackingBox = new HashSet<PackingBox>();
            this.MassTransfer = new HashSet<MassTransfer>();
            this.ProviderAccountExpense  = new HashSet<ProviderAccountExpense>();
            this.Vales = new HashSet<Vales>();
            this.ProviderReciveFrom = new HashSet<ProviderReciveFrom>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public bool Foreign { get; set; }
        public string RFC { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string LegalName { get; set; }
        public int Cat_PaymentTermId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public bool ProviderForInvoice { get; set; }
        public bool ProviderIssuesInvoices { get; set; }
        public int Cat_AccountId_FK { get; set; }

        public int Cat_CityId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }

        public string Shipto_Name_Address { get; set; }
        public int? Shipto_Cat_CityId_FK { get; set; }
        public string Shipto_Street { get; set; }
        public string Shipto_OutdoorNumber { get; set; }
        public string Shipto_InteriorNumber { get; set; }
        public string Shipto_ReferenceStreet { get; set; }
        public string Shipto_Colony { get; set; }
        public int? Shipto_PostalCode { get; set; }
        public string Shipto_PhoneNumber { get; set; }


        public int Admin_UserManagerId_FK { get; set; }
        public string Contact_Name { get; set; }
        public string Email { get; set; }
        public bool UserInSystem { get; set; }
        public bool Active { get; set; }
        public bool Indirect { get; set; }
        public bool Retention { get; set; }
        public bool Factoring { get; set; }
        public bool NoLimitCXP { get; set; }
        public int? Cat_Account_AA_Id_FK { get; set; }
        public int? Cat_Account_Ped_Id_FK { get; set; }
        public int? Cat_Account_Expense_Id_FK { get; set; }

        public int? Cat_AccountUSDId_FK { get; set; }
        public bool CustomsBroker { get; set; }
        public int? Cat_Account_EURId_FK { get; set; }
        public bool ExternalEmailSend { get; set; }

        public string AccountToPaid_MXN { get; set; }
        public string AccountToPaid_USD { get; set; }
        public string AccountToPaid_EUR { get; set; }

        public int? Cat_AccountANTId_FK { get; set; }
        public int? Cat_AccountANTUSAId_FK { get; set; }
        public int? Cat_AccountANTEURId_FK { get; set; }
        public int? Cat_AccountWARId_FK { get; set; }
        public int? Cat_AccountWARUSAId_FK { get; set; }
        public int? Cat_AccountWAREURId_FK { get; set; }
        public int? SAT_TaxRegime_FK { get; set; }

        public string EmailNotification { get; set; }

        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }

        public bool IsAnInvoiceProvider { get; set; } 
        public bool IssueInvoices { get; set; }
        public bool RelationToSpecificItems { get; set; }

        public bool Carrier { get; set; }
        public bool InterCarrier { get; set; }
        public bool BlackList { get; set; }
        public bool ReciveFrom { get; set; }

        public string PhoneNumberAccounting { get; set; }
        public string Contact_NameAccounting { get; set; }
        public string EmailAccounting { get; set; }
        public string PhoneNumberLogistics { get; set; }
        public string Contact_NameLogistics { get; set; }
        public string EmailLogistics { get; set; }

        public virtual Company Company { get; set; }
        public virtual PaymentTerms PaymentTerms { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual City City { get; set; }
        public virtual City Shipto_City { get; set; }
        public virtual Account Account { get; set; }
        public virtual Account AccountAA { get; set; }
        public virtual Account AccountPed { get; set; }
        public virtual Account AccountUSD { get; set; }
        public virtual Account AccountEUR { get; set; }
        public virtual Account AccountANT { get; set; }
        public virtual Account AccountANTUSA { get; set; }
        public virtual Account AccountANTEUR { get; set; }
        public virtual Account AccountWAR { get; set; }
        public virtual Account AccountWARUSA { get; set; }
        public virtual Account AccountWAREUR { get; set; }
        public virtual Account Account_Expense { get; set; }
        public virtual User User { get; set; }
        public virtual SAT_TaxRegime SAT_TaxRegime { get; set; }
        public virtual ICollection<ProviderGroup> ProviderGroup { get; set; }
        public virtual ICollection<QuotationProvider> QuotationProvider { get; set; }
        public virtual ICollection<ArticleProviderAgreement> ArticleProviderAgreement { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders_CB { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<ProductionDataArticle> ProductionDataArticle { get; set; }
        public virtual ICollection<ProductionData_HistoryArticle> ProductionData_HistoryArticle { get; set; }
        public virtual ICollection<RequestQuotationPurchasesItems> RQ_PurchasesItems { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<ProviderLogistic> ProviderLogistic { get; set; }
        public virtual ICollection<Logistic> Logistic { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<ProviderItems> ProviderItems { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<PackingBox> PackingBox { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer { get; set; }
        public virtual ICollection<ProviderAccountExpense> ProviderAccountExpense { get; set; }
        public virtual ICollection<Vales> Vales { get; set; }
        public virtual ICollection<ProviderReciveFrom> ProviderReciveFrom { get; set; }


    }

}
