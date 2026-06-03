using ITNS.ERP.Localization;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class BrandVM: IValidatableObject
    {
        public int? Index { get; set; }//using init charge
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int? BuyerId { get; set; }
        public string Buyer { get; set; }

        public BrandVM(Model.Brand b) {

            this.Id = b.Id;
            this.Code = b.Code;
            this.Name = b.Name;
            this.Description = b.Description;
            this.Active = b.Active;
            this.BuyerId = b.BuyerId_FK;
            this.Buyer = (b.Buyers == null ? "" : string.Format("{0} || {1}", b.Buyers.Code, b.Buyers.Name));
        }
        
        public BrandVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new BrandVMValidator();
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