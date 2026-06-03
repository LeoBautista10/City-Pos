using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels
{
    public class Folios_FileVM
    {
        public int? Id { get; set; }
        public int? FolioId_FK { get; set; }
        public string Name { get; set; }
        public string URL { get; set; }
        public string Comment { get; set; }
        public HttpPostedFileBase File { get; set; }

        public Folios_FileVM() { }
        public Folios_FileVM(Folios_File ff)
        {
            this.Id = ff.Id;
            this.FolioId_FK = ff.FolioId_FK;
            this.Name = ff.Name;
            this.Comment = ff.Comment;
        }
    }
}