using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.ProviderP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class SyncPOLVM : SyncPOLItemDetailVM
    {
        public int Id { get; set; }
        public DateTime Created_Date { get; set; }
        public int Created_User { get; set; }

        public int Cat_CompanyId_FK { get; set; }   // Id de la empresa a la que pertenece el registro
        public string Concept { get; set; }
        public int Record_Type { get; set; } // Tipo de registro ( 1: CXC, 2: CXP, etc. )
        public System.DateTime Record_Original_Date { get; set; } // Fecha original del registro que se está mostrando
        public decimal Ammount { get; set; }   // Monto total en Pesos
        public decimal Ammount_Foreign_Currency { get; set; }   // Monto total en Moneda Extranjera
        public decimal ExchangeRate { get; set; }   // Tipo de cambio

        public int? IN_InvoiceId_FK { get; set; }   // Id de la factura

        public string CompanyName { get; set; }
        public string Folio { get; set; }

        public string StatusDescription { get; set; }
        public string PolicyType { get; set; }
        public int Sys_SyncPOLStatusId_FK { get; set; }

        public string SyncPOLResult { get; set; }

        public string ProcessType { get; set; }
        public int ProcessCodeType { get; set; }
        public string UUIDSAD { get; set; }


        public ICollection<SyncPOLDetailVM> items { get; set; }

        public List<SelectListItem> LstItem_OperacionFolio { get; set; }
        public string OperacionFolio { get; set; }
        public string PPinvoce { get; set; }
        public string Requisition { get; set; }
        public int? ResponsibleUserId { get; set; }
        public int? IdCuentaContable { get; set; }
        public int ReferenceId { get; set; }

        public string ResponsibleUser { get; set; }
        public string DETREFERENCIA { get; set; }
        public bool? Outbound { get; set; } 
        public List<PPInvoiceVM> PPInvoiceList { get; set; }
        public bool Cuadre { get; set; }

        public SyncPOLVM(SyncPOL m, bool index)
        {
            this.Id = m.Id;
            this.Ammount = m.Ammount;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
            this.Created_Date = m.Created_Date;
            this.Created_User = m.Created_User;
            this.ExchangeRate = m.ExchangeRate;
            this.Record_Original_Date = m.Record_Original_Date;
            this.Concept = m.Concept;
            this.Record_Type = m.Sys_PolicyProcessTypeId_FK;
            this.CompanyName = m.Company.Name;
            this.Folio = m.Folio.ToString();
            this.PolicyType = string.Format("{0} | {1}", m.PolicyType.Code, m.PolicyType.Name);
            this.SyncPOLResult = m.SyncPOLResult;
            this.ProcessType = m.PolicyProcessType.Description;
            this.ProcessCodeType = m.PolicyProcessType.Code;
            this.StatusDescription = m.SyncPOLStatus.Name;
            this.ReferenceId = m.ReferenceId;
            this.Sys_SyncPOLStatusId_FK = m.Sys_SyncPOLStatusId_FK;
            //this.Cuadre = m.SyncPOLDetail.Where(w => w.DETTIPOMOVTO == "1").Sum(s => s.DETIMPORTE) != m.SyncPOLDetail.Where(w => w.DETTIPOMOVTO == "2").Sum(s => s.DETIMPORTE);

        }

        public SyncPOLVM(SyncPOL m, string URL="")
        {
            this.Id = m.Id;
            this.Ammount = m.Ammount;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
            this.Created_Date = m.Created_Date;
            this.Created_User = m.Created_User;
            this.ExchangeRate = m.ExchangeRate;
            this.Record_Original_Date = m.Record_Original_Date;
            this.Concept = m.Concept;
            this.Record_Type = m.Sys_PolicyProcessTypeId_FK;
            this.CompanyName = m.Company.Name;
            this.Folio = m.Folio.ToString();
            this.PolicyType = string.Format("{0} | {1}", m.PolicyType.Code, m.PolicyType.Name);
            this.SyncPOLResult = m.SyncPOLResult;
            this.ProcessType = m.PolicyProcessType.Description;
            this.ProcessCodeType = m.PolicyProcessType.Code;
            this.StatusDescription = m.SyncPOLStatus.Name;
            this.Sys_SyncPOLStatusId_FK = m.Sys_SyncPOLStatusId_FK;

            ICollection<SyncPOLDetailVM> ItemDetail = new List<SyncPOLDetailVM>();
            foreach (var detail in m.SyncPOLDetail)
            {
                this.ResponsibleUserId = detail.Account.ResponsibleUserId;
                var d = new SyncPOLDetailVM(detail);
                this.UUIDSAD = d.DETUUIDADIC;
                ItemDetail.Add(d);
            }
            this.items = ItemDetail;

            if (this.Record_Type == 220)
            {
                this.PPInvoiceList = new List<PPInvoiceVM>();
                var Provider_Invoice = m.Company.PPInvoice.Single(s => s.Id == m.ReferenceId);
                if (Provider_Invoice != null)
                    PPInvoiceList.Add(new PPInvoiceVM(Provider_Invoice,"", URL,false));

            }
        }

        public SyncPOLVM(SyncPOLDetail spd, string PrefixSPD, decimal Usd, decimal Mxn)
        {
            this.Id = spd.SyncPOL.Id;
            this.ReferenceId = spd.SyncPOL.ReferenceId;
            this.Ammount = spd.SyncPOL.Ammount;
            this.Cat_CompanyId_FK = spd.SyncPOL.Cat_CompanyId_FK;
            this.Created_Date = spd.SyncPOL.Created_Date;
            this.Created_User = spd.SyncPOL.Created_User;
            this.ExchangeRate = spd.SyncPOL.ExchangeRate;
            this.Record_Original_Date = spd.SyncPOL.Record_Original_Date;
            this.Concept = spd.SyncPOL.Concept;
            this.ResponsibleUserId = spd.Account.ResponsibleUserId;
            this.ResponsibleUser = spd.Account.User==null?"":spd.Account.User.FullName; //if abstracto


            this.Record_Type = Convert.ToInt32(spd.SyncPOL.Sys_PolicyProcessTypeId_FK);
            this.CompanyName = spd.SyncPOL.Company.Name;
            this.Folio = spd.SyncPOL.Folio.ToString();
            this.PolicyType = string.Format("{0} | {1}", spd.SyncPOL.PolicyType.Code, spd.SyncPOL.PolicyType.Name);
            this.SyncPOLResult = spd.SyncPOL.SyncPOLResult;
            this.ProcessType = spd.SyncPOL.PolicyProcessType.Description;
            this.ProcessCodeType = spd.SyncPOL.PolicyProcessType.Code;
            this.StatusDescription = spd.SyncPOL.SyncPOLStatus.Name;


            this.Account = spd.DETCTANOMBRE;
            this.AccountCode =  spd.DETCTACODIGO;
            this.DETREFERENCIA = spd.DETREFERENCIA;

            if (spd.CargoAbono == 1)
                this.Ammount = spd.DETIMPORTE;
            else
                this.Ammount = -1 * spd.DETIMPORTE;

            if (!spd.SyncPOL.Company.CompanySystemAlteration.Branch)
            { 
                var OP_FOlio = this.Concept.Split('|');
                Data.ERPContext eRPContext = new Data.ERPContext();
                this.LstItem_OperacionFolio = new List<SelectListItem>();
                if (OP_FOlio.Length >= 1)
                {
                    switch (spd.SyncPOL.Sys_PolicyProcessTypeId_FK)
                    {
                        case 120:

                            string PO_FOlio = OP_FOlio[1].Trim();
                            if (PO_FOlio != "")
                            {
                                this.LstItem_OperacionFolio.Add(new SelectListItem() { Text = PO_FOlio, Value = "" });
                                this.OperacionFolio += PO_FOlio;
                            }
                            break;

                        case 122:
                            var CancRecepMaterial = OP_FOlio[1].ToString().Split(':');
                            if (CancRecepMaterial.Length >= 1)
                            {
                                string Folio_CancelRM = CancRecepMaterial[1].Trim();
                                if (Folio_CancelRM != "")
                                {
                                    var RecepMaterial = eRPContext.Reception.Where(a => a.Cancel).FirstOrDefault();
                                    if (RecepMaterial.ReceptionItem.Count != 0)
                                    {
                                        foreach (var rec in RecepMaterial.ReceptionItem)
                                        {
                                            LstItem_OperacionFolio.Add(new SelectListItem
                                            {
                                                Text = rec.PurchaseOrderItem.PurchaseOrder.Folio.ToString(),
                                                Value = rec.PurchaseOrderItem.PO_PurchaseOrderId_FK.ToString()
                                            });
                                            this.OperacionFolio += string.Format("{0}", rec.PurchaseOrderItem.PurchaseOrder.Folio);

                                            if (rec.PurchaseOrderItem.RequisitionItem.Count > 0)
                                                this.Requisition += string.Format("{0}", rec.PurchaseOrderItem.RequisitionItem.FirstOrDefault().Requisition.Folio);
                                        }
                                    }
                                }
                            }
                            break;

                        case 220:
                            var R = eRPContext.PPInvoice.Single(s => s.Id == spd.SyncPOL.ReferenceId);
                            this.Outbound = R.Outbound;
                            break;

                        case 224:
                            var FactProvee = OP_FOlio[0].ToString().Split(':');

                            if (FactProvee.Length >= 1)
                            {
                                string Folio_FactProvee = FactProvee[1].Trim();
                                if (Folio_FactProvee != "")
                                {
                                    this.PPinvoce = Folio_FactProvee;
                                    var PPInvoice = eRPContext.PPInvoice.Where(a => a.InvoiceFolio == Folio_FactProvee).FirstOrDefault();
                                    if (PPInvoice != null)
                                        if (PPInvoice.PPInvoiceOC.Count != 0)
                                        {
                                            foreach (var po in PPInvoice.PPInvoiceOC)
                                            {
                                                LstItem_OperacionFolio.Add(new SelectListItem
                                                {
                                                    Text = string.Format("{0}", po.PurchaseOrder.Folio),
                                                    Value = po.PurchaseOrder.Id.ToString()
                                                });
                                                this.OperacionFolio += string.Format("{0}", po.PurchaseOrder.Folio);
                                                if (po.PurchaseOrder.PurchaseOrderItem.FirstOrDefault().RequisitionItem.Count > 0)
                                                    this.Requisition += string.Format("{0}", po.PurchaseOrder.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition.Folio);
                                            }
                                        }
                                }
                            }
                            break;

                        case 226:
                            var CancelFacProv = OP_FOlio[0].ToString().Split(':');
                            if (CancelFacProv.Length >= 1)
                            {
                                string Folio_CancelFacProv = CancelFacProv[0].Trim();
                                if (Folio_CancelFacProv != "")
                                {
                                    this.PPinvoce = Folio_CancelFacProv;
                                    var CancelPPInvoice = eRPContext.PPInvoice.Where(a => a.PP_InvoiceStatusID_FK == 9);
                                    foreach (var item in CancelPPInvoice)
                                    {
                                        if (item.PurchaseOrder != null)
                                        {
                                            LstItem_OperacionFolio.Add(new SelectListItem
                                            {
                                                Text = string.Format("{0}", item.PurchaseOrder.Folio),
                                                Value = item.PurchaseOrder.Id.ToString()
                                            });
                                            this.OperacionFolio += string.Format("{0}", item.PurchaseOrder.Folio);
                                            if (item.PurchaseOrder.PurchaseOrderItem.FirstOrDefault().RequisitionItem.Count > 0)
                                                this.Requisition += string.Format("{0}", item.PurchaseOrder.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition.Folio);
                                        }
                                    }
                                }
                            }
                            break;

                        case 320:
                            var AjusteAlm = OP_FOlio[0].ToString().Split(':');
                            if (AjusteAlm.Length >= 1)
                            {
                                string Folio_Ajuste = AjusteAlm[0].Trim();
                                if (Folio_Ajuste != "")
                                {
                                    var Adjust = eRPContext.Adjust.Where(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Count > 0).FirstOrDefault();
                                    foreach (var item in Adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem)
                                    {
                                        LstItem_OperacionFolio.Add(new SelectListItem
                                        {
                                            Text = string.Format("{0}", item.PurchaseOrder.Folio),
                                            Value = item.PO_PurchaseOrderId_FK.ToString()
                                        });
                                        this.OperacionFolio += string.Format("{0}", item.PurchaseOrder.Folio);

                                        if (item.RequisitionItem.Count > 0)
                                            this.Requisition += string.Format("{0}", item.RequisitionItem.FirstOrDefault().Requisition.Folio);
                                    }
                                }
                            }
                            break;
                    }
                }


                switch (spd.SyncPOL.Sys_PolicyProcessTypeId_FK)
                {
                    case 220:
                        string[] Concepst = this.Concept.Split(':');
                        if (Concepst.Count() >= 2)
                        {
                            string[] FolioPP = Concepst[1].Split('|');
                            if (FolioPP.Count() >= 2)
                            {
                                this.PPinvoce = FolioPP[0];
                            }
                        }

                        var R = eRPContext.PPInvoice.Single(s => s.Id == spd.SyncPOL.ReferenceId);
                        this.Outbound = R.Outbound;
                        foreach (var item in R.PPInvoiceOC)
                        {
                            if (item.PurchaseOrder != null)
                            {
                                LstItem_OperacionFolio.Add(new SelectListItem
                                {
                                    Text = string.Format("{0}", item.PurchaseOrder.Folio),
                                    Value = item.PurchaseOrder.Id.ToString()
                                });
                                this.OperacionFolio += string.Format("{0}", item.PurchaseOrder.Folio) + " ";

                            }
                        }
                        break;
                    case 230:
                        var BankTransaction = eRPContext.BankTransaction.Where(a => a.Id == spd.SyncPOL.ReferenceId);
                        foreach (var PPTransactionInvoice in BankTransaction)
                        {
                            foreach (var inv in PPTransactionInvoice.PPTransactionInvoice)
                            {
                                this.PPinvoce += string.Format("{0}", inv.PPInvoice.InvoiceFolio) + " ";
                                foreach (var item in inv.PPInvoice.PPInvoiceOC)
                                {
                                    if (item.PurchaseOrder != null)
                                    {
                                        LstItem_OperacionFolio.Add(new SelectListItem
                                        {
                                            Text = string.Format("{0}", item.PurchaseOrder.Folio),
                                            Value = item.PurchaseOrder.Id.ToString()
                                        });
                                        this.OperacionFolio += string.Format("{0}", item.PurchaseOrder.Folio) + " ";
                                        if (item.PurchaseOrder.PurchaseOrderItem.FirstOrDefault().RequisitionItem.Count > 0)
                                            this.Requisition += string.Format("{0}", item.PurchaseOrder.PurchaseOrderItem.FirstOrDefault().RequisitionItem.FirstOrDefault().Requisition.Folio) + " ";
                                    }
                                }
                            }
                        }
                        break;
                }
            }
        }

        public SyncPOLVM() { }

        
       
    }
}