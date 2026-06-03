using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSPaymentsMethodVM
    {
        public int? Id { get; set; }
        public int? Cat_RetailPaymentMethodId { get; set; }
        public string Cat_RetailPaymentMethod_Code { get; set; }
        public string Cat_RetailPaymentMethod { get; set; }
        public decimal? Amount { get; set; }
        public string Reference { get; set; }
        public string Voucher { get; set; }
        public string FullPathVoucher { get; set; }
        public HttpPostedFileBase File_Voucher { get; set; }
        public bool Pay { get; set; }
        public bool IsThisPaymentMethodCredit { get; set; }
        public bool TpvRequired { get; set; }
        public int? TpvId { get; set; }
        public string Tpv { get; set; }
        public string FolioIne { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? ReturnPOSId { get; set; }
        public string RetunrPOsFolio { get; set; }
        public decimal? AmountMXN   { get; set; }
        public bool ElectronicPayment { get; set; } = false;
        public bool? ItsCounpon { get; set; }
        public bool? GenerateCoupon { get; set; }
        public int? SA_CouponId { get; set; }
        public bool RequireReference { get; set; }
        public bool RequireVoucher { get; set; }
        public bool FolioIneRequired { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public bool IsStringReference { get; set; }
        public bool ReturnFolioRequired { get; set; }
        public decimal? LimitPerPayment { get; set; }
        public bool ItsClubPago { get; set; }

        public SA_POSPaymentsMethodExtraInfoVM ExtraInfoVM { get; set; }
        public POSPaymentsMethodVM(Model.SA_POSPaymentsMethod method )
        {
            this.Id = method.Id;
            this.ItsCounpon = method.RetailPaymentMethod.ItsCoupon;
            this.SA_CouponId = method.SA_CouponId_FK;


            this.Cat_RetailPaymentMethodId = method.Cat_RetailPaymentMethodId_FK;
            this.Reference = method.Reference;
            this.Cat_RetailPaymentMethod = method.RetailPaymentMethod.Name;

            if (ItsCounpon == true && method.Coupons!=null)
            {
                if(method.Coupons?.Discount == true)
                        this.Cat_RetailPaymentMethod =string.Format("{0} ({1})", Resource.Discount.ToUpper(),Resource.Coupon.ToUpper());
                    
               this.Reference += method.Coupons.Code.ToString(); 
            }
            

            
            this.Cat_RetailPaymentMethod_Code = method.RetailPaymentMethod.Code;
            this.Amount = method.Amount;

            if (method.Cat_CurrencyId_FK != 1)//1= MXN
                this.Cat_RetailPaymentMethod = string.Format("{0} ({1:N4})", method.RetailPaymentMethod.Name, method.ExchangeRate);
            

            this.RequireReference = method.RetailPaymentMethod.RequireReference;
            
            this.RequireVoucher = method.RetailPaymentMethod.RequireVoucher;
            this.Pay = true;
            this.Voucher = method.Voucher;

            this.FolioIneRequired = !string.IsNullOrEmpty(method.FolioINE);
            this.TpvRequired = !(method.CompanyDevices == null);
            this.Tpv = method.CompanyDevices?.Name;
            this.FolioIne = method.FolioINE;
            this.ReturnPOSId = method.Return_SA_POSId_FK;
            this.RetunrPOsFolio = method.Return_SA_POs?.Folio;
            this.AmountMXN = method.AmountMXN;
            this.ElectronicPayment = method.RetailPaymentMethod.PaymentIsElectronic;
            this.Cat_CurrencyId = method.Cat_CurrencyId_FK;
            this.ExchangeRate = method.ExchangeRate;
            this.IsStringReference = method.RetailPaymentMethod.IsStringReference;
            this.ItsClubPago = method.ItsClubPago;

            if (method.ItsClubPago && method.SA_POSPaymentsMethodExtraInfo!=null)
                this.ExtraInfoVM = new SA_POSPaymentsMethodExtraInfoVM(method.SA_POSPaymentsMethodExtraInfo);

            //if (method.SA_POS.RetailTypeSale.Withdrawal)
            //{
            //    this.AmountMXN = this.AmountMXN * -1;
            //    this.Amount = this.Amount * -1;
            //}
        }

        public POSPaymentsMethodVM(RetailTypeSalePaymentMethods methods, bool IstheFirtsPayMethod = false)
        {

            this.Cat_RetailPaymentMethodId = methods.RetailPaymentMethodId_FK;
            this.Cat_RetailPaymentMethod = methods.RetailPaymentMethod.Name;
            this.Cat_RetailPaymentMethod_Code = methods.RetailPaymentMethod.Code;
            this.Amount = null;
            this.RequireReference = methods.RetailPaymentMethod.RequireReference;
            this.Reference = "";
            this.RequireVoucher = methods.RetailPaymentMethod.RequireVoucher;
            this.Pay = IstheFirtsPayMethod;
            this.IsThisPaymentMethodCredit= (methods.RetailPaymentMethod.Code == "CREDITO" && methods.RetailTypeSale.FinancialCompanyData != null);
            
            if (!IstheFirtsPayMethod)
                this.Pay = IsThisPaymentMethodCredit;

            this.TpvRequired = methods.RetailPaymentMethod.TpbRequired;
            this.FolioIneRequired = methods.RetailPaymentMethod.FolioIneRequired;
            this.Cat_CurrencyId = methods.RetailPaymentMethod.Cat_CurrencyId_FK;
            this.ExchangeRate = methods.RetailPaymentMethod.Currency.ExchangeRate;
            this.ReturnFolioRequired = methods.RetailPaymentMethod.ReturnFolioRequired;

            if (methods.RetailPaymentMethod.Cat_CurrencyId_FK != 1)//1= MXN
                this.Cat_RetailPaymentMethod = string.Format("{0} ({1:N4})", methods.RetailPaymentMethod.Name, methods.RetailPaymentMethod.Currency.ExchangeRate);

            this.ElectronicPayment = methods.RetailPaymentMethod.PaymentIsElectronic;

            this.IsStringReference = methods.RetailPaymentMethod.IsStringReference;
            this.ItsCounpon = methods.RetailPaymentMethod.ItsCoupon;

            this.LimitPerPayment = methods.RetailPaymentMethod.LimitPerPayment;
            this.ItsClubPago = methods.RetailPaymentMethod.ItsClubPago;
          
        }

        public POSPaymentsMethodVM() {

            this.ItsCounpon = false;
            this.GenerateCoupon = false;
        }
    }
}