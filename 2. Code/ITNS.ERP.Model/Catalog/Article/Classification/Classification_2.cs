using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Classification_2 : CommonCat
    {
        public Classification_2()
        {
            this.Article = new HashSet<Article>();
            this.Retail_DownPRangeFinancialModels = new HashSet<Retail_DownPRangeFinancialModels>();
        }

        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<Retail_DownPRangeFinancialModels> Retail_DownPRangeFinancialModels { get; set; }
    }
}