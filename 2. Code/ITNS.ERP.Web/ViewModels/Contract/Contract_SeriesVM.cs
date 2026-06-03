using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class Contract_SeriesVM
    {
        public int? Id { get; set; }
        public int? ContractIf_Fk { get; set; }
        public int? WarehouseLotItemId_FK { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public string Serie { get; set; }
        public string Model { get; set; }
        public string SoldBy { get; set; }
        public string TypeContract { get; set; }
        public string ContractStatus { get; set; }
        public string EndDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string whareHouseName { get; set; }
        public int? CustomerId { get; set; }

        public HttpPostedFileBase FileUpload { get; set; }
        public List<Contract_FileVM> File { get; set; }
        public Contract_SeriesVM() { }
        public Contract_SeriesVM(Model.Contract_Series cs)
        {
            //var LotItemParent = GetLotItemParent(cs.Warehouse_LotItem);
            this.Id = cs.Id;
            this.ContractIf_Fk = cs.ContractIf_Fk;
            this.WarehouseLotItemId_FK = cs.WarehouseLotItemId_FK;
            this.Name = cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
            this.Code = cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
            this.Serie = cs.Warehouse_LotItem.NoSerie;
            this.Description = cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
            this.Model = cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
            this.SoldBy = cs.Contract.Company.LegalName;
            this.TypeContract = string.Format("{0} | {1}", cs.Contract.TypeContract.Name, cs.Contract.TypeContract.Description);
            this.ContractStatus = string.Format("{0}", cs.Contract.ContractStatus.Name);
            this.EndDate = cs.Contract.EndDate.ToString("dd-MM-yyyy");
            this.CustomerName = string.Format("{0} | {1}", cs.Contract.Customer.Code, cs.Contract.Customer.Name);
            this.CustomerId = cs.Contract.CustomerId_FK;
            this.CustomerAddress = cs.Contract.Customer.FullAddres;
            this.whareHouseName = string.Format("{0}, {1}", cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name, cs.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.FullAddres);
            this.Serie = cs.Warehouse_LotItem.NoSerie;

            if (cs.Contract_File!=null)
            {
                List<Contract_FileVM> ListFile = new List<Contract_FileVM>();
                foreach (var item in cs.Contract_File)
                {
                    ListFile.Add(new Contract_FileVM(item));
                }
                this.File = ListFile;
            }
        }
    }
}