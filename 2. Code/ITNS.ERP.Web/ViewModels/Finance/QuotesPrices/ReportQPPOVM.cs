using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.QuotesPrices
{
    public class ReportQPPOVM
    {
        public ReportQPPOVM() { }

        public int Id { get; set; }
        public string Folio { get; set; }
        public string DateOC { get; set; }
        public string DateRec { get; set; }
        public string ProviderName { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Class { get; set; }
        public string Brand { get; set; }
        public string Buyer { get; set; }
        public decimal Kg { get; set; }
        public string Origen { get; set; }
        public string Destiny { get; set; }
        public string Wharehouse { get; set; }

        public string ReceptionDate { get; set; }
        public double DayInventory { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Import { get; set; }
        public decimal Tariff { get; set; }
        public decimal Freight { get; set; }
        public decimal Warehouse { get; set; }
        public decimal Financia { get; set; }
        public decimal Custody { get; set; }
        public decimal Markup { get; set; }
        public decimal TotalGP { get; set; }
        public decimal TotalGRL { get; set; }
        public decimal IntegralCost { get; set; }
        public int POId { get; set; } 

        public bool DntApli { get; set; }
        public decimal ZMTY { get; set; }
        public decimal ZMEX { get; set; }
        public decimal ZGDL { get; set; }


        public decimal IntegralCost_ZMTY { get; set; }
        public decimal IntegralCost_ZMEX { get; set; }
        public decimal IntegralCost_ZGDL { get; set; }
        public bool Stock { get; set; }

        public string OV { get; set; }
        public string RegionDestination { get; set; }
        public ReportQPPOVM(PurchaseOrderItem poi, List<WarehouseLotVM> CMP)
        {
            try
            {
                this.Id = poi.Id;
                this.Markup = poi.Markup == null ? 0 : poi.Markup.Value;
                this.POId = poi.PO_PurchaseOrderId_FK;
                this.Stock = true;
                this.DayInventory = 0;
                this.Import = 0;
                this.Tariff = 0;
                this.Freight = 0;
                this.Warehouse = 0;
                this.Financia = 0;

                this.Folio = string.Format("{0}{1}"
                    , poi.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                    , poi.PurchaseOrder.Folio
                    );

                if (poi.PurchaseOrder.Sale != null)
                {
                    var Ovs = poi.PurchaseOrder.Sale?.Select(a => a.Folio).ToList();
                    if (Ovs != null && Ovs.Count > 0)
                    {
                        string OVPrefix = poi.PurchaseOrder.Company.CompanyStartFolio.PrefixSale;
                        this.OV = Ovs.Count == 1 ? string.Format("{0}{1}", OVPrefix, Ovs.FirstOrDefault()) : string.Join(string.Format("{0},", OVPrefix), Ovs);
                    }
                }

                DateOC = poi.Created_Date.ToShortDateString();
                DateRec = poi.PurchaseOrder.RequiredDate.ToShortDateString();
                ProviderName = string.Format("{0} | {1}"
                    , poi.PurchaseOrder.Provider.Code
                    , poi.PurchaseOrder.Provider.Name
                    );
                this.ArticleCode = poi.Article.Code;
                this.ArticleName = poi.Article.Name;
                this.SubGroup = poi.Article.SubGroup.Name;
                this.Group = poi.Article.SubGroup.Group.Name;
                this.Class = poi.Article.Class.Name;
                this.Brand = (poi.Article.Cat_Brand != null ? poi.Article.Cat_Brand.Name : "");
                this.Buyer = string.Format("{0} {1}", poi.PurchaseOrder.User.Name, poi.PurchaseOrder.User.LastName);
                this.Kg = poi.Quantity / poi.UnitOfMeasureConversion.Equivalent;
                this.Origen = poi.PurchaseOrder.City.State.Country.Name + " | " + poi.PurchaseOrder.City.State.Name + " | " + poi.PurchaseOrder.City.Name;
                this.UnitCost = poi.UnitCost * poi.PurchaseOrder.ExchangeRate;
                Model.Warehouse Warhouse = poi.PurchaseOrder.Warehouse;
                decimal POtotalKG = poi.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity / s.UnitOfMeasureConversion.Equivalent);
                if (poi.ReceptionItem.Count != 0)
                {
                    this.ReceptionDate = poi.ReceptionItem.FirstOrDefault().Reception.Created_Date.ToShortDateString();
                    this.DayInventory = Math.Ceiling((DateTime.Now - poi.ReceptionItem.FirstOrDefault().Reception.Created_Date).TotalDays);
                    int lot = poi.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot;
                    Warhouse = poi.PurchaseOrder.Company.Warehouse.Where(w => w.WarehouseItem.Any(a => a.Warehouse_Lot.Any(l => l.Lot == lot && l.Warehouse_LotItem.Any(ai => ai.CurrentQuantity != 0)))).FirstOrDefault();
                    if (CMP.Any(a => a.POId == poi.PO_PurchaseOrderId_FK))
                    {
                        var CMPPO = CMP.Where(a => a.POId == poi.PO_PurchaseOrderId_FK).First();
                        Warhouse = poi.PurchaseOrder.Company.Warehouse.Where(w => w.Id == CMPPO.WarehouseId).FirstOrDefault();
                    }
                    if (Warhouse == null)
                    {
                        Stock = false;
                        Warhouse = poi.PurchaseOrder.Company.Warehouse.Where(w => w.WarehouseItem.Any(a => a.Warehouse_Lot.Any(l => l.Lot == lot))).FirstOrDefault();
                    }
                }

                this.Destiny = Warhouse.City.State.Country.Name + " | " + Warhouse.City.State.Name + " | " + Warhouse.City.Name;
                this.Wharehouse = Warhouse.Name;

                if (poi.PurchaseOrder.City.Import.Any(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK))
                {
                  
                        
                        
                            decimal ImporTotal = poi.PurchaseOrder.City.Import.Single(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK).Payment;
                            if (ImporTotal > 0)
                                this.Import = ImporTotal / POtotalKG;
                            else
                                this.Import = 0;
                      
                   
                    
                }

                if (poi.Article.Class.Tariff.Any(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK))
                {
                    decimal PTariff = poi.Article.Class.Tariff.Single(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK).Payment;
                    this.Tariff = this.UnitCost * (PTariff / 100);
                }
                if (this.DayInventory != 0)
                {
                    if (poi.PurchaseOrder.City.OFreight.Any(a => a.DCityId_FK == Warhouse.Cat_CityId_FK))
                    {
                        decimal OFreightTotal = poi.PurchaseOrder.City.OFreight.Single(a => a.DCityId_FK == Warhouse.Cat_CityId_FK).Payment;
                        this.Freight = OFreightTotal / POtotalKG;


                        foreach (var Z in Warhouse.City.OFreight.Where(w => w.Outbound))
                        {
                            if (Z.Destination.Code == "MTY")
                            {
                                this.ZMTY = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "MEX")
                            {
                                this.ZMEX = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "GDL")
                            {
                                this.ZGDL = Z.Payment / POtotalKG;
                            }
                        }
                    }

                    this.Warehouse = Warhouse.Payment * (decimal)DayInventory;
                }

                if (Warhouse.Logistic != null)
                {
                    if (Warhouse.Logistic.Value == true)
                    {
                        foreach (var Z in poi.PurchaseOrder.City.OFreight.Where(w => w.Outbound))
                        {
                            if (Z.Destination.Code == "MTY")
                            {
                                this.ZMTY = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "MEX")
                            {
                                this.ZMEX = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "GDL")
                            {
                                this.ZGDL = Z.Payment / POtotalKG;
                            }
                        }
                    }
                }

                if (poi.PurchaseOrder.Logistic.Count() != 0)
                {
                    decimal Ct = poi.PurchaseOrder.Logistic.FirstOrDefault().Custody == null ? 0 : poi.PurchaseOrder.Logistic.FirstOrDefault().Custody.Value;
                    this.Custody = Ct / POtotalKG;
                }

                this.Financia = this.UnitCost * ((poi.Article.Class.Payment / 100) / 360) * poi.Article.Class.DayPayment;
                this.TotalGP = this.Import + this.Tariff + this.Freight + this.Warehouse + this.Financia + this.Custody;
                this.TotalGRL = 0;

                Finance.Report.Legder ProviderDataInvoices = new Finance.Report.Legder(poi.PurchaseOrder, poi.UnitOfMeasureConversion.Equivalent, poi.Cat_ArticleId_FK, "");
                var CfdisP = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                this.TotalGRL = CfdisP.Sum(a => a.TotalMNX); poi.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount);
                this.TotalGRL *= -1;
                this.TotalGRL /= ProviderDataInvoices.LegderItems.FirstOrDefault().AmountKG;

                this.IntegralCost = this.UnitCost + (this.TotalGP < this.TotalGRL ? this.TotalGRL : this.TotalGP);
                this.IntegralCost_ZMEX = this.IntegralCost + this.ZMEX;
                this.IntegralCost_ZGDL = this.IntegralCost + this.ZGDL;
                this.IntegralCost_ZMTY = this.IntegralCost + this.ZMTY;
                this.RegionDestination = poi.PurchaseOrder?.RegionDestination?.Name;

            }
            catch (Exception e)
            {

                
            }
        }

        public ReportQPPOVM(PurchaseOrderItem poi, WarehouseLotVM CMP)
        {
            try
            {
                this.Id = poi.Id;
                this.Markup = poi.Markup == null ? 0 : poi.Markup.Value;
                this.POId = poi.PO_PurchaseOrderId_FK;
                this.Stock = true;
                this.DayInventory = 0;
                this.Import = 0;
                this.Tariff = 0;
                this.Freight = 0;
                this.Warehouse = 0;
                this.Financia = 0;

                this.Folio = string.Format("{0}{1}"
                    , poi.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                    , poi.PurchaseOrder.Folio
                    );

                if (poi.PurchaseOrder.Sale != null)
                {
                    var Ovs = poi.PurchaseOrder.Sale?.Select(a => a.Folio).ToList();
                    if (Ovs != null && Ovs.Count > 0)
                    {
                        string OVPrefix = poi.PurchaseOrder.Company.CompanyStartFolio.PrefixSale;
                        this.OV = Ovs.Count == 1 ? string.Format("{0}{1}", OVPrefix, Ovs.FirstOrDefault()) : string.Join(string.Format("{0},", OVPrefix), Ovs);
                    }
                }

                DateOC = poi.Created_Date.ToShortDateString();
                DateRec = poi.PurchaseOrder.RequiredDate.ToShortDateString();
                ProviderName = string.Format("{0} | {1}"
                    , poi.PurchaseOrder.Provider.Code
                    , poi.PurchaseOrder.Provider.Name
                    );
                this.ArticleCode = poi.Article.Code;
                this.ArticleName = poi.Article.Name;
                this.SubGroup = poi.Article.SubGroup.Name;
                this.Group = poi.Article.SubGroup.Group.Name;
                this.Class = poi.Article.Class.Name;
                this.Brand = (poi.Article.Cat_Brand != null ? poi.Article.Cat_Brand.Name : "");
                this.Buyer = string.Format("{0} {1}", poi.PurchaseOrder.User.Name, poi.PurchaseOrder.User.LastName);
                this.Kg = poi.Quantity / poi.UnitOfMeasureConversion.Equivalent;
                this.Origen = poi.PurchaseOrder.City.State.Country.Name + " | " + poi.PurchaseOrder.City.State.Name + " | " + poi.PurchaseOrder.City.Name;
                this.UnitCost = poi.UnitCost * poi.PurchaseOrder.ExchangeRate;
                Model.Warehouse Warhouse = poi.PurchaseOrder.Warehouse;
                decimal POtotalKG = poi.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity / s.UnitOfMeasureConversion.Equivalent);
                if (poi.ReceptionItem.Count != 0)
                {
                    this.ReceptionDate = poi.ReceptionItem.FirstOrDefault().Reception.Created_Date.ToShortDateString();
                    this.DayInventory = Math.Ceiling((DateTime.Now - poi.ReceptionItem.FirstOrDefault().Reception.Created_Date).TotalDays);
                    int lot = poi.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot;
                    Warhouse = poi.PurchaseOrder.Company.Warehouse.Where(w => w.WarehouseItem.Any(a => a.Warehouse_Lot.Any(l => l.Lot == lot && l.Warehouse_LotItem.Any(ai => ai.CurrentQuantity != 0)))).FirstOrDefault();
                    if (CMP.POId == poi.PO_PurchaseOrderId_FK)
                    {
                        //POtotalKG = CMP.CurrentQuantity;
                        //this.Kg = CMP.CurrentQuantity;
                        Warhouse = poi.PurchaseOrder.Company.Warehouse.Where(w => w.Id == CMP.WarehouseId).FirstOrDefault();
                    }
                    if (Warhouse == null)
                    {
                        Stock = false;
                        Warhouse = poi.PurchaseOrder.Company.Warehouse.Where(w => w.WarehouseItem.Any(a => a.Warehouse_Lot.Any(l => l.Lot == lot))).FirstOrDefault();
                    }
                }

                this.Destiny = Warhouse.City.State.Country.Name + " | " + Warhouse.City.State.Name + " | " + Warhouse.City.Name;
                this.Wharehouse = Warhouse.Name;

                if (poi.PurchaseOrder.City.Import.Any(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK))
                {
                    decimal ImporTotal = poi.PurchaseOrder.City.Import.Single(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK).Payment;
                    this.Import = ImporTotal / POtotalKG;
                }

                if (poi.Article.Class.Tariff.Any(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK))
                {
                    decimal PTariff = poi.Article.Class.Tariff.Single(a => a.GroupId_FK == poi.Article.SubGroup.Cat_GroupId_FK).Payment;
                    this.Tariff = this.UnitCost * (PTariff / 100);
                }
                if (this.DayInventory != 0)
                {
                    if (poi.PurchaseOrder.City.OFreight.Any(a => a.DCityId_FK == Warhouse.Cat_CityId_FK))
                    {
                        decimal OFreightTotal = poi.PurchaseOrder.City.OFreight.Single(a => a.DCityId_FK == Warhouse.Cat_CityId_FK).Payment;
                        this.Freight = OFreightTotal / POtotalKG;


                        foreach (var Z in Warhouse.City.OFreight.Where(w => w.Outbound))
                        {
                            if (Z.Destination.Code == "MTY")
                            {
                                this.ZMTY = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "MEX")
                            {
                                this.ZMEX = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "GDL")
                            {
                                this.ZGDL = Z.Payment / POtotalKG;
                            }
                        }
                    }

                    this.Warehouse = Warhouse.Payment * (decimal)DayInventory;
                }

                if (Warhouse.Logistic != null)
                {
                    if (Warhouse.Logistic.Value == true)
                    {
                        foreach (var Z in poi.PurchaseOrder.City.OFreight.Where(w => w.Outbound))
                        {
                            if (Z.Destination.Code == "MTY")
                            {
                                this.ZMTY = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "MEX")
                            {
                                this.ZMEX = Z.Payment / POtotalKG;
                            }
                            if (Z.Destination.Code == "GDL")
                            {
                                this.ZGDL = Z.Payment / POtotalKG;
                            }
                        }
                    }
                }

                if (poi.PurchaseOrder.Logistic.Count() != 0)
                {
                    decimal Ct = poi.PurchaseOrder.Logistic.FirstOrDefault().Custody == null ? 0 : poi.PurchaseOrder.Logistic.FirstOrDefault().Custody.Value;
                    this.Custody = Ct / POtotalKG;
                }

                this.Financia = this.UnitCost * ((poi.Article.Class.Payment / 100) / 360) * poi.Article.Class.DayPayment;
                this.TotalGP = this.Import + this.Tariff + this.Freight + this.Warehouse + this.Financia + this.Custody;
                this.TotalGRL = 0;

                Finance.Report.Legder ProviderDataInvoices = new Finance.Report.Legder(poi.PurchaseOrder, poi.UnitOfMeasureConversion.Equivalent, poi.Cat_ArticleId_FK, "");
                var CfdisP = ProviderDataInvoices.LegderItems.FirstOrDefault().Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();
                this.TotalGRL = CfdisP.Sum(a => a.TotalMNX); poi.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.CreditNote == false).Sum(s => s.Expense_Amount);
                this.TotalGRL *= -1;
                this.TotalGRL /= ProviderDataInvoices.LegderItems.FirstOrDefault().AmountKG;

                this.IntegralCost = this.UnitCost + (this.TotalGP < this.TotalGRL ? this.TotalGRL : this.TotalGP);
                this.IntegralCost_ZMEX = this.IntegralCost + this.ZMEX;
                this.IntegralCost_ZGDL = this.IntegralCost + this.ZGDL;
                this.IntegralCost_ZMTY = this.IntegralCost + this.ZMTY;

                this.RegionDestination = poi.PurchaseOrder?.RegionDestination?.Name;
            }
            catch (Exception e)
            {

              
            }

        }
    }
}