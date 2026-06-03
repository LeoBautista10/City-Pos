using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class ProspectVM
    {
        public int? BranchId { get; set; }//desde donde se reguistra

        public new bool? Active { get; set; } = false;//se actiavra cuando pase a ser cliente
        public new bool? Foreign { get; set; } = false;
        public new bool? Factoring { get; set; } = false;
        public new bool? ReportES_IN { get; set; } = true;
        public new bool? ExternalEmailSend { get; set; } = false;

        public new bool? CXC_Expired { get; set; } = false;
        public new bool? CreditLimit { get; set; } = false;
        public new bool? PDFInvoiceTaxDetail { get; set; } = true;//factura detallada
        public new bool? Suspended { get; set; } = true;//se actiavra cuando pase a ser cliente 
        public bool ProspectToCustomer { get; set; }
        public TypeCustomer? TypeCustome { get; set; }
        public string RFC { get; set; }
        public CustomerBillToVM CustomerBillTo { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string PostalCode { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        public int? SAT_TaxRegimeId { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public string Code { get; set; }
        public string Contact_Name { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public ProspectVM(Model.Customer pos)
        {
            this.RFC = pos.RFC;

            this.BranchId = pos.ProspectBelongsBranchId_FK;
            //this.CustomerBillTo = new CustomerBillToVM(pos.CustomerBillTo)
            //{
            //    PostalCode = pos.CustomerBillTo.PostalCode
            //};
            this.CustomerBillTo = pos.CustomerBillTo != null
            ? new CustomerBillToVM(pos.CustomerBillTo)
            {
                PostalCode = pos.CustomerBillTo.PostalCode
            }
            : null;


            this.Name = pos.Name;
            this.Email = pos.Email;
            this.PhoneNumber = pos.PhoneNumber;
            this.PostalCode = pos.PostalCode;
            this.Cat_SAT_UseCFDIId = pos.Cat_SAT_UseCFDIId_FK;
            this.SAT_TaxRegimeId = pos.SAT_TaxRegime_FK;
            this.Cat_SAT_PaymentMethodId = pos.Cat_SAT_PaymentMethodId_FK;
            this.Cat_SAT_WayToPayId = pos.Cat_SAT_WayToPayId_FK;
            this.TypeCustome = pos.TypeCustomer;
            this.ProspectToCustomer = pos.Mayoreo;

        }
        public ProspectVM()
        {
            this.Active = false;//se actiavra cuando pase a ser cliente
            this.Foreign = false;
            this.Factoring = false;
            this.Cat_CurrencyId = 1;//MXN
            this.ReportES_IN = true;//Esp
            this.ExternalEmailSend = false;
            this.CXC_Expired = false;
            this.CreditLimit = false;
            this.PDFInvoiceTaxDetail = true;//factura detallada
            this.Suspended = true;//se actiavra cuando pase a ser cliente
            this.ProspectToCustomer = false;
        }
    }
}