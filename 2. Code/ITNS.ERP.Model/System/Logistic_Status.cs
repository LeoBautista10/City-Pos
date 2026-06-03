using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
   public class Logistic_Status
    {
        public Logistic_Status()
        {
            this.Logistic = new HashSet<Logistic>();
            this.LogisticLog = new HashSet<LogisticLog>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Group { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual ICollection<Logistic> Logistic { get; set; }
        public virtual ICollection<LogisticLog> LogisticLog { get; set; }
    }
}