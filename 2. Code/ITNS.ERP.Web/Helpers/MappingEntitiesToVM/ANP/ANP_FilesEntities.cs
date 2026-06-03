using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static  class ANP_FilesEntities
    {
        public static void AddFile(this ANP_Files f, int ANP_Id,int Department, string Name, int UserId)
        {
            f.ANP_ApprovalNewProductsId_FK = ANP_Id;
            f.Name = Name;
            f.Department = Department;
            f.Created_User = UserId;
            f.Created_Date = DateTime.Now;
        }
    }
}