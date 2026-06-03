using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class Contract_FileEntities
    {
        public static void AddContractFile(this Contract_File po, int PO_Id, string Name, string Observations, int UserId)
        {
            po.Name = Name;
            po.Comment = Observations;
            po.Contract_SeriesId_FK = PO_Id;
            //po.ContractId_FK = PO_Id;
            po.Created_User = UserId;
            po.Created_Date = DateTime.Now;
        }
    }
}