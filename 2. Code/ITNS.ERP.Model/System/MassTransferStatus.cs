using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MassTransferStatus
    {
        public MassTransferStatus()
        {
            this.MassTransfer = new HashSet<MassTransfer>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<MassTransfer> MassTransfer { get; set; }
    }
}