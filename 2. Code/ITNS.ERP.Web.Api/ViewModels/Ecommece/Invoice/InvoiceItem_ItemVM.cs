using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class InvoiceItem_ItemVM
    {
        public int? Id { get; set; }
        public string Article { get; set; }
        public string Code_SAT { get; set; }
        public string Description_SAT { get; set; }
        public decimal? UnitPrice { get; set; }
        public string UnitOfMeasure { get; set; }
        public string UnitOfMeasureDescription { get; set; }
        public decimal? QuantityToBeSupplied { get; set; }
        public decimal? Impuesto { get; set; }
        public decimal? Importe { get; set; }
        public int? SA_SaleItemId_FK { get; set; }
        public int? ArticleId { get; set; }
        public decimal? AverageCost { get; set; }

        public string ObservationInSale { get; set; }
        public List<string> Lots { get; set; }
        public string Description { get; set; }
        public string NameArticle { get; set; }
        public string Observation { get; set; }
        public List<string> Lst_Series { get; set; }
        public List<Lot_Pedimento> Lst_LotPedimentos { get; set; }

        public string Description_from_xml { get; set; }
        public int Cases { get; set; }//LFI
        public decimal BoxAverangeWeight { get; set; }
        public string UM_Base { get; set; }
        public decimal? Quantity_UM_Base { get; set; }
        public bool AnyConversion_UM { get; set; }
        public bool Inventory { get; set; }
        public bool UMSEquals { get; set; }
        public decimal? Wheigth { get; set; }
        public bool IsManual { get; set; } = true;


        public InvoiceItem_ItemVM(Model.CFDI_InvoiceItem i, decimal IVA)
        {
            this.Inventory = i.Article.Inventory;
            this.Article = i.Article.Code;
            this.NameArticle = i.Article.Name;
            this.Code_SAT = i.Article.SAT_ProdServ_Key; //string.Format("{0} {1}", i.Article.SAT_ProdServ_Key, i.Article.SAT_ProdServ_KeyDescription);
            this.Description_SAT = i.Article.SAT_ProdServ_KeyDescription;
            this.UnitPrice = i.UnitPrice;
            this.QuantityToBeSupplied = i.Quantity;
            this.Importe = i.Amount;
            this.UnitOfMeasure = string.Format("{0}", i.Article.UnitOfMeasure.Code);
            this.UnitOfMeasureDescription = i.Article.UnitOfMeasure.DescriptionSAT;
            this.Observation = i.Observations;
            this.Description = i.Article.Description;
            if (i.Article.ArtForBox != null && i.Article.ArtForBox != 0)
            {
                this.Cases = (int)Math.Ceiling((decimal)(this.QuantityToBeSupplied / i.Article.ArtForBox));
            }

            this.UM_Base = i.Article.UnitOfMeasure.Code;

            if (!i.Invoice.Customer.Foreign)
                this.Impuesto = (i.Amount * IVA) / 100;
            else
                Impuesto = 0;

            if (i.Invoice.CustomerShipTo != null)
            {
                if (i.Invoice.CustomerShipTo.TypeOperationId == 1)
                {
                    Impuesto = 0;
                }
            }
            if (i.SaleItem != null)
                this.ObservationInSale = i.SaleItem.Comments;

            if (i.PickingListItem != null)
            {
                if (i.PickingListItem.PickingListItemLot.Any())
                {
                    List<string> lst = new List<string>();
                    List<Lot_Pedimento> ls_lotp = new List<Lot_Pedimento>();
                    List<string> lstSerie = new List<string>();
                    foreach (var item in i.PickingListItem.PickingListItemLot)
                    {
                        if (!lstSerie.Any(a => a == item.Warehouse_LotItem.NoSerie))
                            lstSerie.Add(item.Warehouse_LotItem.NoSerie);
                        if (i.Article.ArticleTypeProduct.Count >= 2)
                        {
                            bool Mp = false, PT = false;
                            string Folio = "", Pedimento = "";
                            foreach (var typeProduct in i.Article.ArticleTypeProduct)
                            {
                                Mp = !Mp ? typeProduct.Sys_TypeProductId_FK == 1 : Mp;
                                PT = !PT ? typeProduct.Sys_TypeProductId_FK == 2 : PT;
                            }

                            if (PT && Mp)
                            {
                                var LotItemParent = GetLotItemParent(item.Warehouse_LotItem);
                                if (LotItemParent.ReceptionItem.Any())
                                {
                                    Folio = string.Format("{0}{1}", i.SaleItem.Sale.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                    Pedimento = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PPInvoice != null ? LotItemParent.ReceptionItem.FirstOrDefault().Reception.PPInvoice.InvoiceFolio : "";

                                    string Serie = LotItemParent.ReceptionItem.FirstOrDefault().NoSerialized;

                                    if (!string.IsNullOrEmpty(Serie))
                                    {
                                        if (lstSerie.Count() == 0)
                                            lstSerie.Add(Serie);
                                        else
                                        {
                                            if (!lstSerie.Any(a => a == Serie))
                                                lstSerie.Add(Serie);


                                        }


                                    }

                                }

                                if (ls_lotp.Count == 0)
                                {
                                    ls_lotp.Add(new Lot_Pedimento()
                                    {
                                        Folio_PO = Folio,
                                        Lot = LotItemParent.Warehouse_Lot.Lot.ToString(),
                                        Pedimento = Pedimento
                                    });
                                }
                                else
                                {
                                    if (!ls_lotp.Any(a => a.Folio_PO == Folio))
                                        ls_lotp.Add(new Lot_Pedimento()
                                        {
                                            Folio_PO = Folio,
                                            Lot = LotItemParent.Warehouse_Lot.Lot.ToString(),
                                            Pedimento = Pedimento
                                        });
                                }


                            }

                        }
                        lst.Add(item.Warehouse_LotItem.Warehouse_Lot.Lot.ToString());
                    }

                    this.Lots = lst;
                    this.Lst_LotPedimentos = ls_lotp;
                    this.Lst_Series = lstSerie;
                }
                if (i.PickingListItem.SaleItem.Sale.CustomerShipTo.TypeOperationId == 1)
                {
                    Impuesto = 0;
                }

                if (i.PickingListItem.PickingListItemManifiesto.Count() > 0)
                    this.BoxAverangeWeight = i.PickingListItem.PickingListItemManifiesto.FirstOrDefault().BoxAverangeWeight;

                this.UnitOfMeasure = i.PickingListItem.SaleItem.UnitOfMeasure.Code;
                this.UnitOfMeasureDescription = i.PickingListItem.SaleItem.UnitOfMeasure.DescriptionSAT;


                this.AnyConversion_UM = i.Article.Cat_UnitOfMeasureId_FK != i.PickingListItem.SaleItem.Cat_UnitOfMeasureId_FK;


                var UM_ToConvertId = i.PickingListItem.SaleItem.Cat_UnitOfMeasureId_FK;

                UnitOfMeasureConversion Um_Conversion = null;
                decimal UM_ConversionEquivalent = 1;
                if (i.Article.UnitOfMeasureConversionByItem.Any())
                {
                    var _Um_Conversion = i.Article.UnitOfMeasureConversionByItem.Where(a => a.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId).FirstOrDefault();
                    if (_Um_Conversion != null)
                        Um_Conversion = _Um_Conversion.UnitOfMeasureConversion;

                }

                if (Um_Conversion == null)
                    Um_Conversion = i.Article.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId)
                                                                                 .FirstOrDefault();





                if (Um_Conversion != null)
                    UM_ConversionEquivalent = Um_Conversion.Equivalent;








                decimal? BoxAverangeWeight = null;

                var Lots = i.PickingListItem.PickingListItemLot
                    .Select(wl => wl.Warehouse_LotItem)
                    .Where(wli => wli != null && wli.BoxAverangeWeight != null).ToList();



                decimal totalBoxes = 0;
                decimal TotalCurrentQuantity = 0;
                foreach (var item in i.PickingListItem.PickingListItemLot)
                {
                    if (item.Warehouse_LotItem.BoxAverangeWeight > 0 && item.Warehouse_LotItem.BoxAverangeWeight != null)
                    {
                        TotalCurrentQuantity += item.Quantity;
                        totalBoxes += item.Quantity / (decimal)item.Warehouse_LotItem.BoxAverangeWeight;
                    }

                }

                totalBoxes = decimal.Round((totalBoxes), 0, MidpointRounding.AwayFromZero);
                if (totalBoxes > 0 && TotalCurrentQuantity > 0)
                {
                    BoxAverangeWeight = (TotalCurrentQuantity / totalBoxes);
                }





                this.UMSEquals = i.SaleItem.Cat_UnitOfMeasureId_FK == i.SaleItem.Article.Cat_UnitOfMeasureId_FK;

                this.Quantity_UM_Base = (int)decimal.Round((this.QuantityToBeSupplied ?? 0) * UM_ConversionEquivalent, 0, MidpointRounding.AwayFromZero);

                if (i.SaleItem.Cat_UnitOfMeasureId_FK == i.SaleItem.Article.Cat_UnitOfMeasureId_FK)
                {
                    if (BoxAverangeWeight != null && BoxAverangeWeight > 0)
                    {
                        this.Cases = (int)decimal.Round((this.QuantityToBeSupplied ?? 0) / (decimal)BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
                        this.Wheigth = this.QuantityToBeSupplied;

                    }

                }
                else
                {
                    if (BoxAverangeWeight != null && BoxAverangeWeight > 0)
                    {
                        this.Wheigth = (this.QuantityToBeSupplied ?? 0) * (decimal)BoxAverangeWeight;
                        this.Cases = (int)this.QuantityToBeSupplied;
                    }

                }

                if (i.PickingListItem.PickingItem_DataLabel.Any())
                {
                    this.IsManual = false;
                }

                if (i.PickingListItem.PickingList.Sale.Company.CompanySystemAlteration.RequiredBoxesAtRecepcion && i.PickingListItem.QuantityCases > 0)
                {
                    this.Cases = (int)i.PickingListItem.QuantityCases;
                }
            }
        }

        public InvoiceItem_ItemVM()
        {

        }

        public Warehouse_LotItem GetLotItemParent(Warehouse_LotItem wli)
        {
            if (wli.Warehouse_LotItem_Parent != null)
            {
                var Parent = GetLotItemParent(wli.Warehouse_LotItem_Parent);
                return Parent;
            }
            else
                return wli;
        }

        public class Lot_Pedimento
        {
            public string Lot { get; set; }
            public string Folio_PO { get; set; }
            public string Pedimento { get; set; }
        }
    }
}