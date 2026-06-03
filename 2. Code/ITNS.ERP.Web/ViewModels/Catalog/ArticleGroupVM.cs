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
    public class ArticleGroupVM: IValidatableObject
    {
        public int? Index { get; set; }
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool SuggestPriceOnRequest { get; set; }
        public bool Auditoria { get; set; }
        public bool Result { get; set; }

        public bool PreInventory { get; set; }
        public int? Cat_SysGroupDaysId { get; set; }
        public string DayName { get; set; }

        public ArticleGroupVM(Model.Group g) {
            this.Id = g.Id;
            this.Code = g.Code;
            this.Name = g.Name;
            this.Description = g.Description;
            this.Active = g.Active;
            this.SuggestPriceOnRequest = g.SuggestPriceOnRequest;
            this.Auditoria = g.Auditoria;
            this.Result = g.Result;
            this.PreInventory = g.PreInventory;
            this.Cat_SysGroupDaysId = g.Cat_SysGroupDaysId_FK;
            this.DayName = g.GroupDays?.Name;
        }
        public ArticleGroupVM() {

            this.SuggestPriceOnRequest = false;

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ArticleGroupVMValidator();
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