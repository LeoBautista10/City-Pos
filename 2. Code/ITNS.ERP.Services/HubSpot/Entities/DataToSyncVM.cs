using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.HubSpot.Entities
{
   internal class DataToSyncVM
    {
        public int DataToSync_Id { get; set; }
        public int OperationId { get; set; }

        public DataToSyncVM() { }
    }
}
