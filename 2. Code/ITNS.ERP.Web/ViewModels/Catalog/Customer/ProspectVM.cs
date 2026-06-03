using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Customer
{
    public class ProspectVM : CustomerVM, IValidatableObject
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

        public ProspectVM(Model.Customer  pos)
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

        public ProspectVM(POSVM pos, string RFC)
        {
            //if(pos.POSInvoiceDataVM==null || pos.POSInvoiceDataVM?.CustomerBillToVM == null)
            //{
            //    pos.POSInvoiceDataVM = new POSInvoiceDataVM
            //    {
            //        CustomerBillToVM = new CustomerBillToVM
            //        {
            //            RFC = "XAXX010101000"
            //        }
            //    };

            //}
            

            this.RFC =RFC;

            this.BranchId = pos.BranchOfficeId;

            if (pos.POSInvoiceDataVM != null)
            {
                this.CustomerBillTo = pos.POSInvoiceDataVM.CustomerBillToVM;
                this.CustomerBillTo.PostalCode = pos.POSInvoiceDataVM.PostalCode;
                //this.Name = pos.POSInvoiceDataVM.ProspectName;
                //this.Email = pos.POSInvoiceDataVM.Email;
                //this.PhoneNumber = pos.POSInvoiceDataVM.PhoneNumber;
                this.PostalCode = pos.POSInvoiceDataVM.PostalCode;
                this.Cat_SAT_UseCFDIId = pos.POSInvoiceDataVM.SAT_UseOfCfdiId;
                this.SAT_TaxRegimeId = pos.POSInvoiceDataVM.SAT_TaxRegimeId;
                this.Cat_SAT_PaymentMethodId = pos.POSInvoiceDataVM.SAT_PaymentMethodId;
            }
            
            

           
        }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Aquí puedes agregar tus propias validaciones específicas para ProspectVM.
            // No llames a la validación de la clase base para evitar la validación inherente.

            // Ejemplo: Validar que BranchId sea mayor que cero
            if (BranchId <= 0)
            {
                yield return new ValidationResult("BranchId debe ser mayor que cero.", new[] { nameof(BranchId) });
            }


            // Ejemplo: Otras validaciones específicas de ProspectVM...

            // No llames a base.Validate(validationContext);

            // No ejecutes la validación de la clase base, asumes la responsabilidad completa.
        }


    }
}