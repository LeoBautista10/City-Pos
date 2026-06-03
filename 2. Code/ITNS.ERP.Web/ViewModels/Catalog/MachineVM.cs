using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Localization;
using static ITNS.ERP.Web.Helpers.Utilities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class MachineVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public int Cat_ProcessId_FK { get; set; }
        public int HourDefault { get; set; }
        public int Cat_LocationId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public string Cat_Process_Name { get; set; }
        public decimal MachineHourCost { get; set; }
        public decimal ManHourCost { get; set; }
        public LaborAndIndirectCostsVM LaborAndIndirectCosts { get; set; }
        public int? Index { get; set; }//For initial charge in import controller

        public MachineVM(Machine m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Description = m.Description;
            this.Active = m.Active;
            this.HourDefault = m.HourDefault;
            this.Cat_Process_Name = m.Process.Name;

            this.MachineHourCost = 1;
            this.ManHourCost = 1;

            this.Cat_LocationId_FK = m.Cat_LocationId_FK;
            this.Cat_ProcessId_FK = m.Cat_ProcessId_FK;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;

            if (m.LaborAndIndirectCosts != null)
            {
                this.MachineHourCost = m.LaborAndIndirectCosts.MachineHourCost;
                this.ManHourCost = m.LaborAndIndirectCosts.ManHourCost;
            }
        }

        public MachineVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new MachineVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetValueName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.HourDefault)] = Resource.Hours,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active,
                [MemberInfoGetting.GetMemberName(() => this.Cat_ProcessId_FK)] = Resource.Process,
                [MemberInfoGetting.GetMemberName(() => this.Cat_LocationId_FK)] = Resource.Location
            };

            return Dic;
        }
    }
}