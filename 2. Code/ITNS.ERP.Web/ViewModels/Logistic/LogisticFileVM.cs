using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class LogisticFileVM
    {
        public LogisticFileVM() { }

        public int Id { get; set; }
        public string Comment { get; set; }
        public string Name { get; set; }
        public string TypeFile { get; set; }
        public bool PDF { get; set; }
        public bool IMAGEN { get; set; }
        public string URL { get; set; }
        public string CreateDate { get; set; }
        public LogisticFileVM(Logistic_File LF) 
        {
            this.Id = LF.Id;
            this.Comment = LF.Comment;
            this.Name = LF.Name;
            this.TypeFile = LF.TypeFile.Name;
            this.IMAGEN = Name == "" ? false : (Name.ToLower().Contains(".jpg") || Name.ToLower().Contains(".png")) ? true : false;
            this.PDF = Name == "" ? false : Name.ToLower().Contains(".pdf") ? true : false;
            this.URL = "~/Files/" + LF.Logistic.PurchaseOrder.Cat_CompanyId_FK + "/" + "LOG" + "/" + LF.Logistic.PurchaseOrder.Folio + "/" + LF.Name;
            this.CreateDate = LF.Created_Date.ToString();

        }
    }
}