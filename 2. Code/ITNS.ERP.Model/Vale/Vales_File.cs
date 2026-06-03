using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Vales_File : CommonTableTrackingWithId
    {
        public Vales_File() { }
        public int Tb_Val_ValesId_Fk { get; set; }
        public string Name { get; set; }
        public virtual Vales Vales { get; set; }
    }
}
