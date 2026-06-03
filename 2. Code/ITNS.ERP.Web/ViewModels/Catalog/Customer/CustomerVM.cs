using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public partial class CustomerVM: IValidatableObject
    {
        public int? Id { get; set; }
        public string Id_Encode { get; set; }
        public int? Cat_CompanyId { get; set; }
        public bool Foreign { get; set; }
        public string RFC { get; set; }
        public string Code { get; set; }
        public bool AutogenerateFoliolCode { get; set; } 
        public string Name { get; set; }
        public int? Cat_PaymentTermsId { get; set; }
        public string PaymentTerm { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public string SAT_WayToPay { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        public int? SAT_TaxRegimeId { get;set;}
        public string Sat_TaxRegime { get; set; }
        public string SAT_UseCDI { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? Cat_CountryId { get; set; }
        public string Country { get; set; }
        public int? Cat_StateId { get; set; }
        public string State { get; set; }
        public int? Cat_CityId { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public int? Admin_UserManagerId { get; set; }
        public string Contact_Name { get; set; }
        public string Email { get; set; }
        public bool UserInSystem { get; set; }
        public bool Active { get; set; }
        public bool Factoring { get; set; }
        public string FullAddres { get; set; }
        public int? AccountId { get; set; }

        public DateTime CreateAt { get; set; }

        public int? Cat_IncotermId { get; set; }
        public bool ReportES_IN { get; set; } 
        public int? Cat_ImmexId { get; set; }   
        public bool Suspended { get; set; }
        public bool SuspendedOVRequerid { get; set; }
        public bool CXC_Expired { get; set; }

        public int? Index { get; set; }
        public bool CreditLimit { get; set; }
        public decimal CreditLimitValue { get; set; }
        public decimal CreditUsed { get; set; }
        public decimal CreditAvailable { get; set; }
        public bool CreditExceded { get; set; }
        public decimal CreditUsedDB { get; set; }
        public int? CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; }
        public int? AccountUSD_Id { get; set; }
        public string Seller { get; set; }
        public bool ExternalEmailSend { get; set; }
        public string Region { get; set; }
        public string CustomerType { get; set; }
        public int? Cat_RegionId { get; set; }
        public CustomerBillToVM CustomerBillTo { get; set; }
        public List<CustomerShipToVM> CustomerShipTo { get; set; }

        public decimal? TotalInvoiced { get; set; }

        public bool? PDFInvoiceTaxDetail { get; set; }
        public int? SellerCenterId { get; set; }
        public bool AutomaticInvoice { get; set; }
        public bool SuspendedBilling { get; set; } = false;
        public decimal? TotalSAles { get; set; }
        public string UltimateDateIssued { get; set; }
        public bool HideInPOS { get; set; }
        public bool Mayoreo { get; set; }
        public int? PricesListId { get; set; }

        public string ProviderCode { get; set; }
        public string BranchProspect { get; set; }
        public string UserCreated { get; set; }
        public bool IsProspect { get; set; }

        public string TypeCustomer { get; set; }
        public string Comments { get; set; }
        public string AccountingAccount { get; set; }

        public decimal InsuranceCompanyCredit { get; set; }

        public decimal ExtraCredit { get; set; }
        public string PhoneNumberAccounting { get; set; }
        public string Contact_NameAccounting { get; set; }
        public string EmailAccounting { get; set; }
        public string PhoneNumberLogistics { get; set; }
        public string Contact_NameLogistics { get; set; }
        public string EmailLogistics { get; set; }
        public bool IsGeneric { get; set; }
        public CustomerVM(Model.Customer c)
        {

            //this.TypeCustomer = Enum.GetName(typeof(Model.System.enums.Catalogs.TypeCustomer), c.TypeCustomer);
            switch (c.TypeCustomer)
            {
                case Model.System.enums.Catalogs.TypeCustomer.Customer:
                    this.TypeCustomer = Resource.Customer;
                    break;
                case Model.System.enums.Catalogs.TypeCustomer.Prospect:
                    this.TypeCustomer = Resource.Prospect;
                    break;
                case Model.System.enums.Catalogs.TypeCustomer.Contact:
                    this.TypeCustomer = Resource.Contact;
                    break;
            }

            this.Comments = c.Comments;
            this.Mayoreo = c.Mayoreo;
            this.PricesListId = c.Cat_PriceListId_FK;

            this.Id = c.Id;
            this.Cat_CompanyId = c.Cat_CompanyId_FK;
            this.Code = c.Code;
            this.Name = c.CustomerBillTo==null? c.Name:c.CustomerBillTo?.LegalName;
            this.Cat_PaymentTermsId = c.Cat_PaymentTermsId_FK;
            this.PaymentTerm = c.PaymentTerms == null ? "" : string.Format("{0} | {1}", c.PaymentTerms.Code, c.PaymentTerms.Name);
            this.Cat_CurrencyId = c.Cat_CurrencyId_FK;
            this.Currency = c.Currency == null ? "" : string.Format("{0} | {1}", c.Currency.Code, c.Currency.Name);
            this.Cat_CountryId = c.City?.State?.Cat_CountryId_FK;
            this.Cat_StateId = c.City?.Cat_StateId_FK;
            this.Cat_CityId = c.Cat_CityId_FK;
            this.City = c.City?.Name;
            this.State = c.City?.State?.Name;
            this.Country = c.City?.State?.Country?.Name;
            this.Colony = c.Colony;
            this.Street = c.Street;
            this.OutdoorNumber = c.OutdoorNumber;
            this.InteriorNumber = c.InteriorNumber;
            this.ReferenceStreet = c.ReferenceStreet;
            this.PostalCode = c.PostalCode;
            this.PhoneNumber = c.PhoneNumber;
            this.FullAddres = c.FullAddres;
            this.Active = c.Active;
            this.Email = c.Email;
            this.Contact_Name = c.Contact_Name;
            this.Foreign = c.Foreign;
            this.Cat_SAT_WayToPayId = c.Cat_SAT_WayToPayId_FK;
            this.SAT_WayToPay = string.Format("{0} | {1}", c.SAT_WayToPay?.Code, c.SAT_WayToPay?.Name);
            this.Cat_SAT_PaymentMethodId = c.Cat_SAT_PaymentMethodId_FK;
            this.PaymentMethod = string.Format("{0} | {1}", c.SAT_PaymentMethod?.Code, c.SAT_PaymentMethod?.Name);
            this.Cat_SAT_UseCFDIId = c.Cat_SAT_UseCFDIId_FK;
            this.Admin_UserManagerId = c.Admin_UserManagerId_FK;
            this.Cat_IncotermId = c.Cat_IncotermId_FK;
            this.RFC = c.RFC;
            this.ReportES_IN = c.ReportES_IN;
            this.SAT_UseCDI = c.SAT_UseCFDI != null ? string.Format("{0} | {1}", c.SAT_UseCFDI?.Code, c.SAT_UseCFDI?.Description) : "";
            this.Suspended = c.Suspended;
            this.SuspendedOVRequerid = c.SuspendedOVRequerid;
            this.CXC_Expired = c.CXC_Expired;
            this.AccountId = c.Cat_AccountId_FK;
            this.Factoring = c.Factoring;
            this.Seller = c.User?.FullName;
            this.ExternalEmailSend = c.ExternalEmailSend;
            this.CreateAt = c.Created_Date;
            this.SAT_TaxRegimeId = c.SAT_TaxRegime_FK;
            this.Sat_TaxRegime = (c.SAT_TaxRegime == null ? "" : string.Format("{0} | {1}", c.SAT_TaxRegime.Code, c.SAT_TaxRegime.Name));
            this.Region = c.Region == null ? "" : c.Region.Name;
            this.CustomerType = c.CustomerType == null ? "" : c.CustomerType.Name;
            this.Cat_RegionId = c.Cat_RegionId_FK;
            this.ProviderCode = c.ProviderCode;
            this.AccountingAccount = c.Account==null?"": string.Format("{0}-{1}-{2}-{3} | {4}", c.Account.Position1, c.Account.Position2, c.Account.Position3, c.Account.Position4, c.Account.Description);

                

            if (c.CustomerBillTo != null)
                this.CustomerBillTo = new CustomerBillToVM(c.CustomerBillTo);

            List<CustomerShipToVM> shiptolst = new List<CustomerShipToVM>();

            if (c.CustomerShipTo != null)
            {
                foreach (var item in c.CustomerShipTo.Where(a=>a.ExternalConnection==null))
                    shiptolst.Add(new CustomerShipToVM(item));
                this.CustomerShipTo = shiptolst;
            }

            this.CreditLimit = c.CreditLimit;
            if (this.CreditLimit)
            {

                this.InsuranceCompanyCredit = c.InsuranceCompanyCredit ?? 0.00m;
                this.ExtraCredit = c.ExtraCredit ?? 0.00m;

                this.CreditLimitValue = decimal.Round(c.CreditLimitValue, 2);

                // this.CreditUsed = c.CreditUsed;
                //this.CreditUsed=c.Sale.Add
                decimal? TotalSales = 0;
                if (c.Sale != null)
                {
                    TotalSales = c.Sale.Where(a => a.SA_StatusId_FK == 2).Sum(b => b.SaleItem.Sum(x => (x.UnitPrice * x.Quantity) * x.Sale.ExchangeRate));
                    //Pickings no Facturados
                    TotalSales += c.Sale.Where(a => a.SA_StatusId_FK != 7 &&  a.PickingList != null && a.PickingList.Any(d => d.Invoiced != true && d.SA_StatusId_FK != 130)).ToList().Sum(a => a.PickingList.Sum(b => b.PickingListItem.Sum(e => e.AssortedQuantity * e.SaleItem.UnitPrice) * b.Sale.ExchangeRate)); ;

                    this.TotalSAles = TotalSales;
                }

                if (c.CFDI_Invoice != null)
                {

                    this.TotalInvoiced = c.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 2 || a.InvoiceStatusId_FK == 6)).Sum(a => a.ToPay * a.ExchangeRate);

                }

                this.CreditUsed = decimal.Round((TotalSales + this.TotalInvoiced).Value, 2);

                //this.CreditAvailable = decimal.Round(CreditLimit ? (CreditLimitValue - CreditUsed) : 0, 2);

                //this.CreditExceded = (this.TotalInvoiced.Value > this.CreditLimitValue);
                this.CreditUsedDB = c.CreditUsed;
                this.CreditAvailable = (this.CreditLimitValue -this. CreditUsedDB);
                this.CreditExceded = this.CreditAvailable < this.CreditUsedDB;

            }

            this.CustomerTypeId = c.Cat_CustomerTypeId_FK;
            this.CustomerTypeName = c.CustomerType != null ? string.Format("{0} | {1}", c.CustomerType.Code, c.CustomerType.Name) : "";
            this.AccountUSD_Id = c.Cat_AccountUSD_Id_FK;
            this.PDFInvoiceTaxDetail =c. PDFInvoiceTaxDetail;

            this.AutomaticInvoice = c.Company.CompanySystemAlteration.AutomaticInvoice && c.AutomaticInvoice;
            this.SuspendedBilling = c.SuspendedBilling;


            this.UltimateDateIssued = c.CFDI_Invoice.Count==0?"": c.CFDI_Invoice
            .Where(x => x.Cat_TypeInvoiceId_FK == 1)
            .Select(x => x.Created_Date)
            .OrderByDescending(date => date)
            .FirstOrDefault().ToString("yyyy-MM-dd") ;

            this.HideInPOS = c.HideInPOS;
            this.BranchProspect = c.WarehouseProspect?.Name;
            this.UserCreated = c.UserCreated?.Name;

            this.PhoneNumberAccounting = c.PhoneNumberAccounting;
            this.Contact_NameAccounting = c.Contact_NameAccounting;
            this.EmailAccounting = c.EmailAccounting;
            this.PhoneNumberLogistics = c.PhoneNumberLogistics;
            this.Contact_NameLogistics = c.Contact_NameLogistics;
            this.EmailLogistics = c.EmailLogistics;
            this.IsGeneric = c.IsGeneric;

        }

        public CustomerVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CustomerVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Admin_UserManagerId)] = Resource.UserInCharge,
                [MemberInfoGetting.GetMemberName(() => this.Cat_PaymentTermsId)] = Resource.CreditDays,
                [MemberInfoGetting.GetMemberName(() => this.Cat_SAT_PaymentMethodId)] = Resource.PaymentMethod,
                [MemberInfoGetting.GetMemberName(() => this.Cat_SAT_WayToPayId)] = Resource.WayToPay,
                [MemberInfoGetting.GetMemberName(() => this.Cat_SAT_UseCFDIId)] = Resource.UseOfCFDI,
                [MemberInfoGetting.GetMemberName(() => this.Cat_CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.Cat_IncotermId)] = Resource.Incoterm,
                [MemberInfoGetting.GetMemberName(() => this.ReportES_IN)] = Resource.InvoiceFormat,
                [MemberInfoGetting.GetMemberName(() => this.Suspended)] = Resource.Suspended, 
                [MemberInfoGetting.GetMemberName(() => this.Cat_CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.Cat_StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.Cat_CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.PostalCode)] = Resource.ZipCode,
                [MemberInfoGetting.GetMemberName(() => this.Email)] = Resource.Email,
                [MemberInfoGetting.GetMemberName(() => this.Contact_Name)] = Resource.Contact_Name,
                [MemberInfoGetting.GetMemberName(() => this.RFC)] = Resource.RFC,
                [MemberInfoGetting.GetMemberName(() => this.CreditLimit)] = Resource.CreditLimit,
                [MemberInfoGetting.GetMemberName(() => this.CreditLimitValue)] = Resource.Value +" "+Resource.CreditLimit,

                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.LegalName)] = Resource.LegalName,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.Cat_CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.Cat_StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.Cat_CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.PostalCode)] = Resource.ZipCode,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.CustomerBillTo.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.Sat_TaxRegime)] = Resource.TaxRegime,
                [MemberInfoGetting.GetMemberName(() => this.AutomaticInvoice)] = Resource.AutomaticInvoice,



            };

            return Dic;
        }
    }
}