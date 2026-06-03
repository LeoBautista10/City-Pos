using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class ArticleImageEntities
    {

        public static void AddArticleImage(this ArticleImage Im, int Article__ID, string FileNAme, bool Active, int UserId)
        {
            Im.ArticleId_FK = Article__ID;
            Im.NameFile = FileNAme;
            Im.Active = Active;
            Im.Created_User = UserId;
            Im.Created_Date = DateTime.Now;
        }        
    }
}