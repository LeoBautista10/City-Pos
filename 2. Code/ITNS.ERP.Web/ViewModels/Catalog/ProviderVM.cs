using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ITNS.ERP.Localization;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ProviderVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public bool CodeAutogenerate { get; set; }
        public string Name { get; set; }
        public string RFC { get; set; }
        public string LegalName { get; set; }
        public int? PaymentTermId { get; set; }
        public string PaymentTerm { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? AccountId { get; set; }
        public int? AccountUSDId { get; set; }
        public string Account { get; set; }
        public int? CityId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }
        public bool Active { get; set; }
        public string FullAddres { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? UserInChargeId { get; set; }
        public bool Foreign { get; set; }
        public bool ProviderForInvoice { get; set; }
        public int? CompanyId { get; set; }
        public bool ProviderIssuesInvoices { get; set; }
        public bool Indirect { get; set; }
        public bool Retention { get; set; }
        public bool Factoring { get; set; }
        public IEnumerable<int> GroupIds { get; set; }
        public string Groups { get; set; }
        public int? AccountAAId { get; set; }
        public int? AccountPedId { get; set; }
        public int? Account_ExpenseId { get; set; }
        public string Account_Expense { get; set; }
        public bool CustomsBroker { get; set; }
        public IEnumerable<int> LogisticIds { get; set; }

        public string Shipto_Name_Address { get;set; }
        public int? Shipto_CountryId { get; set; }
        public int? Shipto_StateId { get; set; }
        public int? Shipto_Cat_CityId { get; set; }
        public string Shipto_Street { get; set; }
        public string Shipto_OutdoorNumber { get; set; }
        public string Shipto_InteriorNumber { get; set; }
        public string Shipto_ReferenceStreet { get; set; }
        public string Shipto_Colony { get; set; }
        public int? Shipto_PostalCode { get; set; }
        public string Shipto_PhoneNumber { get; set; }
        public int? Index { get; set; }
        public int? AccountEURId { get; set; }
        public bool ExternalEmailSend { get; set; }
        public string AccountToPaid_USD { get; set; }
        public string AccountToPaid_EUR { get; set; }
        public string AccountToPaid_MXN { get; set; }
        public string Logistic { get; set; }

        public int? AccountANTId { get; set; }
        public int? AccountWARId { get; set; }
        public bool IsAnInvoiceProvider { get; set; }
        public bool IssueInvoices { get; set; }
        public int? AccountANTEURId { get; set; }
        public int? AccountANTUSDId { get; set; }
        public int? AccountWARUSDId { get; set; }
        public int? AccountWAREURId { get; set; }
        public string EmailNotification { get; set; }
        public bool RelationToSpecificItems { get; set; }
        public bool Carrier { get; set; }
        public bool InterCarrier { get; set; }
        public bool BlackList { get; set; }
        public bool NoLimitCXP { get; set; }
        public string Created_Date { get; set; }
        public int? SAT_TaxRegimeId { get; set; }
        public string JsonExpenseAccount { get; set; }
        public bool ReciveFrom { get; set; }
        public List<int> BrandsId { get; set; }
        public List<ProviderItemsVM> Lst_items { get; set; }
        public List<ProviderReciveFromVM> List_ProviderReciveFromVM { get; set; }

        public string PhoneNumberAccounting { get; set; }
        public string Contact_NameAccounting { get; set; }
        public string EmailAccounting { get; set; }
        public string PhoneNumberLogistics { get; set; }
        public string Contact_NameLogistics { get; set; }
        public string EmailLogistics { get; set; }

        public ProviderVM(Provider p)
        {
            this.SAT_TaxRegimeId = p.SAT_TaxRegime_FK;
            this.Created_Date = p.Created_Date.ToShortDateString();
            this.EmailNotification = p.EmailNotification;
            this.Id = p.Id;
            this.Code = p.Code;
            this.Name = p.Name;
            this.RFC = p.RFC;
            this.LegalName = p.LegalName;
            this.PaymentTermId = p.Cat_PaymentTermId_FK;
            this.PaymentTerm = p.PaymentTerms.Name;
            this.AccountId = p.Cat_AccountId_FK;
            this.AccountUSDId = p.Cat_AccountUSDId_FK;
            this.Account = string.Format("{0}-{1}-{2}-{3} | {4}"
                ,p.Account.Position1
                ,p.Account.Position2
                ,p.Account.Position3
                ,p.Account.Position4
                ,p.Account.Description
                );
            this.Account_Expense = p.Account_Expense==null?"": string.Format("{0}-{1}-{2}-{3} | {4}"
              , p.Account_Expense.Position1
              , p.Account_Expense.Position2
              , p.Account_Expense.Position3
              , p.Account_Expense.Position4
              , p.Account_Expense.Description
              );
            this.CityId = p.Cat_CityId_FK;
            this.Street = p.Street;
            this.OutdoorNumber = p.OutdoorNumber;
            this.InteriorNumber = p.InteriorNumber;
            this.ReferenceStreet = p.ReferenceStreet;
            this.Colony = p.Colony;
            this.PostalCode = p.PostalCode;
            this.PhoneNumber = p.PhoneNumber;
            this.Contact = p.Contact_Name;
            this.Email = p.Email;
            this.Active = p.Active;
            this.FullAddres = p.FullAddres;
            this.CountryId = p.City.State.Cat_CountryId_FK;
            this.StateId = p.City.Cat_StateId_FK;
            this.CurrencyId = p.Cat_CurrencyId_FK;
            this.Currency = p.Currency.Name;
            this.UserInChargeId = p.Admin_UserManagerId_FK;
            this.Foreign = p.Foreign;
            this.ProviderForInvoice = p.ProviderForInvoice;
            this.ProviderIssuesInvoices = p.ProviderIssuesInvoices;
            this.Indirect = p.Indirect;
            this.Retention = p.Retention;
            this.NoLimitCXP = p.NoLimitCXP;
            ICollection<int> GroupIds = new List<int>();
            if (p.ProviderGroup != null)
                if (p.ProviderGroup.Count > 0)
                    foreach (var item in p.ProviderGroup)
                    {
                        Groups += " | " + item.Group.Name;
                        GroupIds.Add(item.Cat_GroupId_FK);
                    }
            this.GroupIds = GroupIds;

            ICollection<int> LogisticIds = new List<int>();
            if (p.ProviderLogistic != null)
                if (p.ProviderLogistic.Count > 0)
                    foreach (var item in p.ProviderLogistic)
                    {
                        Logistic += " | " + item.TypeLogistic.Name;
                        LogisticIds.Add(item.Cat_TypeLogisticId_FK);
                    }
            this.LogisticIds = LogisticIds;

            this.AccountAAId = p.Cat_Account_AA_Id_FK;
            this.AccountPedId = p.Cat_Account_Ped_Id_FK;
            this.Account_ExpenseId = p.Cat_Account_Expense_Id_FK;
            this.Factoring = p.Factoring;
            this.CustomsBroker = p.CustomsBroker;
            this.AccountEURId = p.Cat_Account_EURId_FK;
            this.ExternalEmailSend = p.ExternalEmailSend;
            this.AccountANTEURId = p.Cat_AccountANTEURId_FK;
            this.AccountANTUSDId = p.Cat_AccountANTUSAId_FK;
            this.AccountWAREURId = p.Cat_AccountWAREURId_FK;
            this.AccountWARUSDId = p.Cat_AccountWARUSAId_FK;

            if (p.CustomsBroker)
            {
                this.Shipto_Name_Address = p.Shipto_Name_Address;
                this.Shipto_Cat_CityId = p.Shipto_Cat_CityId_FK;
                this.Shipto_StateId = p.Shipto_City == null ? 0 : p.Shipto_City.Cat_StateId_FK;
                this.Shipto_CountryId=p.Shipto_City==null?0: p.Shipto_City.State.Cat_CountryId_FK;
                this.Shipto_Street = p.Shipto_Street;
                this.Shipto_OutdoorNumber = p.Shipto_OutdoorNumber;
                this.Shipto_InteriorNumber = p.Shipto_InteriorNumber;
                this.Shipto_Colony = p.Shipto_Colony;
                this.Shipto_PostalCode = p.Shipto_PostalCode;
                this.Shipto_ReferenceStreet = p.Shipto_ReferenceStreet;
                this.Shipto_PhoneNumber = p.Shipto_PhoneNumber;

            }

            this.AccountToPaid_EUR = p.AccountToPaid_EUR;
            this.AccountToPaid_MXN = p.AccountToPaid_MXN;
            this.AccountToPaid_USD = p.AccountToPaid_USD;
            this.AccountANTId = p.Cat_AccountANTId_FK;
            this.AccountWARId = p.Cat_AccountWARId_FK;

            this.IsAnInvoiceProvider = p.IsAnInvoiceProvider;
            this.IssueInvoices = p.IssueInvoices;
            this.RelationToSpecificItems = p.RelationToSpecificItems;
            this.Carrier = p.Carrier;
            this.InterCarrier = p.InterCarrier;
            this.BlackList = p.BlackList;
            List<ProviderItemsVM> LstTemp = new List<ProviderItemsVM>();
            if (p.ProviderItems != null)
            {
                foreach (var item in p.ProviderItems)
                    LstTemp.Add(new ProviderItemsVM(item));

                
            }

            List<ProviderReciveFromVM> ListProviderReciveFrom = new List<ProviderReciveFromVM>();
            p.ProviderReciveFrom.Where(x=>x.Active).ToList().ForEach(file => ListProviderReciveFrom.Add(new ProviderReciveFromVM(file)));
            this.List_ProviderReciveFromVM = ListProviderReciveFrom;

            this.ReciveFrom = p.ReciveFrom;



            this.PhoneNumberAccounting = p.PhoneNumberAccounting;
            this.Contact_NameAccounting = p.Contact_NameAccounting;
            this.EmailAccounting = p.EmailAccounting;
            this.PhoneNumberLogistics = p.PhoneNumberLogistics;
            this.Contact_NameLogistics = p.Contact_NameLogistics;
            this.EmailLogistics = p.EmailLogistics;

    }
        public ProviderVM() {
            this.IssueInvoices = true;
            this.Active = true;
        }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ProviderVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetDataUtility()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.RFC)] = Resource.RFC,
                [MemberInfoGetting.GetMemberName(() => this.LegalName)] = Resource.LegalName,
                [MemberInfoGetting.GetMemberName(() => this.PaymentTermId)] = Resource.PaymentTerm,
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.UserInChargeId)] = Resource.UserInCharge,
                [MemberInfoGetting.GetMemberName(() => this.GroupIds)] = Resource.Group,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active,
                [MemberInfoGetting.GetMemberName(() => this.Foreign)] = Resource.Foreign,
                [MemberInfoGetting.GetMemberName(() => this.Indirect)] = Resource.Indirect,
                [MemberInfoGetting.GetMemberName(() => this.Retention)] = Resource.Retention,
                [MemberInfoGetting.GetMemberName(() => this.Factoring)] = Resource.Factoring,
                [MemberInfoGetting.GetMemberName(() => this.AccountId)] = Resource.AccountingAccount,
                [MemberInfoGetting.GetMemberName(() => this.CustomsBroker)] = Resource.CustomAgent,
                [MemberInfoGetting.GetMemberName(() => this.AccountAAId)] = Resource.Account + " " + Resource.CustomAgent,
                [MemberInfoGetting.GetMemberName(() => this.AccountPedId)] = Resource.Account + " " + Resource.Pediment,
                [MemberInfoGetting.GetMemberName(() => this.Shipto_Name_Address)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.Name),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_CountryId)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.Country),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_StateId)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.State),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_Cat_CityId)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.City),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_Street)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.Street),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_OutdoorNumber)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.OutdoorNumber),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_InteriorNumber)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.InteriorNumber),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_ReferenceStreet)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.ReferenceStreet),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_Colony)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.Colony),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_PostalCode)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.ZipCode),
                [MemberInfoGetting.GetMemberName(() => this.Shipto_PhoneNumber)] = string.Format("{0}: {1}", Resource.ShipTo, Resource.Phone),
                [MemberInfoGetting.GetMemberName(() => this.CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.PostalCode)] = Resource.ZipCode,
                [MemberInfoGetting.GetMemberName(() => this.PhoneNumber)] = Resource.Phone,
                [MemberInfoGetting.GetMemberName(() => this.Contact)] = Resource.Contactinformation,
                [MemberInfoGetting.GetMemberName(() => this.Email)] = Resource.Email,
                [MemberInfoGetting.GetMemberName(() => this.AccountToPaid_MXN)] = Resource.AccountForPayment + " MXN",
                [MemberInfoGetting.GetMemberName(() => this.AccountToPaid_USD)] = Resource.AccountForPayment + " USD",
                [MemberInfoGetting.GetMemberName(() => this.AccountToPaid_EUR)] = Resource.AccountForPayment + " EUR"
            };
            return Dic;
        }
    }


    public class ProviderExpenseAccountVM
    {
        public ProviderExpenseAccountVM() { }

        public int id { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public string Account { get; set; }
        public ProviderExpenseAccountVM(ProviderAccountExpense PE)
        {
            this.id = PE.Id;
            this.Cat_AccountId_FK = PE.Cat_AccountId_FK;
            this.Account = string.Format("{0}-{1}-{2}-{3} | {4}", PE.Account.Position1, PE.Account.Position2, PE.Account.Position3, PE.Account.Position4, PE.Account.Description);
        }
    }
}