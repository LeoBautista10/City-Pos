using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class Folio_FileEntities
    {
        public static void AddFolioFile(this Folios_File po, int PO_Id, string Name, string url, string Observations, int UserId)
        {
            po.Name = Name;
            po.Active = true;
            po.Comment = Observations;
            po.FolioId_FK = PO_Id;
            po.Created_User = UserId;
            po.Created_Date = DateTime.Now;
        }
    }
}