using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Model;
using System.Collections.Generic;
using ITNS.ERP.Model.System.enums.Catalogs;

namespace ITNS.ERP.Model
{
    public class Customer : CommonTableTrackingWithId
    {
        public Customer()
        {
            this.CustomerShipTo = new HashSet<CustomerShipTo>();
            this.Sale = new HashSet<Sale>();
            this.ArticleCustomer = new HashSet<ArticleCustomer>();
            this.ProductionData = new HashSet<ProductionData>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.RequestQuotation = new HashSet<RequestQuotation>();
            this.ExternalConnection = new HashSet<ExternalConnection>();
            this.Contract = new HashSet<Contract>();
            this.Folios = new HashSet<Folios>();
            this.Warehouse = new HashSet<Warehouse>();
            this.ANP = new HashSet<ANP>();
            this.RetailTypeSale = new HashSet<RetailTypeSale>();
            this.SA_POS = new HashSet<SA_POS>();
            this.SA_POS_Prospect = new HashSet<SA_POS>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.SpecialOfferSpecificCustomers = new HashSet<SpecialOfferSpecificCustomers>();
            this.RetailCustomerTags = new HashSet<RetailCustomerTags>();
            this.CustomerDiscount = new HashSet<CustomerDiscount>();
            this.SolicitudesFacturacionCredito = new HashSet<CreFacturacionSolicitud>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public bool Foreign { get; set; }
        public string RFC { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? Cat_IncotermId_FK { get; set; }
        public int? Cat_PaymentTermsId_FK { get; set; }
        public int? Cat_SAT_WayToPayId_FK { get; set; }
        public int? Cat_SAT_UseCFDIId_FK { get; set; }
        public int? Cat_SAT_PaymentMethodId_FK { get; set; }
        public int? Cat_CurrencyId_FK { get; set; }
        public int? Cat_CityId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public int? Admin_UserManagerId_FK { get; set; }//Seller
        public string Contact_Name { get; set; }
        public string Email { get; set; }
        public bool UserInSystem { get; set; }
        public bool Active { get; set; }
        public bool ReportES_IN { get; set; }
        public bool Suspended { get; set; }
        public bool SuspendedOVRequerid { get; set; }
        public bool CXC_Expired { get; set; }
        public int? Cat_AccountId_FK { get; set; }
        public bool Factoring { get; set; }
        public int? InternalCustomerCompany { get; set; }
        public int? Cat_RegionId_FK { get; set; }
        public bool Mayoreo { get; set; }
        public string Comments { get; set; }
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City?.Name, this.City?.State?.Abbreviated, this.PostalCode);
            }
        }

        public bool CreditLimit { get; set; }
        public decimal CreditLimitValue { get; set; }
        public decimal CreditUsed { get; set; }
        public int? Cat_CustomerTypeId_FK { get; set; }
        public int? Cat_AccountUSD_Id_FK { get; set; }
        public bool ExternalEmailSend { get; set; }
        public bool? PDFInvoiceTaxDetail { get; set; }
        public int? SAT_TaxRegime_FK { get; set; }
        public bool AutomaticInvoice { get; set; }
        public bool SuspendedBilling { get; set; }
        //public bool IsProspect { get; set; }
        public int? ProspectBelongsBranchId_FK { get; set; }
        public bool HideInPOS { get; set; }
        public int? Cat_PriceListId_FK { get; set; }

        public string ProviderCode { get; set; }
        public decimal? InsuranceCompanyCredit { get; set; }
        public decimal? ExtraCredit { get; set; }

        public string PhoneNumberAccounting { get; set; }
        public string Contact_NameAccounting { get; set; }
        public string EmailAccounting { get; set; }
        public string PhoneNumberLogistics { get; set; }
        public string Contact_NameLogistics { get; set; }
        public string EmailLogistics { get; set; }
        public bool IsGeneric { get; set; } /// IRG

        public TypeCustomer TypeCustomer { get; set; }
        public virtual PriceList PriceList { get; set; }
        public virtual Region Region { get; set; }
        public virtual Company Company { get; set; }
        public virtual Incoterm Incoterm { get; set; }
        public virtual PaymentTerms PaymentTerms { get; set; }
        public virtual SAT_WayToPay SAT_WayToPay { get; set; }
        public virtual SAT_UseCFDI SAT_UseCFDI { get; set; }
        public virtual SAT_PaymentMethod SAT_PaymentMethod { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual City City { get; set; }
        public virtual User User { get; set; }
        public virtual User UserCreated { get; set; }
        public virtual CustomerBillTo CustomerBillTo { get; set; }
        public virtual Account Account { get; set; }
        public virtual CustomerType CustomerType { get; set; }
        public virtual Account AccountUSD { get; set; }
        
        public virtual SAT_TaxRegime SAT_TaxRegime { get; set; }

        public virtual ICollection<CustomerShipTo> CustomerShipTo { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<ArticleCustomer> ArticleCustomer { get; set; }
        public virtual ICollection<ProductionData> ProductionData { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<RequestQuotation> RequestQuotation { get; set; }
        public virtual ICollection<ExternalConnection> ExternalConnection { get; set; }
        public virtual ICollection<Contract> Contract { get; set; }
        public virtual ICollection<Folios> Folios { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<ANP> ANP { get; set; }
        public virtual ICollection<RetailTypeSale> RetailTypeSale { get; set; }
        public virtual ICollection<SA_POS> SA_POS { get; set; }
        public virtual ICollection<SA_POS> SA_POS_Prospect { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<SpecialOfferSpecificCustomers> SpecialOfferSpecificCustomers { get; set; }
        public virtual Warehouse WarehouseProspect { get; set; }
        public virtual ICollection<RetailCustomerTags> RetailCustomerTags { get; set; }

        public virtual ICollection<CustomerDiscount> CustomerDiscount { get; set; }
        public virtual ICollection<CreFacturacionSolicitud> SolicitudesFacturacionCredito { get; set; }
    }
}
