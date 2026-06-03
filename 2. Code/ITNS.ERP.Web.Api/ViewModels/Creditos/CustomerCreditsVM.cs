using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Api.Validations.Creditos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos
{
    public class CustomerCreditsVM
    {
        public CustomerCreditsVM()
        {
            this.customer_name = string.Empty;
            this.Credits = new List<CreditVM>();
            this.Offers = new List<OffersVM>();
            this.Messages = new List<PopUpMessagesVM>();
            this.Parameters = new List<ParameterVM>();
        }
        public string customer_name { get; set; }
        public List<CreditVM> Credits { get; set; }
        public List<OffersVM> Offers { get; set; }
        public List<PopUpMessagesVM> Messages { get; set; }
        public List<ParameterVM> Parameters { get; set; }

    }


    public class CreditVM
    {
        public int credit_id { get; set; }
        public int credit_number { get; set; }
        public int credit_days_to_pay { get; set; }
        public string clabe_stp { get; set; }
        public DateTime? next_payment_date { get; set; }
        public decimal total_credit { get; set; }
        public decimal? next_payment_amount { get; set; }
        public decimal? next_amortization_payment_amount { get; set; }
        public decimal? total_amortization_paid { get; set; }
        public decimal? total_amortization_payment_due { get; set; }
    }

    public class OffersVM
    {
        public string path { get; set; }
    }

    public class PopUpMessagesVM
    {
        public int message_id { get; set; }
        public string message_header { get; set; }
        public string message_body { get; set; }
        public string message_image_path { get; set; }
    }

    public class PaymentCodeVM
    {
        public string payment_code { get; set; }
        public string due_date { get; set; }
        public decimal amount_code { get; set; }
    }



    public class FaqVM
    {
        public FaqVM() { } 
        public FaqVM(CrePreguntasFrecuentes crePreguntaFrecuente)
        {
            this.faq_id = crePreguntaFrecuente.Id;
            this.faq_question = crePreguntaFrecuente.Pregunta;
            this.faq_answer = crePreguntaFrecuente.Respuesta;
            this.faq_image_path = crePreguntaFrecuente.ImgPath;
        }
        public int faq_id { get; set; }
        public string faq_question { get; set; }
        public string faq_answer { get; set; }
        public string faq_image_path { get; set; }
    }

    public class PartnerStoresVM
    {
        public string image_path { get; set; }
    }

    public class ParameterVM
    {
        public ParameterVM(CreParametros creParametros)
        {
            parameter_name = creParametros.Nombre;
            parameter_value = creParametros.Valor;
        }
        public string parameter_name { get; set; }
        public string parameter_value { get; set; }
    }

    public class CreditDeviceVM
    {
        public string device_brand { get; set; }
        public string device_model { get; set; }
    }

    public class CustomerVM : IValidatableObject
    {
        public string name { get; set; }
        public string lastname { get; set; }
        public string mothers_lastname { get; set; }
        public DateTime birth_date { get; set; }
        public string street_1 { get; set; }
        public string street_2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string email { get; set; }
        public string cellphone_number { get; set; }
        public string curp { get; set; }
        public string ine { get; set; }
        public string zip_code { get; set; }
        public int proof_of_address_type { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CustomerValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));

        }

        public IEnumerable<ValidationResult> Validate()
        {
            var validator = new CustomerValidatorVM();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));

        }

    }

    #region CreAppLog

    public class AppLogApiParamsVM
    {
        public string Phone { get; set; }
        public AppLogTipo Access_Type { get; set; }
        public int? Credit_Id { get; set; }
    }

    #endregion


}