using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance.TravelExpenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpensesReservationFilesVM
    {
        public int? Id { get; set; }
        public string FileName { get; set; }
        public HttpPostedFileBase File { get; set; }
        public TypeReservationFiles? TypeFile { get; set; }
        public string Comments { get; set; }
        public bool? CanBeRemoved { get; set; }
        public TravelExpensesReservationFilesVM(TypeReservationFiles TypeFile, bool Remove) {
            this.TypeFile = TypeFile;

        }
        public TravelExpensesReservationFilesVM(TravelExpensesReservationFiles f)
        {
            this.Id = f.Id;
            this.FileName = f.FileName;
            this.TypeFile = f.TypeFile;
            this.Comments = f.Comments;
            this.CanBeRemoved = false;
        }
        public TravelExpensesReservationFilesVM() { }
    }
}