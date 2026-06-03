using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MassTransferItemSol : CommonTableTrackingWithId
    {
        public MassTransferItemSol()
        {
        }

        public int Tran_MassTransferId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public int Sys_TypeProductMassTransferId_FK { get; set; }
        public decimal Quantity { get; set; }


        public virtual MassTransfer MassTransfer { get; set; }
        public virtual Article Article { get; set; }
        public virtual TypeProductMassTransfer TypeProductMassTransfer { get; set; }

    }
}
