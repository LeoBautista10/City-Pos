using System;
using System.Collections.Generic;


namespace ITNS.ERP.Model
{
    public class Appoiment : CommonTableTrackingWithId
    {
        public Appoiment()
        {
            this.Appoiment_Folios = new HashSet<Appoiment_Folios>();
            this.AssignedTechnicians = new HashSet<AssignedTechnicians>();
        }
        public string NameCustomer { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Direction { get; set; }
        public DateTime Date { get; set; }
        public int CompanyId_Fk { get; set; }
        public int AppoimentStatusId_Fk { get; set; }
        public int Folio { get; set; }
        public virtual Company Company { get; set; }
        public virtual AppoimentStatus AppoimentStatus { get; set; }
        public virtual ICollection<Appoiment_Folios> Appoiment_Folios { get; set; }
        public virtual ICollection<AssignedTechnicians> AssignedTechnicians { get; set; }
    }
}