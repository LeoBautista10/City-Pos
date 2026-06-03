using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POSReports
{
    public class POSBySorianaVM
    {
      
        public string BranchOffice { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? QuantityItems { get; set; }
        public List<POSPaymentsMethodVM> Lst_PaymentMethods { get; set; }
        public bool? TypeSaleItsAReturn { get; set; }//Devolucion
        public bool GenerateCoupon { get; set; }
        public PayJoyAuditoriaStatus? StatusEvidence { get; set; }
        public int? StatusEvidenceValue { get; set; }
        public bool AnyPaymentService { get; set; }
        public string Reference { get; set; }
        public string BranchSoriana { get; set; }
        public string CodeBranch { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
       
        public POSBySorianaVM()
        {
            this.StatusEvidence = PayJoyAuditoriaStatus.Pending;
            this.StatusEvidenceValue = (int)PayJoyAuditoriaStatus.Pending;
            this.GenerateCoupon = false;
            this.AnyPaymentService = false;
            //this.POSInvoiceDataVM = new POSInvoiceDataVM();
        }
        public POSBySorianaVM(Model.SA_POS pos)
        {
            this.BranchSoriana = pos.Warehouse.SorianaID;
            this.CreatedDate = pos.Created_Date;
            this.Reference = pos.SA_POSPaymentsMethod?
                   .Where(z => z.ItsClubPago)
                   .Select(x => x.SA_POSPaymentsMethodExtraInfo?.Referencia)
                   .FirstOrDefault() ?? "";

            this.QuantityItems = (int)pos.SA_POSItems.Sum(a => a.Quantity - (a.QuantityReturn ?? 0));
            this.Subtotal = pos.Subtotal;

            if (pos.SA_POSSwap == null)
                this.Total = pos.Total;
            else
                this.Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN);
            this.TypeSaleItsAReturn = pos.RetailTypeSale.ItsAReturn;
            this.Brand = pos.SA_POSItems.FirstOrDefault().Article.Cat_Brand?.Name;
            this.Model = pos.SA_POSItems.FirstOrDefault().Article.Classification_2?.Name;
            this.CodeBranch = pos.Warehouse.Code;
            this.BranchOffice = pos.Warehouse.Name;
            if (pos.RetailTypeSale.ItsALayaway)
            {
                var FirtsPay = new POSBySorianaVM()
                {
                    Total = this.Lst_PaymentMethods.Sum(a => a.AmountMXN)

                };
                this.Total = FirtsPay.Total;
            }

            this.Lst_PaymentMethods = new List<POSPaymentsMethodVM>();
            pos.SA_POSPaymentsMethod.ToList()
                                    .ForEach(payment => this.Lst_PaymentMethods
                                                            .Add(new POSPaymentsMethodVM(payment)));

        }
    }
}