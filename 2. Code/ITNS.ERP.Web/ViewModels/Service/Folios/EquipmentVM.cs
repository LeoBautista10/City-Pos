using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;
namespace ITNS.ERP.Web.ViewModels
{
    public class EquipmentVM
    {
        public int? Id { get; set; }
        public string NoContract { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int? PreventiveVisits { get; set; }
        public int? CorrectVisits { get; set; }

        public int? TypeContractId_FK { get; set; }
        public string TypeContract { get; set; }
        public int? CustomerId_FK { get; set; }
        public string Customer { get; set; }
        public string CustomerAddress { get; set; }
        public int? WarehouseLotItemId_FK { get; set; }
        public string whareHouseName { get; set; }
        public string Serial { get; set; }
        public string Modelo { get; set; }
        public string Code { get; set; }
        public string NameArticle { get; set; }
        public string Description { get; set; }
        public int Companyd_FK { get; set; }
        public string NameLegal { get; set; }
        public int ContractStatusId_FK { get; set; }
        public int? Warehouseid { get; set; }
        public string ContractStatus { get; set; }
        public List<string> ObservationsFiles { get; set; }
        public List<Contract_ContactVM> Item { get; set; }
        public List<Contract_FileVM> File { get; set; }
        public EquipmentVM() { }
        public EquipmentVM(Model.Contract t)
        {
            this.Id = t.Id;
            this.NoContract = t.NoContract;
            this.StartDate = t.StartDate.ToString("dd-MM-yyyy");
            this.EndDate = t.EndDate.ToString("dd-MM-yyyy");
            this.PreventiveVisits = t.PreventiveVisits;
            this.CorrectVisits = t.CorrectVisits;
            this.TypeContractId_FK = t.TypeContractId_FK;
            this.TypeContract = string.Format("{0} | {1}", t.TypeContract.Name, t.TypeContract.Description);
            this.CustomerId_FK = t.CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", t.Customer.Code, t.Customer.Name);
            this.CustomerAddress = t.Customer.FullAddres;
           // this.WarehouseLotItemId_FK = t.WarehouseLotItemId_FK;
            //this.whareHouseName = string.Format("{0}, {1}", t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name, t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.FullAddres);
            //this.WarehouseLotItemId_FK = t.Warehouse_LotItem.Warehouse_Lot.Id;
            //this.Warehouseid = t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
           // this.Serial = string.Format("{0}", t.Warehouse_LotItem.NoSerie);
           // this.Code = t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
           // this.NameArticle = t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
           // this.Modelo = string.Format("{0} | {1}", t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code, t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name);
           // this.Description = t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Description;
            this.Companyd_FK = t.Companyd_FK;
            this.NameLegal = t.Company.LegalName;
            this.ContractStatusId_FK = t.ContractStatusId_FK;
            this.ContractStatus = string.Format("{0}", t.ContractStatus.Name);
            if (t.Contract_Contact != null)
            {
                List<Contract_ContactVM> List = new List<Contract_ContactVM>();
                foreach (var item in t.Contract_Contact)
                {
                    List.Add(new Contract_ContactVM(item));
                }
                this.Item = List;
            }
            //if (t.Contract_File != null)
            //{
            //    List<Contract_FileVM> ListFile = new List<Contract_FileVM>();
            //    foreach (var item in t.Contract_File)
            //    {
            //        ListFile.Add(new Contract_FileVM(item));
            //    }
            //    this.File = ListFile;
            //}

        }
    }
}