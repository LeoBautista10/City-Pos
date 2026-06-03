using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_LOG
    {
        public ANP_LOG() { }

        public int Id { get; set; }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public int Sys_ANPStausId_FK { get; set; }
        public int Hours { get; set; }
        public int? CauseRejectionId_FK { get; set; }
        public string DepartmentReject { get; set; }
        public string Observation { get; set; }
        public string DepartmentReturn { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual ANP ANP { get; set; }
        public virtual ANPStatus ANPStatus { get; set; }
        public virtual User User { get; set; }
        public virtual Reason CauseRejection { get; set; }
    }
}
