using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model 
{
   public class Label_Desing : CommonTableTrackingWithId
    {
        public Label_Desing ()
        {
            this.Label_Info = new HashSet<Label_Info>();
        } 
        public string TemplateName { get; set; }
        public string Description { get; set; }
        public string Body { get; set; }
        public bool Active { get; set; }

        public int Heigth { get; set; }
        public int Width { get; set; }
        public int MarginX { get; set; }
        public int MarginY { get; set; }

        public virtual ICollection<Label_Info> Label_Info { get; set; }
    }
}
