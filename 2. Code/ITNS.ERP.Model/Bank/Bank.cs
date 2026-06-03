using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Bank : CommonTableTrackingWithId
    {
        public Bank()
        {
            this.BankTransaction = new HashSet<BankTransaction>();
            this.BankTransactionDes = new HashSet<BankTransaction>();
            this.WinLostHistoryItem = new HashSet<WinLostHistoryItem>();
            this.PettyCashRequests = new HashSet<PettyCashRequests>();
            this.PettyCashRequest_MgrExpenseReport = new HashSet<PettyCash_MgrExpenseReport>();
            this.CompanySystemAlteration = new HashSet<CompanySystemAlteration>();
            this.SolicitudesFacturacionCredito = new HashSet<CreFacturacionSolicitud>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public string ClientCode { get; set; }

        public string Bank_Key { get; set; }
        public string Bank_Name { get; set; }
        public string Bank_RFC { get; set; }

        public string BankBranch_Number { get; set; }
        public string BankBranch_Name { get; set; }
         
        public decimal Balance { get; set; }

        public int Cat_CurrencyId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int? Cat_CityId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }

        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public bool Active { get; set; }
        public bool Is_bridge { get; set; }
        public bool Is_layout { get; set; }
        public decimal? ExchangeRate { get; set; }
        public bool Is_PettyCash { get; set; }
        public int Orderby { get; set; }
        public decimal? InitialBalance { get; set; }
        public DateTime? IB_Date { get; set; } 


        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }
        
        
        public virtual Company Company { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual City City { get; set; }
        public virtual Account Account { get; set; }
      
        public virtual PettyCash PettyCash { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<BankTransaction> BankTransactionDes { get; set; }
        public virtual ICollection<WinLostHistoryItem> WinLostHistoryItem { get; set; }
        public virtual ICollection<PettyCashRequests> PettyCashRequests { get; set; }
        public virtual ICollection<CompanyDevices> CompanyDevices { get; set; }
        public virtual ICollection<PettyCash_MgrExpenseReport> PettyCashRequest_MgrExpenseReport { get; set; }
        public virtual ICollection<CompanySystemAlteration> CompanySystemAlteration { get; set; }
        public virtual ICollection<CreFacturacionSolicitud> SolicitudesFacturacionCredito { get; set; }
    }
}
