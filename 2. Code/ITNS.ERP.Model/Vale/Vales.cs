using ITNS.ERP.Model.System.enums.Bank;
using ITNS.ERP.Model.System.enums.Vale;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Vales : CommonTableTrackingWithId
    {
        public Vales()
        {
            this.BankTransaction = new HashSet<BankTransaction>();
            this.Vales_File = new HashSet<Vales_File>();
        } 
        public int Folio { get; set; }
        public int? Cat_ProviderId_FK { get; set; }
        public int? PO_PurchaseOrderId_FK { get; set; }
        public int? PIC_PickingListId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public string Comments { get; set; }
        public decimal Ammount { get; set; }
        public int? UserAuthorizationId_Fk { get; set; }
        public StatusVale Status { get; set; }
        public ValeApplyTo ApplyTo { get; set; }
        public string CommentsAuthoprization { get; set; }
        public int? Cat_ClassificationValeId_Fk { get; set; }
        public virtual User UserCreate { get; set; }
        public virtual User UserAuthorization { get; set; }
        public virtual Company Company { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual PickingList PickingList { get; set; }
        public virtual ClassificationVale ClassificationVale { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<Vales_File> Vales_File { get; set; }

    }
}
