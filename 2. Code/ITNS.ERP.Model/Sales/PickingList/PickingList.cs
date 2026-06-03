using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PickingList : CommonTableTrackingWithId
    {
        public PickingList()
        {
            this.PickingListItem = new HashSet<PickingListItem>();
            this.PickingListItem_ProjectGroupItem = new HashSet<PickingListItem_ProjectGroupItem>();
            this.PlanningHead = new HashSet<PlanningHead>();
            this.SaleFiles = new HashSet<SaleFiles>();
            this.PPInvoicePIK = new HashSet<PPInvoicePIK>();
            this.Logistic_DesPik = new HashSet<Logistic_DesPik>();
            this.PackingBox = new HashSet<PackingBox>();
            this.Vales = new HashSet<Vales>();
        }

        public int Folio { get; set; }
        public int SA_SaleId_FK { get; set; }
        public int SA_StatusId_FK { get; set; }
        public bool? Invoiced { get; set; }
        public string Observations { get; set; }
        public string ObservationAarehouse { get; set; }
        public string ObservationsCancel { get; set; }
        public string CodeAuthorizationProject { get; set; }
        public string ProjectSale_InternalObservations { get; set; }
        public string ProjectSale_Terms { get; set; }

        /// <summary>
        /// Rentencion
        /// </summary>
        /// 
        public int? Cat_ValueTaxesId_FK { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }

        public bool? ExitInventoryManual { get; set; }//only applies to Exit Notes
        public bool AutomaticInvoiced { get; set; }
        public int? Cat_TransitId_FK { get; set; }
        public bool ReservedItems { get; set; } = true;
        public bool ItsADraft { get; set; }

        public virtual User User { get; set; }
        public virtual Sale Sale { get; set; }
        public virtual Sale_Status Sale_Status { get; set; }
        public virtual ICollection<PickingListItem> PickingListItem { get; set; }
        public virtual ICollection<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItem { get; set; }
        public virtual ICollection<PlanningHead> PlanningHead { get; set; }
        public virtual ICollection<PPInvoicePIK> PPInvoicePIK { get; set; }

        public virtual ValueTaxes ValueTaxes { get; set; }

        public virtual ICollection<SaleFiles> SaleFiles { get; set; }
        public virtual ICollection<Logistic_DesPik> Logistic_DesPik { get; set; }
        public virtual ICollection<PackingBox> PackingBox { get; set; }
        public virtual ICollection<Vales> Vales { get; set; }
        public virtual Transit Transit { get; set; }

    }
}
