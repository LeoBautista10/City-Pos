using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace ITNS.ERP.Web.ViewModels
{
    public class Folios_CommentsVM
    {
        public int? Id { get; set; }
        public int? FolioId_FK { get; set; }
        //public DateTime Date { get; set; } = DateTime.Today;
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }
        public string DateL { get; set; }
        public TimeSpan Hours { get; set; }
        public int UserId { get; set; }
        public string Comment { get; set; }
        public string UserName { get; set; }


        public Folios_CommentsVM() { }
        public Folios_CommentsVM(Model.Folios_Comments fc)
        {
            this.Id = fc.Id;
            this.FolioId_FK = fc.FolioId_FK;
            this.Date = fc.Date;
            this.DateL = fc.Date.ToString("dd/MM/yyyy");
            this.UserId = fc.UserId_Fk;
            this.Comment = fc.Comment;
            this.Hours = new TimeSpan(fc.Date.Hour, fc.Date.Minute, 0);
            this.UserName = string.Format("{0} {1}",fc.User.Name , fc.User.LastName);
        }
    }
}