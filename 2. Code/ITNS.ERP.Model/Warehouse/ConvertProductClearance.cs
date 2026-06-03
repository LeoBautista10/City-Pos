using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ConvertProductClearance:CommonTableTrackingWithId
    {
        public int Folio { get; set; }
        public int CompanyId_FK { get; set; }
        public int ItemOriginId_FK { get; set; }
        public int ItemDestinationId_FK { get; set; }
        public string Comments { get; set; }
        public decimal TotalItems { get; set; }
        public decimal NewAverageCost { get; set; }

        public User User { get; set; }
        public Company Company { get; set; }
        public virtual Article ItemOrigin { get; set; }
        public virtual Article ItemDestination { get; set; }


    }
}
