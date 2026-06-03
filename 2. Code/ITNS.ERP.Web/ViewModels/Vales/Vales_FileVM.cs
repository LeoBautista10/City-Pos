using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class Vales_FileVM
    {
        public Vales_FileVM() { }
        public int? Id { get; set; }
        public string Name { get; set; }
        public HttpPostedFileBase File { get; set; }
        public string URL { get; set; }
        public DateTime CreateDate { get; set; }
        public bool PDF { get; set; }
        public bool IMAGEN { get; set; }
        public Vales_FileVM(Vales_File rf)
        {
            this.Id = rf.Id;
            this.Name = rf.Name;
            this.CreateDate = rf.Created_Date;

            this.IMAGEN = rf.Name == "" ? false : (rf.Name.ToLower().Contains(".jpg") || rf.Name.ToLower().Contains(".png") || rf.Name.ToLower().Contains(".jpeg")) ? true : false;
            this.PDF = rf.Name == "" ? false : Name.ToLower().Contains(".pdf") ? true : false;
            this.URL = "~/Files/" + rf.Vales.Cat_CompanyId_FK + "/" + "VALES" + "/" + rf.Vales.Folio + "/" + rf.Name;



        }

    }
}