using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class ReceptionEntities
    {
        public static void AddReception(this Reception r, ReceptionVM vm, int CompanyId, int Folio, bool IntegratedCost, int UserId)
        {
            r.Cat_CompanyId_FK = CompanyId;
            r.Folio = Folio;
            r.PO_PurchaseOrderId_FK = vm.PurchaseOrderId;
            r.ExchangeRate = vm.ExchangeRate;
            r.Closed = !IntegratedCost;
            r.Cancel = false;

            if (vm.Foreign)
                r.PPInvoice_PedimentoId_FK = vm.PedimentoId;
                //r.Pedimento = vm.Pedimento;
                  
            r.Created_User = UserId;
            r.Created_Date = DateTime.Now;
            r.Draft = vm.SaveAsDraft;
        }

        public static void AddReception(this Reception r, ReceptionVM vm, int CompanyId, int Folio, bool IntegratedCost, int UserId, bool Create)
        {
            r.Cat_CompanyId_FK = CompanyId;
          
            r.PO_PurchaseOrderId_FK = vm.PurchaseOrderId;
            r.ExchangeRate = vm.ExchangeRate;
            r.Closed = false;
            r.Cancel = false;
            r.Comments = vm.Comments;

            if (vm.Foreign)
                r.PPInvoice_PedimentoId_FK = vm.PedimentoId;



            ICollection<ReceptionItem> Items = new List<ReceptionItem>();
            vm.Item.ForEach(item =>
            {
                var ri = new ReceptionItem
                {
                    PO_PurchaseOrderItemId_FK = item.PurchaseOrderItemId,
                    //ri.WHS_WarehouseLotItemId_FK = WarehouseLotItemId;
                    Delivered = 0,
                    ToDeliver = item.ToDeliver,
                    ToReceive = item.LstItemManifiesto?.Sum(a=>a.BultosCajas)??0,
                    Observations = item.Observations,
                    NoSerialized = item.NoSerie ?? "",
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                };

                var manifiestos =new List< ReceptionItemManifiesto>();
                item.LstItemManifiesto?.ForEach(manifiesto => manifiestos.Add(new ReceptionItemManifiesto()
                {
                    CatArticle_ItemId_FK=manifiesto.ItemId.Value,
                    NumberPallet=manifiesto.Index.Value,
                    NumberBox=manifiesto.BultosCajas.Value,
                    GrossWeight=manifiesto.KgBrutos.Value,
                    NetWeight=manifiesto.KgNetos.Value,
                    PalletWeight=manifiesto.PesoTarima.Value,
                    BoxAverangeWeight=manifiesto.KGPromedioCaja.Value,
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                }));
                ri.ReceptionItemManifiesto = manifiestos;
                Items.Add(ri);
            });
            r.ReceptionItem = Items;


            if (Create)
            {  
                r.Folio = Folio;
                r.Created_User = UserId;
                r.Created_Date = DateTime.Now;
            }
            else
            {
                r.Modified_Date = DateTime.Now;
                r.Modified_User = UserId;
            }


            
        }

        public static void CloseReception(this Reception r, int UserId)
        {
            r.Closed = true;

            r.Modified_User = UserId;
            r.Modified_Date = DateTime.Now;
        }

        public static void AddReceptionItem(this ReceptionItem ri, ReceptionItemVM vm, int ReceptionId, int? WarehouseLotItemId, int UserId)
        {
            ri.RE_ReceptionId_FK = ReceptionId;
            ri.PO_PurchaseOrderItemId_FK = vm.PurchaseOrderItemId;
            ri.WHS_WarehouseLotItemId_FK = WarehouseLotItemId;
            ri.Delivered = vm.Delivered;
            ri.ToDeliver = vm.ToDeliver;
            ri.ToReceive = vm.ToReceive.Value;
            ri.Observations = vm.Observations;
            ri.NoSerialized = vm.NoSerie ?? "";
            ri.Created_User = UserId;
            ri.Created_Date = DateTime.Now;
            ri.SurplusQuantity = vm.SurplusQuantity ?? 0;
            ri.ExpirationDate = vm.ExpireDate;
            ri.PackingDate = vm.PackingDate;
            ri.QtyCases = vm.QuantityCases;

            if (vm.ItemBarcodeData != null && vm.ItemBarcodeData.Count>0)
            {
                ri.ReceptionItem_DataLabel = vm.ItemBarcodeData.Select(a => new ReceptionItem_DataLabel()
                {
                    Weight = a.Weight ?? 0m,
                    ProductionDate = a.ProductionDate ?? DateTime.Now,
                    ValueLabel = a.ItemBarCode,
                    Created_Date=DateTime.Now,
                    Created_User=UserId
                }).ToList();


            }
        }

        public static void AddReception(this Reception r, ReceptionsManifiestoVM vm, int CompanyId, int Folio, bool IntegratedCost, int UserId)
        {
            r.Cat_CompanyId_FK = CompanyId;
            r.Folio = Folio;
            r.PO_PurchaseOrderId_FK = vm.PurchaseOrderId;
            r.ExchangeRate = vm.ExchangeRate;
            r.Closed = !IntegratedCost;
            r.Cancel = false;

            if (vm.Foreign)
                r.PPInvoice_PedimentoId_FK = vm.PedimentoId;
            //r.Pedimento = vm.Pedimento;

            r.Created_User = UserId;
            r.Created_Date = DateTime.Now;
        }

    }
}