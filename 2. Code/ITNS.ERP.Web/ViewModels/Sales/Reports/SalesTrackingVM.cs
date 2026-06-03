using iTextSharp.text.pdf.qrcode;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Reports
{
    public class SalesTrackingVM
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Taxes { get; set; }
        public decimal Rentention { get; set; }
        public decimal RetentionMXN { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotalMXN { get; set; }
        public decimal TaxesMXN { get; set; }
        public decimal TotalMXN { get; set; }
        public string UM { get; set; }
        public List<string> Articles { get; set; }
        public string Customer { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string TypeOperation { get; set; }
        public DateTime CreatedDate { get; set; }


        public List<SalesTrackingItemVM> SaleItems { get; set; }

        public SalesTrackingVM(Model.Sale s) 
        {
            #region Venta padre
            this.Id = s.Id;
            this.Folio = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale, s.Folio);
            this.Currency = s.Currency.Code;
            this.ExchangeRate = s.ExchangeRate;
            this.Customer = string.Format("{0} | {1}", s.Customer.Code, s.Customer.Name);
            this.RequiredDate = s.CommitmentDate;
            this.CreatedDate = s.Created_Date;

            List<string> Article = new List<string>();
            if (s.SaleItem != null)
            {
                foreach (SaleItem item in s.SaleItem)
                {
                    SubTotal += item.UnitPrice * item.Quantity;
                    Article.Add(string.Format("{0} | {1} | {2}", item.Article.Code, item.Article.Name, item.Article.UnitOfMeasure.Code));
                }
            }

            this.Articles = Article;


            if (s.IVA > 0)
                this.Taxes = (SubTotal * s.IVA) / 100;

            this.Total = this.SubTotal + this.Taxes;

            this.SubTotalMXN = this.SubTotal * this.ExchangeRate;
            this.TaxesMXN = this.Taxes * this.ExchangeRate;
            this.TotalMXN = this.Total * this.ExchangeRate;
            #endregion


            #region ventas hijo
            List<SalesTrackingItemVM> lstSales = new List<SalesTrackingItemVM>();///ventas hijo
            if (s.SaleChildren.Any())
            {
                foreach (var item in s.SaleChildren.Where(a=>a.Id!=s.Id && (a.SA_StatusId_FK==2 || a.SA_StatusId_FK==4 || a.SA_StatusId_FK==5)))
                {
                    // SalesTrackingItemVM lstSales[lstSales.Count()-1] = new SalesTrackingItemVM(item);

                    
                    lstSales.Add(new SalesTrackingItemVM(item));
                    int IndexSale = lstSales.Count() - 1;

                    if (item.SA_StatusId_FK == 5) {

                        lstSales[IndexSale].SubTotal = 0;
                        lstSales[IndexSale].Taxes = 0;
                        lstSales[IndexSale].Total = 0;
                        lstSales[IndexSale].SubTotalMXN = 0;
                        lstSales[IndexSale].TaxesMXN = 0;
                        lstSales[IndexSale].TotalMXN = 0;
                    }

                    if (item.PickingList.Any())
                    {
                        SalesTrackingItemVM PickingList = new SalesTrackingItemVM();
                        foreach (Model.PickingList Picking in item.PickingList.Where(a => a.Invoiced != true && a.SA_StatusId_FK == 110))
                        {
                            PickingList = new SalesTrackingItemVM(Picking, false);
                            lstSales.Add(PickingList);
                            if (Picking.Sale.SA_StatusId_FK != 5)
                            {
                                lstSales[IndexSale].SubTotal -= PickingList.SubTotal;
                                lstSales[IndexSale].Taxes -= PickingList.Taxes;
                                lstSales[IndexSale].Total -= PickingList.Total;
                                lstSales[IndexSale].SubTotalMXN -= PickingList.SubTotalMXN;
                                lstSales[IndexSale].TaxesMXN -= PickingList.TaxesMXN;
                                lstSales[IndexSale].TotalMXN -= PickingList.TotalMXN;
                            }
                        }

                        foreach (Model.PickingList Picking in item.PickingList.Where(a => a.Invoiced == true))
                        {
                            PickingList = new SalesTrackingItemVM(Picking, true);
                            lstSales.Add(PickingList);
                            if (Picking.Sale.SA_StatusId_FK != 5)
                            {
                                lstSales[IndexSale].SubTotal -= PickingList.SubTotal;
                                lstSales[IndexSale].Taxes -= PickingList.Taxes;
                                lstSales[IndexSale].Total -= PickingList.Total;
                                lstSales[IndexSale].SubTotalMXN -= PickingList.SubTotalMXN;
                                lstSales[IndexSale].TaxesMXN -= PickingList.TaxesMXN;
                            }
                        }
                    }

                    
                }
            }
            #endregion

            #region Compras
            if (s.Requisition.Any())
            {
                foreach (Model.Requisition Requisition in s.Requisition)
                {
                    if (Requisition.RequisitionItem.Any())
                    {
                        foreach (Model.RequisitionItem RItem in Requisition.RequisitionItem.Where(a => a.PurchaseOrderItem.PurchaseOrder.Sys_PurchaseStatusId_FK == 24))
                        {
                            lstSales.Add(new SalesTrackingItemVM(RItem.PurchaseOrderItem));

                            int IndexSale = lstSales.Count() - 1;


                            //recepcion
                            if (RItem.PurchaseOrderItem.PurchaseOrder.Reception != null && RItem.PurchaseOrderItem.ReceptionItem.Any())
                            {


                                foreach (var itemRe in RItem.PurchaseOrderItem.ReceptionItem)
                                {
                                    SalesTrackingItemVM receptonItem = new SalesTrackingItemVM(itemRe);

                                    

                                    lstSales[IndexSale].SubTotal -= receptonItem.SubTotal;
                                    lstSales[IndexSale].Taxes -= receptonItem.Taxes;
                                    lstSales[IndexSale].Total -= receptonItem.Total;
                                    lstSales[IndexSale].SubTotalMXN -= receptonItem.SubTotalMXN;
                                    lstSales[IndexSale].TaxesMXN -= receptonItem.TaxesMXN;
                                    lstSales[IndexSale].TotalMXN -= receptonItem.TotalMXN;

                                    receptonItem.SubTotal *= -1;
                                    receptonItem.Taxes *= -1;
                                    receptonItem.Total *= -1;
                                    receptonItem.SubTotalMXN *= -1;
                                    receptonItem.TaxesMXN *= -1;
                                    receptonItem.TotalMXN *= -1;

                                    lstSales.Add(receptonItem);

                                }
                            }

                            if (RItem.PurchaseOrderItem.PurchaseOrder.Received == true)
                            {

                                lstSales[IndexSale].SubTotal = 0;
                                lstSales[IndexSale].Taxes = 0;
                                lstSales[IndexSale].Total = 0;
                                lstSales[IndexSale].SubTotalMXN = 0;
                                lstSales[IndexSale].TaxesMXN = 0;
                                lstSales[IndexSale].TotalMXN = 0;
                            }
                            else
                            {
                                lstSales[IndexSale].SubTotal *= -1;
                                lstSales[IndexSale].Taxes *= -1;
                                lstSales[IndexSale].Total *= -1;
                                lstSales[IndexSale].SubTotalMXN *= -1;
                                lstSales[IndexSale].TaxesMXN *= -1;
                                lstSales[IndexSale].TotalMXN *= -1;
                            }

                        }
                            
                    }
                }
            }
            #endregion

            #region facturas de servicio
            if (s.CFDI_Invoices.Any())//Factura de servicio
            {
                foreach (CFDI_Invoice Invoice in s.CFDI_Invoices.Where(a => a.InvoiceStatusId_FK != 8 && a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10))
                    lstSales.Add(new SalesTrackingItemVM(Invoice));
            }
            #endregion


            this.SaleItems = lstSales;
        }

   
        public SalesTrackingVM() { }

    }
}

