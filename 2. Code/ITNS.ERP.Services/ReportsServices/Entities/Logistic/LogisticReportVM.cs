using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Logistic
{
    public class LogisticReportVM
    {
        public string Status { get; set; }
        public bool OnTime { get; set; }
        public string PO_Folio { get; set; }
        public string Item { get; set; }
        public string ItemCode { get; set; }
        public string INC_PO { get; set; }
        public string SalesOrder { get; set; }
        public DateTime? SO_CommitmentDate { get; set; }
        public string CustomsAgent { get; set; }
        public DateTime RequiredDate { get; set; }
        public string Provider { get; set; }
        public string TypeLogistic { get; set; }
        public string PortOrigin { get; set; }
        public bool Week_ETD { get; set; }

        public DateTime? ETD_Start { get; set; }
        public DateTime? ETD_End { get; set; }
        public DateTime? ATD { get; set; }
        public string Naviera { get; set; }
        public string PortDestination { get; set; }
        public bool ETAWeek { get; set; }
        public DateTime? ETA_Start { get; set; }
        public DateTime? ETA { get; set; }
        public DateTime? ATA { get; set; }
        public string Container { get; set; }
        public string BL { get; set; }
        public string Booking { get; set; }
        public string Seal_numbers { get; set; }
        public string Destination { get; set; }
        public string UserManager { get; set; }
        public string LC_INC { get; set; }
        public string Comment { get; set; }
        public DateTime? Date_Delivery { get; set; }
        public string ImportProblems { get; set; }

        public LogisticReportVM(Model.Logistic log)
        {

            this.ImportProblems = log.CommentProblemIMP;
            this.OnTime = false;
            this.INC_PO = log.PurchaseOrder.PurchaseOrderExternal_INC?.Folio.ToString();
            this.Week_ETD = log.Week;
            this.ETD_Start = log.ETD_WS;
            this.ETD_End = log.ETD;
            this.ETAWeek = log.ETAWeek;
            this.ETA_Start = log.ETA_WS;
            this.ETA = log.ETA;
            this.ATD = log.ATD;
            this.ATA = log.ATA;
            this.Comment = log.Comments;
            this.Container = log.Container;
            this.BL = log.BL;
            this.Booking = log.Booking;
            this.Seal_numbers = log.seal_numbers;
            this.PO_Folio = log.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder + log.PurchaseOrder.Folio;
            this.TypeLogistic = log.TypeLogistic.Name;
            this.PortOrigin = log.CargoShip_C == null ? "" : log.CargoShip_C.Name;
            this.PortDestination = log.CargoShip_D == null ? "" : log.CargoShip_D.Name;
            this.Provider = log.PurchaseOrder.Provider.Name;
            this.CustomsAgent = log.PurchaseOrder.Cat_Prodvider_CBId_FK == null ? "" : log.PurchaseOrder.Provider_CB.Name;
            this.RequiredDate = log.PurchaseOrder.RequiredDate;
            this.Naviera = log.Naviera == null ? "" : log.Naviera.Name;
            if (log.Sys_StatusId_FK != 3 && this.ETA < DateTime.Now)
                this.OnTime = true;
            else if (log.PurchaseOrder.Reception.Where(w => w.Cancel != true).Count() != 0)
            {
                if (this.ETA < log.PurchaseOrder.Reception.Where(w => w.Cancel != true).Max(s => s.Created_Date))
                    this.OnTime = true;
            }

            this.Destination = log.Destiny;
            if (log.PurchaseOrder.Sale.Count() != 0)
            {
                var Sale = log.PurchaseOrder.Sale.FirstOrDefault();

                if (this.Destination == "" || this.Destination == null)
                    this.Destination = string.Format("{0}", Sale.CustomerShipTo.FullAddres);

                this.SalesOrder = string.Format("{0}{1}", log.PurchaseOrder.Company.CompanyStartFolio.PrefixSale, Sale.Folio);

                this.SO_CommitmentDate = Sale.CommitmentDate;
            }

            var A = log.PurchaseOrder.PurchaseOrderItem.OrderByDescending(o => o.Quantity).FirstOrDefault().Article;
            this.Item = A.Name;
            this.ItemCode = A.Code;
            bool POCacel = log.PurchaseOrder.Sys_PurchaseStatusId_FK == 4 ||
                         log.PurchaseOrder.Sys_PurchaseStatusId_FK == 26;
            if (POCacel==false)
            {
                
                switch (log.Sys_StatusId_FK)
                {
                    case 1:
                        Status = "Completa";
                        break;
                    case 2:
                        Status = "Operación";
                        break;
                    case 3:
                        Status = "Cancelado";
                        break;
                    case 4:
                        Status = "Distribución directa";
                        break;
                    case 5:
                        Status = "Pendiente";
                        break;
                    default:
                        Status = "Error, status nuevo, contactar a soporte";
                        break;
                        

                }
            }
            else
                Status = "Orden de compra cancelado";

            this.UserManager = log.UserManager?.FullName;
            this.LC_INC = log.Buyers?.Name;
        }

        public LogisticReportVM(Model.PurchaseOrder PurchaseOrder)
        {
            
            this.ImportProblems = "";
            this.OnTime = false;
            
            this.INC_PO = PurchaseOrder.PurchaseOrderExternal_INC?.Folio.ToString();
            this.ETA = PurchaseOrder.RequiredDate;

            if ((PurchaseOrder.Received != null && PurchaseOrder.Received.Value) == true)
                this.Status = "Completa";
            else
                this.Status = "Pendiente";

            this.PO_Folio = PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder + PurchaseOrder.Folio;


           
            this.Provider = PurchaseOrder.Provider.Name;
            
            this.RequiredDate = PurchaseOrder.RequiredDate;
            

            if (this.ETA < DateTime.Now)
                this.OnTime = true;

            else if (PurchaseOrder.Reception.Where(w => w.Cancel != true).Count() != 0)
            {
                if (this.ETA_Start < PurchaseOrder.Reception.Where(w => w.Cancel != true).Max(s => s.Created_Date))
                    this.OnTime = true;
            }

 


            if (PurchaseOrder.Sale.Count() != 0)
            {
                var Sale = PurchaseOrder.Sale.FirstOrDefault();
                this.Destination = string.Format("{0}", Sale.CustomerShipTo.FullAddres);
                this.SalesOrder = string.Format("{0}{1}", PurchaseOrder.Company.CompanyStartFolio.PrefixSale, Sale.Folio);
            }

            var A = PurchaseOrder.PurchaseOrderItem.OrderByDescending(o => o.Quantity).FirstOrDefault().Article;
            this.ItemCode = A.Code;
           this.Item=A.Name;

            
            this.ETAWeek = PurchaseOrder.ETA_W;

            this.ETD_Start = PurchaseOrder.ETD_S;
            this.ETD_End = PurchaseOrder.ETD_E;

            this.ETA_Start = PurchaseOrder.ETA_S;
            this.ETA = PurchaseOrder.ETA_E;

            if (PurchaseOrder.Provider_CB != null)
                if (PurchaseOrder.ETD_W && PurchaseOrder.Provider_CB.ProviderLogistic.Where(w => w.TypeLogistic.Day != 0).Count() != 0)
                {
                    if (!PurchaseOrder.ETA_W)
                    {
                        var DAY = PurchaseOrder.Provider_CB.ProviderLogistic.Where(w => w.TypeLogistic.Day != 0).FirstOrDefault().TypeLogistic.Day;
                        this.ETAWeek = true;
                        this.ETA_Start = PurchaseOrder.ETD_S.Value.AddDays(DAY);

                        this.ETA = PurchaseOrder.ETD_E.Value.AddDays(DAY);
                    }
                }
        }
    }
}
