using System;

namespace ITNS.ERP.Model
{
    public class Trav_Invoice_File
    {
        public Trav_Invoice_File() { }

        public int Id { get; set; } 
        public int Trav_InvoiceId_FK { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual Trav_Invoice Trav_Invoice { get; set; }
    }
}
