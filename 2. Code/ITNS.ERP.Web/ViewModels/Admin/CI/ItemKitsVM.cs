using ITNS.ERP.Localization;
using ITNS.ERP.Web.Validations.Admin.CI;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Admin.CI
{
    public class ItemKitsVM
    {
        public int Index { get; set; }
        public int KitId { get; set; }
        public string KitCode { get; set; }
        public int? ItemId { get; set; }
        public decimal  ItemCost { get; set; }
        public string ItemCode { get; set; }
        public decimal? Quantity { get; set; }

        public ItemKitsVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ItemKitsVMVAlidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetValueName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.KitId)] = Resource.kit,
                [MemberInfoGetting.GetMemberName(() => this.KitCode)] = Resource.kit,
                [MemberInfoGetting.GetMemberName(() => this.ItemId)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.ItemCode)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.Quantity)] = Resource.Quantity,
            };

            return Dic;
        }
    }
}