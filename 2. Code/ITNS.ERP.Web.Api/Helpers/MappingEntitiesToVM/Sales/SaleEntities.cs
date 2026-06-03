using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Sales
{
    public static class SaleEntities
    {
        public static void NewSale(this Sale o, ViewModels.Sale.SaleFullIFields VM,  int UserId, bool create, int CompanyId)
        {
            
            o.WHS_WarehouseId_FK = VM.WHS_WarehouseId.Value;
            //o.PurchaseOrder = VM.PurchaseOrder;
            o.Cat_IncotermId_FK = 2;//VM.IncotermId.Value;
            o.Cat_CustomerShipToId_FK = VM.CustumerShiptoId.Value;
            o.Cat_PaymentTermsId_FK = 2;// VM.PaymentTermId.Value;
            o.CommitmentDate = VM.RequiredDate.Value;// VM.CommitmentDate.Value;
            o.Observations = "";// VM.Observations;
            o.ObservationsForCustomer = "";// VM.ObservationsForCustomer;
            o.Cat_CompanyId_FK = CompanyId;
            o.SendMail = false;
            o.SA_StatusId_FK = 1;
            
            o.SaleReference = false;

            o.PurchaseOrder = VM.PurchaseOrderCustomer;

            if (create)
            {
                o.Sys_TypeSaleId_FK = 1;
                o.Folio = 0;
                o.Cat_CustomerId_FK = VM.CustomerId.Value;
                o.Cat_CurrencyId_FK = 1;// VM.CurrencyId.Value;
                o.DateExchangeRate = DateTime.Now;// VM.LastExchangeRate.Value;
                o.ExchangeRate = 1;// VM.ExchangeRate.Value;
                o.IVA = 0;// VM.ZeroRate == true ? 0 : VM.IVA.Value;
                o.Created_User = UserId;
                o.Created_Date = DateTime.Now;
                o.ZeroRate =  VM.ZeroRate;  
                
            }
            else
            {
                o.Modified_User = UserId;
                o.Modified_Date = DateTime.Now;
            }

            ICollection<SaleItem> items = new List<SaleItem>();
            if (VM.Items != null)
            {
                int Count = 1;
                foreach (var item in VM.ItemsFull)
                {
                    SaleItem _item = new SaleItem
                    {
                        SA_SaleId_FK = o.Id,
                        Cat_ArticleId_FK = item.ArticleId.Value,
                        LastPrice = 0,// item.LastPrice.Value;
                        Index = Count,
                        Produce = true,//item.Produce,
                        Quantity = item.Amount.Value,
                        UnitPrice = item.UnitPrice.Value,
                        Comments = item.Description,//item.Comments,
                        Cat_UnitOfMeasureId_FK = item.UnitOfMeasureId.Value,
                        QuantityInvoiced = 0,
                        RequiredDate =(item.RequiredDate==null? VM.RequiredDate.Value:item.RequiredDate.Value),
                        FreePrice = false,//item.FreePrice,
                        ZeroRate =o.ZeroRate
                    };

                    if (create)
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

                    Count++;
                }
                o.SaleItem = items;
            }

        }
    }
}