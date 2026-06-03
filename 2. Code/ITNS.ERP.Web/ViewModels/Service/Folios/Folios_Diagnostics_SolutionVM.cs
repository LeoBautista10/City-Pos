using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace ITNS.ERP.Web.ViewModels
{
    public class Folios_Diagnostics_SolutionVM
    {
        public int? Id { get; set; }
        public int? FolioId_FK { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }
        public string DateL { get; set; }
        public TimeSpan hours { get; set; }
        public int UserId_FK { get; set; }
        public string Comment { get; set; }
        public string nameUser { get; set; }
        public string typeService { get; set; }

        public Folios_Diagnostics_SolutionVM() { }
        public Folios_Diagnostics_SolutionVM(Model.Folios_Diagnostics_Solution fds)
        {
            this.Id = fds.Id;
            this.FolioId_FK = fds.FolioId_FK;
            this.Date = fds.Date;
            this.DateL = fds.Date.ToString("dd/MM/yyyy");
            this.UserId_FK = fds.UserId_Fk;
            this.Comment = fds.Diagnostic;
            this.hours = new TimeSpan(fds.Date.Hour, fds.Date.Minute, 0);
            this.nameUser = string.Format("{0} {1}", fds.User.Name, fds.User.LastName);
            this.typeService = fds.Folios?.TypeService?.Name;
        }
    }
}