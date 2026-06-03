using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Appoiment_Folios : CommonTableTrackingWithId
    {
        public Appoiment_Folios() { }
        public int AppoimentId_Fk { get; set; }
        public int FoliosId_Fk { get; set; }
        public string Ubication { get; set; }

        public virtual Folios Folios { get; set; }
        public virtual Appoiment Appoiment { get; set; }
    }
}
