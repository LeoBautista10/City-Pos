using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Label_Icon : CommonTableTrackingWithId
    {
        public Label_Icon()
        {
            this.Label_ArtIcon = new HashSet<Label_ArtIcon>();
        }

        //public int Label_InfoId_FK { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public string Url { get; set; }
        public bool Active { get; set;}

        public virtual ICollection<Label_ArtIcon> Label_ArtIcon { get; set; }
    }
}
