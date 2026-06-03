using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class WinLoss
    {
        public WinLoss()
        {
            this.Customers = new Customers();
            this.Providers = new Providers();
            this.Banks = new HashSet<Banks>();
        }

        public DateTime DateTime { get; set; }
        public Customers Customers { get; set; }
        public Providers Providers { get; set; }
        public decimal ExchangeRate { get; set; }

        public virtual ICollection<Banks> Banks { get; set; }


    }

    public class Customers
    {

        public decimal Win { get; set; }
        public decimal Loss { get; set; }
         
        public decimal N_Win { get; set; }
        public decimal N_Loss { get; set; }

        public Customers()
        {
        }

    }

    public class Providers
    {
        public decimal Win { get; set; }
        public decimal Loss { get; set; }
        public decimal N_Win { get; set; }
        public decimal N_Loss { get; set; }

        public Providers()
        {
        }

    }

    public class Banks
    {

        public int id { get; set; }
        public bool win { get; set; }
        public decimal value { get; set; }
        public decimal Diff { get; set; }
        public decimal AmountCap { get; set; }
        public decimal AmountToDay { get; set; }
        public decimal AmountUSD { get; set; }

        public Banks()
        {
        }

    }

}
