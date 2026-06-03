namespace ITNS.ERP.Model
{
    public class LogisticLog : CommonTableTrackingWithId
    {
        public LogisticLog()
        { }

        public int Log_LogisticId_FK { get; set; }
        public int Log_StatusId_FK { get; set; }
        public string Comments { get; set; }

        public virtual Logistic Logistic { get; set; }
        public virtual Logistic_Status Logistic_Status { get; set; }
        public virtual User User { get; set; }
    }
}