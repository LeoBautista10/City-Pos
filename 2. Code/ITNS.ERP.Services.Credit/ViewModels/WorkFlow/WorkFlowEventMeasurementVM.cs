using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.WorkFlow
{
    public class WorkFlowEventMeasurementVM
    {
        public class WorkFlowEventMeasurementVMStartVM
        {
            public int WorkFlowEventMeasurementId { get; set; }
            public int WorkFlowMeasurementId { get; set; }
            public int WorkFlowTypeEventId { get; set; }
            public DateTime FechaInicio { get; set; }

        }
    }
}
