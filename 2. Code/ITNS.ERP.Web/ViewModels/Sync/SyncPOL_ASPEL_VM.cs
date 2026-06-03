using System;
using System.Collections.Generic;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels
{
    public class SyncPOL_ASPEL_VM
    {
        public SyncPOL_ASPEL_VM() { }
        public string Tipo_Poliza { get; set; }
        public int Folio { get; set; }
        public string Concepto { get; set; }
        public DateTime Record_Original_Date { get; set; } 
        public List<SyncPOL_ASPELItem_VM> Detalle { get; set; }
        public SyncPOL_ASPEL_VM(SyncPOL P)
        {
            Detalle = new List<SyncPOL_ASPELItem_VM>();
            Tipo_Poliza = P.PolicyType.Name;
            Folio = P.Folio;
            Concepto = P.Concept;
            Record_Original_Date = P.Record_Original_Date;

            foreach (var d in P.SyncPOLDetail)
            {
                Detalle.Add(new SyncPOL_ASPELItem_VM(d)); ;
            }
        }
    }
     
    public class SyncPOL_ASPELItem_VM
    {
        public SyncPOL_ASPELItem_VM() { }
        public string Cuenta { get; set; }
        public int Departamento { get; set; }
        public string Concepto { get; set; }
        public decimal Tipo_Cambio { get; set; }
        public decimal Cargo { get; set; }
        public decimal Abono { get; set; }
        public int Centro_costos { get; set; }
        public int Proyecto { get; set; } 
        public List<SyncPOL_ASPELFac_VM> Invoice { get; set; }

        public SyncPOL_ASPELItem_VM(SyncPOLDetail P)
        {
            this.Cuenta = P.DETCTACODIGO;
            this.Departamento = 0;
            this.Concepto = P.SyncPOL.Concept;
            this.Tipo_Cambio = P.SyncPOL.ExchangeRate ==0? 1: P.SyncPOL.ExchangeRate;
            this.Centro_costos = 0;
            this.Proyecto = 0; 
            if (P.CargoAbono == 1)
                this.Cargo = P.DETIMPORTE;
            else
                this.Abono = P.DETIMPORTE;
             
        }
    }
     
    public class SyncPOL_ASPELFac_VM
    {
        public SyncPOL_ASPELFac_VM() { }
        public DateTime InvoiceDate { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public string RFCEmisor { get; set; }
        public string RFCReceptor { get; set; }
        public decimal Total { get; set; }
        public string UUID { get; set; } 
        public int Tipo { get; set; }

        public SyncPOL_ASPELFac_VM(PPInvoice P)
        {
            this.InvoiceDate = P.InvoiceDate.Value;
            this.Serie = "FAC";
            this.Folio = P.InvoiceFolio;
            this.RFCEmisor = P.ProviderRFC;
            this.RFCReceptor = P.ClientRFC;
            this.Total = P.Amount;
            this.UUID = P.UUID;
            this.Tipo = 2;
        }
    }
}