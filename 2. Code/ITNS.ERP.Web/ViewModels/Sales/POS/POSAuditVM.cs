using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSAuditVM
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FileNameToShow { get; set; }
        public HttpPostedFileBase FileUpload { get; set; }
        public int? Cat_RetailTypeFileId { get; set; }
        public string Cat_RetailTypeFileName { get; set; }
        public List <string> ExtensionFile { get; set; }
        public bool FromPayments { get; set; }
        public POSAuditVM(Model.SA_POSAuditFiles file)
        {
            this.Id = file.Id;
            this.FileName = file.FileName;
            this.Cat_RetailTypeFileName = file.RetailTypeFiles.Name;
            this.Cat_RetailTypeFileId = file.Cat_RetailTypeFileId_FK;
            this.FromPayments = false;
        }

        public POSAuditVM(POSPaymentsMethodVM PayMethod )
        {
            this.FromPayments = true;
            this.FileName = PayMethod.Voucher;
            this.Id = PayMethod.Id.Value;
            this.Cat_RetailTypeFileName=string.Format("{0} {1}",Resource.Voucher, PayMethod.Cat_RetailPaymentMethod); 
            

            //this.Cat_RetailTypeFileId = POSAuditTypeFiles.Other;
        }
        public POSAuditVM()
        {

        }
    }
}