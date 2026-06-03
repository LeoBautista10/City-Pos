using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP : CommonTableTrackingWithId
    {
        public ANP()
        {
            this.ANP_Materials = new HashSet<ANP_Materials>();
            this.ANP_Planning = new HashSet<ANP_Planning>();
            this.ANP_Quality = new HashSet<ANP_Quality>();
            this.ANP_Engineering = new HashSet<ANP_Engineering>();
            this.ANP_Production = new HashSet<ANP_Production>();
            this.ANP_Process = new HashSet<ANP_Process>();
            this.ANP_LOG = new HashSet<ANP_LOG>();
            this.ANP_Files = new HashSet<ANP_Files>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int SampleId_FK { get; set; }
        public int Cat_CustomerId_FK { get; set; }
        public string PartNumber { get; set; }
        public int Sys_ANPStausId_FK { get; set; }
        public int Cat_TypeDocuemntApprovalId_FK { get; set; }
        public DateTime DateApproval { get; set; }
        public string ProjectManager { get; set; }
        public string Observation { get; set; }

        public virtual SampleApplication SampleApplication { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ANPStatus ANPStatus { get; set; }
        public virtual TypeDocumentApproval TypeDocumentApproval { get; set; }
        public virtual User User { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<ANP_Materials> ANP_Materials { get; set; }
        public virtual ICollection<ANP_Planning> ANP_Planning { get; set; }
        public virtual ICollection<ANP_Quality> ANP_Quality { get; set; }
        public virtual ICollection<ANP_Engineering> ANP_Engineering { get; set; }
        public virtual ICollection<ANP_Production> ANP_Production { get; set; }
        public virtual ICollection<ANP_Process> ANP_Process { get; set; }
        public virtual ICollection<ANP_LOG> ANP_LOG { get; set; }
        public virtual ICollection<ANP_Files> ANP_Files { get; set; }

        public void UpdateANP()
        {
            throw new NotImplementedException();
        }
    }

}
