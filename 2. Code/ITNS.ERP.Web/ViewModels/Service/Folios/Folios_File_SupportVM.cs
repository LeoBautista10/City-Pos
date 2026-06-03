using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels
{
    public class Folios_File_SupportVM
    {
        public int? Id { get; set; }
        public int? FolioId_FK { get; set; }
        public string Name { get; set; }
        public string URL { get; set; }
        public string Comment { get; set; }
        public bool Active { get; set; }
        public HttpPostedFileBase File { get; set; }

        public Folios_File_SupportVM() { }
        public Folios_File_SupportVM(Model.Folios_File_Support ffs)
        {
            this.Id = ffs.Id;
            this.FolioId_FK = ffs.FolioId_FK;
            this.Name = ffs.Name;
            this.Comment = ffs.Comment;
            this.Active = ffs.Active;
        }
    }
}