using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PickingListItemManifiesto : CommonTableTrackingWithId
    {
        public PickingListItemManifiesto()
        {
            this.PickingListItemLot = new HashSet<PickingListItemLot>();
        }
        public int CatArticle_ItemId_FK { get; set; }
        public int Pil_PickingListItemId_FK { get; set; }
        public int NumberPallet { get; set; }
        public decimal NumberBox { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal PalletWeight { get; set; }
        public decimal BoxAverangeWeight { get; set; }
        public int NumberTravel { get; set; }
        public decimal? LastKGReturned { get; set; }
        public int? AmountBoxesReturned { get; set; }

        public virtual Article Article { get; set; }
        public virtual PickingListItem PickingListItem { get; set; }
        public virtual ICollection<PickingListItemLot> PickingListItemLot { get; set; }
    }
}
