using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;
using ITNS.ERP.Web.Validations.Bank;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System;

namespace ITNS.ERP.Web.ViewModels.Bank
{
    public class BankVM : IValidatableObject
    {
        public BankVM()
        {
            this.BankTransaction = new List<BankTransactionVM>();
        }

        public int? Id { get; set; }
        public string Code { get; set; }//Folio unique
        public bool AutogenerateCode { get; set; }
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public string ClientCode { get; set; }

        public string Bank_Key { get; set; }
        public string Bank_Name { get; set; }

        public string BankBranch_Number { get; set; }
        public string BankBranch_Name { get; set; }
        public string Bank_RFC { get; set; }

        public decimal? Balance { get; set; }
        public bool Active { get; set; } = true;
        public bool Is_bridge { get; set; } = false;
        public bool Is_layout { get; set; } = false;

        public int? CurrencyId { get; set; }
        public int? AccountId { get; set; }
        public string Account { get; set; }
        public string CurrencyName { get; set; }
        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public bool Is_PettyCash { get; set; } = false;
        public int Orderby { get; set; }
        public decimal? InitialBalance { get; set; }
        public DateTime? IB_Date { get; set; }

        public List<BankTransactionVM> BankTransaction { get; set; }
        public PettyCashVM PettyCashVM { get; set; }

        #region Address
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }


        #endregion

        public int? Index { get; set; }//Initial charge in import controller

        public BankVM(Model.Bank b)
        {
            this.InitialBalance = b.InitialBalance;
            this.IB_Date = b.IB_Date;

            this.Id = b.Id;
            this.AutogenerateCode = b.Company.CompanySystemAlteration.AutogenerateFolio_Banks;
            this.Code = b.Code;
            this.Name = b.Name;
            this.AccountNumber = b.AccountNumber;
            this.ClientCode = b.ClientCode;
            this.Bank_Key = b.Bank_Key;
            this.Bank_Name = b.Bank_Name;
            this.BankBranch_Number = b.BankBranch_Number;
            this.BankBranch_Name = b.BankBranch_Name;
            this.Balance = b.Balance;
            this.CurrencyId = b.Cat_CurrencyId_FK;
            this.AccountId = b.Cat_AccountId_FK;
            this.Bank_RFC = b.Bank_RFC;
            this.Is_layout = b.Is_layout;
            this.Account = string.Format("{0}-{1}-{2}-{3} | {4}"
                , b.Account.Position1
                , b.Account.Position2
                , b.Account.Position3
                , b.Account.Position4
                , b.Account.Description
                );
            this.CurrencyName = b.Currency.Name;
            this.CompanyId = b.Cat_CompanyId_FK;
            this.CompanyName = b.Company.Name;
            this.Active = b.Active;
            this.Is_bridge = b.Is_bridge;
            this.Is_PettyCash = b.Is_PettyCash;

            #region Address
            this.CountryId = b.City?.State?.Cat_CountryId_FK;
            this.StateId = b.City?.Cat_StateId_FK;
            this.CityId = b.Cat_CityId_FK;
            this.Street = b.Street;
            this.OutdoorNumber = b.OutdoorNumber;
            this.InteriorNumber = b.InteriorNumber;
            this.ReferenceStreet = b.ReferenceStreet;
            this.Colony = b.Colony;
            this.PostalCode = b.PostalCode;
            this.PhoneNumber = b.PhoneNumber;
            #endregion



            if (this.Is_PettyCash && b.PettyCash != null)
                this.PettyCashVM = new PettyCashVM(b.PettyCash);


            this.Orderby = b.Orderby;
        }


        public BankVM(Model.Bank b, bool Index)
        {

            this.InitialBalance = b.InitialBalance;
            this.IB_Date = b.IB_Date;

            this.Id = b.Id;
            this.Code = b.Code;
            this.Name = b.Name;
            this.AccountNumber = b.AccountNumber;
            this.ClientCode = b.ClientCode;
            this.Bank_Key = b.Bank_Key;
            this.Bank_Name = b.Bank_Name;
            this.BankBranch_Number = b.BankBranch_Number;
            this.BankBranch_Name = b.BankBranch_Name;
            this.Bank_RFC = b.Bank_RFC;

            this.Active = b.Active;
            this.Is_bridge = b.Is_bridge;
            this.Is_PettyCash = b.Is_PettyCash;

            if (this.Is_PettyCash && b.PettyCash != null)
                this.PettyCashVM = new PettyCashVM(b.PettyCash, true);


            this.Orderby = b.Orderby;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new BankVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.AccountNumber)] = Resource.AccountNumber,
                [MemberInfoGetting.GetMemberName(() => this.ClientCode)] = Resource.CustomerCode,
                [MemberInfoGetting.GetMemberName(() => this.Bank_Key)] = "Clabe",
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.AccountId)] = Resource.Account,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active,
                [MemberInfoGetting.GetMemberName(() => this.Is_bridge)] = Resource.Is_bridge,
                [MemberInfoGetting.GetMemberName(() => this.Bank_RFC)] = Resource.RFC,
                [MemberInfoGetting.GetMemberName(() => this.Is_layout)] = Resource.Layout,
                [MemberInfoGetting.GetMemberName(() => this.Bank_Name)] = Resource.Bank,
                [MemberInfoGetting.GetMemberName(() => this.BankBranch_Name)] = Resource.BranchOffice,
                [MemberInfoGetting.GetMemberName(() => this.BankBranch_Number)] = Resource.Number + " " + Resource.BranchOffice,
                [MemberInfoGetting.GetMemberName(() => this.CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.PostalCode)] = Resource.ZipCode,
                [MemberInfoGetting.GetMemberName(() => this.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.PhoneNumber)] = Resource.Phone,
                [MemberInfoGetting.GetMemberName(() => this.Is_PettyCash)] = Resource.PettyCash
            };

            return Dic;
        }
    }
}