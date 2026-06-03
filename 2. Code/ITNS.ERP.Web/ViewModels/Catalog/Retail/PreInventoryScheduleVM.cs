using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.POS
{
    public class PreInventoryScheduleVM : IValidatableObject
    {
        public int? Id { get; set; }
        public DayOfWeek? Day { get; set; }
        public string DayString { get; set; }
        public int? Cat_GroupId { get; set; }
        public string GroupName { get; set; }
        public bool Active { get; set; }
        public string UserCreated  { get; set; }
        public List<int> IdsGroup2 { get; set; }
        public List<PreInventoryScheduleGroup2VM> ListGroup2 { get; set; }
        public PreInventoryScheduleVM() { }
        public PreInventoryScheduleVM(PreInventorySchedule PIS) 
        {
            this.Id = PIS.Id;
            this.Day = PIS.Day;
            this.DayString= GetDayOfWeekName(PIS.Day);
            this.GroupName = PIS.Group.Name;
            this.Cat_GroupId = PIS.Cat_GroupId_Fk;

            List<PreInventoryScheduleGroup2VM> LstG2 = new List<PreInventoryScheduleGroup2VM>();
            PIS.PreInventoryScheduleGroup2.ToList().ForEach(Group2 => LstG2.Add(new PreInventoryScheduleGroup2VM(Group2)));
            this.ListGroup2 = LstG2;

            
           

            List<int> SubGroupIds = new List<int>();
            if (PIS.PreInventoryScheduleGroup2 != null)
                foreach (var item in PIS.PreInventoryScheduleGroup2)
                    SubGroupIds.Add(item.Cat_SubGroupId_Fk);
            this.IdsGroup2 = SubGroupIds;



            this.Active = PIS.Active;
            this.UserCreated = PIS.User.FullName;
        }


        private string GetDayOfWeekName(DayOfWeek dayOfWeek)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(dayOfWeek);
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new PreInventoryScheduleVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })
                                                          );
        }

    }
}