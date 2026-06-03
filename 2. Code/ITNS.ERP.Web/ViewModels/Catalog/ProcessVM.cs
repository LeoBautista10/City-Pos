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
    public class ProcessVM : IValidatableObject
    {

        public int Id { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }

        public int? Index { get; set; }

        public ProcessVM(Process m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Description = m.Description;
            this.Active = m.Active;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
        }

        public ProcessVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ProcessVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Description,
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Active
            };

            return Dic;
        }
    }
}