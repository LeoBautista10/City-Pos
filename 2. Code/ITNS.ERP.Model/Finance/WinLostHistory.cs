using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class WinLostHistory : CommonTableTrackingWithId
    {
        public WinLostHistory()
        {
            this.WinLostHistoryItem = new HashSet<WinLostHistoryItem>();
        } 

        public int? CurrencyId_FK { get; set; }

        public decimal Win_Customer { get; set; }
        public decimal Win_Provider { get; set; }
        public decimal Lost_Customer { get; set; }
        public decimal Lost_Provider { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime DateEnd { get; set; }

        public virtual Currency Currency { get; set; }
        public virtual ICollection<WinLostHistoryItem> WinLostHistoryItem { get; set; }
    }
}
