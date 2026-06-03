using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POSReports
{
    public class POSReportVM:POS.POSVM
    {
        public POSReportVM(Model.SA_POS pos)
        {
            this.Id = pos.Id;
            this.Folio = pos.Folio;
            this.FolioPrefix = string.Format("{0}{1}", pos.Company.CompanyStartFolio.PrefixSale, pos.Folio);
            this.CompanyId = pos.Cat_CompanyId_FK;
            this.FinancialCompany = pos.RetailTypeSale.FinancialCompanyData;
            this.TypeSaleItsAPayment = pos.RetailTypeSale.ItsAPayment;

            this.Status = pos.Status;
            this.StatusName = GetStatusName(pos.Status, pos.SwapOriginPOSId_FK != null);

            this.TypeSaleItsAReturn = pos.RetailTypeSale.ItsAReturn;
            this.Withdrawal = pos.RetailTypeSale.Withdrawal;
            this.RetailTypeSaleId = pos.RetailTypeSaleId_FK;
            this.RetailTypeSale = pos.RetailTypeSale.Name;
            this.BranchOfficeId = pos.Cat_BranchOfficeId_FK;
            this.BranchOffice = pos.Warehouse.Name;
            this.Cat_CustomerId = pos.Cat_CustomerId_FK;
            this.Cat_Customer = pos.Customer.Name;
            this.RequireInvoice = pos.RequireInvoice;
            this.Invoiced = pos.Invoiced;
            this.Subtotal = pos.Subtotal;
            this.Total = pos.Total;
            this.CreatedDate = pos.Created_Date;
            this.CreatedUserName = pos.UserCreated.FullName;

            this.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
            pos.SA_POSPaymentsMethod.ToList()
                                    .ForEach(payment => {

                                        var Pay = new POSPaymentsMethodVM(payment);

                                        if (this.TypeSaleItsAReturn == true)
                                        {
                                            Pay.AmountMXN *= -1;
                                            Pay.Amount *= -1;
                                        }
                                        //else if (this.Withdrawal == true)
                                        //{
                                        //    Pay.AmountMXN *= -1;
                                        //    Pay.Amount *= -1;
                                        //}
                                        this.Lst_PaymentMethods.Add(Pay);
                                    });

            if (pos.SA_POSSwap == null)
            {
                this.Total = pos.Total;
            }
            else
            {
                this.Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN);
            }

            if (this.TypeSaleItsAReturn==true)
            {
                this.Subtotal *= -1;
                this.Total *= -1;
            }
            //if (this.Withdrawal == true)
            //{
            //    this.Subtotal *= -1;
            //    this.Total *= -1;
            //}


            this.PosItems = new List<POSItemsVM>();
            pos.SA_POSItems.ToList()
                           .ForEach(PosItem => {
                               var Item = new POSItemsVM(PosItem,false);
                               if(this.TypeSaleItsAReturn==true)
                               {
                                   Item.Quantity *= -1;
                               }
                               this.PosItems.Add(Item);


                           });

            this.QuantityItems = (int)(this.PosItems.Sum(a => a.Quantity) ?? 0);

           

            this.POSInvoiceDataVM = (this.RequireInvoice && pos.Prospect != null) ? new POSInvoiceDataVM(pos.Prospect) : null;
            this.POSCreditPayJoyVM = pos.SA_POSCreditPayJoy != null ? new POSCreditPayJoyVM(pos.SA_POSCreditPayJoy) : null;
            this.Cat_ProspectId = pos.Cat_ProspectId_FK;

            this.Lst_POSAuditVM = new List<POSAuditVM>();
            pos.SA_POSAuditFiles.ToList().ForEach(file => this.Lst_POSAuditVM.Add(new POSAuditVM(file)));

            this.Lst_PaymentMethods.Where(a => a.Voucher != "")
                                   .ToList()
                                   .ForEach(file => this.Lst_POSAuditVM.Add(new POSAuditVM(file)));

            this.CanYouStillAddTheInvoice = (this.Status != POSStatus.Facturado && this.Status != POSStatus.CanceladoParcial && this.Status != POSStatus.Cancelado);
            TimeSpan DiffDates = DateTime.Now - this.CreatedDate.Value;


            this.EnableBtnSwapPayJoy = (((int)DiffDates.TotalDays <= 5 && this.FinancialCompany == FinancialCompanies.PayJoy) && (pos.POS_Children == null || pos.POS_Children.Count() == 0));

            this.CommentsCancelation = pos.CommentsCancelation;

            this.POSSwapVM = pos.SA_POSSwap != null ? new POSSwapVM(pos.SA_POSSwap) : null;
            this.POSReturn = pos.ReturnStatus;
            

            if (pos.SA_POSSwap != null && pos.POS_Origin != null)
            {
                if (this.PosItems == null)
                    this.PosItems = new List<POSItemsVM>();

                pos.POS_Origin.SA_POSItems.ToList()
                                          .ForEach(a => {
                                              var Item = new POSItemsVM(a);
                                              
                                                  Item.Quantity *= -1;
                                                  Item.Subtotal *= -1;
                                                  Item.Total *= -1;
                                              

                                              this.PosItems.Add(Item);
                                          });

            }

            this.SA_POS_OriginId = pos.SwapOriginPOSId_FK;
            this.SA_POS_OriginFolio = pos.POS_Origin?.Folio;



            this.BranchCode = pos.Warehouse.Code;



            var ReturnPOSData = this.Lst_PaymentMethods.Where(a => a.ReturnPOSId != null).FirstOrDefault();
            if (ReturnPOSData != null)
            {
                this.SA_POS_OriginId = ReturnPOSData.ReturnPOSId;
                this.SA_POS_OriginFolio = ReturnPOSData.RetunrPOsFolio;
            }

            if (pos.RetailTypeSale.ItsALayaway)
            {
                this.Total = pos.SA_POSPaymentsMethod.Sum(a => a.AmountMXN);
            }

            this.Division = pos.Warehouse.Division?.Name;
            this.Zona = pos.Warehouse.Zone?.Name;
            this.Plaza = pos.Warehouse.Plaza?.Name;
            this.Estado = pos.Warehouse.City?.State?.Name;
            this.Ciudad = pos.Warehouse.City?.Name;

        }
    }
}