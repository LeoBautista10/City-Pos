using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Location : CommonCat
    {
        public Location()
        {
            this.CompanyStructure = new HashSet<CompanyStructure>();
            this.Requisition = new HashSet<Requisition>();
            this.Machine = new HashSet<Machine>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.Assets = new HashSet<Assets>();
            this.Ori_AssetsTemExist = new HashSet<AssetsTemExist>();
            this.Des_AssetsTemExist = new HashSet<AssetsTemExist>();
        }

        public int WHS_Warehouse_PTId_FK { get; set; }
        public int WHS_Warehouse_MPId_FK { get; set; }


        public virtual Company Company { get; set; }
        public virtual Warehouse Warehouse_PT { get; set; }
        public virtual Warehouse Warehouse_MP { get; set; }
        public virtual ICollection<CompanyStructure> CompanyStructure { get; set; }
        public virtual ICollection<Requisition> Requisition { get; set; }
        public virtual ICollection<Machine> Machine { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<AssetsTemExist> Ori_AssetsTemExist { get; set; }
        public virtual ICollection<AssetsTemExist> Des_AssetsTemExist { get; set; }
    }
}
