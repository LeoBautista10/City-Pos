using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_FilesVM
    {
        public int? Id { get; set; }
        public int ANP_Id { get; set; }
        public int Departament { get; set; }
        public string Name { get; set; }
        public HttpPostedFileBase File { get; set; }

        public ANP_FilesVM() { }
        public ANP_FilesVM(ANP_Files anp_files)
        {
            this.Id = anp_files.Id;
            this.ANP_Id = anp_files.ANP_ApprovalNewProductsId_FK;
            this.Departament = anp_files.Department;
            this.Name = anp_files.Name;
        }
    }
}