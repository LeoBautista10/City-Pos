using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial
{
    public class ConvertProductClearanceVM
    {

        public int? Id { get; set; }
        public int? Folio { get; set; }
        public DateTime CreateDate { get; set; }
        public string UserCreate { get; set; }
        public int? ItemId { get; set; }
        public string ItemOrigin { get; set; }
        public int? ConvertToItemId { get; set; }
        public string ItemDestination { get; set; }
        public string Comments { get; set; }
        public decimal? TotalItems { get; set; }
        public decimal? NewAverageCost { get; set; }

        public List<ConvertProductClearanceItems> Lst_ConvertProductClearanceItems { get; set; }


        public ConvertProductClearanceVM(Model.ConvertProductClearance c) {
            this.Id = c.Id;
            this.Folio = c.Folio;
            this.CreateDate = c.Created_Date;
            this.UserCreate = c.User?.FullName;
            this.ItemId = c.ItemOriginId_FK;
            this.ItemOrigin = c.ItemOrigin.GetFullName_POS;
            this.ConvertToItemId = c.ItemDestinationId_FK;
            this.Comments = c.Comments;
            this.ItemDestination = c.ItemDestination.GetFullName_POS;
            this.TotalItems = c.TotalItems;
            this.NewAverageCost = c.NewAverageCost;
        }
        public ConvertProductClearanceVM() { }
    }

    public class ConvertProductClearanceItems
    {
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public decimal Quantity { get; set; }


    }

}