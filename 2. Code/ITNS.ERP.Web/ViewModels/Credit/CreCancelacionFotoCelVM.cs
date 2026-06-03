using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreCancelacionFotoCelVM : IValidatableObject
	{
		public int Id { get; set; }
		public string Foto { get; set; }
		public int CancelacionCreditoId_FK { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }

		public CreCancelacionFotoCelVM() { }

		public CreCancelacionFotoCelVM(CreCancelacionFotoCel m)
		{
			this.Id = m.Id;
			this.Foto = m.Foto;
			this.CancelacionCreditoId_FK = m.CancelacionCreditoId_FK;
			this.Created_User = m.Created_User;
			this.Created_Date = m.Created_Date;
			this.Modified_User = m.Modified_User;
			this.Modified_Date = m.Modified_Date;
		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			var validator = new CreCancelacionFotoCelVMValidator();
			var result = validator.Validate(this);
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
		}
	}

}