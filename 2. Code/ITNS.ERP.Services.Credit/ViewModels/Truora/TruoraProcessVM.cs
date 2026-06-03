using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{

    public class TruoraDocumentResultVM
    {
        public string CURP { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string NumeroIne { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaExipracion { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string IneFrente { get; set; }
        public string IneReverso { get; set; }
        public string Sexo { get; set; }
        public string CodigoPostal { get; set; }
    }

    public class TruoraProcessResultVM
    {
        public string ProcessId { get; set; }
        public int EstatusVerificacion { get; set; }
        public TruoraDocumentResultVM DocumentResult { get; set; }
    }

    #region API

    public class TruoraProcessApiResponseVM
    {
        public string ab_experiment { get; set; }
        public string account_id { get; set; }
        public string client_id { get; set; }
        public string country { get; set; }
        public string created_via { get; set; }
        public string creation_date { get; set; }
        public int? current_step_index { get; set; }
        public string document_number { get; set; }
        public string first_name { get; set; }
        public string flow_id { get; set; }
        public int? flow_version { get; set; }
        public string geolocation_device { get; set; }
        public string ip_address { get; set; }
        public TruoraProcessLastFinishedStepApiResponseVM last_finished_step { get; set; }
        public string last_name { get; set; }
        public string process_id { get; set; }
        public string status { get; set; }
        public int? time_to_live { get; set; }
        public TruoraProcessTriggerInfoApiResponseVM trigger_info { get; set; }
        public DateTime? update_date { get; set; }
        public List<TruoraProcessValidationItemApiResponseVM> validations { get; set; }
    }

    public class TruoraProcessTriggerInfoApiResponseVM
    {
        public string channel_name { get; set; }
        public string channel_type { get; set; }
        public string id { get; set; }
        public string media_content_path { get; set; }
        public string message { get; set; }
        public string name { get; set; }
        public string response { get; set; }
        public string trigger_user { get; set; }
    }

    public class TruoraProcessLastFinishedStepApiResponseVM
    {
        public bool? async_step { get; set; }
        public string finish_date { get; set; }
        public int? remaining_retries { get; set; }
        public string start_date { get; set; }
        public string step_id { get; set; }
        public string type { get; set; }
        public string verification_id { get; set; }
        public TruoraVerificationOutputApiResponse verification_output { get; set; }
    }

    public class TruoraVerificationOutputApiResponse
    {
        public string status { get; set; }
        public List<TruoraOutputApiResponse> outputs { get; set; }
        public bool media_uploaded { get; set; }
        public bool step_data_received { get; set; }
    }

    public class TruoraOutputApiResponse
    {
        public string value { get; set; }
        public string name { get; set; }
        public string label { get; set; }
    }

    public class TruoraProcessValidationItemApiResponseVM
    {
        public string account_id { get; set; }
        public int? allowed_retries { get; set; }
        public string attachment_status { get; set; }
        public string creation_date { get; set; }
        public TruoraProcessValidationDetailsApiResponseVM details { get; set; }
        public string front_image { get; set; }
        public string identity_process_id { get; set; }
        public string ip_address { get; set; }
        public int? remaining_retries { get; set; }
        public string reverse_image { get; set; }
        public string type { get; set; }
        public string validation_id { get; set; }
        public string validation_status { get; set; }
        public string face_photo { get; set; }
        public string face_photo_watermark { get; set; }
        public double? threshold { get; set; }
    }

    public class TruoraProcessValidationDetailsApiResponseVM
    {
        public TruoraDocumentDetailsVM document_details { get; set; }
    }

    #endregion

}
