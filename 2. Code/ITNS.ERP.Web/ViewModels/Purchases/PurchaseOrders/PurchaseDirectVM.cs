using ITNS.ERP.Web.Validations.Purchases.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;
using NPOI.SS.UserModel;
using ITNS.ERP.Model.System.enums;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseDirectVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? CompanyId { get; set; }
        public string Folio { get; set; }
        public int? LocationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? GroupId { get; set; }
        public int? ProviderId { get; set; }
        public bool? ImportType { get; set; }
        public int? CustomAgentId { get; set; }
        public int? CurrencyId { get; set; }
        public int? PaymentTermsId { get; set; }
        public bool OrderReference { get; set; } = false;
        public int? ReferenceId { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public int? SaleId { get; set; }
        public string SaleReference { get; set; }
        public DateTime? RequiredDate { get; set; }
        public bool? OpenPurchaseOrder { get; set; } = false;
        public bool? IntegratedCost { get; set; } = false;
        public int? WarehouseId { get; set; }
        public bool? ProviderForeign { get; set; }
        public string User { get; set; }
        public DateTime? Date { get; set; }
        public string Observations { get; set; }
        public bool TypePurchase { get; set; }
        public bool PO_Project { get; set; }
        public List<PurchaseDirectItemVM> Items { get; set; }
        public List<string> ObservationsFiles { get; set; }
        public bool BornAuthorized { get; set; }
        public bool Retention { get; set; }
        public decimal? RetentionRate { get; set; }
        public int? TaxeId { get; set; }
        public List<int> TaxesId { get; set; }
        //por ahora solo se esta usando para retenciones
        //la idea es pasar tambien el iva
        public List<PurchaseOrderTaxesVM> Taxes { get; set; }
        public bool PO_External { get; set; }
        public int? PurchaseOrderExternalId { get; set; }
        public string IncPO { get; set; }
        public bool PO_RelatedToAProject { get; set; }
        public bool PO_ProjectEnabled { get; set; }
        public bool ZeroRate { get; set; }
        public int? ValueTaxesId { get; set; }

        public int? IncotermId { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }

        public decimal? Subtotal { get; set; }
        public decimal? IVA { get; set; }
        public decimal? TotalIVA { get; set; }
        public decimal? Total { get; set; }
        public decimal? RetentionAmount { get; set; }
        public string RetentionLabel { get; set; }
        public bool MultipleLoad { get; set; }
        public int? QuantityLoad { get; set; }
        public string PrefixFolio { get; set; }
        public bool? DirectPurchase { get; set; }
        public bool Foreign { get; set; }
        public int? PO_ParentId { get; set; }
        public string p_ParentFolio { get; set; }
        public bool? FullReceived { get; set; }
        public bool? CanAuthorize { get; set; }
        public bool? Authorize { get; set; }
        public string Authorized_Comments { get; set; }
        public int LogisticId { get; set; }
        public bool LogisticCompany { get; set; }
        public int? PO_PurchaseOrderExternalIncId { get; set; }
        public int? PO_PurchaseOrderCloneId { get; set; }
        public string PO_Inc { get; set; }
        public decimal? EstimatedProfit { get; set; }
        public bool IncludeTaxesItem { get; set; }
        public int? TypeInvoice_Id { get; set; }
        public bool IsManifiesto { get; set; }
        public bool IsManifiestoCompany { get; set; }
        public bool IsThisPurchaseOnConsignment { get; set; }
        public List<PurchaseOrderFilesVM> Files { get; set; }
        public bool FromClone { get; set; }
        public bool AnyReception { get; set; } = false;
        #region Logistic
        public bool ETD_W { get; set; }
        public DateTime? ETD_S { get; set; }
        public DateTime? ETD_E { get; set; }
        public bool ETA_W { get; set; }
        public DateTime? ETA_S { get; set; }
        public DateTime? ETA_E { get; set; }
        #endregion

        #region Nedsuit 
        public string ProviderName { get; set; }
        public string ProviderRFC { get; set; }
        public decimal ExchangeRate { get; set; }
        #endregion

        public int? ProviderReciveFromId { get; set; }
        public bool InEnglish { get; set; }

        public int StatusId { get; set; }
        public int SaveAndSend { get; set; }
        public int? RegionDestinationId { get; set; }

        public bool POLinkToAnotherPO { get; set; }

        public decimal? SumQuantity { get; set; }

        public string References { get; set; }
        public PurchaseDirectVM(Model.PurchaseOrder p)
        {

            this.Id = p.Id;
            this.Folio = p.Folio.ToString();
            this.PrefixFolio = string.Format("{0}{1}", p.Company.CompanyStartFolio.PrefixPurchaseOrder, p.Folio);
            this.Date = p.Created_Date;
            this.ProviderId = p.Cat_ProviderId_FK;
            this.GroupId = p.Quotation.Cat_GroupId_FK;
            this.OpenPurchaseOrder = p.OpenPurchaseOrder;
            this.PaymentTermsId = p.Cat_PaymentTermId_FK;
            this.WarehouseId = p.WHS_WarehouseId_FK;
            this.IntegratedCost = p.IntegratedCost;
            this.Retention = p.Retention;
            this.IncotermId = p.Cat_IncotermId_FK;
            this.PO_ProjectEnabled = p.Company.CompanySystemAlteration.SaleProject;
            this.PO_Project = p.PO_RelatedToAProject;// p.Company.CompanySystemAlteration.SaleProject; ;
            this.TypeInvoice_Id = p.Cat_TypeInvoiceId_FK;
            this.StatusId = p.Sys_PurchaseStatusId_FK;
            //if (p.Sys_PurchaseStatusId_FK == 26)
            //{
            if (p.PO_External)
            {
                this.PurchaseOrderExternalId = p.PurchaseOrderExternalId_FK;
                this.Folio = p.PurchaseOrderExternal.Folio.ToString();
            }
            //}
            this.PO_External = p.PO_External;
            //INC po
            //this.PO_PurchaseOrderExternalIncId = p.PO_PurchaseOrderExternalINCId_FK;
            //this.PO_Inc =string.Format("{0}{1}", p.PurchaseOrderExternal_INC?.Company.CompanyStartFolio.PrefixINCPO, p.PurchaseOrderExternal_INC?.Folio);
            this.IncPO = p.IncPO;
            this.WarehouseId = p.WHS_WarehouseId_FK;

            this.CurrencyId = p.Quotation.Cat_CurrencyId_FK;
            if (p.PurchaseOrderItem != null)
            {
                List<PurchaseDirectItemVM> List = new List<PurchaseDirectItemVM>();
                foreach (var item in p.PurchaseOrderItem)
                {
                    this.IncludeTaxesItem = (item.Article.Sys_TypeTaxeId_FK == 2);
                    List.Add(new PurchaseDirectItemVM(item, p.Company.CompanySystemAlteration?.DecimalPrecision));
                }

                this.Items = List;
            }

            this.SumQuantity = (decimal?)Math.Round(
                                    (double)this.Items.Sum(s => s.Quantity),
                                                     6,
                                        MidpointRounding.AwayFromZero
                                        );


            this.LocationId = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_LocationId_FK;
            this.DepartmentId = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_DepartmentId_FK;
            this.TypePurchase = p.ArticleService;
            this.ImportType = p.ImportType;
            this.CustomAgentId= p.Cat_Prodvider_CBId_FK;
            this.Observations = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations;
            this.RequiredDate = p.RequiredDate;


            this.IVA = p.IVA;
            this.Subtotal = p.Total - p.TotalIVA;
            this.TotalIVA = p.TotalIVA;
            this.Total = p.Total;
            this.RetentionAmount = p.RetentionAmount;

            if (p.Quotation.RequisitionItem != null)
            {
                var Sales = p.Quotation.RequisitionItem
               .Where(a => a.Requisition.OrderReference && a.Requisition.SA_SaleId_FK != null)
               .GroupBy(a => new { a.Requisition.Sale.Folio, a.Requisition.Sale.Company.CompanyStartFolio.PrefixSale });  

                foreach (var item in Sales)
                {

                    this.SaleReference = string.Format("{0}{1} ", item.Key.PrefixSale, item.Key.Folio);
                    this.Customer = string.Format("{0} || {1}", item.FirstOrDefault().Requisition?.Sale?.Customer.Code, item.FirstOrDefault().Requisition?.Sale?.Customer.Name);
                    this.ReferenceId = item.FirstOrDefault().Requisition.SA_SaleId_FK;
                    this.CustomerId = item.FirstOrDefault().Requisition?.Sale?.Cat_CustomerId_FK;

                }

                this.OrderReference = (this.ReferenceId != null);
                

            }

            this.OpenPurchaseOrder = p.OpenPurchaseOrder;
            this.DirectPurchase = p.DirectPurchase;

            this.Foreign = p.Provider.Foreign;
            this.ImportType = p.ImportType;
            this.IntegratedCost = p.IntegratedCost;


            this.Retention = p.Retention;
            this.RetentionAmount = p.RetentionAmount;
            this.TaxeId = p.Cat_ValueTaxesId_FK;

            if (p.Retention && p.ValueTaxes!=null)
                this.RetentionLabel = string.Format("{0} {1} ({2:0.##} {3})", p.ValueTaxes?.TaxClass?.Name, p.ValueTaxes?.Taxes?.Name, p.ValueTaxes.Value, (p.ValueTaxes.Percentage?"%":""));
            
            this.IncotermId = p.Cat_IncotermId_FK;
            
            this.FullReceived = p.Received; 
            this.Retention = p.Retention;
            this.RetentionAmount = p.RetentionAmount;
            this.TaxeId = p.Cat_ValueTaxesId_FK;
            this.RetentionRate =decimal.Parse( p.RetentionRate == null ? "0" : p.RetentionRate.Value.ToString("0.##"));

            this.ZeroRate = p.IVA == 0 || !this.Foreign;
            this.PO_ParentId = p.PO_ParentId_FK;
            this.p_ParentFolio = p.PO_Parent != null ? string.Format("{0}{1}", p.PO_Parent.Company.CompanyStartFolio.PrefixPurchaseOrder, p.PO_Parent.Folio) : "";
            this.IncotermId = p.Cat_IncotermId_FK;
            this.LogisticId = 0;
            if (p.Logistic.Count != 0)
                this.LogisticId = p.Logistic.FirstOrDefault().Id;
            this.EstimatedProfit = p.EstimatedProfit;

            #region Logistic
            this.ETD_W = p.ETD_W;
            this.ETD_S = p.ETD_S;
            this.ETD_E = p.ETD_E;

            this.ETA_W = p.ETA_W;
            this.ETA_S = p.ETA_S;
            this.ETA_E = p.ETA_E;
            #endregion

            if (p.City != null)
            {
                this.CountryId = p.City.State.Cat_CountryId_FK;
                this.StateId = p.City.Cat_StateId_FK;
                this.CityId = p.Cat_CityId_FK;
            }
            List<PurchaseOrderFilesVM> item_file = new List<PurchaseOrderFilesVM>();
            if (p.PurchaseOrderFile != null)
                foreach (var item in p.PurchaseOrderFile)
                    item_file.Add(new PurchaseOrderFilesVM(item));
            this.Files = item_file;
            this.IsManifiesto = p.IsManifiesto;
            this.IsThisPurchaseOnConsignment = p.IsThisPurchaseOnConsignment;
            this.AnyReception = p.PurchaseOrderItem.Any(a => a.ReceptionItem.Count() > 0);
            this.ProviderReciveFromId = p.Cat_ProviderReciveFromId_FK;
            this.RegionDestinationId = p.Cat_Region_DestinationId;
            this.POLinkToAnotherPO = this.IsManifiesto && this.PO_ParentId != null;
            if(p.PurchaseOrderTaxes.Any())
            {
                this.Taxes = p.PurchaseOrderTaxes.Select(a => new PurchaseOrderTaxesVM(a)).ToList();
                this.TaxesId = this.Taxes.Where(a=>a.ValueTaxesId!=null)
                                        .Select(a => a.ValueTaxesId.Value)
                                        .ToList();

            }

            this.References = p.Reference;
        }

        public PurchaseDirectVM(Model.PurchaseOrder p, Model.CompanyAuthorizationRange AuthorizationRange, int UserId)
        {
            

            this.PO_External = p.PO_External;
            this.Id = p.Id;
            this.Folio = p.Folio.ToString();
            this.PrefixFolio = string.Format("{0}{1}", p.Company.CompanyStartFolio.PrefixPurchaseOrder, p.Folio);
            this.Date = p.Created_Date;
            this.TypeInvoice_Id = p.Cat_TypeInvoiceId_FK;
            this.ProviderId = p.Cat_ProviderId_FK;
            this.GroupId = p.Quotation.Cat_GroupId_FK;
            this.OpenPurchaseOrder = p.OpenPurchaseOrder;
            this.PaymentTermsId = p.Cat_PaymentTermId_FK;
            this.WarehouseId = p.WHS_WarehouseId_FK;
            this.IntegratedCost = p.IntegratedCost;
            this.Retention = p.Retention;
            this.IncotermId = p.Cat_IncotermId_FK;
            this.PO_ProjectEnabled = p.Company.CompanySystemAlteration.SaleProject;
            //this.PO_Project = p.Company.CompanySystemAlteration.SaleProject; ;
            this.PO_Project = p.PO_RelatedToAProject;


            this.StatusId = p.Sys_PurchaseStatusId_FK;
            //if (p.Sys_PurchaseStatusId_FK == 26)
            //{
            if (p.PO_External)
            {
                this.PurchaseOrderExternalId = p.PurchaseOrderExternalId_FK;
                this.Folio = p.PurchaseOrderExternal.Folio.ToString();
            }
            //}
            //this.PO_Inc = p.PurchaseOrderExternal_INC?.Folio.ToString();
            //this.PO_PurchaseOrderExternalIncId = p.PO_PurchaseOrderExternalINCId_FK;
            this.IncPO = p.IncPO;
            this.WarehouseId = p.WHS_WarehouseId_FK;

            this.CurrencyId = p.Quotation.Cat_CurrencyId_FK;
            if (p.PurchaseOrderItem != null)
            {
                List<PurchaseDirectItemVM> List = new List<PurchaseDirectItemVM>();
                foreach (var item in p.PurchaseOrderItem)
                    List.Add(new PurchaseDirectItemVM(item, p.Company.CompanySystemAlteration?.DecimalPrecision));

                this.Items = List;
            }
            this.LocationId = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_LocationId_FK;
            this.DepartmentId = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_DepartmentId_FK;
            this.TypePurchase = p.ArticleService;
            this.ImportType = p.ImportType;
            this.CustomAgentId = p.Cat_Prodvider_CBId_FK;
            this.Observations = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations;
            this.RequiredDate = p.RequiredDate;


            this.IVA = p.IVA;
            this.Subtotal = p.Total - p.TotalIVA;
            this.TotalIVA = p.TotalIVA;
            this.Total = p.Total;
            this.RetentionAmount = p.RetentionAmount;

            if (p.Quotation.RequisitionItem != null)
            {
                var Sales = p.Quotation.RequisitionItem
               .Where(a => a.Requisition.OrderReference && a.Requisition.SA_SaleId_FK != null)
               .GroupBy(a => new { a.Requisition.Sale.Folio, a.Requisition.Sale.Company.CompanyStartFolio.PrefixSale });





                foreach (var item in Sales)
                {

                    this.SaleReference = string.Format("{0}{1} ", item.Key.PrefixSale, item.Key.Folio);
                    this.Customer = string.Format("{0} || {1}", item.FirstOrDefault().Requisition?.Sale?.Customer.Code, item.FirstOrDefault().Requisition?.Sale?.Customer.Name);
                    this.ReferenceId = item.FirstOrDefault().Requisition.SA_SaleId_FK;
                    this.CustomerId = item.FirstOrDefault().Requisition?.Sale?.Cat_CustomerId_FK;


                                   }
                this.OrderReference = (this.ReferenceId != null);


            }

            this.OpenPurchaseOrder = p.OpenPurchaseOrder;
            this.DirectPurchase = p.DirectPurchase;

            this.Foreign = p.Provider.Foreign;
            this.ImportType = p.ImportType;
            this.IntegratedCost = p.IntegratedCost;


            this.Retention = p.Retention;
            this.RetentionAmount = p.RetentionAmount;
            this.TaxeId = p.Cat_ValueTaxesId_FK;


            this.IncotermId = p.Cat_IncotermId_FK;

            this.FullReceived = p.Received;
            this.Retention = p.Retention;
            this.RetentionAmount = p.RetentionAmount;
            this.TaxeId = p.Cat_ValueTaxesId_FK;
            this.RetentionRate = decimal.Parse(p.RetentionRate == null ? "0" : p.RetentionRate.Value.ToString("0.##"));

            this.ZeroRate = p.IVA == 0 || !this.Foreign;
            this.PO_ParentId = p.PO_ParentId_FK;
            this.p_ParentFolio = p.PO_Parent != null ? string.Format("{0}{1}", p.PO_Parent.Company.CompanyStartFolio.PrefixPurchaseOrder, p.PO_Parent.Folio) : "";
            this.IncotermId = p.Cat_IncotermId_FK;

            if (p.Sys_PurchaseStatusId_FK > 20 && p.Sys_PurchaseStatusId_FK < 24)
            {
                switch (p.Sys_PurchaseStatusId_FK)
                {
                    case 21:
                        if (AuthorizationRange.Admin_UserId1_FK == UserId)
                            this.CanAuthorize = true;
                        break;
                    case 22:
                        if (AuthorizationRange.Admin_UserId2_FK == UserId)
                            this.CanAuthorize = true;
                        break;
                    case 23:
                        if (AuthorizationRange.Admin_UserId3_FK == UserId)
                            this.CanAuthorize = true;
                        break;
                }
            }


            if (p.Cat_Prodvider_CBId_FK != null)
                this.CustomAgentId = p.Cat_Prodvider_CBId_FK;

            this.LogisticId = 0;
            if (p.Logistic.Count != 0)
                this.LogisticId = p.Logistic.FirstOrDefault().Id;

            this.EstimatedProfit = p.EstimatedProfit;

            #region Logistic
            this.ETD_W = p.ETD_W;
            this.ETD_S = p.ETD_S;
            this.ETD_E = p.ETD_E;

            this.ETA_W = p.ETA_W;
            this.ETA_S = p.ETA_S;
            this.ETA_E = p.ETA_E;
            #endregion

            if (p.City != null)
            {
                this.CountryId = p.City.State.Cat_CountryId_FK;
                this.StateId = p.City.Cat_StateId_FK;
                this.CityId = p.Cat_CityId_FK;
            }
            this.IsManifiesto = p.IsManifiesto;
            this.IsThisPurchaseOnConsignment = p.IsThisPurchaseOnConsignment;
            this.AnyReception = p.PurchaseOrderItem.Any(a => a.ReceptionItem.Count() > 0);
            this.ProviderReciveFromId = p.Cat_ProviderReciveFromId_FK;
            this.RegionDestinationId = p.Cat_Region_DestinationId;

            if (p.PurchaseOrderTaxes.Any())
            {
                this.Taxes = p.PurchaseOrderTaxes.Select(a => new PurchaseOrderTaxesVM(a)).ToList();
                this.TaxesId = this.Taxes.Where(a => a.ValueTaxesId != null)
                                        .Select(a => a.ValueTaxesId.Value)
                                        .ToList();

            }
        }

        //este metodo solo deberia usarser para manifiesto de entrada consignado
        public PurchaseDirectVM(Model.PurchaseOrder p, bool AddNewPrice)
        {

            this.Id = p.Id;
            this.Folio = p.Folio.ToString();
            this.PrefixFolio = string.Format("{0}{1}", p.Company.CompanyStartFolio.PrefixPurchaseOrder, p.Folio);
            this.Date = p.Created_Date;
            this.ProviderId = p.Cat_ProviderId_FK;
            this.GroupId = p.Quotation.Cat_GroupId_FK;
            this.OpenPurchaseOrder = p.OpenPurchaseOrder;
            this.PaymentTermsId = p.Cat_PaymentTermId_FK;
            this.WarehouseId = p.WHS_WarehouseId_FK;
            this.IntegratedCost = p.IntegratedCost;
            this.Retention = p.Retention;
            this.IncotermId = p.Cat_IncotermId_FK;
            this.PO_ProjectEnabled = p.Company.CompanySystemAlteration.SaleProject;
            this.PO_Project = p.PO_RelatedToAProject;// p.Company.CompanySystemAlteration.SaleProject; ;
            this.TypeInvoice_Id = p.Cat_TypeInvoiceId_FK;

            this.StatusId = p.Sys_PurchaseStatusId_FK;
            //if (p.Sys_PurchaseStatusId_FK == 26)
            //{
            if (p.PO_External)
            {
                this.PurchaseOrderExternalId = p.PurchaseOrderExternalId_FK;
                this.Folio = p.PurchaseOrderExternal.Folio.ToString();
            }
            //}
            this.PO_External = p.PO_External;
            //INC po
            //this.PO_PurchaseOrderExternalIncId = p.PO_PurchaseOrderExternalINCId_FK;
            //this.PO_Inc =string.Format("{0}{1}", p.PurchaseOrderExternal_INC?.Company.CompanyStartFolio.PrefixINCPO, p.PurchaseOrderExternal_INC?.Folio);
            this.IncPO = p.IncPO;
            this.WarehouseId = p.WHS_WarehouseId_FK;

            this.CurrencyId = p.Quotation.Cat_CurrencyId_FK;
            if (p.PurchaseOrderItem != null)
            {
                List<PurchaseDirectItemVM> List = new List<PurchaseDirectItemVM>();
                foreach (var item in p.PurchaseOrderItem)
                {
                    this.IncludeTaxesItem = (item.Article.Sys_TypeTaxeId_FK == 2);
                    List.Add(new PurchaseDirectItemVM(item, p.Company.CompanySystemAlteration?.DecimalPrecision));
                }

                this.Items = List;
            }
            this.LocationId = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_LocationId_FK;
            this.DepartmentId = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Cat_DepartmentId_FK;
            this.TypePurchase = p.ArticleService;
            this.ImportType = p.ImportType;
            this.CustomAgentId = p.Cat_Prodvider_CBId_FK;
            this.Observations = p.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations;
            this.RequiredDate = p.RequiredDate;


            this.IVA = p.IVA;
            this.Subtotal = p.Total - p.TotalIVA;
            this.TotalIVA = p.TotalIVA;
            this.Total = p.Total;
            this.RetentionAmount = p.RetentionAmount;

            if (p.Quotation.RequisitionItem != null)
            {
                var Sales = p.Quotation.RequisitionItem
               .Where(a => a.Requisition.OrderReference && a.Requisition.SA_SaleId_FK != null)
               .GroupBy(a => new { a.Requisition.Sale.Folio, a.Requisition.Sale.Company.CompanyStartFolio.PrefixSale });

                foreach (var item in Sales)
                {

                    this.SaleReference = string.Format("{0}{1} ", item.Key.PrefixSale, item.Key.Folio);
                    this.Customer = string.Format("{0} || {1}", item.FirstOrDefault().Requisition?.Sale?.Customer.Code, item.FirstOrDefault().Requisition?.Sale?.Customer.Name);
                    this.ReferenceId = item.FirstOrDefault().Requisition.SA_SaleId_FK;
                    this.CustomerId = item.FirstOrDefault().Requisition?.Sale?.Cat_CustomerId_FK;

                }

                this.OrderReference = (this.ReferenceId != null);


            }

            this.OpenPurchaseOrder = p.OpenPurchaseOrder;
            this.DirectPurchase = p.DirectPurchase;

            this.Foreign = p.Provider.Foreign;
            this.ImportType = p.ImportType;
            this.IntegratedCost = p.IntegratedCost;


            this.Retention = p.Retention;
            this.RetentionAmount = p.RetentionAmount;
            this.TaxeId = p.Cat_ValueTaxesId_FK;


            this.IncotermId = p.Cat_IncotermId_FK;

            this.FullReceived = p.Received;
            this.Retention = p.Retention;
            this.RetentionAmount = p.RetentionAmount;
            this.TaxeId = p.Cat_ValueTaxesId_FK;
            this.RetentionRate = decimal.Parse(p.RetentionRate == null ? "0" : p.RetentionRate.Value.ToString("0.##"));

            this.ZeroRate = p.IVA == 0 || !this.Foreign;
            this.PO_ParentId = p.PO_ParentId_FK;
            this.p_ParentFolio = p.PO_Parent != null ? string.Format("{0}{1}", p.PO_Parent.Company.CompanyStartFolio.PrefixPurchaseOrder, p.PO_Parent.Folio) : "";
            this.IncotermId = p.Cat_IncotermId_FK;
            this.LogisticId = 0;
            if (p.Logistic.Count != 0)
                this.LogisticId = p.Logistic.FirstOrDefault().Id;
            this.EstimatedProfit = p.EstimatedProfit;

            #region Logistic
            this.ETD_W = p.ETD_W;
            this.ETD_S = p.ETD_S;
            this.ETD_E = p.ETD_E;

            this.ETA_W = p.ETA_W;
            this.ETA_S = p.ETA_S;
            this.ETA_E = p.ETA_E;
            #endregion

            if (p.City != null)
            {
                this.CountryId = p.City.State.Cat_CountryId_FK;
                this.StateId = p.City.Cat_StateId_FK;
                this.CityId = p.Cat_CityId_FK;
            }
            List<PurchaseOrderFilesVM> item_file = new List<PurchaseOrderFilesVM>();
            if (p.PurchaseOrderFile != null)
                foreach (var item in p.PurchaseOrderFile)
                    item_file.Add(new PurchaseOrderFilesVM(item));
            this.Files = item_file;
            this.IsManifiesto = p.IsManifiesto;
            this.IsThisPurchaseOnConsignment = p.IsThisPurchaseOnConsignment;
            this.AnyReception = p.PurchaseOrderItem.Any(a => a.ReceptionItem.Count() > 0);
            this.ProviderReciveFromId = p.Cat_ProviderReciveFromId_FK;
            this.RegionDestinationId = p.Cat_Region_DestinationId;
        }

        public PurchaseDirectVM() 
        {
            this.MultipleLoad = false;
            this.QuantityLoad = 2;
            this.IsThisPurchaseOnConsignment = false;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PurchaseDirectVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}