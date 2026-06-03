using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.SampleApplication;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_ProcessVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Process { get; set; }
        public string Machine { get; set; }
        public string OptionalMachine { get; set; }
        public decimal? TimeConsumed { get; set; }
        public string Observation { get; set; }

        ///anp
        public int? Order { get; set; }
        public string Location { get; set; }
        public int MachineId { get; set; }

        public Sam_ProcessVM(SampleApplicationProcess sap)
        {
            this.Id = sap.Id;
            this.Process = string.Format("{0}|{1}", sap.Machine.Process.Code, sap.Machine.Process.Name);
            this.Machine = string.Format("{0}|{1}", sap.Machine.Code, sap.Machine.Name);

            if (sap.OptionalMachineId_FK != null)
                this.OptionalMachine = string.Format("{0}|{1}", sap.OptionalMachine.Code, sap.OptionalMachine.Name);
            else
                this.OptionalMachine = "N/A";

            this.TimeConsumed = sap.TimeConsumed;
            this.Observation = sap.Observation;
            this.Order = sap.Order;
            this.Location = sap.Machine.Location.Name;
            this.MachineId = sap.MachineId_FK;
            
        }

        public Sam_ProcessVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ProcessVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}