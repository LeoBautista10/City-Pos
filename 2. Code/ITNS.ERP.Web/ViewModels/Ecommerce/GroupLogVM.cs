using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Ecommerce;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class GroupLogVM
    {
        public int Id { get; set; }
        public string CodeOriginal { get; set; }
        public string NameOrginal { get; set; }
        public string CodeActual { get; set; }
        public string NameActual { get; set; }
        public string Group { get; set; }
        public DateTime Date { get; set; }
        public GroupLogVM() { }
        public GroupLogVM(Ecommerce_GroupLog a) 
        {
            this.Id = a.Id;
            this.CodeOriginal = a.CodeOriginal;
            this.NameOrginal = a.NameOriginal;
            this.CodeActual = a.CodeActual;
            this.NameActual = a.NameActual;
            this.Date = a.Created_Date;
            this.Group = a.Group.GetDisplayName();


        }
    }
}