using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class SubGroupVM: GenericCatalogVM, IValidatableObject
    {
       
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? AccountId { get; set; }
        public int? AccountExId { get; set; }
        public string Account { get; set; }
        public string AccountEx { get; set; }

        public bool Auditoria { get; set; }
        public bool Result { get; set; }
        public bool PreInventory { get; set; }
        public int? Cat_SysGroupDaysId { get; set; }
 
        public string DayName { get; set; }
        public SubGroupVM(Model.SubGroup s)
        {
            this.Id = s.Id;
            this.Code = s.Code;
            this.Name = s.Name;
            this.Active = s.Active;
            this.Description = s.Description;
            this.GroupId = s.Cat_GroupId_FK;
            this.Group = string.Format("{0} | {1}", s.Group.Code, s.Group.Name);
            this.AccountId = s.Cat_AccountId_FK;
            this.Account =s.Account==null?"": string.Format("{0}-{1}-{2} | {3}", s.Account.Position1, s.Account.Position2, s.Account.Position3, s.Account.Description);
            this.Auditoria = s.Auditoria;
            this.Result = s.Result;
            this.PreInventory = s.PreInventory;
            this.Cat_SysGroupDaysId = s.Cat_SysGroupDaysId_FK;
            this.DayName = s.GroupDays?.Name;
            this.AccountExId = s.Cat_AccountExId_FK;
            this.AccountEx = s.AccountEx == null ? "" : string.Format("{0}-{1}-{2} | {3}", s.AccountEx.Position1, s.AccountEx.Position2, s.AccountEx.Position3, s.AccountEx.Description);
        }

        public SubGroupVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new SubGroupVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}