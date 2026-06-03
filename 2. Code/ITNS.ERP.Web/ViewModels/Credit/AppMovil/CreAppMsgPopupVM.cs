using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Credit.AppMovil
{
    public class CreAppMsgPopupVM : IValidatableObject
    {
        public int Id { get; set; }
        public string MensajeHeader { get; set; }
        [AllowHtml]
        public string MensajeDetalle { get; set; }
        public string Telefono { get; set; }
        public int? CreditoId_FK { get; set; }
        public bool Activo { get; set; }

        public int? Filtro { get; set; }
        public string ImagenBase64 { get; set; }
        public string MimeType { get; set; }
        public string ImgPath { get; set; }


        public CreAppMsgPopupVM( ){ }
        public CreAppMsgPopupVM(CreAppMsgPopup PopUp)
        {
            this.Id = PopUp.Id;
            this.MensajeHeader = PopUp.MensajeHeader;
            this.MensajeDetalle = PopUp.MensajeDetalle;
            this.Activo = PopUp.Activo;
            this.Telefono = PopUp.Telefono;
            this.CreditoId_FK = PopUp.CreditoId_FK;
            this.Filtro = (int?)PopUp.Filtro;
            this.ImgPath = PopUp.ImgPath;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CreAppMsgPopupVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}