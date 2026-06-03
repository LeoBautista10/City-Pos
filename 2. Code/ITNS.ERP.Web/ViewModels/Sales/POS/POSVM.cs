using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Web.Validations.Sales.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSVM : IValidatableObject
    {
  
        public string Action { get; set; }//se usa para las validaciones 
        public int? CompanyId { get; set; }
        public int? Id { get; set; }
        
        public string Id_C { get; set; }
        public string Folio { get; set; }
        public POSStatus Status { get; set; }
        public string StatusName { get; set; }
        public string FolioPrefix { get; set; }
        public int? RetailTypeSaleId { get; set; }
        public string RetailTypeSale { get; set; }
        public int? BranchOfficeId { get; set; }
        public string BranchCode { get; set; }
        public string BranchOffice { get; set; }
        public int? Cat_CustomerId { get; set; }
        public string Cat_Customer { get; set; }
        public bool RequireInvoice { get; set; } = false;
        public bool Invoiced { get; set; } = false;

        public bool? ErrorInvoiced { get; set; }
        public string ErrorInvoiceDescription { get; set; }


        public decimal? Subtotal { get; set; }
        public decimal? WithheldTax { get; set; }//Impuesto retenido
        public decimal? TransferTax { get; set; }//Impuesto trasladado
        public decimal? Discount { get; set; }

        public decimal? Total { get; set; }
        public decimal? Cambio { get; set; }

        public bool CanYouChangeBranch { get; set; } = false;
        public DateTime? CreatedDate { get; set; }
        public string CreatedUserName { get; set; }
        public int? Cat_ProspectId { get; set; }
        public string ProspectName { get; set; }
        public string ProspectEmail { get; set; }
        public string ProspectPhone { get; set; }
        public List<POSItemsVM> PosItems { get; set; }
        public int? QuantityItems { get; set; }
        public List<POSPaymentsMethodVM> Lst_PaymentMethods { get; set; }
        public POSInvoiceDataVM POSInvoiceDataVM { get; set; }
        public POSCreditPayJoyVM POSCreditPayJoyVM { get; set; }
        public List<POSAuditVM> Lst_POSAuditVM { get; set; }
        public POSMonthlyPaymentVM POSMonthlyPaymentVM { get; set; }
        public FinancialCompanies? FinancialCompany { get; set; }
        public POSSwapVM POSSwapVM { get; set; }

        public string IMEI { get; set; }

        public POS_TelcelVM POS_TelcelVM { get; set; }
        public bool RequireInsurance { get; set; } = false;

        public string Comments { get; set; }
        public string CommentsReadOnly { get; set; }

        public List<POSTiempoAireVM> POSTiempoAireItems { get; set; }
        #region Manejo Btns front
        public bool CanYouStillAddTheInvoice { get; set; } = false;
        public bool EnableBtnSwapPayJoy { get; set; } = false;
        public bool? EnableBtnCancel { get; set; } = false;
        public bool? EnableBtnFinishLayaway { get; set; }
        public bool EnableBtnReturn { get; set; } = false;
        #endregion

        #region CancelData
        public POSStatus? CancelStatus { get; set; }
        public int? ReasonCancelationId { get; set; }
        public string ReasonCancelation { get; set; }
        public string CommentsCancelation { get; set; }
        #endregion

        #region Devoluciones
        public POSReturn? POSReturn { get; set; } 
        public string CommentsReturned { get; set; }
        public int? FromReturnId { get; set; }        
        public int? CustomerReturnId { get; set; }
        public decimal? AmountReturnMXN { get; set; }
        #endregion

        #region CreditoTotal
        public POS_CreditoTotalVM POS_CreditoTotalVM { get; set; }
        #endregion

        public int? SA_POS_OriginId { get; set; }
        public string SA_POS_OriginFolio { get; set; }

        public bool? TypeSaleItsAPayment { get; set; }//Pago
        public bool? TypeSaleItsALayaway { get; set; }//Apartado
        public bool? TypeSaleItsAReturn { get; set; }//Devolucion
        public bool? TypeSaleItsACancel { get; set; }//Cancelacion
        public string TypeSale_Code { get; set; }

        public List<POSVM> POS_Children { get; set; }// se usa para saber que ventas estan relacionadas entre si(pagos, swaps etc etc )
        public decimal? AmountPendingPayment { get; set; }
        public DateTime? PayBefore { get; set; }
        public decimal? MaximumAmountPerPayment { get; set; }
        public decimal? PercentPayLayaway { get; set; }
        public bool? IsChips { get; set; }
        public bool? IsTag { get; set; }
        public bool? Invoice { get; set; }
        public bool? IsItSellingTelephoneRecharges { get; set; }
        public int? InvoiceId { get; set; }
               
        
        public string FolioInvoice { get; set; }
        public bool? Insurance { get; set; }
        public int? Cat_ArticleId_Insurance { get; set; }
        public string ArticleName_Insurance { get; set; }

        public int? CityId { get; set; }
        public string NameDataTypeSale { get; set; }
        public bool GenerateCoupon { get; set; }
        
        public bool BranchPayJoyPaymentgV2 { get; set; } 
        // se utiliza para evidencia de payjoy
        public string commentAudit { get; set; }
        public PayJoyAuditoriaStatus? StatusEvidence { get; set; }
        public int? StatusEvidenceValue { get; set; }
        public string StatusEviedenceString { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Plaza { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public bool Withdrawal { get; set; }
        public FinancialCompanies? FC { get; set; }
        public bool SalesWithin_Soriana { get; set; }
        public bool AnyPaymentService { get; set; }


        //ckt

        public int? SellerId { get; set; }
        public string Seller { get; set; }
        public int? ProspectadorId { get; set; }
        public string Prospectador { get; set; }
        public string companyRFC { get; set; }

        public bool chipsGift { get; set; }
        public bool ChipGiftOptional { get; set; }
        public string Regex { get; set; }
        public bool ItsTAE { get; set; } = false;

        public string TrackingNumber { get; set; }
        public bool Warning { get; set; } = false;
        public DateTime? Date_Modified { get; set; }

        public POSVM(Model.SA_POS pos, int MaximumDaysSwapPayJoy, int? OnlineOrderOverdueWarningDays)//Index
        {
            this.Id = pos.Id;
            this.Folio = pos.Folio;
            this.FolioPrefix = pos.Folio;
            this.CompanyId = pos.Cat_CompanyId_FK;
            this.FinancialCompany = pos.RetailTypeSale.FinancialCompanyData;
            this.TypeSaleItsAPayment = pos.RetailTypeSale.ItsAPayment;
            this.TypeSaleItsALayaway = pos.RetailTypeSale.ItsALayaway;
            this.TypeSaleItsAReturn = pos.RetailTypeSale.ItsAReturn;
            this.TypeSaleItsACancel = pos.RetailTypeSale.ItsACancel;
            this.IsItSellingTelephoneRecharges = pos.RetailTypeSale.IsItSellingTelephoneRecharges;
            this.TypeSale_Code = pos.RetailTypeSale.Code;
            this.Status = pos.Status;
            this.StatusName = GetStatusName(pos.Status, pos.SwapOriginPOSId_FK != null);

            this.RetailTypeSaleId = pos.RetailTypeSaleId_FK;
            this.RetailTypeSale = pos.RetailTypeSale.Name;
            this.BranchOfficeId = pos.Cat_BranchOfficeId_FK;
            this.BranchOffice = pos.Warehouse.Name;
            this.BranchCode = pos.Warehouse.Code;
            this.Cat_CustomerId = pos.Cat_CustomerId_FK;
            this.Cat_Customer = pos.Customer.Name;
            this.RequireInvoice = pos.RequireInvoice;
            this.RequireInsurance = pos.RequireInsurance;
            this.Invoiced = pos.Invoiced;

            if (this.Invoiced)
            {
                this.InvoiceId = pos.SA_POSInvoice?.InvoiceId_FK;
                //1=Ingreso, 2=Egreso

                this.FolioInvoice = string.Format("{0}{1}",
                                   (pos.SA_POSInvoice?.CFDI_Invoice.Cat_SAT_TypeDocumentId_FK == 1 ? pos.Company.CompanyStartFolio.PrefixInvoice : pos.Company.CompanyStartFolio.PrefixCreditNote),
                                   pos.SA_POSInvoice?.CFDI_Invoice.Folio
                                   );
            }

            this.ErrorInvoiced = pos.ErrorInvoiced;
            this.ErrorInvoiceDescription = pos.ErrorInvoiceDescription;

            this.Lst_PaymentMethods= pos.SA_POSPaymentsMethod.Select(payment => new POSPaymentsMethodVM(payment)).ToList();

         

            this.SalesWithin_Soriana = this.Lst_PaymentMethods.Any(a => a.ItsClubPago);

            this.Subtotal = pos.Subtotal;

            if (pos.SA_POSSwap == null)
                this.Total = pos.Total;
            else
                this.Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN);



            this.CreatedDate = pos.Created_Date;
            this.CreatedUserName = pos.UserCreated.FullName;
            this.QuantityItems = (int)pos.SA_POSItems.Sum(a => a.Quantity - (a.QuantityReturn ?? 0));



            this.CanYouStillAddTheInvoice = (this.Status != POSStatus.Facturado && this.Status != POSStatus.CanceladoParcial && this.Status != POSStatus.Cancelado);
            TimeSpan DiffDates = DateTime.Now - this.CreatedDate.Value;


            this.EnableBtnSwapPayJoy = (((int)DiffDates.TotalDays <= MaximumDaysSwapPayJoy && this.FinancialCompany == FinancialCompanies.PayJoy && !this.Lst_PaymentMethods.Any(a => a.ItsClubPago)) && (pos.POS_Children == null || pos.POS_Children.Count() == 0));


            this.Comments = pos.Comments;
            this.CommentsReadOnly = pos.Comments;

            this.CommentsCancelation = pos.CommentsCancelation;
            this.ReasonCancelationId = pos.ReasonCancelationId_FK;
            this.ReasonCancelation = pos.RetailReasonForCancellation?.Code == null ? "" : string.Format("{0} || {1}", pos.RetailReasonForCancellation?.Code, pos.RetailReasonForCancellation?.Name);

            this.POSSwapVM = pos.SA_POSSwap != null ? new POSSwapVM(pos.SA_POSSwap) : null;
            this.POSReturn = pos.ReturnStatus;
            this.CommentsReturned = pos.CommentsReturned;
            this.Cat_ProspectId = pos.Cat_ProspectId_FK;

            if (pos.SA_POSSwap != null && pos.POS_Origin != null)
            {
                if (this.PosItems == null)
                    this.PosItems = new List<POSItemsVM>();

                

                pos.POS_Origin.SA_POSItems.ToList()
                                          .ForEach(a => {
                                              var Item = new POSItemsVM(a);
                                              //if (!InOperation)
                                              //{
                                              Item.Quantity *= -1;
                                              Item.Subtotal *= -1;
                                              Item.Total *= -1;
                                              //}


                                              this.PosItems.Add(Item);
                                          });

            }

            this.SA_POS_OriginId = pos.SwapOriginPOSId_FK;
            this.SA_POS_OriginFolio = pos.POS_Origin?.Folio;


            if (this.FinancialCompany == FinancialCompanies.PayJoy)
            {
                this.EnableBtnCancel = (this.POSSwapVM == null &&
                                 this.POSReturn == null &&
                                 //!this.Invoiced &&
                                 this.Status != POSStatus.Apartado &&
                                 this.Status != POSStatus.Cancelado &&
                                this.SA_POS_OriginId == null &&
                                this.TypeSaleItsALayaway != true &&
                                pos.POS_Children.All(a => a.Status == POSStatus.Cancelado) &&
                                !this.Lst_PaymentMethods.Any(a => a.ItsClubPago)
                                 );
                if ((this.Status == POSStatus.VentaNoProcesada || this.Status == POSStatus.EsperandoPago) && this.Lst_PaymentMethods.Any(a => a.ItsClubPago))
                    this.EnableBtnCancel = true;



            }
            else
            {
                this.EnableBtnCancel = (this.POSSwapVM == null &&
                                                 this.POSReturn == null &&
                                                 !this.Invoiced &&
                                                 this.Status != POSStatus.Apartado &&
                                                 this.Status != POSStatus.Cancelado &&
                                                this.SA_POS_OriginId == null &&
                                                this.TypeSaleItsALayaway != true &&
                                                pos.POS_Children.All(a => a.Status == POSStatus.Cancelado) &&
                                                !this.Lst_PaymentMethods.Any(a => a.ItsClubPago)
                                                 );

                if ((this.Status == POSStatus.VentaNoProcesada || this.Status == POSStatus.EsperandoPago) && this.Lst_PaymentMethods.Any(a => a.ItsClubPago))
                    this.EnableBtnCancel = true;


            }


            if (this.FinancialCompany == FinancialCompanies.CreditoTotal)
            {
                this.POS_CreditoTotalVM = new POS_CreditoTotalVM();
                POS_CreditoTotalVM.SA_POSId = pos.Id;
                var rel = pos.CreSA_POS_Credito.FirstOrDefault(a => a.SA_POSId == pos.Id);
                if (rel != null)
                {
                    POS_CreditoTotalVM.CreditoId = rel.CreditoId;
                    POS_CreditoTotalVM.SalesWithin_Soriana = !string.IsNullOrEmpty(rel.Credito.ClubPagoReferencia);
                }

                if ((this.Status == POSStatus.VentaNoProcesada || this.Status == POSStatus.EsperandoPago) && this.Lst_PaymentMethods.Any(a => a.ItsClubPago))

                    this.EnableBtnCancel = true;

            }




            var ReturnPOSData = this.Lst_PaymentMethods.Where(a => a.ReturnPOSId != null).FirstOrDefault();
            if (ReturnPOSData != null)
            {
                this.SA_POS_OriginId = ReturnPOSData.ReturnPOSId;
                this.SA_POS_OriginFolio = ReturnPOSData.RetunrPOsFolio;
            }

            if (pos.RetailTypeSale.ItsALayaway)
            {
                this.POS_Children = new List<POSVM>();

                var FirtsPay = new POSVM()
                {
                    Id = this.Id,
                    Id_C = this.Id_C,
                    Folio = this.Folio,
                    FolioPrefix = this.FolioPrefix,
                    Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN),
                    CreatedDate = this.CreatedDate,
                };

                this.POS_Children.Add(FirtsPay);
                pos.POS_Children?.ToList()?.ForEach(chilPO => this.POS_Children.Add(new POSVM(chilPO, false, false)));


                this.PayBefore = pos.PayBefore;
                this.AmountPendingPayment = pos.PendingPayment;
                if (PayBefore == null)
                {
                    this.PayBefore = DateTime.Now;
                }
                this.EnableBtnFinishLayaway = (this.Status == POSStatus.Apartado && (this.PayBefore.Value < DateTime.Now));

                this.Total = FirtsPay.Total;
                this.Subtotal = FirtsPay.Subtotal;
            }

            this.ProspectName = pos.Prospect?.Name;
            this.ProspectEmail = pos.Prospect?.Email;
            this.ProspectPhone = pos.Prospect?.PhoneNumber;



            this.IsChips = pos.RetailTypeSale.IsChips;
            this.IsTag = pos.RetailTypeSale.IsTag;
            this.Invoice = pos.RetailTypeSale.Invoice;
            this.Insurance = pos.RetailTypeSale.Insurance;
            this.Withdrawal = pos.RetailTypeSale.Withdrawal;
            this.Cat_ArticleId_Insurance = pos.RetailTypeSale.Cat_ArticleId_Insurance;


            this.commentAudit = pos.SA_POSPayJoyAudit.Select(s => s.Comment).FirstOrDefault();
            this.StatusEvidence = pos.SA_POSPayJoyAudit.Select(s => s.Status).FirstOrDefault();
            this.StatusEvidenceValue = (int?)pos.SA_POSPayJoyAudit.Select(s => s.Status).FirstOrDefault();
            this.StatusEviedenceString = GetStatusNameEvidence(pos.SA_POSPayJoyAudit.Select(s => s.Status).FirstOrDefault());

            if (pos.RetailTypeSale.Withdrawal)
            {
                //this.Total = this.Total * -1;
                this.Comments += pos.RetailReasonForCancellation?.Name;
            }
            this.AnyPaymentService = this.PosItems?.Where(a => a.TAE_PaymentService == false).Any() ?? false;


            this.companyRFC = pos.Warehouse.Company.RFC;
            this.SellerId = pos.Created_User;

            this.ProspectadorId = pos.CKT_ProspectadorId_Fk;
            this.Prospectador = pos.CKT_Prospectador?.Name + " " + pos.CKT_Prospectador?.LastName;
            this.ChipGiftOptional = pos.RetailTypeSale.ChipGiftOptional;

            if (pos.SA_POSLocation!=null)
              this.TrackingNumber = pos.SA_POSLocation.TrackingNumber;


            Warning = OnlineOrderOverdueWarningDays != null &&
            (DateTime.Now.Date - pos.Created_Date.Date).TotalDays > OnlineOrderOverdueWarningDays.Value && pos.Status== POSStatus.RecoleccionPendiente;

            if (pos.Modified_Date != null)
                this.Date_Modified = pos.Modified_Date;

        }

        public POSVM(Model.SA_POS pos, bool Swap = false, bool InOperation = true)
        {
            this.Id = pos.Id;
            this.Folio = pos.Folio;
            this.FolioPrefix = pos.Folio; //string.Format("{0}{1}", pos.Company.CompanyStartFolio.PrefixSale, pos.Folio);
            this.CompanyId = pos.Cat_CompanyId_FK;
            this.FinancialCompany = pos.RetailTypeSale.FinancialCompanyData;
            FC = pos.RetailTypeSale.FinancialCompanyData;
            this.TypeSaleItsAPayment = pos.RetailTypeSale.ItsAPayment;
            this.TypeSaleItsALayaway = pos.RetailTypeSale.ItsALayaway;
            this.TypeSaleItsAReturn = pos.RetailTypeSale.ItsAReturn;
            this.TypeSaleItsACancel = pos.RetailTypeSale.ItsACancel;
            this.TypeSale_Code = pos.RetailTypeSale.Code;
            this.IsItSellingTelephoneRecharges = pos.RetailTypeSale.IsItSellingTelephoneRecharges;

            this.Status = pos.Status;
            

            this.RetailTypeSaleId = pos.RetailTypeSaleId_FK;
            this.RetailTypeSale = pos.RetailTypeSale.Name;
            this.BranchOfficeId = pos.Cat_BranchOfficeId_FK;
            this.BranchOffice = pos.Warehouse.Name;
            this.BranchCode = pos.Warehouse.Code;
            this.Cat_CustomerId = pos.Cat_CustomerId_FK;
            this.Cat_Customer = pos.Customer.Name;
            this.RequireInvoice = pos.RequireInvoice;
            this.RequireInsurance = pos.RequireInsurance;
            this.Invoiced = pos.Invoiced;


            if (this.Invoiced)
            {
                this.InvoiceId = pos.SA_POSInvoice?.InvoiceId_FK;
                //1=Ingreso, 2=Egreso

                this.FolioInvoice = string.Format("{0}{1}",
                                   (pos.SA_POSInvoice?.CFDI_Invoice.Cat_SAT_TypeDocumentId_FK == 1 ? pos.Company.CompanyStartFolio.PrefixInvoice : pos.Company.CompanyStartFolio.PrefixCreditNote),
                                   pos.SA_POSInvoice?.CFDI_Invoice.Folio
                                   );


            }
            this.ErrorInvoiced = pos.ErrorInvoiced;
            this.ErrorInvoiceDescription = pos.ErrorInvoiceDescription;

            this.Lst_PaymentMethods = pos.SA_POSPaymentsMethod.Select(a => new POSPaymentsMethodVM(a))
                                                              .ToList();
            


            this.Subtotal = pos.Subtotal;

            if (pos.SA_POSSwap == null)
            {
                this.Total = pos.Total;
            }
            else
            {
                this.Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN);
            }

            this.CreatedDate = pos.Created_Date;
            this.CreatedUserName = pos.UserCreated.FullName;

            this.PosItems = new List<POSItemsVM>();
            
            this.PosItems = pos.SA_POSItems.Select(PosItem => new POSItemsVM(PosItem, Swap))
                                            .ToList();
     
            this.QuantityItems = ((int)(this.PosItems.Sum(a => a.Quantity) ?? 0) - (int)(this.PosItems.Sum(a => a.QuantityReturn) ?? 0));


            if (this.RequireInvoice)
                this.POSInvoiceDataVM = new POSInvoiceDataVM();

            this.POSInvoiceDataVM = (this.RequireInvoice && pos.Prospect != null) ? new POSInvoiceDataVM(pos.Prospect) : new POSInvoiceDataVM();
            this.POSCreditPayJoyVM = pos.SA_POSCreditPayJoy != null ? new POSCreditPayJoyVM(pos.SA_POSCreditPayJoy) : null;
            this.POS_TelcelVM = pos.SA_POSCreditPayJoy != null ? new POS_TelcelVM(pos.SA_POSCreditPayJoy) : null;
            this.Cat_ProspectId = pos.Cat_ProspectId_FK;

            this.Lst_POSAuditVM = new List<POSAuditVM>();
            pos.SA_POSAuditFiles.ToList().ForEach(file => this.Lst_POSAuditVM.Add(new POSAuditVM(file)));

            this.Lst_PaymentMethods.Where(a => a.Voucher != "")
                                   .ToList()
                                   .ForEach(file => this.Lst_POSAuditVM.Add(new POSAuditVM(file)));

            this.CanYouStillAddTheInvoice = (this.Status != POSStatus.Facturado && this.Status != POSStatus.CanceladoParcial && this.Status != POSStatus.Cancelado);
            TimeSpan DiffDates = DateTime.Now - this.CreatedDate.Value;


            this.EnableBtnSwapPayJoy = (((int)DiffDates.TotalDays <= pos.Company.CompanyConfigPOS.MaximumDaysSwapPayJoy && this.FinancialCompany == FinancialCompanies.PayJoy) && (pos.POS_Children == null || pos.POS_Children.Count() == 0));

            this.Comments = pos.Comments;
            this.CommentsReadOnly = pos.Comments;

            this.CommentsCancelation = pos.CommentsCancelation;
            this.ReasonCancelationId = pos.ReasonCancelationId_FK;
            this.ReasonCancelation = string.Format("{0} || {1}", pos.RetailReasonForCancellation?.Code, pos.RetailReasonForCancellation?.Name);

            this.POSSwapVM = pos.SA_POSSwap != null ? new POSSwapVM(pos.SA_POSSwap) : null;
            this.POSReturn = pos.ReturnStatus;
            this.CommentsReturned = pos.CommentsReturned;

            if (pos.SA_POSSwap != null && pos.POS_Origin != null)
            {
                if (this.PosItems == null)
                    this.PosItems = new List<POSItemsVM>();

                pos.POS_Origin.SA_POSItems.ToList()
                                          .ForEach(a => {
                                              var Item = new POSItemsVM(a);
                                              if (!InOperation)
                                              {
                                                  if (Item.Gift == false) // El item es un regalo. No modificar a negativos.
                                                  {
                                                      Item.Quantity *= -1;
                                                      Item.Subtotal *= -1;
                                                      Item.Total *= -1;
                                                  }
                                              }


                                              this.PosItems.Add(Item);
                                          });

            }

            this.SA_POS_OriginId = pos.SwapOriginPOSId_FK;
            this.SA_POS_OriginFolio = pos.POS_Origin?.Folio;
            


            this.EnableBtnCancel = (this.POSSwapVM == null &&
                                   this.POSReturn == null &&
                                   !this.Invoiced &&
                                   this.Status != POSStatus.Apartado &&
                                   this.Status != POSStatus.Cancelado &&
                                  this.SA_POS_OriginId == null &&
                                  this.TypeSaleItsALayaway != true &&
                                  pos.POS_Children.All(a => a.Status == POSStatus.Cancelado)
                                   );



            var ReturnPOSData = this.Lst_PaymentMethods.Where(a => a.ReturnPOSId != null).FirstOrDefault();
            if (ReturnPOSData != null)
            {
                this.SA_POS_OriginId = ReturnPOSData.ReturnPOSId;
                this.SA_POS_OriginFolio = ReturnPOSData.RetunrPOsFolio;
            }

            if (pos.RetailTypeSale.ItsALayaway)
            {
                this.POS_Children = new List<POSVM>();

                var FirtsPay = new POSVM()
                {
                    Id = this.Id,
                    Id_C = this.Id_C,
                    Folio = this.Folio,
                    FolioPrefix = this.FolioPrefix,
                    Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN),
                    CreatedDate = this.CreatedDate,
                };

                this.POS_Children.Add(FirtsPay);
                pos.POS_Children?.ToList()?.ForEach(chilPO => this.POS_Children.Add(new POSVM(chilPO, false, false)));


                this.PayBefore = pos.PayBefore;
                this.AmountPendingPayment = pos.PendingPayment;
                if (PayBefore == null)
                {
                    this.PayBefore = DateTime.Now;
                }
                this.EnableBtnFinishLayaway = (this.Status == POSStatus.Apartado && (this.PayBefore.Value < DateTime.Now));

                this.Total = FirtsPay.Total;
                this.Subtotal = FirtsPay.Subtotal;
            }

            this.ProspectName = pos.Prospect?.Name;
            this.ProspectEmail = pos.Prospect?.Email;
            this.ProspectPhone = pos.Prospect?.PhoneNumber;



            this.IsChips = pos.RetailTypeSale.IsChips;
            this.IsTag = pos.RetailTypeSale.IsTag;
            this.Invoice = pos.RetailTypeSale.Invoice;
            this.Insurance = pos.RetailTypeSale.Insurance;
            this.Cat_ArticleId_Insurance = pos.RetailTypeSale.Cat_ArticleId_Insurance;


            this.commentAudit = pos.SA_POSPayJoyAudit.Select(s => s.Comment).FirstOrDefault();
            this.StatusEvidence = pos.SA_POSPayJoyAudit.Select(s => s.Status).FirstOrDefault();
            this.StatusEvidenceValue = (int?)pos.SA_POSPayJoyAudit.Select(s => s.Status).FirstOrDefault();
            this.StatusEviedenceString = GetStatusNameEvidence(pos.SA_POSPayJoyAudit.Select(s => s.Status).FirstOrDefault());
            this.AnyPaymentService = this.PosItems?.Any(a => a.TAE_PaymentService == false) ?? false;

            //this.AnyPaymentService = this.PosItems?.Where(a => a.TAE_PaymentService == false).Any()??false;
            this.StatusName = GetStatusName(pos.Status, pos.SwapOriginPOSId_FK != null,AnyPaymentService);

            this.companyRFC = pos.Warehouse.Company.RFC;
            this.SellerId = pos.Created_User;
            this.ProspectadorId = pos.CKT_ProspectadorId_Fk;
            this.Prospectador = pos.CKT_Prospectador?.Name + " " + pos.CKT_Prospectador?.LastName;
            this.Withdrawal = pos.RetailTypeSale.Withdrawal;
            this.ChipGiftOptional = pos.RetailTypeSale.ChipGiftOptional;
            this.Regex = pos.SA_POSItems
                    .Select(z => z.CellPhoneMinutes?.Regex)  
                    .FirstOrDefault(r => !string.IsNullOrEmpty(r));


        }
        public POSVM() {
            this.StatusEvidence = PayJoyAuditoriaStatus.Pending;
            this.StatusEvidenceValue =(int)PayJoyAuditoriaStatus.Pending;
            this.GenerateCoupon = false;
            this.AnyPaymentService = false;
            //this.POSInvoiceDataVM = new POSInvoiceDataVM();
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            return new POSVMValidator()
                                        .Validate(this)?
                                        .Errors
                                        .Select(error => new ValidationResult(error.ErrorMessage, new[] { error.PropertyName }));

        }

        public string GetStatusName(POSStatus status, bool AnyOrigin=false, bool PayServiceExtenernal=false)
        {

            switch (status)
            {
                case POSStatus.Ticket:
                    return Resource.Ticket;
                case POSStatus.CapturandoDatosFactura:
                    return Resource.CapturingInvoiceData;
                case POSStatus.CapturandoDatosAuditoria:
                    return Resource.CapturingEvidence;
                case POSStatus.VentaCerrada:
                    return (AnyOrigin ? Resource.Applied : string.Format("{0} {1}", Resource.Sale, Resource.Closed));
                case POSStatus.VentaTerminada:
                    return (AnyOrigin ? Resource.Applied : string.Format("{0} {1}", Resource.Sale, Resource.Finished));
               
                case POSStatus.Facturado:
                    return Resource.Invoiced;
                case POSStatus.CanceladoParcial:
                    return Resource.PartialCanceled;
                case POSStatus.Cancelado:
                    return Resource.Cancelled;
                case POSStatus.CapturandoProspecto:
                    return Resource.Working;
                case POSStatus.Apartado:
                    return Resource.Layaway;
                case POSStatus.RecargaProceso:
                    return PayServiceExtenernal?"Pago servicio en proceso":"Tiempo aire en proceso";
                case POSStatus.EsperandoPago:
                    return Resource.WaitingForPayment;
                case POSStatus.VentaNoProcesada:
                    return "Venta no procesada";
                case POSStatus.RecoleccionPendiente:
                    return "Recolección pendiente";
                default:
                    return "N/A";
            }

        }


        public string GetStatusNameEvidence(PayJoyAuditoriaStatus status)
        {

            switch (status)
            {
                case PayJoyAuditoriaStatus.Autorizhed:
                    return Resource.Authorized;
                case PayJoyAuditoriaStatus.Rejected:
                    return Resource.Rejected;
                case PayJoyAuditoriaStatus.Pending:
                    return Resource.Pending;
                case PayJoyAuditoriaStatus.AutomticDischarge:
                    return "Baja Automatica";

                default:
                    return "Sín revisión";
            }

        }


    }

   
}