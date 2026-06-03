
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public  class PriceList:CommonTableTrackingWithId
    {
        public PriceList()
        {
            this.PriceListItems = new HashSet<PriceListItems>();
            this.PriceList_Log = new HashSet<PriceList_Log>();

        }
        
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public int Version { get; set; }
        public int? ParentPriceListId_FK { get; set; }
        
        public bool IsThisAPriceList { get; set; }//precio lista=True, lista de ofertas=false
        public bool POSMayoreo { get; set; } //precio MAYOREO=True, lista de POS=false

        public virtual PriceList PriceList_Parent { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<PriceList> PriceList_Children { get; set; }
        public virtual ICollection<PriceListItems> PriceListItems { get; set; }

        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<Warehouse> Warehouse_offer { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<PriceList_Log> PriceList_Log { get; set; }

    }
}
