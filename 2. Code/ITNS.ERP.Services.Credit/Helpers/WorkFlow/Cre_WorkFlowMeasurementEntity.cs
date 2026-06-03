using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.WorkFlow
{
    public static class Cre_WorkFlowMeasurementEntity
    {
        public static void AddWorkFlowMeasurement(this Cre_WorkFlow_Measurement WorkFlowMeasurement,
            int WorkFlowTypeId, int UserId)
        {
            WorkFlowMeasurement.Cre_CreWorkFlowTypeId_FK = WorkFlowTypeId;
            WorkFlowMeasurement.FechaInicio = DateTime.Now;

            WorkFlowMeasurement.Created_User = UserId;
            WorkFlowMeasurement.Created_Date = DateTime.Now;
        }
    }
}
