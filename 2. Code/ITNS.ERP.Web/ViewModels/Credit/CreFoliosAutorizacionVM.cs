using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreFoliosAutorizacionVM : IValidatableObject
	{
		public int Id { get; set; }
		public TipoFolioAutorizacion Tipo { get; set; }
		public DateTime? FechaAprobacion { get; set; }
		public EstatusFolioAutorizacion EstatusAprobacion { get; set; }
		public int SolicitudId_FK { get; set; }
		public int SolicitanteId_FK { get; set; }
		public int? AproboId_FK { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }
		public int CreditoId_Fk { get; set; }
		public string AutorizadPor { get; set; }
		public string Solicitante { get; set; }
		public string MotivoCancelacion { get; set; }
		public string ComentariosAprobador { get; set; }
		public string SA_POS_Id_sqid { get; set; }
		public int SA_POS_Id { get; set; } = 0;
		public string Sucursal { get; set; }
		public string Sucursal_Id { get; set; }
		public bool CreditoActivo { get; set; } = true;
		public int? SA_POS_SwapId { get; set; }

		public CreFoliosAutorizacionVM() { }

		public CreFoliosAutorizacionVM(CreFoliosAutorizacion m)
		{
			if (m!=null)
            {
				this.Id = m.Id;
				this.Tipo = m.Tipo;
				this.FechaAprobacion = m.FechaAprobacion;
				this.EstatusAprobacion = m.EstatusAprobacion;
				this.SolicitudId_FK = m.SolicitudId_FK;
				this.SolicitanteId_FK = m.SolicitanteId_FK;
				this.AproboId_FK = m.AproboId_FK;
				this.Created_User = m.Created_User;
				this.Created_Date = m.Created_Date;
				this.Modified_User = m.Modified_User;
				this.Modified_Date = m.Modified_Date;
				this.CreditoId_Fk = m.CancelacionCredito.CreditoId_FK;
				this.AutorizadPor = m.Aprobo?.FullName;
				this.Solicitante = m.Solicitante?.FullName;
				this.MotivoCancelacion = m.CancelacionCredito.MotivoCancelacion;
				this.ComentariosAprobador = m.CancelacionCredito.ComentariosAprobador;
				this.Sucursal = string.Empty;
				this.Sucursal_Id = string.Empty;
				if (m.Solicitante.Warehouse != null)
                {
					this.Sucursal = m.Solicitante.Warehouse.Name;
					this.Sucursal_Id = m.Solicitante.Warehouse.Id.ToString();
				}
				if (m.CancelacionCredito != null)
                {
					if(m.CancelacionCredito.Credito != null)
                    {
						this.CreditoActivo = m.CancelacionCredito.Credito.Activo;
					}
				}

			}


		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			var validator = new CreFoliosAutorizacionVMValidator();
			var result = validator.Validate(this);
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
		}
	}

}
