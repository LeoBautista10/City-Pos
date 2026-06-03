using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Warehouse
{
    public class WarehousesWebVM
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriroNumber { get; set; }
        public string Colony { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public int PostalCode { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }

        public WarehousesWebVM(BranchSalesWeb w)
        {
            this.Id = w.Cat_WarehouseId_FK;
            this.Code = w.Warehouse.Code;
            this.Name = w.Warehouse.Name;
            this.PhoneNumber = w.Warehouse.PhoneNumber;
            this.Street = w.Warehouse.Street;
            this.OutdoorNumber = w.Warehouse.OutdoorNumber;
            this.InteriroNumber = w.Warehouse.InteriorNumber;
            this.Colony = w.Warehouse.Colony;
            this.City = w.Warehouse.City.Name;
            this.State = w.Warehouse.City.State.Name;
            this.Country = w.Warehouse.City.State.Country.Name;
            this.PostalCode = w.Warehouse.PostalCode;
            this.Latitud = w.Warehouse.Latitud;
            this.Longitud=w.Warehouse.Longitud;
        }

        public WarehousesWebVM(Model.Warehouse w)
        {
            this.Id = w.Id;
            this.Code = w.Code;
            this.Name = w.Name;
            this.PhoneNumber = w.PhoneNumber;
            this.Street = w.Street;
            this.OutdoorNumber = w.OutdoorNumber;
            this.InteriroNumber = w.InteriorNumber;
            this.Colony = w.Colony;
            this.City = w.City.Name;
            this.State = w.City.State.Name;
            this.Country = w.City.State.Country.Name;
            this.PostalCode = w.PostalCode;
            this.Latitud = w.Latitud;
            this.Longitud = w.Longitud;
        }
    }
}
