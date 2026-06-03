using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Credit
{
    public class WorkFlowTypeEventVM : GenericCatalogVM
    {
        public string WorkFlowType { get; set; }

        public int? WorkFlowTypeId { get; set; }

        public WorkFlowTypeEventVM() { }
        public WorkFlowTypeEventVM(Cre_WorkFlow_TypeEvent WorkFlow)
        {
            this.Id = WorkFlow.Id;
            this.WorkFlowType = WorkFlow.Cre_WorkFlowType.Name;
            this.WorkFlowTypeId = WorkFlow.Cre_CreWorkFlowTypeId_FK;
            this.Code = WorkFlow.Code;
            this.Name = WorkFlow.Name;
            this.Description = WorkFlow.Description;
            this.Active = WorkFlow.Active;
        }
    }
}