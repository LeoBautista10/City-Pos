using System; 

namespace ITNS.ERP.Model
{
    public class AssetDevaluations : CommonTableTrackingWithId
    {
        public AssetDevaluations() { }

        public int AssetsId_FK {get;set;}

        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Devaluation { get; set; }
        public decimal AccumulateDevaluation { get; set; }
        public decimal ValueBooks { get; set; }
        public DateTime? DateApplication { get; set; }

        public virtual Assets Assets { get; set; }
    }
}
