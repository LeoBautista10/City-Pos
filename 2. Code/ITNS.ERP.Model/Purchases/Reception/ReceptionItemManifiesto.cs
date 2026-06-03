using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ReceptionItemManifiesto : CommonTableTrackingWithId//This model is use by Maznifiesto Entradas (LABONITA)
    {
        public int CatArticle_ItemId_FK { get; set; }
        public int RE_ReceptionItemId_FK { get; set; }
        public int NumberPallet { get; set; }
        public int NumberBox { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal PalletWeight { get; set; }
        public decimal BoxAverangeWeight { get; set; }
        public virtual ReceptionItem ReceptionItem { get; set; }
        public virtual Article Article { get; set; }
    }
}
