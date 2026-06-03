using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SA_POSLocation : CommonTableTracking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SA_POSId_FK { get; set; }
        public string TrackingNumber { get; set; }
        public string Longitud { get; set; }
        public string Latitud { get; set; }
        public virtual SA_POS SA_POS { get; set; }
    }
}
