using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class UnitOfMeasureConversion : CommonTableTrackingWithId
    {
        public UnitOfMeasureConversion()
        {
            this.PurchaseOrderItem = new HashSet<PurchaseOrderItem>();
            this.RequisitionItem = new HashSet<RequisitionItem>();
            this.ReceptionItem = new HashSet<ReceptionItem>();
            this.SummaryClosedContracts = new HashSet<SummaryClosedContracts>();
            this.TransformationMaterialItem = new HashSet<TransformationMaterialItem>();
        }

        public int UM_Base_UnitOfMeasureId_FK { get; set; }
        public int UM_Convert_UnitOfMeasureId_FK { get; set; }
        public decimal Equivalent { get; set; }
        public bool Active { get; set; }

        

        public virtual UnitOfMeasure UM_Base_UnitOfMeasure { get; set; }
        public virtual UnitOfMeasure UM_Convert_UnitOfMeasure { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }
        public virtual ICollection<ReceptionItem> ReceptionItem { get; set; }
        public virtual ICollection<SummaryClosedContracts> SummaryClosedContracts { get; set; }
        public virtual ICollection<TransformationMaterialItem> TransformationMaterialItem { get; set; }
        public virtual UnitOfMeasureConversionByItem UnitOfMeasureConversionByItem { get; set; }

    }
}
