using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Production.Report
{
    public class ExplosionVM
    {
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public decimal Requested { get; set; }
        public decimal Planned { get; set; }
        public decimal Programmed { get; set; }
        public decimal Produced { get; set; }
        public decimal InStock { get; set; }
        public decimal Existence { get; set; }
        public decimal Free { get; set; }
        public List<ExplosionDetailVM> Item { get; set; }
    }
}