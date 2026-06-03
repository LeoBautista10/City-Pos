using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class DataToSyncLogVM
    {
        public int Id { get; set; }
        public Model.System.enums.ModelsToSync ModelToSync { get; set; }
        public int OperatioId { get; set; }//Id de la tb a sincronizar, ejem tb_ventas=>Id}
        public string Folio { get; set; }//FOlio de la operacion,, ejem tb_ventas=>FOlio}
        public bool Success { get; set; }
        public string Comments { get; set; }
        public int Cat_CompanyId { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Reprocessed { get; set; }

        public DataToSyncLogVM(Model.DataToSyncLog l) {
            this.ModelToSync = l.ModelToSync;
            this.OperatioId = l.OperatioId;
            this.Success = l.Success;
            this.Comments = l.Comments;
            this.Cat_CompanyId = l.Cat_CompanyId_FK;
            this.CreateDate = l.Created_Date;
            this.Folio = l.Folio;
            this.Reprocessed = l.Reprocessed;
        }
        public DataToSyncLogVM() { }
    }
}