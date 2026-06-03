using Antlr.Runtime.Tree;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Receptions;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class ReceptionVM : IValidatableObject
    {
        
        public int PurchaseOrderId { get; set; }
        public int PurchaseOrder { get; set; }
        public string PurchaseOrderFolio { get; set; }
        public int Reception { get; set; }
        public string ReceptionFolio { get; set; }
        public int? ReceptionId { get; set; }
        public DateTime DatePurchaseOrder { get; set; }
        public DateTime PurchaseOrderRequiredDate { get; set; }
        public DateTime ReceptionDate { get; set; }
        public string Provider { get; set; }
        public string Warehouse { get; set; }
        public bool? Received { get; set; } = false;
        public bool OnTime { get; set; }
        public decimal ExchangeRate { get; set; }
        public bool Foreign { get; set; }
        public int? PedimentoId { get; set; }
        public string Pedimento { get; set; }
        public bool Select { get; set; }
        public bool Closed { get; set; }
        public bool Invoice { get; set; }
        public bool InvoiceC { get; set; }
        public bool RecivedLate { get; set; }
        public decimal Efficiency { get; set; }
        public string Requisitions { get; set; }
        public List<string> RequitionsFolio { get; set; }
        public List<RequisitionItemVM> lst_RequisitionItemVM { get; set; }
        public List<ReceptionItemVM> Item { get; set; }
        public bool ItemsAnyNOSerialized { get; set; } = false;
        public bool DirectPurchase { get; set; }
        public bool ArticleService { get; set; }//Article=true, service=false
        public bool ArticleIndirect { get; set; }//Indirect=true, NoIndirect=false
        public bool PO_RelatedToAProject { get; set; }

        //pallets
        public bool LotQuantity { get; set; }
        public int? Cat_UnitMeasurementId { get; set; }
        public decimal? Quantity { get; set; }
        public string PalletDescription { get; set; }
        public bool Cancelled { get; set; }
        public bool IsEntryNote { get; set; }
        public bool Inspection { get; set; }
        public bool IsInvoicePaymed { get; set; }
        public bool Ubications { get; set; }
        public string GroupPurchaseOrder { get; set; }
        public string userRequisitionCreated { get; set; }
        public bool QualityCertificate { get; set; }
        public bool OriginCertificate { get; set; }

        public bool Warning { get; set; }

        public bool ContainsCertificate { get; set; }
        public bool IsManifiesto { get; set; }
        public List<int> GroupsIds { get; set; }

        public decimal CurrencyPO { get; set; }
        public decimal? BoxWt { get; set; }
        public decimal? PalletWt { get; set; }
        public int? NumberBox { get; set; }
        public bool SaveSend { get; set; }
        public string Comments { get; set; }
        public bool AnyDevolution { get; set; }
        public bool TotalDevolution { get; set; }
        public List<HttpPostedFileBase> File { get; set; }

        public List<ReceptionFFileVM> FileVM { get; set; }
        public HttpPostedFileBase FilesImages { get; set; }

        public List<ReceptionItem> ItemHidden { get; set; } // para mostrar las devoluciones

        public bool SaveAsDraft { get; set; }
        public bool Draft { get;set; }
        public bool ADraftAlreadyExists { get; set; }
        public ReceptionVM(PurchaseOrder po)
        {
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrderFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.DatePurchaseOrder = po.Created_Date;
            this.PurchaseOrderRequiredDate = po.RequiredDate;
            this.Provider = string.Format("{0}|{1}", po.Provider.Code, po.Provider.Name);
            this.Warehouse = string.Format("{0}|{1}", po.Warehouse.Code, po.Warehouse.Name);
            this.IsManifiesto = po.IsManifiesto;
            this.Item = new List<ReceptionItemVM>();

            po.PurchaseOrderItem.ToList()
                                .ForEach(item => this.Item.Add(new ReceptionItemVM(item,true)));

            

        }
        public ReceptionVM(PurchaseOrder po, bool WithInvoice)
        {
            
            
            this.GroupPurchaseOrder = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrder = po.Folio;
            this.PurchaseOrderFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.DatePurchaseOrder = po.Created_Date;
            this.PurchaseOrderRequiredDate = po.RequiredDate;
            this.Received = po.Received;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);
            this.Ubications = po.Warehouse.Ubication;
            this.OnTime = true;
            this.Inspection = po.Warehouse.Inspection;

            this.QualityCertificate = po.Warehouse.QualityCertificate;
            this.OriginCertificate = po.Warehouse.OriginCertificate;

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.Quotation.Currency.ExchangeRate;

            this.Foreign = po.Provider.Foreign;
            this.InvoiceC = false;
            this.RecivedLate = false;
            if (WithInvoice)
            {

                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).FirstOrDefault().PPInvoice.Created_Date;
                    var diffOfDates = DateTime.Now - InvoceD;
                    if (diffOfDates.Days > 3)
                        this.RecivedLate = true;
                }
                this.ArticleIndirect = po.PurchaseOrderItem.Any(a => a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 5 || b.Sys_TypeProductId_FK==4));

                if (this.ArticleIndirect)
                {
                    this.ArticleIndirect = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                    this.Invoice = this.ArticleIndirect;
                }
            }
            else
            {
                this.ArticleIndirect = true;
                this.Invoice = true;
                this.InvoiceC = true;
            }

            if (DateTime.Now > po.RequiredDate)
                this.OnTime = false;

            List<ReceptionItemVM> Item = new List<ReceptionItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem.Where(a =>  a.Completed != true))
                {
                    if (item.Article.Serialized)
                    {
                        decimal n = 0;
                        while (n < item.CurrentQuantity)
                        {
                            Item.Add(new ReceptionItemVM(item));
                            n++;
                        }
                    }
                    else
                        Item.Add(new ReceptionItemVM(item));
                }
            this.Item = Item;
            this.DirectPurchase = po.DirectPurchase;
            this.ArticleService = po.ArticleService;
            this.PO_RelatedToAProject = po.PO_RelatedToAProject;

            var Reqs = po.Quotation.RequisitionItem
             .GroupBy(a => new
             {
                 a.Id
                 ,
                 a.Requisition.Folio
                 ,
                 a.Requisition.Company.CompanyStartFolio.PrefixRequisition
             });

            List<RequisitionItemVM> lst_req = new List<RequisitionItemVM>();
            foreach (var item in Reqs)
            {
                this.Requisitions += string.Format("{0}{1}, ", item.Key.PrefixRequisition, item.Key.Folio);
                if (!lst_req.Any(a => a.Code == string.Format("{0}{1}", item.Key.PrefixRequisition, item.Key.Folio)))
                    lst_req.Add(new RequisitionItemVM() { Id = item.Key.Id, Code = string.Format("{0}{1}", item.Key.PrefixRequisition, item.Key.Folio) });
            }
            this.lst_RequisitionItemVM = lst_req;

            var firstUserCreated = po.Quotation.RequisitionItem
               .OrderBy(a => a.Created_Date) // Assuming 'Created_Date' represents the creation date
               .Select(a => a.Requisition.User_Created_User.FullName)
               .FirstOrDefault();


            this.userRequisitionCreated = firstUserCreated;

            this.IsManifiesto = po.IsManifiesto;

            var GroupsId = new List<int>();


            foreach (var item in po.PurchaseOrderItem.ToList())
            {
                if (item?.Article?.SubGroup != null)
                {
                    int groupId = item.Article.SubGroup.Cat_GroupId_FK;


                    if (!GroupsId.Contains(groupId))
                    {
                        GroupsId.Add(groupId);
                    }
                    this.GroupsIds = GroupsId;
                }
            }


            this.CurrencyPO = po.ExchangeRate;
            this.BoxWt = po.Company.CompanySystemAlteration.BoxWt;
            this.PalletWt = po.Company.CompanySystemAlteration.PalletWt;

            if (po.Reception!=null)
            {
                this.ReceptionDate = po.Reception
                .OrderByDescending(x => x.Created_Date)
                .Select(x => x.Created_Date)
                .FirstOrDefault();
            }

            


        }

        public ReceptionVM(PurchaseOrder po, bool WithInvoice, bool LotQuantity)
        {
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrder = po.Folio;
            this.PurchaseOrderFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.DatePurchaseOrder = po.Created_Date;
            this.PurchaseOrderRequiredDate = po.RequiredDate;
            this.Received = po.Received;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);
            this.Ubications = po.Warehouse.Ubication;
            this.OnTime = true;
            this.Inspection = po.Warehouse.Inspection;

            this.QualityCertificate = po.Warehouse.QualityCertificate;
            this.OriginCertificate = po.Warehouse.OriginCertificate;
            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento && a.PPInvoice.PP_InvoiceStatusID_FK!=9))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote && !a.PPInvoice.Pedimento && a.PPInvoice.PP_InvoiceStatusID_FK != 9).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento && !a.PPInvoice.CreditNote && a.PPInvoice.PP_InvoiceStatusID_FK != 9).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.Pedimento && !a.PPInvoice.CreditNote && a.PPInvoice.PP_InvoiceStatusID_FK != 9).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.Quotation.Currency.ExchangeRate;


            this.Foreign = po.Provider.Foreign;
            this.LotQuantity = LotQuantity;
            this.InvoiceC = false;
            this.RecivedLate = false;
            if (WithInvoice)
            {
                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).FirstOrDefault().PPInvoice.Created_Date;
                    var diffOfDates = DateTime.Now - InvoceD;
                    if (diffOfDates.Days > 3)
                        this.RecivedLate = true;
                }
                this.ArticleIndirect = po.PurchaseOrderItem.Any(a => a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 5 || b.Sys_TypeProductId_FK == 4));

                if (this.ArticleIndirect)
                {
                    this.ArticleIndirect = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                    this.Invoice = this.ArticleIndirect;
                }
            }
            else
            {
                this.Invoice = true;
                this.InvoiceC = true;
            }
            if (DateTime.Now > po.RequiredDate)
                this.OnTime = false;

            List<ReceptionItemVM> Item = new List<ReceptionItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem.Where(a => a.Completed != true))
                {
                    if (item.Article.Serialized && !item.PurchaseOrder.Company.CompanySystemAlteration.Branch)
                    {
                        decimal n = 0;
                        while (n < item.CurrentQuantity)
                        {
                            Item.Add(new ReceptionItemVM(item));
                            n++;
                        }
                    }
                    else
                        Item.Add(new ReceptionItemVM(item));
                }
            this.Item = Item;
            this.DirectPurchase = po.DirectPurchase;
            this.ArticleService = po.ArticleService;
            this.PO_RelatedToAProject = po.PO_RelatedToAProject;
            this.IsManifiesto = po.IsManifiesto;
            
        }


        public ReceptionVM(PurchaseOrder po, bool WithInvoice, bool LotQuantity, ReceptionExcelVM re)
        {
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrder = po.Folio;
            this.PurchaseOrderFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.DatePurchaseOrder = po.Created_Date;
            this.PurchaseOrderRequiredDate = po.RequiredDate;
            this.Received = po.Received;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);
            this.Ubications = po.Warehouse.Ubication;
            this.OnTime = true;

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.Quotation.Currency.ExchangeRate;


            this.Foreign = po.Provider.Foreign;
            this.LotQuantity = LotQuantity;

            this.InvoiceC = false;
            this.RecivedLate = false;
            if (WithInvoice)
            {
                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote && !w.PPInvoice.Pedimento).FirstOrDefault().PPInvoice.Created_Date;
                    var diffOfDates = DateTime.Now - InvoceD;
                    if (diffOfDates.Days > 3)
                        this.RecivedLate = true;
                }
            }
            else
            {
                this.Invoice = true;
                this.InvoiceC = true;
            }

            if (DateTime.Now > po.RequiredDate)
                this.OnTime = false;

            List<ReceptionItemVM> Item = new List<ReceptionItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem.Where(a => a.Completed != true))
                {
                    decimal Quanty = 0;
                    var R = new ReceptionItemVM(item);
                    if (item.Article.Code == re.CodigoArticulo)
                    {
                        if (decimal.TryParse(re.Cantidad, out Quanty))
                        {
                            R.ToReceive = Quanty;
                            R.NoSerie = re.NumeroSerie;
                            R.Serialized = re.NumeroSerie != "" ? true : false;
                        }
                    }
                    Item.Add(R);
                }
            this.Item = Item;
            this.DirectPurchase = po.DirectPurchase;
            this.ArticleService = po.ArticleService;
            this.PO_RelatedToAProject = po.PO_RelatedToAProject;
            this.IsManifiesto = po.IsManifiesto;
        }

        public ReceptionVM(Reception r, int? Days)
        {
           
                this.GroupPurchaseOrder = string.Format("{0} | {1}", r.PurchaseOrder.Quotation.Group.Code, r.PurchaseOrder.Quotation.Group.Name);
                this.PurchaseOrderId = r.PO_PurchaseOrderId_FK;
                this.PurchaseOrder = r.PurchaseOrder.Folio;
                this.PurchaseOrderFolio = string.Format("{0}{1}", r.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, r.PurchaseOrder.Folio);
                this.Reception = r.Folio;
                this.ReceptionFolio = string.Format("{0}{1}", r.Company.CompanyStartFolio.PrefixReception, r.Folio);
                this.ReceptionId = r.Id;
                this.DatePurchaseOrder = r.PurchaseOrder.Created_Date;
                this.PurchaseOrderRequiredDate = r.PurchaseOrder.RequiredDate;
                this.ReceptionDate = r.Created_Date;
                this.Received = r.PurchaseOrder.Received;
                this.Provider = string.Format("{0} | {1}", r.PurchaseOrder.Provider.Code, r.PurchaseOrder.Provider.Name);
                this.Warehouse = string.Format("{0} | {1}", r.PurchaseOrder.Warehouse.Code, r.PurchaseOrder.Warehouse.Name);
                this.Ubications = r.PurchaseOrder.Warehouse.Ubication;
                this.Foreign = r.PurchaseOrder.Provider.Foreign;
                this.Inspection = r.PurchaseOrder.Warehouse.Inspection;

                this.QualityCertificate = r.PurchaseOrder.Warehouse.QualityCertificate;
                this.OriginCertificate = r.PurchaseOrder.Warehouse.OriginCertificate;

                if (r.Pedimento == null || Pedimento == "")
                    this.Pedimento = r.PPInvoice == null ? "" : r.PPInvoice.InvoiceFolio;
                else
                    this.Pedimento = r.Pedimento;

                this.Closed = r.Closed;

                var Reqs = r.PurchaseOrder.Quotation.RequisitionItem
                    .GroupBy(a => new
                    {
                        a.Id
                        ,
                        a.Requisition.Folio
                        ,
                        a.Requisition.Company.CompanyStartFolio.PrefixRequisition
                    });

                List<RequisitionItemVM> lst_req = new List<RequisitionItemVM>();
                foreach (var item in Reqs)
                {
                    this.Requisitions += string.Format("{0}{1}, ", item.Key.PrefixRequisition, item.Key.Folio);
                    if (!lst_req.Any(a => a.Code == string.Format("{0}{1}", item.Key.PrefixRequisition, item.Key.Folio)))
                        lst_req.Add(new RequisitionItemVM() { Id = item.Key.Id, Code = string.Format("{0}{1}", item.Key.PrefixRequisition, item.Key.Folio) });
                }
                this.lst_RequisitionItemVM = lst_req;

                var firstUserCreated = r.PurchaseOrder.Quotation.RequisitionItem
                     .OrderBy(a => a.Created_Date) // Assuming 'Created_Date' represents the creation date
                     .Select(a => a.Requisition.User_Created_User.FullName)
                     .FirstOrDefault();


                this.userRequisitionCreated = firstUserCreated;

                if (this.ReceptionDate > this.PurchaseOrderRequiredDate)
                {
                    if (this.ReceptionDate.Year == this.PurchaseOrderRequiredDate.Year
                        && this.ReceptionDate.Month == this.PurchaseOrderRequiredDate.Month
                        && this.ReceptionDate.Day == this.PurchaseOrderRequiredDate.Day
                        )
                        this.Efficiency = 1;
                    else
                    {
                        if (this.DatePurchaseOrder.Year == this.PurchaseOrderRequiredDate.Year
                            && this.DatePurchaseOrder.Month == this.PurchaseOrderRequiredDate.Month
                            && this.DatePurchaseOrder.Day == this.PurchaseOrderRequiredDate.Day
                            )
                        {
                            if (this.ReceptionDate.Year == this.PurchaseOrderRequiredDate.Year
                                && this.ReceptionDate.Month == this.PurchaseOrderRequiredDate.Month
                                && this.ReceptionDate.Day == this.PurchaseOrderRequiredDate.Day
                            )
                                this.Efficiency = 1;
                            else
                                this.Efficiency = 0;
                        }
                        else
                        {
                            TimeSpan Divider = this.ReceptionDate - this.PurchaseOrderRequiredDate;
                            TimeSpan Dividend = this.PurchaseOrderRequiredDate - this.DatePurchaseOrder;

                            var Cal = Convert.ToDecimal(100 - (Divider.TotalDays * 100 / Dividend.TotalDays));
                            if (Cal <= 0)
                                this.Efficiency = 0;
                            else
                                this.Efficiency = Cal / 100;
                        }
                    }
                }
                else
                    this.Efficiency = 1;

                List<ReceptionItemVM> Item = new List<ReceptionItemVM>();
                this.LotQuantity = false;

                if (r.ReceptionItem != null)
                {

                    if (r.ReceptionItem.Any(a => a.Warehouse_LotItem != null))
                    {
                        if (r.ReceptionItem.FirstOrDefault().Warehouse_LotItem != null && r.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Warehouse_LotPallet != null)
                        {
                            this.LotQuantity = true;
                            this.Cat_UnitMeasurementId = r.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Warehouse_LotPallet.Cat_UnitOfMeasureId_FK;
                            this.Quantity = r.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Warehouse_LotPallet.Quantity;
                            this.PalletDescription = r.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Warehouse_LotPallet.Description;
                        }
                    }

                    foreach (var item in r.ReceptionItem)
                        Item.Add(new ReceptionItemVM(item));
                }
                this.Item = Item;
                this.ArticleService = r.PurchaseOrder.ArticleService;
                this.Cancelled = r.Cancel;

                this.IsInvoicePaymed = false;
                if (r.PurchaseOrder.PPInvoiceOC.Any(a => a.PPInvoice.PP_InvoiceStatusID_FK == 5
                 && a.PPInvoice.CreditNote == false
                 && a.PPInvoice.Complement == false 
                 && a.PPInvoice.Advance == false
                 && a.PPInvoice.Third_Parties == false
                 && a.PPInvoice.Tax == false))
                {
                    this.IsInvoicePaymed = true;
                }


                this.Warning = false;



                if ((r.PurchaseOrder.Warehouse.QualityCertificate || r.PurchaseOrder.Warehouse.OriginCertificate))
                {
                    bool allItemsContainFiles = r.ReceptionItem.All(item =>
                                                                            item.ReceptionFile.Any(file =>
                                                                                file.Type == Model.System.enums.Receptions.Reception_FilesType.Quality && file.Active) &&
                                                                            item.ReceptionFile.Any(file =>
                                                                                file.Type == Model.System.enums.Receptions.Reception_FilesType.Origin && file.Active)
                                                                        );

                    if (allItemsContainFiles)
                    {
                        this.Warning = false;
                        this.ContainsCertificate = true;
                    }
                    else
                    {
                        //this.Warning = true;
                        //this.ContainsCertificate = false;

                        var datePurchase = r.Created_Date;
                        int daysValue = Days.Value;
                        DateTime dateNotification = datePurchase.AddDays(+daysValue);

                        if (dateNotification < DateTime.Now)
                        {
                            this.Warning = true;
                        }
                    }


                }
                else
                {
                    this.Warning = false;
                    this.ContainsCertificate = true;
                }
                this.IsManifiesto = r.PurchaseOrder.IsManifiesto;
                this.Comments = r.Comments;
            this.Draft = r.Draft;
                

           



        }

        public ReceptionVM(Reception r, int? Days, bool Index)
        {
           
                this.GroupPurchaseOrder = string.Format("{0} | {1}", r.PurchaseOrder.Quotation.Group.Code, r.PurchaseOrder.Quotation.Group.Name);
                this.PurchaseOrderId = r.PO_PurchaseOrderId_FK;
                this.PurchaseOrder = r.PurchaseOrder.Folio;
                this.PurchaseOrderFolio = string.Format("{0}{1}", r.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, r.PurchaseOrder.Folio);
                this.Reception = r.Folio;
                this.ReceptionFolio = string.Format("{0}{1}", r.Company.CompanyStartFolio.PrefixReception, r.Folio);
                this.ReceptionId = r.Id;
                this.DatePurchaseOrder = r.PurchaseOrder.Created_Date;
                this.PurchaseOrderRequiredDate = r.PurchaseOrder.RequiredDate;
                this.ReceptionDate = r.Created_Date;
                this.Received = r.PurchaseOrder.Received;
                this.Provider = string.Format("{0} | {1}", r.PurchaseOrder.Provider.Code, r.PurchaseOrder.Provider.Name);
                this.Warehouse = string.Format("{0} | {1}", r.PurchaseOrder.Warehouse.Code, r.PurchaseOrder.Warehouse.Name);
                this.Ubications = r.PurchaseOrder.Warehouse.Ubication;
                this.Foreign = r.PurchaseOrder.Provider.Foreign;
                this.Inspection = r.PurchaseOrder.Warehouse.Inspection;

                this.QualityCertificate = r.PurchaseOrder.Warehouse.QualityCertificate;
                this.OriginCertificate = r.PurchaseOrder.Warehouse.OriginCertificate;

                if (r.Pedimento == null || Pedimento == "")
                    this.Pedimento = r.PPInvoice == null ? "" : r.PPInvoice.InvoiceFolio;
                else
                    this.Pedimento = r.Pedimento;

                this.Closed = r.Closed;

                
                var Reqs = r.PurchaseOrder.Quotation.RequisitionItem
                    .GroupBy(a => new
                    {
                        a.Requisition.Folio
                        ,
                        a.Requisition.Company.CompanyStartFolio.PrefixRequisition
                    });

                List<RequisitionItemVM> lst_req = new List<RequisitionItemVM>();

                this.RequitionsFolio=Reqs.Distinct()
                                                    .ToList()
                                                    .Select(a => string.Format("{0}{1}", a.Key.PrefixRequisition, a.Key.Folio )).ToList();
                    
        
                var firstUserCreated = r.PurchaseOrder.Quotation.RequisitionItem
                     .OrderBy(a => a.Created_Date) // Assuming 'Created_Date' represents the creation date
                     .Select(a => a.Requisition.User_Created_User.FullName)
                     .FirstOrDefault();


                this.userRequisitionCreated = firstUserCreated;

                if (this.ReceptionDate > this.PurchaseOrderRequiredDate)
                {
                    if (this.ReceptionDate.Year == this.PurchaseOrderRequiredDate.Year
                        && this.ReceptionDate.Month == this.PurchaseOrderRequiredDate.Month
                        && this.ReceptionDate.Day == this.PurchaseOrderRequiredDate.Day
                        )
                        this.Efficiency = 1;
                    else
                    {
                        if (this.DatePurchaseOrder.Year == this.PurchaseOrderRequiredDate.Year
                            && this.DatePurchaseOrder.Month == this.PurchaseOrderRequiredDate.Month
                            && this.DatePurchaseOrder.Day == this.PurchaseOrderRequiredDate.Day
                            )
                        {
                            if (this.ReceptionDate.Year == this.PurchaseOrderRequiredDate.Year
                                && this.ReceptionDate.Month == this.PurchaseOrderRequiredDate.Month
                                && this.ReceptionDate.Day == this.PurchaseOrderRequiredDate.Day
                            )
                                this.Efficiency = 1;
                            else
                                this.Efficiency = 0;
                        }
                        else
                        {
                            TimeSpan Divider = this.ReceptionDate - this.PurchaseOrderRequiredDate;
                            TimeSpan Dividend = this.PurchaseOrderRequiredDate - this.DatePurchaseOrder;

                            var Cal = Convert.ToDecimal(100 - (Divider.TotalDays * 100 / Dividend.TotalDays));
                            if (Cal <= 0)
                                this.Efficiency = 0;
                            else
                                this.Efficiency = Cal / 100;
                        }
                    }
                }
                else
                    this.Efficiency = 1;

                List<ReceptionItemVM> Item = new List<ReceptionItemVM>();
                this.ItemsAnyNOSerialized = r.ReceptionItem.Any(a => !a.PurchaseOrderItem.Article.Serialized);
                this.AnyDevolution = r.ReceptionItem.Any(i => i.Return != null);
                //this.TotalDevolution = r.ReceptionItem.All(i => i.ToReceive == i.Return);
                this.TotalDevolution = r.ReceptionItem
                    .Where(i => !i.Hidden)
                    .Sum(i => i.ToReceive) == r.ReceptionItem
                    .Where(i => !i.Hidden)
                    .Sum(i => i.Return ?? 0);

                this.LotQuantity = false;

                this.ArticleService = r.PurchaseOrder.ArticleService;
                this.Cancelled = r.Cancel;

                this.Warning = false;



                if ((r.PurchaseOrder.Warehouse.QualityCertificate || r.PurchaseOrder.Warehouse.OriginCertificate))
                {
                    
                    bool allItemsContainFiles = r.ReceptionItem.All(item =>
                                                                            item.ReceptionFile.Any(file =>
                                                                                file.Type == Model.System.enums.Receptions.Reception_FilesType.Quality && file.Active) &&
                                                                            item.ReceptionFile.Any(file =>
                                                                                file.Type == Model.System.enums.Receptions.Reception_FilesType.Origin && file.Active)
                                                                        );

                    if (allItemsContainFiles)
                    {
                        this.Warning = false;
                        this.ContainsCertificate = true;
                    }
                    else
                    {
                        //this.Warning = true;
                        //this.ContainsCertificate = false;

                        var datePurchase = r.Created_Date;
                        int daysValue = Days.Value;
                        DateTime dateNotification = datePurchase.AddDays(+daysValue);

                        if (dateNotification < DateTime.Now)
                        {
                            this.Warning = true;
                        }
                    }


                }
                else
                {
                    this.Warning = false;
                    this.ContainsCertificate = true;
                }

                this.IsManifiesto = r.PurchaseOrder.IsManifiesto;
                this.Comments = r.Comments;

            this.Draft = r.Draft;



        }
        public ReceptionVM(Reception r)
        {
            this.PurchaseOrderId = r.PO_PurchaseOrderId_FK;
            this.PurchaseOrder = r.PurchaseOrder.Folio;
            this.PurchaseOrderFolio = string.Format("{0}{1}", r.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, r.PurchaseOrder.Folio);
            this.Reception = r.Folio;
            this.ReceptionFolio = string.Format("{0}{1}", r.Company.CompanyStartFolio.PrefixReception, r.Folio);
            this.ReceptionId = r.Id;
            this.DatePurchaseOrder = r.PurchaseOrder.Created_Date;
            this.PurchaseOrderRequiredDate = r.PurchaseOrder.RequiredDate;
            this.ReceptionDate = r.Created_Date;
            this.Received = r.PurchaseOrder.Received;
            this.Provider = string.Format("{0} | {1}", r.PurchaseOrder.Provider.Code, r.PurchaseOrder.Provider.Name);
            this.Warehouse = string.Format("{0} | {1}", r.PurchaseOrder.Warehouse.Code, r.PurchaseOrder.Warehouse.Name);
            this.IsManifiesto = r.PurchaseOrder.IsManifiesto;

            this.Item = new List<ReceptionItemVM>();
            r.ReceptionItem.Where(a=>a.Hidden==false).ToList()
                           .ForEach(item => this.Item.Add(new ReceptionItemVM(item)));

            this.Comments = r.Comments;


            this.FileVM = new List<ReceptionFFileVM>();

            if (r.ReceptionFFile!=null)
            {
                foreach (var z in r.ReceptionFFile)
                    this.FileVM.Add(new ReceptionFFileVM(z));
            }

            this.Draft = r.Draft;

        }
        public ReceptionVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ReceptionVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}