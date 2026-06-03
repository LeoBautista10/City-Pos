using ITNS.ERP.Web.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class LogisticVM : IValidatableObject
    {
        public LogisticVM()
        {
            FromCalendar = false;
            Week = false;
            this.ProblemIMP = false;
            this.NextAction = new List<NextActionVM>();
            this.PikingList = new List<int>();
            this.SaleList = new List<int>();
            this.Transfer = new List<int>();
            this.LogDestiny = new List<LogDestinyVM>();
            this.IsWarehouse = 1;
        }

        #region Logistic

        public int Id { get; set; }
        public bool FromCalendar { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? CustomBrokerId { get; set; }
        public string POFolio { get; set; }
        public string OVFolio { get; set; }
        public int OVId { get; set; }
        public string INCPOFolio { get; set; }
        public int? TypeLogisticId { get; set; }
        public int? UserManagerId { get; set; }
        public string TypeLogistic { get; set; }
        public int? CargoShipOriId { get; set; }
        public string CargoShipOri { get; set; }
        public int? CargoShipDesId { get; set; }
        public string CargoShipDes { get; set; }
        public bool Week { get; set; }
        public DateTime? ETD_WS { get; set; }
        public DateTime? ETDDate { get; set; }

        public bool ETAWeek { get; set; }
        public DateTime? ETA_WS { get; set; }
        public DateTime? ETADate { get; set; }
        public string S_ETDDate { get; set; }
        public string S_ETADate { get; set; }
        public DateTime? ATDDate { get; set; }
        public DateTime? ATADate { get; set; }
        public string S_ATDDate { get; set; }
        public string S_ATADate { get; set; }
        public int? NavieraId { get; set; }
        public string Naviera { get; set; }

        public bool ProblemIMP { get; set; }
        public string CommentProblemIMP { get; set; }
        public string WarehouseName { get; set; }
        public string ArticleName { get; set; }
        public string ArticleCode { get; set; }

        public string Comment { get; set; }
        public decimal? Custody { get; set; }
        public string Container { get; set; }
        public string BL { get; set; }
        public string Booking { get; set; }
        public string Seal_numbers { get; set; }
        public List<string> ObservationsFilesLog { get; set; }
        public List<int> TypeFile { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public List<LogisticFileVM> LogisticFile { get; set; }
        public string Provider { get; set; }
        public string AProvider { get; set; }
        public DateTime ReqDate { get; set; }
        public string S_ReqDate { get; set; }
        public bool Demora { get; set; }
        public bool POCacel { get; set; }
        public bool Product { get; set; }
        public int SaveAndSend { get; set; }
        #endregion

        public bool National_Terr { get; set; }
        public int? Cat_ProviderId_FK { get; set; }
        public string Destiny { get; set; }
        public decimal Cost { get; set; }

        public string usermanager { get; set; }
        public bool Recibed { get; set; }

        public bool Notification { get; set; }
        public string buyerName { get; set; }
        public int? BuyerId_FK { get; set; }
         
        #region Origen
        public int? OR_WarehouseId_FK { get; set; }
        public int? OR_CountryId_FK { get; set; }
        public int? OR_StateId_FK { get; set; }
        public int? OR_CityId_FK { get; set; }
        public string OR_Street { get; set; }
        public string OR_OutdoorNumber { get; set; }
        public string OR_InteriorNumber { get; set; }
        public string OR_ReferenceStreet { get; set; }
        public string OR_Colony { get; set; }
        public string OR_PostalCode { get; set; }
        public string OR_FullAddres { get; set; }
        #endregion

        #region Destino
        public int? DES_CountryId_FK { get; set; }
        public int? DES_StateId_FK { get; set; }
        public int? DES_CityId_FK { get; set; }
        public string DES_Street { get; set; }
        public string DES_OutdoorNumber { get; set; }
        public string DES_InteriorNumber { get; set; }
        public string DES_ReferenceStreet { get; set; }
        public string DES_Colony { get; set; }
        public string DES_PostalCode { get; set; }
        public string DES_FullAddres { get; set; }
        #endregion
         
        public decimal? Qyt_Box { get; set; }
        public decimal? DistancyKM { get; set; }
        public string UM_SAT { get; set; }
        public int IsWarehouse { get; set; }
        public List<int> PikingList { get; set; }
        public List<int> Transfer { get; set; }
        public List<int> SaleList { get; set; }
        public List<LogDestinyVM> LogDestiny { get; set; }

        public DateTime? Date_Delivery { get; set; }
        public DateTime? Date_OVCommimet { get; set; }
        public DateTime? Date_DeliveryReal { get; set; }

        public DateTime? RequeridDate { get; set; }
        public string Description { get; set; }

        public List<NextActionVM> NextAction { get; set; }
        public List<NextActionVM> Log { get; set; }

        public LogisticVM(Model.Logistic log, bool ETA, int Week)
        {
            this.WarehouseName = log.PurchaseOrder.Warehouse.Name;
            this.ProblemIMP = log.ProblemIMP;
            this.CommentProblemIMP = log.CommentProblemIMP;
            this.Demora = false;
            this.Recibed = true;
            this.Id = log.Id;
            this.Product = log.PurchaseOrder.ArticleService;
            this.PurchaseOrderId = log.PO_PurchaseOrderId_FK;
            this.TypeLogisticId = log.Cat_TypeLogisticId_FK;
            this.CargoShipOriId = log.Cat_CargoShip_CId_FK;
            this.CargoShipDesId = log.Cat_CargoShip_DId_FK;
            this.INCPOFolio = log.PurchaseOrder.PurchaseOrderExternal_INC?.Folio.ToString();
            this.Week = log.Week;
            this.ETD_WS = log.ETD_WS;
            this.ETDDate = log.ETD;

            this.ETAWeek = log.ETAWeek;
            this.ETA_WS = log.ETA_WS;
            this.ETADate = log.ETA;

            this.ATDDate = log.ATD;
            this.ATADate = log.ATA;
            this.Comment = log.Comments;
            this.Container = log.Container;
            this.BL = log.BL;
            this.Booking = log.Booking;
            this.Seal_numbers = log.seal_numbers;

            this.POFolio = log.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder + log.PurchaseOrder.Folio;
            this.TypeLogistic = log.TypeLogistic.Name;
            this.StatusId = log.Sys_StatusId_FK;
            this.Status = log.Logistic_Status.Name;

            this.CargoShipOri = log.CargoShip_C == null ? "" : log.CargoShip_C.Name;
            this.CargoShipDes = log.CargoShip_D == null ? "" : log.CargoShip_D.Name;

            this.LogisticFile = new List<LogisticFileVM>();
            foreach (var f in log.Logistic_Files)
            {
                this.LogisticFile.Add(new LogisticFileVM(f));
            }

            this.S_ETDDate = log.ETD == null ? "" : log.ETD.Value.ToShortDateString();
            this.S_ETADate = log.ETA == null ? "" : log.ETA.Value.ToShortDateString();

            this.S_ATDDate = log.ATD == null ? "" : log.ATD.Value.ToShortDateString();
            this.S_ATADate = log.ATA == null ? "" : log.ATA.Value.ToShortDateString();

            this.Provider = log.PurchaseOrder.Provider.Name;
            this.AProvider = log.PurchaseOrder.Cat_Prodvider_CBId_FK == null ? "" : log.PurchaseOrder.Provider_CB.Name;
            this.ReqDate = log.PurchaseOrder.RequiredDate;
            this.S_ReqDate = log.PurchaseOrder.RequiredDate.ToShortDateString();
            this.NavieraId = log.Cat_NavieraId_FK;
            this.Naviera = log.Naviera == null ? "" : log.Naviera.Name;

            if (ETA)
            {
                if (log.Sys_StatusId_FK != 3 && this.ETADate < DateTime.Now)
                    this.Demora = true;
                else if (log.PurchaseOrder.Reception.Where(w => w.Cancel != true).Count() != 0)
                {
                    if (this.ETADate < log.PurchaseOrder.Reception.Where(w => w.Cancel != true).Max(s => s.Created_Date))
                        this.Demora = true;
                }
            }
            else
            {
                if (log.Sys_StatusId_FK != 3 && this.ETDDate < DateTime.Now)
                    this.Demora = true;
                else if (log.PurchaseOrder.Reception.Where(w => w.Cancel != true).Count() != 0)
                {
                    if (this.ETDDate < log.PurchaseOrder.Reception.Where(w => w.Cancel != true).Max(s => s.Created_Date))
                        this.Demora = true;
                }
            }

            this.POCacel = log.PurchaseOrder.Sys_PurchaseStatusId_FK == 4 ||
                           log.PurchaseOrder.Sys_PurchaseStatusId_FK == 26 ? true : false;

            this.National_Terr = log.National_Terr;
            this.Cat_ProviderId_FK = log.Cat_ProviderId_FK;
            this.Destiny = log.Destiny;
            this.Cost = log.Cost;

            if (log.PurchaseOrder.Sale.Count() != 0)
            {
                var Sale = log.PurchaseOrder.Sale.FirstOrDefault();

                if (this.Destiny == "" || this.Destiny == null)
                {
                    this.National_Terr = true;
                    this.Destiny = string.Format("{0}", Sale.CustomerShipTo.FullAddres);
                }
                this.OVFolio = string.Format("{0}{1}", log.PurchaseOrder.Company.CompanyStartFolio.PrefixSale, Sale.Folio);
                this.OVId = Sale.Id;
                this.Date_OVCommimet = Sale.CommitmentDate;
            }
            this.UserManagerId = log.UserManager_Id_FK;

            if (log.UserManager != null)
                this.usermanager = log.UserManager.FullName;

            this.Notification = false;
            if (Week != 0 && log.ETA != null && (log.Sys_StatusId_FK == 2 || log.Sys_StatusId_FK == 4))
            {
                int Days = Week * 7;
                DateTime Datenotification = log.ETA.Value.AddDays(-Days);
                if (Datenotification < DateTime.Now)
                    this.Notification = true;
            }

            this.BuyerId_FK = log.Cat_BuyerId_FK;
            this.buyerName = log.Buyers == null ? "" : log.Buyers.Name;
            this.Date_Delivery = log.Date_Delivery;

            this.NextAction = new List<NextActionVM>();
            foreach (var a in log.PurchaseOrder.NextAction)
            {
                this.NextAction.Add(new NextActionVM(a));
            }


            this.Log = new List<NextActionVM>();
            foreach (var a in log.LogisticLog)
            {
                this.Log.Add(new NextActionVM(a));
            }

            this.Qyt_Box = log.Qyt_Box;
            this.DistancyKM = log.DistancyKM;
            this.UM_SAT = log.UM_SAT;
            this.OR_WarehouseId_FK = log.OR_WarehouseId_FK;
            this.OR_CityId_FK = log.OR_CityId_FK;
            if (this.OR_CityId_FK != null)
            {
                this.OR_StateId_FK = log.OR_City.Cat_StateId_FK;
                this.OR_CountryId_FK = log.OR_City.State.Cat_CountryId_FK;
            }
            this.OR_Street = log.OR_Street;
            this.OR_OutdoorNumber = log.OR_OutdoorNumber;
            this.OR_InteriorNumber = log.OR_InteriorNumber;
            this.OR_ReferenceStreet = log.OR_ReferenceStreet;
            this.OR_Colony = log.OR_Colony;
            this.OR_PostalCode = log.OR_PostalCode;
            this.OR_FullAddres = log.OR_FullAddres;

            this.LogDestiny = new List<LogDestinyVM>();

            foreach (var i in log.Logistic_Destiny)
            {
                this.LogDestiny.Add(new LogDestinyVM(i));
            }

            if (log.Sys_StatusId_FK == 5)
            {
                if (log.PurchaseOrder.Provider_CB != null)
                    if (log.PurchaseOrder.ETD_W && log.PurchaseOrder.Provider_CB.ProviderLogistic.Where(w => w.TypeLogistic.Day != 0).Count() != 0)
                    {
                        if (!log.PurchaseOrder.ETA_W)
                        {
                            var DAY = log.PurchaseOrder.Provider_CB.ProviderLogistic.Where(w => w.TypeLogistic.Day != 0).FirstOrDefault().TypeLogistic.Day;
                            this.ETAWeek = true;
                            this.ETA_WS = log.PurchaseOrder.ETD_S.Value.AddDays(DAY); 
                            this.ETADate = log.PurchaseOrder.ETD_E.Value.AddDays(DAY);
                        }
                    }
            }


            var A = log.PurchaseOrder.PurchaseOrderItem.OrderByDescending(o => o.Quantity).FirstOrDefault().Article; 
            this.ArticleName = A.Code+" | "+ A.Name;
            this.ArticleCode = A.Code;
            this.Custody = log.Custody;
        }

        public LogisticVM(Model.PurchaseOrder PurchaseOrder)
        {
            this.WarehouseName = PurchaseOrder.Warehouse.Name;
            this.ProblemIMP = false;
            this.CommentProblemIMP = "";
            this.NextAction = new List<NextActionVM>();
            this.Notification = false;
            this.Demora = false;
            this.Id = 0;
            this.PurchaseOrderId = PurchaseOrder.Id;
            this.INCPOFolio = PurchaseOrder.PurchaseOrderExternal_INC?.Folio.ToString();
            this.ETADate = PurchaseOrder.RequiredDate;
            this.Recibed = PurchaseOrder.Received == null ? false : PurchaseOrder.Received.Value;
            if (this.Recibed == true)
                this.StatusId = 1;
            this.POFolio = PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder + PurchaseOrder.Folio;


            this.S_ETADate = PurchaseOrder.RequiredDate.ToShortDateString();
            this.Provider = PurchaseOrder.Provider.Name;
            this.AProvider = PurchaseOrder.Cat_Prodvider_CBId_FK == null ? "" : PurchaseOrder.Provider_CB.Name;
            this.ReqDate = PurchaseOrder.RequiredDate;
            this.S_ReqDate = PurchaseOrder.RequiredDate.ToShortDateString();

            if (this.ETADate < DateTime.Now)
                this.Demora = true;
            else if (PurchaseOrder.Reception.Where(w => w.Cancel != true).Count() != 0)
            {
                if (this.ETADate < PurchaseOrder.Reception.Where(w => w.Cancel != true).Max(s => s.Created_Date))
                    this.Demora = true;
            }

            this.POCacel = PurchaseOrder.Sys_PurchaseStatusId_FK == 4 ||
                           PurchaseOrder.Sys_PurchaseStatusId_FK == 26 ? true : false;


            if (PurchaseOrder.Sale.Count() != 0)
            {
                var Sale = PurchaseOrder.Sale.FirstOrDefault();
                if (this.Destiny == "" || this.Destiny == null)
                {
                    this.National_Terr = true;
                    this.Destiny = string.Format("{0}", Sale.CustomerShipTo.FullAddres);
                }
                this.OVFolio = string.Format("{0}{1}", PurchaseOrder.Company.CompanyStartFolio.PrefixSale, Sale.Folio);
            }

            var A = PurchaseOrder.PurchaseOrderItem.OrderByDescending(o => o.Quantity).FirstOrDefault().Article;
            this.ArticleName = A.Code + " | " + A.Name;
            this.ArticleCode = A.Code;

            this.Week = PurchaseOrder.ETD_W;
            this.ETAWeek = PurchaseOrder.ETA_W;

            this.ETD_WS = PurchaseOrder.ETD_S; 
            this.ETDDate = PurchaseOrder.ETD_E;

            this.ETA_WS = PurchaseOrder.ETA_S;
            this.ETADate = PurchaseOrder.ETA_E;

            if (PurchaseOrder.Provider_CB != null)
                if (PurchaseOrder.ETD_W && PurchaseOrder.Provider_CB.ProviderLogistic.Where(w => w.TypeLogistic.Day != 0).Count() != 0)
                { 
                    if (!PurchaseOrder.ETA_W)
                    {
                        var DAY = PurchaseOrder.Provider_CB.ProviderLogistic.Where(w=> w.TypeLogistic.Day!=0).FirstOrDefault().TypeLogistic.Day;
                        this.ETAWeek = true;
                        this.ETA_WS = PurchaseOrder.ETD_S.Value.AddDays(DAY);
                        
                        this.ETADate = PurchaseOrder.ETD_E.Value.AddDays(DAY);
                    }
                }

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new LogisticVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}