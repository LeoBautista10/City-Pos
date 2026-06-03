using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice.Complementos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoicePDFPOSVM
    {
        public CompanyVM _Company { get; set; }
        public CustomerVM _Customer { get; set; }
        public DateTime DateOfIssue { get; set; }
        public string CertificationDate { get; set; }
        public string Folio { get; set; }
        public string PurchaseOrder { get; set; }
        public string UUID { get; set; }
        public string IssuerCertificate { get; set; }
        public string SATcertificate { get; set; }
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentTerms { get; set; }
        public string UseCFDI { get; set; }
        public string TaxRegime { get; set; }
        public string Currency { get; set; }
        public string Currency_Code { get; set; }
        public string Comments { get; set; }
        public List<CfdiRelacionados> UUID_Relacionado { get; set; }
        public string UUID_RelacionadoT { get; set; }
        public string SelloSAT { get; set; }
        public string SelloCFD { get; set; }
        public string TimbreFiscalDigital { get; set; }
        public string Cadenaoriginal_SAT { get; set; }
        public Comprobante Comprobante { get; set; }

        public List<InvoiceItemPDFPOSVM> LstInvoice { get; set; }
 


        public string LegendInvoice { get; set; }

        public string FolioIMMEX { get; set; }
        public DateTime? DueDate { get; set; }




        public bool Retention { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }
        public decimal? TaxValueRetention { get; set; }
        public bool? SummaryTaxes { get; set; }
        public string TypeInvoice { get; set; }
        public Sales.Sale_InvoiceToVM Sale_InvoiceToVM { get; set; }
        public InvoiceTransferInformationVM InvoiceTransferInformationVM { get; set; }
        public string QR_Base64 { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuestos { get; set; }
        public string CadenaOriginal { get; set; }
        public string NoCertificadoSAT { get; set; }
        public string NoCertificado { get; set; }


      
        public string CreditDay { get; set; }
        public string CommentsCoustumer { get; set; }

        public string commentCancel { get; set; }

        public int? InvoiceDecimals { get; set; }

        public InvoicePDFPOSVM(Model.CFDI_Invoice i, cfdv40.Comprobante Comprobante)
        {
            this.CreditDay = "" + (i.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? i.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.PaymentTerms?.Days : i.Customer?.PaymentTerms?.Days);

            this.Folio = i.Folio.ToString();
            _Company = new CompanyVM(i.Company);

            this.TypeInvoice = i.TypeInvoice == null ? "" : i.TypeInvoice.Code;

            this._Customer = new CustomerVM(i.Customer);



            this.Currency = string.Format("{0} | {1}", i.Currency.Code, i.Currency.Name);
            this.Currency_Code = i.Currency.Code;
            this.DateOfIssue = i.Created_Date;
            this.WayToPay = string.Format("{0} - {1}", i.SAT_WayToPay.Code, i.SAT_WayToPay.Name);
            this.PaymentMethod = string.Format("{0} - {1}", i.SAT_PaymentMethod.Code, i.SAT_PaymentMethod.Name);
            this.PaymentTerms = i.PaymentTerms?.Name;
            this.UseCFDI = string.Format("{0} - {1}", i.SAT_UseCFDI.Code, i.SAT_UseCFDI.Description);
            this.TaxRegime = string.Format("{0} - {1}", i.Customer.SAT_TaxRegime?.Code, i.Customer.SAT_TaxRegime?.Name);
            this.UUID = i.UUID;
            this.FolioIMMEX = i.Company.FolioImmex;

            if (i.InvoiceRelationNC.Count() != 0)
            {
                this.UUID_Relacionado = new List<CfdiRelacionados>();

                if (i.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                    this.UUID_Relacionado.Add(new CfdiRelacionados() { TipoRelacion = "", UUIDRelacionado = i.InvoiceRelationNC.FirstOrDefault().Invoice_OR.UUID });
            }


            if (i.CFDI_InvoiceItem != null)
            {
                this.LstInvoice = new List<InvoiceItemPDFPOSVM>();
                i.CFDI_InvoiceItem.ToList().ForEach(Invoice => LstInvoice.Add(new InvoiceItemPDFPOSVM(Invoice)));      
            }
            this.Comments = i.Observations;

           
                this.PurchaseOrder = i.PurchaseOrder;
            

            this.LegendInvoice = i.LegendInvoice != null ? i.LegendInvoice.Description : "";

            if (i.ParentCFDI_Invoice != null)
                this.UUID_RelacionadoT = i.ParentCFDI_Invoice.UUID;

        
            if (i.CFDI_InvoiceItem.Count > 0)
            {
                if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem == null)
                {

                

                    int? days = i.Customer.PaymentTerms?.Days;
                    this.DueDate = this.DateOfIssue.AddDays(days ?? 0);

                }
                else
                    this.DueDate = this.DateOfIssue.AddDays(i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days);
            }
            else
            {
                this.DueDate = this.DateOfIssue.AddDays(i.Customer.PaymentTerms.Days);
            }

            this.Retention = i.Retention;
            this.RetentionAmount = i.RetentionAmount;
            this.RetentionRate = i.RetentionRate;
            this.TaxValueRetention = i.RetentionRate;
            this.SummaryTaxes = i.InvoiceTaxSummary;


            if (i.CFDI_InvoiceTransferInformation != null)
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(i.CFDI_InvoiceTransferInformation);


            this.CertificationDate = Comprobante.Fecha;
            this.NoCertificadoSAT = Comprobante.TimbreFiscalDigital.NoCertificadoSAT;
            this.IssuerCertificate = Comprobante.NoCertificado;
            //vm.SATcertificate = comprobante.Certificado;


            this.SelloSAT = Comprobante.TimbreFiscalDigital.SelloSAT;
            this.SelloCFD = Comprobante.TimbreFiscalDigital.SelloCFD;
            this.SATcertificate = Comprobante.TimbreFiscalDigital.NoCertificadoSAT;
            //this.TimbreFiscalDigital = Comprobante.TimbreFiscalDigital.SelloCFD;

            string PrefixCfdi = "";

            switch (i.SAT_TypeDocument.Code)
            {
                case "I":
                    PrefixCfdi = i.Company.CompanyStartFolio.PrefixInvoice;
                    break;
                case "E":
                    PrefixCfdi = i.Company.CompanyStartFolio.PrefixCreditNote;
                    break;
                case "T":
                    PrefixCfdi = i.Company.CompanyStartFolio.PrefixInvoiceTraslate;
                    break;
                case "P":
                    PrefixCfdi = "CP";
                    break;
                case "N":

                    break;



            }

            this.Folio = string.Format("{0}{1}", string.IsNullOrEmpty(PrefixCfdi) ? i.Company.CompanyStartFolio.PrefixInvoice : PrefixCfdi, i.Folio);
            this.QR_Base64 = Comprobante.QR;

            this.Total += Comprobante.Conceptos.Sum(a => a.Importe);

            this.SubTotal = Total;

            if (Comprobante.Impuestos != null)
                this.Impuestos += Comprobante.Impuestos.TotalImpuestosTrasladados;

            Total += Impuestos;

            Total -= this.RetentionAmount == null ? 0 : this.RetentionAmount.Value;



         

        }

        public InvoicePDFPOSVM(Model.CFDI_Invoice i, Comprobante Comprobante)
        {






            _Company = new CompanyVM(i.Company);

            this.TypeInvoice = i.TypeInvoice == null ? "" : i.TypeInvoice.Code;

            this._Customer = new CustomerVM(i.Customer);

            this.CreditDay = "" + (i.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days : i.Customer.PaymentTerms.Days);

            this.Currency = string.Format("{0} | {1}", i.Currency.Code, i.Currency.Name);
            this.Currency_Code = i.Currency.Code;
            this.DateOfIssue = i.Created_Date;
            this.WayToPay = string.Format("{0} - {1}", i.SAT_WayToPay.Code, i.SAT_WayToPay.Name);
            this.PaymentMethod = string.Format("{0} - {1}", i.SAT_PaymentMethod.Code, i.SAT_PaymentMethod.Name);
            this.UseCFDI = string.Format("{0} - {1}", i.SAT_UseCFDI.Code, i.SAT_UseCFDI.Description);

            this.TaxRegime = string.Format("{0} - {1}", "601", "General de Ley Personas Morales");
            this.UUID = i.UUID;
            this.FolioIMMEX = i.Company.FolioImmex;

            if (i.InvoiceRelationNC.Count() != 0)
            {
                this.UUID_Relacionado = new List<CfdiRelacionados>();

                if (i.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                    this.UUID_Relacionado.Add(new CfdiRelacionados() { TipoRelacion = "", UUIDRelacionado = i.InvoiceRelationNC.FirstOrDefault().Invoice_OR.UUID });
            }


            if (i.CFDI_InvoiceItem != null)
            {
                List<InvoiceItemPDFPOSVM> Lst = new List<InvoiceItemPDFPOSVM>();
                foreach (var item in i.CFDI_InvoiceItem)
                    Lst.Add(new InvoiceItemPDFPOSVM(item));

                this.LstInvoice = Lst;

                if (i.CFDI_InvoiceItem.Any() && i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                    if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Sale_InvoiceTo != null)
                        this.Sale_InvoiceToVM = new Sales.Sale_InvoiceToVM(i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.Sale.Sale_InvoiceTo);

         
            }
            this.Comments = i.Observations;

            if (i.PurchaseOrder == null || i.PurchaseOrder == "")
            {
                if (i.CFDI_InvoiceItem.Where(w => w.SA_SaleItemId_FK != null).Count() != 0)
                    this.PurchaseOrder = i.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.PurchaseOrder).FirstOrDefault();
            }
            else
            {
                this.PurchaseOrder = i.PurchaseOrder;
            }

            this.LegendInvoice = i.LegendInvoice != null ? i.LegendInvoice.Description : "";

            if (i.ParentCFDI_Invoice != null)
                this.UUID_RelacionadoT = i.ParentCFDI_Invoice.UUID;


            if (i.CFDI_InvoiceItem.Count > 0)
            {
                if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem == null)
                {
                    this.DueDate = this.DateOfIssue.AddDays(i.Customer.PaymentTerms.Days);
                }
                else
                    this.DueDate = this.DateOfIssue.AddDays(i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days);
            }
            else
            {
                this.DueDate = this.DateOfIssue.AddDays(i.Customer.PaymentTerms.Days);
            }

            this.Retention = i.Retention;
            this.RetentionAmount = i.RetentionAmount;
            this.RetentionRate = i.RetentionRate;
            this.TaxValueRetention = i.RetentionRate;
            this.SummaryTaxes = i.InvoiceTaxSummary;


            if (i.CFDI_InvoiceTransferInformation != null)
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(i.CFDI_InvoiceTransferInformation);

            this.CertificationDate = Comprobante.Fecha;

            this.IssuerCertificate = Comprobante.NoCertificado;
            //vm.SATcertificate = comprobante.Certificado;


            this.SelloSAT = Comprobante.TimbreFiscalDigital.SelloSAT;
            this.SelloCFD = Comprobante.TimbreFiscalDigital.SelloCFD;
            this.SATcertificate = Comprobante.TimbreFiscalDigital.NoCertificadoSAT;
            //this.TimbreFiscalDigital = Comprobante.TimbreFiscalDigital.SelloCFD;
            this.NoCertificadoSAT = Comprobante.TimbreFiscalDigital.NoCertificadoSAT;


            this.Folio = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);
            this.QR_Base64 = Comprobante.QR;

            this.Total += Comprobante.Conceptos.Sum(a => a.Importe);
            this.SubTotal = Total;

            if (Comprobante.Impuestos != null)
                this.Impuestos += Comprobante.Impuestos.TotalImpuestosTrasladados;

            Total += Impuestos;

            Total -= this.RetentionAmount == null ? 0 : this.RetentionAmount.Value;


            //if (Comprobante.CfdiRelacionados != null)
            //{

            //    List<CfdiRelacionados> TempRelacionUUid = new List<CfdiRelacionados>();


            //    //foreach (var item in Comprobante.CfdiRelacionados.CfdiRelacionado)
            //    //{
            //    //    //var dataRel = _RepositorySAT_TypeRelation.GetSingle(a => a.Code == comprobante.CfdiRelacionados.TipoRelacion.Trim());
            //    //    //if (dataRel != null)

            //    //    TempRelacionUUid.Add(new CfdiRelacionados()
            //    //    {
            //    //        TipoRelacion = Comprobante.CfdiRelacionados.TipoRelacion,
            //    //        UUIDRelacionado = item.UUID
            //    //    });
            //    //}

            //   // this.UUID_Relacionado = TempRelacionUUid;
            //}


        }
        public InvoicePDFPOSVM() { }

        public class CfdiRelacionados
        {
            public string CodeRelation { get; set; }
            public string TipoRelacion { get; set; }
            public string UUIDRelacionado { get; set; }
        }
    }
}