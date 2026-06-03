using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderExternalVM
    {
        public int? Id { get; set; }
        public int Folio { get; set; }
        public string FolioOriginal { get; set; }

        public string ContractDate { get; set; }
        public string BookingsTrafficDepartment { get; set; }
        public string PurchasescPrintSymb { get; set; }
        public string PurchaseIncotermCode { get; set; }
        public string DealCardLine { get; set; }
        public decimal CasesLoaded { get; set; }
        public decimal NetWeightLoaded { get; set; }
        public string NetWeightLoadedUnit { get; set; }
        public decimal PurchasePrice { get; set; }
        public string PurchasePriceUnit { get; set; }
        public decimal PurchaseQuantity { get; set; }
        public string PurchaseQuantityUnit { get; set; }

        public bool Used { get; set; }
        public int Cat_CompanyId { get; set; }
        public bool Active { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? DateUsed { get; set; }
        public bool IncPO { get; set; }
        public PurchaseOrderExternalVM(Model.PurchaseOrderExternal P) 
        {
            this.Id = P.Id;
            this.Folio = P.Folio;
            this.FolioOriginal = P.FolioOriginal;
            this.ContractDate = P.ContractDate;
            this.BookingsTrafficDepartment = P.BookingsTrafficDepartment;
            this.PurchasescPrintSymb = P.PurchasescPrintSymb;
            this.PurchaseIncotermCode = P.PurchaseIncotermCode;
            this.DealCardLine = P.DealCardLine;
            this.CasesLoaded = P.CasesLoaded;
            this.NetWeightLoaded = P.NetWeightLoaded;
            this.NetWeightLoadedUnit = P.NetWeightLoadedUnit;
            this.PurchasePrice = P.PurchasePrice;
            this.PurchasePriceUnit = P.PurchasePriceUnit;
            this.PurchaseQuantity = P.PurchaseQuantity;
            this.PurchaseQuantityUnit = P.PurchaseQuantityUnit;

            this.Used = P.Used;
            this.Cat_CompanyId = P.Cat_CompanyId_FK;
            this.Active = P.Active;
            this.CreatedDate = P.Created_Date;
            this.DateUsed = P.Modified_Date;
            this.IncPO = P.INC_PO;

        }

        public PurchaseOrderExternalVM() { }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>
            {
                [MemberInfoGetting.GetMemberName(() => this.FolioOriginal)] = Resource.Folio,
                [MemberInfoGetting.GetMemberName(() => this.ContractDate)] = "ContractDate",
                [MemberInfoGetting.GetMemberName(() => this.BookingsTrafficDepartment)] = "BookingsTrafficDepartment",
                [MemberInfoGetting.GetMemberName(() => this.PurchasescPrintSymb)] = "PurchasescPrintSymb",
                [MemberInfoGetting.GetMemberName(() => this.PurchaseIncotermCode)] = "PurchaseIncotermCode",
                [MemberInfoGetting.GetMemberName(() => this.DealCardLine)] = "DealCardLine",
                [MemberInfoGetting.GetMemberName(() => this.CasesLoaded)] = "CasesLoaded",
                [MemberInfoGetting.GetMemberName(() => this.NetWeightLoaded)] = "NetWeightLoaded",
                [MemberInfoGetting.GetMemberName(() => this.NetWeightLoadedUnit)] = "NetWeightLoadedUnit",
                [MemberInfoGetting.GetMemberName(() => this.PurchasePrice)] = "PurchasePrice",
                [MemberInfoGetting.GetMemberName(() => this.PurchasePriceUnit)] = "PurchasePriceUnit",
                [MemberInfoGetting.GetMemberName(() => this.PurchaseQuantity)] = "PurchaseQuantity",
                [MemberInfoGetting.GetMemberName(() => this.PurchaseQuantityUnit)] = "PurchaseQuantityUnit",
                //MemberInfoGetting.GetMemberName(() => this.Importation)] = Resource.Import,
                // [MemberInfoGetting.GetMemberName(() => this.Truck)] = Resource.Truck,
                //   [MemberInfoGetting.GetMemberName(() => this.Seller)] = Resource.Seller
            };
            return Dic;
        }
    }
}