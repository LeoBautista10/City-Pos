using System.Collections.Generic;
using ITNS.ERP.Model;

namespace ITNS.ERP.Model
{
    public class Reason : CommonCat
    {
        public Reason()
        {
            this.PlanningMachineRecordExtras = new HashSet<PlanningMachineRecordExtras>();
            this.MassTransferAdjustment = new HashSet<MassTransferAdjustment>();
            this.RequestQuotationLog = new HashSet<RequestQuotationLog>();
            this.SampleApplicationLog = new HashSet<SampleApplicationLog>();
            this.ANP_LOG = new HashSet<ANP_LOG>();
        }

        public int Group { get; set; }


        public virtual Company Company { get; set; }
        public virtual ICollection<PlanningMachineRecordExtras> PlanningMachineRecordExtras { get; set; }
        public virtual ICollection<MassTransferAdjustment> MassTransferAdjustment { get; set; }
        public virtual ICollection<RequestQuotationLog> RequestQuotationLog { get; set; }
        public virtual ICollection<SampleApplicationLog> SampleApplicationLog { get; set; }
        public virtual ICollection<ANP_LOG> ANP_LOG { get; set; }
    }
}
