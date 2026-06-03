using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class PurchasesKPIVM
    {
        public string Warehouse { get; set; }
        public string PurchaseOrder { get; set; }
        public DateTime PurchaseOrder_Date { get; set; }
        public DateTime PurchaseOrder_AuthorizationDate { get; set; }
        public DateTime PurchaseOrder_RequiredDate { get; set; }
        public string Provider { get; set; }
        public string Reception { get; set; }
        public DateTime Reception_Date { get; set; }
        public decimal Quantity { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Cost { get; set; }
        public bool OnTime { get; set; }
        public decimal DelayDays { get; set; }
        public int RankDelayDays { get; set; }
        
        public DateTime DateRequisiscion { get; set; }
        public string FolioRequicision { get; set; }
        public int TiempoEntrega { get; set; }
        public decimal TiempoRequerido { get; set; }
        public string DepartmentRequired { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime FechReqPlanta { get; set; }
        public bool OntimePRD { get; set; }
        public decimal OntimePRD_Val { get; set; }
        public bool OntimePurchase { get; set; }
        public decimal OntimePO_val { get; set; }
        public int RequisitionId { get; set; }
        public int DepartamentId { get; set; }
        public int ProductId { get; set; }
        public bool Overstock { get; set; }
        public int DaysAdvance { get; set; }

        public PurchasesKPIVM(Reception r, bool Add5Days = false)
        {
            this.Warehouse = string.Format("{0} | {1}"
                ,r.PurchaseOrder.Warehouse.Code
                ,r.PurchaseOrder.Warehouse.Name
                );
            this.PurchaseOrder = string.Format("{0}{1}"
                ,r.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                ,r.PurchaseOrder.Folio
                );
            this.PurchaseOrder_Date = r.PurchaseOrder.Created_Date;
            this.PurchaseOrder_AuthorizationDate = r.PurchaseOrder.PurchaseOrderHistorical.OrderByDescending(a => a.Created_Date).FirstOrDefault().Created_Date;

            if (Add5Days)
            {
                 DateTime Req_RequiredDate = r.PurchaseOrder.Quotation.RequisitionItem.OrderByDescending(a => a.Requisition.RequiredDate).FirstOrDefault().Requisition.RequiredDate;
                this.PurchaseOrder_RequiredDate = r.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Requisition.RequiredDate.AddDays(5);// Req_RequiredDate.AddDays(3);//r.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Requisition.RequiredDate;// r.PurchaseOrder.RequiredDate;
            }
            else
                this.PurchaseOrder_RequiredDate = r.PurchaseOrder.RequiredDate;

            //this.PurchaseOrder_RequiredDate =r.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Requisition.RequiredDate;// r.PurchaseOrder.RequiredDate;
            this.Provider = string.Format("{0} | {1}"
                ,r.PurchaseOrder.Provider.Code
                ,r.PurchaseOrder.Provider.Name
                );
            this.Reception = string.Format("{0}{1}"
                ,r.PurchaseOrder.Company.CompanyStartFolio.PrefixReception
                ,r.Folio
                );
            this.Reception_Date = r.Created_Date;
            this.Quantity = r.ReceptionItem.Sum(a => a.ToReceive);
            this.Cost = r.ReceptionItem.Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.Reception.ExchangeRate);
            this.ExchangeRate = r.ExchangeRate;

            TimeSpan DelayDays = this.Reception_Date.Trim(TimeSpan.TicksPerDay) - this.PurchaseOrder_RequiredDate.Trim(TimeSpan.TicksPerDay);
            if (DelayDays.TotalDays > 0)
            {
                this.OnTime = false;
                this.DelayDays = Convert.ToDecimal(DelayDays.TotalDays);
            }
            else
            {
                this.OnTime = true;
                this.DelayDays = 0;
             }

            if (this.DelayDays > 0)
            {
                decimal rank = this.DelayDays / 5;
                this.RankDelayDays=rank>0&&rank<0?1: int.Parse(Math.Round(rank).ToString()); 
            }
            else
                this.RankDelayDays = 0;
        }


      
        public PurchasesKPIVM( RequisitionItem rq, DateTime? DateReception)
        {
            this.RequisitionId = rq.Req_RequisitionId_FK;
            this.DepartamentId = rq.Requisition.Cat_DepartmentId_FK;
            this.ProductId = rq.Cat_ArticleId_FK==null?0:rq.Cat_ArticleId_FK.Value;

            this.FolioRequicision = string.Format("{0}{1}", rq.Requisition.Company.CompanyStartFolio.PrefixRequisition, rq.Requisition.Folio);
            this.DateRequisiscion = rq.Created_Date;
            this.TiempoEntrega = rq.Article.NumberDays==null?0:rq.Article.NumberDays.Value;
            this.PurchaseOrder_RequiredDate = rq.Requisition.RequiredDate;
            this.TiempoRequerido =Convert.ToDecimal( (this.PurchaseOrder_RequiredDate.Trim(TimeSpan.TicksPerDay) - this.DateRequisiscion.Trim(TimeSpan.TicksPerDay)).TotalDays);
            this.Code = rq.Article.Code;
            this.Description = rq.Article.Name;
            this.FechReqPlanta = rq.Requisition.RequiredDate;
            this.Reception_Date = DateReception==null? rq.PurchaseOrderItem.ReceptionItem.FirstOrDefault().Created_Date:DateReception.Value;



            if (this.TiempoEntrega <= (this.TiempoRequerido + 5))
            {
                this.OntimePRD = true;
                this.OntimePRD_Val = 100;
            }
            else
            {
                this.OntimePRD = false;
                this.OntimePRD_Val = 0;
            }

            this.DepartmentRequired = rq.Requisition.Department.Name;


            if (Reception_Date.Trim(TimeSpan.TicksPerDay) <= (FechReqPlanta.AddDays(5).Trim(TimeSpan.TicksPerDay)))
            {
                this.OntimePurchase = true;
                this.OntimePO_val = 100;
                TimeSpan DaysAdvance_local = this.FechReqPlanta.Trim(TimeSpan.TicksPerDay) - this.Reception_Date.Trim(TimeSpan.TicksPerDay);

                this.Overstock = (DaysAdvance_local.TotalDays >= 5);
                this.DaysAdvance = (this.Overstock ? int.Parse(DaysAdvance_local.TotalDays.ToString()) : 0);

            }
            else
            {
                this.OntimePurchase = false;
                this.OntimePO_val = 0;
            }

            this.Warehouse = string.Format("{0} | {1}"
                , rq.PurchaseOrderItem.PurchaseOrder.Warehouse.Code
                , rq.PurchaseOrderItem.PurchaseOrder.Warehouse.Name
                );
            this.PurchaseOrder = string.Format("{0}{1}"
                , rq.PurchaseOrderItem.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                , rq.PurchaseOrderItem.PurchaseOrder.Folio
                );
            this.PurchaseOrder_Date = rq.PurchaseOrderItem.PurchaseOrder.Created_Date;
            this.PurchaseOrder_AuthorizationDate = rq.PurchaseOrderItem.PurchaseOrder.PurchaseOrderHistorical.OrderByDescending(a => a.Created_Date).FirstOrDefault().Created_Date;


            //this.PurchaseOrder_RequiredDate = r.PurchaseOrder.RequiredDate;

            this.PurchaseOrder_RequiredDate = rq.Requisition.RequiredDate;
            this.Provider = string.Format("{0} | {1}"
                , rq.PurchaseOrderItem.PurchaseOrder.Provider.Code
                , rq.PurchaseOrderItem.PurchaseOrder.Provider.Name
                );
            this.Reception = string.Format("{0}{1}"
                , rq.PurchaseOrderItem.PurchaseOrder.Company.CompanyStartFolio.PrefixReception
                , rq.PurchaseOrderItem.PurchaseOrder.Folio
                );
            
            //this.Quantity = rq..ReceptionItem.Sum(a => a.ToReceive);
            //this.Cost = r.ReceptionItem.Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.Reception.ExchangeRate);
            //this.ExchangeRate = r.ExchangeRate;

            //TimeSpan DelayDays = this.Reception_Date.Trim(TimeSpan.TicksPerDay) - this.PurchaseOrder_RequiredDate.Trim(TimeSpan.TicksPerDay);
            //if (DelayDays.TotalDays > 0)
            //{
            //    this.OnTime = false;
            //    this.DelayDays = Convert.ToDecimal(DelayDays.TotalDays);
            //}
            //else
            //{
            //    this.OnTime = true;
            //    this.DelayDays = 0;
            //}

            //if (this.DelayDays > 0)
            //{
            //    decimal rank = this.DelayDays / 5;
            //    this.RankDelayDays = rank > 0 && rank < 0 ? 1 : int.Parse(Math.Round(rank).ToString());
            //}
            //else
            //    this.RankDelayDays = 0;
        }


        public PurchasesKPIVM() { }
    }
}