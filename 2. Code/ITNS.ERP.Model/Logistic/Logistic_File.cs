using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Logistic_File : CommonTableTrackingWithId
    {
        public Logistic_File()
        { }
        public int Log_LogisticId_FK { get; set; }
        public int Cat_TypeFileId_FK { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public virtual Logistic Logistic { get; set; }
        public virtual TypeFile TypeFile { get; set; }
    }
}
