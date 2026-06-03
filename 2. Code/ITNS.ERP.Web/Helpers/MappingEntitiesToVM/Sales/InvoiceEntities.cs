using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect;
using ITNS.ERP.Web.ViewModels.Invoice.Traslate;
using ITNS.ERP.Web.ViewModels.ProviderP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales
{
    public static class InvoiceEntities
    {
        public static void NewInvoice(this CFDI_Invoice C, InvoiceVM vm, ICollection<InvoiceItemVM> item, int UserId, int Folio, decimal ExchangeRate, CustomerShipTo ShipData)
        {
            C.Folio = Folio;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.Cat_CurrencyId.Value;
            C.ExchangeRate = ExchangeRate;
            //C.CAT_CreditNoteConceptId_FK = 3;
            C.Observations = vm.Observations;
            //C.Total = vm.Total.Value;
            //C.ToPay = vm.Total.Value; 
            //C.SubTotal = C.Total ;
            // C.Cat_SAT_WayToPayId_FK = vm.Cat_SAT_WayToPayId.Value;
            // C.Cat_SAT_PaymentMethodId_FK = vm.Cat_SAT_PaymentMethodId.Value; 
            C.Cat_SAT_TypeRelationId_FK = 6;//Factura generada por los traslados previos
            C.Cat_SAT_TypeDocumentId_FK = 1;///Ingreso
            C.InvoiceStatusId_FK = 1;//Creado
            C.Cat_TypeInvoiceId_FK = 1;//Factura de ingreso
            C.LastMonthExchangeRate = C.ExchangeRate;
            C.PurchaseOrder = vm.PurchaseOrder;
            C.Cat_CustomerShipToId_FK = vm.ShipTo;

            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.StartDateForCreditDays = vm.StartDateForCreditDays;
            C.Cat_SAT_UseCFDIId_FK = vm.Cat_SAT_UseCFDIId.Value;
            C.Reference = vm.Reference;
            decimal RetentionRate = 0;

            if (vm.Retention == true && !vm.ZeroRate==true)
            {
                C.Retention = vm.Retention;
                C.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;
                C.RetentionRate = vm.RetentionRate;

                RetentionRate = vm.RetentionRate.Value / 100;
            }

            decimal RetentionRateLocal = 0;
            if (vm.RetentionLocal == true && !vm.ZeroRate == true)
            {
                C.Retention_Local = vm.RetentionLocal;
                C.Cat_ValueTaxes_RL_Id_FK = vm.ValueTaxes_RL_Id.Value;
                C.RetentionRate_Local = vm.Retention_local_Rate;

                RetentionRateLocal = vm.Retention_local_Rate.Value / 100;
            }


            if (vm.Discount)
                C.DiscountRate = vm.DiscountRate;

            C.ThisInvoiceHasAnyTransferInvoice = vm.AddCfDI_Transfer;
            

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();
            foreach (var i in item)
            {
                foreach (var si in i.Lst_item_items)
                {
                    var _Item = new CFDI_InvoiceItem()
                    {
                        Quantity = si.QuantityToBeSupplied.Value
                        , Pil_PickingItemId_FK = si.Id
                        , SA_SaleItemId_FK = si.SA_SaleItemId_FK
                        , UnitPrice = si.UnitPrice.Value
                        , AverageCost = si.AverageCost.Value
                        , Cat_ArticleId_FK = si.ArticleId.Value
                        , Amount = si.Importe.Value
                        , IVA = si.Impuesto.Value
                        , Observations = si.Observation
                        , Created_User = UserId
                        , Created_Date = DateTime.Now
                        , ZeroRate = vm.ZeroRate.Value
                        , Discount = (vm.Discount ? ((vm.DiscountRate.Value * si.Importe) / 100) : null)
                         
                    }; 

                    if (!si.Inventory && vm.RetentionLocal)
                    {
                        _Item.RetentionLocalAmount = RetentionRateLocal * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));
                    }

                    _Item.RetentionAmount = RetentionRate * (_Item.Amount-(_Item.Discount==null?0:_Item.Discount.Value));

                    items.Add(_Item);
                }
            }

            C.CFDI_InvoiceItem = items;
            C.ZeroRate = vm.ZeroRate.Value;

            var Subtotal = C.CFDI_InvoiceItem.Select(a => a.Amount).Sum();

            if (vm.Discount)
            {
                var DisacountValue = (vm.DiscountRate*Subtotal)/100;
                C.DiscountAmount = DisacountValue;
                Subtotal -= C.DiscountAmount.Value;
            }

            if (vm.Foreign == true || vm.ZeroRate==true)
            {
                C.SubTotal = Subtotal;
                C.Total = Subtotal;
                C.ToPay = Subtotal;
                C.IVA = 0;
            }
            else
            {
                C.SubTotal = Subtotal;

                decimal IVA = Subtotal * C.IVA / 100;
                C.RetentionAmount = C.CFDI_InvoiceItem.Select(a => a.RetentionAmount).DefaultIfEmpty(0).Sum();
                C.RetentionAmount_Local = C.CFDI_InvoiceItem.Select(a => a.RetentionLocalAmount).DefaultIfEmpty(0).Sum();
                C.Total = Subtotal + IVA - C.RetentionAmount.Value - C.RetentionAmount_Local.Value;
                C.ToPay = C.Total;
            }

           C.ImmediateTaxCancellation = false;
            C.FromPortalC = false;
            C.InvoiceTaxSummary = vm.PDFInvoiceTaxDetail;
            

            if(vm.AddCfDI_Transfer==true && vm.WithCartaPorte==true)
            {
                if (vm.InvoiceTransferInformationVM != null)
                {
                    C.CFDI_InvoiceTransferInformation = new CFDI_InvoiceTransferInformation
                    {
                        CFDI_InvoiceId_FK = C.Id,
                        AutoTransporteId_FK = vm.InvoiceTransferInformationVM.AutoTransporteId,
                        IdentificacionVehicularId_FK = vm.InvoiceTransferInformationVM.IdentificacionVehicularId,
                        SeguroId_FK = vm.InvoiceTransferInformationVM.SeguroId,
                        RemolqueId_FK = vm.InvoiceTransferInformationVM.RemolqueId,
                        TiposFiguraTransporteId_FK = vm.InvoiceTransferInformationVM.TiposFiguraTransporteId,
                        DistanciaRecorrida = vm.InvoiceTransferInformationVM.DistanciaRecorrida,
                        Created_User =UserId,
                        Created_Date=DateTime.Now
                        
                    };

                }
            }

            if (vm.AddInvoicesToLink && vm.Lst_InvoicesRelated != null)
            {
                C.InvoiceInvoicesRelatedAP = vm.Lst_InvoicesRelated.Select(a => new CFDI_InvoiceInvoicesRelated()
                {
                    InvoiceId_AP_FK = C.Id,
                    InvoiceId_OR_FK = a.InvoiceRelatedId.Value,
                    Sys_SAT_TypeRelationId_FK = a.SAT_TypeRelationId.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                }).ToList();
            }
        }
         
        public static void NewInvoice(this CFDI_Invoice C, InvoiceVM vm, int UserId, int CompanyId, bool FromInvoiceDayly=false)
        {
            C.CurrentCfdiVersion = vm.CfdiVersion.Value;
            C.Cat_CompanyId_FK = CompanyId;
            C.IVA = vm.IVA??0;
            C.Folio = vm.Folio.Value;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.Cat_CurrencyId.Value;
            C.ExchangeRate = vm.ExchangeRate??1;
            C.Observations = vm.Observations;
            C.Cat_SAT_TypeRelationId_FK = 6;//Factura generada por los traslados previos
            C.Cat_SAT_TypeDocumentId_FK = 1;///Ingreso
            C.InvoiceStatusId_FK = 1;//Creado
            C.Cat_TypeInvoiceId_FK = 1;//Factura de ingreso

            C.LastMonthExchangeRate = C.ExchangeRate;
            C.PurchaseOrder = vm.PurchaseOrder;
            C.Cat_CustomerShipToId_FK = vm.ShipTo;

            C.Cat_PaymentTermsId_FK = vm.Cat_PaymentTermsId; //hay que quitar 
            C.Cat_SAT_UseCFDIId_FK = vm.Cat_SAT_UseCFDIId.Value;
            C.Cat_SAT_WayToPayId_FK = vm.Cat_SAT_WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.Cat_SAT_PaymentMethodId.Value;
            
        
            C.StartDateForCreditDays = vm.StartDateForCreditDays;
            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.WHS_WarehouseId_FK = vm.WarehouseId;

            decimal RetentionRate = 0;

            if (vm.Retention == true && !vm.ZeroRate == true)
            {
                C.Retention = vm.Retention;
                C.Cat_ValueTaxesId_FK = vm.ValueTaxesId.Value;
                C.RetentionRate = vm.RetentionRate;

                RetentionRate = vm.RetentionRate.Value / 100;
            }

            decimal RetentionRateLocal = 0;
            if (vm.RetentionLocal == true && !vm.ZeroRate == true)
            {
                C.Retention_Local = vm.RetentionLocal;
                C.Cat_ValueTaxes_RL_Id_FK = vm.ValueTaxes_RL_Id.Value;
                C.RetentionRate_Local = vm.Retention_local_Rate;

                RetentionRateLocal = vm.Retention_local_Rate.Value / 100;
            }


            if (vm.Discount)
                C.DiscountRate = vm.DiscountRate;

            C.ThisInvoiceHasAnyTransferInvoice = vm.AddCfDI_Transfer;


            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

            if (FromInvoiceDayly)
            {
                ICollection<Model.SA_POSInvoice> InvoicePOS = new List<SA_POSInvoice>();
                foreach (var itemPos in vm.Lst_PosItems)
                {
                    foreach (var item in itemPos.Items)
                    {
                        var _Item = new CFDI_InvoiceItem()
                        {
                            Quantity = item.QuantityToBeSupplied.Value,
                            //Pil_PickingItemId_FK = item.Id,
                            //SA_SaleItemId_FK = item.SA_SaleItemId_FK,
                            SA_POSItemId_FK=item.PosItemId,
                            UnitPrice = item.UnitPrice.Value,
                            AverageCost = 0,// item.AverageCost.Value,
                            Cat_ArticleId_FK = item.ArticleId.Value,
                            Amount = item.Importe.Value,
                            IVA = item.Impuesto.Value,
                            Observations = item.Observation,
                            Created_User = UserId,
                            Created_Date = DateTime.Now,
                            ZeroRate = vm.ZeroRate ?? false,
                           // Discount = (vm.Discount ? ((vm.DiscountRate.Value * item.Importe) / 100) : null),
                            
                        };


                        if (!item.Inventory && vm.RetentionLocal)
                        {
                            _Item.RetentionLocalAmount = RetentionRateLocal * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));
                        }

                        if (vm.Discount)
                        {
                            if (vm.DiscountRate != null)
                            {
                                _Item.Discount = ((vm.DiscountRate.Value * item.Importe) / 100);
                            }
                            else
                            {
                                if (item.Discount)
                                    _Item.Discount = item.DiscountValue;
                            }
                        }
                        
                        

                        _Item.RetentionAmount = RetentionRate * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));

                        items.Add(_Item);
                    }

                    InvoicePOS.Add(new SA_POSInvoice()
                    {
                        SA_POSId_FK = itemPos.OperationToInvoiceId.Value,
                        InvoiceId_FK = C.Id,
                        Created_Date = DateTime.Now,
                        Created_User = UserId,
                       
                    });
                }
                C.SA_POSInvoice = InvoicePOS;

            }
            else
            {
                foreach (var item in vm.Lst_items)
                {

                    var _Item = new CFDI_InvoiceItem()
                    {
                        Quantity = item.QuantityToBeSupplied.Value,
                        Pil_PickingItemId_FK = item.Id,
                        SA_SaleItemId_FK = item.SA_SaleItemId_FK,
                        SA_POSItemId_FK = item.PosItemId,
                        UnitPrice = item.UnitPrice.Value,
                        AverageCost = item.AverageCost.Value,
                        Cat_ArticleId_FK = item.ArticleId.Value,
                        Amount = item.Importe.Value,
                        IVA = item.Impuesto.Value,
                        Observations = item.Observation,
                        Created_User = UserId,
                        Created_Date = DateTime.Now,
                        ZeroRate = vm.ZeroRate.Value,
                        Discount = (vm.Discount ? ((vm.DiscountRate.Value * item.Importe) / 100) : null),
                   
                       

                    };

                    if (!item.Inventory && vm.RetentionLocal)
                    {
                        _Item.RetentionLocalAmount = RetentionRateLocal * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));
                    }
                    _Item.RetentionAmount = RetentionRate * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));

                    items.Add(_Item);


                }
            }

         

            C.CFDI_InvoiceItem = items;
            C.ZeroRate = vm.ZeroRate.Value;

            var Subtotal = C.CFDI_InvoiceItem.Select(a => a.Amount).Sum();

            if (vm.Discount)
            {




                //var DisacountValue = (vm.DiscountRate * Subtotal) / 100;
                C.DiscountAmount = items.Sum(a => a.Discount); //DisacountValue;
                Subtotal -= C.DiscountAmount.Value;
            }

            if (vm.Foreign == true || vm.ZeroRate == true)
            {
                C.SubTotal = Subtotal;
                C.Total = Subtotal;
                C.ToPay = Subtotal;
                C.IVA = 0;
            }
            else
            {
                C.SubTotal = Subtotal;

                decimal IVA = Subtotal * C.IVA / 100;
                C.RetentionAmount = C.CFDI_InvoiceItem.Select(a => a.RetentionAmount).DefaultIfEmpty(0).Sum();
                C.Total = Subtotal + IVA - C.RetentionAmount.Value;
                C.ToPay = C.Total;
            }

            C.ImmediateTaxCancellation = false;
            C.FromPortalC = false;
            C.InvoiceTaxSummary = vm.PDFInvoiceTaxDetail;


        }

        public static void NewInvoice(this CFDI_Invoice C, InvoiceTaxDirectVM vm, int UserId, ValueTaxes tax)
        {
            
            C.IVA = vm.IVA ?? 0;
            //C.Folio = vm.Folio.Value;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            C.ExchangeRate = vm.ExchangeRate ?? 1;
            C.Observations = vm.Comments;
            C.Cat_SAT_TypeRelationId_FK = 6;//Factura generada por los traslados previos
            C.Cat_SAT_TypeDocumentId_FK = 1;///Ingreso
            C.InvoiceStatusId_FK = 1;//Creado
            C.Cat_TypeInvoiceId_FK = 1;//Factura de ingreso

            C.LastMonthExchangeRate = C.ExchangeRate;
            C.PurchaseOrder = vm.PurchaseOrder;
            C.Cat_CustomerShipToId_FK = vm.ShiptoId;

            C.Cat_PaymentTermsId_FK = vm.Cat_PaymentTermsId; //hay que quitar 
            C.Cat_SAT_UseCFDIId_FK = vm.Cat_SAT_UseCFDIId.Value;
            C.Cat_SAT_WayToPayId_FK = vm.Cat_SAT_WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.Cat_SAT_PaymentMethodId.Value; 

            C.StartDateForCreditDays = DateTime.Now;//vm.StartDateForCreditDays;
            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;

            
           

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();
            ICollection<Model.SA_POSInvoice> InvoicePOS = new List<SA_POSInvoice>();


            if (vm.TypeSaleId == -5)//POS
            {
                C.InvoiceStatusId_FK = 5;//Pagada
                C.WHS_WarehouseId_FK = vm.Whs_WarehouseId;
                foreach(var POSOrPicking in vm.Lst_Items)
                {
                    foreach(var item in POSOrPicking.Items)
                    {
                        items.Add(new CFDI_InvoiceItem()
                        {
                            Quantity = item.QuantityToBeSupplied.Value,
                            Pil_PickingItemId_FK = item.PickingListId,
                            SA_SaleItemId_FK = item.SA_SaleItemId_FK,
                            SA_POSItemId_FK = item.PosItemId,
                            UnitPrice = item.Sys_TypeTaxeId == 2 ? (item.UnitPrice.Value - item.ImpuestoUnitario.Value) : item.UnitPrice.Value,
                            AverageCost = item.AverageCost ?? 0,
                            Cat_ArticleId_FK = item.ArticleId.Value,
                            Amount = item.Importe.Value,
                            IVA = item.Impuesto.Value,
                            Observations = item.Observation,
                            ZeroRate = false,
                            Created_User = UserId,
                            Created_Date = DateTime.Now,

                            CFDI_InvoiceItemTaxes = new List<CFDI_InvoiceItemTaxes> {
                                new CFDI_InvoiceItemTaxes() {
                                        ValueTaxesId_FK=vm.ValueTaxesId.Value,
                                        Value=tax.Value,
                                        Percentage=tax.Percentage,
                                        IvaValue=tax.IvaValue,
                                        Total=item.Impuesto.Value,
                                        Iva=tax.Iva,
                                        Created_User = UserId,
                                        Created_Date = DateTime.Now,
                                }
                            }
                        });
                    }

                    if (vm.TypeSaleId == -5)//POS
                    {

                        InvoicePOS.Add(new SA_POSInvoice()
                        {
                            SA_POSId_FK = POSOrPicking.OperationToInvoiceId.Value,
                            InvoiceId_FK = C.Id,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,

                        });

                    }
                }
               
            }
            else
            { 
                vm.Lst_Items.Where(w => w.ToInvoice == true).ToList().ForEach(POSOrPicking =>
                {
                    POSOrPicking.Items.ForEach(item =>
                    {
                
                        items.Add(new CFDI_InvoiceItem()
                        {
                            Quantity = item.QuantityToBeSupplied.Value,
                            Pil_PickingItemId_FK = item.PickingListId,
                            SA_SaleItemId_FK = item.SA_SaleItemId_FK,
                            SA_POSItemId_FK = item.PosItemId,
                            UnitPrice = item.Sys_TypeTaxeId == 2 ? (item.UnitPrice.Value - item.ImpuestoUnitario.Value) : item.UnitPrice.Value,
                            AverageCost = item.AverageCost ?? 0,
                            Cat_ArticleId_FK = item.ArticleId.Value,
                            Amount = item.Importe.Value,
                            IVA = item.Impuesto.Value,
                            Observations = item.Observation,
                            ZeroRate = false,
                            Created_User = UserId,
                            Created_Date = DateTime.Now,

                            CFDI_InvoiceItemTaxes = new List<CFDI_InvoiceItemTaxes> { new CFDI_InvoiceItemTaxes() {
                        ValueTaxesId_FK=vm.ValueTaxesId.Value,
                        Value=tax.Value,
                        Percentage=tax.Percentage,
                        IvaValue=tax.IvaValue,
                        Total=item.Impuesto.Value,
                        Iva=tax.Iva,

                        Created_User = UserId,
                        Created_Date = DateTime.Now,
                        } }
                        });
                    });

                    if (vm.TypeSaleId == -5)//POS
                    {

                        InvoicePOS.Add(new SA_POSInvoice()
                        {
                            SA_POSId_FK = POSOrPicking.OperationToInvoiceId.Value,
                            InvoiceId_FK = C.Id,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,

                        });

                    }
                });
            }

            C.CFDI_InvoiceItem = items;
            if (InvoicePOS.Count > 0)
                C.SA_POSInvoice = InvoicePOS;
            

         

            
            C.ZeroRate = false;

            

           
               

            C.Total = C.CFDI_InvoiceItem.Select(a => a.Amount).Sum();
            C.ToPay = C.Total;
            C.SubTotal = C.Total - C.CFDI_InvoiceItem.Select(a => a.IVA).Sum();

            C.ImmediateTaxCancellation = false;
            C.FromPortalC = false;
            C.InvoiceTaxSummary = true;// vm.PDFInvoiceTaxDetail;


        }

        public static void NewInvoiceMA(this CFDI_Invoice C, InvoiceVM vm, ICollection<InvoiceItemVM> item, int UserId, int Folio, decimal ExchangeRate)
        { 
            C.Folio = Folio;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.Cat_CurrencyId.Value;
            C.ExchangeRate = ExchangeRate;
            C.Observations = vm.Observations;
            C.Total = vm.Total.Value;
            C.ToPay = vm.Total.Value;  
            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.WHS_WarehouseId_FK = vm.WarehouseId;
            C.Cat_PaymentTermsId_FK = vm.Cat_PaymentTermsId;
            C.Cat_SAT_WayToPayId_FK = vm.Cat_SAT_WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.Cat_SAT_PaymentMethodId.Value;
            C.Cat_SAT_UseCFDIId_FK = vm.Cat_SAT_UseCFDIId.Value;
            C.CAT_CreditNoteConceptId_FK = 3;
            C.Cat_SAT_TypeRelationId_FK = 6;
            C.Cat_SAT_TypeDocumentId_FK = 1;
            C.InvoiceStatusId_FK = 1;
            C.Cat_TypeInvoiceId_FK = 5;
            C.PurchaseOrder = vm.PurchaseOrder;
            C.Cat_CustomerShipToId_FK = vm.ShipTo;
            C.LastMonthExchangeRate = C.ExchangeRate;
            C.SA_SaleReferenceId_FK = vm.OrderReference? vm.ReferenceId:null;
            C.ZeroRate = vm.ZeroRate.Value;
            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();
            foreach (var i in item)
            {
                string ImportRequestVal = "";
                if (i.ImportRequest!="" && i.ImportRequest != null)
                {
                    var Ichar = i.ImportRequest.Replace(" ","").ToCharArray();
                    ImportRequestVal = string.Format("{0}{1}  {2}{3}  {4}{5}{6}{7}  {8}{9}{10}{11}{12}{13}{14}",
                        Ichar[0],Ichar[1], Ichar[2], Ichar[3], Ichar[4], Ichar[5], Ichar[6], Ichar[7], Ichar[8], Ichar[9], Ichar[10], Ichar[11], Ichar[12], Ichar[13], Ichar[14]);

                    
                }
                items.Add(new CFDI_InvoiceItem()
                {
                    Quantity = i.QuantityToBeSupplied.Value, 
                    UnitPrice = i.UnitPrice.Value,
                    AverageCost = 0,
                    Cat_ArticleId_FK = i.ArticleId.Value,
                    Observations = i.Observation,
                    Amount = i.Importe.Value,
                    IVA = i.Impuesto ==null ? 0 : i.Impuesto.Value,
                    ImportRequest=ImportRequestVal ,
                    Created_User = UserId,
                    Created_Date = DateTime.Now,
                    RetentionAmount=i.RetentionAmount
                });
            }

            C.CFDI_InvoiceItem = items;
            C.FromPortalC = false;
            C.ImmediateTaxCancellation = false;

            if (vm.WithCartaPorte)
            {
                if (vm.InvoiceTransferInformationVM!=null)
                {
                    if (C.CFDI_InvoiceTransferInformation == null)
                        C.CFDI_InvoiceTransferInformation = new CFDI_InvoiceTransferInformation();

                    C.CFDI_InvoiceTransferInformation.CFDI_InvoiceId_FK = C.Id;
                    C.CFDI_InvoiceTransferInformation.AutoTransporteId_FK = vm.InvoiceTransferInformationVM.AutoTransporteId;
                    C.CFDI_InvoiceTransferInformation.IdentificacionVehicularId_FK = vm.InvoiceTransferInformationVM.IdentificacionVehicularId;
                    C.CFDI_InvoiceTransferInformation.SeguroId_FK = vm.InvoiceTransferInformationVM.SeguroId;
                    C.CFDI_InvoiceTransferInformation.RemolqueId_FK = vm.InvoiceTransferInformationVM.RemolqueId;
                    C.CFDI_InvoiceTransferInformation.TiposFiguraTransporteId_FK = vm.InvoiceTransferInformationVM.TiposFiguraTransporteId;
                    
                    C.CFDI_InvoiceTransferInformation.PesoBrutoTotal = vm.InvoiceTransferInformationVM.PesoBrutoTotal;
                    C.CFDI_InvoiceTransferInformation.UnitOfMeasureId_FK = vm.InvoiceTransferInformationVM.UnitOfMeasureId.Value ;
                    C.CFDI_InvoiceTransferInformation.NumTotalMercancias = vm.InvoiceTransferInformationVM.Lst_GoodsVM.Count();
                    C.CFDI_InvoiceTransferInformation.InternationalTransport = vm.InvoiceTransferInformationVM.TranspInternac.Value;
                    C.CFDI_InvoiceTransferInformation.EntradaSalidaMerc = vm.InvoiceTransferInformationVM.EntradaSalidaMerc.Value;
                    C.CFDI_InvoiceTransferInformation.CountryOriginOrDestinationId_FK = vm.InvoiceTransferInformationVM.PaisOrigenDestinoId;
                    C.CFDI_InvoiceTransferInformation.ViaEntradaSalidaId_FK = vm.InvoiceTransferInformationVM.ViaEntradaSalidaId;
                    //C.CFDI_InvoiceTransferInformation.DistanciaRecorrida = vm.InvoiceTransferInformationVM.TotalDistanciaRec;
                    C.CFDI_InvoiceTransferInformation.Created_Date = DateTime.Now;
                    C.CFDI_InvoiceTransferInformation.Created_User = UserId;

                    C.CFDI_InvoiceTransferInformation.Sys_SAT_CPorteReginemAduaneroId_FK = vm.InvoiceTransferInformationVM.RegimenAduaneroId;
                    C.CFDI_InvoiceTransferInformation.IdCCP = Utilities.GetIdCCP();

                    ICollection<CFDI_InvoiceTransferInformation_Locations> lst_Locations = new List<CFDI_InvoiceTransferInformation_Locations>();

                    foreach(var location in vm.InvoiceTransferInformationVM.Lst_LocationsVM)
                    {
                        

                        lst_Locations.Add(new CFDI_InvoiceTransferInformation_Locations()
                        {
                            CFDI_InvoiceTransferInformationId_FK = C.CFDI_InvoiceTransferInformation.CFDI_InvoiceId_FK,
                            TipoUbicacion = location.TipoUbicacion,
                            ID_Ubicacion = location.ID_Ubicacion,
                            RFC_RemitenteDestinatario = location.RFC_RemitenteDestinatario,
                            NombreRemitenteDestinatario = location.NombreRemitenteDestinatario,
                            NumRegIdTrib = location.NumRegIdTrib,
                            ResidenciaFiscalId_FK = location.ResidenciaFiscalId,
                            FechaHora_SalidaLlegada =DateTime.Parse(string.Format("{0:yyyy-MM-dd} {1:hh:mm tt}", location.FechaHora_SalidaLlegada, location.HoraSalidaLlegada)),
                            //location.FechaHora_SalidaLlegada.Value,
                        DistanciaRecorrida = location.DistanciaRecorrida??0,
                            //empieza datos del domicilio
                            Street = location.Street??"",
                            OutdoorNumber = location.OutdoorNumber,
                            InteriorNumber = location.InteriorNumber,
                            Colony = location.Colony??"",
                            CityId_FK = location.CityId.Value,
                            Reference = location.Reference,
                            PostalCode = location.PostalCode,
                            Created_Date = DateTime.Now,
                            Created_User = UserId

                        });
                    }
                    C.CFDI_InvoiceTransferInformation.DistanciaRecorrida = lst_Locations.Where(a => a.TipoUbicacion == Model.System.enums.CartaPorteTipoUbicacion.Destino).Sum(b => b.DistanciaRecorrida);
                    C.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations = lst_Locations;

                    ICollection<CFDI_InvoiceTransferInformation_Goods> lst_Goods = new List<CFDI_InvoiceTransferInformation_Goods>();
                    foreach (var _item in vm.InvoiceTransferInformationVM.Lst_GoodsVM)
                    {
                        var DetailItem = new CFDI_InvoiceTransferInformation_Goods() {
                            CFDI_InvoiceTransferInformationId_FK = C.CFDI_InvoiceTransferInformation.CFDI_InvoiceId_FK,
                            BienesTransp = _item.BienesTransp,
                            ClaveSTCC = _item.ClaveSTCC,
                            Descripcion = _item.Descripcion,
                            Cantidad = _item.Cantidad.Value,
                            UnitOfMeasureId_FK=_item.UnitOfMeasureId.Value,
                            Dimensiones=_item.Dimensiones,
                            MaterialPeligroso=_item.MaterialPeligroso.Value,
                            MaterialPeligrosoId_FK=_item.MaterialPeligrosoId,
                            TipoEmbalajeId_FK=_item.TipoEmbalajeId,
                            DescripEmbalaje=_item.DescripEmbalaje??"",
                            Peso_Kg=_item.Peso_Kg.Value,
                            ValorMercancia=_item.ValorMercancia,
                            CurrencyId_FK=_item.CurrencyId,
                            FraccionArancelaria=_item.FraccionArancelaria,
                            UUIDComercioExt=_item.UUIDComercioExt,
                            Created_Date=DateTime.Now,
                            Created_User=UserId,
                            Sys_SAT_CPorte_TipoMateriaId_FK=_item.Sys_TipoMateriaId
                            

                        };

                        if (!string.IsNullOrEmpty(_item.Pedimentos))
                        {
                            var pedimentos = new List<CFDI_InvoiceTransferInformation_GoodsPedimentos>();
                            if (_item.Pedimentos.Trim().Contains(','))
                            {
                                string[] _pedimentosArray = _item.Pedimentos.Trim().Split(',');
                                for (int i = 0; i < _pedimentosArray.Length; i++)
                                {
                                    string pedimento = "";
                                    if (string.IsNullOrEmpty(_pedimentosArray[i]))
                                        continue;

                                    var Ichar = _pedimentosArray[i].Replace(" ", "").ToCharArray();

                                    pedimento = string.Format("{0}{1}  {2}{3}  {4}{5}{6}{7}  {8}{9}{10}{11}{12}{13}{14}",
                                            Ichar[0], Ichar[1], Ichar[2], Ichar[3], Ichar[4], Ichar[5], Ichar[6], Ichar[7], Ichar[8], Ichar[9], Ichar[10], Ichar[11], Ichar[12], Ichar[13], Ichar[14]);


                                    

                                    pedimentos.Add(new CFDI_InvoiceTransferInformation_GoodsPedimentos()
                                    {
                                        Pedimento = pedimento,
                                        CFDI_InvoiceTransferInformation_GoodsId_FK = DetailItem.Id,
                                        Created_User = UserId,
                                        Created_Date = DateTime.Now,

                                    }); ;
                                }
                            }
                            else
                            {
                                string pedimento = "";
                                if (!string.IsNullOrEmpty(_item.Pedimentos.Trim()))
                                {
                                    var Ichar = _item.Pedimentos.Trim().Replace(" ", "").ToCharArray();

                                    pedimento = string.Format("{0}{1}  {2}{3}  {4}{5}{6}{7}  {8}{9}{10}{11}{12}{13}{14}",
                                            Ichar[0], Ichar[1], Ichar[2], Ichar[3], Ichar[4], Ichar[5], Ichar[6], Ichar[7], Ichar[8], Ichar[9], Ichar[10], Ichar[11], Ichar[12], Ichar[13], Ichar[14]);


                                    pedimentos.Add(new CFDI_InvoiceTransferInformation_GoodsPedimentos()
                                    {
                                        Pedimento = pedimento,
                                        CFDI_InvoiceTransferInformation_GoodsId_FK = DetailItem.Id,
                                        Created_User = UserId,
                                        Created_Date = DateTime.Now,

                                    }); ;
                                }

                                

                            }
                            DetailItem.CFDI_InvoiceTransferInformation_GoodsPedimentos = pedimentos;

                            
                            
                        }


                        ICollection<CFDI_InvoiceTransferInformation_GoodsQuantityTransported> Lst_QuantityTransported = new List<CFDI_InvoiceTransferInformation_GoodsQuantityTransported>();
                        _item.Lst_QuantityTransportedVM.ForEach(quantity =>
                        Lst_QuantityTransported.Add(new CFDI_InvoiceTransferInformation_GoodsQuantityTransported() 
                        { 
                         CFDI_InvoiceTransferInformation_GoodsId_FK= DetailItem.Id,
                         IDDestino =quantity.IDDestino,
                         IDOrigen=quantity.IDOrigen,
                         CvesTransporteId_FK=quantity.CvesTransporteId,
                         Quantity=quantity.Quantity.Value,
                         Created_Date=DateTime.Now,
                         Created_User=UserId,
                        
                        }));

                        DetailItem.CFDI_InvoiceTransferInformation_GoodsQuantityTransported = Lst_QuantityTransported;
                        lst_Goods.Add(DetailItem);


                    }
                    C.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods = lst_Goods;
                    
                }
            }

            if (vm.AddInvoicesToLink && vm.Lst_InvoicesRelated != null)
            {
                C.InvoiceInvoicesRelatedAP = vm.Lst_InvoicesRelated.Select(a => new CFDI_InvoiceInvoicesRelated()
                {
                    InvoiceId_AP_FK = C.Id,
                    InvoiceId_OR_FK = a.InvoiceRelatedId.Value,
                    Sys_SAT_TypeRelationId_FK = a.SAT_TypeRelationId.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                }).ToList();
            }
        }

        public static void NewCP(this CFDI_Invoice C,  BankTransaction BT, int UserId, int Folio, decimal ExchangeRate)
        {
            C.Folio = Folio;
            C.Cat_CustomerId_FK = BT.TransactionInvoice.FirstOrDefault().Invoice.Cat_CustomerId_FK;
            C.Cat_CurrencyId_FK = BT.Bank.Cat_CurrencyId_FK;
            C.ExchangeRate = ExchangeRate;
            ///C.CAT_CreditNoteConceptId_FK = 3; No tiene razon de ser
            C.Observations = "";
            C.Total = 0;
            C.ToPay = 0;
            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.Cat_SAT_WayToPayId_FK = BT.TransactionInvoice.FirstOrDefault().Invoice.Customer.Cat_SAT_WayToPayId_FK.Value;
            C.Cat_SAT_PaymentMethodId_FK = BT.TransactionInvoice.FirstOrDefault().Invoice.Customer.Cat_SAT_PaymentMethodId_FK.Value;
            C.Cat_SAT_UseCFDIId_FK = BT.TransactionInvoice.FirstOrDefault().Invoice.Customer.Cat_SAT_UseCFDIId_FK.Value;
            C.Cat_SAT_TypeRelationId_FK = 4;
            C.Cat_SAT_TypeDocumentId_FK = 4;
            C.InvoiceStatusId_FK = 1;
            C.Cat_TypeInvoiceId_FK = 6;
            C.Cat_PaymentTermsId_FK = BT.TransactionInvoice.FirstOrDefault().Invoice.Customer.Cat_PaymentTermsId_FK.Value;
            C.FromPortalC = false;
            C.LastMonthExchangeRate = C.ExchangeRate;
            C.ImmediateTaxCancellation = false;
        }

        public static void NewInvoicePP(this CFDI_Invoice C, Comprobante33 vm, int UserId, Customer Cust, Currency Curr, ICollection<InvoiceItemVM> item, bool ZeroRate)
        {
            C.Folio = Convert.ToInt32( vm.Folio);
            C.Cat_CompanyId_FK = Cust.Cat_CompanyId_FK;
            C.Cat_CustomerId_FK = Cust.Id;
            C.Cat_CurrencyId_FK = Curr.Id;
            C.ExchangeRate = Curr.ExchangeRate!=1 ? Convert.ToDecimal(vm.TipoCambio):1;
            C.CAT_CreditNoteConceptId_FK = 3;
            C.Observations = "";
            C.Total = Convert.ToDecimal(vm.Total);
            C.ToPay = Convert.ToDecimal(vm.Total);
            C.SubTotal = Convert.ToDecimal(vm.SubTotal);
            C.Cat_SAT_WayToPayId_FK = Cust.Cat_SAT_WayToPayId_FK.Value;
            C.Cat_SAT_PaymentMethodId_FK = Cust.Cat_SAT_PaymentMethodId_FK ==null? 2:Cust.Cat_SAT_PaymentMethodId_FK.Value;
            C.Cat_PaymentTermsId_FK = Cust.Cat_PaymentTermsId_FK;
            C.Cat_SAT_UseCFDIId_FK = Cust.Cat_SAT_UseCFDIId_FK.Value;
            C.Cat_SAT_TypeRelationId_FK = 6;
            C.Cat_SAT_TypeDocumentId_FK = 1;
            C.InvoiceStatusId_FK = 1;
            C.Cat_TypeInvoiceId_FK = 1;
            C.LastMonthExchangeRate = Convert.ToDecimal(vm.TipoCambio);
            C.FromPortalC = true;
            C.UUID = vm.Complemento.FirstOrDefault().UUID; 
            C.Created_User = UserId;
            C.ImmediateTaxCancellation = false;
            C.Created_Date = Convert.ToDateTime(vm.Fecha); 
              
            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();
            foreach (var si in item)
            {
                var _Item = new CFDI_InvoiceItem()
                {
                    Quantity = si.QuantityToBeSupplied.Value
                    ,
                    Pil_PickingItemId_FK = si.Id
                    ,
                    SA_SaleItemId_FK = si.SA_SaleItemId_FK
                    ,
                    UnitPrice = si.UnitPrice.Value
                    ,
                    AverageCost = si.AverageCost.Value
                    ,
                    Cat_ArticleId_FK = si.ArticleId.Value
                    ,
                    Amount = si.Importe.Value
                    ,
                    IVA = si.Impuesto.Value
                    ,
                    Observations = si.Observation
                    ,
                    Created_User = UserId
                    ,
                    Created_Date = DateTime.Now
                    ,
                    ZeroRate = ZeroRate
                    ,
                    Discount = 0 // (vm.des ? ((vm.DiscountRate.Value * si.Importe) / 100) : null)

                };

                //_Item.RetentionAmount = RetentionRate * (_Item.Amount - (_Item.Discount == null ? 0 : _Item.Discount.Value));

                items.Add(_Item);
            }

            C.CFDI_InvoiceItem = items; 
            C.ZeroRate = C.IVA == 0 ? true : false;   
        }

        public static void NewInvoiceMAPP(this CFDI_Invoice C, Comprobante33 vm, InvoiceItemVM item, Customer Cust, Currency Curr, int UserId)
        {  
            C.Folio = Convert.ToInt32(vm.Folio);
            C.Cat_CompanyId_FK = Cust.Cat_CompanyId_FK;
            C.Cat_CustomerId_FK = Cust.Id;
            C.Cat_CurrencyId_FK = Curr.Id;
            C.ExchangeRate = Curr.ExchangeRate != 1 ? Convert.ToDecimal(vm.TipoCambio) : 1; 
            C.Observations = "";
            C.Total = Convert.ToDecimal(vm.Total);
            C.ToPay = Convert.ToDecimal(vm.Total);
            C.SubTotal = Convert.ToDecimal(vm.SubTotal);
            C.Cat_SAT_WayToPayId_FK = Cust.Cat_SAT_WayToPayId_FK.Value;
            C.Cat_SAT_PaymentMethodId_FK = Cust.Cat_SAT_PaymentMethodId_FK == null ? 2 : Cust.Cat_SAT_PaymentMethodId_FK.Value;
            C.Cat_PaymentTermsId_FK = Cust.Cat_PaymentTermsId_FK;
            C.Cat_SAT_UseCFDIId_FK = Cust.Cat_SAT_UseCFDIId_FK.Value;
            C.CAT_CreditNoteConceptId_FK = 3;
            C.Cat_SAT_TypeRelationId_FK = 6;
            C.Cat_SAT_TypeDocumentId_FK = 1;
            C.InvoiceStatusId_FK = 1;
            C.Cat_TypeInvoiceId_FK = 5;
            C.LastMonthExchangeRate = Convert.ToDecimal(vm.TipoCambio);
            C.FromPortalC = true;
            C.UUID = vm.Complemento.FirstOrDefault().UUID;
            C.Created_User = UserId;
            C.ImmediateTaxCancellation = false;
            C.Created_Date = Convert.ToDateTime(vm.Fecha);

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

            items.Add(new CFDI_InvoiceItem()
            {
                InvoiceId_FK = C.Id,
                Quantity = 1,
                UnitPrice = C.SubTotal,
                AverageCost = 1,
                Cat_ArticleId_FK = item.ArticleId.Value,
                Amount = C.SubTotal,
                IVA = C.IVA,
                Observations ="",
                Created_User = UserId,
                Created_Date = DateTime.Now,
                ZeroRate = C.IVA == 0 ? true : false
            });

            C.CFDI_InvoiceItem = items;
            C.FromPortalC = false;
            C.ImmediateTaxCancellation = false;

        }

        public static void NewInvoiceTraslate(this CFDI_Invoice C, InvoiceTraslateVM vm, CfdiVersion cfdiVersion, int Folio, int UserId)//without invoice(transfer between warehouses)
        {
            C.Folio = Folio;
            C.CurrentCfdiVersion = cfdiVersion;
            C.ExchangeRate = 1;
            C.LastMonthExchangeRate = 1;
            C.Total = 0;
            C.SubTotal = 0;
            C.Paid = 0;
            C.ToPay = 0;
            C.Observations = "";
            C.PurchaseOrder = "";
            C.IVA =0;
            C.UUID = "";
            C.InvoiceStatusId_FK = 7;//Aplicado
            C.Cat_CustomerId_FK = vm.CustomerVM.Id.Value;
            C.Cat_PaymentTermsId_FK = vm.CustomerVM.Cat_PaymentTermsId;
            //C.CAT_CreditNoteConceptId_FK = 3;
              C.Cat_TypeInvoiceId_FK = 7;
            C.Cat_SAT_TypeRelationId_FK = 5;
            C.Cat_SAT_WayToPayId_FK = vm.CustomerVM.Cat_SAT_WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.CustomerVM.Cat_SAT_PaymentMethodId.Value;
            C.Cat_SAT_UseCFDIId_FK = vm.CustomerVM.Cat_SAT_UseCFDIId.Value;// 22;
            C.Cat_SAT_TypeDocumentId_FK = 3;//factura de traslado
            C.Cat_CurrencyId_FK = 1;//mxn
            C.Cat_CompanyId_FK = vm.CustomerVM.Cat_CompanyId.Value;
            C.Cat_CustomerShipToId_FK = null;
            C.Cat_LegentInvoiceId_FK = null;
            C.StatusCancelPolicy = null;

            C.ParentId = vm.InvoiceId;
            C.Created_User = UserId;
            C.Created_Date = DateTime.Now;


            ICollection<CFDI_InvoiceItem> lst_item = new List<CFDI_InvoiceItem>();
            foreach (var _item in vm.InvoiceTransferInformationVM.Lst_GoodsVM)
            {
                lst_item.Add(new CFDI_InvoiceItem()
                {
                    Quantity = _item.Cantidad.Value,
                    UnitPrice = 0,
                    AverageCost = 0,
                    Cat_ArticleId_FK =_item.Cat_ArticleId.Value, //int.Parse(_item.InputExtra),
                    //Observations = ItemTraslate.SAT_ProdServ_KeyDescription,
                    Observations = _item.Descripcion,
                    Amount = 0,
                    IVA = 0,
                    ImportRequest = "",
                    Created_User = UserId,
                    Created_Date = DateTime.Now,
                    RetentionAmount = 0
                });
            }

            C.CFDI_InvoiceItem = lst_item;

            if (vm.WithCartaPorte==true)
            {
                if (vm.InvoiceTransferInformationVM != null)
                {
                    if (C.CFDI_InvoiceTransferInformation == null)
                        C.CFDI_InvoiceTransferInformation = new CFDI_InvoiceTransferInformation();

                    C.CFDI_InvoiceTransferInformation.CFDI_InvoiceId_FK = C.Id;
                    C.CFDI_InvoiceTransferInformation.AutoTransporteId_FK = vm.InvoiceTransferInformationVM.AutoTransporteId;
                    C.CFDI_InvoiceTransferInformation.IdentificacionVehicularId_FK = vm.InvoiceTransferInformationVM.IdentificacionVehicularId;
                    C.CFDI_InvoiceTransferInformation.SeguroId_FK = vm.InvoiceTransferInformationVM.SeguroId;
                    C.CFDI_InvoiceTransferInformation.RemolqueId_FK = vm.InvoiceTransferInformationVM.RemolqueId;
                    C.CFDI_InvoiceTransferInformation.TiposFiguraTransporteId_FK = vm.InvoiceTransferInformationVM.TiposFiguraTransporteId;

                    C.CFDI_InvoiceTransferInformation.PesoBrutoTotal = vm.InvoiceTransferInformationVM.PesoBrutoTotal;
                    C.CFDI_InvoiceTransferInformation.UnitOfMeasureId_FK = vm.InvoiceTransferInformationVM.UnitOfMeasureId.Value;
                    C.CFDI_InvoiceTransferInformation.NumTotalMercancias = vm.InvoiceTransferInformationVM.Lst_GoodsVM.Count();
                    C.CFDI_InvoiceTransferInformation.InternationalTransport = vm.InvoiceTransferInformationVM.TranspInternac.Value;
                    C.CFDI_InvoiceTransferInformation.EntradaSalidaMerc = vm.InvoiceTransferInformationVM.EntradaSalidaMerc.Value;
                    C.CFDI_InvoiceTransferInformation.CountryOriginOrDestinationId_FK = vm.InvoiceTransferInformationVM.PaisOrigenDestinoId;
                    C.CFDI_InvoiceTransferInformation.ViaEntradaSalidaId_FK = vm.InvoiceTransferInformationVM.ViaEntradaSalidaId;
                    //C.CFDI_InvoiceTransferInformation.DistanciaRecorrida = vm.InvoiceTransferInformationVM.TotalDistanciaRec;
                    C.CFDI_InvoiceTransferInformation.Created_Date = DateTime.Now;
                    C.CFDI_InvoiceTransferInformation.Created_User = UserId;

                    ICollection<CFDI_InvoiceTransferInformation_Locations> lst_Locations = new List<CFDI_InvoiceTransferInformation_Locations>();

                    foreach (var location in vm.InvoiceTransferInformationVM.Lst_LocationsVM)
                    {
                        lst_Locations.Add(new CFDI_InvoiceTransferInformation_Locations()
                        {
                            CFDI_InvoiceTransferInformationId_FK = C.CFDI_InvoiceTransferInformation.CFDI_InvoiceId_FK,
                            TipoUbicacion = location.TipoUbicacion,
                            ID_Ubicacion = location.ID_Ubicacion,
                            RFC_RemitenteDestinatario = location.RFC_RemitenteDestinatario,
                            NombreRemitenteDestinatario = location.NombreRemitenteDestinatario,
                            NumRegIdTrib = location.NumRegIdTrib,
                            ResidenciaFiscalId_FK = location.ResidenciaFiscalId,
                            FechaHora_SalidaLlegada = DateTime.Parse(string.Format("{0:yyyy-MM-dd} {1:hh:mm tt}", location.FechaHora_SalidaLlegada, location.HoraSalidaLlegada)),
                            DistanciaRecorrida = location.DistanciaRecorrida ?? 0,
                            //empieza datos del domicilio
                            Street = location.Street ?? "",
                            OutdoorNumber = location.OutdoorNumber,
                            InteriorNumber = location.InteriorNumber,
                            Colony = location.Colony ?? "",
                            CityId_FK = location.CityId.Value,
                            Reference = location.Reference,
                            PostalCode = location.PostalCode,
                            Created_Date = DateTime.Now,
                            Created_User = UserId

                        });
                    }
                    C.CFDI_InvoiceTransferInformation.DistanciaRecorrida = lst_Locations.Where(a => a.TipoUbicacion == Model.System.enums.CartaPorteTipoUbicacion.Destino).Sum(b => b.DistanciaRecorrida);
                    C.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations = lst_Locations;

                    ICollection<CFDI_InvoiceTransferInformation_Goods> lst_Goods = new List<CFDI_InvoiceTransferInformation_Goods>();
                    foreach (var _item in vm.InvoiceTransferInformationVM.Lst_GoodsVM)
                    {
                        
                        var DetailItem = new CFDI_InvoiceTransferInformation_Goods()
                        {
                            CFDI_InvoiceTransferInformationId_FK = C.CFDI_InvoiceTransferInformation.CFDI_InvoiceId_FK,
                            BienesTransp = _item.BienesTransp,
                            ClaveSTCC = _item.ClaveSTCC,
                            Descripcion = _item.Descripcion,
                            Cantidad = _item.Cantidad.Value,
                            UnitOfMeasureId_FK = _item.UnitOfMeasureId.Value,
                            Dimensiones = _item.Dimensiones,
                            MaterialPeligroso = _item.MaterialPeligroso.Value,
                            MaterialPeligrosoId_FK = _item.MaterialPeligrosoId,
                            TipoEmbalajeId_FK = _item.TipoEmbalajeId,
                            DescripEmbalaje = _item.DescripEmbalaje ?? "",
                            Peso_Kg = _item.Peso_Kg.Value,
                            ValorMercancia = _item.ValorMercancia,
                            CurrencyId_FK = _item.CurrencyId,
                            FraccionArancelaria = _item.FraccionArancelaria,
                            UUIDComercioExt = _item.UUIDComercioExt,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,
                            


                        };


                        if (!string.IsNullOrEmpty(_item.Pedimentos))
                        {
                            var pedimentos = new List<CFDI_InvoiceTransferInformation_GoodsPedimentos>();
                            if (_item.Pedimentos.Trim().Contains(','))
                            {
                                string[] _pedimentosArray = _item.Pedimentos.Trim().Split(',');
                                for (int i = 0; i < _pedimentosArray.Length; i++)
                                {
                                    string pedimento = "";
                                    if (string.IsNullOrEmpty(_pedimentosArray[i]))
                                        continue;

                                    var Ichar = _pedimentosArray[i].Replace(" ", "").ToCharArray();

                                    pedimento = string.Format("{0}{1}  {2}{3}  {4}{5}{6}{7}  {8}{9}{10}{11}{12}{13}{14}",
                                            Ichar[0], Ichar[1], Ichar[2], Ichar[3], Ichar[4], Ichar[5], Ichar[6], Ichar[7], Ichar[8], Ichar[9], Ichar[10], Ichar[11], Ichar[12], Ichar[13], Ichar[14]);




                                    pedimentos.Add(new CFDI_InvoiceTransferInformation_GoodsPedimentos()
                                    {
                                        Pedimento = pedimento,
                                        CFDI_InvoiceTransferInformation_GoodsId_FK = DetailItem.Id,
                                        Created_User = UserId,
                                        Created_Date = DateTime.Now,

                                    }); ;
                                }
                            }
                            else
                            {
                                string pedimento = "";
                                if (!string.IsNullOrEmpty(_item.Pedimentos.Trim()))
                                {
                                    var Ichar = _item.Pedimentos.Trim().Replace(" ", "").ToCharArray();

                                    pedimento = string.Format("{0}{1}  {2}{3}  {4}{5}{6}{7}  {8}{9}{10}{11}{12}{13}{14}",
                                            Ichar[0], Ichar[1], Ichar[2], Ichar[3], Ichar[4], Ichar[5], Ichar[6], Ichar[7], Ichar[8], Ichar[9], Ichar[10], Ichar[11], Ichar[12], Ichar[13], Ichar[14]);


                                    pedimentos.Add(new CFDI_InvoiceTransferInformation_GoodsPedimentos()
                                    {
                                        Pedimento = pedimento,
                                        CFDI_InvoiceTransferInformation_GoodsId_FK = DetailItem.Id,
                                        Created_User = UserId,
                                        Created_Date = DateTime.Now,

                                    }); ;
                                }



                            }
                            DetailItem.CFDI_InvoiceTransferInformation_GoodsPedimentos = pedimentos;



                        }



                        ICollection<CFDI_InvoiceTransferInformation_GoodsQuantityTransported> Lst_QuantityTransported = new List<CFDI_InvoiceTransferInformation_GoodsQuantityTransported>();
                        _item.Lst_QuantityTransportedVM.ForEach(quantity =>
                        Lst_QuantityTransported.Add(new CFDI_InvoiceTransferInformation_GoodsQuantityTransported()
                        {
                            CFDI_InvoiceTransferInformation_GoodsId_FK = DetailItem.Id,
                            IDDestino = quantity.IDDestino,
                            IDOrigen = quantity.IDOrigen,
                            CvesTransporteId_FK = quantity.CvesTransporteId,
                            Quantity = quantity.Quantity.Value,
                            Created_Date = DateTime.Now,
                            Created_User = UserId
                        }));

                        DetailItem.CFDI_InvoiceTransferInformation_GoodsQuantityTransported = Lst_QuantityTransported;
                        lst_Goods.Add(DetailItem);


                    }
                    C.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods = lst_Goods;

                }
            }

            
        }

       
    }
}