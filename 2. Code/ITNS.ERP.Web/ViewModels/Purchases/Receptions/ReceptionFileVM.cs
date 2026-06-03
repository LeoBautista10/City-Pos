using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Receptions;

namespace ITNS.ERP.Web.ViewModels
{
    public class ReceptionFileVM
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public Reception_FilesType Type { get; set; }
        public HttpPostedFileBase File { get; set; }

        public string URL { get; set; }
        public DateTime CreateDate { get; set; }
        public bool PDF { get; set; }
        public bool IMAGEN { get; set; }

        public ReceptionFileVM() {

           
        }
        public ReceptionFileVM(ReceptionFile rf) {
            this.Id = rf.Id;
            this.Name = rf.Name;
            this.Active = rf.Active;

            this.Type = rf.Type;

            this.CreateDate = rf.Created_Date;

            this.IMAGEN = Name == "" ? false : (Name.ToLower().Contains(".jpg") || Name.ToLower().Contains(".png") || Name.ToLower().Contains(".jpeg")) ? true : false;
            this.PDF = Name == "" ? false : Name.ToLower().Contains(".pdf") ? true : false;

        }
    }
}