using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class DocumentWarehouse : CommonTableTrackingWithId
    {
        public DocumentWarehouse()
        {
            this.DocumentWarehouseItem = new HashSet<DocumentWarehouseItem>();
            this.ReturnDocumentWarehouse = new HashSet<ReturnDocumentWarehouse>();
            this.Warehouse_Thicknesses = new HashSet<Warehouse_Thicknesses>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int Sys_DocumentWarehouseStatusId_FK { get; set; }
        public int Cat_LocationId_FK { get; set; }
        public int? Cat_DepartmentId_FK { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int? Pln_PlanningHeadId_FK { get; set; }
        public int? MA_MaintenanceId_FK { get; set; }
        public string Observations { get; set; }
        public int? SA_SampleId_FK { get; set; }


        public virtual Company Company { get; set; }
        public virtual DocumentWarehouseStatus DocumentWarehouseStatus { get; set; }
        public virtual Location Location { get; set; }
        public virtual Department Department { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual PlanningHead PlanningHead { get; set; }
        public virtual Maintenance Maintenance { get; set; }
        public virtual User User { get; set; }
        public virtual SampleApplication SampleApplication { get; set; }
        public virtual ICollection<DocumentWarehouseItem> DocumentWarehouseItem { get; set; }
        public virtual ICollection<ReturnDocumentWarehouse> ReturnDocumentWarehouse { get; set; }
        public virtual ICollection<Warehouse_Thicknesses> Warehouse_Thicknesses { get; set; }
    }
}