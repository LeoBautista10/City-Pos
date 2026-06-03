using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class BoxCut : CommonTableTrackingWithId
    {
        public BoxCut()
        {
            this.BoxCutItem = new HashSet<BoxCutItem>();
            this.BoxCutFile = new HashSet<BoxCutFile>();
            this.BoxCutPOS = new HashSet<BoxCutPOS>();
            this.BoxCutWithdrawal = new HashSet<BoxCutWithdrawal>();
            this.BoxCutTransaction = new HashSet<BoxCutTransaction>();

        }

        public int WHS_WarehouseId_FK { get; set; }
        public int Folio { get; set; }
        public decimal Difference { get; set; }
        public bool Complet { get; set; } 
        public Model.System.enums.Retail.StatusBoxCut Status { get; set; }

        public string Comment { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<BoxCutItem> BoxCutItem { get; set; }
        public virtual ICollection<BoxCutFile> BoxCutFile { get; set; }
        public virtual ICollection<BoxCutPOS> BoxCutPOS { get; set; }
        public virtual ICollection<BoxCutWithdrawal> BoxCutWithdrawal { get; set; }
        public virtual ICollection<BoxCutTransaction> BoxCutTransaction { get; set; }
    }
}
