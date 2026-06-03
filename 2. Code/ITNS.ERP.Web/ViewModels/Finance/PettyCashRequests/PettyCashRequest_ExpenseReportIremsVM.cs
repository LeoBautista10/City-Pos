using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Finance.PettyCash;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class PettyCashRequest_ExpenseReportItemsVM
    {
        public int? Id { get; set; }
        public int? PettyCashRequest_ExpenseReportId { get; set; }
        public DateTime? VoucherDate { get; set; }
        public string VoucherFile { get; set; }
        public HttpPostedFileBase FileV { get; set; }
        public int? Cat_ExpenseTypeId { get; set; }
        public string Description { get; set; }
        public decimal? Amount { get; set; }

        public PettyCashRequest_ExpenseReportItemsVM(PettyCashRequest_ExpenseReportItems PCR_ER)
        {
            this.Id = PCR_ER.Id;
            this.PettyCashRequest_ExpenseReportId = PCR_ER.PettyCashRequest_ExpenseReportId_FK;
            this.VoucherDate = PCR_ER.VoucherDate;
            this.VoucherFile = PCR_ER.VoucherFile;
            this.Cat_ExpenseTypeId = PCR_ER.Cat_ExpenseTypeId_FK;
            this.Description = PCR_ER.Description;
            this.Amount = PCR_ER.Amount;
        }
        public PettyCashRequest_ExpenseReportItemsVM() { }

        
    }
}