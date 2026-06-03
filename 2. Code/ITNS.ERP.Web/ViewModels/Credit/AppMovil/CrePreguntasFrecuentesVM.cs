using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Validations.Credit;

namespace ITNS.ERP.Web.ViewModels.Credit.AppMovil
{
    public class CrePreguntasFrecuentesVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Pregunta { get; set; }
        [AllowHtml]
        public string Respuesta { get; set; }
        public string ImgPath { get; set; }
        public bool Activo { get; set; }
        public string ImagenBase64 { get; set; }
        public string MimeType { get; set; }

        public CrePreguntasFrecuentesVM(){ }

        public CrePreguntasFrecuentesVM(CrePreguntasFrecuentes FAQs) 
        {
            this.Id = FAQs.Id;
            this.Pregunta = FAQs.Pregunta;
            this.Respuesta = FAQs.Respuesta;
            this.ImgPath = FAQs.ImgPath;
            this.Activo = FAQs.Activo;

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CrePreguntasFrecuentesVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}