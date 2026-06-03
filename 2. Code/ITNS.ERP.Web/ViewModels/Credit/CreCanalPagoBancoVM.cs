using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreCanalPagoBancoVM : IValidatableObject 
	{
	public int Id { get; set; }
	public CanalPago CanalPagoEnum { get; set; }
	public int EnumId_FK { get; set; }
	public string EnumDisplayName { get; set; }
	public int? BankId_FK { get; set; } = 0;
	public string BankName { get; set; } = string.Empty;
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CreCanalPagoBancoVM(CreCanalPagoBanco m) {
		Id = m.Id;
		CanalPagoEnum = m.CanalPagoEnum;
		EnumId_FK = Convert.ToInt32(m.CanalPagoEnum);
		BankId_FK = m.BankId_FK;
	}
	public CreCanalPagoBancoVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CreCanalPagoBancoVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

}
