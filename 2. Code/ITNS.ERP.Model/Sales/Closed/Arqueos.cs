using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Arqueos:CommonTableTrackingWithId
    {
        public Arqueos()
        {
            this.ArqueoItem = new HashSet<ArqueoItem>();
            this.InventoryArqueosInicio = new HashSet<Inventory>();
            this.InventoryArqueosFin = new HashSet<Inventory>();
        }

        public int WHS_WarehouseId_FK { get; set; }
        public int Folio { get; set; }
        public int Postponed { get; set; } 
        public decimal Withdrawal { get; set; } 
        public decimal Total { get; set; }
        public decimal TotalSystem { get; set; }
        public bool Complet { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<ArqueoItem> ArqueoItem { get; set; }
        public virtual ICollection<Inventory> InventoryArqueosInicio { get; set; }
        public virtual ICollection<Inventory> InventoryArqueosFin { get; set; }
    }
}
