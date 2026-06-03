using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Enums
{

    public enum TruoraKeyType
    {
        web = 1
    }

    public enum TruoraDocumentType
    {
        passport = 1,
        [Display(Name = @"driver-license")]
        driver_license = 2,
        [Display(Name = @"foreign-id")]
        foreign_id = 3,
        [Display(Name = @"national-id")]
        national_id = 4,
        pep = 5
    }

    public enum TruoraGrant
    {
        [Display(Name = @"digital-identity")]
        digital_identity = 1,
        [Display(Name = @"signals")]
        signals = 2
    }

    public enum TruoraCountryCode
    {
        ALL = 1,
        MX = 2
    }

    public enum TruoraValidationType
    {
        [Display(Name = @"document-validation")]
        document_validation = 1,
        [Display(Name = @"face-recognition")]
        face_recognition = 2
    }

    public enum TruoraProcessValidationStatus
    {
        Created = 0,
        Pending = 1,
        Success = 2,
        Failure = 3,

        Unknown = 100
    }

    public enum TruoraMethods
    {
        GenerateKey = 1,
        ProcessResult = 2,
        ValidationResult
    }

    public enum TruoraWebhookEventType
    {
        identity_process = 1,
        Unknown = 100
    }

    public enum TruoraProcessDetailSource
    {
        Database = 1,
        Api = 2
    }

    public enum TruoraGenerateProcessType
    {
        CustomerOnboarding = 1,
        SalesConfirmation = 2
    }

    public enum TruoraGender
    {
        male = 1,
        female = 2,
        Unknown = 100
    }

    public enum TruoraMediaImageType
    {
        INEFrente = 1,
        INEReverso = 2,
        SalesConfirmation = 3
    }

}
