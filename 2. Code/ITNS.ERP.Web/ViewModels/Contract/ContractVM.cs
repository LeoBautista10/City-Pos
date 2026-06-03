using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;

using ITNS.ERP.Web.ViewModels.Service.Folios;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels
{
    public class ContractVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string NoContract { get; set; }
        public string Prefix { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? PreventiveVisits { get; set; }
        public int? CorrectVisits { get; set; }

        public int? TypeContractId_FK { get; set; }
        public string TypeContract { get; set; }
        public int? CustomerId_FK { get; set; }
        public string Customer { get; set; }
        public int? WarehouseLotItemId_FK { get; set; }
        public string Serial { get; set; }
        public string Modelo { get; set; }
        public int Companyd_FK { get; set; }
        public int ContractStatusId_FK { get; set; }
        public int? Warehouseid { get; set; }
        public string ContractStatus { get; set; }
        public int Created { get; set; }
        public DateTime Created_DateTime { get; set; }

        public List<string> ObservationsFiles { get; set; }

        //public List<ArticleContractVM> Articles { get; set; }
        public List<Contract_ContactVM> Item { get; set; }
        //public Appoiment_FoliosVM Appoiment_FoliosVM { get; set; }
        public List<Contract_SeriesVM> Series { get; set; }
        //public List<FoliosVM>
        //public List<Contract_FileVM> File { get; set; }
        public ContractVM() {
            //this.Appoiment_FoliosVM = new Appoiment_FoliosVM();
        }
        public ContractVM(Model.Contract t)
        {

            //if (t. != null)
            //    this.Contract_SeriesVM = new Contract_SeriesVM(f.Contract_Series);

            //var LotItemParent = GetLotItemParent(t.Warehouse_LotItem);
            this.Id = t.Id;
            this.Prefix = string.Format("{0}{1}", t.Company.CompanyStartFolio.PrefixContract, t.NoContract);
            this.NoContract = t.NoContract;
            this.StartDate = t.StartDate;
            this.EndDate = t.EndDate;
            this.PreventiveVisits = t.PreventiveVisits;
            this.CorrectVisits = t.CorrectVisits;
            this.TypeContractId_FK = t.TypeContractId_FK;
            this.TypeContract = string.Format("{0} | {1}", t.TypeContract.Name, t.TypeContract.Description);
            this.CustomerId_FK = t.CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", t.Customer.Code, t.Customer.Name);
            //this.WarehouseLotItemId_FK = t.WarehouseLotItemId_FK;
            //this.WarehouseLotItemId_FK = t.Warehouse_LotItem.Warehouse_Lot.Id;
            //this.Warehouseid = t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK;
            //this.Serial = string.Format("{0}", t.Warehouse_LotItem.NoSerie);
            //this.Serial = LotItemParent.ReceptionItem.Any() ? LotItemParent.ReceptionItem.FirstOrDefault().NoSerialized : LotItemParent.NoSerie;
            //this.Modelo = string.Format("{0} | {1}", t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code, t.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name);
            this.Companyd_FK = t.Companyd_FK;
            this.ContractStatusId_FK = t.ContractStatusId_FK;
            this.ContractStatus = string.Format("{0}", t.ContractStatus.Name);
            if(t.Contract_Contact != null)
            {
                List<Contract_ContactVM> List = new List<Contract_ContactVM>();
                foreach(var item in t.Contract_Contact)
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

            if (t.Contract_Series!=null)
            {
                List<Contract_SeriesVM> ListSeries = new List<Contract_SeriesVM>();
                foreach (var item in t.Contract_Series)
                {
                    ListSeries.Add(new Contract_SeriesVM(item));
                }
                this.Series = ListSeries;
            }

        }


        //public Warehouse_LotItem GetLotItemParent(Warehouse_LotItem wli)
        //{
        //    if (wli.Warehouse_LotItem_Parent != null)
        //    {
        //        var Parent = GetLotItemParent(wli.Warehouse_LotItem_Parent);
        //        return Parent;
        //    }
        //    else
        //        return wli;
        //}
        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new ContractVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        } 
    }

}