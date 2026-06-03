using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class LogDestinyVM
    { 
        public LogDestinyVM()
        {
            this.PikingList = new List<int>();
            this.Transfer = new List<int>();
        }
        public int? Id { get; set; }
        public int Index { get; set; }
        #region Destino
        public int? DES_CountryId_FK { get; set; }
        public string DES_Country { get; set; }
        public int? DES_StateId_FK { get; set; }
        public string DES_State { get; set; }
        public int? DES_CityId_FK { get; set; }
        public string DES_City { get; set; }
        public string DES_Street { get; set; }
        public string DES_OutdoorNumber { get; set; }
        public string DES_InteriorNumber { get; set; }
        public string DES_ReferenceStreet { get; set; }
        public string DES_Colony { get; set; }
        public string DES_PostalCode { get; set; }
        public string DES_FullAddres { get; set; }
        #endregion 
        public string RFCDestinity { get; set; }
        public string WarHouseDestinity { get; set; }
        public bool IsWarehouse { get; set; }
        public string JsonPikingList { get; set; }
        public string JsonTransfer { get; set; }
        public string DES_PikingListS { get; set; }
        public string DES_TransferS { get; set; }
        public string JsonSaleList { get; set; }
        public string DES_SaleListS { get; set; }
        public List<int> Sale { get; set; }
        public List<int> PikingList { get; set; }
        public List<int> Transfer { get; set; }
        public List<string> S_PikingList { get; set; }
        public List<string> S_Transfer { get; set; }
        public List<string> S_Sale { get; set; }
        public CustomerVM Customer { get; set; }
        public List<InvoiceItemVM> LstInvoice { get; set; }

        public LogDestinyVM(Model.Logistic_Destiny log)
        {
            this.PikingList = new List<int>();
            this.Transfer = new List<int>();
            this.Sale = new List<int>();
            this.S_PikingList = new List<string>();
            this.S_Transfer = new List<string>();
            this.S_Sale = new List<string>();
            this.Id = log.Id;
            this.DES_CityId_FK = log.DES_CityId_FK;
            this.DES_City = log.DES_City.Name;

            if (this.DES_CityId_FK != null)
            {
                this.DES_StateId_FK = log.DES_City.Cat_StateId_FK;
                this.DES_State = log.DES_City.State.Name;
                this.DES_CountryId_FK = log.DES_City.State.Cat_CountryId_FK;
                this.DES_Country = log.DES_City.State.Country.Name;
            }

            this.DES_Street = log.DES_Street;
            this.DES_OutdoorNumber = log.DES_OutdoorNumber;
            this.DES_InteriorNumber = log.DES_InteriorNumber;
            this.DES_ReferenceStreet = log.DES_ReferenceStreet;
            this.DES_Colony = log.DES_Colony;
            this.DES_PostalCode = log.DES_PostalCode;
            this.DES_FullAddres = log.DES_FullAddres;
            this.JsonPikingList = "[";
            this.JsonTransfer = "[";
            this.JsonSaleList = "[";
            this.Customer = new CustomerVM();
            this.LstInvoice = new List<InvoiceItemVM>();
            foreach (var p in log.Logistic_DesPik)
            {
                this.PikingList.Add(p.PIK_PickingListId_FK);
                this.JsonPikingList += p.PIK_PickingListId_FK+",";
                this.DES_PikingListS += string.Format("{0}{1} ", p.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList, p.PickingList.Folio);
                this.S_PikingList.Add(string.Format("{0}{1} ", p.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList, p.PickingList.Folio));
                this.RFCDestinity = p.PickingList.Sale.Customer.RFC;
                if (Customer.Name == null)
                    Customer = new CustomerVM(p.PickingList.Sale.Customer);

                InvoiceItemVM item = new InvoiceItemVM();
                foreach (var pp in p.PickingList.PickingListItem)
                {
                    item.Article = pp.SaleItem.Article.Name; 
                    item.ArticleName = pp.SaleItem.Article.Name;
                    item.UnitPrice = pp.SaleItem.UnitPrice;
                    item.QuantityToBeSupplied = pp.Quantity;
                    item.UnitOfMeasure = string.Format("{0}", pp.SaleItem.Article.UnitOfMeasure.Code); 
                    LstInvoice.Add(item);
                }

            }

            foreach (var p in log.Logistic_DesTrans)
            {
                this.Transfer.Add(p.TransferId_FK);
                this.JsonPikingList += p.TransferId_FK + ",";
                this.DES_PikingListS += string.Format("{0}{1} ", p.Transfer.Company.CompanyStartFolio.PrefixTransferWarehouse, p.Transfer.Folio);
                if (this.RFCDestinity == null || this.RFCDestinity == "")
                {
                    this.RFCDestinity = p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Warehouse.Provider == null ? "NA" : p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Warehouse.Provider.RFC;
                    this.WarHouseDestinity = p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Warehouse.Name;
                }
                this.S_Transfer.Add(string.Format("{0}{1} ", p.Transfer.Company.CompanyStartFolio.PrefixTransferWarehouse, p.Transfer.Folio));
                InvoiceItemVM item = new InvoiceItemVM();
                item.Article = p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.Name;
                item.ArticleName = p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.Name;
                item.UnitPrice = p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.UnitCost;
                item.QuantityToBeSupplied = p.Transfer.Quantity;
                item.UnitOfMeasure = string.Format("{0}", p.Transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code);
                LstInvoice.Add(item);
            }


            foreach (var p in log.Logistic_DesOV)
            {
                this.Sale.Add(p.SA_SaleId_FK);
                this.JsonSaleList += p.SA_SaleId_FK + ",";
                this.DES_SaleListS += string.Format("{0}{1} ", p.Sale.Company.CompanyStartFolio.PrefixSale, p.Sale.Folio);
                this.RFCDestinity = p.Sale.Customer.RFC;
                this.S_Sale.Add(string.Format("{0}{1} ", p.Sale.Company.CompanyStartFolio.PrefixSale, p.Sale.Folio));
                foreach (var SI in p.Sale.SaleItem)
                {
                    InvoiceItemVM item = new InvoiceItemVM();
                    item.Article =SI.Article.Name;
                    item.ArticleName = SI.Article.Name;
                    item.UnitPrice = SI.UnitPrice;
                    item.QuantityToBeSupplied = SI.Quantity;
                    item.UnitOfMeasure = string.Format("{0}", SI.Article.UnitOfMeasure.Code);
                    LstInvoice.Add(item);
                }
            }

            if (this.JsonPikingList.Contains(","))
                this.JsonPikingList = this.JsonPikingList.Remove(JsonPikingList.Length - 1);
            if (this.JsonTransfer.Contains(","))
                this.JsonTransfer = this.JsonTransfer.Remove(JsonTransfer.Length - 1);
            if (this.JsonSaleList.Contains(","))
                this.JsonSaleList = this.JsonSaleList.Remove(JsonSaleList.Length - 1);

            this.JsonPikingList += "]";
            this.JsonTransfer += "]";
            this.JsonSaleList += "]";
        }
    }
}