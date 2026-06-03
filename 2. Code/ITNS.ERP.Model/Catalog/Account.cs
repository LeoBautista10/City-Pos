using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Account : CommonTableTrackingWithId
    {
        public Account()
        {
            this.ChildrenAccount = new HashSet<Account>();
            this.Warehouse = new HashSet<Warehouse>();
            this.WarehouseSale = new HashSet<Warehouse>();
            this.WarehouseCustomer = new HashSet<Warehouse>();
            this.CompanyGeneralAccount = new HashSet<CompanyGeneralAccount>();
            this.Bank = new HashSet<Bank>();
            this.Provider = new HashSet<Provider>(); 
            this.BankTransaction = new HashSet<BankTransaction>();
            this.PolicyItemTemplate = new HashSet<PolicyItemTemplate>();
            this.Article = new HashSet<Article>();
            this.ProviderAA = new HashSet<Provider>();
            this.ProviderPed = new HashSet<Provider>();
            this.ProviderUSD = new HashSet<Provider>();
            this.Customer = new HashSet<Customer>();
            this.CustomerUSD = new HashSet<Customer>();
            this.ProviderEUR = new HashSet<Provider>();
            this.Assets = new HashSet<Assets>();
            this.Provider_ANT = new HashSet<Provider>();
            this.Provider_ANTEUR = new HashSet<Provider>();
            this.Provider_WAR = new HashSet<Provider>();
            this.SyncPOLDetail = new HashSet<SyncPOLDetail>();
            this.SubGroup = new HashSet<SubGroup>();
            this.SubGroupEx = new HashSet<SubGroup>();
            this.Kpi_ExpenseAcount = new HashSet<Kpi_ExpenseAcount>();
            this.ProviderAccountExpense = new HashSet<ProviderAccountExpense>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.TypeInvoiceProvider = new HashSet<TypeInvoiceProvider>();

            #region Amex  
            this.Trav_Card = new HashSet<Trav_Card>();
            this.Trav_CardDD = new HashSet<Trav_Card>();
            this.Trav_CardND = new HashSet<Trav_Card>();
            this.Trav_TypeExpense = new HashSet<Trav_TypeExpense>();
            this.Trav_TypeExpenseND = new HashSet<Trav_TypeExpense>();
            #endregion
        }

        public int Cat_CompanyId_FK { get; set; }
        public int? Cat_Account_ParentId_FK { get; set; }
        //public int? Cat_AccountType_ParentId_FK { get; set; }
        public string Position1 { get; set; }
        public string Position2 { get; set; }
        public string Position3 { get; set; }
        public string Position4 { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public bool Active { get; set; }
        public int Nature { get; set; }
        public bool Affectable { get; set; }
        public string AgrSat { get; set; }
        public int CtaMayor { get; set; }
        public decimal? InitialBalance { get; set; }
        public int? ResponsibleUserId { get; set; }
        public bool CenterCost { get; set; }
        public int? Cat_AccountGroupId_FK { get; set; }
        public string FullAccount
        {
            get
            {
                return string.Format("{0}-{1}-{2}-{3} | {4}", Position1, Position2, Position3, Position4, Description);
            }
        }

        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual AccountGroup AccountGroup { get; set; }
        public virtual Account ParentAccount { get; set; }
        //public virtual AccountType AccountType { get; set; }
        public virtual ICollection<Account> ChildrenAccount { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<Warehouse> WarehouseSale { get; set; }
        public virtual ICollection<Warehouse> WarehouseCustomer { get; set; }
        public virtual ICollection<CompanyGeneralAccount> CompanyGeneralAccount { get; set; }
        public virtual ICollection<Bank> Bank { get; set; }
        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Provider> ProviderAA { get; set; }
        public virtual ICollection<Provider> ProviderPed { get; set; }
        public virtual ICollection<Provider> ProviderUSD { get; set; }
        public virtual ICollection<Provider> ProviderEUR { get; set; }
        public virtual ICollection<Provider> Provider_Expense { get; set; }
        public virtual ICollection<Provider> Provider_ANT { get; set; }
        public virtual ICollection<Provider> Provider_ANTUSA { get; set; }
        public virtual ICollection<Provider> Provider_ANTEUR { get; set; }
        public virtual ICollection<Provider> Provider_WAR { get; set; }
        public virtual ICollection<Provider> Provider_WARUSA { get; set; }
        public virtual ICollection<Provider> Provider_WAREUR { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<Customer> CustomerUSD { get; set; }
        public virtual ICollection<PolicyItemTemplate> PolicyItemTemplate { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<SyncPOLDetail> SyncPOLDetail { get; set; }
        public virtual ICollection<SubGroup> SubGroup { get; set; }
        public virtual ICollection<SubGroup> SubGroupEx { get; set; }
        public virtual ICollection<Kpi_ExpenseAcount> Kpi_ExpenseAcount { get; set; }
        public virtual ICollection<ProviderAccountExpense> ProviderAccountExpense { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; } 
        public virtual ICollection<TypeInvoiceProvider> TypeInvoiceProvider { get; set; }
        public virtual ICollection<Kpi_CenterCostExp> Kpi_CenterCostExp { get; set; }


        #region Amex 
        public virtual ICollection<Trav_Card> Trav_Card { get; set; }
        public virtual ICollection<Trav_Card> Trav_CardDD { get; set; }
        public virtual ICollection<Trav_Card> Trav_CardND { get; set; }
        public virtual ICollection<Trav_TypeExpense> Trav_TypeExpense { get; set; }
        public virtual ICollection<Trav_TypeExpense> Trav_TypeExpenseND { get; set; }
        #endregion
    }
}
