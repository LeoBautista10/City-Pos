using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MassTransfer : CommonTableTrackingWithId
    {
        public MassTransfer()
        {
            this.MassTransferItem = new HashSet<MassTransferItem>();
            this.MassTransferItemSol = new HashSet<MassTransferItemSol>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int Sys_MassTransferStatusId_FK { get; set; }
        public int WHS_Start_WarehouseId_FK { get; set; }
        public int WHS_End_WarehouseId_FK { get; set; }
        public int? Admin_Received_UserId_FK { get; set; }
        public DateTime? Received_Date { get; set; }
        public int? Admin_Adjust_UserId_FK { get; set; }
        public DateTime? Adjust_Date { get; set; }
        public int? Admin_Send_UserId_FK { get; set; }
        public DateTime? Send_Date { get; set; }

        public int Sys_TypeMassTransferId_FK {get;set; }
        public int? Cat_ProviderId_FK { get; set; }
        public int? Cat_TypeInvoiceProviderId_FK { get; set; }
        public string TrackingNumber { get; set; }

        public bool RequireInvoiceTraslate { get; set; }

        public bool IsInReception { get; set; }
        public int? UserReceptionId_FK { get; set; }

        public virtual Company Company { get; set; }
        public virtual MassTransferStatus MassTransferStatus { get; set; }
        public virtual Warehouse Warehouse_Start { get; set; }
        public virtual Warehouse Warehouse_End { get; set; }
        public virtual User User_Created { get; set; }
        public virtual User User_Received { get; set; }
        public virtual User User_Adjust { get; set; }
        public virtual User User_Send { get; set; }
        public virtual User User_Reception { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual TypeInvoiceProvider TypeInvoiceProvider { get; set; }
        public virtual TypeMassTransfer TypeMassTransfer { get; set; }
        public virtual MassTransferInvoiceTraslate MassTransferInvoiceTraslate { get; set; }
        public virtual ICollection<MassTransferItem> MassTransferItem { get; set; }
        public virtual ICollection<MassTransferItemSol> MassTransferItemSol { get; set; }
    }
}
