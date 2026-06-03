using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.WorkFlow
{
    public static class Cre_WorkFlowEventMeasurementEntity
    {
        public static void AddWorkFlowEventMeasurement(this Cre_WorkFlow_Event_Measurement WorkFlowEventMeasurement,
            int WorkFlowTypeEventId,int WorkFlowMeasurementId, int UserId)
        {
            WorkFlowEventMeasurement.Cre_CreWorkFlowTypeEventId_FK = WorkFlowTypeEventId;
            WorkFlowEventMeasurement.Cre_WorkFlowMeasurementId_FK = WorkFlowMeasurementId;

            WorkFlowEventMeasurement.FechaInicio = DateTime.Now;

            WorkFlowEventMeasurement.Created_User = UserId;
            WorkFlowEventMeasurement.Created_Date = DateTime.Now;
        }
    }
}
