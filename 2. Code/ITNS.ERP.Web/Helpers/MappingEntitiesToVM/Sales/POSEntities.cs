using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales
{
    public static class POSEntities
    {
        public static void NewPOs(this SA_POS o, POSVM VM, int UserId, bool create, int CompanyId,string PathFiles, int POSType, bool IsCancel=false)
        {

            o.RetailTypeSaleId_FK = VM.RetailTypeSaleId;
            o.Cat_BranchOfficeId_FK = VM.BranchOfficeId.Value;
            o.Cat_CustomerId_FK = VM.Cat_CustomerId.Value;
            o.RequireInvoice = VM.RequireInvoice;
            
            o.RequireInsurance = VM.RequireInsurance;
            o.Comments = VM.Comments;
            o.ReasonCancelationId_FK = VM.ReasonCancelationId;
          
            o.CKT_ProspectadorId_Fk = VM.ProspectadorId;

            if (POSType == 2)
            {
                if (VM.POSMonthlyPaymentVM?.Tag != null)
                {
                    o.Comments = VM.POSMonthlyPaymentVM.Tag.Replace(" ", "");
                }
            }
            else
            {
                o.Comments = VM.Comments;
            }
                

           



            if (POSType!=2)
            {
                if (VM.TypeSaleItsAPayment == true && VM.POSMonthlyPaymentVM != null && VM.SA_POS_OriginId == null && IsCancel == false)
                {
                    if (VM.POSMonthlyPaymentVM.Tag != null)
                    {
                        string _TagClean = VM.POSMonthlyPaymentVM.Tag.Replace(" ", "");
                        o.SA_POSMonthlyPayment = new SA_POSMonthlyPayment
                        {
                            Tag = _TagClean,//VM.POSMonthlyPaymentVM.Tag:"",
                            PhoneNumber = VM.IsTag == true ? "" : VM.POSMonthlyPaymentVM.PhoneNumber,
                            Cat_TagPayReferenceId_FK = VM.POSMonthlyPaymentVM.Cat_TagPayReferenceId,
                            Created_Date = DateTime.Now,
                            Created_User = UserId
                        };

                    }
                }
            }
          
                
           
            if (create)
            {
                o.Invoiced = false; //VM.Invoiced;
                o.Folio = VM.Folio;
                o.Cat_CompanyId_FK = CompanyId;
                if (VM.companyRFC== "RIGR880531N59" && VM.Withdrawal==false)
                {
                    o.Created_User = VM.SellerId.Value;
                }
                else
                {
                    o.Created_User = UserId;
                }
               
                o.Created_Date = DateTime.Now;

                if (VM.SalesWithin_Soriana)
                {
                    o.Status = POSStatus.EsperandoPago;
                    goto PosItemsData;
                }

                if (VM.FinancialCompany != null && VM.FinancialCompany == FinancialCompanies.CreditoTotal)
                {
                    if (VM.RetailTypeSaleId == 6)
                    {
                        o.Status = POSStatus.VentaCerrada;
                        goto PosItemsData;
                    }
                }

                if (VM.TypeSaleItsALayaway == true)
                {
                    o.Status = POSStatus.CapturandoProspecto;
                    goto PosItemsData;
                }

                if (VM.RequireInvoice)
                {
                    o.Status = POSStatus.CapturandoDatosFactura;
                    goto PosItemsData;
                }

                if (VM.IsItSellingTelephoneRecharges==true)
                {
                    o.Status = POSStatus.RecargaProceso;
                    goto PosItemsData;
                }

                if ((VM.PosItems.Any(a => a.Gift) || (VM.FinancialCompany != null)) && VM.Action != "Cancel")
                {
                    o.Status = POSStatus.CapturandoDatosAuditoria;
                    

                    goto PosItemsData;
                }

                o.Status = POSStatus.VentaCerrada;

            }
            else
            {
                o.Modified_User = UserId;
                o.Modified_Date = DateTime.Now;

            }

            PosItemsData:
            ICollection<SA_POSItems> items = new List<SA_POSItems>();
            if (VM.PosItems != null)
            {
                int Count = 1;
                foreach (var item in VM.PosItems)
                {
                    if (item.Swap == true)
                        continue;

                    SA_POSItems _item = new SA_POSItems
                    {
                        SA_POSId_FK = o.Id,
                        Cat_ItemId_FK = item.ItemId.Value,
                        Quantity = item.Quantity.Value,
                        UnitPrice = item.Price.Value,
                        SubTotal = item.Subtotal.Value,
                        Discount = 0,
                        WithheldTax = 0,
                        TransferTax = 0,
                        PercentageWithheldTax = 0,
                        PercentageTransferTax = 0,
                        Total = item.Subtotal.Value, //item.Total.Value,
                        Created_Date = DateTime.Now,
                        Created_User = UserId,
                        ItIsAGift=item.Gift,
                        PhoneNumber=item.PhoneNumber,
                        Cat_CellPhoneMinutesId_FK=item.Cat_CellPhoneMinutesId,
                        AverageCost=item.AverageCost,
                        //External_SKU=item.External_SKU
                        
                    };

                    if(item.Lst_SA_POSItemsLot!=null && item.Lst_SA_POSItemsLot.Count > 0)
                    {
                        var POSItemsLots = item.Lst_SA_POSItemsLot.Select(lot => new SA_POSItemsLot()
                        {
                            SA_POSItemsId_FK = _item.Id,
                            WHS_LotItemId_FK = lot.WHS_LotItemId,
                            Quantity = lot.Quantity,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,
                            SpecificCost = lot.SpecificCost.Value
                        }).ToList();
                        _item.SA_POSItemsLot = POSItemsLots;
                    }

                    
                    
              
                   
                    items.Add(_item);

                    Count++;
                }
                o.SA_POSItems = items;
            }
            o.Subtotal = items.Sum(a => a.SubTotal);
            o.WithheldTax = items.Sum(a => a.WithheldTax);
            o.TransferTax = items.Sum(a => a.TransferTax);
            o.Discount = 0;
            o.Total = items.Sum(a => a.Total);

            if (VM.Withdrawal)
            {
                o.Subtotal *= -1;
                o.Total *= -1;
            }

            ICollection<SA_POSPaymentsMethod> _POSPaymentsMethods = new List<SA_POSPaymentsMethod>();

            
                
            if (VM.Lst_PaymentMethods != null)
            {
                foreach (var POSPM in VM.Lst_PaymentMethods.Where(a => a.Pay &&(IsCancel || a.Amount > 0)).ToList())
                {
                    string FileName = "";
                    if (POSPM.RequireVoucher && POSPM.File_Voucher != null)
                    {
                        FileName = Path.GetFileName(POSPM.File_Voucher.FileName);
                        var physicalPath = Path.Combine(PathFiles, FileName);
                        POSPM.File_Voucher.SaveAs(physicalPath);
                    }

                    var PaymentMethod = new SA_POSPaymentsMethod()
                    {
                        SA_POSId_FK = o.Id,
                        Cat_RetailPaymentMethodId_FK = POSPM.Cat_RetailPaymentMethodId.Value,
                        Cat_CurrencyId_FK = POSPM.Cat_CurrencyId.Value,
                        Cat_TPVId_FK = POSPM.TpvRequired ? POSPM.TpvId : null,
                        Return_SA_POSId_FK = POSPM.ReturnPOSId,
                        Amount = POSPM.Amount.Value,
                        Reference = POSPM.Reference,
                        Voucher = FileName,
                        AmountMXN = POSPM.Amount.Value * (POSPM.ExchangeRate ?? 1),
                        FolioINE = POSPM.FolioIneRequired ? POSPM.FolioIne : "",
                        ExchangeRate = POSPM.ExchangeRate ?? 1,
                        Created_Date = DateTime.Now,
                        Created_User = UserId,
                        SA_CouponId_FK = POSPM.SA_CouponId,
                        ItsClubPago = POSPM.ItsClubPago,
                    };
                   

                    if (VM.Withdrawal)
                    {
                        PaymentMethod.Amount *= -1;
                        PaymentMethod.AmountMXN *= -1;
                    }

                    _POSPaymentsMethods.Add(PaymentMethod);
                }
            }
           
            o.SA_POSPaymentsMethod = _POSPaymentsMethods;
            o.Cat_ProspectId_FK = VM.Cat_ProspectId;

            switch (VM.FinancialCompany)
            {
                case FinancialCompanies.PayJoy:
                case FinancialCompanies.LessPago:
                case FinancialCompanies.Otros:
                    if (VM.POSCreditPayJoyVM != null)
                    {
                        string Serie2 = "";

                        var GetAllSeriesByCurrentImei = VM.PosItems.Where(a => a.ItemSerie == true && a.Gift != true && a.Swap != true && a.Service != true && a.Series.Contains(VM.POSCreditPayJoyVM.IMEI)).FirstOrDefault();
                        if (GetAllSeriesByCurrentImei != null)
                        {
                            Serie2 = GetAllSeriesByCurrentImei.Series.Where(a => a != VM.POSCreditPayJoyVM.IMEI).FirstOrDefault();

                        }



                        o.SA_POSCreditPayJoy = new SA_POSCreditPayJoy
                        {
                            SA_POSId_FK = o.Id,
                            Folio = VM.POSCreditPayJoyVM.Folio,
                            DownPaymentAmount = VM.POSCreditPayJoyVM.DownPaymentAmount.Value,
                            WeeklyAmount = VM.POSCreditPayJoyVM.WeeklyAmount.Value,
                            TotalAmount = VM.POSCreditPayJoyVM.TotalAmount.Value,
                            WeeksToSettlePayment = VM.POSCreditPayJoyVM.WeeksToSettlePayment.Value,
                            TAG = VM.POSCreditPayJoyVM.TAG?.ToUpper(),
                            IMEI = VM.POSCreditPayJoyVM.IMEI,
                            IMEI2= Serie2,
                            Created_Date =DateTime.Now,
                            Created_User=UserId,
                            OrdinaryFixedAnnualRate=VM.POSCreditPayJoyVM.OrdinaryFixedAnnualRate??0,
                            CreaditAmount= VM.POSCreditPayJoyVM.CreditAmount??0,
                            TotalAmaountToPay= VM.POSCreditPayJoyVM.TotalAmountToPay??0,

                        };

                    }

                    ICollection<RetailCustomerTags> Lst_RetailCustomerTags = new List<RetailCustomerTags>
                    {
                        new RetailCustomerTags()
                        {

                            Cat_CustomerId_FK = o.Cat_ProspectId_FK.Value,
                            SA_POSId_FK = o.Id,
                            Tag = VM.POSCreditPayJoyVM.TAG?.ToUpper(),
                            IsTelcel= false,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,

                        }
                    };
                    o.RetailCustomerTags = Lst_RetailCustomerTags;

                    break;
                case FinancialCompanies.AmigoPaguito:   ///esta hardcodeado por el mopmento
                    if (VM.POS_TelcelVM != null && VM.NameDataTypeSale != "TELCEL VENTA PREPAGO")
                    {
                        o.SA_POSCreditPayJoy = new SA_POSCreditPayJoy
                        {
                            SA_POSId_FK = o.Id,
                            Folio = VM.POS_TelcelVM.Folio,
                            DownPaymentAmount =  VM.POS_TelcelVM.DownPaymentAmount.Value,
                            WeeklyAmount = 0,//VM.POS_TelcelVM.WeeklyAmount.Value,
                            TotalAmount = VM.POS_TelcelVM.TotalAmount.Value,
                            WeeksToSettlePayment = 0,//VM.POS_TelcelVM.WeeksToSettlePayment.Value,
                            TAG = VM.POS_TelcelVM.TAG,
                            IMEI = VM.POS_TelcelVM.IMEI,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,
                            PhoneNumber = VM.POS_TelcelVM.PhoneNumber_Chip
                        };

                        ICollection<RetailCustomerTags> Lst_RetailCustomerTag = new List<RetailCustomerTags>
                    {
                        new RetailCustomerTags()
                        {

                            Cat_CustomerId_FK = o.Cat_ProspectId_FK.Value,
                            SA_POSId_FK = o.Id,
                            Tag = VM.POS_TelcelVM.Folio?.ToUpper(),
                            IsTelcel= true,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,

                        }
                    };
                        o.RetailCustomerTags = Lst_RetailCustomerTag;

                    }
                    break;

                case FinancialCompanies.CreditoTotal:
                    if (VM.POS_CreditoTotalVM != null) {
                        o.SA_POSCreditPayJoy = new SA_POSCreditPayJoy
                        {
                            SA_POSId_FK = o.Id,
                            Folio = VM.POS_CreditoTotalVM.Folio,
                            DownPaymentAmount = VM.POS_CreditoTotalVM.DownPaymentAmount.Value,
                            WeeklyAmount = VM.POS_CreditoTotalVM.WeeklyAmount.Value,
                            TotalAmount = VM.POS_CreditoTotalVM.TotalAmount.Value,
                            WeeksToSettlePayment = VM.POS_CreditoTotalVM.WeeksToSettlePayment.Value,
                            TAG = VM.POS_CreditoTotalVM.TAG,// POS_TelcelVM.TAG,
                            IMEI = VM.POS_CreditoTotalVM.IMEI,// .POS_TelcelVM.IMEI,
                            Created_Date = DateTime.Now,
                            Created_User = UserId,
                            PhoneNumber = VM.POS_CreditoTotalVM.PhoneNumber_Chip
                        };
                    }
                    break;

            }

            if (VM.POSSwapVM != null && o.SA_POSSwap==null)
            {
                o.SA_POSSwap = new SA_POSSwap
                {
                    TAG = VM.POSSwapVM.TAG.ToUpper(),
                    //ReasonForReturn = VM.POSSwapVM.ReasonForReturn,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                };
            }
        }

        public static void NewTag(this RetailCustomerTags tag, string Tag, int CustomerId,bool IsTelcel, int UserId)
        {
            tag.Tag = Tag;
            tag.IsTelcel = IsTelcel;
            tag.Cat_CustomerId_FK = CustomerId;
            tag.Created_Date = DateTime.Now;
            tag.Created_User = UserId;
        }
       
    }
}