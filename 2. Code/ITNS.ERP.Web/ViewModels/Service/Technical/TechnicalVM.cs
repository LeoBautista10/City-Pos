using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels
{
    public class TechnicalVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? userId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int? ServiceOfficeId { get; set; }
        public string NameOffice { get; set; }
        public TechnicalVM() { }
        public TechnicalVM(Model.Technical t)
        {
            this.Id = t.Id;
            this.userId = t.UserId_Fk;
            this.Name = string.Format("{0} {1}", t.User.Name, t.User.LastName) ;
            this.Email = t.User.Email;
            this.NameOffice = t.ServiceOffice.Name;
            this.ServiceOfficeId = t.ServieOfficeId_FK;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TechnicalVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.userId)] = Resource.User,
                [MemberInfoGetting.GetMemberName(() => this.NameOffice)] = Resource.Office,
            };

            return Dic;
        }
    }
}