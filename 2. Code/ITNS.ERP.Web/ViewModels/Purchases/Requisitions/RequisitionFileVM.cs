using ITNS.ERP.Model.Purchases;

namespace ITNS.ERP.Web.ViewModels.Purchases.Requisitions
{
    public class RequisitionFileVM
    {
        public int Req_FileId { get; set; }
        public string Name { get; set; }

        public RequisitionFileVM(RequisitionFile rf)
        {
            this.Req_FileId = rf.Id;
            this.Name = string.Format("{0}", rf.Name);
        }

        public RequisitionFileVM() { }
    }
}