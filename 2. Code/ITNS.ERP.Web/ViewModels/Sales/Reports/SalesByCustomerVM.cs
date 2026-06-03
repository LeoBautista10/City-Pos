using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Finance.Mnifiesto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Reports
{
    public class SalesByCustomerVM
    {
        public int SaleId { get; set; }
        public string Sale { get; set; }
        public DateTime SaleDate { get; set; }
        public DateTime? PickingDate { get; set; }
        public int CustomerId { get; set; }
        public string Customer { get; set; }
        public string Customer_OC { get; set; }
        public string ShipTo { get; set; }
        public string Item { get; set; }
        public decimal QuantityRequest { get; set; }
        public decimal QuantityDelivered { get; set; }
        
        public decimal FillRate { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalInvoiced { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal TotalToPay { get; set; }//Pago descuentos a cliente
        public Dictionary<string,string> Fletes { get; set; }
        public decimal Flete_Total { get; set; }
        public List<ValesVM> Vales { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalToPayWithVales { get; set; }//Pago descuentos a cliente
        public string UOM { get; set; }
        public Dictionary<int, string> Invoices { get; set; }

        public decimal TotalProfit { get; set; }
        public decimal ProfitboxKg { get; set; }
        public decimal BaseProporcional { get; set; }//se usara para hacer calculos equitativos 
        public decimal BoxAverangeWeight { get; set; }
        public decimal ProfitByCase { get; set; }
        public decimal CreditNotesTotal { get; set; }
        public decimal TotalCases { get; set; }
        public decimal Case_AVG_UnitCost { get; set; }
        public SalesByCustomerVM(Model.SaleItem saleItem, string SalePrefix, string ValePrefix, string InvoicePrefix)
        {
            this.SaleId = saleItem.SA_SaleId_FK;
            this.Sale = string.Format("{0}{1}", SalePrefix, saleItem.Sale.Folio);
            Item = saleItem.Article.SubGroup.Name;
            CustomerId = saleItem.Sale.Cat_CustomerId_FK;
            Customer = saleItem.Sale.Customer.Name;
            SaleDate = saleItem.Sale.Created_Date;
            PickingDate = saleItem.PickingListItem.OrderBy(a => a.Created_Date).FirstOrDefault()?.Created_Date;
            ShipTo = saleItem.Sale.CustomerShipTo.Name;
            Customer_OC = saleItem.Sale.PurchaseOrder;
            QuantityRequest = saleItem.Quantity;
            QuantityDelivered = saleItem.PickingListItem.Sum(a => a.AssortedQuantity) ?? 0;
           
            this.UnitPrice = saleItem.UnitPrice;
            var _Invoices = saleItem.PickingListItem.Where(a => a.Invoiced == true)
                                      .SelectMany(b => b.CFDI_InvoiceItem)
                                      .Select(a => new { a.Invoice.Id, a.Invoice.Folio });
            if (_Invoices != null)
            {
                var LstInvoices = new Dictionary<int, string>();
                foreach (var invoice in _Invoices)
                    LstInvoices.Add(invoice.Id, string.Format("{0}{1}", InvoicePrefix, invoice.Folio));
                this.Invoices = LstInvoices;

               

                var CreditNotePorivsionDirect = saleItem.PickingListItem.Where(a => a.Invoiced == true)
                     .SelectMany(a => a.CFDI_InvoiceItem)
                     .Select(a => a.Invoice.InvoiceRelationAP.Where(b => b.Invoice_NC.ApplyToProvision == true));

                if (CreditNotePorivsionDirect.Any())
                {
                 this.CreditNotesTotal=   CreditNotePorivsionDirect.Sum(a => a.Sum(b => b.Amount));
                }
            }

            decimal AssortedQuantityAll = saleItem.Sale.SaleItem.Sum(b => b.PickingListItem.Sum(a => a.PickingList.PickingListItem.Sum(c => c.AssortedQuantity ?? 0)));
            if (saleItem.Sale.Sys_TypeSaleId_FK==(int)Model.System.enums.Sales.EnumTypeSales.ManifiestoSalida)
            {
                if (saleItem.UnitOfMeasure.CodeSat == "KGM")
                {
                    this.QuantityDelivered = saleItem.PickingListItem.Sum(a => a.PickingListItemManifiesto.Sum(b => b.NetWeight));
                    AssortedQuantityAll = saleItem.Sale.SaleItem.Sum(b => b.PickingListItem.Sum(a => a.PickingListItemManifiesto.Sum(c=>c.NetWeight)));
                }
                
               
                
                    
            }

            this.TotalCases = saleItem.PickingListItem.Sum(a => a.PickingListItemManifiesto.Sum(b => b.NumberBox));
            TotalInvoiced = QuantityDelivered * this.UnitPrice;
            TotalInvoiced -= this.CreditNotesTotal;


            









            if (saleItem.Sale.Sale_ManifiestoDiscount != null && saleItem.Sale.Sale_ManifiestoDiscount.TotalAmountPersentage != null)
            {
                this.TotalDiscounts = this.TotalInvoiced * (saleItem.Sale.Sale_ManifiestoDiscount.TotalAmountPersentage.Value / 100);
                this.TotalToPay = this.TotalInvoiced - this.TotalDiscounts;

            }

            decimal TotalFletes = saleItem.PickingListItem.Sum(a => a.PickingList.PPInvoicePIK.Sum(b => b.PPInvoice.AmountMXN));

            this.QuantityDelivered = (this.QuantityDelivered == 0 ? 1 : this.QuantityDelivered);

            decimal BaseProporcional = AssortedQuantityAll/(this.QuantityDelivered==0?1:this.QuantityDelivered) ;

            this.Flete_Total = TotalFletes/(BaseProporcional==0?1: BaseProporcional);

            this.Fletes = saleItem.PickingListItem.SelectMany(a => a.PickingList.PPInvoicePIK.Select(b => new { b.PPInvoice.InvoiceFolio, b.PPInvoice.ProviderName }))
                                                 .Distinct()
                                                 .ToDictionary(a => a.InvoiceFolio, a => a.ProviderName);

            this.Vales = saleItem.PickingListItem.SelectMany(a => a.PickingList.Vales.Where(b=>b.Status!=Model.System.enums.Vale.StatusVale.Canceled && 
                                                                                               b.Status!=Model.System.enums.Vale.StatusVale.Rejected))
                                                 .Select(a=>new ValesVM(a, BaseProporcional,ValePrefix)).ToList();

           this.TotalToPayWithVales = TotalToPay - (Vales?.Sum(a => a.Amount)) ?? 0;
            this.TotalToPayWithVales -= this.Flete_Total;


            var LotsPIckingList = saleItem.PickingListItem.SelectMany(a => a.PickingListItemLot);

            var Lst_UC_Lots = new List<(int Lote, decimal Cantidad, decimal CostoUnitario)>();
            foreach (var itemLot in LotsPIckingList)
            {
                
                var ParentLot = Helpers.Utilities.GetLotItemParent(itemLot.Warehouse_LotItem);

                if (Lst_UC_Lots.Any(a => a.Lote == ParentLot.Id))
                {
                    var IndexToEdit = Lst_UC_Lots.FindIndex(a => a.Lote == ParentLot.Id);
                    if (IndexToEdit != -1)
                    {
                        var NewQuantity = Lst_UC_Lots[IndexToEdit].Cantidad + itemLot.Quantity;
                        Lst_UC_Lots[IndexToEdit] = (ParentLot.Id, NewQuantity, Lst_UC_Lots[IndexToEdit].CostoUnitario);

                    }
                }
                else
                {

                   if (ParentLot == null || ParentLot.ReceptionItem == null || ParentLot.ReceptionItem.Any()==false)
                        continue;

                    var ledger = new BuilderManifiestoLedger();
                    var receptionData = ParentLot.ReceptionItem.First();
                  
                    decimal SpecificCost = receptionData.PurchaseOrderItem.UnitCost;
                    var poItems = receptionData.PurchaseOrderItem;
                    var TotalPackage = poItems.PurchaseOrder.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.Quantity);
                    ledger.AddItemPos(poItems, "PO", TotalPackage);

                    #region Provider Invoices
                    var PPInvoiceOC = poItems.PurchaseOrder.PPInvoiceOC.Where(a => a.PPInvoice.PP_InvoiceStatusID_FK != 9 &&
                                                                               a.PPInvoice.Complement &&
                                                                               a.PPInvoice.CreditNote == false
                                                                               ).ToList();

                    foreach (var invoice in PPInvoiceOC)
                    {
                        ledger.AddInvoiceProviderByPO(invoice, poItems, out decimal UnitCost_PInvoice);
                        SpecificCost += UnitCost_PInvoice;
                    }
                    #endregion

                    #region Vales PO
                    var Vales = poItems.PurchaseOrder.Vales.Where(a => a.Status != Model.System.enums.Vale.StatusVale.Canceled &&
                                                    a.Status != Model.System.enums.Vale.StatusVale.Rejected
                                                   ).ToList();

                    foreach (var vale in Vales)
                    {
                        ledger.AddValeByPOItem(vale, poItems, out decimal UnitCost_Vale);
                        SpecificCost += UnitCost_Vale;
                    }


                    #endregion


                    #region PO Linked
                    if (poItems.PurchaseOrder.PO_Children.Any())
                    {
                        var PO_Linked = poItems.PurchaseOrder.PO_Children.Where(a => a.Sys_PurchaseStatusId_FK == 24);
                        foreach (var po_child in PO_Linked)
                        {
                            ledger.AddPO_link_PO(po_child, poItems, "xxx", out decimal UnitCost_PO_Link);
                            SpecificCost += UnitCost_PO_Link;
                        }
                    }
                    #endregion

                    Lst_UC_Lots.Add((ParentLot.Id, itemLot.Quantity, SpecificCost));
                }
            }


            decimal AverageUnitCost = 1;


            if(Lst_UC_Lots.Any())
            {
               decimal COstoTotal= Lst_UC_Lots.Sum(a => a.Cantidad * a.CostoUnitario);
                decimal CantidadTotal = Lst_UC_Lots.Sum(a => a.Cantidad);
                AverageUnitCost = COstoTotal / CantidadTotal;
                Case_AVG_UnitCost = AverageUnitCost;

            }

            decimal TotalCost = 0;

            this.UOM = saleItem.UnitOfMeasure.Code;
            if (saleItem.UnitOfMeasure.CodeSat == "KGM")
            {
              BoxAverangeWeight=   saleItem.PickingListItem.Select(a => a.PickingListItemManifiesto.Average(b => b.BoxAverangeWeight)).FirstOrDefault();
                AverageUnitCost /= BoxAverangeWeight;
                TotalCost = AverageUnitCost * QuantityDelivered;
            }
            else
            {
                TotalCost = AverageUnitCost * saleItem.PickingListItem.Sum(a => a.AssortedQuantity) ?? 0;
            }

             

            this.TotalCost = TotalCost;
            //this.UnitCost = TotalCost / (AssortedQuantityAll == 0 ? 1 : AssortedQuantityAll);
            this.UnitCost = TotalCost / QuantityDelivered;
            decimal QuantityToDiscount = CreditNotesTotal / UnitPrice;
            this.QuantityDelivered -= QuantityToDiscount;
            FillRate = (QuantityDelivered / QuantityRequest);

            //if (saleItem.UnitOfMeasure.CodeSat == "KGM")
            //{
            //    this.ProfitboxKg = ((TotalToPayWithVales - TotalCost) / QuantityDelivered) * BoxAverangeWeight;
            //    //QuantityDelivered/(BoxAverangeWeight==0?1:BoxAverangeWeight);
            //}
            //else
            //{
            //    this.ProfitboxKg = (TotalToPayWithVales - TotalCost) / QuantityDelivered;
            //    //this.TotalCases = QuantityDelivered;
            //}
            //this.TotalProfit = TotalToPayWithVales - TotalCost;
         


        }

        public SalesByCustomerVM()
        {
            
        }

    }


    public class ValesVM
    {
        public string Agrupador { get; set; }
        public string Folio { get; set; }
        public int ValeId { get; set; }
        public DateTime AuthorizationDate { get; set; }
        public decimal Amount { get; set; }

        public ValesVM(Model.Vales _Vale,decimal BaseProporcional, string PrefixVale) {
            
            Agrupador = _Vale.ClassificationVale.GroupVale.Name;
            Folio = string.Format("{0}{1:D4}", PrefixVale, _Vale.Folio); ;
            ValeId = _Vale.Id;
            AuthorizationDate = _Vale.Created_Date;
            Amount = _Vale.Ammount/ (BaseProporcional==0?1:BaseProporcional);
        }

        public ValesVM() { }
    }
}