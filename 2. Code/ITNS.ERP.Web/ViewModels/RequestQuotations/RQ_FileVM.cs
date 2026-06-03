using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_FileVM
    {
        public int Id { get; set; }
        public int Department { get; set; }
        public string Name { get; set; }

        public RQ_FileVM(RequestQuotationFiles rqf)
        {
            this.Id = rqf.Id;
            this.Department = rqf.Department;
            this.Name = string.Format("{0}", rqf.Name);
        }

        public RQ_FileVM() { }
    }
}