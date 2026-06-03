using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales
{
    public static class SaleEntities
    {
        public static void NewSale(this Sale o, SaleVM VM, int Folio, decimal ExchangeRate, int UserId, bool create,int CompanyId)
        {
            
            o.WHS_WarehouseId_FK = VM.WHS_WarehouseId.Value;
            o.PurchaseOrder = VM.PurchaseOrder;
            o.Cat_IncotermId_FK = VM.IncotermId.Value;
            o.Cat_CustomerShipToId_FK = VM.CustomerShipToId.Value;
            o.Cat_PaymentTermsId_FK = VM.PaymentTermId.Value;
            o.CommitmentDate = VM.CommitmentDate.Value;
            o.Observations = VM.Observations;
            o.ObservationsForCustomer = VM.ObservationsForCustomer;
            o.Cat_CompanyId_FK = CompanyId;
            o.SendMail = false;
            o.SA_StatusId_FK = 1;
           
            o.SaleReference = VM.SaleReference;
            o.SaleReferenceId_FK = VM.SaleReferenceId;

            o.SellerId_FK = VM.SellerId;
            o.OrderReference = VM.OrderReference;
            if (VM.OrderReference)
                o.PursherOrderId_FK = VM.PursherOrderId;
            else
                o.PursherOrderId_FK = null;

            if (VM.Sys_TypeTaxeId == 2)
                VM.IVA = 0;
            o.ExtraData = VM.ExtraData;
            o.Reference = VM.Reference; 
            if (create)
            {
                o.Folio = Folio;
                o.Cat_CustomerId_FK = VM.CustomerId.Value;
                o.Cat_CurrencyId_FK = VM.CurrencyId.Value;
                o.DateExchangeRate = VM.LastExchangeRate.Value;
                o.ExchangeRate = VM.ExchangeRate.Value;
                o.IVA =VM.ZeroRate==true?0:VM.IVA.Value;
                o.Created_User = UserId;
                o.Created_Date = VM.DateOrder!=null? (DateTime)VM.DateOrder: DateTime.Now;
                o.ZeroRate = VM.ZeroRate;
                o.Sys_TypeSaleId_FK = (int)EnumTypeSales.PedidoArticulo;

                if (VM.Manifiesto)
                {
                    if (o.Sale_ManifiestoDiscount == null)
                        o.Sale_ManifiestoDiscount = new Sale_ManifiestoDiscount();

                    o.Sys_TypeSaleId_FK = (int)EnumTypeSales.ManifiestoSalida;
                    o.Sale_ManifiestoDiscount.Created_Date = DateTime.Now;
                    o.Sale_ManifiestoDiscount.Created_User = UserId;
                }
                
            }
            else
            {
                o.Modified_User = UserId;
                o.Modified_Date = DateTime.Now;

                if (VM.Manifiesto)
                {
                    o.Sale_ManifiestoDiscount.Modified_Date = DateTime.Now;
                    o.Sale_ManifiestoDiscount.Modified_User = UserId;
                }
            }

            ICollection<SaleItem> items = new List<SaleItem>();
            if (VM.SaleItemVM != null)
            {
                int Count = 1;
                foreach (var item in VM.SaleItemVM)
                {
                    SaleItem _item = new SaleItem
                    {
                        SA_SaleId_FK = o.Id,
                        Cat_ArticleId_FK = item.ArticleId.Value,
                        LastPrice = 0,// item.LastPrice.Value;
                        Index = Count,
                        Produce = item.Produce,
                        Quantity = item.Amount.Value,
                        UnitPrice = item.UnitPrice.Value,
                        Comments = item.Comments??"",
                        Cat_UnitOfMeasureId_FK = item.UnitOfMeasureId.Value,
                        QuantityInvoiced = 0,
                        RequiredDate = item.RequiredDate==null?VM.CommitmentDate.Value:item.RequiredDate.Value,
                        FreePrice = item.FreePrice,
                        ZeroRate = VM.ZeroRate,
                        Created_Date=DateTime.Now,
                        Created_User=UserId,
                        QuantityCases=item.Cases
                        
                    };

                    //if (create)
                    //{

                    //    _item.Created_User = UserId;
                    //    _item.Created_Date = DateTime.Now;
                    //}
                    //else
                    //{
                    //    _item.Modified_Date = DateTime.Now;
                    //    _item.Modified_User = UserId;

                    //}
                    items.Add(_item);

                    Count++;
                }
                o.SaleItem = items;
            }


            if (VM.Manifiesto)
            {
                


                ICollection<Sale_ManifiestoDiscountItems> LstDiscount = new List<Sale_ManifiestoDiscountItems>();

                if (VM.Lst_ManifiestoDiscountsVM != null)
                {
                    VM.Lst_ManifiestoDiscountsVM.ToList().ForEach(discount => LstDiscount.Add(new Sale_ManifiestoDiscountItems()
                    {
                        Cat_DiscountId_FK = discount.Cat_DiscountId.Value,
                        Percentage = discount.Percentage,
                        Value = discount.Value.Value,
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    }));
                }
             

                o.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems = LstDiscount;
                o.Sale_ManifiestoDiscount.TotalAmountDiscount = LstDiscount.Where(a => a.Percentage == false).Sum(a => a.Value);
                o.Sale_ManifiestoDiscount.TotalAmountPersentage = LstDiscount.Where(a => a.Percentage).Sum(a => a.Value);

               

            }
        }

        public static void NewSale(this Sale s, SaleProjectVM vm, int CompanyId, int Folio, decimal RetentionRate, int UserId, bool New)
        {
            s.Cat_CompanyId_FK = CompanyId;
            s.CommitmentDate = vm.CommitmentDate.Value;
            s.WHS_WarehouseId_FK = vm.WarehouseId.Value;
            s.Cat_CustomerId_FK = vm.CustomerId.Value;
            s.IVA = vm.IVA.Value;
            s.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            s.ExchangeRate = vm.ExchangeRate;
            s.DateExchangeRate = vm.DateExchangeRate;
            s.Cat_PaymentTermsId_FK = vm.PaymentTermsId.Value;
            s.Cat_IncotermId_FK = vm.IncotermId.Value;
            s.Cat_CustomerShipToId_FK = vm.CustomerShipToId.Value;
            s.Observations = vm.RequestOffer;
            s.ObservationsForCustomer = vm.ProjectName;
            s.ResponsibleClient = vm.ResponsibleClient;
            s.SendMail = false;

            //if (vm.Foreign.Value)
            //{
            //    s.Retention = null;
            //    s.Cat_ValueTaxesId_FK = null;
            //}
            //else
            //{
            //    s.Retention = vm.Retention;
            //    if (vm.Retention.Value)
            //    {
            //        s.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;
            //        s.RetentionRate = RetentionRate;
            //    }   
            //}

            if (New)
            {
                s.Folio = Folio;
                s.SA_StatusId_FK = 0;
                s.Sys_TypeSaleId_FK = 2;

                #region Add Concept
                ICollection<Sale_ProjectConcept> Concepts = new List<Sale_ProjectConcept>();
                foreach (var item in vm.Concept)
                {
                    Concepts.Add(new Sale_ProjectConcept()
                    {
                        SA_SaleId_FK = s.Id
                        ,Index = item.Index
                        ,Name = item.Name
                        ,Description = item.Description
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                }

                s.Sale_ProjectConcept = Concepts;
                #endregion

                s.Created_User = UserId;
                s.Created_Date = DateTime.Now;
            }
            else
            {
                s.Modified_User = UserId;
                s.Modified_Date = DateTime.Now;
            }
        }

        public static void NewSale(this Sale s, InternalOrderVM vm, Customer c, int Folio, int UserId, bool New)
        {
            s.CommitmentDate = vm.CommitmentDate.Value;
            s.Observations = vm.Observations;

            ICollection<SaleItem> items = new List<SaleItem>();
            if (vm.Item != null)
            {
                int Count = 1;
                foreach (var item in vm.Item)
                {
                    SaleItem _item = new SaleItem
                    {
                        SA_SaleId_FK = s.Id
                        ,Cat_ArticleId_FK = item.ArticleId.Value
                        ,LastPrice = 0
                        ,Index = Count
                        ,Produce = true
                        ,Quantity = item.Quantity.Value
                        ,UnitPrice = 0
                        ,Comments = item.Comments
                        ,Cat_UnitOfMeasureId_FK = item.UMId.Value
                        ,QuantityInvoiced = 0
                        ,RequiredDate = item.RequiredDate.Value
                        ,FreePrice = false
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    };

                    items.Add(_item);

                    Count++;
                }
                s.SaleItem = items;
            }

            if (New)
            {
                s.Cat_CompanyId_FK = c.Cat_CompanyId_FK;
                s.Folio = Folio;
                s.SA_StatusId_FK = 1;
                s.Sys_TypeSaleId_FK = 3;

                s.WHS_WarehouseId_FK = vm.WarehouseId.Value;
                s.Cat_CustomerId_FK = c.Id;
                s.Cat_CurrencyId_FK = c.Cat_CurrencyId_FK.Value;
                s.ExchangeRate = c.Currency.ExchangeRate;
                s.DateExchangeRate = c.Currency.Modified_Date == null ? c.Currency.Created_Date : c.Currency.Modified_Date.Value;
                s.Cat_PaymentTermsId_FK = c.Cat_PaymentTermsId_FK.Value;
                s.PurchaseOrder = "";
                s.Cat_IncotermId_FK = c.Cat_IncotermId_FK.Value;
                s.Cat_CustomerShipToId_FK = c.CustomerShipTo.FirstOrDefault().Id;
                
                s.IVA = 16;

                s.Created_User = UserId;
                s.Created_Date = DateTime.Now;
            }
            else
            {
                s.Modified_User = UserId;
                s.Modified_Date = DateTime.Now;
            }
        }

        public static void AuthorizeCustomerRequest(this Sale o, SaleVM VM, int UserId)
        {
            o.SA_StatusId_FK =  VM.StatusId.Value;
            o.Authorized_Admin_UserId_FK = UserId;
            o.Authorized_Date = DateTime.Now;
            o.Authorized_Comments = VM.CommentsAuthorization;
            o.Modified_User = UserId;
            o.Modified_Date = DateTime.Now;
        }

        public static void AuthorizeSale(this Sale o, InternalOrderVM vm, int UserId)
        {
            if (vm.Status == true)
                o.SA_StatusId_FK = 2;
            else
                o.SA_StatusId_FK = 3;

            o.Authorized_Admin_UserId_FK = UserId;
            o.Authorized_Date = DateTime.Now;
            o.Authorized_Comments = vm.CommentsAuthorization;

            o.Modified_User = UserId;
            o.Modified_Date = DateTime.Now;
        }

        public static void AuthorizeProject(this Sale s, SaleProjectVM vm, int ArticleId, int UnitOfMeasureId, int UserId)
        {
            if (vm.Status.Value)
            {
                s.SA_StatusId_FK = 2;

                s.PurchaseOrder = vm.PurchaseOrder;
                s.ProfitPercentage = vm.ProfitPercentage.Value;
                s.Observations = vm.RequestOffer;
                s.ObservationsForCustomer = vm.ProjectName;

                s.Authorized_Admin_UserId_FK = UserId;
                s.Authorized_Date = DateTime.Now;
            }
            else
                s.SA_StatusId_FK = 3;

            s.Authorized_Comments = vm.CommentsAuthorization;

            s.Modified_User = UserId;
            s.Modified_Date = DateTime.Now;

            #region Add SaleItem

            ICollection<SaleItem> items = new List<SaleItem>()
            {
                new SaleItem()
                {
                    SA_SaleId_FK = s.Id
                    ,Cat_ArticleId_FK = ArticleId
                    ,LastPrice = 0
                    ,Index = 0
                    ,Produce = true
                    ,Quantity = 1
                    ,UnitPrice = 0
                    ,Comments = ""
                    ,Cat_UnitOfMeasureId_FK = UnitOfMeasureId
                    ,QuantityInvoiced = 0
                    ,RequiredDate = s.CommitmentDate
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                }
            };

            s.SaleItem = items;

            #endregion
        }

        public static void AddProjectConcept(this Sale_ProjectConcept spc, int SaleId, int Index, string Name, string Description, int UserId, bool New)
        {
            if (New)
            {
                spc.SA_SaleId_FK = SaleId;

                spc.Created_User = UserId;
                spc.Created_Date = DateTime.Now;
            }
            else
            {
                spc.Modified_User = UserId;
                spc.Modified_Date = DateTime.Now;
            }
            
            spc.Index = Index;
            spc.Name = Name;
            spc.Description = Description;
        }

        public static void AddProjectConceptItem(this Sale_ProjectConceptItem spci, SaleProjectItemVM vm, int SaleId, int UserId)
        {
            spci.SA_ProjectConcepId_FK = vm.ConcepId.Value;
            spci.Index = vm.Index;
            spci.Name = (vm.Name ?? "");
            spci.ArticlefromCatalog = vm.ArticlefromCatalog;
            spci.Cat_ArticleId_FK = (vm.ArticlefromCatalog ? vm.ArticleId : null);

            spci.Cat_UnitOfMeasureId_FK = vm.UnitOfMeasureId.Value;
            spci.Quantity = vm.Quantity.Value;
            spci.CurrentQuantity = vm.Quantity.Value;
            spci.UnitPrice = vm.UnitPrice.Value;
            spci.SubTotal = vm.Quantity.Value * vm.UnitPrice.Value;

            spci.Created_User = UserId;
            spci.Created_Date = DateTime.Now;
        }

        public static void AddProjectConceptItem(this Sale_ProjectConceptItem spci, Sale_ProjectConceptItem vm, int ConcepId, int UserId)
        {
            spci.SA_ProjectConcepId_FK = ConcepId;
            spci.Index = vm.Index;
            spci.Name = (vm.Name ?? "");
            spci.ArticlefromCatalog = vm.ArticlefromCatalog;
            spci.Cat_ArticleId_FK = (vm.ArticlefromCatalog ? vm.Cat_ArticleId_FK : null);


            spci.Cat_UnitOfMeasureId_FK = vm.Cat_UnitOfMeasureId_FK;
            spci.Quantity = vm.Quantity;
            spci.CurrentQuantity = vm.Quantity;
            spci.UnitPrice = vm.UnitPrice;
            spci.SubTotal = vm.Quantity * vm.UnitPrice;

            spci.Created_User = UserId;
            spci.Created_Date = DateTime.Now;
        }



        //public static void AuthorizeCustomerRequestItem(this CustomerRequestItems crq, CustomerRequestItemsVM criVM, int UserId)
        //{
        //    crq.Price = criVM.Price;
        //    crq.LastPrice = criVM.SuggestedPrice.Value;
        //    crq.Modified_User = UserId;
        //    crq.Modified_Date = DateTime.Now;
        //}
        /*
        public static void SendMail(this CustomerRequest p, bool SendMail)
        {
            p.SendMail = SendMail;
        }

        public static void CancelCustomerRequest(this CustomerRequest p, CustomerRequestVM poVM, int UserId)
        {
            p.Cancelled = poVM.Cancelled;
            p.CommentsCancellation = poVM.CommentsCancellation;
            p.Modified_User = UserId;
            p.Modified_Date = DateTime.Now;
        }

        public static void InvoiceCustomerRequest(this CustomerRequest cR, bool Invoiced, decimal amountInvoice)
        {
            cR.Invoiced = Invoiced;

        }
        public static void InvoiceCustomerRequestItem(this CustomerRequestItems requestItems, bool invoice, decimal amountToInvoice)
        {
            requestItems.Invoiced = invoice;
            requestItems.AmountInvoiced = amountToInvoice;
        }
        public static void InvoiceRemission(this RemissionMaterial remission, bool invoive)
        {
            remission.Invoiced = invoive;
        }

        public static void InvoiceRemissionItems(this RemissionMaterialtems Items, bool invoice, decimal amountToInvoice)
        {
            Items.Invoiced = invoice;
            Items.AmountInvoiced = amountToInvoice;
        }
        */
    }
}