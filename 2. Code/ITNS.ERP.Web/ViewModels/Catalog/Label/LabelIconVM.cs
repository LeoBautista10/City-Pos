using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class LabelIconVM
    {
        public LabelIconVM() { }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public string Url { get; set; }
        public bool Active { get; set; }

        public HttpPostedFileBase Icon { get; set; }
        public LabelIconVM(Label_Icon LV) 
        {
            this.Id = LV.Id;
            this.Active = LV.Active;
            this.Name = LV.Name;
            this.Comment = LV.Comment;
            this.Url = Url;
        }
        public LabelIconVM(Label_Icon LV, string url)
        {
            this.Id = LV.Id;
            this.Active = LV.Active;
            this.Name = LV.Name;
            this.Comment = LV.Comment;
            this.Url = url+LV.Id+"/"+LV.Name;
        }
    }
}