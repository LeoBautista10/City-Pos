using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Sales.Logistic;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Logistic
{
    public class SaleLogiticVM
    {
        public SaleLogiticVM() { }

        public int SaleId { get; set; }
        public int Id { get; set; }

        public string Week { get; set; }
        public int StatusSaleId { get; set; }
        public bool? StatusSale { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public int? CustomerShipToId { get; set; }
        public string CustomerShipTo { get; set; }
        public string Folio { get; set; }
        public string PurchaseOrder { get; set; }
        public string ArticleName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string UM { get; set; }


        public DateTime? DateOrder { get; set; }
        public string Seller { get; set; }
        public int? SellerId { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public string CompanyRFC { get; set; }
        public int? PaymentTermId { get; set; }
        public string PaymentTerm { get; set; }
        public DateTime? CommitmentDate { get; set; }
        public decimal? Total { get; set; }
        public int TypeSaleId { get; set; }
        public bool AutCreditLimit { get; set; }

        public string TimeStart { get; set; }

        public DateTime? ProgramLoadDate { get; set; }
        public string Carrier { get; set; }
        public string Driver { get; set; }
        public string Comment { get; set; }
        public string NoCita { get; set; }

        public string Invoice { get; set; }
        public decimal? BoxSend { get; set; }
        public decimal? KgSend { get; set; }
        public decimal? KgForBox { get; set; }
        public decimal? BoxRecibed { get; set; }
        public decimal? KgRecibed { get; set; }
        public string Label { get; set; }
        public LogisticOVStatus Status { get; set; }
        public int Status_Id { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }

        public int? FolioAcuse { get; set; }
        public DateTime? DateOfReceipt { get; set; }
        public decimal? Box { get; set; }
        public decimal? Kg { get; set; }
        public decimal? CostAcuse { get; set; }

        public bool File { get; set; }=false;
        public LogisticAcuseStatus? StatusAcuseId { get; set; }
        public string ShipTo { get; set; }
        public string Code { get; set; }


        public SaleLogiticVM(Model.SaleItem s)
        {
            this.SaleId = s.SA_SaleId_FK;
            Id = s.Id;
            Folio = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixSale, s.Sale.Folio);
            PurchaseOrder = s.Sale.PurchaseOrder;
            AutCreditLimit = s.Sale.AutCreditLimit;
            DateOrder = s.Created_Date;
            Seller = s.Sale.User_Seller == null ? "" : s.Sale.User_Seller.FullName;
            SellerId = s.Sale.SellerId_FK;
            StatusSaleId = s.Sale.SA_StatusId_FK;
            TypeSaleId = s.Sale.Sys_TypeSaleId_FK;
            CurrencyId = s.Sale.Cat_CurrencyId_FK;
            Currency = s.Sale.Currency.Code;
            CompanyRFC = s.Sale.Company.RFC;
            CustomerId = s.Sale.Cat_CustomerId_FK;
            Customer = s.Sale.Customer.Name;
            CustomerShipToId = s.Sale.Cat_CustomerShipToId_FK;
            CustomerShipTo = s.Sale.CustomerShipTo.Name;
            PaymentTermId = s.Sale.Cat_PaymentTermsId_FK;
            PaymentTerm = s.Sale.PaymentTerms.Name;
            CommitmentDate = s.Sale.CommitmentDate;
            Total = s.Quantity * s.UnitPrice;
            ArticleName = s.Article.Name;
            Code = s.Article.Code;
            Quantity = s.Quantity;
            UnitPrice = s.UnitPrice;
            UM = s.UnitOfMeasure.Code;
            Week = numeroSemana(s.Sale.Created_Date).ToString();

            if (s.LogisticOVProgram.Count>0)
            {
                var Lo = s.LogisticOVProgram.FirstOrDefault();
                ProgramLoadDate = Lo.ProgramLoadDate;
                Carrier = Lo.Carrier;
                Driver = Lo.Driver;
                Comment = Lo.Comment;
                Status = Lo.Status;
                NoCita = Lo.NoCita;
                BoxSend = Lo.BoxSend;
                KgSend = Lo.KgSend;
            }

            Status_Color = StatusColor(Status);
            Status_Name = StatusName(Status);
            Status_Id = Convert.ToInt32(Status);

            if (s.LogisticAcuse.Count != 0)
            {
                var LO = s.LogisticAcuse.FirstOrDefault();
                FolioAcuse = LO.Folio;
                DateOfReceipt = LO.DateOfReceipt;
                Box = LO.Box;
                Kg = LO.Kg;
                CostAcuse = LO.Cost;
                StatusAcuseId = LO.Status;
            }
            if (s.LogisticAcuseFiles.Count != 0)
                this.File = true;

            this.ShipTo = s.Sale.CustomerShipTo.Name;

            if (Status == 0)
                this.ProgramLoadDate = s.RequiredDate;


            //if (s.PickingListItem.Count > 0)
            //{
            //   var PickingItem= s.PickingListItem.FirstOrDefault();

            //    decimal costGral = 0, quantityGral = 0; ;

            //    foreach (var lot in PickingItem.PickingListItemLot)
            //    {
            //        var LotParent = Utilities.GetLotItemParent(lot.Warehouse_LotItem);

            //        if (LotParent.ReceptionItem.Any())
            //        {
            //           decimal UnitCost= LotParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.UnitCost;
            //            costGral += UnitCost;
            //            decimal ToReceive= LotParent.ReceptionItem.FirstOrDefault().ToReceive;
            //            quantityGral += ToReceive;
            //        }
            //    }
                

            //}
         
        }

        int numeroSemana(DateTime time)
        {
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        string StatusName(LogisticOVStatus Status)
        {
            switch (Status)
            {
                case LogisticOVStatus.Programada:
                    return Resource.Programmed;
                case LogisticOVStatus.Cargada:
                    return Resource.Loaded;
                case LogisticOVStatus.Enviada:
                    return Resource.Sending;
                case LogisticOVStatus.Rechazo:
                    return Resource.Rejected;
                case LogisticOVStatus.Recibido:
                    return Resource.Received;
                case LogisticOVStatus.ReProgramada:
                    return "Re programada";
                default:
                    return Resource.Pending2;
            }
        }
        string StatusColor(LogisticOVStatus Status)
        {
            switch (Status)
            {
                case LogisticOVStatus.Programada:
                    return "badge-warning";
                case LogisticOVStatus.Cargada:
                    return "badge-info";
                case LogisticOVStatus.Enviada:
                    return "badge-primary";
                case LogisticOVStatus.Rechazo:
                    return "badge-danger";
                case LogisticOVStatus.Recibido:
                    return "badge-success";
                case LogisticOVStatus.ReProgramada:
                    return "badge-warning";
                default:
                    return "badge-secondary";
            }
        }
    }
}