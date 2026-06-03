using System;

namespace ITNS.ERP.Model
{
    public class PlanningWeekLog
    {
        public PlanningWeekLog()
        {
        }

        public int Id { get; set; }
        public int Pln_PlanningWeekId_FK { get; set; }
        public int Cat_ConceptId_FK { get; set; }
        public int Hours { get; set; }
        public string Observation { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual PlanningWeek PlanningWeek { get; set; }
        public virtual Concept Concept { get; set; }
    }
}
