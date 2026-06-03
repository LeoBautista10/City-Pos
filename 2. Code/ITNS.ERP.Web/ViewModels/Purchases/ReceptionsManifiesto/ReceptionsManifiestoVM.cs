using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Purchases.EntryNote;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using ITNS.ERP.Web.ViewModels.Purchases.ReceptionsManifiesto;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases
{
    public class ReceptionsManifiestoVM
    {
        public List<int> GroupsIds { get; set; }
        public decimal CurrencyPO { get; set; }
        public decimal? BoxWt { get; set; }
        public decimal? PalletWt { get; set; }

        public int PurchaseOrderId { get; set; }
        public int PurchaseOrder { get; set; }
        public string PurchaseOrderFolio { get; set; }
        public int Reception { get; set; }
        public string ReceptionFolio { get; set; }
        public int ReceptionId { get; set; }
        public DateTime DatePurchaseOrder { get; set; }
        public DateTime PurchaseOrderRequiredDate { get; set; }
        public DateTime ReceptionDate { get; set; }
        public string Provider { get; set; }
        public string Warehouse { get; set; }
        public bool? Received { get; set; }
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
        public List<RequisitionItemVM> lst_RequisitionItemVM { get; set; }
        public List<ReceptionsManifiestoItemVM> Items { get; set; }

       

        public bool DirectPurchase { get; set; }
        public bool ArticleService { get; set; }//Article=true, service=false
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
        public List<ReceptionItemVM> Item { get; set; }
        public List<PurchaseOrderItemVM> lstPurchaseOrderItem { get; set; }

        public ReceptionsManifiestoVM(PurchaseOrder po, bool WithInvoice)
        {

            /*
             
            lista OC item
                    lista manifiesto

            
             */

            this.lstPurchaseOrderItem= new List<PurchaseOrderItemVM>();

            po.PurchaseOrderItem.ToList()
                                        .ForEach(item => this.lstPurchaseOrderItem.Add(new PurchaseOrderItemVM(item)));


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

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.Quotation.Currency.ExchangeRate;

            this.Foreign = po.Provider.Foreign;
            this.InvoiceC = false;
            this.RecivedLate = false;
            if (WithInvoice)
            {
                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Created_Date;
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

            //List<ReceptionsManifiestoItemVM> Item = new List<ReceptionsManifiestoItemVM>();
            //if (po.PurchaseOrderItem != null)
            //    foreach (var item in po.PurchaseOrderItem.Where(a => a.Completed != true))
            //    {
            //        if (item.Article.Serialized)
            //        {
            //            decimal n = 0;
            //            while (n < item.CurrentQuantity)
            //            {
            //                Item.Add(new ReceptionsManifiestoItemVM(item));
            //                n++;
            //            }
            //        }
            //        else
            //            Item.Add(new ReceptionsManifiestoItemVM(item));
            //    }
            //this.Items = Item;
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

            //this.IsEntryNote = (po.Reception.Any(a => a.ReceptionItem.Any(b => b.ReceptionItemItems.Any())));
        }

        public ReceptionsManifiestoVM(PurchaseOrder po, bool WithInvoice, bool LotQuantity)
        {


            this.lstPurchaseOrderItem = new List<PurchaseOrderItemVM>();

            po.PurchaseOrderItem.ToList()
                                        .ForEach(item => this.lstPurchaseOrderItem.Add(new PurchaseOrderItemVM(item)));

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
            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance))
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
                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Created_Date;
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

      

            List<ReceptionsManifiestoItemVM> lst = new List<ReceptionsManifiestoItemVM>();
            foreach (var item in po.Reception)
            {

                foreach (var itemItems in item.ReceptionItem)
                {
                    foreach (var itemManifesto in itemItems.ReceptionItemManifiesto)
                    {
                        lst.Add(new ReceptionsManifiestoItemVM(itemManifesto));
                    }
                    this.Items = lst;
                }


            }

            //List<ReceptionItemVM> Item = new List<ReceptionItemVM>();
            //if (po.Reception != null)
            //    foreach (var item in po.Reception)
            //    {
            //        if ()
            //        {
            //            decimal n = 0;
            //            while (n < item.CurrentQuantity)
            //            {
            //                Item.Add(new ReceptionItemVM(item));
            //                n++;
            //            }
            //        }
            //        else
            //            Item.Add(new ReceptionItemVM(item));
            //    }
            //this.Item = Item;


            this.DirectPurchase = po.DirectPurchase;
            this.ArticleService = po.ArticleService;
            this.PO_RelatedToAProject = po.PO_RelatedToAProject;
        }
        public ReceptionsManifiestoVM(Reception r, int? Days)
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

                if (
                  allItemsContainFiles)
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




        }



        public ReceptionsManifiestoVM() { }
    }
}