using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{
    public class TruoraDocumentDetailsVM
    {
        public string client_id { get; set; }
        public string country { get; set; }
        public string doc_id { get; set; }
        public string document_type { get; set; }
        public string creation_date { get; set; }
        public DateTime date_of_birth { get; set; }
        public string document_number { get; set; }
        public DateTime expiration_date { get; set; }
        public string gender { get; set; }
        public DateTime issue_date { get; set; }
        public string last_name { get; set; }
        public string first_last_name { get; set; }
        public string second_last_name { get; set; }
        public string machine_readable { get; set; }
        public string mime_type { get; set; }
        public string name { get; set; }
        public string postal_code { get; set; }
        public DateTime registration_date { get; set; }
        public string residence_address { get; set; }
        public string state { get; set; }
        public string state_name { get; set; }
        public string street { get; set; }
        public string update_date { get; set; }
        public TruoraMexicoDocumentDocumentDeatilsVM mexico_document { get; set; }
    }

    public class TruoraMexicoDocumentDocumentDeatilsVM
    {
        public string cic { get; set; }
        public string citizen_id { get; set; }
        public string elector_key { get; set; }
        public string issue_number { get; set; }
        public int locality { get; set; }
        public int municipality { get; set; }
        public string municipality_name { get; set; }
        public string neighborhood { get; set; }
        public string ocr { get; set; }
        public int section { get; set; }
        public int state { get; set; }
        public string state_name { get; set; }
    }



}
