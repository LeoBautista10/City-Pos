using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TypeFile :CommonCat 
    {
        
       
        public bool SendEmail { get; set; }
        public string Emails { get; set; }
   
       public virtual Company Company { get; set; }

        public TypeFile()
        { 
            this.Logistic_Files = new HashSet<Logistic_File>();
        }
        public virtual ICollection<Logistic_File> Logistic_Files { get; set; }
    }
}
