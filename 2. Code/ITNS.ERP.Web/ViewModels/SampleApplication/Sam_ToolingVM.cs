using System;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_ToolingVM
    {
        public DateTime? DateReceived { get; set; }
        public DateTime? DateRequired { get; set; }
        public string FolioTooling { get; set; }

        public Sam_ToolingVM(Model.SampleApplication sat)
        {
            this.DateReceived = sat.SampleApplicationTooling.DateReceived;
            this.DateRequired = sat.SampleApplicationTooling.DateRequired;
            this.FolioTooling = string.Format("{0}", sat.SampleApplicationTooling.FolioTooling);
        }

        public Sam_ToolingVM() { }
    }
}