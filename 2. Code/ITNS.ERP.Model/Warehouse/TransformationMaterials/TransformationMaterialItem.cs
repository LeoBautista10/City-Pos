using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TransformationMaterialItem : CommonTableTrackingWithId
    {
        public TransformationMaterialItem() {
            this.TransformationMaterialItemLot = new HashSet<TransformationMaterialItemLot>();
        }

        public int TransformationMaterialId_FK { get; set; }
        public int ArticleId_FK { get; set; }
        public decimal Quantity { get; set; }
        public int UnitOfMeasurementId_FK { get; set; }
        public string Comments { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? PercentageUnitCost { get; set; }// Only PT
        public bool ItIsMaterialRaw { get; set; }//If it is MatrialRaw=true
        public DateTime? ReceptionDate { get; set; }
        public DateTime? ExpireDate { get; set; }

        public virtual TransformationMaterial TransformationMaterial { get; set; }
        public virtual Article Article { get; set; }
        public virtual UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }
        public virtual ICollection<TransformationMaterialItemLot> TransformationMaterialItemLot { get; set; }

 

    }
}
