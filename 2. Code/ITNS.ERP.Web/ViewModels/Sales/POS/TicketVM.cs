using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Sales.Coupons;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class TicketVM : POSVM
    {


        public string CompanyName { get; set; }
        public string CompanyAddres { get; set; }
        public string CompanyColony { get; set; }
        public string CompanyCity { get; set; }
        public string RFC { get; set; }

        public string BranchOfficeColony { get; set; }
        public string BranchOfficeAddres { get; set; }
        public string BranchOfficeCity { get; set; }
        public string BranchOfficePhone { get; set; }
        public string BranchOfficeCode { get; set; }
        public string BranchOfficeType { get; set; }
        public string BranchOfficeClasificationCode { get; set; }
        public string Leyend { get; set; }
        public bool Swap { get; set; }
        public decimal? SA_Pos_Origin_Total { get; set; }
        public decimal? TotalPayments { get; set; }
        //  <CreditoTotal>
        public int CreditoTotalId { get; set; } = 0;
        public decimal? CreditoTotalMontoCredito { get; set; }
        public decimal? CreditoTotalSaldoPendiente { get; set; }
        public string CreditoTotalNombreCliente { get; set; }
        public string CreditoTotalEstatus { get; set; }
        public string CLABE_STP { get; set; }
        public string Ref_Oxxo { get; set; }
        //  </CreditoTotal>

        public CouponVM Coupon { get; set; }
        public string Label_LeyendTicket { get; set; }
        public string RFC_Company { get; set; }
        public TicketVM() { }
        public TicketVM(SA_POS pos)
        {
            
            this.Id = pos.Id;
            this.Folio = pos.Folio;
            
            this.RetailTypeSaleId = pos.RetailTypeSaleId_FK;
            this.RetailTypeSale = pos.RetailTypeSale.Name;
            this.TypeSaleItsAPayment = pos.RetailTypeSale.ItsAPayment;
            this.FinancialCompany = pos.RetailTypeSale.FinancialCompanyData;
            this.BranchOfficeId = pos.Cat_BranchOfficeId_FK;
            this.BranchOffice = pos.Warehouse.Name;
            this.Cat_CustomerId = pos.Cat_CustomerId_FK;
            this.Cat_Customer = pos.Customer.Name;
            this.RequireInvoice = pos.RequireInvoice;
            this.Invoiced = pos.Invoiced;
            this.Subtotal = pos.Subtotal;
            this.CreatedDate = pos.Created_Date;
            this.CreatedUserName = pos.UserCreated.FullName;
            bool Swap = pos.SwapOriginPOSId_FK != null;
            this.Swap = Swap;
            this.POSSwapVM =pos.SA_POSSwap!=null? new POSSwapVM(pos.SA_POSSwap):null;
            this.Comments = pos.Comments;

            if (pos.RetailTypeSale.Withdrawal)
            {
                this.Comments = string.Format(
                        "{0} | {1} {2} | {3}",
                        pos.RetailReasonForCancellation?.Name,
                        pos.CKT_Prospectador?.Name,
                        pos.CKT_Prospectador?.LastName,
                        pos.Comments
                        );
            }
                this.PosItems = new List<POSItemsVM>();

            foreach(var PosItem in pos.SA_POSItems)
            {
                var poItem = new POSItemsVM(PosItem);
                if (Swap)
                    poItem.Price = 0;
                this.PosItems.Add(poItem);
            }


            bool SecondFiscalAddress = pos.Warehouse.SecondFiscalAddress;

            if (SecondFiscalAddress)
            {
                this.CompanyName = pos.Warehouse.FiscalAddress.LegalName;
                this.CompanyAddres = string.Format("{0} {1} {2}", pos.Warehouse.FiscalAddress.Street, pos.Warehouse.FiscalAddress.OutdoorNumber, pos.Warehouse.FiscalAddress.InteriorNumber);
                this.CompanyColony = string.Format("{0} C.P.: {1}", pos.Warehouse.FiscalAddress.Colony, pos.Warehouse.FiscalAddress.PostalCode);
                this.CompanyCity = string.Format("{0}, {1}", pos.Warehouse.FiscalAddress.City.Name, pos.Warehouse.FiscalAddress.City.State.Name);
                this.RFC = pos.Warehouse.FiscalAddress.RFC;
            }
            else
            {
                this.CompanyName = pos.Company.LegalName;
                this.CompanyAddres = string.Format("{0} {1} {2}", pos.Company.Street, pos.Company.OutdoorNumber, pos.Company.InteriorNumber);
                this.CompanyColony = string.Format("{0} C.P.: {1}", pos.Company.Colony, pos.Company.PostalCode);
                this.CompanyCity = string.Format("{0}, {1}", pos.Company.City.Name, pos.Company.City.State.Name);
                this.RFC = pos.Company.RFC;
            }
            this.RFC_Company = pos.Company.RFC;


            this.BranchOfficeAddres = string.Format("{0} {1} {2}", pos.Warehouse.Street, pos.Warehouse.OutdoorNumber,pos.Warehouse.InteriorNumber);
            this.BranchOfficeColony = string.Format("{0} C.P.: {1}", pos.Warehouse.Colony, pos.Warehouse.PostalCode);
            this.BranchOfficeCity= string.Format("{0}, {1}", pos.Warehouse.City.Name, pos.Warehouse.City.State.Name);
            this.BranchOfficePhone = pos.Warehouse.PhoneNumber;
            this.BranchOfficeCode = pos.Warehouse.Code;
            this.BranchOfficeType = pos.Warehouse.BranchType?.Name;
            this.Label_LeyendTicket = pos.Company.CompanyConfigPOS.Label_LeyendTicket;

            this.BranchOfficeClasificationCode = string.Format("{0}{1}", 0,pos.Warehouse.BranchClassification?.Code);

            this.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();

            foreach (var paynmethod in pos.SA_POSPaymentsMethod)
                       this.Lst_PaymentMethods.Add(new POSPaymentsMethodVM(paynmethod));



            this.Leyend = pos.Warehouse?.Plaza?.Legend;
            this.TypeSaleItsALayaway = pos.RetailTypeSale.ItsALayaway;
            this.TypeSaleItsAPayment = pos.RetailTypeSale.ItsAPayment;
            

            this.SA_POS_OriginId = pos.SwapOriginPOSId_FK;

            this.Total = pos.Total;

            if (this.TypeSaleItsALayaway == true)
            {
                this.PayBefore = pos.PayBefore;
                this.AmountPendingPayment = pos.PendingPayment;
            }
            if (pos.POS_Origin != null)
            {
                this.SA_POS_OriginFolio = pos.POS_Origin?.Folio;
                this.SA_Pos_Origin_Total = pos.POS_Origin.Total;
                if (pos.POS_Origin.RetailTypeSale.ItsALayaway)
                {
                    this.TotalPayments =pos.POS_Origin.SA_POSPaymentsMethod.Sum(a=>a.AmountMXN)+ pos.POS_Origin.POS_Children.Sum(a => a.Total);
                    this.PayBefore = pos.POS_Origin.PayBefore;
                    this.AmountPendingPayment =  pos.POS_Origin.PendingPayment;
                }
            }

            this.POSCreditPayJoyVM = pos.SA_POSCreditPayJoy != null ? new POSCreditPayJoyVM(pos.SA_POSCreditPayJoy) : null;
            this.POSMonthlyPaymentVM = pos.SA_POSMonthlyPayment != null ? new POSMonthlyPaymentVM(pos.SA_POSMonthlyPayment) : null;

            if (pos.Coupons.Any(a => a.Used == false))
            {
                this.Coupon = new CouponVM(pos.Coupons.Where(a => a.Used == false && a.Discount==false).FirstOrDefault());
            }

            this.IsItSellingTelephoneRecharges = pos.RetailTypeSale.IsItSellingTelephoneRecharges;

            //  <CreditoTotal>
            var RegistroCreditoTotal = pos.CreSA_POS_Credito.Where(a => a.SA_POSId == this.Id).FirstOrDefault();
            if (RegistroCreditoTotal !=null)
            {
                this.CreditoTotalId = RegistroCreditoTotal.CreditoId;
                this.CreditoTotalEstatus = RegistroCreditoTotal.Credito.Estatus.ToString();
                this.CreditoTotalNombreCliente = RegistroCreditoTotal.Credito.Cliente.NombreCompleto;
                this.CreditoTotalMontoCredito = (RegistroCreditoTotal.Credito.TotalCapital + RegistroCreditoTotal.Credito.TotalIntereses);
                this.CreditoTotalSaldoPendiente = pos.PendingPayment ?? 0; 
            }
            //  </CreditoTotal>

        }
    }
}