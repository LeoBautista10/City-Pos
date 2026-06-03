using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreInversionitasVM
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int ConvenioId { get; set; }
        public bool IsSelected { get; set; }

        public CreInversionitasVM(Cre_Inversionista Inversionista,int ConvenioId)
        {
            this.Id = Inversionista.Id;
            this.Nombre = Inversionista.Name;
            this.ConvenioId = ConvenioId;
            this.IsSelected = false;
        }
        public CreInversionitasVM() { }

    }
}