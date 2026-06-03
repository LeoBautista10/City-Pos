using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CellPhoneMinutes:CommonTableTrackingWithId
    {
        public CellPhoneMinutes()
        {
            this.SA_POSItems = new HashSet<SA_POSItems>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public string Operator { get; set; }
        public string Category { get; set; }
        public string TRXTYPE { get; set; }
        public string TRXSUBTYPE { get; set; }
        public decimal Value { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public int ValidityInDays { get; set; }
        public bool Active { get; set; }
        public bool TAE { get; set; }//SI tae=true, es una recarga, caso contrario es un pago de algun servicio
        public string Sku { get; set; }
        public string Regex { get; set; }
        public SupplierTAE? SupplierTAE { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<SA_POSItems> SA_POSItems { get; set; }
    }
}
