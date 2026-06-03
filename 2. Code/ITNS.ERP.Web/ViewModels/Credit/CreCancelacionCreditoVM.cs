using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreCancelacionCreditoVM : IValidatableObject
	{
		public int Id { get; set; }
		public string INEFront { get; set; }
		public string INEBack { get; set; }
		public string IMEI { get; set; }
		public string Selfie { get; set; }
		public string MotivoCancelacion { get; set; }
		public string ComentariosAprobador { get; set; }
		public string DatosAdicionales { get; set; }
		public int CreditoId_FK { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }
		public bool PuedeCancelarse { get; set; }
		public List<CreCancelacionFotoCelVM> ImagenesCelular { get; set; }

		public CreCancelacionCreditoVM() {
			ImagenesCelular = new List<CreCancelacionFotoCelVM>();
		}

		public CreCancelacionCreditoVM(CreCancelacionCredito m)
		{
			this.Id = m.Id;
			this.INEFront = m.INEFront;
			this.INEBack = m.INEBack;
			this.IMEI = m.IMEI;
			this.Selfie = m.Selfie;
			this.MotivoCancelacion = m.MotivoCancelacion;
			this.ComentariosAprobador = m.ComentariosAprobador;
			this.CreditoId_FK = m.CreditoId_FK;
			this.Created_User = m.Created_User;
			this.Created_Date = m.Created_Date;
			this.Modified_User = m.Modified_User;
			this.Modified_Date = m.Modified_Date;
			this.PuedeCancelarse = true;
			if (m.Credito != null)
            {
				var credito = m.Credito;
				if (m.Credito.Producto != null)
                {
					var producto = m.Credito.Producto;
					if (producto.DiasCancelacion != null)
					{
						var dias = producto.DiasCancelacion.Value;
						var dtMax = credito.Created_Date.AddDays(dias);
						DateTime FechaLimite = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
						this.PuedeCancelarse = DateTime.Now > FechaLimite ? false : true;
					}
				}
			}

			if (m.CancelacionFotosCel.Any()) {
				if (ImagenesCelular == null) {
					ImagenesCelular = new List<CreCancelacionFotoCelVM>();
				}
				foreach (var imagen in m.CancelacionFotosCel)
				{
					ImagenesCelular.Add(new CreCancelacionFotoCelVM(imagen));
				}
			}
			if (!string.IsNullOrEmpty(m.DatosAdicionales))
            {
				DatosAdicionales = m.DatosAdicionales;
            }
		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			var validator = new CreCancelacionCreditoVMValidator();
			var result = validator.Validate(this);
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
		}
	}

}