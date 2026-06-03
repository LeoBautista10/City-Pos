using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Class : CommonCat
    {
        public Class()
        {
            this.Article = new HashSet<Article>();
            this.Tariff = new HashSet<Tariff>();
        }

        public decimal Payment { get; set; }
        public int DayPayment { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<Tariff> Tariff { get; set; }
    }
}
