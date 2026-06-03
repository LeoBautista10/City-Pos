using System; 

namespace ITNS.ERP.Model
{
    public class RequestQuotationLog
    {
        public RequestQuotationLog()
        {
        }

        public int Id { get; set; }
        public int RQ_RequestQuotationId_FK { get; set; }
        public int Sys_RequestQuotationStatusId_FK { get; set; }
        public int Hours { get; set; }
        public int? Cat_CauseRejectionId_FK { get; set; }
        public string DepartmentReject { get; set; }
        public string Observation { get; set; }
        public string DepartmentReturn { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
        public virtual RequestQuotationStatus RequestQuotationStatus { get; set; }
        public virtual Reason CauseRejection { get; set; }
        public virtual User User { get; set; }

    }
}
