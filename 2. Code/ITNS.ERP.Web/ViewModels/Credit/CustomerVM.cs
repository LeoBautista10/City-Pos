using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public partial class CustomerVM : ITNS.ERP.Web.ViewModels.Catalog.CustomerVM
{

	public string LastName { get; set;  }
	public string MothersLastame { get; set; }
	public DateTime Birthday { get; set; }
	public string BirthdayString { get { return Birthday.ToString("yyyy-MM-dd"); } }
	public string CURP { get; set; }
	public string INE { get; set; }

	public CustomerVM() { }
	public CustomerVM(CreCliente m)
	{
		this.Id = m.Id;
		this.Name = m.Nombre;
		this.LastName = m.ApPaterno;
		this.MothersLastame = m.ApMaterno;
		this.Birthday = m.FechaNacimiento;
		this.CURP = m.CURP;
		this.INE = m.INE;
	}

}

}
