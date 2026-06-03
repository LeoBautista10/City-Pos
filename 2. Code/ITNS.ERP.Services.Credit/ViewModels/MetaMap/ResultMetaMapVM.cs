using ITNS.ERP.Services.Credit.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MetaMap
{
    public class ResultMetaMapVM
    {
        public Metadata metadata { get; set; }
        public string resource { get; set; }
        public Step step { get; set; }
        public string eventName { get; set; }
        public string flowId { get; set; }
        public DateTime timestamp { get; set; }
    }

    public class Step
    {
        public int status { get; set; }
        public string id { get; set; }
        public object error { get; set; }
        public string documentType { get; set; }
    }

    public class Metadata
    {
        public string Referencia { get; set; }
        public int Id { get; set; }
    }

    public class Payload
    {
        public User user { get; set; }
    }

    public class LoginVM
    {
        public string access_token { get; set; }
        public int expiresIn { get; set; }
        public Payload payload { get; set; }
    }

    public class User
    {
        public string _id { get; set; }
    }

    // Resultado logs info view model
    public class MetaMapLogResponseVM
    {
        public string Id { get; set; }
        public MetaMapLogFlowVM Flow { get; set; }
        public Metadata MetaData { get; set; }
        public Identity Identity { get; set; }
    }

    public class MetaMapLogFlowVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class MetaMapReferenceInfoLogVM
    {
        public int? WarehouseId { get; set; }
        public string VerificationId { get; set; }
        public int MetamapReferenceId { get; set; }
        public string MetamapReference { get; set; }
        public string VerificationStatus { get; set; }
    }

    // Api Result verifications

    public class ResultVerificationsVM
    {
        public bool expired { get; set; }
        public bool masJobToBePostpone { get; set; }
        public Identity identity { get; set; }
        public Metadata metadata { get; set; }
        public string profileId { get; set; }
        public string id { get; set; }
        public MetaMapLogFlowVM Flow { get; set; }
        public List<Document> documents { get; set; }

        public List<StepResultVerifications> steps { get; set; }
        public bool hasProblem { get; set; }

        public Cre_MetaMapEnums EstatusVerificacion { get; set; }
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

    public class Identity
    {
        public string id { get; set; }
        public string status { get; set; }
    }

    public class Document
    {
        public string country { get; set; }
        public object region { get; set; }
        public string type { get; set; }
        public string subtype { get; set; }
        public Fields fields { get; set; }
        public List<string> photos { get; set; }
    }

    public class Fields
    {
        public Address address { get; set; }
        public Cde cde { get; set; }
        public Curp curp { get; set; }
        public DateOfBirth dateOfBirth { get; set; }
        public DocumentNumber documentNumber { get; set; }
        public DocumentType documentType { get; set; }
        public EmissionDate emissionDate { get; set; }
        public ExpirationDate expirationDate { get; set; }
        public FirstName firstName { get; set; }
        public FullName fullName { get; set; }
        public IssueCountry issueCountry { get; set; }
        public Nationality nationality { get; set; }
        public Ne ne { get; set; }
        public OcrNumber ocrNumber { get; set; }
        public PostalCode postalCode { get; set; }
        public Sex sex { get; set; }
        public Surname surname { get; set; }
    }

    public class Address
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class Cde
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class Curp
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class DateOfBirth
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
        public string format { get; set; }
    }

    public class DocumentNumber
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class DocumentType
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }
    public class EmissionDate
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
        public string format { get; set; }
    }

    public class ExpirationDate
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
        public string format { get; set; }
    }

    public class FirstName
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class FullName
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class IssueCountry
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class Nationality
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class Ne
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class OcrNumber
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class Sex
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class Surname
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }

    public class PostalCode
    {
        public string value { get; set; }
        public bool required { get; set; }
        public string label { get; set; }
    }


    public class StepResultVerifications
    {
        public int status { get; set; }
        public bool? cacheHit { get; set; }
        public bool reused { get; set; }
        public string id { get; set; }
        public Error error { get; set; }
        public dynamic data { get; set; }
        public string connectedDocumentType { get; set; }
        public string dataSource { get; set; }
    }

    public class Error
    {
        public string type { get; set; }
        public string code { get; set; }
        public string message { get; set; }
    }


}
