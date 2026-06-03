using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class AccountVM : IValidatableObject
    {

        public int Id { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int? Cat_Account_ParentId_FK { get; set; }
        public int? Cat_AccountType_ParentId_FK { get; set; }
        public string Position1 { get; set; }
        public string Position2 { get; set; }
        public string Position3 { get; set; }
        public string Position4 { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public bool Active { get; set; }
        public string Account { get; set; }
        public string AccountTypeDescription { get; set; }
        public int Nature { get; set; }
        public bool Affectable { get; set; }
        public string AgrSat { get; set; }
        public int CtaMayor { get; set; }
        public string AcccountParentDescription { get; set; }
        public int? Index { get; set; }//For CI in import controller
        public decimal? InitialBalance { get; set; }
        public int? ResponsibleUserId { get; set; }
        public int? AccountGroupId { get; set; }
        public string AccountGroup { get; set; }

        public bool CenterCost { get; set; }

        //public virtual ICollection<AccountVM> ChildrenAccount { get; set; }

        public AccountVM(Account m)
        {
            this.CenterCost = m.CenterCost;
            this.Id = m.Id;
            this.Active = m.Active; 
            this.Cat_Account_ParentId_FK = m.Cat_Account_ParentId_FK;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
            this.Description = m.Description;
            this.Position1 = m.Position1;
            this.Position2 = m.Position2;
            this.Position3 = m.Position3;
            this.Position4 = m.Position4;
            this.Account = this.Position1 + "-" + this.Position2 + "-" + this.Position3 + "-" + this.Position4; 
            this.Type = m.Type; 
            this.Affectable = m.Affectable;
            this.AgrSat = m.AgrSat;
            this.Nature = m.Nature;
            this.CtaMayor = m.CtaMayor;
            if (this.Cat_Account_ParentId_FK != null)
                this.AcccountParentDescription = m.ParentAccount.Description;
            this.InitialBalance = m.InitialBalance;
            this.ResponsibleUserId = m.ResponsibleUserId;
            this.AccountGroupId = m.Cat_AccountGroupId_FK;
            this.AccountGroup = m.AccountGroup?.Name;
        }

        public AccountVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new AccountVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Position1)] = Resource.Position + " 1",
                [MemberInfoGetting.GetMemberName(() => this.Position2)] = Resource.Position + " 2",
                [MemberInfoGetting.GetMemberName(() => this.Position3)] = Resource.Position + " 3",
                [MemberInfoGetting.GetMemberName(() => this.Position4)] = Resource.Position + " 4",
                [MemberInfoGetting.GetMemberName(() => this.Account)] = Resource.Account,
                [MemberInfoGetting.GetMemberName(() => this.Description)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Cat_AccountType_ParentId_FK)] = Resource.AccountType,
                [MemberInfoGetting.GetMemberName(() => this.Cat_Account_ParentId_FK)] = Resource.ConcentratorAccount,
                [MemberInfoGetting.GetMemberName(() => this.Nature)] = Resource.AccountNature,
                [MemberInfoGetting.GetMemberName(() => this.AgrSat)] = Resource.SatAggregator,
                [MemberInfoGetting.GetMemberName(() => this.CtaMayor)] = Resource.MajorAccount,
                [MemberInfoGetting.GetMemberName(() => this.Affectable)] = Resource.Affected,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active
            };

            return Dic;
        }
    }
}