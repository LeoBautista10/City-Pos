using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingListScannerVM
    {
        public int? Id { get; set; }
        public string PILFolio { get; set; }
        public string SaleFolio { get; set; }
        public string Seller { get; set; }
        public DateTime DateOrder { get; set; }
        public string Warehouse { get; set; }
        public   string Customer { get; set; }
        public string Incoterm { get; set; }
        public string CustomerShipTo { get; set; }
        public DateTime DateRequired { get; set; }
        public string Observations { get; set; }
        public string ObservationForCostumer { get; set; }
        public string ObservationPIL { get; set; }
        public decimal? QuantityBaseInventory { get; set; }
        public List<PickingListScannerItemVM> Item { get; set; }

        public int? LotItemFolio { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Weight { get; set; }

        public bool AutomaticInvoice { get; set; }
        public bool RequiredTransferInvoice { get; set; }
        public int IncotermId { get; set; }

        public int? cmbProvider { get; set; }
        public List<PakingBoxVM> PakingBox { get; set; }
        public InvoiceTransferInformationVM InvoiceTransferInformationVM { get; set; }
        public bool SuspendedCustomer { get; set; }

        public PickingListScannerVM(Model.PickingList pil)
        {
            this.Id = pil.Id;
            this.PILFolio = string.Format("{0}{1}", pil.Sale.Company.CompanyStartFolio.PrefixPickingList, pil.Folio);
            this.SaleFolio = string.Format("{0}{1}"
                , pil.Sale.Company.CompanyStartFolio.PrefixSale
                , pil.Sale.Folio
                );
            this.Seller = pil.Sale.User_Created_User.FullName;
            this.DateOrder = pil.Sale.Created_Date;
            this.Warehouse = string.Format("{0} | {1}"
                , pil.Sale.Warehouse.Code
                , pil.Sale.Warehouse.Name
                );
            this.Customer = string.Format("{0} | {1}"
                , pil.Sale.Customer.Code
                , pil.Sale.Customer.Name
                );
            this.IncotermId = pil.Sale.Cat_IncotermId_FK;

            this.Incoterm = string.Format("{0} | {1}"
                , pil.Sale.Incoterm.Code
                , pil.Sale.Incoterm.Name
                );

            this.CustomerShipTo = string.Format("{0}"
                , pil.Sale.CustomerShipTo.Name
                );
            this.DateRequired = pil.Sale.CommitmentDate;
            this.Observations = pil.Sale.Observations;
            this.ObservationForCostumer = pil.Sale.ObservationsForCustomer;
            this.ObservationPIL = pil.Observations;

            List<PickingListScannerItemVM> Item = new List<PickingListScannerItemVM>();
            if (pil.PickingListItem != null)
            {

                foreach (var pilItem in pil.PickingListItem)
                {

                    decimal ConversionEquivalent = 1;

                    var UM_Base = pilItem.SaleItem.Article.Cat_UnitOfMeasureId_FK;
                    var Um_ConvertId = pilItem.SaleItem.Cat_UnitOfMeasureId_FK;

                    if (UM_Base != Um_ConvertId)
                    {
                        Model.UnitOfMeasureConversion Um_Conversion = null;
                        if (pilItem.SaleItem.Article.UnitOfMeasureConversionByItem.Any())
                        {
                            var Conversion = pilItem.SaleItem.Article.UnitOfMeasureConversionByItem.Where(a => a.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == Um_ConvertId)
                                                                .FirstOrDefault();
                            if (Conversion != null)
                                Um_Conversion = Conversion.UnitOfMeasureConversion;
                        }

                        if (Um_Conversion == null)
                        {

                            var Conversion = pilItem.SaleItem.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Convert_UnitOfMeasureId_FK == Um_ConvertId)
                                                                                                 .FirstOrDefault();

                            if (Conversion != null)
                                Um_Conversion = Conversion;
                        }


                        if (Um_Conversion != null)
                            ConversionEquivalent = Um_Conversion.Equivalent;
                    }
               
                        
                          
                        
                    
                    //pilItem.ArticleItem.Cat_UnitOfMeasureId_FK
                    if (pilItem.PickingListItemLot != null)
                        foreach (var pilLot in pilItem.PickingListItemLot)
                            Item.Add(new PickingListScannerItemVM(pilLot, ConversionEquivalent));
                }
            }

            

            this.Item = Item.OrderBy(o => o.Ubication).ToList();

            this.AutomaticInvoice = pil.Sale.Company.CompanySystemAlteration.AutomaticInvoice && pil.Sale.Customer.AutomaticInvoice;

            this.RequiredTransferInvoice = this.AutomaticInvoice && pil.Sale.Incoterm.Code == "TP";

            if (this.RequiredTransferInvoice)
            {
                if (pil.Sale.IdentificacionVehicular != null)
                {
                    this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM()
                    {
                        //AutoTransporteId=
                        IdentificacionVehicularId = pil.Sale.IdentificacionVehicular.Id,
                        SeguroId = pil.Sale.IdentificacionVehicular.Cat_SegurosId_FK,
                        TiposFiguraTransporteId = pil.Sale.IdentificacionVehicular.TiposFiguraId_FK
                    };

                }
            }

            this.PakingBox = new List<PakingBoxVM>();

            foreach (var b in pil.PackingBox)
            {
                this.cmbProvider = b.ProviderId_FK;
                PakingBox.Add(new PakingBoxVM(b));

            }
            foreach (var b in PakingBox.Where(w=> w.StatusId!=3).SelectMany(s=> s.Picking))
            {
                if (Item.Any(a => a.LotItemFolio == b.LotItemFolioBox))
                {
                    Item.Single(a => a.LotItemFolio == b.LotItemFolioBox).Quantity -= b.AddQuantity;
                }
            }


            this.SuspendedCustomer = pil.Sale.Customer.Suspended;
        }

        public PickingListScannerVM() { }
    }
}