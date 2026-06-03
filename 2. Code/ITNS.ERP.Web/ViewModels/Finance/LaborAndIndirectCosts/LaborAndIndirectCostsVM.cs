using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Finance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class LaborAndIndirectCostsVM : IValidatableObject
    {

        public int Cat_MachineId_FK { get; set; }
        public decimal MachineHourCost { get; set; }
        public decimal ManHourCost { get; set; }


        public LaborAndIndirectCostsVM(LaborAndIndirectCosts m)
        {
            this.Cat_MachineId_FK = m.Cat_MachineId_FK;
            this.MachineHourCost = m.MachineHourCost;
            this.ManHourCost = m.ManHourCost;

        }

        public LaborAndIndirectCostsVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new LaborAndIndirectCostsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}