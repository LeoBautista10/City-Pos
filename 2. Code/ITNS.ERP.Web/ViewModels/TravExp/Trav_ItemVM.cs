using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.TravExp
{
    public class Trav_ItemVM
    {
        public Trav_ItemVM() { }

        public int Id { get; set; }
        public string Folio { get; set; }

        public string NoAccount { get; set; }
        public string CardName { get; set; }
        public string CardUser { get; set; }
        public int Trav_CardId_FK { get; set; }


        public string StatusName { get; set; }
        public string StatusColor { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP Status { get; set; }

        public decimal Total { get; set; }
        public DateTime DateBank { get; set; }
        public string TotalS { get; set; }
        public string DateBankS { get; set; }
        public string Concept { get; set; }
        public string Comments { get; set; }
        public string CommentsManager { get; set; }
        public bool ALL_CC { get; set; }

        public List<Trav_re_User_ItemVM> ItemUser { get; set; }
        public List<Trav_LogVM> ItemLog { get; set; } 
        public List<Trav_re_Invoice_ItemVM> ItemInvoices { get; set; }
        public Trav_ItemVM(Trav_Item T) 
        {
            this.Id = T.Id;
            this.Folio = T.Folio.ToString("00000");
            this.NoAccount = T.Trav_Card.NoAccount;
            this.CardName = T.Trav_Card.Name;
            this.CardUser = T.Trav_Card.User.FullName;
            this.Status = T.Status;
            this.StatusName = T.Status.GetDisplayName();
            this.Total = T.Total;
            this.DateBank = T.DateBank;
            this.Concept = T.Concept;
            this.Comments = T.Comments;
            this.CommentsManager = T.CommentsManager;
            this.DateBankS = T.DateBank.ToShortDateString();
            this.TotalS = string.Format("{0:c2}", T.Total);
            this.ALL_CC = T.AllCC;
        }
        public Trav_ItemVM(Trav_Item T, bool Full, int CurrentUserId)
        {
            this.Id = T.Id;
            this.Folio = T.Folio.ToString("00000");
            this.NoAccount = T.Trav_Card.NoAccount;
            this.CardName = T.Trav_Card.Name;
            this.CardUser = T.Trav_Card.User.FullName;
            this.Status = T.Status;
            this.StatusName = T.Status.GetDisplayName();
            this.Total = T.Total;
            this.DateBank = T.DateBank;
            this.Concept = T.Concept;
            this.Comments = T.Comments;
            this.CommentsManager = T.CommentsManager;
            this.ItemUser = new List<Trav_re_User_ItemVM>();
            this.ItemLog = new List<Trav_LogVM>();
            this.ItemInvoices = new List<Trav_re_Invoice_ItemVM>();
            this.TotalS = string.Format("{0:c2}", T.Total);
            this.ALL_CC = T.AllCC;

            switch (this.Status)
            {
                case ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP.Created:
                    this.StatusColor = "badge-warning";
                    break;
                case ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP.Authorized:
                    this.StatusColor = "badge-success";
                    break;
                case ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP.NoDeducible:
                    this.StatusColor = "badge-danger";
                    break;
                case ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP.DeudoresDiversos:
                    this.StatusColor = "badge-danger";
                    break;
                case ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP.Complete:
                    this.StatusColor = "badge-primary";
                    break;
            }

            foreach (var user in T.Trav_re_User_Item)
            {
                var iu = new Trav_re_User_ItemVM(user);
                iu.Aut = iu.UserId == CurrentUserId ? true : false;
                this.ItemUser.Add(iu);
            }
            foreach (var Log in T.Trav_Log)
            {
                this.ItemLog.Add(new Trav_LogVM(Log));
            }
            foreach (var inv in T.Trav_re_Invoice_Item)
            {
                this.ItemInvoices.Add(new Trav_re_Invoice_ItemVM(inv));
            }
        }
    }


    public class Trav_LogVM
    {
        public Trav_LogVM() { }

        public string User { get; set; }

        public string StatusName { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP Status { get; set; }

        public string Comments { get; set; }
        public DateTime Date { get; set; } 


        public Trav_LogVM(Trav_Log T)
        {
            this.User = T.User.FullName;
            this.Status = T.Status;
            this.StatusName = T.Status.GetDisplayName();
            this.Comments = T.Comments;
            this.Date = T.Created_Date;

        }
    }
    public class Trav_re_User_ItemVM
    {
        public Trav_re_User_ItemVM() { }

        public int UserId { get; set; }
        public string User { get; set; } 

        public string StatusName { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TravItemReject Status { get; set; }

        public decimal Total { get; set; }
        public bool cancel { get; set; }
        public bool Aut { get; set; }

        public Trav_re_User_ItemVM(Trav_re_User_Item T)
        {
            this.UserId = T.Admin_UserId_FK;
            this.User = T.User.FullName;
            this.Status = T.Status;
            this.StatusName = T.Status.GetDisplayName();
            this.Total = T.Total;
            this.cancel = true;
            if(T.Admin_UserId_FK == T.Trav_Item.Trav_Card.Admin_UserId_FK)
                this.cancel = false;
        }
    } 
    public class Trav_re_Invoice_ItemVM
    {
        public Trav_re_Invoice_ItemVM() { }

        public int InvID { get; set; }
        public decimal Total { get; set; }
        public string ProviderRFC { get; set; }
        public string ProviderName { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalInv { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Currency { get; set; }
        public string TravItemReject { get; set; }
        public string TypeRegion { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public string StatusName { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TravItemReject Status { get; set; }

        public List<Trav_InvoiceFileVM> Files { get; set; }

    public Trav_re_Invoice_ItemVM(Trav_re_Invoice_Item T)
        {
            this.InvID = T.Trav_InvoiceId_FK;
            this.ProviderRFC = T.Trav_Invoice.ProviderRFC;
            this.ProviderName = T.Trav_Invoice.ProviderName;
            this.TotalInv = T.Trav_Invoice.Total;
            this.Subtotal = T.Trav_Invoice.Subtotal;
            this.ExchangeRate = T.Trav_Invoice.ExchangeRate;
            this.Currency = T.Trav_Invoice.Currency.Code;
            this.TravItemReject = T.Trav_Invoice.TravItemReject.GetDisplayName();
            this.TypeRegion = T.Trav_Invoice.TypeRegion.GetDisplayName();
            this.Folio = T.Trav_Invoice.Folio;
            this.UUID = T.Trav_Invoice.UUID;
            this.Status = T.Trav_Invoice.TravItemReject;
            this.StatusName = T.Trav_Invoice.TravItemReject.GetDisplayName();
            this.InvoiceDate = T.Trav_Invoice.InvoiceDate; 
            this.Total = T.Total;
            this.Files = new List<Trav_InvoiceFileVM>();
            foreach (var f in T.Trav_Invoice.Trav_Invoice_File)
            {
                Files.Add(new Trav_InvoiceFileVM(f));
            }
        }
    }

    public class Trav_InvoiceFileVM
    {
        public Trav_InvoiceFileVM() { }

        public string URL { get; set; }
        public string Name { get; set; } 

        public Trav_InvoiceFileVM(Trav_Invoice_File T)
        { 
            this.URL = "~/Files/" + T.Trav_Invoice.Cat_CompanyId_FK + "/" + "AMEX" + "/" + T.Trav_Invoice.Trav_re_Invoice_Item.FirstOrDefault().Trav_Item.Trav_Card.NoAccount + "/" + T.Trav_Invoice.Trav_re_Invoice_Item.FirstOrDefault().Trav_Item.Folio +  "/" + T.Name;
            this.Name = T.Name;
        }
    }
}