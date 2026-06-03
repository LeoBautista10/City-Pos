using ITNS.ERP.Localization;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ProjectSaleUtility_PILVM
    {
        public string PickingList { get; set; }
        public string Status { get; set; }
        public string Line { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public decimal Subtotal { get; set; }


        public ProjectSaleUtility_PILVM(PickingListItem_ProjectGroupItem plipgi)
        {
            this.PickingList = string.Format("{0}{1}"
                ,plipgi.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList
                ,plipgi.PickingList.Folio
                );
            this.Line = string.Format("{0}.{1} {2}"
                ,plipgi.Sale_ProjectGroupItem.Sale_ProjectGroup.Index
                ,plipgi.Sale_ProjectGroupItem.Index
                ,plipgi.Sale_ProjectGroupItem.Name
                );
            this.Quantity = plipgi.Quantity;
            this.Amount = plipgi.Sale_ProjectGroupItem.UnitPrice;
            this.Subtotal = this.Quantity * this.Amount;

            //switch (plipgi.PickingList.SA_StatusId_FK)
            //{
            //    case 100:
            //        this.Status = Resource.Create;
            //        break;
            //    case 110:
            //        if (plipgi.PickingList.Invoiced == true)
            //            this.Status = Resource.Invoiced;
            //        else
            //            this.Status = Resource.Invoiced;

            //        break;
            //}
        }

        public ProjectSaleUtility_PILVM() { }
    }
}