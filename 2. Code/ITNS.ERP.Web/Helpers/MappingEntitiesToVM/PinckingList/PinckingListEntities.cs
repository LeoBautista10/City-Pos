using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.PickingList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.PinckingList
{
    public static class PinckingListEntities
    {
        public static void NewPinckingListV2(this PickingList P, PickingListVM VM, int Folio, int UserId, bool Create, bool PickingListUnified=false)
        {
            P.SA_SaleId_FK = VM.SA_SaleId.Value;
            P.Observations = VM.PiL_Observations;

            P.ProjectSale_InternalObservations = VM.ProjectSale_InternalObservations;
            P.ProjectSale_Terms = VM.ProjectSale_Terms;
            P.AutomaticInvoiced = false;
            P.Cat_TransitId_FK = VM.Cat_TransitId;
            P.ItsADraft = VM.SaveAsDraft;
            
            if (Create)
            {
                P.Folio = Folio;
                P.Created_User = UserId;
                P.Created_Date = DateTime.Now;
                P.SA_StatusId_FK = 100;
                P.ReservedItems = VM.ItemsReserved;

                //se finaliza el picking de manera automatica(picking unificado)
                if (PickingListUnified)//PickingList Unificado
                {
                    P.SA_StatusId_FK = 110;
                    P.Modified_Date = DateTime.Now;
                    P.Modified_User = UserId;
                }
            }
            else
            {
                P.Modified_User = UserId;
                P.Modified_Date = DateTime.Now;
            }
        }
        public static void NewPinckingList(this PickingList P, PickingListVM VM,int Folio, int UserId, bool Create)//APLICA SOLO A mANIFIESTO
        {
            P.SA_SaleId_FK = VM.SA_SaleId.Value;
            P.Observations = VM.PiL_Observations;
            P.AutomaticInvoiced = false;
            P.ItsADraft = false;

            ICollection<PickingListItem> Items = new List<PickingListItem>();

            foreach(var item in VM.Lst_PickingListItem.Where(a=>a!=null))

            {
                PickingListItem NewItem = new PickingListItem
                {
                    SA_SaleItemId_FK = item.SA_SaleItemId.Value,
                    DateOfDelivery = VM.DateRequired,
                    AlternateInvoiceText = false,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                };

                ICollection<PickingListItemManifiesto> lstManifiesto = new List<PickingListItemManifiesto>();

                if (item.LstItemManifiesto!=null && item.LstItemManifiesto.Count>0)
                {
                    foreach (var manifiesto in item.LstItemManifiesto)
                        lstManifiesto.Add(
                                                  new PickingListItemManifiesto()
                                                  {
                                                      NumberPallet = manifiesto.Index.Value,
                                                      CatArticle_ItemId_FK = manifiesto.ItemId.Value,
                                                      NumberBox = manifiesto.BultosCajas.Value,
                                                      GrossWeight = manifiesto.KgBrutos.Value,
                                                      NetWeight = manifiesto.KgNetos.Value,
                                                      PalletWeight = manifiesto.PesoTarima.Value,
                                                      BoxAverangeWeight = manifiesto.KGPromedioCaja.Value,
                                                      Created_Date = DateTime.Now,
                                                      Created_User = UserId,
                                                  });

                }

                NewItem.AssortedQuantity = lstManifiesto.Sum(a => a.NumberBox);
                NewItem.PickingListItemManifiesto = lstManifiesto;
                Items.Add(NewItem);

            }
            P.PickingListItem = Items;

            if (Create)
            {
                P.Folio = Folio;
                P.Created_User = UserId;
                P.Created_Date = DateTime.Now;
                P.SA_StatusId_FK = 100;

                

            }
            else
            {
                P.Modified_User = UserId;
                P.Modified_Date = DateTime.Now;
            }

            if (VM.SaveSend)
                P.SA_StatusId_FK = 110;
            
        }

        public static void NewPickingListItem(this PickingListItem item, PickingListItemVM vm, int UserId, bool Create, bool PickingListUnified=false)
        {
            // item.Pil_PickingListId_FK = vm.Id.Value;//
            item.SA_SaleItemId_FK = vm.SA_SaleItemId.Value;
            item.Kit = vm.Kit;
            
            if (vm.Kit)
                item.Cat_ArticleKitItemId_FK = vm.ArticleId.Value; 
            
            item.Quantity = vm.QuantityPickingList.Value;
            item.Observations = vm.Observations;
            item.DateOfDelivery = vm.PickingDate;
            item.AlternateInvoiceText = false;
            item.QuantityCases = vm.Cases;

            if (Create)
            {
                item.Created_User = UserId;
                item.Created_Date = DateTime.Now;

                if (PickingListUnified)//PickingList Unificado
                {
                    ///aqui se surte el picking 
                    item.AssortedQuantity = vm.QuantityPickingList.Value;
                    item.Modified_Date = DateTime.Now;
                    item.Modified_User = UserId;
                }

                if (vm.ItsInventory == false)
                {
                    item.AssortedQuantity = vm.QuantityPickingList.Value;
                }
            }
            else
            {
                item.Modified_Date = DateTime.Now;
                item.Modified_User = UserId;
            }

            if (vm.Lst_DataLabelVM != null && vm.Lst_DataLabelVM.Count>0)
            {
                item.PickingItem_DataLabel = vm.Lst_DataLabelVM.Select(a => new PickingItem_DataLabel()
                {
                    PIl_PickingItemId_FK=item.Id,
                    Weight=a.Weight,
                    ProductionDate=a.ProductionDate,
                    ValueLabel=a.ItemBarCode,
                    Created_Date=DateTime.Now,
                    Created_User=UserId,
                    Pallet=a.Pallet
                }).ToList();

                item.QuantityCases = vm.Lst_DataLabelVM.Count;  // este guardrar las cajas que se registren con el scanner
            }
        }

        
        public static void ChangeStatusPinckingList(this PickingList P, int StatusId, int UserId)
        {

            P.SA_StatusId_FK = StatusId;

            P.Modified_User = UserId;
            P.Modified_Date = DateTime.Now;
        }

        public static void AcceptedPinckingListItem(this PickingListItem pli, bool Accepted, decimal AssortedQuantity, int UserId)
        {
            pli.Accepted = Accepted;

            if (Accepted)
                pli.AssortedQuantity = pli.AssortedQuantity == null ? AssortedQuantity : pli.AssortedQuantity + AssortedQuantity;
            else
            {
                pli.SaleItem.QuantityPickingList -= AssortedQuantity;
                pli.SaleItem.Sale.SA_StatusId_FK = 4;
            }

            pli.Modified_User = UserId;
            pli.Modified_Date = DateTime.Now;
        }

       

        public static void SupplyPickingList(this PickingList P, PickingListVM VM, int Folio, int UserId, bool Create)
        {

            
            P.ObservationAarehouse = VM.ObservationWarehouse;
            P.ItsADraft = false;

            if (Create)
            {
                P.Folio = Folio;
                P.Created_User = UserId;
                P.Created_Date = DateTime.Now;
                P.SA_StatusId_FK = 100;

            }
            else
            {
                P.Modified_User = UserId;
                P.Modified_Date = DateTime.Now;
            }

            ICollection<PickingListItem> items = new List<PickingListItem>();
            if (VM.Lst_PickingListItem != null)
            {
                foreach (var item in VM.Lst_PickingListItem)
                {
                    if (item.QuantityPickingList != null && item.QuantityPickingList > 0)
                    {
                        PickingListItem _item = new PickingListItem();

                        _item.Pil_PickingListId_FK = P.Id;
                        _item.SA_SaleItemId_FK = item.SA_SaleItemId.Value;
                        _item.Quantity = item.QuantityPickingList.Value;
                        _item.Observations = item.Observations;

                        if (Create)
                        {
                            _item.Created_User = UserId;
                            _item.Created_Date = DateTime.Now;
                        }
                        else
                        {
                            _item.Modified_Date = DateTime.Now;
                            _item.Modified_User = UserId;
                        }
                        items.Add(_item);

                    }
                }
                P.PickingListItem = items;
            }




        }
    }
}