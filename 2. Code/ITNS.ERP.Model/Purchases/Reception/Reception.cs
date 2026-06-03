using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Reception : CommonTableTrackingWithId
    {
        public Reception()
        {
            this.ReceptionItem = new HashSet<ReceptionItem>();
            this.Complement = new HashSet<Complement>();
            this.ReceptionFFile = new HashSet<ReceptionFFile>();

        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int PO_PurchaseOrderId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Pedimento { get; set; }
        public bool Closed { get; set; }
        public int? PPInvoice_PedimentoId_FK { get; set; }///es un FK a la tb PP_Invoice, que es donde se encuentran los pedimentos
        public bool Cancel { get; set; }
        public string Comments { get; set; }
        public bool Draft { get; set;}

        public virtual Company Company { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual User User { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
        public virtual ICollection<ReceptionItem> ReceptionItem { get; set; }
        public virtual ICollection<Complement> Complement { get; set; }
        public virtual ICollection<ReceptionFFile> ReceptionFFile { get; set; }


    }
}