using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POSReports
{
    public class POSReportItemsVM : POS.POSItemsVM
    {



        public string Folio { get; set; }
        public POSStatus Status { get; set; }
        public string StatusName { get; set; }
        public string FolioPrefix { get; set; }
        public FinancialCompanies? FinancialCompany { get; set; }
        public int? CompanyId { get; set; }
        public bool? TypeSaleItsAPayment { get; set; }//Pago
        public int? RetailTypeSaleId { get; set; }
        public string RetailTypeSale { get; set; }
        public int? BranchOfficeId { get; set; }
        public string CodeBranch { get; set; }
        public string BranchOffice { get; set; }
        public string CodeItem { get; set; }
        public string NameItem { get; set; }
        public string Description { get; set; }
        public int? Cat_CustomerId { get; set; }
        public string Cat_Customer { get; set; }
        public bool RequireInvoice { get; set; } = false;
        public bool Invoiced { get; set; } = false;
        public DateTime? CreatedDate { get; set; }
        public string CreatedUserName { get; set; }

        public int? SA_POS_OriginId { get; set; }
        public string SA_POS_OriginFolio { get; set; }
        public POSReturn? POSReturn { get; set; }

        public int? Group_Id { get; set; }
        public string Group { get; set; }
        public string Group2 { get; set; }
        public string Group3 { get; set; }
        public decimal Qty { get; set; }
        public int? InvoiceFolio { get; set; }
        public string Serie { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string FolioCut { get; set; }
        public string DateCut { get; set; }
        public decimal? Cost { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal? TotalAverageCost { get; set; }
        public decimal? AverageCost { get; set; }
        public decimal IVA { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Plaza { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string ItemDescriptionAnalisis { get; set; } // analisis de ventas
        public string PosComments { get; set; }
        public string Tag { get; set; }
        
        public string TPV { get; set; }
        public string InvoiceFolioString { get; set; }

        public decimal OCCost { get; set; }
        public decimal TotalOCCost { get; set; }

        public bool TypeSaleReturn { get; set; } // devolucion
        public bool TypeSaleCancel { get; set; } // cancelacion
        public string ReasonCancelation { get; set; }
        public string Prospectador { get; set; }
        public bool IsItSellingTelephoneRecharges { get; set; }
        public List<POSPaymentsMethodVM> Lst_PaymentMethods { get; set; }
        public string Cl4 { get; set; }
        public string Cl5 { get; set; }
        public string Provider { get; set; }
        public string Sku { get; set; }
        public string Plan { get; set; }
        public string Autthorization { get; set; }
        public int TypePos { get; set; }
        public string BranchSoriana { get; set; }
        public string Reference { get; set; }
        public POSReportItemsVM(Model.SA_POSItems item)
        {
            this.InvoiceFolioString = item.SA_POS.SA_POSInvoice?.CFDI_Invoice ==null?"": item.SA_POS.SA_POSInvoice?.CFDI_Invoice?.Folio.ToString();
            this.POSId = item.SA_POSId_FK;
            this.Id = item.Id;
            this.Qty = item.Quantity;
            this.Group_Id = item.Article.SubGroup.Group.Id;
            this.Group = item.Article.SubGroup.Group.Name;
            this.Group2 = item.Article.SubGroup.Name;
            this.Group3 = item.Article.ThirdGroup?.Name;
            this.POSReturn = item.SA_POS.ReturnStatus;
            this.SA_POS_OriginId = item.SA_POS.SwapOriginPOSId_FK;
            this.SA_POS_OriginFolio = item.SA_POS.POS_Origin?.Folio;
            this.Folio = item.SA_POS.Folio;
            this.FolioPrefix = string.Format("{0}{1}", item.SA_POS.Company.CompanyStartFolio.PrefixSale, item.SA_POS.Folio);
            this.CompanyId = item.SA_POS.Cat_CompanyId_FK;
            this.FinancialCompany = item.SA_POS.RetailTypeSale.FinancialCompanyData;
            this.TypeSaleItsAPayment = item.SA_POS.RetailTypeSale.ItsAPayment;

            this.Status = item.SA_POS.Status;
            POSVM status = new POSVM();
            this.StatusName = status.GetStatusName(item.SA_POS.Status, item.SA_POS.SwapOriginPOSId_FK != null);

            this.RetailTypeSaleId = item.SA_POS.RetailTypeSaleId_FK;
            this.RetailTypeSale = item.SA_POS.RetailTypeSale.Name;
            this.BranchOfficeId = item.SA_POS.Cat_BranchOfficeId_FK;
            this.CodeBranch = item.SA_POS.Warehouse.Code;
            this.BranchOffice = item.SA_POS.Warehouse.Name;
            this.Cat_CustomerId = item.SA_POS.Cat_CustomerId_FK;
            this.Cat_Customer = item.SA_POS.Customer.Name;
            this.RequireInvoice = item.SA_POS.RequireInvoice;
            this.Invoiced = item.SA_POS.Invoiced;
            this.CreatedDate = item.SA_POS.Created_Date;
            this.CreatedUserName = item.SA_POS.UserCreated.FullName;

            this.CodeItem = item.Article.Code;
            this.NameItem = item.Article.Name;
            this.Description = item.Article.Description;

            this.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
            item.SA_POS.SA_POSPaymentsMethod.ToList()
                                    .ForEach(payment => this.Lst_PaymentMethods
                                                            .Add(new POSPaymentsMethodVM(payment)));


            this.Departure = 0;
            this.ItemId = item.Cat_ItemId_FK;
            this.Avalaible = 0;
            this.Quantity = item.Quantity;
            this.Price = item.UnitPrice;
            this.Subtotal = item.SubTotal;
            this.Total = item.Total;

            if (item.SA_POS.SA_POSSwap == null)
            {
                this.Total = item.Total;
            }
            else
            {
                this.Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN);
            }



            this.Swap = Swap;
            this.QuantityReturn = item.QuantityReturn;
            this.Cancel = item.Cancelled;


            this.Serie = item.Article.Serialized ? item.SA_POSItemsLot.FirstOrDefault()?.Warehouse_LotItem.NoSerie:string.Empty;

            this.ItemDescription = item.Article.GetFullName_POS;

            this.PhoneNumber = item.PhoneNumber;
            if (item.CellPhoneMinutes != null)
            {
                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(item.CellPhoneMinutes.Description);
                NewItemDescription.Append(" - ");
                NewItemDescription.Append(item.CellPhoneMinutes.Amount);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(item.PhoneNumber);
                NewItemDescription.Append(" / Codigo autorización: ");
                NewItemDescription.Append(item.AuthorizationCode);
                this.ItemDescription = NewItemDescription.ToString();

                /// SERVICES - SIEMPRE ENTRARAN AQUI 

                this.Provider = item.CellPhoneMinutes.SupplierTAE.ToString();
                this.Sku = item.CellPhoneMinutes.Sku;
                this.Plan = item.CellPhoneMinutes.Description + "" + item.CellPhoneMinutes.Amount;
                this.Autthorization = item.AuthorizationCode;

            }

            this.TypePos = item.SA_POS.Warehouse.Company.CompanySystemAlteration.POSType;
            if (item.Article.SubGroup.Code.ToUpper() == "SIM")
            {

                var Number = item.PhoneNumber ?? (item.SA_POS.SA_POSCreditPayJoy?.PhoneNumber);
                var DescChips = new StringBuilder();
                DescChips.Append(this.ItemDescription);
                DescChips.Append(" / ");
                DescChips.Append(Number);
                this.ItemDescription = DescChips.ToString();
            }

            ///venta TELCEL PAGOS CREDITO
            if (item.SA_POS.Warehouse.Company.CompanySystemAlteration.POSType == 2)
            {
                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(item.SA_POS.Comments);
                this.ItemDescription = NewItemDescription.ToString();
            }
            var NumberPhone = "";
            var Contract = "";
            if (item.SA_POS.RetailTypeSale.ItsAPayment && item.SA_POS.Warehouse.Company.CompanySystemAlteration.POSType == 1)
            {

                
                    NumberPhone = item.SA_POS.SA_POSMonthlyPayment?.PhoneNumber;
                    Contract = item.SA_POS.SA_POSMonthlyPayment?.Tag;

                    var NewItemDescription = new StringBuilder();
                    NewItemDescription.Append(this.ItemDescription);
                    NewItemDescription.Append(" / ");
                    NewItemDescription.Append(Contract);
                    NewItemDescription.Append(" / ");
                    NewItemDescription.Append(NumberPhone);
                    this.ItemDescription = NewItemDescription.ToString();
             

            }



            this.Gift = item.ItIsAGift;

            this.InvoiceFolio = item.SA_POS.SA_POSInvoice?.CFDI_Invoice?.Folio;
            this.Brand = item.Article.Cat_Brand?.Name;
            this.Model = item.Article.Classification_2?.Name;


            this.Cost = (decimal)this.Price / 1.08m;

            //this.Cost = item.Article.WarehouseItem.SelectMany(x => x.Warehouse_Lot).Select(x => x.UnitCost).FirstOrDefault();
            this.IVA = (decimal)this.Cost * 0.08m;
            //this.Cost = item.SA_POSItemsLot.First()?.Warehouse_LotItem.Warehouse_Lot.UnitCost;


            this.FolioCut = item.SA_POS.BoxCutPOS.Count==0?"": string.Format("{0}{1}{2}", "1", item.SA_POS.Warehouse.Code, item.SA_POS.BoxCutPOS.Select(x => x.BoxCut.Folio).FirstOrDefault().ToString("D6"));

            this.DateCut = item.SA_POS.BoxCutPOS.Count == 0 ? "" : item.SA_POS.BoxCutPOS.Select(x => x.BoxCut.Created_Date).FirstOrDefault().ToString();
            this.Division = item.SA_POS.Warehouse.Division.Name;
            this.Zona = item.SA_POS.Warehouse.Zone.Name;
            this.Plaza = item.SA_POS.Warehouse.Plaza.Name;
            this.Estado = item.SA_POS.Warehouse.City.State.Name;
            this.Ciudad = item.SA_POS.Warehouse.City.Name;


            this.ItemDescriptionAnalisis = string.Format("{0} /{1}/ {2}", item.Article.GetFullName_POSAnalisis, Contract, NumberPhone);///para analisis de ventas para no afectar lo que ya esta 

            this.ItemDescriptionAnalisis = item.Article.GetFullName_POSAnalisis;

            if (!string.IsNullOrWhiteSpace(Contract) && !string.IsNullOrWhiteSpace(NumberPhone))
            {
                this.ItemDescriptionAnalisis += $" /{Contract} /{NumberPhone}";
            }



            this.PosComments = item.SA_POS.Comments;

            if (item.SA_POS.SA_POSCreditPayJoy != null)
                this.Tag = item.SA_POS.SA_POSCreditPayJoy.TAG;

            if (item.SA_POS.RetailTypeSale.ItsAPayment && item.SA_POS.SA_POSMonthlyPayment != null)
                this.Tag = item.SA_POS.SA_POSMonthlyPayment.Tag;

            if (item.SA_POS.CreSA_POS_Credito.Any())
            {
                this.Tag = item.SA_POS.CreSA_POS_Credito.FirstOrDefault().CreditoId.ToString();
            }

            this.TPV = item.SA_POS.SA_POSPaymentsMethod.FirstOrDefault(x => !string.IsNullOrEmpty(x.CompanyDevices?.Code))?.CompanyDevices?.Code ?? "";
            this.TypeSaleReturn = item.SA_POS.RetailTypeSale.ItsAReturn;
            this.TypeSaleCancel = item.SA_POS.RetailTypeSale.ItsACancel;

            if (item.SA_POS.RetailTypeSale.Withdrawal)
            {
                this.Total = this.Total * -1;
            }
            this.ReasonCancelation = item.SA_POS.RetailReasonForCancellation?.Code == null ? "" : string.Format("{0} || {1}", item.SA_POS.RetailReasonForCancellation?.Code, item.SA_POS.RetailReasonForCancellation?.Name);
            this.Prospectador = item.SA_POS.CKT_Prospectador?.Name + " " + item.SA_POS.CKT_Prospectador?.LastName;

            this.IsItSellingTelephoneRecharges = item.SA_POS.RetailTypeSale.IsItSellingTelephoneRecharges;

            this.Cl4 = item.Article.Classification_4?.Name;
            this.Cl5 = item.Article.Classification_5?.Name;

            this.BranchSoriana = item.SA_POS.Warehouse.SorianaID;
            this.Reference = item.SA_POS?
                    .SA_POSPaymentsMethod?
                    .Where(z => z.ItsClubPago)
                    .Select(x => x.SA_POSPaymentsMethodExtraInfo?.Referencia)
                    .FirstOrDefault() ?? "";
        }

        public POSReportItemsVM(Model.SA_POSItems item, bool Cost)
        {
            this.InvoiceFolioString = item.SA_POS.SA_POSInvoice?.CFDI_Invoice == null ? "" : item.SA_POS.SA_POSInvoice?.CFDI_Invoice?.Folio.ToString();
            this.POSId = item.SA_POSId_FK;
            this.Id = item.Id;
            this.Qty = item.Quantity;
            this.Group_Id = item.Article.SubGroup.Group.Id;
            this.Group = item.Article.SubGroup.Group.Name;
            this.Group2 = item.Article.SubGroup.Name;
            this.Group3 = item.Article.ThirdGroup?.Name;
            this.POSReturn = item.SA_POS.ReturnStatus;
            this.SA_POS_OriginId = item.SA_POS.SwapOriginPOSId_FK;
            this.SA_POS_OriginFolio = item.SA_POS.POS_Origin?.Folio;
            this.Folio = item.SA_POS.Folio;
            this.FolioPrefix = string.Format("{0}{1}", item.SA_POS.Company.CompanyStartFolio.PrefixSale, item.SA_POS.Folio);
            this.CompanyId = item.SA_POS.Cat_CompanyId_FK;
            this.FinancialCompany = item.SA_POS.RetailTypeSale.FinancialCompanyData;
            this.TypeSaleItsAPayment = item.SA_POS.RetailTypeSale.ItsAPayment;
            this.TypeSaleReturn = item.SA_POS.RetailTypeSale.ItsAReturn;
            this.TypeSaleCancel = item.SA_POS.RetailTypeSale.ItsACancel;
            this.Status = item.SA_POS.Status;
            POSVM status = new POSVM();
            this.StatusName = status.GetStatusName(item.SA_POS.Status, item.SA_POS.SwapOriginPOSId_FK != null);

            this.RetailTypeSaleId = item.SA_POS.RetailTypeSaleId_FK;
            this.RetailTypeSale = item.SA_POS.RetailTypeSale.Name;
            this.BranchOfficeId = item.SA_POS.Cat_BranchOfficeId_FK;
            this.CodeBranch = item.SA_POS.Warehouse.Code;
            this.BranchOffice = item.SA_POS.Warehouse.Name; 

            this.CodeItem = item.Article.Code;
            this.NameItem = item.Article.Name;
            this.Description = item.Article.Description;
             
            this.ItemId = item.Cat_ItemId_FK; 
            this.Quantity = item.Quantity;
            this.Price = item.UnitPrice;
            this.Subtotal = item.SubTotal;
            this.Total = item.Total; 
            this.Swap = Swap;
            this.QuantityReturn = item.QuantityReturn;
            this.Cancel = item.Cancelled; 

            this.Serie = item.Article.Serialized ? item.SA_POSItemsLot.FirstOrDefault()?.Warehouse_LotItem.NoSerie : string.Empty;

            this.ItemDescription = item.Article.GetFullName_POS;
            var NumberPhone = "";
            var Contract = "";
            if (item.SA_POS.RetailTypeSaleId_FK == 16)
            {
                NumberPhone = item.SA_POS.SA_POSMonthlyPayment.PhoneNumber;
                Contract = item.SA_POS.SA_POSMonthlyPayment.Tag;

                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(Contract);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(NumberPhone);
                this.ItemDescription = NewItemDescription.ToString();

            } 
            this.Gift = item.ItIsAGift; 
            this.Brand = item.Article.Cat_Brand?.Name;
            this.Model = item.Article.Classification_2?.Name;

            this.Cost = item.SA_POSItemsLot.Count() == 0 ? item.UnitPrice : item.SA_POSItemsLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost;
            this.AverageCost = item.Article.AverageCost == 0 ? this.Cost: item.Article.AverageCost;
            this.OCCost = item.Article.OCCost == 0 ? this.Cost.Value : item.Article.OCCost; 
            
            decimal unicostSNIVA = item.Article.ItemTypeTaxes == null ? item.UnitPrice : item.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? item.UnitPrice : item.UnitPrice / (1 + (item.SA_POS.Warehouse.ValueTaxes.Value / 100));
            decimal IVA = item.Article.ItemTypeTaxes == null ? (decimal)0.08 : item.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? (decimal)0.08 : (item.SA_POS.Warehouse.ValueTaxes.Value / 100);
            if (item.SA_POS.RetailTypeSale.ItsAPayment)
            { 
                this.TotalCost = this.Subtotal * (decimal)0.98;
                this.TotalOCCost = (item.Quantity * this.OCCost) * (decimal)0.98;
                this.TotalAverageCost = (item.Quantity * this.AverageCost) * (decimal)0.98;
            }
            else
            {
                this.TotalCost = item.Quantity * this.Cost;
                this.TotalOCCost = item.Quantity * this.OCCost;
                this.TotalAverageCost = item.Quantity * this.AverageCost;
            }
            this.Subtotal = item.Quantity * unicostSNIVA; 
            this.IVA = Subtotal.Value * IVA;
             
            this.Division = item.SA_POS.Warehouse.Division.Name;
            this.Zona = item.SA_POS.Warehouse.Zone.Name;
            this.Plaza = item.SA_POS.Warehouse.Plaza.Name;
            this.Estado = item.SA_POS.Warehouse.City.State.Name;
            this.Ciudad = item.SA_POS.Warehouse.City.Name;
             
            this.ItemDescriptionAnalisis = item.Article.GetFullName_POSAnalisis;
             
            this.ReasonCancelation = item.SA_POS.RetailReasonForCancellation?.Code == null ? "" : string.Format("{0} || {1}", item.SA_POS.RetailReasonForCancellation?.Code, item.SA_POS.RetailReasonForCancellation?.Name);
            this.Prospectador = item.SA_POS.CKT_Prospectador?.Name + " " + item.SA_POS.CKT_Prospectador?.LastName;

            this.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
            item.SA_POS.SA_POSPaymentsMethod.ToList()
                                    .ForEach(payment => this.Lst_PaymentMethods
                                                            .Add(new POSPaymentsMethodVM(payment)));
            if (item.SA_POS.SA_POSSwap == null)
            {
                this.Total = item.Total;
            }
            else
            {
                this.Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN);

                if (this.Total == 0)
                {
                    this.Subtotal = 0;
                    this.IVA = 0;


                    this.Cost = 0;
                    this.OCCost = 0;
                    this.AverageCost = 0;
                    this.TotalCost  = 0; 
                    this.TotalOCCost = 0;
                    this.TotalAverageCost = 0;
                }
                else
                {
                      unicostSNIVA = item.Article.ItemTypeTaxes == null ? Total.Value : item.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? Total.Value : Total.Value / (1 + (item.SA_POS.Warehouse.ValueTaxes.Value / 100));
                      IVA = item.Article.ItemTypeTaxes == null ? (decimal)0.08 : item.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? (decimal)0.08 : (item.SA_POS.Warehouse.ValueTaxes.Value / 100);

                    this.Subtotal = item.Quantity * unicostSNIVA;
                    this.IVA = Subtotal.Value * IVA;
                }
            }

            if (item.SA_POS.POS_Children.Any(a => a.RetailTypeSale.ItsAReturn) && item.QuantityReturn!=0 && item.QuantityReturn!=null)
            { 
                this.Cost = 0;
                this.OCCost = 0;
                this.AverageCost = 0;
                this.TotalCost = 0;
                this.TotalOCCost = 0;
                this.TotalAverageCost = 0;
            }

            if (item.SA_POS.RetailTypeSale.Withdrawal || item.SA_POS.RetailTypeSale.ItsAReturn)
            {
                this.Total = this.Total * -1;
                this.Subtotal = this.Subtotal * -1;
                this.IVA = this.IVA * -1;
                if (item.SA_POS.RetailTypeSale.Withdrawal)
                {
                    this.Cost = this.Cost * -1;
                    this.OCCost = this.OCCost * -1;
                    this.AverageCost = this.AverageCost * -1;
                    this.TotalCost = this.TotalCost * -1;
                    this.TotalOCCost = this.TotalOCCost * -1;
                    this.TotalAverageCost = this.TotalAverageCost * -1;
                }
            }
        }

        public POSReportItemsVM(Model.CFDI_InvoiceItem item, bool Cost)
        {
            this.InvoiceFolioString = item.Invoice == null ? "" : item.Invoice.Folio.ToString();
            this.POSId = item.InvoiceId_FK;
            this.Id = item.Id;
            this.Qty = item.Quantity;
            this.Group_Id = item.Article.SubGroup.Group.Id;
            this.Group = item.Article.SubGroup.Group.Name;
            this.Group2 = item.Article.SubGroup.Name;
            this.Group3 = item.Article.ThirdGroup?.Name;

            this.Folio = item.Invoice.Folio + "";
            this.FolioPrefix = string.Format("{0}{1}", item.Invoice.Company.CompanyStartFolio.PrefixInvoice, item.Invoice.Folio);
            this.CompanyId = item.Invoice.Cat_CompanyId_FK;


            this.StatusName = item.Invoice.InvoiceStatus.Name;

            var Warehouse = item.SaleItem.Sale.Warehouse;

            this.BranchOfficeId = Warehouse.Id;
            this.CodeBranch =  Warehouse?.Code;
            this.BranchOffice =  Warehouse?.Name;
            this.Division = Warehouse?.Division?.Name;
            this.Zona = Warehouse?.Zone?.Name;
            this.Plaza = Warehouse?.Plaza?.Name;
            this.Estado = Warehouse ?.City?.State?.Name;
            this.Ciudad = Warehouse?.City?.Name;

            this.CodeItem = item.Article.Code;
            this.NameItem = item.Article.Name;
            this.Description = item.Article.Description;

            this.ItemId = item.Cat_ArticleId_FK;
            this.Quantity = item.Quantity;
            this.Price = item.UnitPrice;
            this.Subtotal = item.Quantity * item.UnitPrice;
            this.Total = this.Subtotal * (1 + (item.Invoice.IVA / 100));




            this.Swap = Swap;
            this.QuantityReturn = item.QuantityReturn;


            this.Serie = item.Article.Serialized ? item.PickingListItem.PickingListItemLot.FirstOrDefault()?.Warehouse_LotItem.NoSerie : string.Empty;

            this.ItemDescription = item.Article.GetFullName_POS;


            //this.InvoiceFolio = item.SA_POS.SA_POSInvoice?.CFDI_Invoice?.Folio;
            this.Brand = item.Article.Cat_Brand?.Name;
            this.Model = item.Article.Classification_2?.Name;

            this.Cost = item.PickingListItem.PickingListItemLot.Count() == 0 ? item.UnitPrice : item.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.UnitCost;
            this.AverageCost = item.Article.AverageCost == 0 ? this.Cost : item.Article.AverageCost;
            this.OCCost = item.Article.OCCost == 0 ? this.Cost.Value : item.Article.OCCost;

            decimal unicostSNIVA = item.Article.ItemTypeTaxes == null ? item.UnitPrice : item.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? item.UnitPrice : item.UnitPrice / (1 + ( Warehouse.ValueTaxes.Value / 100));
            decimal IVA = item.Article.ItemTypeTaxes == null ? (decimal)0.08 : item.Article.ItemTypeTaxes.Code != "IMPINCLUIDO" ? (decimal)0.08 : ( Warehouse.ValueTaxes.Value / 100);

            this.TotalCost = item.Quantity * this.Cost;
            this.TotalOCCost = item.Quantity * this.OCCost;
            this.TotalAverageCost = item.Quantity * this.AverageCost;
            this.Subtotal = item.Quantity * unicostSNIVA;
            this.IVA = Subtotal.Value * IVA; 
            this.ItemDescriptionAnalisis = item.Article.GetFullName_POSAnalisis;  
        }
    }
}