using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SyncPOL : CommonTableTrackingWithId
    {

        public SyncPOL()
        {
            this.SyncPOLDetail = new HashSet<SyncPOLDetail>();
        }

        //  REQUERIDOS
        public int Cat_CompanyId_FK { get; set; }   // Id de la empresa a la que pertenece el registro
        public int Cat_PolicyTypeId_FK { get; set; }
        public int Sys_SyncPOLStatusId_FK { get; set; }

        public string Concept { get; set; }
        public int Sys_PolicyProcessTypeId_FK { get; set; }   //  Proceso que generó la póliza
        public DateTime Record_Original_Date { get; set; } // Fecha original del registro que se está insertando
        public decimal Ammount { get; set; }   // Monto total 
        public decimal ExchangeRate { get; set; }   // Tipo de cambio
        public int Folio { get; set; }
        public int Status { get; set; }
        public string SyncPOLResult { get; set; }

        //  OPCIONALES
        //public int? IN_InvoiceId_FK { get; set; }   // Id de la factura

        public int ReferenceId { get; set; }    // Id del registro original que generó la póliza

        public virtual Company Company { get; set; }
        //public virtual Invoice Invoice { get; set; }


        public virtual PolicyType PolicyType { get; set; }
        public virtual SyncPOLStatus SyncPOLStatus { get; set; }
        public virtual PolicyProcessType PolicyProcessType { get; set; }

        public virtual ICollection<SyncPOLDetail> SyncPOLDetail { get; set; }




    }
}
