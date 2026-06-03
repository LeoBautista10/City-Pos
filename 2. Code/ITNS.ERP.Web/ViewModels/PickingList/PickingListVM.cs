using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.PickingList;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingListVM : IValidatableObject
    {

        public int? Id { get; set; }
        public int? SA_SaleId { get; set; }

        [AllowHtml]
        public string PiL_Observations { get; set; }
        public string Pil_Folio { get; set; }
        public string Warehouse { get; set; }
        public int? WHS_WarehouseId { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public string ObservationForCostumer { get; set; }
        public int? PaymentTermId { get; set; }
        public int? IncotermId { get; set; }
        public int? CustomerShipToId { get; set; }
        public DateTime? CommitmentDate { get; set; }
        public string SCommitmentDate { get; set; }
        public string Observations { get; set; }
        public DateTime? DateOrder { get; set; }
        public DateTime? DateRequired { get; set; }
        public string Text_Required { get; set; }
        public string User { get; set; }

        public string FolioNomenclatura { get; set; }
        public string CustomerShipTo { get; set; }
        public int? StatusId { get; set; }
        public bool? Status { get; set; }
        public string CodeAuthorization { get; set; }
        public string ObservationWarehouse { get; set; }

        public bool? Invoiced { get; set; }
        public bool? Box { get; set; }
        public int? InvoiceId { get; set; }
        public string FolioInvoice { get; set; }
        public bool? CancelInvoice { get; set; }
        public string ObservationsCancel { get; set; }
        public bool? CancelPickingList { get; set; }
        public DateTime? DateCancel { get; set; }
        public int Sys_TypeSaleId { get; set; }
        public bool IVA { get; set; }
        public string RequestOffer { get; set; }
        public string ProjectName { get; set; }
        public string ProjectSale_InternalObservations { get; set; }
        public string ProjectSale_Terms { get; set; }

        public bool Retention { get; set; }
        public int? TaxeId { get; set; }
        public string RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }

        public string Seller { get; set; }
        public int? SellerId { get; set; }
        public bool ExitNote_Company { get; set; }
        public bool? ExitInventoryManual { get; set; }
        public string PurchaseOrder_customer { get; set; }
        public int? PursherOrderId { get; set; }
        public string PursherOrderFolio { get; set; }
        public string PurchaseOrder { get; set; }
        public bool AutomaticInvoiced { get; set; }
        public List<PickingListItemVM> Lst_PickingListItem { get; set; }
        public List<SaleProjectVM> LST_SaleProjectVM { get; set; }
        public List<SaleVM> SaleVM { get; set; }

        public List<string> ObservationsFiles { get; set; }
        public List<SaleFilesVM> List_SaleFilesVM { get; set; }

        public CustomerShipToVM CustomerShipToVM { get; set; }
        public Sale_InvoiceToVM Sale_InvoiceToVM { get; set; }
        public List<SaleItemVM> SaleItemVM { get; set; }

        public bool ShowBtnChangeStatus { get; set; } = false;
          
        public string boxStatus { get; set; }
        public bool Weight { get; set; }
        public int? Cat_TransitId { get; set; }


        public bool InvoicedCXC { get; set; }
        public string PaymentTerm { get; set; }

        public decimal? PalletWt { get; set; }
        public decimal? BoxWt { get; set; }
        public string Action { get; set; }
        public bool SaveSend { get; set; }
        public bool ItemsReserved { get; set; } = true;
        public bool SaveAsDraft { get; set; } = false;
        public bool ItsADraft { get; set; } = false;
        
        public PickingListVM(Model.Sale cr, string PrefixSale)
        {

            this.InvoicedCXC = false;
            this.SA_SaleId = cr.Id;
            this.Id = cr.Id;
            this.WHS_WarehouseId = cr.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", cr.Warehouse.Code, cr.Warehouse.Name);
            this.DateOrder = cr.Created_Date;
            this.User = cr.User_Created_User.FullName;
            this.CustomerId = cr.Cat_CustomerId_FK;
            this.Customer = cr.Customer.Name;
            this.IncotermId = cr.Cat_IncotermId_FK;
            this.CustomerShipToId = cr.Cat_CustomerShipToId_FK;
            this.PaymentTermId = cr.Cat_PaymentTermsId_FK;
            this.CommitmentDate = cr.CommitmentDate;
            this.SCommitmentDate = string.Format("{0:yyyy-MM-dd}", cr.CommitmentDate);
            this.Observations = cr.Observations;
            this.RequestOffer = cr.Observations;
            this.FolioNomenclatura = string.Format("{0}{1}", PrefixSale, cr.Folio);
            this.PiL_Observations = cr.ObservationsForCustomer;
            this.ObservationForCostumer = cr.ObservationsForCustomer;
            this.ProjectName = cr.ObservationsForCustomer;
            this.Sys_TypeSaleId = cr.Sys_TypeSaleId_FK;
            this.PurchaseOrder = cr.PurchaseOrder;


            List<PickingListItemVM> Items = new List<PickingListItemVM>();
            if (cr.SaleItem != null)
            {
                var ToPicking = cr.SaleItem.Where(a => (a.Quantity - a.QuantityPickingList) > 0);
                foreach (var item in ToPicking)
                {
                    if (item.Article.ParentArticleComponent.Count() != 0 && item.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 7))
                    {
                        foreach (var itemC in item.Article.ParentArticleComponent)
                        {
                            if ((item.Quantity - item.QuantityPickingList) > 0)
                                Items.Add(new PickingListItemVM(item, itemC));
                        }
                    }
                    else
                    {
                        ///if ((item.Quantity - item.QuantityPickingList) > 0)
                            Items.Add(new PickingListItemVM(item));
                    }
                }

                this.Lst_PickingListItem = Items;
            }


            //this.CustomerBillToVM = CustomerBillToVM;

            this.PalletWt=cr.Company.CompanySystemAlteration.PalletWt;
            this.BoxWt= cr.Company.CompanySystemAlteration.BoxWt;
            
        }

        public PickingListVM(Model.Sale cr)
        {
            this.InvoicedCXC = false;
            this.SA_SaleId = cr.Id;
            this.Id = cr.Id;
            this.WHS_WarehouseId = cr.WHS_WarehouseId_FK;
            this.DateOrder = cr.Created_Date;
            this.User = cr.User_Created_User.FullName;
            this.CustomerId = cr.Cat_CustomerId_FK;
            this.IncotermId = cr.Cat_IncotermId_FK;
            this.CustomerShipToId = cr.Cat_CustomerShipToId_FK;

            this.PaymentTermId = cr.Cat_PaymentTermsId_FK;
            this.CommitmentDate = cr.CommitmentDate;
            this.Observations = cr.Observations;
            this.RequestOffer = cr.Observations;
            this.FolioNomenclatura = string.Format("{0}{1}", cr.Company.CompanyStartFolio.PrefixSale, cr.Folio);
            this.PiL_Observations = cr.ObservationsForCustomer;
            this.ProjectName = cr.ObservationsForCustomer;
            this.ObservationForCostumer = cr.ObservationsForCustomer;
            this.Sys_TypeSaleId = cr.Sys_TypeSaleId_FK;
            this.PurchaseOrder = cr.PurchaseOrder;


            this.IVA = !cr.Customer.Foreign ? true : cr.CustomerShipTo.TypeOperationId != 1 ? false : true;

            if (cr.Sale_ProjectConcept != null)
            {
                List<SaleProjectVM> Lst_Gruop = new List<SaleProjectVM>();
                foreach (var item in cr.Sale_ProjectConcept)
                {
                    if (item.Sale_ProjectConceptItem.Any())
                    {
                        Lst_Gruop.Add(new SaleProjectVM(item));
                    }
                }

                this.LST_SaleProjectVM = Lst_Gruop;
            }


        }

        public PickingListVM(Model.PickingList l, bool Store, bool Clone = false)
        {
         
                this.InvoicedCXC = false;
                this.Id = l.Id;
                this.StatusId = l.SA_StatusId_FK;
                this.Pil_Folio = string.Format("{0}{1}", l.Sale.Company.CompanyStartFolio.PrefixPickingList, l.Folio);

                this.PurchaseOrder = l.Sale.PurchaseOrder;

                this.PiL_Observations = l.Observations;
                this.RequestOffer = l.Sale.Observations;
                this.DateOrder = l.Created_Date;
                this.DateRequired = l.Sale.CommitmentDate;
                this.Text_Required = l.Sale.CommitmentDate.ToShortDateString();
                this.FolioNomenclatura = string.Format("{0} | {1}", l.Sale.Company.CompanyStartFolio.PrefixSale, l.Sale.Folio);
                this.SA_SaleId = l.SA_SaleId_FK;
                this.WHS_WarehouseId = l.Sale.WHS_WarehouseId_FK;

                this.User = l.User.FullName;
                this.CustomerId = l.Sale.Cat_CustomerId_FK;
                this.Customer = string.Format("{0} | {1}", l.Sale.Customer.Code, l.Sale.Customer.Name);
                this.PurchaseOrder_customer = l.Sale.PurchaseOrder;

                this.IncotermId = l.Sale.Cat_IncotermId_FK;
                this.CustomerShipToId = l.Sale.Cat_CustomerShipToId_FK;
                this.PaymentTermId = l.Sale.Cat_PaymentTermsId_FK;
                this.CommitmentDate = l.Sale.CommitmentDate;
                this.FolioNomenclatura = string.Format("{0}{1}", l.Sale.Company.CompanyStartFolio.PrefixSale, l.Sale.Folio);
                this.ObservationWarehouse = l.ObservationAarehouse;
                this.ProjectName = l.Sale.ObservationsForCustomer;
                this.Invoiced = l.Invoiced;
                this.CancelPickingList = l.SA_StatusId_FK == 130 ? true : false;
                this.IVA = !l.Sale.Customer.Foreign ? true : l.Sale.CustomerShipTo.TypeOperationId != 1 ? false : true;

                if (l.Invoiced == true)
                {
                    var status = l.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.InvoiceStatusId_FK).FirstOrDefault()).FirstOrDefault();
                    this.CancelInvoice = status == 9 || status == 10 ? true : false; 
                    this.InvoicedCXC = status == 5 ? true : false;
                }
                this.PaymentTerm = l.Sale.PaymentTerms.Name;
                this.Sys_TypeSaleId = l.Sale.Sys_TypeSaleId_FK;

                this.ProjectSale_InternalObservations = l.ProjectSale_InternalObservations;
                this.ProjectSale_Terms = l.ProjectSale_Terms;

                this.Retention = l.Cat_ValueTaxesId_FK == null ? false : true;
                this.TaxeId = l.Cat_ValueTaxesId_FK;
                this.RetentionRate = l.RetentionRate.ToString();
                this.RetentionAmount = l.RetentionAmount;


                if (this.CancelPickingList == true)
                {
                    this.DateCancel = l.Modified_Date;
                    this.ObservationsCancel = l.ObservationsCancel;
                }



                List<PickingListItemVM> Items = new List<PickingListItemVM>();

                if (l.PickingListItem != null)
                {
                    if (!Store)
                    {
                        foreach (var item in l.PickingListItem)
                            Items.Add(new PickingListItemVM(item));
                        this.Lst_PickingListItem = Items;
                    }
                    else
                    {
                        foreach (var item in l.PickingListItem)
                            Items.Add(new PickingListItemVM(item, ""));
                        this.Lst_PickingListItem = Items;
                    }
                }

                if (l.Sale.Sys_TypeSaleId_FK == 2)
                {
                    if (l.PickingListItem.FirstOrDefault() != null)
                        this.PiL_Observations = l.PickingListItem.FirstOrDefault().InvoiceText;


                    if (l.PickingListItem_ProjectGroupItem != null)
                    {


                        //TODO CONCEPTO
                        List<SaleProjectVM> Lst_Gruop = new List<SaleProjectVM>();
                        foreach (var item in l.PickingListItem_ProjectGroupItem.OrderBy(a => a.Sale_ProjectGroupItem.Index))
                        {
                            int Index = item.Sale_ProjectGroupItem.Sale_ProjectGroup.Index;
                            if (!Lst_Gruop.Any(a => a.Index == Index))
                            {
                                var lt = l.PickingListItem_ProjectGroupItem.Where(a => a.Sale_ProjectGroupItem.Sale_ProjectGroup.Index == Index);
                                Lst_Gruop.Add(new SaleProjectVM(
                                                                Index,
                                                                item.Sale_ProjectGroupItem.Sale_ProjectGroup.Name,
                                                                item.Sale_ProjectGroupItem.Sale_ProjectGroup.Description,
                                                                lt, Clone
                                                                )
                                            );
                            }

                        }

                        this.LST_SaleProjectVM = Lst_Gruop;
                    }
                }

                if (!Clone)
                {
                    List<SaleFilesVM> List_SaleFiles = new List<SaleFilesVM>();

                    if (l.SaleFiles != null)
                    {
                        foreach (var itemfile in l.SaleFiles)
                            List_SaleFiles.Add(new SaleFilesVM(itemfile));

                        this.List_SaleFilesVM = List_SaleFiles;
                    }
                }

                bool FromSellerCenter = (l.Sale.CustomerShipTo.SellerCenterId_FK != null);

                if (FromSellerCenter)
                {
                    if (l.Sale.CustomerShipTo != null)
                        this.CustomerShipToVM = new CustomerShipToVM(l.Sale.CustomerShipTo);

                    if (l.Sale.Sale_InvoiceTo != null)
                        this.Sale_InvoiceToVM = new Sale_InvoiceToVM(l.Sale.Sale_InvoiceTo);
                }
                else
                {
                    if (l.Sale.CustomerShipTo != null)
                        this.CustomerShipToVM = new CustomerShipToVM(l.Sale.CustomerShipTo);


                    this.Sale_InvoiceToVM = new Sale_InvoiceToVM(l.Sale.Customer.CustomerBillTo);



                }
                this.AutomaticInvoiced = l.AutomaticInvoiced;

                this.Weight = false;
                this.Box = false;
                if (l.PackingBox.Count != 0)
                {
                    this.Weight = true;
                    if (l.PackingBox.Any((Func<PackingBox, bool>)(a => a.PackingBoxStatusId_FK == 2)))
                    {
                        boxStatus = Resource.Sending;
                    }
                    else
                    if (l.PackingBox.Any((Func<PackingBox, bool>)(a => a.PackingBoxStatusId_FK == 4)))
                    {
                        boxStatus = l.PackingBox.Where((Func<PackingBox, bool>)((PackingBox a) => a.PackingBoxStatusId_FK == 4)).FirstOrDefault().PackingBoxStatus.Name;
                    }
                    else
                    {
                        boxStatus = "Boxing";
                    }

                    if (l.PackingBox.Where(w=> w.PackingBoxStatusId_FK != 3).Any(a => a.Weight == 0 || a.Weight == null))
                    {
                        this.Weight = false;
                    }
                    this.Box = l.PackingBox.Any(w => w.PackingBoxStatusId_FK != 3);
                }

            
            this.Cat_TransitId = l.Cat_TransitId_FK;
            this.ItsADraft = l.ItsADraft;
        }

        public PickingListVM(Model.PickingList l, string PrefixPIL, string PrefixSale)
        {
            this.InvoicedCXC = false;
            this.Id = l.Id;
            this.StatusId = l.SA_StatusId_FK;
            this.Pil_Folio = string.Format("{0}{1}", PrefixPIL, l.Folio);

            this.PiL_Observations = l.Observations;
            this.RequestOffer = l.Sale.Observations;
            this.DateOrder = l.Created_Date;
            this.DateRequired = l.Sale.CommitmentDate;
            this.Text_Required = l.Sale.CommitmentDate.ToShortDateString();
            this.SA_SaleId = l.SA_SaleId_FK;
            this.WHS_WarehouseId = l.Sale.WHS_WarehouseId_FK;
            this.User = l.User.FullName;
            this.CustomerId = l.Sale.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", l.Sale.Customer.Code, l.Sale.Customer.Name);

            this.IncotermId = l.Sale.Cat_IncotermId_FK;
            this.CustomerShipToId = l.Sale.Cat_CustomerShipToId_FK;
            this.CustomerShipTo = l.Sale.CustomerShipTo.Name;

            this.PaymentTermId = l.Sale.Cat_PaymentTermsId_FK;
            this.PaymentTerm = l.Sale.PaymentTerms.Name;
            this.CommitmentDate = l.Sale.CommitmentDate;
            this.FolioNomenclatura = string.Format("{0}{1}", PrefixSale, l.Sale.Folio);
            this.ObservationWarehouse = l.ObservationAarehouse;
            this.ProjectName = l.Sale.ObservationsForCustomer;
            this.Invoiced = l.Invoiced;
            this.CancelPickingList = l.SA_StatusId_FK == 130 ? true : false;
            this.Sys_TypeSaleId = l.Sale.Sys_TypeSaleId_FK;

            this.ProjectSale_InternalObservations = l.ProjectSale_InternalObservations;
            this.ProjectSale_Terms = l.ProjectSale_Terms;
            this.PurchaseOrder = l.Sale.PurchaseOrder;

            if (this.CancelPickingList == true)
            {
                this.DateCancel = l.Modified_Date;
                this.ObservationsCancel = l.ObservationsCancel;
            }


            List<PickingListItemVM> Items = new List<PickingListItemVM>();

            if (l.PickingListItem != null)
            {
                foreach (var item in l.PickingListItem)
                    Items.Add(new PickingListItemVM(item, "", ""));
                this.Lst_PickingListItem = Items;
            }
            this.AutomaticInvoiced = l.AutomaticInvoiced;

            this.Weight = false;
            this.Box = false;
            if (l.PackingBox.Count != 0)
            {
                this.Weight = true;
                if (l.PackingBox.Any(a => a.PackingBoxStatusId_FK == 2))
                {
                    boxStatus = Resource.Sending;
                }
                else
                    if (l.PackingBox.Any(a => a.PackingBoxStatusId_FK == 4))
                {
                    boxStatus = l.PackingBox.Where((Func<PackingBox, bool>)((PackingBox a) => a.PackingBoxStatusId_FK == 4)).FirstOrDefault().PackingBoxStatus.Name;
                }
                else
                {
                    boxStatus = "Boxing";
                }

                if (l.PackingBox.Where(w => w.PackingBoxStatusId_FK != 3).Any(a => a.Weight == 0 || a.Weight == null))
                {
                    this.Weight = false;
                }
                this.Box = l.PackingBox.Any(w => w.PackingBoxStatusId_FK != 3);
            }
            this.Cat_TransitId =l.Cat_TransitId_FK;
            this.ItsADraft = l.ItsADraft;
        }

        public PickingListVM(Model.PickingList l)
        {
           
                this.InvoicedCXC = false;
                this.Id = l.Id;
                this.StatusId = l.SA_StatusId_FK;
                this.Pil_Folio = string.Format("{0}{1}", l.Sale.Company.CompanyStartFolio.PrefixPickingList, l.Folio);

                this.PiL_Observations = l.Observations;
                this.DateOrder = l.Created_Date;
                this.DateRequired = l.Sale.CommitmentDate;
                this.Text_Required = l.Sale.CommitmentDate.ToShortDateString();
                this.FolioNomenclatura = string.Format("{0}{1}", l.Sale.Company.CompanyStartFolio.PrefixSale, l.Sale.Folio);
                this.SA_SaleId = l.SA_SaleId_FK;
                this.WHS_WarehouseId = l.Sale.WHS_WarehouseId_FK;

                this.User = l.User.FullName;
                this.CustomerId = l.Sale.Cat_CustomerId_FK;
                this.Customer = string.Format("{0} | {1}", l.Sale.Customer.Code, l.Sale.Customer.Name);

                this.IncotermId = l.Sale.Cat_IncotermId_FK;
                this.CustomerShipToId = l.Sale.Cat_CustomerShipToId_FK;
                this.PaymentTermId = l.Sale.Cat_PaymentTermsId_FK;
                this.PaymentTerm = l.Sale.PaymentTerms.Name;
                this.CommitmentDate = l.Sale.CommitmentDate;
                this.Observations = l.Sale.Observations;
                this.ObservationWarehouse = l.ObservationAarehouse;
                this.RequestOffer = l.Observations;

                this.Invoiced = l.Invoiced;
                this.CancelPickingList = l.SA_StatusId_FK == 130 ? true : false;

                this.ProjectSale_InternalObservations = l.ProjectSale_InternalObservations;
                this.ProjectSale_Terms = l.ProjectSale_Terms;
                this.PurchaseOrder = l.Sale.PurchaseOrder;

                if (this.CancelPickingList == true)
                {
                    this.DateCancel = l.Modified_Date;
                    this.ObservationsCancel = l.ObservationsCancel;
                }
                this.Sys_TypeSaleId = l.Sale.Sys_TypeSaleId_FK;
                if (l.Sale.Sys_TypeSaleId_FK == 2)
                    this.PiL_Observations = l.PickingListItem.FirstOrDefault().InvoiceText;
                this.ExitNote_Company = l.Sale.Company.CompanySystemAlteration.ExitNote;
                this.ExitInventoryManual = l.ExitInventoryManual;

                List<PickingListItemVM> Items = new List<PickingListItemVM>();

                if (l.Invoiced == true)
                {
                    var CFDI_InvoiceItem = l.PickingListItem.SelectMany(s => s.CFDI_InvoiceItem);

                    if (CFDI_InvoiceItem != null && CFDI_InvoiceItem.Count()>0) {
                        var inv = CFDI_InvoiceItem.Select(s => s.Invoice).OrderByDescending(o => o.Created_Date).Distinct().ToList();


                        this.InvoiceId = inv.FirstOrDefault().Id;// l.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.InvoiceId_FK).FirstOrDefault()).FirstOrDefault();
                        this.FolioInvoice = string.Format("{0}{1}", l.Sale.Company.CompanyStartFolio.PrefixInvoice, inv.FirstOrDefault().Folio);

                        var status = l.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.InvoiceStatusId_FK).FirstOrDefault()).FirstOrDefault();
                        this.CancelInvoice = status == 9 || status == 10;
                        this.InvoicedCXC = status == 5;
                    }

                  
                }

                

                this.SellerId = l.Sale.SellerId_FK;
                this.Seller = l.Sale.SellerId_FK != null ? l.Sale.User_Seller.FullName : "";
                this.AutomaticInvoiced = l.AutomaticInvoiced;

                this.ShowBtnChangeStatus = this.ExitInventoryManual == false && this.Invoiced == true&& (this.InvoiceId == null || this.InvoiceId == 0);

                this.Weight = false;
                this.Box = false;
                if (l.PackingBox.Count != 0)
                {
                    this.Weight = true;
                    if (l.PackingBox.Any((Func<PackingBox, bool>)(a => a.PackingBoxStatusId_FK == 2)))
                    {
                        boxStatus = Resource.Sending;
                    }
                    else
                    if (l.PackingBox.Any((Func<PackingBox, bool>)(a => a.PackingBoxStatusId_FK == 4)))
                    {
                        boxStatus = l.PackingBox.Where((Func<PackingBox, bool>)((PackingBox a) => a.PackingBoxStatusId_FK == 4)).FirstOrDefault().PackingBoxStatus.Name;
                    }
                    else
                    {
                        boxStatus = "Boxing";
                    }
                    if (l.PackingBox.Where(w => w.PackingBoxStatusId_FK != 3).Any(a => a.Weight == 0 || a.Weight==null))
                    {
                        this.Weight = false;
                    }
                    this.Box = l.PackingBox.Any(w => w.PackingBoxStatusId_FK != 3);
                }

                this.Cat_TransitId = l.Cat_TransitId_FK;
                this.ItsADraft = l.ItsADraft;

            }


        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new PickingListVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
        public PickingListVM()
        {
            this.Lst_PickingListItem = new List<PickingListItemVM>();
        }
    }
}