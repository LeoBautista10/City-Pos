using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.AppMovil
{
    public class CreAppLogVM
    {
        public int Id { get; set; }
        public AppLogTipo Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public string Telefono { get; set; }
        public int? CreditoId_FK { get; set; }
        public CreAppLogVM(CreAppLog creAppLog)
        {
            this.Id = creAppLog.Id;
            this.Tipo = creAppLog.Tipo;
            this.Fecha = creAppLog.Fecha;
            this.Telefono = creAppLog.Telefono;
            this.CreditoId_FK = creAppLog.CreditoId_FK;
        }

    }
}