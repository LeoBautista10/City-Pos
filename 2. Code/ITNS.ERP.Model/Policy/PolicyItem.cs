using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PolicyItem 
    {

        public PolicyItem()
        {
        }
        public int Id { get; set; }
        public string Account { get; set; }
        public decimal Ammount { get; set; }
        public decimal Ammount1 { get; set; }
        public decimal Ammount2 { get; set; }
        public string Concept { get; set; }
        public int MovementType { get; set; }
        public string  DETDIARIO { get; set; }

        public string DETREFERENCIA { get; set; }
        public string DETUUID { get; set; }

    }
}
