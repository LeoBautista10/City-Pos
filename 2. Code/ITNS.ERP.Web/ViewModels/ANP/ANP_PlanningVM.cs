using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.RequestQuotations;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_PlanningVM /*: IValidatableObject*/
    {
        public int? Id { get; set; }
        public DateTime DateScheduled { get; set; }
        public string Observation { get; set; }
       
        public List<ANP_Planning_MachinesVM> LstMachines { get; set; }


        public ANP_PlanningVM() { }
        public ANP_PlanningVM(ANP a)
        {
            this.Id = a.ANP_Planning.Select(x => x.Id).FirstOrDefault();
            this.DateScheduled=a.ANP_Planning.Select(x => x.DateScheduled).FirstOrDefault();
            this.Observation = a.ANP_Planning.Select(x => x.Observation).FirstOrDefault();

            //List<ANP_Planning_MachinesVM> ANP_PlanningMachine = new List<ANP_Planning_MachinesVM>();
            //a.ANP_Planning.Select(x => x.ANP_Planning_Machines).ToList().ForEach(mach => ANP_PlanningMachine.Add(new ANP_Planning_MachinesVM(mach)));
            //this.LstMachines = ANP_PlanningMachine;


            List<ANP_Planning_MachinesVM> ANP_PlanningMachine = new List<ANP_Planning_MachinesVM>();
            foreach (var planning in a.ANP_Planning)
            {
                foreach (var machine in planning.ANP_Planning_Machines)
                {
                    ANP_PlanningMachine.Add(new ANP_Planning_MachinesVM(machine));
                }
            }
            this.LstMachines = ANP_PlanningMachine;

         

        }

        //public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        //{
        //    var validator = new ANP_PlanningVMValidator();
        //    var result = validator.Validate(this);
        //    return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        //}


    }
}