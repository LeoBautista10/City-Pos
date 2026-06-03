using System;

namespace ITNS.ERP.Model
{
    public class SampleApplicationLog
    {
        public SampleApplicationLog() { }

        public int Id { get; set; }
        public int SampleApplicationId_FK { get; set; }
        public int SampleApplicationStatusId_FK { get; set; }
        public int Hours { get; set; }
        public int? CauseRejectionId_FK { get; set; }
        public string DepartmentReject { get; set; }
        public string Observation { get; set; }
        public string DepartmentReturn { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }

        public virtual SampleApplication SampleApplication { get; set; }
        public virtual SampleApplicationStatus SampleApplicationStatus { get; set; }
        public virtual User UserDetail { get; set; }
        public virtual Reason CauseRejection { get; set; }
    }
}
