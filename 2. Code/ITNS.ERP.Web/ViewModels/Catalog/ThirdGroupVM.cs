using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ThirdGroupVM : GenericCatalogVM, IValidatableObject
    {
        public int? GroupId { get; set; }
        public int? SubGroupId { get; set; }
        public string SubGroup { get; set; }
        public string Group { get; set; }
        public bool Auditoria { get; set; }
        public bool Result { get; set; }
        public bool PreInventory { get; set; }
        public int? Cat_SysGroupDaysId { get; set; }
        public string DayName { get; set; }
        public ThirdGroupVM(Model.ThirdGroup s)
        {
            this.Id = s.Id;
            this.Code = s.Code;
            this.Name = s.Name;
            this.Active = s.Active;
            this.Description = s.Description;
            this.GroupId = s.SubGroup.Cat_GroupId_FK;
            this.SubGroupId = s.Cat_SubGroupId_FK;
            this.SubGroup = string.Format("{0} | {1}", s.SubGroup.Code, s.SubGroup.Name);
            this.Group = string.Format("{0} | {1}", s.SubGroup.Group.Code, s.SubGroup.Group.Name);
            this.Auditoria = s.Auditoria;
            this.Result = s.Result;
            this.PreInventory = s.PreInventory;
            this.Cat_SysGroupDaysId = s.Cat_SysGroupDaysId_FK;
            this.DayName = s.GroupDays?.Name;
        }

        public ThirdGroupVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ThirdGroupVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}