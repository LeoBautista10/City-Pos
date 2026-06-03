using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreEvaluacionClienteVM 
	{

		public CreClienteVM Cliente { get; set; }
		public CreProductoCreditoVM ProductoCredito { get; set; }
		public CreCreditoVM Credito { get; set; }

		public CreEvaluacionClienteVM()
		{
		}
	}

	public class CreProductoCreditoVM
	{
		public int TipoCredito { get; set; }
		public int TipoProducto { get; set; }
		private int _CurrentCompanyId { get; set; }

		public IEnumerable<SelectListItem> ComboTipoCredito { get; set; }
		public IEnumerable<SelectListItem> ComboTipoProducto{ get; set; }

		private IEntityBaseRepository<CreProducto> _CreProductoRepository;

		public CreProductoCreditoVM(IEntityBaseRepository<CreProducto> CreProductoRepository, int CurrentCompanyId) 
		{
			_CurrentCompanyId = CurrentCompanyId;
			_CreProductoRepository = CreProductoRepository;
		}

		public void CrearComboTipoCredito()
        {
			ComboTipoCredito = TiposCredito(this.TipoCredito);
		}
		public void CrearComboTipoProducto()
		{
			ComboTipoProducto = TiposProducto(this.TipoCredito);
		}

		public IEnumerable<SelectListItem> TiposCredito(int TipoCredito)
		{
			foreach (var item in Enum.GetValues(typeof(ITNS.ERP.Model.TipoCredito)))
			{
				yield return new SelectListItem
				{
					Text = item.ToString()
					,
					Value = Convert.ToInt32(item).ToString()
					,
					Selected = TipoCredito == Convert.ToInt32(item)
				};
			}
		}

		public IEnumerable<SelectListItem> TiposProducto(int TipoCredito)
		{
			foreach (var item in _CreProductoRepository.FindBy(a => (a.Activo == true)
															  && ((int)a.TipoCredito == TipoCredito && a.CompanyId_FK == _CurrentCompanyId)))
			{
				yield return new SelectListItem
				{
					Text = string.Format("{0}-{1}", item.Id.ToString(), item.NombreProducto)
					,
					Value = item.Id.ToString()
				};
			}
		}


	}

}
