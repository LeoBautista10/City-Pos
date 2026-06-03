using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreContratosConveniosVM
    {
        public int Id { get; set; }
        public string CreateDate { get; set; }
        public string NombreContrato { get; set; }
        public CreContratosConveniosVM(CreContratosConvenios CreContratosConveniosVM)
        {
            this.Id = CreContratosConveniosVM.Id;
            this.CreateDate = Utilities.DateFormatViews(CreContratosConveniosVM.Created_Date);
            this.NombreContrato = CreContratosConveniosVM.NombreContrato;
        }
    }
}