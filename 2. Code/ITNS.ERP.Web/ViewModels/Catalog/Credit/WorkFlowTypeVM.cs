using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Credit
{
    public class WorkFlowTypeVM : GenericCatalogVM
    {
        public WorkFlowTypeVM(){ }
        public WorkFlowTypeVM(Cre_WorkFlow_Type WorkFlow)
        {
            this.Id = WorkFlow.Id;
            this.Code = WorkFlow.Code;
            this.Name = WorkFlow.Name;
            this.Description = WorkFlow.Description;
            this.Active = WorkFlow.Active;
        }
    }
}