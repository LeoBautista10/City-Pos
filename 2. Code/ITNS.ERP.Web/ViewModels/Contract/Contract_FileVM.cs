using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class Contract_FileVM
    {
        public int? Id { get; set; }
        public int? Contract_SeriesId_FK { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public Contract_FileVM(Contract_File cf)
        {
            this.Id = cf.Id;
            this.Contract_SeriesId_FK = cf.Contract_SeriesId_FK;
            this.Name = cf.Name;
            this.Comment = cf.Comment;
        }
    }
}