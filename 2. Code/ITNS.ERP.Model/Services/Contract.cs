using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Contract : CommonTableTrackingWithId
    {
        public Contract()
        {
            this.Contract_Contact = new HashSet<Contract_Contact>();
            this.Contract_Notification = new HashSet<Contract_Notification>();
            //this.Folios = new HashSet<Folios>();
            this.Contract_Series= new HashSet<Contract_Series>();
        }
        public string NoContract { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int PreventiveVisits { get; set; }
        public int CorrectVisits { get; set; }

        public int TypeContractId_FK { get; set; }
        public int CustomerId_FK { get; set; }
        public int Companyd_FK { get; set; }
        public int ContractStatusId_FK { get; set; }

        public virtual TypeContract TypeContract { get; set; }
        public virtual Company Company { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ContractStatus ContractStatus { get; set; }

        public virtual ICollection<Contract_Contact> Contract_Contact { get; set; }
        public virtual ICollection<Contract_Notification> Contract_Notification { get; set; }
        //public virtual ICollection<Folios> Folios { get; set; }
        public virtual ICollection<Contract_Series> Contract_Series { get; set; }
    }
}
