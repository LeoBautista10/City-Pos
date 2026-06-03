using System.Collections.Generic; 

namespace ITNS.ERP.Model
{
    public class AssetClassification : CommonCat
    {
        public AssetClassification() 
        {
            this.Assets = new HashSet<Assets>();
        }
         
        public int? Month { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Assets> Assets { get; set; } 
    }
}
