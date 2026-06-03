using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PolicyProcessTypeVM : IValidatableObject
    {

        public int Id { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public int? ChargeAccount { get; set; }
        public int? SubscriptionAccount { get; set; }

        public string Templates { get; set; }
        public List<string> aTemplates { get; set; }

        public int? Index { get; set; }//Used in import controller

        public PolicyProcessTypeVM(PolicyProcessType m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Description = m.Description;
            this.ChargeAccount = m.ChargeAccount;
            this.SubscriptionAccount = m.SubscriptionAccount;

        }

        public PolicyProcessTypeVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PolicyProcessTypeVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetValueNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Description)] = Resource.Description,
                [MemberInfoGetting.GetMemberName(() => this.ChargeAccount)] = Resource.ManualPolicyGeneration,
                [MemberInfoGetting.GetMemberName(() => this.SubscriptionAccount)] = Resource.GenerateWinLosses
            };

            return Dic;
        }
    }
}