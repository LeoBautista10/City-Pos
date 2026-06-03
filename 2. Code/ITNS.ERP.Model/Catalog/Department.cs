using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Department : CommonCat
    {
        public Department()
        {
            this.CompanyStructure = new HashSet<CompanyStructure>();
            this.Requisition = new HashSet<Requisition>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.Assets = new HashSet<Assets>();
            this.Ori_AssetsTemExist = new HashSet<AssetsTemExist>();
            this.Des_AssetsTemExist = new HashSet<AssetsTemExist>();
            this.CostCenter = new HashSet<CostCenter>();
            this.Trav_Card = new HashSet<Trav_Card>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<CompanyStructure> CompanyStructure { get; set; }
        public virtual ICollection<Requisition> Requisition { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<AssetsTemExist> Ori_AssetsTemExist { get; set; }
        public virtual ICollection<AssetsTemExist> Des_AssetsTemExist { get; set; }
        public virtual ICollection<CostCenter>  CostCenter { get; set; }
        public virtual ICollection<Kpi_CenterCostExp> Kpi_CenterCostExp { get; set; }
        public virtual ICollection<Trav_Card> Trav_Card { get; set; }
    }
}
