using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CreContratosConveniosEntity
    {
        public static void AddCreContratosConvenios(this CreContratosConvenios CreContratosConvenios,
        string NombrePdf,
        int ConvenioId,
        int UserId)
        {
            CreContratosConvenios.NombreContrato = NombrePdf;
            CreContratosConvenios.Cre_ConvenioId_FK = ConvenioId;

            CreContratosConvenios.Created_Date = DateTime.Now;
            CreContratosConvenios.Created_User = UserId;
        }
    }
}