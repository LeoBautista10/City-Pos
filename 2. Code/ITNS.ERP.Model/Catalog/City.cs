using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class City : CommonTableTrackingWithId
    {

        public City()
        {
            this.Company = new HashSet<Company>();
            this.Provider = new HashSet<Provider>();
            this.Shipto_Provider = new HashSet<Provider>();
            this.Customer = new HashSet<Customer>();
            this.CustomerBillTo = new HashSet<CustomerBillTo>();
            this.CustomerShipTo = new HashSet<CustomerShipTo>();
            this.Warehouse = new HashSet<Warehouse>();
            this.Bank = new HashSet<Bank>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.TiposFigura = new HashSet<TiposFigura>();
            this.ORLogistic = new HashSet<Logistic>();
            this.Logistic_Destiny = new HashSet<Logistic_Destiny>();
            this.Sale_InvoiceTo = new HashSet<Sale_InvoiceTo>();
            this.CFDI_InvoiceTransferInformation_Locations = new HashSet<CFDI_InvoiceTransferInformation_Locations>();

            this.PackingBox_ShipTo = new HashSet<PackingBox_ShipTo>();
            this.TravelExpensesOrigin = new HashSet<TravelExpenses>();
            this.TravelExpensesDestination = new HashSet<TravelExpenses>();
           
            this.DFreight = new HashSet<Freight>();
            this.OFreight = new HashSet<Freight>();
            this.Import = new HashSet<Import>();

            this.CreditCustomer = new HashSet<CreCliente>();
            this.CreditCustomerReference = new HashSet<CreReferencias>();
            this.FiscalAddress = new HashSet<FiscalAddress>();
            this.ProviderReciveFrom = new HashSet<ProviderReciveFrom>();
        }

        public int Cat_StateId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Head { get; set; }
        public bool Active { get; set; }
        public string SAT_Code { get; set; }


        public virtual State State { get; set; }
        public virtual ICollection<Company> Company { get; set; }
        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Provider> Shipto_Provider { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<CustomerBillTo> CustomerBillTo { get; set; }
        public virtual ICollection<CustomerShipTo> CustomerShipTo { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<Bank> Bank { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<TiposFigura> TiposFigura { get; set; }
        public virtual ICollection<Logistic> ORLogistic { get; set; }
        public virtual ICollection<Logistic_Destiny> Logistic_Destiny { get; set; }
        public virtual ICollection<Sale_InvoiceTo> Sale_InvoiceTo { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_Locations> CFDI_InvoiceTransferInformation_Locations { get; set; }
         
        public virtual ICollection<PackingBox_ShipTo> PackingBox_ShipTo { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpensesOrigin { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpensesDestination { get; set; }
        public virtual ICollection<Freight> OFreight { get; set; }
        public virtual ICollection<Freight> DFreight { get; set; }
        public virtual ICollection<Import> Import { get; set; }

        public virtual ICollection<CreCliente> CreditCustomer { get; set; }
        public virtual ICollection<CreReferencias> CreditCustomerReference { get; set; }

        public virtual ICollection<FiscalAddress> FiscalAddress { get; set; }
        public virtual ICollection<ProviderReciveFrom> ProviderReciveFrom { get; set; }
    }
}
