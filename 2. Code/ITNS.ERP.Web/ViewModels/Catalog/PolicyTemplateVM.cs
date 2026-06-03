using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class PolicyTemplateVM : IValidatableObject
    {

        public int Id { get; set; }
        public int Cat_CompanyId_FK { get; set; }

        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Ammount { get; set; }
        public bool IsRecurrent { get; set; }
        public int PaymentApplicationDay { get; set; }


        public List<PolicyItemTemplateVM> PolicyItems { get; set; }


        public PolicyTemplateVM(PolicyTemplate m)
        {
            this.Id = m.Id;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Ammount = m.Ammount;
            this.IsRecurrent = m.IsRecurrent;
            this.PaymentApplicationDay = m.PaymentApplicationDay;

            List<PolicyItemTemplateVM> PolicyItems = new List<PolicyItemTemplateVM>();

            if (m.PolicyItemTemplate != null)
            {
                foreach (var item in m.PolicyItemTemplate)
                {
                    PolicyItems.Add(new PolicyItemTemplateVM(item));
                }
            }
            this.PolicyItems = PolicyItems;
        }

        public PolicyTemplateVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PolicyTemplateVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}