using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class SpecialOfferWarehousesVM
    {
        public int? Id { get; set; }
        public int? SpecialOfferId { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public bool Enable { get; set; } = false;
        public int? DivisionId { get; set; }
        public int? ZoneId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public int? PlazaId { get; set; }
        public int? BranchClassificationId { get; set; }
        public int? BranchTypeId { get; set; }

        public SpecialOfferWarehousesVM(Model.Warehouse w)
        {                    
            this.WarehouseId = w.Id;
            this.WarehouseName =string.Format("{0} | {1}", w.Code, w.Name);
            this.DivisionId = w.Cat_DivisionId_FK;
            this.ZoneId = w.Cat_ZoneId_FK;
            this.StateId = w.City.Cat_StateId_FK;
            this.CityId = w.Cat_CityId_FK;
            this.PlazaId = w.Cat_PlazaId_FK;
            this.BranchClassificationId = w.Cat_BranchClassificationId_FK;
            this.BranchTypeId = w.Cat_BranchTypeId_FK;


        }
        public SpecialOfferWarehousesVM(Model.SpecialOfferSpecificWarehouses warehouse)
        {
            this.Id = warehouse.Id;
            this.SpecialOfferId = warehouse.Cat_SpecialOfferId_FK;
            this.WarehouseId = warehouse.WHS_WarehouseId_FK;
            this.WarehouseName = string.Format("{0} | {1}", warehouse.Warehouse.Code, warehouse.Warehouse.Name);
            this.Enable = true;
            this.DivisionId = warehouse.Warehouse.Cat_DivisionId_FK;
            this.ZoneId = warehouse.Warehouse.Cat_ZoneId_FK;
            this.StateId = warehouse.Warehouse.City.Cat_StateId_FK;
            this.CityId = warehouse.Warehouse.Cat_CityId_FK;
            this.PlazaId = warehouse.Warehouse.Cat_PlazaId_FK;
            this.BranchClassificationId = warehouse.Warehouse.Cat_BranchClassificationId_FK;
            this.BranchTypeId = warehouse.Warehouse.Cat_BranchTypeId_FK;
        }
        public SpecialOfferWarehousesVM()
        {

        }

    }
}