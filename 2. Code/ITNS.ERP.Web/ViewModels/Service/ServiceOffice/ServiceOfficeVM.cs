using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.Validations.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Service
{
    public class ServiceOfficeVM : IValidatableObject
    
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int? Index { get; set; }//For initial charge in Import controller
        public bool ItsABreathalyzererty { get; set; }//only for office catalog

        public ServiceOfficeVM() { }
        public ServiceOfficeVM(Model.ServiceOffice t) 
        {
            this.Id = t.Id;
            this.Code = t.Code;
            this.Name = t.Name;
            this.Description = t.Description;
            this.Active = t.Active;
            this.ItsABreathalyzererty = t.ItsABreathalyzererty;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ServiceOfficeVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active,
                [MemberInfoGetting.GetMemberName(() => this.Description)] = Resource.Description
            };

            return Dic;
        }
    }
}