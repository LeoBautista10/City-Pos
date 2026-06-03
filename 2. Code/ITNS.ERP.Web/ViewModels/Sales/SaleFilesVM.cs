using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleFilesVM
    {
        public int? Id { get; set; }
        public int SA_Sale_FK { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }
        public string FolioPickingList { get; set; }
        public int? PickingList_Id { get; set; }
        public SaleFilesVM() { }
        public SaleFilesVM(Model.SaleFiles f)
        {
            this.Id = f.Id;
            this.SA_Sale_FK = f.SA_SaleId_FK;
            this.Name = f.Name;
            this.Comments = f.Comments;
            this.FolioPickingList =( f.PickingList != null ? string.Format("{0}{1}", f.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList, f.PickingList.Folio) : "");
            this.PickingList_Id = f.PickingListId_FK;
        }
    }
}